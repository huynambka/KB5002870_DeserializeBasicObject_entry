using System;
using System.IO;
using System.Security.Principal;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Host;

internal static class SharePointHelperMethods
{
	internal static bool ValidateDomainCompatibility(Guid compareSiteId, SPSite compareToSite, SPUserToken userToken)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (object.Equals(compareSiteId, compareToSite.ID))
		{
			return true;
		}
		SPSite val = null;
		try
		{
			val = ((userToken == null) ? new SPSite(compareSiteId) : new SPSite(compareSiteId, userToken));
			if (val != null && SPSite.ValidateDomainCompatibility(val, compareToSite))
			{
				return true;
			}
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (SPException)
		{
			throw;
		}
		catch (Exception e)
		{
			if (ExceptionHelper.IsUnrecoverable(e))
			{
				throw;
			}
			throw;
		}
		finally
		{
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
		}
		return false;
	}

	internal static SPSite GetSite(string fileLocation, IClaimsIdentity claimsIdentity)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		SPSite val;
		if (claimsIdentity == null)
		{
			val = new SPSite(fileLocation);
		}
		else
		{
			SPUserToken userTokenFromClaimsIdentity = GetUserTokenFromClaimsIdentity(claimsIdentity, fileLocation);
			val = new SPSite(fileLocation, userTokenFromClaimsIdentity);
		}
		val.AllowUnsafeUpdates = true;
		return val;
	}

	internal static bool IsEqualSPUser(SPUser user1, SPUser user2)
	{
		if (!string.Equals(((SPPrincipal)user1).LoginName, ((SPPrincipal)user2).LoginName, StringComparison.Ordinal))
		{
			return false;
		}
		return true;
	}

	internal static string GetUserDisplayName(SPWeb web, string loginName)
	{
		SPUser val = web.SiteUsers[loginName];
		string result;
		if (val == null)
		{
			result = string.Empty;
			ULS.SendTraceTag(5277015u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.GetUserDisplayName: User, {0}, not found in SPWeb.SiteUsers collection.", loginName);
		}
		else
		{
			result = ((SPPrincipal)val).Name;
		}
		return result;
	}

	private static SPUserToken GetUserTokenFromClaimsIdentity(IClaimsIdentity claimsIdentity, string contextLocation)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		ULS.SendTraceTag(5277016u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: About to construct an SPUserToken. claimsIdentity.Name: {0}, contextLocation: {1}", ((IIdentity)claimsIdentity).Name, contextLocation);
		if (!Uri.TryCreate(contextLocation, UriKind.Absolute, out var result))
		{
			throw new InvalidOperationException("contextLocationUri");
		}
		try
		{
			return new SPUserToken((IIdentity)claimsIdentity, result);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(5277018u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: Caught an ArgumentException. exception: {0}", ex);
			throw new FileNotFoundException("cannot construct SPUserToken associated with contextLocationUri location", ex);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(5277019u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: Caught an InvalidOperationException. exception: {0}", ex2);
			throw new UnauthorizedAccessException("cannot construct SPUserToken associated with contextLocationUri location", ex2);
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(5277020u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "SharePointHelperMethods.GetUserTokenFromClaimsIdentity: Caught an unexpected exception. exception: {0}", ex4);
			throw;
		}
	}

	internal static bool IsSearchCrawlerRequest()
	{
		if (HttpContext.Current != null)
		{
			return SPUtility.IsSearchRequest(HttpContext.Current.Request);
		}
		return false;
	}
}
