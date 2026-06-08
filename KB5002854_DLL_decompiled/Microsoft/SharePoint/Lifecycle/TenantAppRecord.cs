using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Lifecycle;

internal class TenantAppRecord
{
	public Guid Id;

	public DateTime? CreationTime;

	public bool? InError;

	public string LaunchUrl;

	public string RemoteAppUrl;

	public string OAuthId;

	public SPAppInstanceStatus Status;

	public string Title;

	public List<TenantAppCustomAction> CustomActions;

	public string TenantAppData;

	public DateTime? TenantAppDataUpdateTime;

	public Guid ProductId;

	public uint MajorVersion;

	public uint MinorVersion;

	public uint BuildVersion;

	public uint RevisionVersion;

	public string AssetId;

	public string ContentMarket;

	public uint Source;

	public uint Hash;

	public string AbsoluteIconUrl;

	public string IconFallbackUrlAbsolute;

	public string AppWebFullUrl;

	public byte[] PackageFingerprint;
}
