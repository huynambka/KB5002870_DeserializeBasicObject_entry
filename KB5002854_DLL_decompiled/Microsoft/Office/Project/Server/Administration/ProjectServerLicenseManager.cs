using System;
using System.IO;
using Microsoft.Office.Project.Server.Utilities;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

public static class ProjectServerLicenseManager
{
	private static bool _isRegisteredForFarmConfigurationChange;

	private static Func<bool> _isSPO = IsSPO;

	private static Func<bool> _isMossEnterpriseEnabled = IsMossEnterpriseEnabled;

	private static Func<bool> _isMossLicenseValid = IsMossLicenseValid;

	public static bool IsLicenseValid
	{
		get
		{
			if (_isSPO())
			{
				return true;
			}
			if (Licensing.HasExpired)
			{
				return false;
			}
			EnsureRegisteredForFarmConfigurationChangeEvent();
			return PsiService.Local.ProductLicense.LicenseStatus == LicenseStatus.Active;
		}
	}

	internal static void EnableProjectServerLicense(string productKey)
	{
		if (!_isSPO())
		{
			if (!_isMossEnterpriseEnabled() || !_isMossLicenseValid())
			{
				throw new InvalidOperationException(PrjAdminResourceManager.GetLocalizedString("error_missing_SPEnterpriseLicenseForProjectLicense"));
			}
			productKey = productKey.Replace("-", string.Empty);
			if (productKey.Length != 25)
			{
				throw new ArgumentException(PrjAdminResourceManager.GetLocalizedString("error_ProductKeyLengthMismatch"));
			}
			string pKeyConfigFilePath = Path.Combine(SetupUtility.InstallLocationBinPath, "pkeyconfig-office.xrm-ms");
			PidKey pidKey = SetupLicensing.ValidatePidKey(productKey, "82503<````=````=````=````=`````>@@@@@", pKeyConfigFilePath);
			if (!IsValidProjectServerProductKey(pidKey))
			{
				throw new ArgumentException(PrjAdminResourceManager.GetLocalizedString("error_InvalidProjectServerProductKey"));
			}
			if (pidKey.Acid.Equals(SetupLicensingConstants.Acid.ProjectServer))
			{
				SetProductLicenseData(LicenseType.Full);
			}
			else if (pidKey.Acid.Equals(SetupLicensingConstants.Acid.ProjectServerTrial))
			{
				SetProductLicenseData(LicenseType.Trial);
			}
		}
	}

	internal static void DisableProjectServerLicense()
	{
		SetProductLicenseData(LicenseType.None);
	}

	internal static ProductLicense GetProjectServerLicense()
	{
		EnsureRegisteredForFarmConfigurationChangeEvent();
		return PsiService.Local.ProductLicense;
	}

	internal static void SetDelegatesForUnitTest(Func<bool> isSPO, Func<bool> isMossEnterpriseEnabled, Func<bool> isMossLicenseValid)
	{
		if (isSPO != null)
		{
			_isSPO = isSPO;
		}
		if (isMossEnterpriseEnabled != null)
		{
			_isMossEnterpriseEnabled = isMossEnterpriseEnabled;
		}
		if (isMossLicenseValid != null)
		{
			_isMossLicenseValid = isMossLicenseValid;
		}
	}

	private static void EnsureRegisteredForFarmConfigurationChangeEvent()
	{
		if (!_isSPO() && !_isRegisteredForFarmConfigurationChange)
		{
			FarmChangeEvents.RegisterForObjectChanged("ProjectServer_ProductLicense", OnFarmConfigurationChanged);
			UpdateProjectServerLicenseInfo();
			_isRegisteredForFarmConfigurationChange = true;
		}
	}

	private static bool IsMossEnterpriseEnabled()
	{
		return SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium);
	}

	private static void UpdateProjectServerLicenseInfo()
	{
		((SPPersistedObject)PsiService.Local).Uncache();
		_ = PsiService.Local.ProductLicense;
	}

	private static void OnFarmConfigurationChanged(Guid objectId, SPPersistedObjectChangeEvent changeEvent)
	{
		if (objectId.Equals(((SPPersistedObject)PsiService.Local.ProductLicense).Id))
		{
			UpdateProjectServerLicenseInfo();
		}
	}

	private static void SetProductLicenseData(LicenseType type)
	{
		EnsureRegisteredForFarmConfigurationChangeEvent();
		ProductLicense productLicense = PsiService.Local.ProductLicense;
		productLicense.Type = type;
		((SPPersistedObject)productLicense).Update();
		((SPPersistedObject)PsiService.Local).Update();
	}

	private static bool IsValidProjectServerProductKey(PidKey pidKey)
	{
		if (pidKey != null && pidKey.IsValid)
		{
			if (!pidKey.Acid.Equals(SetupLicensingConstants.Acid.ProjectServer))
			{
				return pidKey.Acid.Equals(SetupLicensingConstants.Acid.ProjectServerTrial);
			}
			return true;
		}
		return false;
	}

	private static bool IsSPO()
	{
		return SPFarm.IsSPO;
	}

	private static bool IsMossLicenseValid()
	{
		return !Licensing.HasExpired;
	}
}
