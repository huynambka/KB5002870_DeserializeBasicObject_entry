using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Engagements;

[Serializable]
internal class EngagementContainer : ProjCntr
{
	private bool m_loadingEngagement;

	private Dictionary<Guid, EngagementCalendarFunctionality> _calendarFunctionality = new Dictionary<Guid, EngagementCalendarFunctionality>();

	public bool loadingEngagement
	{
		get
		{
			return m_loadingEngagement;
		}
		set
		{
			m_loadingEngagement = value;
		}
	}

	public EngagementContainer(SvrDoc doc, SvrDoc global)
		: base(doc, global, EngagementConstant.s_rg_engagementproperties, 39, 436207616u)
	{
	}

	public virtual IEngagementData LoadEngagementData(ISvrDataAccess dataAccess, Guid documentGuid, Guid engagementGuid)
	{
		IEngagementData engagementData = null;
		ULS.SendTraceTag(6867041u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Engagement Load. Uid={0}", engagementGuid);
		try
		{
			engagementData = dataAccess.GetDataForEngagement(documentGuid, engagementGuid);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(6867042u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Engagement. Uid={0}", engagementGuid);
			throw;
		}
		if (engagementData == null)
		{
			ULS.SendTraceTag(6867043u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Failed to load the Engagement. Uid={0}", engagementGuid);
		}
		return engagementData;
	}

	internal EngagementCalendarFunctionality GetCalendarFunctionality(Guid resourceGuid)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (!_calendarFunctionality.ContainsKey(resourceGuid))
		{
			CalCntr calCntr = base.doc.GetCalCntr();
			RscCntr rscCntr = base.doc.GetRscCntr();
			RscNode rscNode = rscCntr.FindRscNode(resourceGuid);
			if (rscNode == null)
			{
				ULS.SendTraceTag(8447873u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Cannot find resource.  Uid={0}", resourceGuid);
				throw new InvalidSchedulingDataException("Cannot find resource ", (SchedulingDataTypes)4, resourceGuid);
			}
			BasicCalendar calInfo = calCntr.FindCalNode(rscNode.calGuid).calInfo;
			if (calInfo == null)
			{
				ULS.SendTraceTag(8447874u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistentcy Error: Cannot find calendar for resource.  Resource uid={0} CalendarUid={1}", resourceGuid, rscNode.calGuid);
				throw new InvalidSchedulingDataException("Cannot find calendar ", (SchedulingDataTypes)16, rscNode.calGuid);
			}
			_calendarFunctionality.Add(resourceGuid, new EngagementCalendarFunctionality(calInfo, this, calCntr));
		}
		return _calendarFunctionality[resourceGuid];
	}

	public EngagementNode SetEngagementData(EngagementNode node, IEngagementData data, bool computeContours = true)
	{
		ULS.SendTraceTag(6867072u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Engagement Save. Uid={0}", node.guid);
		node.SetEngagementData(data, GetCalendarFunctionality(data.resourceGuid));
		if (computeContours)
		{
			ComputeContours(node);
		}
		return node;
	}

	public static void ComputeContours(EngagementNode node)
	{
		node.SegmentsToContours();
		node.ContoursToSegments();
	}

	internal static int GetEngagementNodeFromContainer(ProjCntr container, Guid engagementGuid, out EngagementNode node, out bool fDirty)
	{
		node = null;
		fDirty = false;
		if (!(container is EngagementContainer engagementContainer))
		{
			return 134217730;
		}
		node = engagementContainer.FindEngagementNode(engagementGuid);
		if (node == null)
		{
			return 134217761;
		}
		int num = engagementContainer.CheckForResourceErrors(node.resourceGuid);
		if (num != 0)
		{
			return num;
		}
		fDirty = container.IsNodeDirty(node);
		return 0;
	}

	private int CheckForResourceErrors(Guid resourceGuid)
	{
		RscNode rscNode = base.doc.GetRscCntr().FindRscNode(resourceGuid);
		int result = 0;
		if (rscNode == null)
		{
			result = 134234125;
		}
		return result;
	}

	public EngagementNode LoadNode(Guid guid)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(6867074u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "dataAccess is null");
			return null;
		}
		IEngagementData engagementData = LoadEngagementData(dataAccess, base.doc.docGuid, guid);
		if (engagementData == null)
		{
			ULS.SendTraceTag(6867075u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Failed to load Engagement. Uid={0}", guid);
			return null;
		}
		EngagementNode engagementNode = new EngagementNode(engagementData.engagementGuid);
		AddElement(-1, new EngagementHelem(engagementNode));
		engagementNode.fnew = false;
		engagementNode = SetEngagementData(engagementNode, engagementData);
		engagementNode.SetDirtyAll(fset: false);
		return engagementNode;
	}

	public EngagementNode FindEngagementNode(Guid guid)
	{
		EngagementNode engagementNode = (EngagementNode)FindProjNode(guid);
		if (engagementNode == null)
		{
			if (loadingEngagement)
			{
				ULS.ShipAssertTag(6867076u, ULSCat.msoulscat_PS_ProjectOperations, condition: false);
				return null;
			}
			loadingEngagement = true;
			engagementNode = LoadNode(guid);
			loadingEngagement = false;
		}
		return engagementNode;
	}

	public EngagementNode GetNode(int indx)
	{
		return (EngagementNode)GetHelem(indx).node;
	}

	public static EngagementNode InitEngagement(Guid guid)
	{
		return new EngagementNode(guid);
	}

	public EngagementNode CreateEngagement(Guid guid, Guid resourceGuid, Guid projectGuid)
	{
		EngagementNode engagementNode = new EngagementNode(guid, resourceGuid, projectGuid, GetCalendarFunctionality(resourceGuid));
		SetNodeDirty(engagementNode, fDirty: true);
		if (FindProjNode(engagementNode.guid) != null)
		{
			SetProjNode(engagementNode.guid, engagementNode);
		}
		else
		{
			AddElement(-1, new EngagementHelem(engagementNode));
		}
		return engagementNode;
	}

	private int TryGetEngagementNode(Guid engagementGuid, out EngagementNode engagementNode)
	{
		int result = 0;
		engagementNode = FindEngagementNode(engagementGuid);
		if (engagementNode == null)
		{
			return 134217761;
		}
		return result;
	}

	private void TrySetEngagementProperty<T>(EngagementNode node, Func<T> getExistingValue, Action<T> setNewValue, T newValue) where T : IEquatable<T>
	{
		if (node != null && !getExistingValue().Equals(newValue))
		{
			SetNodeDirty(node, fDirty: true);
			setNewValue(newValue);
		}
	}

	internal int SetEngagementGuid(Guid guid, Guid newEngagementGuid)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.guid, delegate(Guid value)
			{
				engagementNode.guid = value;
			}, newEngagementGuid);
		}
		return num;
	}

	internal int SetEngagementName(Guid guid, string newEngagementName)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.engagementName, delegate(string value)
			{
				engagementNode.engagementName = value;
			}, newEngagementName ?? string.Empty);
		}
		return num;
	}

	internal int SetEngagementProjectGuid(Guid guid, Guid newProjectGuid)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.projectGuid, delegate(Guid value)
			{
				engagementNode.projectGuid = value;
			}, newProjectGuid);
		}
		return num;
	}

	internal int SetEngagementProjectName(Guid guid, string newProjectName)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.projectName, delegate(string value)
			{
				engagementNode.projectName = value;
			}, newProjectName);
		}
		return num;
	}

	internal int SetEngagementResourceGuid(Guid guid, Guid resourceGuid, EngagementDataType contourType)
	{
		RscCntr rscCntr = base.doc.GetRscCntr();
		RscNode resourceNode = rscCntr.FindRscNode(resourceGuid);
		EngagementCalendarFunctionality calendarFunctionality = GetCalendarFunctionality(resourceGuid);
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0 && resourceNode != null)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.resourceGuid, delegate(Guid value)
			{
				engagementNode.SetResourceGuid(value, resourceNode.name, calendarFunctionality, contourType);
			}, resourceNode.guid);
		}
		return num;
	}

	internal int SetEngagementResourceName(Guid guid, string resourceName)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.resourceName, delegate(string value)
			{
				engagementNode.resourceName = value;
			}, resourceName);
		}
		return num;
	}

	internal int SetEngagementLastModifiedByResourceGuid(Guid guid, Guid lastModifiedByResourceGuid)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.lastModifiedByResourceGuid, delegate(Guid value)
			{
				engagementNode.lastModifiedByResourceGuid = value;
			}, lastModifiedByResourceGuid);
		}
		return num;
	}

	internal int SetEngagementLastModifiedByResourceName(Guid guid, string lastModifiedByResourceName)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.lastModifiedByResourceName, delegate(string value)
			{
				engagementNode.lastModifiedByResourceName = value;
			}, lastModifiedByResourceName);
		}
		return num;
	}

	internal int SetEngagementSubmitterResourceGuid(Guid guid, Guid submitterResourceGuid)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.submitterResourceGuid, delegate(Guid value)
			{
				engagementNode.submitterResourceGuid = value;
			}, submitterResourceGuid);
		}
		return num;
	}

	internal int SetEngagementSubmitterResourceName(Guid guid, string submitterResourceName)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.submitterResourceName, delegate(string value)
			{
				engagementNode.submitterResourceName = value;
			}, submitterResourceName);
		}
		return num;
	}

	internal int SetEngagementReviewerResourceGuid(Guid guid, Guid reviewerResourceGuid)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.reviewerResourceGuid, delegate(Guid value)
			{
				engagementNode.reviewerResourceGuid = value;
			}, reviewerResourceGuid);
		}
		return num;
	}

	internal int SetEngagementReviewerResourceName(Guid guid, string reviewerResourceName)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.reviewerResourceName, delegate(string value)
			{
				engagementNode.reviewerResourceName = value;
			}, reviewerResourceName);
		}
		return num;
	}

	internal int SetEngagementCreatedDate(Guid guid, DateTime createdDate)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.createdDate, delegate(DateTime value)
			{
				engagementNode.createdDate = value;
			}, createdDate);
		}
		return num;
	}

	internal int SetEngagementSubmittedDate(Guid guid, DateTime submittedDate)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.submittedDate, delegate(DateTime value)
			{
				engagementNode.submittedDate = value;
			}, submittedDate);
		}
		return num;
	}

	internal int SetEngagementReviewedDate(Guid guid, DateTime reviewedDate)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.reviewedDate, delegate(DateTime value)
			{
				engagementNode.reviewedDate = value;
			}, reviewedDate);
		}
		return num;
	}

	internal int SetEngagementLastModifiedDate(Guid guid, DateTime lastModifiedDate)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => engagementNode.lastModifiedDate, delegate(DateTime value)
			{
				engagementNode.lastModifiedDate = value;
			}, lastModifiedDate);
		}
		return num;
	}

	internal int SetEngagementStartDate(Guid guid, EngagementDataType datatype, DateTime newStartDate)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			TrySetEngagementProperty(engagementNode, () => version.StartDate.Date, delegate(DateTime value)
			{
				version.SetStartDate(value.Date);
			}, newStartDate);
		}
		return num;
	}

	internal int SetEngagementFinishDate(Guid guid, EngagementDataType datatype, DateTime newFinishDate)
	{
		EngagementNode engagementNode;
		int hr = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && hr == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			TrySetEngagementProperty(engagementNode, () => version.FinishDate, delegate(DateTime value)
			{
				hr = version.SetFinishDate(EngagementNode.RoundFinishDate(value));
			}, newFinishDate);
		}
		return hr;
	}

	internal int SetEngagementMaxUnits(Guid guid, EngagementDataType datatype, double newMaxUnits)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			TrySetEngagementProperty(engagementNode, () => version.MaxUnits, delegate(double value)
			{
				version.SetMaxUnits(value);
			}, newMaxUnits);
		}
		return num;
	}

	internal int SetEngagementWork(Guid guid, EngagementDataType datatype, double newWork)
	{
		if (newWork < 0.0)
		{
			return 134217750;
		}
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			TrySetEngagementProperty(engagementNode, () => version.Work, delegate(double value)
			{
				version.SetWork(value);
			}, newWork);
		}
		return num;
	}

	internal int SetEngagementStatus(Guid guid, ResourceEngagements.Status status, bool alwaysCopyContour = true)
	{
		if (status == ResourceEngagements.Status.Rejected)
		{
			return 134217739;
		}
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			TrySetEngagementProperty(engagementNode, () => (byte)engagementNode.Status, delegate(byte value)
			{
				engagementNode.SetStatus((ResourceEngagements.Status)value, alwaysCopyContour);
			}, (byte)status);
		}
		return num;
	}

	internal int SetEngagementRevisionCounter(Guid guid, EngagementDataType datatype, int newRevisionCounter)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			TrySetEngagementProperty(engagementNode, () => version.RevisionCounter, delegate(int value)
			{
				version.RevisionCounter = value;
			}, newRevisionCounter);
		}
		return num;
	}

	internal int SetEngagementWorkTable(Guid guid, EngagementDataType datatype, CturWork newContour)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			if (version.Contour != newContour)
			{
				SetNodeDirty(engagementNode, fDirty: true);
				version.Contour = newContour;
				version.ContourToScalars();
			}
		}
		return num;
	}

	internal int SetPeriodEngagementWork(Guid guid, EngagementDataType datatype, DateTime dtStart, DateTime dtEnd, double work)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			SetNodeDirty(engagementNode, fDirty: true);
			num = version.SetPeriodWork(dtStart, dtEnd, work);
		}
		return num;
	}

	internal int SetPeriodEngagementUnits(Guid guid, EngagementDataType datatype, DateTime dtStart, DateTime dtEnd, double units)
	{
		EngagementNode engagementNode;
		int num = TryGetEngagementNode(guid, out engagementNode);
		if (engagementNode != null && num == 0)
		{
			EngagementVersion version = engagementNode.GetVersion(datatype);
			SetNodeDirty(engagementNode, fDirty: true);
			num = version.SetPeriodUnits(dtStart, dtEnd, units);
		}
		return num;
	}

	internal override DateTime GetDateEnd(ProjNode projNode, DateTime dtStart, RelTime durSpan, ContourConst.ExceptionType exceptionType)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (projNode.GetType() == typeof(EngagementNode))
		{
			EngagementNode engagementNode = (EngagementNode)projNode;
			EngagementCalendarFunctionality calendarFunctionality = GetCalendarFunctionality(engagementNode.resourceGuid);
			return calendarFunctionality.GetDateEnd(engagementNode, dtStart, durSpan, engagementNode.GetExceptions(exceptionType));
		}
		throw new InvalidOperationException("Cannot call Engagement calendar operations on non-Engagement nodes.");
	}

	internal override DateTime GetDateStart(ProjNode projNode, DateTime dtEnd, RelTime durSpan, ContourConst.ExceptionType exceptionType)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		VerifyProjNodeIsEngagementNode(projNode);
		EngagementNode engagementNode = (EngagementNode)projNode;
		EngagementCalendarFunctionality calendarFunctionality = GetCalendarFunctionality(engagementNode.resourceGuid);
		return calendarFunctionality.GetDateStart(engagementNode, dtEnd, durSpan, engagementNode.GetExceptions(exceptionType));
	}

	internal override DateTime GetNextStartDate(ProjNode projNode, DateTime dtStart, ContourConst.ExceptionType exceptionType)
	{
		VerifyProjNodeIsEngagementNode(projNode);
		EngagementNode engagementNode = (EngagementNode)projNode;
		EngagementCalendarFunctionality calendarFunctionality = GetCalendarFunctionality(engagementNode.resourceGuid);
		return calendarFunctionality.GetNextStartDate(dtStart, engagementNode.GetExceptions(exceptionType));
	}

	internal override DateTime GetPrevFinishDate(ProjNode projNode, DateTime dtFinish, ContourConst.ExceptionType exceptionType)
	{
		VerifyProjNodeIsEngagementNode(projNode);
		EngagementNode engagementNode = (EngagementNode)projNode;
		EngagementCalendarFunctionality calendarFunctionality = GetCalendarFunctionality(engagementNode.resourceGuid);
		return calendarFunctionality.GetPrevFinishDate(dtFinish, engagementNode.GetExceptions(exceptionType));
	}

	internal override RelTime WorkTimeBetween(ProjNode projNode, DateTime dtStart, DateTime dtFinish, ContourConst.ExceptionType exceptionType)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		VerifyProjNodeIsEngagementNode(projNode);
		EngagementNode engagementNode = (EngagementNode)projNode;
		EngagementCalendarFunctionality calendarFunctionality = GetCalendarFunctionality(engagementNode.resourceGuid);
		return calendarFunctionality.WorkTimeBetween(dtStart, dtFinish, engagementNode.GetExceptions(exceptionType));
	}

	private void VerifyProjNodeIsEngagementNode(ProjNode node)
	{
		if (!(node is EngagementNode))
		{
			throw new InvalidOperationException("Cannot use Engagement calendar functionality on a non-Engagement node.");
		}
	}
}
