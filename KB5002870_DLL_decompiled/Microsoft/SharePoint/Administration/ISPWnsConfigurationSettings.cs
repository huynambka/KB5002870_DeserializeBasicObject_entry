using System;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.SharePoint.Administration;

internal interface ISPWnsConfigurationSettings
{
	Uri AuthTokenUrlInternal { get; }

	string ChannelScopeInternal { get; }

	string ClientIdInternal { get; }

	string ClientSecretInternal { get; }

	uint MaxAuthFailureRetries { get; }

	uint MaxConnectionFailureRetries { get; }

	uint DefaultContinueAfterSeconds { get; }

	uint MinContinueAfterSeconds { get; }

	uint MaxContinueAfterSeconds { get; }

	uint NotificationBatchSize { get; }

	uint NotificationBatchTimeout { get; }

	X509Certificate2 Certificate { get; }

	string ApplicationSidInternal { get; }

	uint MaxConcurrentThreads { get; }

	uint MaxQueueLength { get; }

	string WebPushAppServerPublicKey { get; }

	ReadOnlyCollection<string> AllowedNotificationUrlDomainsInternal { get; }

	bool IsNotificationUrlAllowed(Uri notificationUrl);

	string GetWebPushAppServerKey(string publicKey);
}
