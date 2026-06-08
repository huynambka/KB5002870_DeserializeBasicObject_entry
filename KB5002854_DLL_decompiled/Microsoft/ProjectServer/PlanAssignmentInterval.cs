using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "5B910C05-3979-4777-BE8B-32CAEF97537C", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(PlanAssignmentIntervalObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments('{assignmentid}')/Intervals('{yyyy-MM-dd}')")]
public class PlanAssignmentInterval : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments('{assignmentid}')/Intervals('{yyyy-MM-dd}')";

	private Lazy<Uri> _urlPath;

	internal PlanAssignmentIntervalCollection Collection { get; set; }

	internal ResourcePlanDataSet PlanData { get; set; }

	internal ResourcePlanDataSet.DatesRow IntervalRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(Collection.Assignment.ObjectId, Start);

	[ClientCallableProperty]
	public string Name => IntervalRow.IntervalName;

	[ClientCallableProperty]
	public DateTime Start => IntervalRow.StartDate;

	[ClientCallableProperty]
	public DateTime End => IntervalRow.EndDate;

	private IDuration DurationBase
	{
		get
		{
			if (Collection.Assignment.AssignmentRow.IsNull(Name))
			{
				return null;
			}
			return CreateDuration(Collection.Assignment.AssignmentRow.GetValue<int>(Name), clearEstimated: false);
		}
		set
		{
			if (value != null)
			{
				Collection.Assignment.AssignmentRow[Name] = value.Value;
			}
		}
	}

	[ClientCallableProperty]
	public string Duration
	{
		get
		{
			return FormatDuration(DurationBase);
		}
		set
		{
			TryParseDuration(value, out var duration);
			DurationBase = duration;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
	public TimeSpan DurationTimeSpan
	{
		get
		{
			IDuration durationBase = DurationBase;
			if (durationBase == null)
			{
				return default(TimeSpan);
			}
			return new TimeSpan(0, 0, 0, 6 * durationBase.Value);
		}
		set
		{
			IDuration duration = null;
			if (value != default(TimeSpan))
			{
				int value2 = (int)(value.TotalSeconds / 6.0);
				duration = DurationBase;
				if (duration == null)
				{
					duration = CreateDuration(value2, clearEstimated: false);
				}
				else
				{
					duration.Value = value2;
				}
			}
			DurationBase = duration;
		}
	}

	[ClientCallableProperty(ClientLibraryTargets = (ClientLibraryTargets)268435450)]
	public int DurationMilliseconds
	{
		get
		{
			TimeSpan durationTimeSpan = DurationTimeSpan;
			if (durationTimeSpan == default(TimeSpan))
			{
				return 0;
			}
			return (int)durationTimeSpan.TotalMilliseconds;
		}
		set
		{
			TimeSpan durationTimeSpan = default(TimeSpan);
			if (value != 0)
			{
				durationTimeSpan = new TimeSpan(0, 0, 0, 0, value);
			}
			DurationTimeSpan = durationTimeSpan;
		}
	}

	public PlanAssignmentInterval()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2]
		{
			Collection.UrlPath,
			PJClientCallable<UpdateTracker>.DateToString(Start)
		}), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	protected override void ConfigureConverter(TextConverter converter)
	{
		base.ConfigureConverter(converter);
		Collection.Assignment.Collection.ResourcePlanEntity.ProjectEntity.OverrideCurrency(converter);
	}
}
