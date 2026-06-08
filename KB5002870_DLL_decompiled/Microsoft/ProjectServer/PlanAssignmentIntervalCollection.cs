using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "E7218C7F-92DE-4AC6-AC89-9E89BB9B78D7", CollectionChildItemType = typeof(PlanAssignmentInterval), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments('{assignmentid}')/Intervals")]
public class PlanAssignmentIntervalCollection : PJClientCallable, IEnumerable<PlanAssignmentInterval>, IEnumerable
{
	internal const string UrlSegment = "Intervals";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/GetResourcePlanByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}')/Assignments('{assignmentid}')/Intervals";

	private Lazy<Uri> _urlPath;

	private Lazy<Dictionary<DateTime, PlanAssignmentInterval>> _intervals;

	internal PlanAssignment Assignment { get; set; }

	internal ResourcePlanDataSet PlanData { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal PlanAssignmentIntervalCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Assignment.UrlPath, "Intervals" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_intervals = new Lazy<Dictionary<DateTime, PlanAssignmentInterval>>(() => (from r in PlanData.Dates.OfType<ResourcePlanDataSet.DatesRow>()
			where !Assignment.AssignmentRow.IsNull(r.IntervalName)
			select CreateInterval(r)).ToDictionary((PlanAssignmentInterval i) => i.IntervalRow.StartDate.Date));
	}

	protected PlanAssignmentInterval CreateInterval(ResourcePlanDataSet.DatesRow row)
	{
		PlanAssignmentInterval planAssignmentInterval = new PlanAssignmentInterval();
		planAssignmentInterval.Collection = this;
		planAssignmentInterval.PlanData = PlanData;
		planAssignmentInterval.IntervalRow = row;
		return planAssignmentInterval;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PlanAssignmentInterval GetById(string id)
	{
		if (PJClientCallable<UpdateTracker>.TryParseDate(id, out var result))
		{
			return GetByStart(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read)]
	public PlanAssignmentInterval GetByStart(DateTime start)
	{
		PlanAssignmentInterval value = null;
		_intervals.Value.TryGetValue(start, out value);
		return value;
	}

	public IEnumerator<PlanAssignmentInterval> GetEnumerator()
	{
		return _intervals.Value.Values.OrderBy((PlanAssignmentInterval i) => i.Start).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
