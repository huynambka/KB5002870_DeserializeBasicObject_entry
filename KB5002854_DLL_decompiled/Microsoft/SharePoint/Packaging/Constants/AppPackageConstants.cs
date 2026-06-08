using System;

namespace Microsoft.SharePoint.Packaging.Constants;

internal static class AppPackageConstants
{
	internal const string AppPackageNamespace = "http://schemas.microsoft.com/sharepoint/2012/app";

	internal const string AppPackageManifestNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/manifest";

	internal const string SharePointNamespace = "http://schemas.microsoft.com/sharepoint/";

	internal const string AppPackageRootName = "App";

	internal const string ExtractionDirectory = "extract";

	internal const string DefaultPackageName = "package.app";

	internal const string AppManifestXsdPath = "template\\xml\\appmanifest.xsd";

	internal const string AppPartConfigXsdPath = "template\\xml\\apppartconfig.xsd";

	internal const int AppPackageMaximumSize = 104857600;

	internal const int AppManifestMaximumSize = 131072;

	internal const int AppPackageMaxNumberOfParts = 1000;

	internal const int IconHeight = 96;

	internal const int IconWidth = 96;

	internal const string AppWebUrlToken = "appWebUrl";

	internal const string AppWebUrlTildeToken = "~appWebUrl";

	internal const string AppWebUrlCurlyBraceToken = "{AppWebUrl}";

	internal const string RemoteAppWebUrlToken = "remoteAppUrl";

	internal const string RemoteAppWebUrlTildeToken = "~remoteAppUrl";

	internal const string RemoteAppWebUrlCurlyBraceToken = "{RemoteAppUrl}";

	internal const string HostUrlToken = "hostUrl";

	internal const string HostUrlTildeToken = "~hostUrl";

	internal const string HostUrlCurlyBraceToken = "{HostUrl}";

	internal const string HostTitleToken = "hostTitle";

	internal const string HostTitleTildeToken = "~hostTitle";

	internal const string HostTitleCurlyBraceToken = "{HostTitle}";

	internal const string HostLogoUrlToken = "hostLogoUrl";

	internal const string HostLogoUrlTildeToken = "~hostLogoUrl";

	internal const string HostLogoUrlCurlyBraceToken = "{HostLogoUrl}";

	internal const string StandardTokensToken = "standardTokens";

	internal const string StandardTokensCurlyBraceToken = "{StandardTokens}";

	internal const string ClientTagCurlyBraceToken = "{ClientTag}";

	internal const string ProductNumberCurlyBraceToken = "{ProductNumber}";

	internal const string ClientTagTokenQueryParameterName = "SPClientTag";

	internal const string ProductNumberTokenQueryParameterName = "SPProductNumber";

	internal const string TargetWebManifestSharePointProductVersion = "15.0";

	internal const string DefaultType = "Microsoft.SharePoint.Extensions.App.Default";

	internal const string ResourceFileRegEx = "^[R|r]esources\\.([a-zA-Z0-9\\-]{2,32})\\.resx$";

	internal const string ResourcesStringRegEx = "^\\$Resources:.+;$";

	internal const string DefaultAppSQLCollation = "SQL_Latin1_General_CP1_CI_AS";

	internal const string FeatureNode = "Feature";

	internal const string FeatureNameAttribute = "Title";

	internal const string FeatureIdAttribute = "Id";

	internal const string FeatureDescriptionAttribute = "Description";

	internal const string FeatureScopeAttribute = "Scope";

	internal const string ClientSideComponentNode = "ClientSideComponent";

	internal const string ClientSideComponentIdAttribute = "Id";

	internal const string ClientSideComponentTypeAttribute = "Type";

	internal const string ClientSideComponentNameAttribute = "Name";

	internal const string ClientSideComponentManifestAttribute = "ComponentManifest";

	internal const string ClientSideComponentManifestTypeAttribute = "ManifestType";

	internal const string ClientSideComponentManifestVersionAttribute = "ManifestVersion";

	internal const string ClientSideComponentReturnIfCustomScriptDisabled = "ReturnIfCustomScriptDisabled";

	internal static readonly Version CurrentVersion = new Version("15.0.0.0");
}
