using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.ResourcePlans;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

internal class SRADoc
{
	public static Guid serverSRAProjGuid = new Guid("{11111111-1111-1111-1111-111111111111}");

	public static string serverSRAName = "";

	private SvrDoc[] m_projLevelSRADocs;

	private SvrDoc m_serverLevelSRADoc;

	private ResourcePool m_resourcePool;

	public SRACntr ServerLevelSRACntr => m_serverLevelSRADoc.GetSRACntr();

	public SRADoc(Guid docGuid, ISvrDataAccess dataAccess, SvrDoc global)
	{
		m_resourcePool = new ResourcePool(docGuid, dataAccess, global);
	}

	public ResourcePool GetResourcePool()
	{
		return m_resourcePool;
	}

	public SvrDoc[] ProjectLevelSRADocs()
	{
		return m_projLevelSRADocs;
	}

	public static void LoadResources(SvrDoc svrDoc, Guid[] rscGuids)
	{
		if (svrDoc.GetRscCntr() != null)
		{
			for (int i = 0; i < rscGuids.Length; i++)
			{
				LoadResource(svrDoc, rscGuids[i]);
			}
		}
	}

	public static RscNode LoadResource(SvrDoc svrDoc, Guid rscGuid)
	{
		RscNode rscNode = svrDoc.GetRscCntr().FindRscNode(rscGuid);
		if (rscNode != null)
		{
			CalNode calNode = svrDoc.GetCalCntr().FindCalNode(rscNode.guid);
			if (calNode != null && svrDoc.GetCalCntr().FindCalNode(calNode.baseCalGuid) == null)
			{
				CalNode globalStandardCalendar = svrDoc.GetCalCntr().GlobalStandardCalendar;
				if (globalStandardCalendar != null)
				{
					calNode.baseCalGuid = globalStandardCalendar.guid;
					calNode.calInfo.BaseCalendar = globalStandardCalendar.calInfo;
				}
			}
		}
		return rscNode;
	}

	public void CloseProjectLevelSRA(SvrDoc projLevelSRADoc)
	{
		for (int i = 0; i < m_projLevelSRADocs.Length; i++)
		{
			if (m_projLevelSRADocs[i] == projLevelSRADoc)
			{
				SvrDoc[] array = new SvrDoc[m_projLevelSRADocs.Length - 1];
				ContourArrayHelper.RemoveElements(m_projLevelSRADocs, array, i, i);
				m_projLevelSRADocs = array;
				break;
			}
		}
	}

	private void AddToDocArray(SvrDoc svrDoc)
	{
		bool flag = false;
		if (m_projLevelSRADocs == null || m_projLevelSRADocs.Length == 0)
		{
			m_projLevelSRADocs = new SvrDoc[1];
			m_projLevelSRADocs[0] = svrDoc;
			return;
		}
		for (int i = 0; i < m_projLevelSRADocs.Length; i++)
		{
			if (m_projLevelSRADocs[i] == svrDoc)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			int num = m_projLevelSRADocs.Length + 1;
			SvrDoc[] array = new SvrDoc[num];
			Array.Copy(m_projLevelSRADocs, 0, array, 1, num - 1);
			m_projLevelSRADocs = array;
			m_projLevelSRADocs[0] = svrDoc;
		}
	}

	private void AttachDocument(SvrDoc svrDoc)
	{
		AddToDocArray(svrDoc);
		EnsureServerLevelSRADoc();
	}

	private void EnsureServerLevelSRADoc()
	{
		if (m_serverLevelSRADoc == null)
		{
			m_serverLevelSRADoc = new SvrDoc(serverSRAProjGuid, m_resourcePool.dataAccess, null, m_resourcePool, bUseProjectResources: false);
			m_serverLevelSRADoc.SetSRACntr(new ServerLevelSRACntr(m_serverLevelSRADoc, null));
		}
	}

	public int DoUpdateSRAs(SvrDoc svrDoc, SvrDoc global, SRATimephasedData sraTimePhasedData, bool fProjBeingDeleted, RscNode rscNode, short bookingType, bool usesEngagements)
	{
		bool flag = true;
		ProjectLevelSRACntr projectLevelSRACntr = (ProjectLevelSRACntr)svrDoc.GetSRACntr();
		if (projectLevelSRACntr != null)
		{
			flag = SubtractProjectLevelSRAs(projectLevelSRACntr);
			if (fProjBeingDeleted)
			{
				for (int i = 0; i < projectLevelSRACntr.NumHelems(); i++)
				{
					AssnNode node = projectLevelSRACntr.GetNode(i);
					node.fIsDeleted = true;
					projectLevelSRACntr.SetNodeDirty(node, fDirty: true);
				}
				return 0;
			}
		}
		else
		{
			projectLevelSRACntr = new ProjectLevelSRACntr(svrDoc, global);
			svrDoc.SetSRACntr(projectLevelSRACntr);
		}
		CalCntr entCalCntr = ((m_serverLevelSRADoc == null) ? null : m_serverLevelSRADoc.GetCalCntr());
		if (rscNode == null)
		{
			projectLevelSRACntr.CreateProjectLevelSRAs(sraTimePhasedData, bookingType, entCalCntr, usesEngagements);
		}
		else
		{
			projectLevelSRACntr.CreateProjectLevelSRAsForResource(sraTimePhasedData, rscNode, bookingType, entCalCntr, usesEngagements);
		}
		AttachDocument(svrDoc);
		if (flag)
		{
			try
			{
				ProjectLevelSRACntr projLevelSRACntr = (ProjectLevelSRACntr)svrDoc.GetSRACntr();
				flag = AddProjectLevelSRAs(projLevelSRACntr);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(863399728u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception Adding Project Level SRA to the Server Level SRA. resUid={0}", rscNode.guid);
				throw;
			}
		}
		if (flag)
		{
			return 0;
		}
		return 134217742;
	}

	private static void LoadProjectAssignments(SvrDoc svrDoc, Guid rscGuid)
	{
		RscNode rscNode = svrDoc.GetRscCntr().FindRscNode(rscGuid);
		if (rscNode == null)
		{
			return;
		}
		Guid[] activeAssnForRsc = svrDoc.dataAccess.GetActiveAssnForRsc(svrDoc.docGuid, rscGuid);
		if (activeAssnForRsc == null || activeAssnForRsc.GetLength(0) <= 0)
		{
			return;
		}
		AssnCntr assnCntr = svrDoc.GetAssnCntr();
		TaskCntr taskCntr = svrDoc.GetTaskCntr();
		for (int i = 0; i < activeAssnForRsc.GetLength(0); i++)
		{
			AssnNode assnNode = assnCntr.FindAssnNode(activeAssnForRsc[i]);
			TaskNode taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
			if (TaskCntr.IsPlaceHolder(taskNode))
			{
				assnCntr.DeleteElement(assnNode.guid);
			}
		}
	}

	public int UpdateSRAs(Guid docGuid, Guid rscGuid, short bookingType, SRATimephasedData sraTimePhasedData, bool fProjBeingDeleted, bool usesEngagements)
	{
		m_serverLevelSRADoc = null;
		SvrDoc svrDoc = null;
		if (sraTimePhasedData != null)
		{
			Guid globalDocGuid = GetResourcePool().dataAccess.GetGlobalDocGuid();
			svrDoc = new SvrDoc(globalDocGuid, GetResourcePool().dataAccess, null);
		}
		SvrDoc svrDoc2 = new SvrDoc(docGuid, GetResourcePool().dataAccess, svrDoc, sraTimePhasedData == null);
		svrDoc2.fSchedFromStart = true;
		LoadResources(svrDoc2, new Guid[1] { rscGuid });
		AttachDocument(svrDoc2);
		ResourcePlanAssnCntr resourcePlanAssnCntr = new ResourcePlanAssnCntr(svrDoc2, svrDoc, bComputingSRAs: true);
		svrDoc2.SetResourcePlanAssnCntr(resourcePlanAssnCntr);
		if (sraTimePhasedData == null)
		{
			svrDoc2.GetResourcePlanAssnCntr().LoadResourcePlanHeader();
		}
		if (!fProjBeingDeleted && sraTimePhasedData == null && (usesEngagements || svrDoc2.GetResourcePlanAssnCntr().utilizationType != ResourcePlanConst.UtilizationType.s_utilization_from_resourceplan))
		{
			LoadProjectAssignments(svrDoc2, rscGuid);
		}
		RscNode rscNode = GetResourcePool().GetRscCntr().FindRscNode(rscGuid);
		if (rscNode == null || !rscNode.isEnt)
		{
			return 0;
		}
		Guid guid = m_serverLevelSRADoc.GetSRACntr().LoadSRA(rscGuid);
		if (guid == Guid.Empty)
		{
			return 134217742;
		}
		svrDoc2.SetSRACntr(new ProjectLevelSRACntr(svrDoc2, null));
		svrDoc2.GetSRACntr().LoadSRA(rscGuid);
		AttachDocument(svrDoc2);
		int num = DoUpdateSRAs(svrDoc2, svrDoc, sraTimePhasedData, fProjBeingDeleted, rscNode, bookingType, usesEngagements);
		if (num != 0)
		{
			return num;
		}
		return SaveSRAs(new IAssnData[2]
		{
			svrDoc2.GetSRACntr().GetSRAToSave(),
			m_serverLevelSRADoc.GetSRACntr().GetSRAToSave()
		});
	}

	private void ComputeIsOverallocatedFlag(IAssnData iAssnData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (iAssnData == null || iAssnData.hwdtb == null)
		{
			return;
		}
		CturWork hwdtb = iAssnData.hwdtb;
		for (int i = 0; i < ((Int64Contour)hwdtb).SegmentCount; i++)
		{
			Int64ContourSegment val = ((Int64Contour)hwdtb).Segment(i);
			if (val.Value / RelTime.op_Implicit(val.Duration) > 100)
			{
				iAssnData.fIsOverallocated = true;
				return;
			}
		}
		iAssnData.fIsOverallocated = false;
	}

	private AssnNode GenerateBlankServerLevelSRA(Guid rscGuid, Guid sraGuid)
	{
		LoadResources(rscGuids: new Guid[1] { rscGuid }, svrDoc: GetResourcePool());
		EnsureServerLevelSRADoc();
		ServerLevelSRACntr serverLevelSRACntr = (ServerLevelSRACntr)m_serverLevelSRADoc.GetSRACntr();
		AssnNode assnNode = serverLevelSRACntr.NewSRANode(sraGuid, rscGuid, serverSRAName);
		assnNode.dtStart = WinConst.s_max_date;
		assnNode.dtFinish = WinConst.s_min_date;
		serverLevelSRACntr.SetNodeDirty(assnNode, fDirty: true);
		return assnNode;
	}

	public void SaveBlankServerLevelSRA(Guid rscGuid)
	{
		try
		{
			GenerateBlankServerLevelSRA(rscGuid, PSUtility.NewSequentialUid());
			ServerLevelSRACntr serverLevelSRACntr = (ServerLevelSRACntr)m_serverLevelSRADoc.GetSRACntr();
			SaveSRAs(new IAssnData[1] { serverLevelSRACntr.GetSRAToSave() });
		}
		catch
		{
		}
	}

	public int SaveSRAs(IAssnData[] assignments)
	{
		ULS.SendTraceTag(959472235u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Verbose, "Node Consistency Message: Summary Resource Assignment Save.");
		try
		{
			foreach (IAssnData iAssnData in assignments)
			{
				ComputeIsOverallocatedFlag(iAssnData);
			}
			return GetResourcePool().dataAccess.UpdateSummaryResourceAssignments(assignments);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959472237u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Medium, "Node Consistency Error: Exception Saving Summary Resource Assignment. {0}", ex);
			throw;
		}
	}

	public int RecreateServerLevelSRA(Guid rscGuid, Guid sraGuid)
	{
		AssnNode assnNode = GenerateBlankServerLevelSRA(rscGuid, sraGuid);
		assnNode.fIsNew = false;
		LoadResources(rscGuids: new Guid[1] { rscGuid }, svrDoc: GetResourcePool());
		RscNode rscNode = GetResourcePool().GetRscCntr().FindRscNode(rscGuid);
		if (rscNode == null || !rscNode.isEnt)
		{
			return 0;
		}
		SvrDoc svrDoc = new SvrDoc();
		svrDoc.InitDocument(Guid.Empty);
		svrDoc.SetContainers(null, GetResourcePool().GetRscCntr(), GetResourcePool().GetCalCntr());
		svrDoc.SetDataAccess(GetResourcePool().dataAccess);
		ProjectLevelSRACntr projectLevelSRACntr = new ProjectLevelSRACntr(svrDoc, null);
		svrDoc.SetSRACntr(projectLevelSRACntr);
		projectLevelSRACntr.LoadAllProjectLevelSRAs(rscGuid, includeProposedBookings: true, loadResources: true);
		AttachDocument(svrDoc);
		ServerLevelSRACntr serverLevelSRACntr = m_serverLevelSRADoc.GetSRACntr() as ServerLevelSRACntr;
		serverLevelSRACntr.ComputeServerLevelSRA(m_projLevelSRADocs, rscNode, assnNode);
		return SaveSRAs(new IAssnData[1] { m_serverLevelSRADoc.GetSRACntr().GetSRAToSave() });
	}

	private AssnNode GetServerLevelSRA(Guid rscGuid)
	{
		SRACntr sRACntr = m_serverLevelSRADoc.GetSRACntr();
		AssnNode assnNode = null;
		while (true)
		{
			int nextLoadedAssn = sRACntr.GetNextLoadedAssn(rscGuid, -1);
			if (nextLoadedAssn == -1)
			{
				break;
			}
			assnNode = sRACntr.GetNode(nextLoadedAssn);
			if (!assnNode.fdeleted)
			{
				break;
			}
			assnNode = null;
		}
		return assnNode;
	}

	private bool SubtractSRA(SRACntr serverLevelSRACntr, SRACntr projLevelSRACntr, AssnNode projLevelSRANode)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		Guid rscGuid = projLevelSRANode.rscGuid;
		try
		{
			AssnNode assnNode = null;
			if (rscGuid != Guid.Empty)
			{
				assnNode = GetServerLevelSRA(rscGuid);
			}
			if (assnNode == null)
			{
				return false;
			}
			assnNode.remainingWorkContour = SRAHelperClass.SubtractElapsedContours(assnNode.remainingWorkContour, projLevelSRANode.remainingWorkContour);
			assnNode.actualWorkContourForSRA = SRAHelperClass.SubtractElapsedContours(assnNode.actualWorkContourForSRA, projLevelSRANode.actualWorkContourForSRA);
			assnNode.actualOvtWorkContourForSRA = SRAHelperClass.SubtractElapsedContours(assnNode.actualOvtWorkContourForSRA, projLevelSRANode.actualOvtWorkContourForSRA);
			assnNode.wrkRemaining -= projLevelSRANode.wrkRemaining;
			assnNode.wrkActualForSRA -= projLevelSRANode.wrkActualForSRA;
			assnNode.wrkActualOvtForSRA -= projLevelSRANode.wrkActualOvtForSRA;
			assnNode.wrkTotal -= projLevelSRANode.wrkTotal;
			if (((Int64Contour)assnNode.remainingWorkContour).SegmentCount > 0)
			{
				Int64ContourSegment val = ((Int64Contour)assnNode.remainingWorkContour).Segment(0);
				RelTime val2 = ((val.Value == 0) ? val.Duration : RelTime.Zero);
				assnNode.dtStart = SRAHelperClass.BaseSraDate.Add(((RelTime)(ref val2)).ToTimeSpan());
				RelTime totalDuration = assnNode.remainingWorkContour.TotalDuration;
				assnNode.dtFinish = SRAHelperClass.BaseSraDate.Add(((RelTime)(ref totalDuration)).ToTimeSpan());
			}
			else
			{
				assnNode.dtStart = WinConst.s_max_date;
				assnNode.dtFinish = WinConst.s_min_date;
			}
			serverLevelSRACntr.SetNodeDirty(assnNode, fDirty: true);
			return true;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(863399730u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception subtracting Project Level SRA. projUid={0}, resUid={1}", projLevelSRACntr.doc.docGuid, rscGuid);
			throw;
		}
	}

	private bool SubtractProjectLevelSRAs(SRACntr projLevelSRACntr)
	{
		SRACntr sRACntr = m_serverLevelSRADoc.GetSRACntr();
		bool flag = true;
		for (int i = 0; i < projLevelSRACntr.NumHelems(); i++)
		{
			AssnNode node = projLevelSRACntr.GetNode(i);
			if (!node.fdeleted)
			{
				flag = SubtractSRA(sRACntr, projLevelSRACntr, node);
				if (!flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	private bool AddProjectLevelSRAs(ProjectLevelSRACntr projLevelSRACntr)
	{
		ServerLevelSRACntr serverLevelSRACntr = (ServerLevelSRACntr)m_serverLevelSRADoc.GetSRACntr();
		bool flag = true;
		if (projLevelSRACntr == null)
		{
			return false;
		}
		for (int i = 0; i < projLevelSRACntr.NumHelems(); i++)
		{
			AssnNode node = projLevelSRACntr.GetNode(i);
			if (!node.fdeleted && projLevelSRACntr.IsNodeDirty(node) && node.wrkTotal != 0.0)
			{
				Guid rscGuid = node.rscGuid;
				if (rscGuid == Guid.Empty)
				{
					flag = false;
					break;
				}
				AssnNode assnNode = GetServerLevelSRA(rscGuid);
				if (assnNode == null)
				{
					assnNode = serverLevelSRACntr.NewSRANode(PSUtility.NewSequentialUid(), rscGuid, serverSRAName);
				}
				RscNode rscNode = m_serverLevelSRADoc.GetRscCntr().FindRscNode(node.rscGuid);
				if (rscNode != null)
				{
					assnNode.bookingType = rscNode.bookingType;
				}
				flag = serverLevelSRACntr.AddAssnToSRA(assnNode, node);
				if (!flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	internal bool ConvertRemainingWorkContourToElapsed(Guid rscGuid)
	{
		SvrDoc svrDoc = new SvrDoc(Guid.Empty, GetResourcePool().dataAccess, null, bUseProjectResources: true);
		svrDoc.fSchedFromStart = true;
		ProjectLevelSRACntr projectLevelSRACntr = new ProjectLevelSRACntr(svrDoc, null);
		projectLevelSRACntr.LoadAllProjectLevelSRAs(rscGuid, includeProposedBookings: true, loadResources: false);
		projectLevelSRACntr.ConvertRemainingWorkContourToElapsed(rscGuid, out var srasToSave, out var srasToDelete);
		if (srasToDelete.Count > 0)
		{
			DeleteSRAs(srasToDelete, rscGuid);
		}
		if (srasToSave.Count > 0)
		{
			SaveSRAs(srasToSave.ToArray());
			return true;
		}
		return false;
	}

	private void DeleteSRAs(IEnumerable<Guid> projUids, Guid rscGuid)
	{
		foreach (Guid projUid in projUids)
		{
			GetResourcePool().dataAccess.DeleteSummaryResourceAssignment(projUid, rscGuid);
		}
	}
}
