using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class LicenseInfo : ILicenseInfo
{
	private readonly Func<DateTime> _getCurrentUtcDateTimeCallback;

	private readonly Func<int> _getNumberOfDaysToRenewLicenseTokenPriorToExpirationSettingCallback;

	public bool HasValidLicense { get; set; }

	public DateTime LicenseExpirationDateTime { get; set; }

	public string UrlToRedirect { get; set; }

	public LicenseInfo()
		: this(() => DateTime.UtcNow, () => Config.GetValue("NumberOfDaysToRenewLicenseTokenPriorToExpiration", 5))
	{
	}

	internal LicenseInfo(Func<DateTime> getCurrentUtcDateTimeCallback, Func<int> getNumberOfDaysToRenewLicenseTokenPriorToExpirationSettingCallback)
	{
		_getCurrentUtcDateTimeCallback = getCurrentUtcDateTimeCallback;
		_getNumberOfDaysToRenewLicenseTokenPriorToExpirationSettingCallback = getNumberOfDaysToRenewLicenseTokenPriorToExpirationSettingCallback;
	}

	public static ILicenseInfo CreateInstance()
	{
		return new LicenseInfo();
	}

	public bool ShouldRenewLicenseToken()
	{
		int days = (LicenseExpirationDateTime - _getCurrentUtcDateTimeCallback()).Days;
		if (days < 0)
		{
			Log.TraceTag(16851216u, (LogCategory)660, Log.Level.Info, "License token expiration date is expired or does not exist yet (days until expiration was {0} days). We will try to update the license token.", days);
			return true;
		}
		int num = _getNumberOfDaysToRenewLicenseTokenPriorToExpirationSettingCallback();
		if (days <= num)
		{
			Log.TraceTag(16851217u, (LogCategory)660, Log.Level.Info, "License token will expire in {0} days. We will try to update the license token.", days);
			return true;
		}
		return false;
	}
}
