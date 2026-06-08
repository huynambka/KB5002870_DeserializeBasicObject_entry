using System;
using System.Windows.Forms;
using Microsoft.AnalysisServices.BackEnd;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.Common;

public static class ForwardCompatibility
{
	private enum DataModelCompatMode
	{
		Upgrade,
		AskFirst
	}

	private enum SupportedFeatures
	{
		TwoWayFiltering
	}

	private const string REGPATH = "Software\\Microsoft\\Office\\16.0\\Excel\\Options";

	private const string REGNAME = "DMCompatMode";

	private static bool _showHiddenItemsMessage = true;

	private static object itemsHaveBeenHiddenLock = new object();

	private static bool itemsHaveBeenHidden = false;

	public static bool ItemsHaveBeenHidden
	{
		get
		{
			lock (itemsHaveBeenHiddenLock)
			{
				return itemsHaveBeenHidden;
			}
		}
		set
		{
			lock (itemsHaveBeenHiddenLock)
			{
				if (!itemsHaveBeenHidden)
				{
					itemsHaveBeenHidden = value;
				}
			}
		}
	}

	private static DataModelCompatMode GetDataModelCompatMode
	{
		get
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Office\\16.0\\Excel\\Options");
			if (registryKey != null)
			{
				object value = registryKey.GetValue("DMCompatMode");
				if (value != null)
				{
					return (DataModelCompatMode)value;
				}
			}
			return DataModelCompatMode.AskFirst;
		}
	}

	public static bool ShowHiddenItemsMessage
	{
		get
		{
			if (_showHiddenItemsMessage)
			{
				return ItemsHaveBeenHidden;
			}
			return false;
		}
	}

	public static void DisableHiddenItemsMessage()
	{
		_showHiddenItemsMessage = false;
	}

	public static bool IsFeatureSupported(int feature)
	{
		return Enum.IsDefined(typeof(SupportedFeatures), feature);
	}

	public static bool UpgradeIfNeededAndAllowed(DataModelingSandbox sandbox, int feature, bool silentUpgrade)
	{
		if (!Enum.IsDefined(typeof(SupportedFeatures), feature))
		{
			return false;
		}
		if (feature == 0)
		{
			return UpgradeIfNeededAndAllowed(sandbox, 1200, SRCommon.FWC_TwoWayCrossFilter, silentUpgrade);
		}
		return false;
	}

	public static bool UpgradeIfNeededAndAllowed(DataModelingSandbox sandbox, int compatLevel, string feature, bool silentUpgrade)
	{
		if (compatLevel <= sandbox.DatabaseCompatibilityLevel)
		{
			return true;
		}
		if (sandbox.DatabaseCompatibilityLevel > 1103 || IsModelUpgradeAllowed(feature, silentUpgrade))
		{
			sandbox.EnsureTabularMetadata();
			return true;
		}
		return false;
	}

	private static bool IsModelUpgradeAllowed(string feature, bool silentUpgrade)
	{
		if (GetDataModelCompatMode == DataModelCompatMode.Upgrade)
		{
			return true;
		}
		if (silentUpgrade)
		{
			return true;
		}
		DialogResult dialogResult = MessageBox.Show(SRCommon.FWC_Warning(feature), SRCommon.FWC_Dialog, MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2);
		if (DialogResult.OK == dialogResult)
		{
			return true;
		}
		return false;
	}
}
