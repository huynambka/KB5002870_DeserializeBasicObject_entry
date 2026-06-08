using System;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D1C RID: 3356
	internal sealed class RemoteWebSiteDeploymentConstants
	{
		// Token: 0x04005003 RID: 20483
		public const int EstimatedDurationInMinutes = 5;

		// Token: 0x04005004 RID: 20484
		public const int WebDeployRetryCount = 5;

		// Token: 0x04005005 RID: 20485
		public const string WebSiteName = "WebSiteName";

		// Token: 0x04005006 RID: 20486
		public const string UpgradeWebSiteName = "UpgradeWebSiteName";

		// Token: 0x04005007 RID: 20487
		public const string UpgradeWebSiteHostName = "UpgradeWebSiteHostName";

		// Token: 0x04005008 RID: 20488
		public const string RemoteWebUrl = "RemoteWebUrl";

		// Token: 0x04005009 RID: 20489
		public const string ClientId = "ClientId";

		// Token: 0x0400500A RID: 20490
		public const string ClientSecret = "ClientSecret";

		// Token: 0x0400500B RID: 20491
		public const string SecondaryClientSecret = "SecondaryClientSecret";

		// Token: 0x0400500C RID: 20492
		public const string HostedAppSigningKey = "HostedAppSigningKey";

		// Token: 0x0400500D RID: 20493
		public const string Realm = "Realm";

		// Token: 0x0400500E RID: 20494
		public const string SqlAzureConnectionString = "SqlAzureConnectionString";

		// Token: 0x0400500F RID: 20495
		public const string DatabaseCredentialsTargetAppId = "DatabaseCredentialsTargetAppId";

		// Token: 0x04005010 RID: 20496
		public const string ServerReferenceId = "ServerReferenceId";

		// Token: 0x04005011 RID: 20497
		public const string DatabaseName = "DatabaseName";

		// Token: 0x04005012 RID: 20498
		public const string SecretState = "SecretState";

		// Token: 0x04005013 RID: 20499
		public const string UnencodedOAuthAppId = "UnencodedOAuthAppId";

		// Token: 0x04005014 RID: 20500
		public const string LastClientSecretUpdate = "LastClientSecretUpdate";

		// Token: 0x04005015 RID: 20501
		public const string ClientSecretExpirationDate = "ClientSecretExpirationDate";

		// Token: 0x04005016 RID: 20502
		public const string SecureStoreTargetApplicationName = "__RemoteAppManagementInfo__";

		// Token: 0x04005017 RID: 20503
		public const string RemoteWebSiteBaseUrl = "https://{0}";

		// Token: 0x04005018 RID: 20504
		public const string CreatedSecret = "CreatedSecret";

		// Token: 0x04005019 RID: 20505
		public const string RegisteredSecret = "RegisteredSecret";

		// Token: 0x0400501A RID: 20506
		public const string SwappedSecret = "SwappedSecret";

		// Token: 0x0400501B RID: 20507
		public const int AppSecretExpirationTimeYears = 3;

		// Token: 0x0400501C RID: 20508
		internal const string RemoteAppRedirectUrl = "https://{0}/Redirect_uri.aspx";

		// Token: 0x0400501D RID: 20509
		public const string WebSiteNameFormat = "{0}-{1}-{2}";
	}
}
