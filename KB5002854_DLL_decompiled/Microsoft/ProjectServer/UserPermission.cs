using System;
using Microsoft.Office.Project.Server;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "f5ff3d1f-e2e9-4079-87ab-b1962389d091", ObjectUrlPathPropertyName = "UrlPath", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
public class UserPermission : PJClientCallable
{
	internal const string UrlSegment = "UserPermissions";

	internal string PermissionName;

	internal PermissionBitmask GlobalPermissionBitMask;

	internal PermissionBitmask CategoryPermissionBitMask;

	internal string UrlPrefix;

	private Lazy<Uri> _urlPath;

	private Lazy<bool> _value;

	internal Uri UrlPath => _urlPath.Value;

	[ClientCallableProperty]
	public string Permission => PermissionName;

	[ClientCallableProperty]
	public bool HasPermission => _value.Value;

	internal UserPermission()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format("{0}/{1}('{2}')", UrlPrefix, "UserPermissions", PermissionName), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_value = new Lazy<bool>(() => PermissionMapping.HasPermission(PermissionName, GlobalPermissionBitMask, CategoryPermissionBitMask));
	}
}
