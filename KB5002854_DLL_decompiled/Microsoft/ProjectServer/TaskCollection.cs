using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public abstract class TaskCollection : PJClientCallable
{
	internal const string UrlSegment = "Tasks";

	private Lazy<Uri> _urlPath;

	internal Project ProjectEntity { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	protected TaskCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[3] { ProjectEntity.UrlPath, "Tasks", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}
}
