using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppPrincipal", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "a19a4c61-d4c0-4100-9d47-a04be33af6f1", ObjectIdentityPropertyName = "Microsoft.SharePoint.SPObjectFactory.GetCanonicalId", FactoryType = typeof(SPObjectFactory))]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppPrincipal
{
	private SPAppPrincipalInfo m_AppPrincipalInfo;

	private SPAppPrincipalIdentityProvider m_IdentityProvider;

	private string m_NameIdentifier;

	internal SPAppPrincipalInfo AppPrincipalInfo => m_AppPrincipalInfo;

	internal SPAppPrincipalIdentityProvider IdentityProvider => m_IdentityProvider;

	[ClientCallable]
	public string NameIdentifier => m_NameIdentifier;

	public string EncodedNameIdentifier => m_IdentityProvider.BuildEncodedClaimValue(m_NameIdentifier);

	[ClientCallable]
	public string DisplayName => m_AppPrincipalInfo.Title;

	[ClientCallable]
	internal ReadOnlyCollection<string> EndpointAuthorities => m_AppPrincipalInfo.EndpointAuthorities;

	[ClientCallable]
	internal ReadOnlyCollection<Uri> RedirectAddresses
	{
		get
		{
			List<Uri> list = new List<Uri>();
			if (m_AppPrincipalInfo.RedirectUrl != null)
			{
				list.Add(m_AppPrincipalInfo.RedirectUrl);
			}
			return list.AsReadOnly();
		}
	}

	internal SPAppPrincipal(SPAppPrincipalInfo appPrincipalInfo, SPAppPrincipalIdentityProvider identityProvider, string nameIdentifier)
	{
		if (appPrincipalInfo == null)
		{
			throw new ArgumentNullException("appPrincipalInfo");
		}
		if (string.IsNullOrEmpty(nameIdentifier))
		{
			throw new ArgumentNullException("nameIdentifier");
		}
		m_AppPrincipalInfo = appPrincipalInfo;
		m_IdentityProvider = identityProvider;
		m_NameIdentifier = nameIdentifier;
	}
}
