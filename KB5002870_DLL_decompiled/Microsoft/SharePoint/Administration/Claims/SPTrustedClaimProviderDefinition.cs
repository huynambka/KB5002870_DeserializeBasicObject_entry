using System;
using System.ComponentModel;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTrustedClaimProviderDefinition : SPClaimProviderDefinition
{
	[Persisted]
	private string m_TrustedLoginProviderName;

	private SPTrustedLoginProvider m_TrustedLoginProvider;

	private SPTrustedLoginProvider TrustedLoginProvider
	{
		get
		{
			if (null == m_TrustedLoginProvider)
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				m_TrustedLoginProvider = localOrThrow.TrustedLoginProviders[m_TrustedLoginProviderName];
			}
			return m_TrustedLoginProvider;
		}
	}

	internal string TrustedLoginProviderName => m_TrustedLoginProviderName;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPTrustedClaimProviderDefinition()
	{
	}

	public SPTrustedClaimProviderDefinition(SPClaimProviderDefinitionArguments arguments, SPTrustedLoginProvider trustedLoginProvider)
		: base(arguments)
	{
		if (null == trustedLoginProvider)
		{
			throw new ArgumentNullException("trustedLoginProvider");
		}
		m_TrustedLoginProviderName = trustedLoginProvider.Name;
		m_TrustedLoginProvider = trustedLoginProvider;
	}

	protected internal override void CheckTypeForClaimProviderInheritance(Type type)
	{
		if (!type.IsSubclassOf(typeof(SPTrustedCustomClaimProvider)))
		{
			throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionNotAClaimProvider"));
		}
		ConstructorInfo constructor = type.GetConstructor(new Type[2]
		{
			typeof(string),
			typeof(SPTrustedLoginProvider)
		});
		if (constructor == null)
		{
			throw new MissingMethodException(SPResource.GetString("ClaimProviderExceptionNoValidContructor", type.ToString()));
		}
	}

	protected override SPClaimProvider CreateClaimProvider()
	{
		SPClaimProvider sPClaimProvider = null;
		Type type = null;
		try
		{
			type = base.ClaimProviderType;
		}
		catch (SPClaimProviderException)
		{
		}
		if (null != type)
		{
			sPClaimProvider = (SPClaimProvider)Activator.CreateInstance(type, base.DisplayName, TrustedLoginProvider);
		}
		if (sPClaimProvider != null)
		{
			sPClaimProvider.DisplayName = base.DisplayName;
		}
		return sPClaimProvider;
	}
}
