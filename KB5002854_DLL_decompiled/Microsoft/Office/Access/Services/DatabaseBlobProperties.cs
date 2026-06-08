using System;
using System.Collections.Specialized;
using System.Globalization;

namespace Microsoft.Office.Access.Services;

internal class DatabaseBlobProperties : BlobProperties
{
	internal class DatabaseBlobPropertyName
	{
		public const string AppUrl = "AppUrl";

		public const string AppTemplate = "AppTemplate";

		public const string LocaleId = "LocaleId";

		public const string DatabaseName = "DatabaseName";

		public const string AppInstanceId = "AppInstanceId";

		public const string SubscriptionId = "SubscriptionId";

		public const string ServerReferenceId = "ServerReferenceId";

		public const string LastAccessedDate = "LastAccessedDateUtc";
	}

	private const string DefaultStringProperty = "None";

	public string AppUrl
	{
		get
		{
			return base.Properties["AppUrl"];
		}
		private set
		{
			base.Properties["AppUrl"] = ((!string.IsNullOrEmpty(value)) ? value : "None");
		}
	}

	public string AppTemplate
	{
		get
		{
			return base.Properties["AppTemplate"];
		}
		private set
		{
			base.Properties["AppTemplate"] = ((!string.IsNullOrEmpty(value)) ? value : "None");
		}
	}

	public string DatabaseName
	{
		get
		{
			return base.Properties["DatabaseName"];
		}
		private set
		{
			base.Properties["DatabaseName"] = value;
		}
	}

	public Guid AppInstanceId
	{
		get
		{
			if (!Guid.TryParse(base.Properties["AppInstanceId"], out var result))
			{
				return Guid.Empty;
			}
			return result;
		}
		private set
		{
			base.Properties["AppInstanceId"] = value.ToString();
		}
	}

	public Guid ServerReferenceId
	{
		get
		{
			if (!Guid.TryParse(base.Properties["ServerReferenceId"], out var result))
			{
				return Guid.Empty;
			}
			return result;
		}
		private set
		{
			base.Properties["ServerReferenceId"] = value.ToString();
		}
	}

	public Guid SubscriptionId
	{
		get
		{
			if (!Guid.TryParse(base.Properties["SubscriptionId"], out var result))
			{
				return Guid.Empty;
			}
			return result;
		}
		private set
		{
			base.Properties["SubscriptionId"] = value.ToString();
		}
	}

	public int LocaleId
	{
		get
		{
			if (!int.TryParse(base.Properties["LocaleId"], out var result))
			{
				return 0;
			}
			return result;
		}
		private set
		{
			base.Properties["LocaleId"] = value.ToString(CultureInfo.InvariantCulture);
		}
	}

	public DateTime? LastAccessedDate
	{
		get
		{
			if (!DateTime.TryParse(base.Properties["LastAccessedDateUtc"], out var result))
			{
				return null;
			}
			return result;
		}
		private set
		{
			base.Properties["LastAccessedDateUtc"] = value.ToString();
		}
	}

	internal DatabaseBlobProperties(string url, string template, int localeId, string databaseName, Guid instanceId, Guid subscriptionId, Guid serverId, DateTime? lastAccessedDate)
		: base(new NameValueCollection())
	{
		AppUrl = url;
		AppTemplate = template;
		LocaleId = localeId;
		DatabaseName = databaseName;
		AppInstanceId = instanceId;
		SubscriptionId = subscriptionId;
		ServerReferenceId = serverId;
		LastAccessedDate = lastAccessedDate;
	}

	public DatabaseBlobProperties(IBlobProperties blob)
		: base(blob.Url, blob.Name, blob.Container, blob.Length, blob.LastModifiedUtc, blob.Properties)
	{
	}
}
