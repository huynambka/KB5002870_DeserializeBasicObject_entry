using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "93368F3B-BF66-4EB6-89CB-B0118F42D4B0", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(EventObjectFactory), ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "{apiroot}/ProjectServer/Events({id})")]
public class Event : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Events({id})";

	private Lazy<Uri> _urlPath;

	internal EventsDataSet EventData { get; set; }

	internal EventsDataSet.EventRow EventRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => Id.ToString(CultureInfo.InvariantCulture);

	[ClientCallableProperty(SetProperty = false)]
	public int Id { get; internal set; }

	[ClientCallableProperty]
	public string SourceName
	{
		get
		{
			return EventRow.SourceName;
		}
		set
		{
			EventRow.SourceName = value;
		}
	}

	[ClientCallableProperty]
	public string EventName
	{
		get
		{
			return EventRow.EventName;
		}
		set
		{
			EventRow.EventName = value;
		}
	}

	internal Event()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2] { "ProjectServer/Events", Id }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}
}
