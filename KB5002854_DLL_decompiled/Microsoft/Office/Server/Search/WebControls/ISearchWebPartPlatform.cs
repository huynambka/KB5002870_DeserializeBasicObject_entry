using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISearchWebPartPlatform
{
	string ApplicationName { get; }

	string SiteUrl { get; }

	bool NeedCAS { get; }

	bool HasCustomSecurity { get; }

	NamedPermissionSet FullTrustPermissionSet { get; }

	string SharedImagePathRelativeToSite { get; }

	CultureInfo SiteCulture { get; }

	IQueryUIError CreateQueryUIErrorObject();

	IUrlBuilder CreateUrlBuilder(string str);

	string HtmlEncode(string str);

	string HtmlAttributeEncode(string str);

	string HtmlUrlAttributeEncode(string str);

	string UrlPathEncode(string str);

	string UrlKeyValueEncode(string str);

	void DemandPermission();

	bool CustomSecurityCheck();

	IDisposable BeginSecurityContext();

	string GetLocResourceString(LocStringId lsid);

	string GetResourceFileUrl(string str);

	string GetStringByStringId(string str);
}
