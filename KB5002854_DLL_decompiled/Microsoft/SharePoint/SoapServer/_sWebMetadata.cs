using System;

namespace Microsoft.SharePoint.SoapServer;

public struct _sWebMetadata
{
	public string WebID;

	public string Title;

	public string Description;

	public string Author;

	public uint Language;

	public DateTime LastModified;

	public DateTime LastModifiedForceRecrawl;

	public string NoIndex;

	public bool ValidSecurityInfo;

	public bool InheritedSecurity;

	public bool AllowAnonymousAccess;

	public bool AnonymousViewListItems;

	public SoapString Permissions;

	public bool ExternalSecurity;

	public string CategoryId;

	public string CategoryName;

	public string CategoryIdPath;

	public bool IsBucketWeb;

	public bool UsedInAutocat;

	public string CategoryBucketID;
}
