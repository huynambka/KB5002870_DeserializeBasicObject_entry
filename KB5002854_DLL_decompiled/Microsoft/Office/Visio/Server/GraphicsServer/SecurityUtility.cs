using System;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class SecurityUtility
{
	internal static string MatchTrustedDataProvider(TrustedDataProvider provider)
	{
		ULS.SendTraceTag(1647601970u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering SecurityUtility.IsTrustedDataProvider");
		ConfigurationManager configurationManager;
		try
		{
			configurationManager = VisioServerContext.Default.ConfigurationManager;
		}
		catch (NullReferenceException ex)
		{
			ULSEvent.eventVsrvConfigurationManagerNotFound.Send(ex.Message);
			throw;
		}
		foreach (TrustedDataProvider value in configurationManager.TrustedDataProviders.Values)
		{
			if (provider.DataProviderType == value.DataProviderType)
			{
				if (provider.DataProviderId.Equals(value.DataProviderId, StringComparison.OrdinalIgnoreCase))
				{
					return value.DataProviderId;
				}
				if (provider.DataProviderType == 6 && MatchTrustedDataModule(provider.DataProviderId, value.DataProviderId))
				{
					return value.DataProviderId;
				}
			}
		}
		ULSEvent.eventVsrvTrustedDataProviderError.Send(provider.DataProviderId, provider.DataProviderType);
		return null;
	}

	internal static bool CheckDomainCompatability(string siteurl1, string siteurl2)
	{
		return SPSite.ValidateDomainCompatibility(siteurl1, siteurl2);
	}

	internal static SPUserToken GetUserTokenFromClaimsIdentity(Uri wssUrl)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		try
		{
			return new SPUserToken((IIdentity)val, wssUrl);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1718433906u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Invalid url specified, unable to create SPUserToken", ex);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(1718433907u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Invalid claims identity specified, unable to create SPUserToken", ex2);
			throw;
		}
	}

	private static bool MatchTrustedDataModule(string reference, string definition)
	{
		if (string.IsNullOrEmpty(reference) || string.IsNullOrEmpty(definition))
		{
			return false;
		}
		char[] separator = new char[1] { ',' };
		string[] array = reference.Split(separator, 2, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = definition.Split(separator, 2, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2 || array2.Length != 2)
		{
			return false;
		}
		string strA = array[0];
		string strB = array2[0];
		if (string.Compare(strA, strB, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		AssemblyName assemblyName = new AssemblyName(array[1]);
		AssemblyName assemblyName2 = new AssemblyName(array2[1]);
		if (string.Compare(assemblyName.Name, assemblyName2.Name, StringComparison.Ordinal) != 0)
		{
			return false;
		}
		return true;
	}
}
