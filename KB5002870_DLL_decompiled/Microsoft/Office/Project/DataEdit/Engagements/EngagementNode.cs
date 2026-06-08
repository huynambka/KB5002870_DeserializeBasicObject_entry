using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Engagements;

[Serializable]
internal class EngagementNode : ProjNode, ICloneable
{
	private string m_engagementName;

	private Guid m_projectGuid;

	private string m_projectName;

	private Guid m_resourceGuid;

	private string m_resourceName;

	[NonSerialized]
	private EngagementCalendarFunctionality m_calendarFunctionality;

	private Guid m_lastModifiedByResourceGuid;

	private string m_lastModifiedByResourceName;

	private Guid m_submitterResourceGuid;

	private string m_submitterResourceName;

	private Guid m_reviewerResourceGuid;

	private string m_reviewerResourceName;

	private DateTime m_createdDate;

	private DateTime m_submittedDate;

	private DateTime m_reviewedDate;

	private DateTime m_lastModifiedDate;

	private ResourceEngagements.Status m_status;

	private Dictionary<EngagementDataType, EngagementVersion> engagementVersions;

	public string engagementName
	{
		get
		{
			return m_engagementName;
		}
		set
		{
			SetInternal(2u, ref m_engagementName, value);
		}
	}

	public Guid projectGuid
	{
		get
		{
			return m_projectGuid;
		}
		set
		{
			SetInternal(3u, ref m_projectGuid, value);
		}
	}

	public string projectName
	{
		get
		{
			return m_projectName;
		}
		set
		{
			SetInternal(4u, ref m_projectName, value);
		}
	}

	public Guid resourceGuid
	{
		get
		{
			return m_resourceGuid;
		}
		set
		{
			SetInternal(5u, ref m_resourceGuid, value);
		}
	}

	public string resourceName
	{
		get
		{
			return m_resourceName;
		}
		set
		{
			SetInternal(6u, ref m_resourceName, value);
		}
	}

	internal EngagementCalendarFunctionality CalendarFunctionality
	{
		get
		{
			return m_calendarFunctionality;
		}
		set
		{
			m_calendarFunctionality = value;
		}
	}

	public Guid lastModifiedByResourceGuid
	{
		get
		{
			return m_lastModifiedByResourceGuid;
		}
		set
		{
			SetInternal(7u, ref m_lastModifiedByResourceGuid, value);
		}
	}

	public string lastModifiedByResourceName
	{
		get
		{
			return m_lastModifiedByResourceName;
		}
		set
		{
			SetInternal(8u, ref m_lastModifiedByResourceName, value);
		}
	}

	public Guid submitterResourceGuid
	{
		get
		{
			return m_submitterResourceGuid;
		}
		set
		{
			SetInternal(9u, ref m_submitterResourceGuid, value);
		}
	}

	public string submitterResourceName
	{
		get
		{
			return m_submitterResourceName;
		}
		set
		{
			SetInternal(10u, ref m_submitterResourceName, value);
		}
	}

	public Guid reviewerResourceGuid
	{
		get
		{
			return m_reviewerResourceGuid;
		}
		set
		{
			SetInternal(11u, ref m_reviewerResourceGuid, value);
		}
	}

	public string reviewerResourceName
	{
		get
		{
			return m_reviewerResourceName;
		}
		set
		{
			SetInternal(12u, ref m_reviewerResourceName, value);
		}
	}

	public DateTime createdDate
	{
		get
		{
			return m_createdDate;
		}
		set
		{
			SetInternal(13u, ref m_createdDate, value);
		}
	}

	public DateTime submittedDate
	{
		get
		{
			return m_submittedDate;
		}
		set
		{
			SetInternal(14u, ref m_submittedDate, value);
		}
	}

	public DateTime reviewedDate
	{
		get
		{
			return m_reviewedDate;
		}
		set
		{
			SetInternal(15u, ref m_reviewedDate, value);
		}
	}

	public DateTime lastModifiedDate
	{
		get
		{
			return m_lastModifiedDate;
		}
		set
		{
			SetInternal(16u, ref m_lastModifiedDate, value);
		}
	}

	public ResourceEngagements.Status Status
	{
		get
		{
			return m_status;
		}
		set
		{
			byte target = (byte)m_status;
			SetInternal(29u, ref target, (byte)value);
			m_status = value;
		}
	}

	public EngagementNode(Guid guid)
		: base(8, guid, 39)
	{
		InitializeEngagementVersions();
		Clear();
	}

	public EngagementNode(Guid guid, Guid resourceGuid, Guid projectGuid, EngagementCalendarFunctionality calendar)
		: base(8, guid, 39)
	{
		InitializeEngagementVersions();
		Clear();
		m_projectGuid = projectGuid;
		m_resourceGuid = resourceGuid;
		m_calendarFunctionality = calendar;
	}

	private void InitializeEngagementVersions()
	{
		engagementVersions = new Dictionary<EngagementDataType, EngagementVersion>();
		engagementVersions.Add(EngagementDataType.Draft, new EngagementVersion(this, EngagementDataType.Draft));
		engagementVersions.Add(EngagementDataType.Proposed, new EngagementVersion(this, EngagementDataType.Proposed));
		engagementVersions.Add(EngagementDataType.Committed, new EngagementVersion(this, EngagementDataType.Committed));
	}

	private void ClearAllVersions()
	{
		foreach (EngagementVersion value in engagementVersions.Values)
		{
			value.Clear();
		}
	}

	private void Clear()
	{
		m_engagementName = string.Empty;
		m_projectGuid = Guid.Empty;
		m_projectName = string.Empty;
		m_resourceGuid = Guid.Empty;
		m_resourceName = string.Empty;
		m_lastModifiedByResourceGuid = Guid.Empty;
		m_lastModifiedByResourceName = string.Empty;
		m_submitterResourceGuid = Guid.Empty;
		m_submitterResourceName = string.Empty;
		m_reviewerResourceGuid = Guid.Empty;
		m_reviewerResourceName = string.Empty;
		m_createdDate = WinConst.s_bad_date;
		m_submittedDate = WinConst.s_bad_date;
		m_reviewedDate = WinConst.s_bad_date;
		m_lastModifiedDate = WinConst.s_bad_date;
	}

	internal void SetInternal<T>(uint propertyId, ref T target, T value) where T : IEquatable<T>
	{
		if (!value.Equals(target))
		{
			SetDirty((int)propertyId, fset: true);
			target = value;
		}
	}

	public void SetEngagementData(IEngagementData engagementData, EngagementCalendarFunctionality resourceCalendarFunctionality)
	{
		base.guid = engagementData.engagementGuid;
		m_engagementName = engagementData.engagementName;
		m_projectGuid = engagementData.projectGuid;
		m_projectName = engagementData.projectName;
		m_resourceGuid = engagementData.resourceGuid;
		m_resourceName = engagementData.resourceName;
		m_calendarFunctionality = resourceCalendarFunctionality;
		m_lastModifiedByResourceGuid = engagementData.lastModifiedByResourceGuid;
		m_lastModifiedByResourceName = engagementData.lastModifiedByResourceName;
		m_submitterResourceGuid = engagementData.submitterResourceGuid;
		m_submitterResourceName = engagementData.submitterResourceName;
		m_reviewerResourceGuid = engagementData.reviewerResourceGuid;
		m_reviewerResourceName = engagementData.reviewerResourceName;
		m_createdDate = engagementData.createdDate;
		m_submittedDate = engagementData.submittedDate;
		m_reviewedDate = engagementData.reviewedDate;
		m_lastModifiedDate = engagementData.lastModifiedDate;
		DateTime date = engagementData.draftStartDate.Date;
		DateTime date2 = engagementData.proposedStartDate.Date;
		DateTime date3 = engagementData.committedStartDate.Date;
		DateTime finishDate = RoundFinishDate(engagementData.draftFinishDate);
		DateTime finishDate2 = RoundFinishDate(engagementData.proposedFinishDate);
		DateTime finishDate3 = RoundFinishDate(engagementData.committedFinishDate);
		engagementVersions[EngagementDataType.Draft] = new EngagementVersion(this, EngagementDataType.Draft, date, finishDate, engagementData.draftMaxUnits, engagementData.draftWork, null, engagementData.draftSegments, engagementData.draftRevisionCounter);
		engagementVersions[EngagementDataType.Proposed] = new EngagementVersion(this, EngagementDataType.Proposed, date2, finishDate2, engagementData.proposedMaxUnits, engagementData.proposedWork, null, engagementData.proposedSegments, engagementData.proposedRevisionCounter);
		engagementVersions[EngagementDataType.Committed] = new EngagementVersion(this, EngagementDataType.Committed, date3, finishDate3, engagementData.committedMaxUnits, engagementData.committedWork, null, engagementData.committedSegments, engagementData.committedRevisionCounter);
		m_status = engagementData.status;
		SetDirtyAll(fset: false);
	}

	internal static DateTime RoundFinishDate(DateTime inputDate)
	{
		if (!(inputDate > inputDate.Date))
		{
			return inputDate.Date;
		}
		return inputDate.Date.AddDays(1.0);
	}

	public void GetEngagementData(IEngagementData data)
	{
		data.engagementGuid = base.guid;
		data.engagementName = m_engagementName;
		data.projectGuid = m_projectGuid;
		data.projectName = m_projectName;
		data.resourceGuid = m_resourceGuid;
		data.resourceName = m_resourceName;
		data.lastModifiedByResourceGuid = m_lastModifiedByResourceGuid;
		data.lastModifiedByResourceName = m_lastModifiedByResourceName;
		data.submitterResourceGuid = m_submitterResourceGuid;
		data.submitterResourceName = m_submitterResourceName;
		data.reviewerResourceGuid = m_reviewerResourceGuid;
		data.reviewerResourceName = m_reviewerResourceName;
		data.createdDate = m_createdDate;
		data.submittedDate = m_submittedDate;
		data.reviewedDate = m_reviewedDate;
		data.lastModifiedDate = m_lastModifiedDate;
		data.draftStartDate = engagementVersions[EngagementDataType.Draft].StartDate.Date;
		data.draftFinishDate = RoundFinishDate(engagementVersions[EngagementDataType.Draft].FinishDate);
		data.draftMaxUnits = engagementVersions[EngagementDataType.Draft].MaxUnits;
		data.draftWork = engagementVersions[EngagementDataType.Draft].Work;
		data.proposedStartDate = engagementVersions[EngagementDataType.Proposed].StartDate.Date;
		data.proposedFinishDate = RoundFinishDate(engagementVersions[EngagementDataType.Proposed].FinishDate);
		data.proposedMaxUnits = engagementVersions[EngagementDataType.Proposed].MaxUnits;
		data.proposedWork = engagementVersions[EngagementDataType.Proposed].Work;
		data.committedStartDate = engagementVersions[EngagementDataType.Committed].StartDate.Date;
		data.committedFinishDate = RoundFinishDate(engagementVersions[EngagementDataType.Committed].FinishDate);
		data.committedMaxUnits = engagementVersions[EngagementDataType.Committed].MaxUnits;
		data.committedWork = engagementVersions[EngagementDataType.Committed].Work;
		data.status = m_status;
		data.draftRevisionCounter = engagementVersions[EngagementDataType.Draft].RevisionCounter;
		data.proposedRevisionCounter = engagementVersions[EngagementDataType.Proposed].RevisionCounter;
		data.committedRevisionCounter = engagementVersions[EngagementDataType.Committed].RevisionCounter;
		data.draftSegments = engagementVersions[EngagementDataType.Draft].Segments;
		data.proposedSegments = engagementVersions[EngagementDataType.Proposed].Segments;
		data.committedSegments = engagementVersions[EngagementDataType.Committed].Segments;
		data.proposedCustomContour = engagementVersions[EngagementDataType.Proposed].CustomContour;
		data.committedCustomContour = engagementVersions[EngagementDataType.Committed].CustomContour;
		data.draftCustomContour = engagementVersions[EngagementDataType.Draft].CustomContour;
	}

	public IEngagementData GetEngagementData()
	{
		IEngagementData engagementData = new EngagementData();
		GetEngagementData(engagementData);
		return engagementData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public EngagementNode Clone()
	{
		return (EngagementNode)MemberwiseClone();
	}

	internal void SegmentsToContours()
	{
		foreach (EngagementVersion value in engagementVersions.Values)
		{
			value.SegmentsToContour();
		}
	}

	internal void ContoursToSegments()
	{
		foreach (EngagementVersion value in engagementVersions.Values)
		{
			value.ContourToSegments();
		}
	}

	internal void ScalarsToContours(EngagementCalendarFunctionality calendar)
	{
		foreach (EngagementVersion value in engagementVersions.Values)
		{
			value.ScalarsToContour();
		}
	}

	internal EngagementVersion GetVersion(EngagementDataType dataType)
	{
		if (engagementVersions.ContainsKey(dataType))
		{
			return engagementVersions[dataType];
		}
		throw new InvalidOperationException("Unsupported engagement type");
	}

	internal EngagementVersion GetVersion(ContourConst.ExceptionType exceptionType)
	{
		return exceptionType switch
		{
			ContourConst.ExceptionType.s_exception_type_engagement_draft => engagementVersions[EngagementDataType.Draft], 
			ContourConst.ExceptionType.s_exception_type_engagement_proposed => engagementVersions[EngagementDataType.Proposed], 
			ContourConst.ExceptionType.s_exception_type_engagement_committed => engagementVersions[EngagementDataType.Committed], 
			_ => throw new InvalidOperationException("Unsupported exception type"), 
		};
	}

	internal ContourExceptions GetExceptions(ContourConst.ExceptionType exceptionType)
	{
		if (exceptionType == ContourConst.ExceptionType.s_exception_type_none)
		{
			return new ContourExceptions();
		}
		return GetVersion(exceptionType).Exceptions;
	}

	internal void SetResourceGuid(Guid newResourceGuid, string newResourceName, EngagementCalendarFunctionality calendar, EngagementDataType contourType)
	{
		EngagementVersion engagementVersion = engagementVersions[contourType];
		resourceGuid = newResourceGuid;
		resourceName = newResourceName;
		CalendarFunctionality = calendar;
		if (engagementVersion.Segments.Count > 0)
		{
			DateTime date = engagementVersion.StartDate.Date;
			DateTime finishDate = RoundFinishDate(engagementVersion.FinishDate);
			double maxUnits = engagementVersion.MaxUnits;
			engagementVersion.SetStartDate(date);
			engagementVersion.SetFinishDate(finishDate);
			engagementVersion.SetMaxUnits(maxUnits);
		}
	}

	internal void SetStatus(ResourceEngagements.Status newStatus, bool alwaysCopyContour)
	{
		ResourceEngagements.Status status = Status;
		Status = newStatus;
		EngagementVersion version = GetVersion(EngagementDataType.Draft);
		EngagementVersion version2 = GetVersion(EngagementDataType.Proposed);
		EngagementVersion version3 = GetVersion(EngagementDataType.Committed);
		bool flag = version2.Segments.Count == 0 || alwaysCopyContour;
		bool flag2 = version3.Segments.Count == 0 || alwaysCopyContour;
		if (Status == ResourceEngagements.Status.Proposed && flag)
		{
			version2.ImportSegmentsFrom(version);
		}
		else if (Status == ResourceEngagements.Status.Committed && flag2)
		{
			if (status == ResourceEngagements.Status.Draft)
			{
				version2.ImportSegmentsFrom(version);
			}
			version3.ImportSegmentsFrom(version2);
		}
	}
}
