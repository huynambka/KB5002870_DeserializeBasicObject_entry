using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal sealed class SharePointOmUtilities
{
	private static readonly Dictionary<string, ServiceEnvironment> ServiceEnvDictionary = new Dictionary<string, ServiceEnvironment>
	{
		{
			"prod",
			ServiceEnvironment.Prod
		},
		{
			"prodbubble",
			ServiceEnvironment.Msit
		},
		{
			"msit",
			ServiceEnvironment.Msit
		},
		{
			"edog",
			ServiceEnvironment.Edog
		},
		{
			"gallatin",
			ServiceEnvironment.Gallatin
		},
		{
			"o365test",
			ServiceEnvironment.O365Test
		},
		{
			"testint",
			ServiceEnvironment.TestInt
		},
		{
			"onebox",
			ServiceEnvironment.Onebox
		},
		{
			"blackforest",
			ServiceEnvironment.BlackForest
		}
	};

	public ServiceEnvironment CurrentEnvironment => GetEnvironment();

	public Guid CurrentTenantId => GetTenantId();

	public string UserPrincipalName => GetUserPrincipalName();

	public string AuthenticationRealm => GetAuthenticationRealmForSiteSubscription();

	public string GetAadGraphEndpoint()
	{
		ServiceEnvironment serviceEnvironment;
		string output;
		try
		{
			serviceEnvironment = CurrentEnvironment;
		}
		catch (Exception ex)
		{
			output = string.Format(CultureInfo.InvariantCulture, "AadGraphQueryExecutor.GetGraphEndpoint: Getting environment Failed. Defaulting to Prod endpoint. Exception: msg=[{0}] stackTrace=[{1}]", new object[2] { ex.Message, ex.StackTrace });
			ULS.SendTraceTag(8714384u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, output);
			serviceEnvironment = ServiceEnvironment.Prod;
		}
		string text;
		switch (serviceEnvironment)
		{
		case ServiceEnvironment.Prod:
		case ServiceEnvironment.Msit:
			text = "graph.windows.net";
			break;
		case ServiceEnvironment.Gallatin:
			text = "graph.chinacloudapi.cn";
			break;
		case ServiceEnvironment.BlackForest:
			text = "graph.cloudapi.de";
			break;
		case ServiceEnvironment.Edog:
		case ServiceEnvironment.O365Test:
			text = "graph.ppe.windows.net";
			break;
		case ServiceEnvironment.TestInt:
			text = "graph.msol-test.com";
			break;
		default:
			text = string.Empty;
			break;
		}
		output = string.Format(CultureInfo.InvariantCulture, "AadGraphQueryExecutor.GetGraphEndpoint: Success. EndpointURL - {0}", new object[1] { text });
		ULS.SendTraceTag(8714385u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, output);
		return text;
	}

	private static string GetUserPrincipalName()
	{
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val == null || !((IIdentity)val).IsAuthenticated)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "Unable to get UPN. Current user unauthorized.");
		}
		Claim val2 = ((IEnumerable<Claim>)val.Claims).FirstOrDefault((Claim p) => SPClaimTypes.Equals(SPClaimTypes.UserPrincipalName, p.ClaimType));
		if (val2 == null)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "User principal Name claim cannot be found");
		}
		return val2.Value;
	}

	private static Guid GetTenantId()
	{
		SPServiceContext current = SPServiceContext.Current;
		if ((SPServiceContext)null == current)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "No SPServiceContext available.");
		}
		return current.SiteSubscriptionId.Id;
	}

	private static ServiceEnvironment GetEnvironment()
	{
		string text = string.Empty;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\Directory"))
		{
			if (registryKey != null)
			{
				text = registryKey.GetValue("ConfigurationPath", null) as string;
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "ConfigurationPath not available in MOSSRegistryRoot.");
		}
		int num = text.IndexOf("client_");
		if (-1 == num)
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "ConfigurationPath does not contain substring client_");
		}
		string text2 = text.Substring(num + "client_".Length, text.IndexOf(".config") - num - "client_".Length);
		if (string.IsNullOrWhiteSpace(text2))
		{
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "Couldn't obtain current service environment info.");
		}
		try
		{
			return ServiceEnvDictionary[text2.ToLower()];
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "SharePointOmUtilities.GetEnvironment: Failed. Unknown environment name: {0}. Exception: msg=[{1}] stackTrace=[{2}]", new object[3] { text2, ex.Message, ex.StackTrace });
			ULS.SendTraceTag(7444566u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, output);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.DelveEnabledInternalError, "Unknown environment name.");
		}
	}

	private static string GetAuthenticationRealmForSiteSubscription()
	{
		string text = null;
		if (string.IsNullOrEmpty(text))
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
			if (settings == null)
			{
				ULS.SendTraceTag(17885008u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.High, "SharePointOmUtilities.GetAuthenticationRealmForSiteSubscription Failed. SiteSubscriptionSettings is null");
				throw new InvalidOperationException("SharePointOmUtilities.GetAuthenticationRealmForSiteSubscription Failed. SiteSubscriptionSettings is null");
			}
			settings.TryGetAdminProperty("MS.SP.AuthRealm", ref text);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ((SPPersistedObject)SPFarm.Local).Id.ToString();
		}
		return text;
	}
}
