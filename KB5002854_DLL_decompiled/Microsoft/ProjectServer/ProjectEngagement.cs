using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "debf2fbc-2734-4861-84cc-ea172ee123b4", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(ProjectEngagementObjectFactory), PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')")]
public class ProjectEngagement : Engagement
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')";

	private Dictionary<string, ProjectEngagementTimephasedCollection> _timephasedCollectionCache = new Dictionary<string, ProjectEngagementTimephasedCollection>();

	internal ProjectEngagementCollection Collection { get; set; }

	internal override string ObjectId => PJClientCallable<EngagementUpdateTracker>.MergeIds(Collection.ProjectEntity.ClientId, base.ClientId);

	[ClientCallableProperty]
	public bool HasUnsubmittedChanges => base.EngagementRow.DRAFT_REV_COUNTER > base.EngagementRow.PROPOSED_REV_COUNTER;

	[ClientCallableProperty]
	public override Project Project => Collection.ProjectEntity;

	public override bool TimephasedEditsOnly
	{
		get
		{
			if (!base.EngagementRow.IsEGMT_DRAFT_CUSTOM_CONTOURNull())
			{
				return base.EngagementRow.EGMT_DRAFT_CUSTOM_CONTOUR;
			}
			return false;
		}
	}

	protected override EngagementCollection EngagementCollection => Collection;

	[ClientCallableProperty]
	public DateTime ApprovedFinish
	{
		get
		{
			if (!base.EngagementRow.IsCOMMITTED_FINISH_DATENull())
			{
				return base.EngagementRow.COMMITTED_FINISH_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double ApprovedMaxUnits
	{
		get
		{
			if (!base.EngagementRow.IsCOMMITTED_MAX_UNITSNull())
			{
				return (double)(base.EngagementRow.COMMITTED_MAX_UNITS / 10000m);
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public DateTime ApprovedStart
	{
		get
		{
			if (!base.EngagementRow.IsCOMMITTED_START_DATENull())
			{
				return base.EngagementRow.COMMITTED_START_DATE;
			}
			return default(DateTime);
		}
	}

	protected IWork ApprovedWorkBase
	{
		get
		{
			if (base.EngagementRow.IsCOMMITTED_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)base.EngagementRow.COMMITTED_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan ApprovedWorkTimeSpan
	{
		get
		{
			IWork approvedWorkBase = ApprovedWorkBase;
			if (approvedWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * approvedWorkBase.Value);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public long ApprovedWorkMilliseconds
	{
		get
		{
			TimeSpan approvedWorkTimeSpan = ApprovedWorkTimeSpan;
			if (approvedWorkTimeSpan == default(TimeSpan))
			{
				return 0L;
			}
			return (long)approvedWorkTimeSpan.TotalMilliseconds;
		}
	}

	[ClientCallableProperty]
	public string ApprovedWork => FormatWork(ApprovedWorkBase);

	[ClientCallableProperty]
	public DateTime RequestedFinish
	{
		get
		{
			if (!base.EngagementRow.IsDRAFT_FINISH_DATENull())
			{
				return base.EngagementRow.DRAFT_FINISH_DATE;
			}
			return default(DateTime);
		}
		set
		{
			base.EngagementRow.DRAFT_FINISH_DATE = value;
			DateTime? newValue = (base.EngagementRow.IsDRAFT_FINISH_DATENull() ? ((DateTime?)null) : new DateTime?(base.EngagementRow.DRAFT_FINISH_DATE));
			AddPropertyUpdate("DRAFT_FINISH_DATE", newValue);
		}
	}

	[ClientCallableProperty]
	public double RequestedMaxUnits
	{
		get
		{
			if (!base.EngagementRow.IsDRAFT_MAX_UNITSNull())
			{
				return (double)(base.EngagementRow.DRAFT_MAX_UNITS / 10000m);
			}
			return 0.0;
		}
		set
		{
			base.EngagementRow.DRAFT_MAX_UNITS = (decimal)(value * 10000.0);
			decimal? newValue = (base.EngagementRow.IsDRAFT_MAX_UNITSNull() ? ((decimal?)null) : new decimal?(base.EngagementRow.DRAFT_MAX_UNITS));
			AddPropertyUpdate("DRAFT_MAX_UNITS", newValue);
		}
	}

	[ClientCallableProperty]
	public DateTime RequestedStart
	{
		get
		{
			if (!base.EngagementRow.IsDRAFT_START_DATENull())
			{
				return base.EngagementRow.DRAFT_START_DATE;
			}
			return default(DateTime);
		}
		set
		{
			base.EngagementRow.DRAFT_START_DATE = value;
			DateTime? newValue = (base.EngagementRow.IsDRAFT_START_DATENull() ? ((DateTime?)null) : new DateTime?(base.EngagementRow.DRAFT_START_DATE));
			AddPropertyUpdate("DRAFT_START_DATE", newValue);
		}
	}

	protected IWork RequestedWorkBase
	{
		get
		{
			if (base.EngagementRow.IsDRAFT_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)base.EngagementRow.DRAFT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			if (value == null)
			{
				base.EngagementRow.SetDRAFT_WORKNull();
			}
			else
			{
				base.EngagementRow.DRAFT_WORK = (decimal)value.Value;
			}
			decimal? newValue = (base.EngagementRow.IsDRAFT_WORKNull() ? ((decimal?)null) : new decimal?(base.EngagementRow.DRAFT_WORK));
			AddPropertyUpdate("DRAFT_WORK", newValue);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan RequestedWorkTimeSpan
	{
		get
		{
			IWork requestedWorkBase = RequestedWorkBase;
			if (requestedWorkBase == null)
			{
				return default(TimeSpan);
			}
			return TimeSpan.FromMilliseconds(60.0 * requestedWorkBase.Value);
		}
		set
		{
			IWork requestedWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				requestedWorkBase = work;
			}
			RequestedWorkBase = requestedWorkBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public long RequestedWorkMilliseconds
	{
		get
		{
			TimeSpan requestedWorkTimeSpan = RequestedWorkTimeSpan;
			if (requestedWorkTimeSpan == default(TimeSpan))
			{
				return 0L;
			}
			return (long)requestedWorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan requestedWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				requestedWorkTimeSpan = TimeSpan.FromMilliseconds(value);
			}
			RequestedWorkTimeSpan = requestedWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string RequestedWork
	{
		get
		{
			return FormatWork(RequestedWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			RequestedWorkBase = work;
		}
	}

	internal ProjectEngagement()
		: this(null)
	{
	}

	internal ProjectEngagement(TextConverter overrideConverter)
		: base(overrideConverter)
	{
	}

	[ClientCallableMethod]
	public void DeleteObject()
	{
		if (Collection.Remove(this) && RESTfulOperationContext.Current != null)
		{
			Collection.Update();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The start and end parameters must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The scale parameter must be a value from the TimeScale enumeration.", ErrorType = typeof(PJClientCallableException), ErrorCode = 30008)]
	[ClientCallableMethod(Name = "GetTimephasedByUrl", OperationType = OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public ProjectEngagementTimephasedCollection GetTimephased([ClientCallableParameter(Name = "start", RESTfulParameterSource = RESTfulParameterSource.Path)] string start, [ClientCallableParameter(Name = "end", RESTfulParameterSource = RESTfulParameterSource.Path)] string end, [ClientCallableParameter(Name = "scale", RESTfulParameterSource = RESTfulParameterSource.Path)] string scale, [ClientCallableParameter(Name = "contourType", RESTfulParameterSource = RESTfulParameterSource.Path)] string contourType)
	{
		if (!PJClientCallable<EngagementUpdateTracker>.TryParseDate(start, out var result) || !PJClientCallable<EngagementUpdateTracker>.TryParseDate(end, out var result2))
		{
			throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
		}
		if (!Enum.TryParse<TimeScaleClass.TimeScale>(scale, ignoreCase: true, out var result3))
		{
			throw new PJClientCallableException(PSErrorID.ResourcePlanInvalidTimescale);
		}
		if (!Enum.TryParse<EngagementContourType>(contourType, out var result4))
		{
			IEnumerable<string> values = new EngagementContourType[3]
			{
				EngagementContourType.Draft,
				EngagementContourType.Proposed,
				EngagementContourType.Approved
			}.Select((EngagementContourType s) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { s }));
			string message = string.Format(CultureInfo.InvariantCulture, "{0} is not a valid value for {1}. Valid values are {2}", new object[3]
			{
				contourType,
				"contourType",
				string.Join(", ", values)
			});
			throw new PJClientCallableException(message, new ArgumentException(message, "contourType"));
		}
		return GetTimephased(result, result2, result3, result4);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ProjectEngagementTimephasedCollection GetTimephased(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType)
	{
		string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", start.Date.Ticks, end.Date.Ticks, (int)timescale, (int)contourType);
		if (!_timephasedCollectionCache.TryGetValue(key, out var value))
		{
			value = GetTimephasedCollection(start, end, timescale, contourType);
			_timephasedCollectionCache[key] = value;
		}
		return value;
	}

	internal virtual ProjectEngagementTimephasedCollection GetTimephasedCollection(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType)
	{
		return new ProjectEngagementTimephasedCollection(this, start, end, timescale, contourType);
	}

	internal override EngagementCommentCollection InitCommentCollection()
	{
		ProjectEngagementCommentCollection projectEngagementCommentCollection = new ProjectEngagementCommentCollection();
		projectEngagementCommentCollection.Engagement = this;
		return projectEngagementCommentCollection;
	}
}
