using System;
using System.Data;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

[Serializable]
internal class SRACntr : AssnCntr
{
	internal SRACntr(SvrDoc doc, SvrDoc global)
		: base(doc, global)
	{
	}

	public AssnNode NewSRANode(Guid assnGuid, Guid rscGuid, string name)
	{
		AssnNode assnNode = new AssnNode(assnGuid);
		assnNode.taskGuid = Guid.Empty;
		assnNode.rscGuid = rscGuid;
		assnNode.name = name;
		assnNode.fIsNew = true;
		assnNode.revisionCounter = 0;
		AssnHelem helem = new AssnHelem(assnNode);
		AddElement(-1, helem);
		return assnNode;
	}

	public void ClearSRANode(AssnNode sraNode)
	{
		string name = sraNode.name;
		Guid rscGuid = sraNode.rscGuid;
		int revisionCounter = sraNode.revisionCounter;
		short bookingType = sraNode.bookingType;
		bool fIsNew = sraNode.fIsNew;
		sraNode.ClearAssn();
		sraNode.name = name;
		sraNode.rscGuid = rscGuid;
		sraNode.revisionCounter = revisionCounter;
		sraNode.fIsNew = fIsNew;
		sraNode.bookingType = bookingType;
		sraNode.dtStart = WinConst.s_max_date;
		sraNode.dtFinish = WinConst.s_min_date;
		SetNodeDirty(sraNode, fDirty: true);
	}

	public virtual bool CreateOneSRA(SvrDoc[] docs, RscNode rscNode, AssnNode sraNode, SRATimephasedData sraTimePhasedData)
	{
		return false;
	}

	public Guid LoadSRA(Guid rscGuid)
	{
		Guid[] array = new Guid[1] { base.doc.dataAccess.GetSummaryResourceAssignmentUid(base.doc.docGuid, rscGuid) };
		if (array[0] != Guid.Empty)
		{
			LoadSRAs(array);
			return array[0];
		}
		return Guid.Empty;
	}

	public Guid[] LoadSRA(Guid[] rscGuidList)
	{
		DataSet summaryResourceAssignmentUids = base.doc.dataAccess.GetSummaryResourceAssignmentUids(base.doc.docGuid, rscGuidList);
		if (summaryResourceAssignmentUids == null || summaryResourceAssignmentUids.Tables == null)
		{
			return null;
		}
		int count = summaryResourceAssignmentUids.Tables[0].Rows.Count;
		if (count > 0)
		{
			Guid[] array = new Guid[count];
			for (int i = 0; i < count; i++)
			{
				ref Guid reference = ref array[i];
				reference = (Guid)summaryResourceAssignmentUids.Tables[0].Rows[i]["ASSN_UID"];
			}
			LoadSRAs(array);
			return array;
		}
		return null;
	}

	public Guid[] LoadAllProjectLevelSRAs(Guid rscGuid, bool includeProposedBookings, bool loadResources)
	{
		Guid[] allProjectLevelSummaryResourceAssignmentsForResource = base.doc.dataAccess.GetAllProjectLevelSummaryResourceAssignmentsForResource(rscGuid, includeProposedBookings);
		if (allProjectLevelSummaryResourceAssignmentsForResource != null)
		{
			LoadSRAs(allProjectLevelSummaryResourceAssignmentsForResource, loadResources);
		}
		return allProjectLevelSummaryResourceAssignmentsForResource;
	}

	public void DeleteOldSRAs(Guid[] rscGuids)
	{
		Guid docGuid = base.doc.docGuid;
		if (rscGuids == null)
		{
			base.doc.dataAccess.DeleteSummaryResourceAssignment(docGuid, Guid.Empty);
			return;
		}
		for (int i = 0; i < rscGuids.Length; i++)
		{
			base.doc.dataAccess.DeleteSummaryResourceAssignment(docGuid, rscGuids[i]);
		}
	}

	private void LoadSRAs(Guid[] sraGuids)
	{
		LoadSRAs(sraGuids, loadResources: true);
	}

	private void LoadSRAs(Guid[] sraGuids, bool loadResources)
	{
		for (int i = 0; i < sraGuids.Length; i++)
		{
			AssnNode assnNode = FindAssnNode(sraGuids[i]);
			if (assnNode != null && loadResources)
			{
				RscNode rscNode = (RscNode)base.doc.GetRscCntr().FindProjNode(assnNode.rscGuid);
				if (rscNode == null)
				{
					base.doc.GetRscCntr().FindRscNode(assnNode.rscGuid);
				}
			}
		}
	}

	public virtual IAssnData GetSRAToSave()
	{
		if (NumHelems() == 0)
		{
			return null;
		}
		if (NumHelems() > 1)
		{
			return null;
		}
		AssnNode node = GetNode(0);
		if (!IsNodeDirty(node))
		{
			return null;
		}
		IAssnData assnData = node.GetAssnData();
		assnData.projGuid = base.doc.docGuid;
		return assnData;
	}

	protected void SetSRADateAndWorkFromContours(AssnNode sraNode)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (sraNode.remainingWorkContour != null && ((Int64Contour)sraNode.remainingWorkContour).SegmentCount > 0)
		{
			Int64ContourSegment val = ((Int64Contour)sraNode.remainingWorkContour).Segment(0);
			RelTime val2 = ((val.Value == 0) ? val.Duration : RelTime.Zero);
			sraNode.dtStart = SRAHelperClass.BaseSraDate.Add(((RelTime)(ref val2)).ToTimeSpan());
			RelTime totalDuration = sraNode.remainingWorkContour.TotalDuration;
			sraNode.dtFinish = SRAHelperClass.BaseSraDate.Add(((RelTime)(ref totalDuration)).ToTimeSpan());
		}
		else
		{
			sraNode.dtStart = WinConst.s_bad_date;
			sraNode.dtFinish = WinConst.s_bad_date;
		}
		sraNode.wrkActualOvtForSRA = ((sraNode.actualOvtWorkContourForSRA == null) ? 0.0 : sraNode.actualOvtWorkContourForSRA.TotalValue);
		sraNode.wrkActualForSRA = ((sraNode.actualWorkContourForSRA == null) ? 0.0 : sraNode.actualWorkContourForSRA.TotalValue);
		double wrkTotal = (sraNode.wrkRemaining = ((sraNode.remainingWorkContour == null) ? 0.0 : sraNode.remainingWorkContour.TotalValue));
		sraNode.wrkTotal = wrkTotal;
		if (sraNode.wrkActual < 0.0 || sraNode.wrkActualForSRA < 0.0 || sraNode.wrkActualOvt < 0.0 || sraNode.wrkActualOvtForSRA < 0.0 || sraNode.wrkRemaining < 0.0 || sraNode.wrkTotal < 0.0)
		{
			ULS.SendTraceTag(19214415u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.High, "Node Consistency: Negative scalar values observed. [WrkActual={0}][WrkActualForSra={1}][WrkActualOvt={2}][WrkActualOvtForSra={3}][WrkRemaining={4}][WrkTotal={5}][AssignmentGuid={6}][ResourceGuid={7}][ProjectGuid={8}][Start={9}][Stop={10}][Finish={11}]", sraNode.wrkActual, sraNode.wrkActualForSRA, sraNode.wrkActualOvt, sraNode.wrkActualOvtForSRA, sraNode.wrkRemaining, sraNode.wrkTotal, sraNode.guid, sraNode.rscGuid, sraNode.projGuid, sraNode.dtStart, sraNode.dtStop, sraNode.dtFinish);
		}
	}

	public override bool IsSRA(AssnNode assnNode)
	{
		return true;
	}
}
