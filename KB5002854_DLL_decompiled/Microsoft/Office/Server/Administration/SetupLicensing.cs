using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.EvaluatorModeProvisioning;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Administration;

internal static class SetupLicensing
{
	internal static SetupLicensingConstants.Products InstalledOfficeServersProduct
	{
		get
		{
			SetupLicensingConstants.Products products = SetupLicensingConstants.Products.Unknown;
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.OfficeServer))
			{
				return SetupLicensingConstants.Products.OfficeServer;
			}
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.ProjectServer))
			{
				return SetupLicensingConstants.Products.ProjectServer;
			}
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.InfoPathFormsServer))
			{
				return SetupLicensingConstants.Products.FormsServer;
			}
			if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.WacServer))
			{
				return SetupLicensingConstants.Products.WacServer;
			}
			throw new SetupLicensingException(StringResourceManager.GetString("UnknownProductType"));
		}
	}

	internal static Guid DominantInstalledProduct
	{
		get
		{
			bool isFarmTrial = Licensing.IsFarmTrial;
			if (IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerStandardTrial, SetupLicensingConstants.Acid.OfficeServerStandard))
			{
				if (isFarmTrial)
				{
					return SetupLicensingConstants.Acid.OfficeServerStandardTrial;
				}
				return SetupLicensingConstants.Acid.OfficeServerStandard;
			}
			if (IsProductInstalled(SetupLicensingConstants.Acid.ProjectServerTrial, SetupLicensingConstants.Acid.ProjectServer))
			{
				if (isFarmTrial)
				{
					return SetupLicensingConstants.Acid.ProjectServerTrial;
				}
				return SetupLicensingConstants.Acid.ProjectServer;
			}
			if (IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium))
			{
				if (isFarmTrial)
				{
					return SetupLicensingConstants.Acid.OfficeServerPremiumTrial;
				}
				return SetupLicensingConstants.Acid.OfficeServerPremium;
			}
			if (IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerFisStandardTrial, SetupLicensingConstants.Acid.OfficeServerFisStandard))
			{
				if (isFarmTrial)
				{
					return SetupLicensingConstants.Acid.OfficeServerFisStandardTrial;
				}
				return SetupLicensingConstants.Acid.OfficeServerFisStandard;
			}
			if (IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerFisEnterpriseTrial, SetupLicensingConstants.Acid.OfficeServerFisEnterprise))
			{
				if (isFarmTrial)
				{
					return SetupLicensingConstants.Acid.OfficeServerFisEnterpriseTrial;
				}
				return SetupLicensingConstants.Acid.OfficeServerFisEnterprise;
			}
			return SetupLicensingConstants.Acid.Wss;
		}
	}

	internal static bool IsProductInstalled(params Guid[] products)
	{
		bool flag = false;
		foreach (Guid guid in products)
		{
			foreach (Guid product in SPFarm.Local.Products)
			{
				if (product == guid)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	internal static List<Guid> RetrieveValidConversionAcids(Guid installedProduct)
	{
		List<Guid> list = new List<Guid>();
		if (installedProduct == SetupLicensingConstants.Acid.OfficeServerStandardTrial)
		{
			list.Add(SetupLicensingConstants.Acid.OfficeServerStandard);
			list.Add(SetupLicensingConstants.Acid.OfficeServerPremiumTrial);
			list.Add(SetupLicensingConstants.Acid.OfficeServerPremium);
		}
		else if (installedProduct == SetupLicensingConstants.Acid.OfficeServerStandard)
		{
			list.Add(SetupLicensingConstants.Acid.OfficeServerPremium);
		}
		else if (installedProduct == SetupLicensingConstants.Acid.OfficeServerFisStandardTrial)
		{
			list.Add(SetupLicensingConstants.Acid.OfficeServerFisStandard);
		}
		else if (installedProduct == SetupLicensingConstants.Acid.OfficeServerPremiumTrial)
		{
			list.Add(SetupLicensingConstants.Acid.OfficeServerPremium);
		}
		else if (installedProduct == SetupLicensingConstants.Acid.ProjectServerTrial)
		{
			list.Add(SetupLicensingConstants.Acid.ProjectServer);
		}
		return list;
	}

	internal static PidKey ValidatePidKey(string productKey, string pidKeyTemplate, string pKeyConfigFilePath)
	{
		PidKey pidKey = null;
		try
		{
			pidKey = new PidKey(productKey, pidKeyTemplate, pKeyConfigFilePath);
			uint num = pidKey.Validate();
			if (num != 0)
			{
				ULS.SendTraceTag(947337528u, ULSCat.msoulscat_setuplicensing_cs, ULSTraceLevel.High, "The PidKey entered is not valid. Error code: {0}", num);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(926447982u, ULSCat.msoulscat_OSRV_SetupUpgrade, ex);
		}
		return pidKey;
	}

	internal static string GetErrorMessageFromErrorCode(SetupLicensingError errorCode)
	{
		string text = null;
		return errorCode switch
		{
			SetupLicensingError.Success => string.Empty, 
			SetupLicensingError.InvalidPidKey => StringResourceManager.GetString("InvalidProductKey"), 
			SetupLicensingError.OutOfRangePidKey => StringResourceManager.GetString("OutOfRangeProductKey"), 
			_ => StringResourceManager.GetString("SetupLicensingUnknownError"), 
		};
	}

	internal static void UpdateRegisteredLicenseTypeFromTrialToLicensed()
	{
		try
		{
			ArrayList arrayList = OfficeServerProducts.RetrieveInstalledOfficeServerProductGuids();
			foreach (Guid item in arrayList)
			{
				string name = "SOFTWARE\\Microsoft\\Office\\16.0\\Registration\\{" + item.ToString() + "}";
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name, writable: true);
				if (registryKey == null)
				{
					ULS.SendTraceTag(947337529u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Unable to locate registered license type for installed product");
					throw new SetupLicensingException(StringResourceManager.GetString("RegisteredLicenseTypeConversionFailure"));
				}
				if ((int)registryKey.GetValue("LicenseType", -1) != 0)
				{
					registryKey.SetValue("LicenseType", 0, RegistryValueKind.DWord);
					ULS.SendTraceTag(947337569u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Updating license type to licensed for product {{{0}}}", item);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(947337570u, ULSCat.msoulscat_OSRV_SetupUpgrade, ex, "Unable to update registered license type for installed product");
			throw new SetupLicensingException(StringResourceManager.GetString("RegisteredLicenseTypeConversionFailure"));
		}
	}

	internal static void ConvertLicenseStateInFarm(Guid fromId, Guid toId, bool overwrite)
	{
		List<Guid> list = new List<Guid>(SPFarm.Local.Products);
		if (list.Contains(fromId) && overwrite)
		{
			list.Remove(fromId);
		}
		list.Add(toId);
		SPFarm.Local.Products = list;
	}
}
