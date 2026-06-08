using System;

namespace Microsoft.SharePoint.SoapServer;

public struct _sListMetadata
{
	public string Title;

	public string Description;

	public string BaseType;

	public string BaseTemplate;

	public string DefaultViewUrl;

	public DateTime LastModified;

	public DateTime LastModifiedForceRecrawl;

	public string Author;

	public bool ValidSecurityInfo;

	public bool InheritedSecurity;

	public bool AllowAnonymousAccess;

	public bool AnonymousViewListItems;

	public int ReadSecurity;

	public SoapString Permissions;
}
