using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TrustBasePage : DialogAdminPageBase
{
	internal const string ProviderType = "Provider";

	internal const string ConsumerType = "Consumer";

	protected TrustGeneralSettingSection TrustGeneralSetting;

	private SPTrustedAccessProvider trustedAccessProvider;

	private SPTrustedRootAuthority trustedRootAuthority;

	internal SPSecurityTokenServiceManager StsManager
	{
		get
		{
			if ((SPPersistedObject)(object)SPSecurityTokenServiceManager.Local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1667721777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "No SPSecurityTokenServiceManager found.");
				throw new InvalidOperationException();
			}
			return SPSecurityTokenServiceManager.Local;
		}
	}

	internal SPTrustedAccessProvider TrustedAccessProvider
	{
		get
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)(object)trustedAccessProvider == (SPPersistedObject)null && IsEdit)
			{
				trustedAccessProvider = ((SPPersistedObjectCollection<SPTrustedAccessProvider>)(object)StsManager.TrustedAccessProviders).GetValue<SPTrustedAccessProvider>(TrustNameQueryString);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)trustedAccessProvider)
				{
					ULS.SendTraceTag(1667721778u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Service Farm Trust {0} was not found.", new object[1] { TrustNameQueryString });
					throw new SPException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("ManageTrust_ServiceTrustProviderNotFound", new object[0]), new object[1] { TrustNameQueryString }));
				}
			}
			return trustedAccessProvider;
		}
	}

	internal SPTrustedRootAuthority TrustedRootAuthority
	{
		get
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)(object)trustedRootAuthority == (SPPersistedObject)null && IsEdit)
			{
				trustedRootAuthority = GetRootAuthorityByName(TrustNameQueryString);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)trustedRootAuthority)
				{
					ULS.SendTraceTag(1718759544u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Root Authority {0} was not found.", new object[1] { TrustNameQueryString });
					throw new SPException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("ManageTrust_ServiceTrustConsumerNotFound", new object[0]), new object[1] { TrustNameQueryString }));
				}
			}
			return trustedRootAuthority;
		}
	}

	protected string TrustNameQueryString => Page.Request["name"];

	protected ServiceFarmTrustType CurrentType
	{
		get
		{
			try
			{
				string value = Page.Request["type"];
				return (ServiceFarmTrustType)Enum.Parse(typeof(ServiceFarmTrustType), value);
			}
			catch (ArgumentException)
			{
				return ServiceFarmTrustType.NotSupported;
			}
		}
	}

	protected bool IsEdit => !string.IsNullOrEmpty(TrustNameQueryString);

	internal static SPTrustedRootAuthority GetRootAuthorityByName(string rootAuthorityName)
	{
		SPTrustedRootAuthority result = null;
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		if ((SPPersistedObject)(object)localOrThrow != (SPPersistedObject)null)
		{
			result = ((SPPersistedObjectCollection<SPTrustedRootAuthority>)(object)localOrThrow.RootAuthorities).GetValue<SPTrustedRootAuthority>(rootAuthorityName);
		}
		return result;
	}
}
