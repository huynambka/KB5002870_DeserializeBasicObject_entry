using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public abstract class ProjectResourceCollection : PJClientCallable
{
	internal const string UrlSegment = "ProjectResources";

	private Lazy<Uri> _urlPath;

	internal Project ProjectEntity { get; set; }

	internal ProjectDataSet ProjectData { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	protected ProjectResourceCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { ProjectEntity.UrlPath, "ProjectResources" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}
}
