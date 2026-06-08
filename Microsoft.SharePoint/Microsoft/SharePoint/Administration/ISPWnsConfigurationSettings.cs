using System;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001746 RID: 5958
	internal interface ISPWnsConfigurationSettings
	{
		// Token: 0x17004C1B RID: 19483
		// (get) Token: 0x0600F694 RID: 63124
		Uri AuthTokenUrlInternal { get; }

		// Token: 0x17004C1C RID: 19484
		// (get) Token: 0x0600F695 RID: 63125
		string ChannelScopeInternal { get; }

		// Token: 0x17004C1D RID: 19485
		// (get) Token: 0x0600F696 RID: 63126
		string ClientIdInternal { get; }

		// Token: 0x17004C1E RID: 19486
		// (get) Token: 0x0600F697 RID: 63127
		string ClientSecretInternal { get; }

		// Token: 0x17004C1F RID: 19487
		// (get) Token: 0x0600F698 RID: 63128
		uint MaxAuthFailureRetries { get; }

		// Token: 0x17004C20 RID: 19488
		// (get) Token: 0x0600F699 RID: 63129
		uint MaxConnectionFailureRetries { get; }

		// Token: 0x17004C21 RID: 19489
		// (get) Token: 0x0600F69A RID: 63130
		uint DefaultContinueAfterSeconds { get; }

		// Token: 0x17004C22 RID: 19490
		// (get) Token: 0x0600F69B RID: 63131
		uint MinContinueAfterSeconds { get; }

		// Token: 0x17004C23 RID: 19491
		// (get) Token: 0x0600F69C RID: 63132
		uint MaxContinueAfterSeconds { get; }

		// Token: 0x17004C24 RID: 19492
		// (get) Token: 0x0600F69D RID: 63133
		uint NotificationBatchSize { get; }

		// Token: 0x17004C25 RID: 19493
		// (get) Token: 0x0600F69E RID: 63134
		uint NotificationBatchTimeout { get; }

		// Token: 0x17004C26 RID: 19494
		// (get) Token: 0x0600F69F RID: 63135
		X509Certificate2 Certificate { get; }

		// Token: 0x17004C27 RID: 19495
		// (get) Token: 0x0600F6A0 RID: 63136
		string ApplicationSidInternal { get; }

		// Token: 0x17004C28 RID: 19496
		// (get) Token: 0x0600F6A1 RID: 63137
		uint MaxConcurrentThreads { get; }

		// Token: 0x17004C29 RID: 19497
		// (get) Token: 0x0600F6A2 RID: 63138
		uint MaxQueueLength { get; }

		// Token: 0x17004C2A RID: 19498
		// (get) Token: 0x0600F6A3 RID: 63139
		string WebPushAppServerPublicKey { get; }

		// Token: 0x0600F6A4 RID: 63140
		bool IsNotificationUrlAllowed(Uri notificationUrl);

		// Token: 0x17004C2B RID: 19499
		// (get) Token: 0x0600F6A5 RID: 63141
		ReadOnlyCollection<string> AllowedNotificationUrlDomainsInternal { get; }

		// Token: 0x0600F6A6 RID: 63142
		string GetWebPushAppServerKey(string publicKey);
	}
}
