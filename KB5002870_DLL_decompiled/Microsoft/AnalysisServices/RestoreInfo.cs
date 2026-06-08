using System;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("F7F08C2C-3E0F-4B29-A1E2-B77E13DD6252")]
public sealed class RestoreInfo
{
	private string file;

	private string databaseName;

	private bool allowOverwrite;

	private RestoreLocationCollection locations;

	private RestoreSecurity security;

	private string password;

	private string dbStorageLocation;

	private ReadWriteMode readWriteMode;

	public string File
	{
		get
		{
			return file;
		}
		set
		{
			Utils.CheckValidPath(value);
			file = value;
		}
	}

	public string DatabaseName
	{
		get
		{
			return databaseName;
		}
		set
		{
			value = Utils.Trim(value);
			if (value != null && !Utils.IsSyntacticallyValidName(value, typeof(Database), out var error))
			{
				throw new ArgumentException(error);
			}
			databaseName = value;
		}
	}

	public bool AllowOverwrite
	{
		get
		{
			return allowOverwrite;
		}
		set
		{
			allowOverwrite = value;
		}
	}

	public ReadWriteMode DatabaseReadWriteMode
	{
		get
		{
			return readWriteMode;
		}
		set
		{
			readWriteMode = value;
		}
	}

	public RestoreLocationCollection Locations => locations;

	public RestoreSecurity Security
	{
		get
		{
			return security;
		}
		set
		{
			security = value;
		}
	}

	public string Password
	{
		get
		{
			return password;
		}
		set
		{
			password = value;
		}
	}

	public string DbStorageLocation
	{
		get
		{
			return dbStorageLocation;
		}
		set
		{
			dbStorageLocation = value;
		}
	}

	public RestoreInfo()
		: this(null, null, allowOverwrite: false, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file)
		: this(file, null, allowOverwrite: false, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName)
		: this(file, databaseName, allowOverwrite: false, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName, bool allowOverwrite)
		: this(file, databaseName, allowOverwrite, null, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations)
		: this(file, databaseName, allowOverwrite, locations, RestoreSecurity.CopyAll, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security)
		: this(file, databaseName, allowOverwrite, locations, security, null, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security, string password)
		: this(file, databaseName, allowOverwrite, locations, security, password, null, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security, string password, string dbStorageLocation)
		: this(file, databaseName, allowOverwrite, locations, security, password, dbStorageLocation, ReadWriteMode.ReadWrite)
	{
	}

	public RestoreInfo(string file, string databaseName, bool allowOverwrite, RestoreLocation[] locations, RestoreSecurity security, string password, string dbStorageLocation, ReadWriteMode readWriteMode)
	{
		File = file;
		DatabaseName = databaseName;
		AllowOverwrite = allowOverwrite;
		DatabaseReadWriteMode = readWriteMode;
		this.locations = new RestoreLocationCollection();
		if (locations != null)
		{
			int i = 0;
			for (int num = locations.Length; i < num; i++)
			{
				if (locations[i] != null)
				{
					this.locations.Add(locations[i]);
				}
			}
		}
		Security = security;
		DbStorageLocation = dbStorageLocation;
	}
}
