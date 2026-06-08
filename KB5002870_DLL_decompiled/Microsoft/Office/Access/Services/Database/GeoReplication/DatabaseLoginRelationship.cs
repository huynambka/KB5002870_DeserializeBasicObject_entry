namespace Microsoft.Office.Access.Services.Database.GeoReplication;

internal class DatabaseLoginRelationship
{
	public string LoginName { get; private set; }

	public DatabaseLogin PrimaryLoginStatus { get; private set; }

	public DatabaseLogin SecondaryLoginStatus { get; private set; }

	public DatabaseLoginRelationship(string loginName, DatabaseLogin primaryServerLoginStatus, DatabaseLogin secondaryServerLoginStatus)
	{
		LoginName = loginName;
		PrimaryLoginStatus = primaryServerLoginStatus;
		SecondaryLoginStatus = secondaryServerLoginStatus;
	}

	public bool IsPrimaryLoginOutOfDate()
	{
		return PrimaryLoginStatus == null;
	}

	public bool IsSecondarySidOutOfDate()
	{
		if (PrimaryLoginStatus != null && SecondaryLoginStatus != null)
		{
			return PrimaryLoginStatus.Sid != SecondaryLoginStatus.Sid;
		}
		return false;
	}

	public bool IsPasswordOutOfDate()
	{
		if (PrimaryLoginStatus != null && SecondaryLoginStatus != null)
		{
			return PrimaryLoginStatus.LastModified > SecondaryLoginStatus.LastModified;
		}
		return false;
	}

	public bool IsEnableStatusOutOfDate()
	{
		if (PrimaryLoginStatus != null && SecondaryLoginStatus != null)
		{
			return PrimaryLoginStatus.Enabled != SecondaryLoginStatus.Enabled;
		}
		return false;
	}
}
