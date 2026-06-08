namespace Microsoft.AnalysisServices.Streaming.Configuration;

internal static class Constants
{
	public static class SspmConfiguration
	{
		public static class ServiceId
		{
			public const string AttributeName = "serviceId";
		}

		public static class ClientCertificate
		{
			public static class Thumbprint
			{
				public const string AttributeName = "thumbprint";
			}

			public const string ElementName = "clientCertificate";
		}

		public static class UsageTracker
		{
			public const string ElementName = "usageTracker";
		}

		public static class Servers
		{
			public static class Item
			{
				public static class Server
				{
					public const string AttributeName = "server";
				}
			}

			public const string CollectionName = "servers";
		}

		public const string SectionName = "sspm";
	}
}
