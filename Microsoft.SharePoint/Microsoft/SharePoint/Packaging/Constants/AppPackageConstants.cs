using System;

namespace Microsoft.SharePoint.Packaging.Constants
{
	// Token: 0x02001D68 RID: 7528
	internal static class AppPackageConstants
	{
		// Token: 0x0400C3FC RID: 50172
		internal const string AppPackageNamespace = "http://schemas.microsoft.com/sharepoint/2012/app";

		// Token: 0x0400C3FD RID: 50173
		internal const string AppPackageManifestNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/manifest";

		// Token: 0x0400C3FE RID: 50174
		internal const string SharePointNamespace = "http://schemas.microsoft.com/sharepoint/";

		// Token: 0x0400C3FF RID: 50175
		internal const string AppPackageRootName = "App";

		// Token: 0x0400C400 RID: 50176
		internal const string ExtractionDirectory = "extract";

		// Token: 0x0400C401 RID: 50177
		internal const string DefaultPackageName = "package.app";

		// Token: 0x0400C402 RID: 50178
		internal const string AppManifestXsdPath = "template\\xml\\appmanifest.xsd";

		// Token: 0x0400C403 RID: 50179
		internal const string AppPartConfigXsdPath = "template\\xml\\apppartconfig.xsd";

		// Token: 0x0400C404 RID: 50180
		internal const int AppPackageMaximumSize = 104857600;

		// Token: 0x0400C405 RID: 50181
		internal const int AppManifestMaximumSize = 131072;

		// Token: 0x0400C406 RID: 50182
		internal const int AppPackageMaxNumberOfParts = 1000;

		// Token: 0x0400C407 RID: 50183
		internal const int IconHeight = 96;

		// Token: 0x0400C408 RID: 50184
		internal const int IconWidth = 96;

		// Token: 0x0400C409 RID: 50185
		internal const string AppWebUrlToken = "appWebUrl";

		// Token: 0x0400C40A RID: 50186
		internal const string AppWebUrlTildeToken = "~appWebUrl";

		// Token: 0x0400C40B RID: 50187
		internal const string AppWebUrlCurlyBraceToken = "{AppWebUrl}";

		// Token: 0x0400C40C RID: 50188
		internal const string RemoteAppWebUrlToken = "remoteAppUrl";

		// Token: 0x0400C40D RID: 50189
		internal const string RemoteAppWebUrlTildeToken = "~remoteAppUrl";

		// Token: 0x0400C40E RID: 50190
		internal const string RemoteAppWebUrlCurlyBraceToken = "{RemoteAppUrl}";

		// Token: 0x0400C40F RID: 50191
		internal const string HostUrlToken = "hostUrl";

		// Token: 0x0400C410 RID: 50192
		internal const string HostUrlTildeToken = "~hostUrl";

		// Token: 0x0400C411 RID: 50193
		internal const string HostUrlCurlyBraceToken = "{HostUrl}";

		// Token: 0x0400C412 RID: 50194
		internal const string HostTitleToken = "hostTitle";

		// Token: 0x0400C413 RID: 50195
		internal const string HostTitleTildeToken = "~hostTitle";

		// Token: 0x0400C414 RID: 50196
		internal const string HostTitleCurlyBraceToken = "{HostTitle}";

		// Token: 0x0400C415 RID: 50197
		internal const string HostLogoUrlToken = "hostLogoUrl";

		// Token: 0x0400C416 RID: 50198
		internal const string HostLogoUrlTildeToken = "~hostLogoUrl";

		// Token: 0x0400C417 RID: 50199
		internal const string HostLogoUrlCurlyBraceToken = "{HostLogoUrl}";

		// Token: 0x0400C418 RID: 50200
		internal const string StandardTokensToken = "standardTokens";

		// Token: 0x0400C419 RID: 50201
		internal const string StandardTokensCurlyBraceToken = "{StandardTokens}";

		// Token: 0x0400C41A RID: 50202
		internal const string ClientTagCurlyBraceToken = "{ClientTag}";

		// Token: 0x0400C41B RID: 50203
		internal const string ProductNumberCurlyBraceToken = "{ProductNumber}";

		// Token: 0x0400C41C RID: 50204
		internal const string ClientTagTokenQueryParameterName = "SPClientTag";

		// Token: 0x0400C41D RID: 50205
		internal const string ProductNumberTokenQueryParameterName = "SPProductNumber";

		// Token: 0x0400C41E RID: 50206
		internal const string TargetWebManifestSharePointProductVersion = "15.0";

		// Token: 0x0400C41F RID: 50207
		internal const string DefaultType = "Microsoft.SharePoint.Extensions.App.Default";

		// Token: 0x0400C420 RID: 50208
		internal const string ResourceFileRegEx = "^[R|r]esources\\.([a-zA-Z0-9\\-]{2,32})\\.resx$";

		// Token: 0x0400C421 RID: 50209
		internal const string ResourcesStringRegEx = "^\\$Resources:.+;$";

		// Token: 0x0400C422 RID: 50210
		internal const string DefaultAppSQLCollation = "SQL_Latin1_General_CP1_CI_AS";

		// Token: 0x0400C423 RID: 50211
		internal const string FeatureNode = "Feature";

		// Token: 0x0400C424 RID: 50212
		internal const string FeatureNameAttribute = "Title";

		// Token: 0x0400C425 RID: 50213
		internal const string FeatureIdAttribute = "Id";

		// Token: 0x0400C426 RID: 50214
		internal const string FeatureDescriptionAttribute = "Description";

		// Token: 0x0400C427 RID: 50215
		internal const string FeatureScopeAttribute = "Scope";

		// Token: 0x0400C428 RID: 50216
		internal const string ClientSideComponentNode = "ClientSideComponent";

		// Token: 0x0400C429 RID: 50217
		internal const string ClientSideComponentIdAttribute = "Id";

		// Token: 0x0400C42A RID: 50218
		internal const string ClientSideComponentTypeAttribute = "Type";

		// Token: 0x0400C42B RID: 50219
		internal const string ClientSideComponentNameAttribute = "Name";

		// Token: 0x0400C42C RID: 50220
		internal const string ClientSideComponentManifestAttribute = "ComponentManifest";

		// Token: 0x0400C42D RID: 50221
		internal const string ClientSideComponentManifestTypeAttribute = "ManifestType";

		// Token: 0x0400C42E RID: 50222
		internal const string ClientSideComponentManifestVersionAttribute = "ManifestVersion";

		// Token: 0x0400C42F RID: 50223
		internal const string ClientSideComponentReturnIfCustomScriptDisabled = "ReturnIfCustomScriptDisabled";

		// Token: 0x0400C430 RID: 50224
		internal static readonly Version CurrentVersion = new Version("15.0.0.0");
	}
}
