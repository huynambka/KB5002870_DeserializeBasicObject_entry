using System;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal sealed class SiteServicesAddinsDefines
{
	internal const bool SettingsEnabledDefault = false;

	internal const string SettingsNamespaceDefault = "";

	internal const string SettingsHeadScriptDefault = "";

	internal const string SettingsHtmlStartBodyDefault = "";

	internal const string SettingsHtmlEndBodyDefault = "";

	internal const string SiteServicesAddinsListName = "SiteServicesAddins";

	internal const string SiteServicesAddinsFeatureName = "SiteServicesAddins";

	internal const string SiteServicesAddinsControlIdFieldName = "SiteServicesAddinsControlId";

	internal const string SiteServicesAddinsControlIdGuid = "28E06273-FEAD-48D9-A728-6B032BCFCA9C";

	internal const string SiteServicesAddinsPropertyBagKey = "_SiteServicesAddinsPropertyBag";

	internal const string SiteServicesAddinsSocialPluginTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n                <webParts>\r\n\t                <webPart xmlns=\"http://schemas.microsoft.com/WebPart/v3\">\r\n\t\t                <metaData>\r\n\t\t\t                <type name=\r\n                \"Microsoft.SharePoint.WebPartPages.ScriptEditorWebPart, Microsoft.SharePoint, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" />\r\n\t\t\t                <importErrorMessage>$Resources:core,ImportErrorMessage;</importErrorMessage>\r\n\t\t                </metaData>\r\n\t\t                <data>\r\n\t\t\t                <properties>\r\n\t\t\t\t                <property name=\"Title\" type=\"string\">{0}</property>\r\n\t\t\t\t                <property name=\"Description\" type=\"string\">{1}</property>\r\n                                <property name=\"Content\" type=\"string\">{2}</property>\r\n\t\t\t\t                <property name=\"ChromeType\" type=\"chrometype\">None</property>\r\n\t\t\t                </properties>\r\n\t\t                </data>\r\n\t                </webPart>\r\n                </webParts>";

	internal const string SiteServicesAddinsSocialPluginWebPartGroupFieldId = "423da382-317c-4cac-bd14-9cd39192791c";

	internal static readonly Guid SettingsIdDefault = Guid.Empty;

	internal static readonly string SettingsTitleDefault = Resources.GetString("SiteServicesAddinsDefaultAddinTitle");

	internal static readonly string SettingsDescriptionDefault = Resources.GetString("SiteServicesAddinsDefaultAddinDescription");

	internal static readonly string SiteServicesAddinsReusableContentCategory = Resources.GetString("SiteServicesAddinsReusableContentCategory");

	internal static readonly string SiteServicesAddinsReusableContentSocialPluginView = Resources.GetString("SiteServicesAddinsReusableContentSocialPluginView");

	internal static string SiteServicesAddinsSocialPluginWebPartsGroup => Resources.GetString("SiteServicesAddinsSocialPluginWebPartsGroup");
}
