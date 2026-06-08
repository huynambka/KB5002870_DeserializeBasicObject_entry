using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Host;

internal static class MossHostHelperMethods
{
	internal delegate void MethodToRun();

	private const string ClaimTypeZone = "http://schemas.microsoft.com/office/Excel/Server/Claims/Zone";

	internal static void RunAsSiteSystemAccount(SafeSPWeb web, Action<SafeSPWeb> method)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPUserToken token = null;
		try
		{
			token = web.Site.SystemAccount.UserToken;
		}
		catch (UnauthorizedAccessException)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					using SafeSPSite safeSPSite2 = new SafeSPSite(web.Site.ID);
					token = safeSPSite2.SystemAccount.UserToken;
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		using SafeSPSite safeSPSite = new SafeSPSite(web.Site.ID, token);
		using SafeSPWeb obj = safeSPSite.OpenWeb(web.ID);
		method(obj);
	}

	internal static void RunWithWebCulture(SafeSPWeb web, MethodToRun method)
	{
		CultureInfo currentUICulture = ExcelServerRegionalSettings.CurrentUICulture;
		try
		{
			ExcelServerRegionalSettings.CurrentUICulture = new CultureInfo((int)web.Language);
			method();
		}
		catch
		{
			throw;
		}
		finally
		{
			ExcelServerRegionalSettings.CurrentUICulture = currentUICulture;
		}
	}

	internal static Uri RebaseUriToZone(Uri uri, SPUrlZone zone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)zone);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(405705u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "MossHostHelperMethods.RebaseUriToZone: Failed with the following exception. uri={0} zone={1} Exception={2}", uri, zone, ex);
			throw;
		}
	}

	internal static void AddZoneClaimToUserIdentity(IClaimsIdentity identity, string zone)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(zone))
		{
			ULS.SendTraceTag(405707u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "MossHostHelperMethods.AddZoneClaimToUserIdentity: zone is {0}.", zone);
			identity.Claims.Add(new Claim("http://schemas.microsoft.com/office/Excel/Server/Claims/Zone", zone));
		}
	}

	internal static SPUrlZone GetUserZone(IClaimsIdentity userIdentity)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		ICollection<Claim> collection = userIdentity.Claims.FindAll((Predicate<Claim>)((Claim claim) => claim.ClaimType.Equals("http://schemas.microsoft.com/office/Excel/Server/Claims/Zone", StringComparison.OrdinalIgnoreCase)));
		if (collection.Count != 1)
		{
			ULS.SendTraceTag(405708u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostHelperMethods.RebaseUriToUserZone: Expecting 1 zone claim; found {0}.", collection.Count);
			throw new InvalidOperationException("Zone Claim not found");
		}
		SPUrlZone result = (SPUrlZone)0;
		foreach (Claim item in collection)
		{
			try
			{
				ULS.SendTraceTag(405709u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "MossHostHelperMethods.GetUserZone: User zone {0}.", item.Value);
				result = (SPUrlZone)Enum.Parse(typeof(SPUrlZone), item.Value, ignoreCase: true);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(405710u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostHelperMethods.GetUserZone: Zone not recognized ({0}).", item.Value);
				throw new InvalidOperationException("Invalid zone");
			}
		}
		return result;
	}

	internal static void VerifySiteZone(SafeSPSite site, SPUrlZone zone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (site.Zone != zone)
		{
			ULS.SendTraceTag(405711u, UlsInformation.CalculationServer, ULSTraceLevel.High, "MossHostFileLoader.GetSPFile: Zone of SafeSPSite ({0}) does not match user zone ({1}).", site.Zone, zone);
			throw new InvalidOperationException("Site zone does not match user zone");
		}
	}

	internal static Uri RebaseUriToUserZone(Uri uri, SPUrlZone zone)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(405712u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostHelperMethods.RebaseUriToUserZone: Rebasing URL {0} to zone {1}.", uri, zone);
		Uri uri2 = new Uri(RebaseUriToZone(uri, zone).AbsoluteUri);
		ULS.SendTraceTag(405713u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "MossHostHelperMethods.RebaseUriToUserZone: Rebased URL is {0}.", uri2);
		return uri2;
	}

	internal static bool TryExecuteWithUserContext(IIdentity userIdentity, Action<IClaimsIdentity> method)
	{
		ExceptionHelper.VerifyArgumentNonNull(userIdentity, "userIdentity");
		ExceptionHelper.VerifyArgumentNonNull(method, "method");
		IClaimsIdentity claimsIdentity = (IClaimsIdentity)((userIdentity is IClaimsIdentity) ? userIdentity : null);
		if (claimsIdentity != null)
		{
			ULS.SendTraceTag(405714u, UlsInformation.CalculationServer, ULSTraceLevel.VerboseEx, "MossHostHelperMethods.TryExecuteWithUserContext: UserContext is ClaimsIdentity");
			WithEnsureClaimsIdentitySetOnThread(claimsIdentity, delegate
			{
				method(claimsIdentity);
			});
			return true;
		}
		return false;
	}

	internal static void WithEnsureClaimsIdentitySetOnThread(IClaimsIdentity claimsIdentity, MethodToRun action)
	{
		IPrincipal currentPrincipal = Thread.CurrentPrincipal;
		if (currentPrincipal == null || currentPrincipal.Identity != claimsIdentity)
		{
			ULS.SendTraceTag(405716u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "Executing with claims identity that is not the current thread identity");
			Thread.CurrentPrincipal = (IPrincipal)ClaimsPrincipal.CreateFromIdentity((IIdentity)claimsIdentity);
		}
		try
		{
			action();
		}
		finally
		{
			Thread.CurrentPrincipal = currentPrincipal;
		}
	}

	internal static void UpgradeServiceEndpoint(SPIisWebServiceApplication webServiceApplication, string oldEndpointName, string newEndpointName, SPIisWebServiceBindingType bindingType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		UpgradeServiceEndpoint(webServiceApplication, oldEndpointName, newEndpointName, bindingType, string.Empty);
	}

	internal static void UpgradeServiceEndpoint(SPIisWebServiceApplication webServiceApplication, string oldEndpointName, string newEndpointName, SPIisWebServiceBindingType bindingType, string relativeAddress)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		SPIisWebServiceEndpoint endpointByName = GetEndpointByName(webServiceApplication, oldEndpointName);
		if (!((SPPersistedObject)(object)endpointByName != (SPPersistedObject)null))
		{
			return;
		}
		SPIisWebServiceEndpoint endpointByName2 = GetEndpointByName(webServiceApplication, newEndpointName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)endpointByName2)
		{
			ULS.SendTraceTag(405717u, UlsInformation.Management, ULSTraceLevel.High, "Adding the {0} endpoint to application '{1}'", newEndpointName, ((object)webServiceApplication).ToString());
			webServiceApplication.AddServiceEndpoint(newEndpointName, bindingType, relativeAddress);
		}
		try
		{
			ULS.SendTraceTag(405718u, UlsInformation.Management, ULSTraceLevel.High, "Removing the {0} endpoint from application '{1}'", oldEndpointName, ((object)webServiceApplication).ToString());
			SPIisWebServiceEndpoint defaultEndpoint = webServiceApplication.DefaultEndpoint;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultEndpoint && string.Equals(((SPPersistedObject)endpointByName).Name, ((SPPersistedObject)defaultEndpoint).Name, StringComparison.Ordinal))
			{
				endpointByName2 = GetEndpointByName(webServiceApplication, newEndpointName);
				if (!((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName2))
				{
					ULS.SendTraceTag(405719u, UlsInformation.Management, ULSTraceLevel.High, "An error occurred while deleting the {0} endpoint from application '{1}'. The {0} endpoint cannot be deleted because an alternative default endpoint cannot be found.", oldEndpointName, ((object)webServiceApplication).ToString());
					return;
				}
				webServiceApplication.DefaultEndpoint = endpointByName2;
				((SPPersistedObject)webServiceApplication).Update();
			}
			((SPPersistedObject)endpointByName).Unprovision();
			((SPPersistedObject)endpointByName).Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(405720u, UlsInformation.Management, ULSTraceLevel.High, "An error occurred while deleting the {0} endpoint from application '{1}'. Exception details: {2}", oldEndpointName, ((object)webServiceApplication).ToString(), ex.ToString());
		}
	}

	private static SPIisWebServiceEndpoint GetEndpointByName(SPIisWebServiceApplication webServiceApplication, string endpointName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (endpointName == null)
		{
			return null;
		}
		SPIisWebServiceEndpoint result = null;
		foreach (SPIisWebServiceEndpoint endpoint in webServiceApplication.Endpoints)
		{
			SPIisWebServiceEndpoint val = endpoint;
			if (string.Equals(endpointName, ((SPPersistedObject)val).Name, StringComparison.Ordinal))
			{
				result = val;
				break;
			}
		}
		return result;
	}
}
