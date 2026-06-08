using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.DatabaseProvider;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DatabaseContext
{
	private readonly Dictionary<string, string> m_appProperties = new Dictionary<string, string>();

	public ServerContext Server { get; set; }

	public string DatabaseName { get; set; }

	public PackageSource PackageSource { get; set; }

	public string PackageType { get; set; }

	public string Collation { get; set; }

	public int InstallationLocaleId { get; set; }

	public Guid SiteId { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public Guid AppInstanceId { get; set; }

	public string TimeZone { get; set; }

	public string DatabaseSize { get; set; }

	public Guid ProductId { get; set; }

	public Guid DacId { get; set; }

	public Version AppVersion { get; set; }

	public string AppTitle { get; set; }

	public bool Reserved { get; set; }

	public Dictionary<string, string> AppProperties => m_appProperties;

	[Obsolete("Specify the installationLocaleId parameter.")]
	public DatabaseContext(ServerContext serverContext, string databaseName, PackageSource packageSource, string packageType, string collation, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, string databaseSize)
		: this(serverContext, databaseName, packageSource, packageType, collation, 1033, siteId, siteSubscriptionId, appInstanceId, timeZoneId, databaseSize)
	{
	}

	public DatabaseContext(ServerContext serverContext, string databaseName, PackageSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, string databaseSize)
		: this(serverContext, databaseName, packageSource, packageType, collation, installationLocaleId, siteId, siteSubscriptionId, appInstanceId, timeZoneId, databaseSize, Guid.NewGuid(), new Version(1, 0, 0, 0), string.Empty, Guid.NewGuid(), reserved: false)
	{
	}

	public DatabaseContext(ServerContext serverContext, string databaseName, PackageSource packageSource, string packageType, string collation, int installationLocaleId, Guid siteId, Guid siteSubscriptionId, Guid appInstanceId, string timeZoneId, string databaseSize, Guid productId, Version version, string appTitle, Guid dacId, bool reserved)
	{
		if (serverContext == null)
		{
			throw new ArgumentNullException("serverContext");
		}
		if (string.IsNullOrEmpty(databaseName))
		{
			throw new ArgumentNullException("databaseName");
		}
		Server = serverContext;
		DatabaseName = databaseName;
		PackageSource = packageSource;
		PackageType = packageType;
		Collation = collation;
		InstallationLocaleId = installationLocaleId;
		SiteId = siteId;
		SiteSubscriptionId = siteSubscriptionId;
		AppInstanceId = appInstanceId;
		TimeZone = timeZoneId;
		DatabaseSize = databaseSize;
		ProductId = productId;
		AppVersion = version;
		AppTitle = appTitle;
		DacId = dacId;
		Reserved = reserved;
	}

	public void AddProperties(Dictionary<string, string> properties)
	{
		foreach (KeyValuePair<string, string> property in properties)
		{
			AppProperties[property.Key] = property.Value;
		}
	}

	private DatabaseContext()
	{
	}
}
