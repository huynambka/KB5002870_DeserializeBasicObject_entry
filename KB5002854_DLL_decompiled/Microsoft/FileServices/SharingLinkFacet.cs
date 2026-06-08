using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "sharingLink", RequiredRight = ResourceRight.None, ServerTypeId = "99966E1F-1767-4BB1-B6A6-3DA93B00EFD6", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingLinkFacet
{
	internal SharingLinkKind InternalKind { get; set; }

	internal ScopeType InternalScope { get; set; }

	internal SharingLinkType InternalType { get; set; }

	internal Func<string> GetCompanyName { get; set; }

	[ClientCallable(Name = "localizedDescription", RequiredRight = ResourceRight.None)]
	public string LocalizedDescription
	{
		get
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2LinkDescriptions))
			{
				string companyName = ((GetCompanyName != null) ? GetCompanyName() : null);
				return PermissionHelper.GetLocalizedLinkDescription(InternalScope, InternalType, companyName);
			}
			return null;
		}
	}

	[ClientCallable(Name = "iconUrl", RequiredRight = ResourceRight.None)]
	public string IconUrl
	{
		get
		{
			if (FeatureHelper.Instance.IsEnabled(ExpFeatureId.FileServiceV2LinkDescriptions))
			{
				return PermissionHelper.GetLinkIconUrl(InternalScope);
			}
			return null;
		}
	}

	[ClientCallable(Name = "scope", RequiredRight = ResourceRight.None)]
	public string Scope { get; internal set; }

	[ClientCallable(Name = "type", RequiredRight = ResourceRight.None)]
	public string Type { get; internal set; }

	[ClientCallable(Name = "webUrl", RequiredRight = ResourceRight.None)]
	public string WebUrl { get; internal set; }

	[ClientCallable(Name = "application", RequiredRight = ResourceRight.None)]
	public Identity Application { get; internal set; }

	internal SharingLinkFacet(SharingLinkType type, ScopeType scope, string webUrl, SharingLinkKind linkKind, Func<string> getCompanyName)
		: this(type, scope, webUrl, getCompanyName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		InternalKind = linkKind;
	}

	internal SharingLinkFacet(SharingLinkType type, ScopeType scope, string webUrl, Func<string> getCompanyName)
		: this(type, webUrl, getCompanyName)
	{
		InternalScope = scope;
		Scope = scope.ToString();
	}

	internal SharingLinkFacet(SharingLinkType type, string webUrl, Func<string> getCompanyName)
	{
		InternalType = type;
		Type = type.ToString();
		WebUrl = webUrl;
		GetCompanyName = getCompanyName;
	}
}
