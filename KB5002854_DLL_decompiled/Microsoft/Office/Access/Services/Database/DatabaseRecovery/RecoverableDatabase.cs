using System;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

public class RecoverableDatabase
{
	private DateTime lastAvailableBackupDate;

	private string serverName;

	private string name;

	private string state;

	private string type;

	private string edition;

	public DateTime LastAvailableBackupDate
	{
		get
		{
			return lastAvailableBackupDate;
		}
		set
		{
			lastAvailableBackupDate = value;
		}
	}

	public string ServerName
	{
		get
		{
			return serverName;
		}
		set
		{
			serverName = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string State
	{
		get
		{
			return state;
		}
		set
		{
			state = value;
		}
	}

	public string DatabaseType
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string Edition
	{
		get
		{
			return edition;
		}
		set
		{
			edition = value;
		}
	}
}
