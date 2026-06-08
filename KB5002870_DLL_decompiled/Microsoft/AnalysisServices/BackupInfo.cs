using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("27116194-AD33-468A-95CC-66AA2175DE5F")]
public sealed class BackupInfo
{
	private string file;

	private bool allowOverwrite;

	private bool backupRemotePartitions;

	private BackupLocationCollection locations;

	private bool applyCompression;

	private string password;

	public string File
	{
		get
		{
			return file;
		}
		set
		{
			Utils.CheckValidPath(value);
			file = Utils.Trim(value);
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

	public bool BackupRemotePartitions
	{
		get
		{
			return backupRemotePartitions;
		}
		set
		{
			backupRemotePartitions = value;
		}
	}

	public BackupLocationCollection Locations => locations;

	public bool ApplyCompression
	{
		get
		{
			return applyCompression;
		}
		set
		{
			applyCompression = value;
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

	public BackupInfo()
		: this(null, allowOverwrite: false, backupRemotePartitions: false, null, applyCompression: true, null)
	{
	}

	public BackupInfo(string file)
		: this(file, allowOverwrite: false, backupRemotePartitions: false, null, applyCompression: true, null)
	{
		File = file;
	}

	public BackupInfo(string file, bool allowOverwrite)
		: this(file, allowOverwrite, backupRemotePartitions: false, null, applyCompression: true, null)
	{
	}

	public BackupInfo(string file, bool allowOverwrite, bool backupRemotePartitions)
		: this(file, allowOverwrite, backupRemotePartitions, null, applyCompression: true, null)
	{
	}

	public BackupInfo(string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations)
		: this(file, allowOverwrite, backupRemotePartitions, locations, applyCompression: true, null)
	{
	}

	public BackupInfo(string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations, bool applyCompression)
		: this(file, allowOverwrite, backupRemotePartitions, locations, applyCompression, null)
	{
	}

	public BackupInfo(string file, bool allowOverwrite, bool backupRemotePartitions, BackupLocation[] locations, bool applyCompression, string password)
	{
		File = file;
		AllowOverwrite = allowOverwrite;
		BackupRemotePartitions = backupRemotePartitions;
		this.locations = new BackupLocationCollection();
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
		ApplyCompression = applyCompression;
		Password = password;
	}
}
