using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "7dc6a2b9-95a6-4ce8-8c60-e17ccdc19b1b")]
public abstract class EngagementTimephasedPeriod : PJClientCallable<EngagementUpdateTracker>
{
	internal const string UrlSegment = "GetByStartUrl";

	internal const string StartArgument = "start";

	internal const string SampleRelativeUrl = "GetByStartUrl(start='{yyyy-MM-dd}')";

	private Lazy<Uri> _urlPath;

	internal EngagementTimephasedCollection Collection { get; set; }

	internal EngagementDataSet.EngagementSegmentsRow SegmentRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<EngagementUpdateTracker>.MergeIds(Collection.Engagement.ObjectId, Collection.Start, Collection.End, (int)Collection.TimeScale, (int)Collection.ContourType, Start);

	[ClientCallableProperty]
	public DateTime Start => SegmentRow.SEGMENT_START_DATE;

	[ClientCallableProperty]
	public DateTime End => SegmentRow.SEGMENT_FINISH_DATE;

	[ClientCallableProperty]
	public string Work
	{
		get
		{
			return FormatWork(WorkBase);
		}
		set
		{
			TryParseWork(value, out var work);
			WorkBase = work;
		}
	}

	[ClientCallableProperty]
	public double MaxUnits
	{
		get
		{
			return (double)SegmentRow.SEGMENT_MAX_UNITS / 10000.0;
		}
		set
		{
			SegmentRow.SEGMENT_MAX_UNITS = (decimal)value * 10000m;
			AddPropertyChange(EngagementTimephasedUpdateType.Units, (double)SegmentRow.SEGMENT_MAX_UNITS);
		}
	}

	internal IWork WorkBase
	{
		get
		{
			WorkConverter.Work work = new WorkConverter.Work();
			work.Value = (double)SegmentRow.SEGMENT_WORK;
			work.Format = base.Converter.Work.DefaultFormat;
			return work;
		}
		set
		{
			SegmentRow.SEGMENT_WORK = ((value == null) ? 0m : ((decimal)value.Value));
			AddPropertyChange(EngagementTimephasedUpdateType.Work, (double)SegmentRow.SEGMENT_WORK);
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan WorkTimeSpan
	{
		get
		{
			IWork workBase = WorkBase;
			if (workBase == null)
			{
				return TimeSpan.FromMilliseconds(0.0);
			}
			return TimeSpan.FromMilliseconds(60.0 * workBase.Value);
		}
		set
		{
			IWork workBase = null;
			if (value != default(TimeSpan))
			{
				WorkConverter.Work work = new WorkConverter.Work();
				work.Value = value.TotalMilliseconds / 60.0;
				work.Format = base.Converter.Work.DefaultFormat;
				workBase = work;
			}
			WorkBase = workBase;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public long WorkMilliseconds
	{
		get
		{
			return (long)WorkTimeSpan.TotalMilliseconds;
		}
		set
		{
			WorkTimeSpan = TimeSpan.FromMilliseconds(value);
		}
	}

	protected EngagementTimephasedPeriod()
		: this(null)
	{
	}

	protected EngagementTimephasedPeriod(TextConverter overrideConverter)
		: base(overrideConverter)
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}({2}='{3}')", Collection.UrlPath, "GetByStartUrl", "start", PJClientCallable<EngagementUpdateTracker>.DateToString(Start)), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void RESTfulUpdate()
	{
		Collection.Engagement.RESTfulUpdate();
	}

	public new void AddUpdate(TrackedUpdate update)
	{
		Collection.AddUpdate(update);
	}

	private void AddPropertyChange(EngagementTimephasedUpdateType type, double value)
	{
		EngagementTimephasedUpdate engagementTimephasedUpdate = new EngagementTimephasedUpdate();
		engagementTimephasedUpdate.Start = SegmentRow.SEGMENT_START_DATE;
		engagementTimephasedUpdate.End = SegmentRow.SEGMENT_FINISH_DATE;
		engagementTimephasedUpdate.UpdateType = type;
		engagementTimephasedUpdate.Value = value;
		EngagementTimephasedUpdate update = engagementTimephasedUpdate;
		AddUpdate(update);
	}
}
