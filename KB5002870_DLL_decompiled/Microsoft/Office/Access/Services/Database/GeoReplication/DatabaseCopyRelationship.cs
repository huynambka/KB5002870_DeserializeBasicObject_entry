using System.Globalization;

namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class DatabaseCopyRelationship
{
	public DatabaseStatus PrimaryStatus { get; private set; }

	public DatabaseStatus SecondaryStatus { get; private set; }

	public DatabaseCopyRelationship(DatabaseStatus primaryStatus, DatabaseStatus secondaryStatus)
	{
		PrimaryStatus = primaryStatus;
		SecondaryStatus = secondaryStatus;
	}

	public static bool DatabaseExists(DatabaseStatus status)
	{
		return status != null;
	}

	public static bool HasCopyRecord(DatabaseStatus status)
	{
		if (DatabaseExists(status))
		{
			return status.HasCopyRecord();
		}
		return false;
	}

	public static bool DatabaseExistsWithoutCopyRecord(DatabaseStatus status)
	{
		if (!DatabaseExists(status))
		{
			return !HasCopyRecord(status);
		}
		return true;
	}

	public bool IsCopyValid()
	{
		if (PrimaryStatus != null && SecondaryStatus != null && PrimaryStatus.IsCopyValid())
		{
			return SecondaryStatus.IsCopyValid();
		}
		return false;
	}

	public bool IsPrimaryCopy(IDatabaseServerConfiguration databaseServerConfiguration)
	{
		return IsCopyPartner(PrimaryStatus, databaseServerConfiguration.SecondaryServerName);
	}

	public static bool AreCopyPair(IDatabaseServerConfiguration databaseServerConfiguration, DatabaseStatus primaryStatus, DatabaseStatus secondaryStatus)
	{
		bool flag = primaryStatus.HasCopyRecord();
		bool flag2 = secondaryStatus.HasCopyRecord();
		string serverName = databaseServerConfiguration.ServerName;
		string secondaryServerName = databaseServerConfiguration.SecondaryServerName;
		if (!flag && !flag2)
		{
			return true;
		}
		if ((!flag2 && IsCopyPartner(primaryStatus, secondaryServerName)) || (!flag && IsCopyPartner(secondaryStatus, serverName)))
		{
			return true;
		}
		if (flag && flag2 && primaryStatus.CopyStatus.IsTargetServer(secondaryServerName) && secondaryStatus.CopyStatus.IsTargetServer(serverName))
		{
			return true;
		}
		return false;
	}

	private static bool IsCopyPartner(DatabaseStatus status, string partnerServerFqdn)
	{
		if (status != null)
		{
			if (status.HasCopyRecord())
			{
				return status.CopyStatus.IsTargetServer(partnerServerFqdn);
			}
			return true;
		}
		return false;
	}

	public bool IsDatabaseProtected(IDatabaseServerConfiguration databaseServerConfiguration)
	{
		if (IsPrimaryCopy(databaseServerConfiguration) && PrimaryStatus.HasCopyRecord())
		{
			return IsCopyValid();
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "DatabaseCopyRelationship: PrimaryStatus: {0}, SecondaryStatus: {1}", new object[2]
		{
			(PrimaryStatus != null) ? PrimaryStatus.ToString() : "null",
			(SecondaryStatus != null) ? SecondaryStatus.ToString() : "null"
		});
	}
}
