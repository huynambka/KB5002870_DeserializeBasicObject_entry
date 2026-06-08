using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ManageableAppLicenseUIDataSource
{
	private const string LicenseSpecificUrlFormat = "{0}?LicenseId={1}&ProductId={2}";

	private SPManageableAppLicense spManageableAppLicense;

	private string appSpecificPage;

	public string AppName => ((SPAppLicenseWithAppInfo)spManageableAppLicense).LicensedAppInfo.AppName;

	public Guid productId => spManageableAppLicense.ProductId;

	public string OmexLicenseType
	{
		get
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected I4, but got Unknown
			string result = null;
			OfficeMarketplaceLicenseType omexLicenseType = ((SPAppLicense)spManageableAppLicense).OmexLicenseType;
			switch ((int)omexLicenseType)
			{
			case 0:
				result = SPResource.GetString(CultureInfo.CurrentUICulture, "LicenseTypeFree", new object[0]);
				break;
			case 1:
				result = SPResource.GetString(CultureInfo.CurrentUICulture, (((SPAppLicense)spManageableAppLicense).ExpirationDate == DateTime.MaxValue) ? "LicenseTypePaid" : "LicenseTypeSubscription", new object[0]);
				break;
			case 2:
				result = SPResource.GetString(CultureInfo.CurrentUICulture, "LicenseTypeTrial", new object[0]);
				break;
			}
			return result;
		}
	}

	public string PurchaserFullName { get; private set; }

	public string MaxUserCount
	{
		get
		{
			if (((SPAppLicense)spManageableAppLicense).MaxUserCount != -1)
			{
				return ((SPAppLicense)spManageableAppLicense).MaxUserCount.ToString(CultureInfo.CurrentCulture);
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "AppLicensingLicenseAttributeNotAvailableValue", new object[0]);
		}
	}

	public string CurrentUserCount
	{
		get
		{
			if (((SPAppLicense)spManageableAppLicense).CurrentUserCount != -1)
			{
				return ((SPAppLicense)spManageableAppLicense).CurrentUserCount.ToString(CultureInfo.CurrentCulture);
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "AppLicensingLicenseAttributeNotAvailableValue", new object[0]);
		}
	}

	public string ExpirationDate
	{
		get
		{
			if (!(((SPAppLicense)spManageableAppLicense).ExpirationDate == DateTime.MaxValue))
			{
				return SPUtility.FormatDate(SPContext.Current.Web, ((SPAppLicense)spManageableAppLicense).ExpirationDate, (SPDateFormat)0, true);
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "AppLicensingLicenseAttributeNotAvailableValue", new object[0]);
		}
	}

	public string LicenseSpecificUrlString => string.Format(CultureInfo.InvariantCulture, "{0}?LicenseId={1}&ProductId={2}", new object[3]
	{
		appSpecificPage,
		((SPAppLicense)spManageableAppLicense).LicenseId.ToString("D"),
		spManageableAppLicense.ProductId.ToString("D")
	});

	public ManageableAppLicenseUIDataSource(SPManageableAppLicense manageableAppLicense, string purchaserFullName, string appSpecificPage)
	{
		spManageableAppLicense = manageableAppLicense;
		PurchaserFullName = purchaserFullName;
		this.appSpecificPage = appSpecificPage;
	}
}
