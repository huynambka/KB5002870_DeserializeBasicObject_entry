namespace Microsoft.Office.Web.Common;

public class WordOcsHelperSettings : IWordOcsHelperSettings
{
	public static WordOcsHelperSettings Instance = new WordOcsHelperSettings();

	public bool ActiveTrafficFolderOverrideIsEnabled => Config.GetValue("WordOcsActiveTrafficFolderOverrideIsEnabled", defaultValue: false);
}
