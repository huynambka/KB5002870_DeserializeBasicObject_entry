using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class ApplicationSettings
{
	public enum BooleanSettings
	{
		UseCrossOriginStaticScripts,
		NewDocumentUIBRSSettingIsEnabled,
		NewDocumentTemplateUIBRSSettingIsEnabled,
		OpenDocumentUIBRSSettingIsEnabled,
		MruUpdateRequestBRSSettingIsEnabled,
		UploadTemplateOnBootIsEnabled,
		LicenseCheckForEditIsEnabled,
		DocumentNameInJewelInfoMenuBrsIsEnabled,
		DocChatIsBrsEnabled,
		DocChatIsEditorsTableDependent,
		BasicChatIsBrsEnabled,
		BasicChatAvailabilityRestrictedByAppAndHost,
		IsSaveACopyBrsEnabled,
		IsSaveAsToHostBrsEnabled,
		IsRenameDialogBrsEnabled,
		IsWheresSaveButtonBrsEnabled,
		IsSaveToCloudStorageBrsEnabled,
		ReloadHostPageWhenHostCanaryInvalid,
		SwitcherEnabledForApp,
		IncludeAnimationLibraryOnPage,
		IncludeCommonIntlOnPage,
		IsInsertMoreSymbolsBrsEnabled,
		IsBetterErrorHandlingEnabled,
		SkipTemplateUploadInCreateNew,
		IsInsightsEnabled,
		IsSaveToAnotherFolderEnabled,
		IsWacServerSaveAsEnabled,
		IsAriaLoggingEnabled
	}

	public enum IntegerSettings
	{
		ClientRequestManagerMaxConnections,
		ClientRequestManagerDefaultQueueTimeMs,
		ClientRequestManagerDefaultSentTimeMs
	}

	public class Builder
	{
		private readonly ApplicationSettings _applicationSettings;

		public void Set(BooleanSettings setting, bool value)
		{
			Set(setting, value, _applicationSettings._booleanSettings);
		}

		public void Set(IntegerSettings setting, int value)
		{
			Set(setting, value, _applicationSettings._integerSettings);
		}

		private void Set<TKey, TValue>(TKey setting, TValue value, Dictionary<TKey, TValue> dictionary)
		{
			dictionary[setting] = value;
		}

		public Builder()
		{
			_applicationSettings = new ApplicationSettings();
			Set(IntegerSettings.ClientRequestManagerMaxConnections, 2);
			Set(IntegerSettings.ClientRequestManagerDefaultQueueTimeMs, 0);
			Set(IntegerSettings.ClientRequestManagerDefaultSentTimeMs, 0);
		}

		public ApplicationSettings GetApplicationSettings()
		{
			return new ApplicationSettings(_applicationSettings);
		}
	}

	private readonly Dictionary<BooleanSettings, bool> _booleanSettings = new Dictionary<BooleanSettings, bool>();

	private readonly Dictionary<IntegerSettings, int> _integerSettings = new Dictionary<IntegerSettings, int>();

	public bool Get(BooleanSettings setting)
	{
		return GetFromDictionaryOrDefault(setting, _booleanSettings);
	}

	public int Get(IntegerSettings setting)
	{
		return GetFromDictionaryOrDefault(setting, _integerSettings);
	}

	private TValue GetFromDictionaryOrDefault<TKey, TValue>(TKey setting, Dictionary<TKey, TValue> dictionary)
	{
		dictionary.TryGetValue(setting, out var value);
		return value;
	}

	private ApplicationSettings()
	{
	}

	private ApplicationSettings(ApplicationSettings source)
	{
		_booleanSettings = new Dictionary<BooleanSettings, bool>(source._booleanSettings);
		_integerSettings = new Dictionary<IntegerSettings, int>(source._integerSettings);
	}
}
