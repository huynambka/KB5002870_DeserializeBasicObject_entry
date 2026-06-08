using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "A2338252-12DE-4260-8C4E-82393BF11FA0", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(ProjectDetailPageObjectFactory), ObjectUrlPathPropertyName = "UrlPath", SampleUrl = "{apiroot}/ProjectServer/ProjectDetailPages('{pageid}')")]
public class ProjectDetailPage : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/ProjectDetailPages('{pageid}')";

	private Lazy<Uri> _urlPath;

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => base.ClientId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	private PDPSharePointItem PDPWrapper => new PDPSharePointItem(Item);

	[ClientCallableProperty]
	public string Name => PDPWrapper.DisplayName;

	[ClientCallableProperty]
	public ProjectDetailPages.PageType PageType => PDPWrapper.PageType;

	[ClientCallableProperty(SetProperty = false)]
	public SPListItem Item { get; internal set; }

	internal ProjectDetailPage()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/ProjectDetailPages", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}
}
