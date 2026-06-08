using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "2771f059-48ad-4278-85e6-c3af69f8756b", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", ObjectVersionPropertyName = "ObjectVersion", FactoryType = typeof(ResourceEngagementObjectFactory), PutUpdateMethodClientName = "RESTfulUpdate", PatchUpdateMethodClientName = "RESTfulUpdate", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')")]
public class ResourceEngagement : Engagement
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')";

	private Dictionary<string, ResourceEngagementTimephasedCollection> _timephasedCollectionCache = new Dictionary<string, ResourceEngagementTimephasedCollection>();

	internal ResourceEngagementCollection Collection { get; set; }

	internal override string ObjectId => PJClientCallable<EngagementUpdateTracker>.MergeIds(Collection.ResourceEntity.ClientId, base.ClientId);

	public override EnterpriseResource Resource
	{
		get
		{
			if (!(Collection.ResourceEntity.Id == base.EngagementRow.RES_UID))
			{
				return base.Resource;
			}
			return Collection.ResourceEntity;
		}
		set
		{
			base.Resource = value;
		}
	}

	public override bool TimephasedEditsOnly
	{
		get
		{
			if (!base.EngagementRow.IsEGMT_COMMITTED_CUSTOM_CONTOURNull())
			{
				return base.EngagementRow.EGMT_COMMITTED_CUSTOM_CONTOUR;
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
		set
		{
			base.EngagementRow.COMMITTED_FINISH_DATE = value;
			DateTime? newValue = (base.EngagementRow.IsCOMMITTED_FINISH_DATENull() ? ((DateTime?)null) : new DateTime?(base.EngagementRow.COMMITTED_FINISH_DATE));
			AddPropertyUpdate("COMMITTED_FINISH_DATE", newValue);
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
		set
		{
			base.EngagementRow.COMMITTED_MAX_UNITS = (decimal)(value * 10000.0);
			decimal? newValue = (base.EngagementRow.IsCOMMITTED_MAX_UNITSNull() ? ((decimal?)null) : new decimal?(base.EngagementRow.COMMITTED_MAX_UNITS));
			AddPropertyUpdate("COMMITTED_MAX_UNITS", newValue);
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
		set
		{
			base.EngagementRow.COMMITTED_START_DATE = value;
			DateTime? newValue = (base.EngagementRow.IsCOMMITTED_START_DATENull() ? ((DateTime?)null) : new DateTime?(base.EngagementRow.COMMITTED_START_DATE));
			AddPropertyUpdate("COMMITTED_START_DATE", newValue);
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
		set
		{
			if (value == null)
			{
				base.EngagementRow.SetCOMMITTED_WORKNull();
			}
			else
			{
				base.EngagementRow.COMMITTED_WORK = (decimal)value.Value;
			}
			decimal? newValue = (base.EngagementRow.IsCOMMITTED_WORKNull() ? ((decimal?)null) : new decimal?(base.EngagementRow.COMMITTED_WORK));
			AddPropertyUpdate("COMMITTED_WORK", newValue);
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
		set
		{
			IWork approvedWorkBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				approvedWorkBase = work;
			}
			ApprovedWorkBase = approvedWorkBase;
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
		set
		{
			TimeSpan approvedWorkTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				approvedWorkTimeSpan = TimeSpan.FromMilliseconds(value);
			}
			ApprovedWorkTimeSpan = approvedWorkTimeSpan;
		}
	}

	[ClientCallableProperty]
	public string ApprovedWork
	{
		get
		{
			return FormatWork(ApprovedWorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			ApprovedWorkBase = work;
		}
	}

	[ClientCallableProperty]
	public DateTime RequestedFinish
	{
		get
		{
			if (!base.EngagementRow.IsPROPOSED_FINISH_DATENull())
			{
				return base.EngagementRow.PROPOSED_FINISH_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	public double RequestedMaxUnits
	{
		get
		{
			if (!base.EngagementRow.IsPROPOSED_MAX_UNITSNull())
			{
				return (double)(base.EngagementRow.PROPOSED_MAX_UNITS / 10000m);
			}
			return 0.0;
		}
	}

	[ClientCallableProperty]
	public DateTime RequestedStart
	{
		get
		{
			if (!base.EngagementRow.IsPROPOSED_START_DATENull())
			{
				return base.EngagementRow.PROPOSED_START_DATE;
			}
			return default(DateTime);
		}
	}

	protected IWork RequestedWorkBase
	{
		get
		{
			if (base.EngagementRow.IsPROPOSED_WORKNull())
			{
				return null;
			}
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)base.EngagementRow.PROPOSED_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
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
	}

	[ClientCallableProperty]
	public string RequestedWork => FormatWork(RequestedWorkBase);

	internal ResourceEngagement()
		: this(null)
	{
	}

	internal ResourceEngagement(TextConverter overrideConverter)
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
	public ResourceEngagementTimephasedCollection GetTimephased([ClientCallableParameter(Name = "start", RESTfulParameterSource = RESTfulParameterSource.Path)] string start, [ClientCallableParameter(Name = "end", RESTfulParameterSource = RESTfulParameterSource.Path)] string end, [ClientCallableParameter(Name = "scale", RESTfulParameterSource = RESTfulParameterSource.Path)] string scale, [ClientCallableParameter(Name = "contourType", RESTfulParameterSource = RESTfulParameterSource.Path)] string contourType)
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
			IEnumerable<string> values = new EngagementContourType[2]
			{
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
	public ResourceEngagementTimephasedCollection GetTimephased(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType)
	{
		if (contourType == EngagementContourType.Draft)
		{
			throw new PJClientCallableException("Approver cannot access draft contour data.");
		}
		string key = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}:{3}", start.Date.Ticks, end.Date.Ticks, (int)timescale, (int)contourType);
		if (!_timephasedCollectionCache.TryGetValue(key, out var value))
		{
			value = (_timephasedCollectionCache[key] = GetTimephasedCollection(start, end, timescale, contourType));
		}
		return value;
	}

	internal virtual ResourceEngagementTimephasedCollection GetTimephasedCollection(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType)
	{
		return new ResourceEngagementTimephasedCollection(this, start, end, timescale, contourType);
	}

	internal override EngagementCommentCollection InitCommentCollection()
	{
		ResourceEngagementCommentCollection resourceEngagementCommentCollection = new ResourceEngagementCommentCollection();
		resourceEngagementCommentCollection.Engagement = this;
		return resourceEngagementCommentCollection;
	}
}
