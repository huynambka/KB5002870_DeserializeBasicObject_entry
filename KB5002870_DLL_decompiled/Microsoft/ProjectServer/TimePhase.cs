using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "DA08F77A-6B33-4F26-91A4-A259405A6461", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(TimePhaseObjectFactory), SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments/GetTimePhaseByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}')")]
public class TimePhase : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments/GetTimePhaseByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}')";

	private Lazy<Uri> _urlPath;

	private Lazy<StatusAssignmentCollection> _timePhased;

	internal StatusAssignmentCollection OriginalCollection { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(OriginalCollection.ResourceEntity.Id, Start, End);

	[ClientCallableProperty(SetProperty = false)]
	public DateTime Start { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public DateTime End { get; internal set; }

	[ClientCallableProperty(Name = "Assignments")]
	public StatusAssignmentCollection Assignments => _timePhased.Value;

	internal TimePhase()
	{
		Func<Uri> valueFactory = () => GetTimePhaseUrl(OriginalCollection, Start, End);
		_urlPath = new Lazy<Uri>(valueFactory);
		_timePhased = new Lazy<StatusAssignmentCollection>(() => StatusAssignmentCollection.CreateFilteredCollection(this));
	}

	private static Uri GetTimePhaseUrl(StatusAssignmentCollection original, DateTime start, DateTime end)
	{
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}({2}='{3}',{4}='{5}')", original.UrlPath.ToString(), "GetTimePhaseByUrl", "start", PJClientCallable<UpdateTracker>.DateToString(start), "end", PJClientCallable<UpdateTracker>.DateToString(end)), UriKind.Relative);
	}
}
