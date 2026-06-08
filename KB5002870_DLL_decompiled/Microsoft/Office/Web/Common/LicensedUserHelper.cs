using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.ServiceInfrastructure.Runtime.Util;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.WebAppsPortal;

namespace Microsoft.Office.Web.Common;

public class LicensedUserHelper
{
	public static bool IsLicensedUserRedirectionNecessary(OfficeApplicationId applicationId, HttpContextBase context, BaseDocument baseDoc, ILicensedUserFinder licensedUserFinder, out string urlToRedirect, out DateTime licenseExpirationDateTime)
	{
		urlToRedirect = string.Empty;
		licenseExpirationDateTime = DateTime.MinValue;
		if (context == null || baseDoc == null)
		{
			return false;
		}
		if (!baseDoc.IsChecked || !baseDoc.LicenseCheckForEditIsEnabled)
		{
			return false;
		}
		Log.TraceTag(7468685u, (LogCategory)660, Log.Level.Info, "Request comes from a licensed user. Will verify whether user is authenticated and has a valid license to edit documents in Office Online.");
		LicensedUserFinderResult licensedUserFinderResult = licensedUserFinder.Run();
		if (licensedUserFinderResult.IsUserLicensed)
		{
			Log.TraceTag(7468686u, (LogCategory)660, Log.Level.Info, "Licensed user is authenticated and has a valid Office license to edit the document. Booting application normally.");
			licenseExpirationDateTime = licensedUserFinderResult.LicenseExpirationDateTime;
			return false;
		}
		string text;
		string text2;
		if (!licensedUserFinderResult.IsUserAuthenticated)
		{
			text = "User is not authenticated";
			text2 = BuildLicensedUserCheckUrl(applicationId, context, LicensedUserVerificationType.SignInStatus, baseDoc);
		}
		else
		{
			text = "Licensed user does not have the appropriate Office License that allows editing documents from this host";
			text2 = BuildLicensedUserCheckUrl(applicationId, context, LicensedUserVerificationType.OfficeLicense, baseDoc);
		}
		urlToRedirect = text2;
		if (!Uri.TryCreate(urlToRedirect, UriKind.RelativeOrAbsolute, out var _))
		{
			Log.TraceTag(7468688u, (LogCategory)660, Log.Level.Error, "URL to redirect licensed user for prerequisites verification seem to be incorrect: [{0}]", urlToRedirect);
		}
		else
		{
			Log.TraceTag(7468687u, (LogCategory)660, Log.Level.Info, "{0}. URL to redirect is: {1}", text, ScrubPiiUrlsFromLicenseCheckRedirectionUrl(urlToRedirect));
		}
		return true;
	}

	public static string ScrubPiiUrlsFromLicenseCheckRedirectionUrl(string redirectionUrl)
	{
		redirectionUrl = OsiHttpUtility.AppendOrReplaceQueryParameter(redirectionUrl, "eurl", "_REDACTED_");
		redirectionUrl = OsiHttpUtility.AppendOrReplaceQueryParameter(redirectionUrl, "furl", "_REDACTED_");
		return redirectionUrl;
	}

	private static string BuildLicensedUserCheckUrl(OfficeApplicationId applicationId, HttpContextBase context, LicensedUserVerificationType verificationType, BaseDocument baseDoc)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		string fileSource = baseDoc.FileSource;
		int num = (int)verificationType;
		string checkType = num.ToString(CultureInfo.InvariantCulture);
		string hostEditUrl = baseDoc.HostEditUrl;
		string downloadACopyUrl = baseDoc.DownloadACopyUrl;
		LicensedUserCheckUrlParameters val = new LicensedUserCheckUrlParameters
		{
			HostName = fileSource,
			CheckType = checkType,
			EditUrl = hostEditUrl,
			FileDownloadUrl = downloadACopyUrl
		};
		ValidateLicensedUserCheckMandatoryParameters(val);
		return AppDataFactory.Get(MapOfficeApplicationIdToAppId(applicationId)).GetLicensedUserCheckUrl(val);
	}

	private static void ValidateLicensedUserCheckMandatoryParameters(LicensedUserCheckUrlParameters urlParameters)
	{
		if (string.IsNullOrWhiteSpace(urlParameters.HostName))
		{
			Log.TraceTag(7468689u, (LogCategory)660, Log.Level.Error, string.Format("{0}:[HostName]", "Missing value when trying to create licensed user check URL"));
		}
		if (string.IsNullOrWhiteSpace(urlParameters.CheckType))
		{
			Log.TraceTag(7468690u, (LogCategory)660, Log.Level.Error, string.Format("{0}:[CheckType]", "Missing value when trying to create licensed user check URL"));
		}
		if (string.IsNullOrWhiteSpace(urlParameters.EditUrl))
		{
			Log.TraceTag(7468691u, (LogCategory)660, Log.Level.Error, string.Format("{0}:[EditUrl]", "Missing value when trying to create licensed user check URL"));
		}
	}

	public static bool ShouldBypassLicenseCheck(BaseDocument baseDoc)
	{
		if (!string.IsNullOrWhiteSpace(baseDoc.LicensedOrganization))
		{
			Log.TraceTag(8741389u, (LogCategory)660, Log.Level.Info, "Host requested that we bypass license verification for organization [{0}]", baseDoc.LicensedOrganization);
			return true;
		}
		return false;
	}

	private static AppId MapOfficeApplicationIdToAppId(OfficeApplicationId applicationId)
	{
		switch (applicationId)
		{
		case OfficeApplicationId.WebExcel:
			return (AppId)5;
		case OfficeApplicationId.WebWord:
			return (AppId)4;
		case OfficeApplicationId.WebPowerPoint:
			return (AppId)6;
		default:
			Log.TraceTag(7468693u, (LogCategory)660, Log.Level.Error, "Unable to retrieve the application page in Web Apps Portal corresponding to Application Id [{0}]", applicationId);
			return (AppId)50;
		}
	}
}
