using System;

namespace Microsoft.Office.Server.Cabinet;

internal class CabinetProgressEventArgs : EventArgs
{
	private CabinetProgressType progressType;

	private string currentFileName;

	private int currentFileNumber;

	private int totalFiles;

	private long currentFileBytesProcessed;

	private long currentFileTotalBytes;

	private short currentFolderNumber;

	private long currentFolderBytesProcessed;

	private long currentFolderTotalBytes;

	private string currentCabinetName;

	private short currentCabinetNumber;

	private short totalCabinets;

	private long currentCabinetBytesProcessed;

	private long currentCabinetTotalBytes;

	private long fileBytesProcessed;

	private long totalFileBytes;

	public CabinetProgressType ProgressType
	{
		get
		{
			return progressType;
		}
		internal set
		{
			progressType = value;
		}
	}

	public string CurrentFileName
	{
		get
		{
			return currentFileName;
		}
		internal set
		{
			currentFileName = value;
		}
	}

	public int CurrentFileNumber
	{
		get
		{
			return currentFileNumber;
		}
		internal set
		{
			currentFileNumber = value;
		}
	}

	public int TotalFiles
	{
		get
		{
			return totalFiles;
		}
		internal set
		{
			totalFiles = value;
		}
	}

	public long CurrentFileBytesProcessed
	{
		get
		{
			return currentFileBytesProcessed;
		}
		internal set
		{
			currentFileBytesProcessed = value;
		}
	}

	public long CurrentFileTotalBytes
	{
		get
		{
			return currentFileTotalBytes;
		}
		internal set
		{
			currentFileTotalBytes = value;
		}
	}

	public int CurrentFolderNumber
	{
		get
		{
			return currentFolderNumber;
		}
		internal set
		{
			currentFolderNumber = checked((short)value);
		}
	}

	public long CurrentFolderBytesProcessed
	{
		get
		{
			return currentFolderBytesProcessed;
		}
		internal set
		{
			currentFolderBytesProcessed = value;
		}
	}

	public long CurrentFolderTotalBytes
	{
		get
		{
			return currentFolderTotalBytes;
		}
		internal set
		{
			currentFolderTotalBytes = value;
		}
	}

	public string CurrentCabinetName
	{
		get
		{
			return currentCabinetName;
		}
		internal set
		{
			currentCabinetName = value;
		}
	}

	public int CurrentCabinetNumber
	{
		get
		{
			return currentCabinetNumber;
		}
		internal set
		{
			currentCabinetNumber = checked((short)value);
		}
	}

	public int TotalCabinets
	{
		get
		{
			return totalCabinets;
		}
		internal set
		{
			totalCabinets = checked((short)value);
		}
	}

	public long CurrentCabinetBytesProcessed
	{
		get
		{
			return currentCabinetBytesProcessed;
		}
		internal set
		{
			currentCabinetBytesProcessed = value;
		}
	}

	public long CurrentCabinetTotalBytes
	{
		get
		{
			return currentCabinetTotalBytes;
		}
		internal set
		{
			currentCabinetTotalBytes = value;
		}
	}

	public long FileBytesProcessed
	{
		get
		{
			return fileBytesProcessed;
		}
		internal set
		{
			fileBytesProcessed = value;
		}
	}

	public long TotalFileBytes
	{
		get
		{
			return totalFileBytes;
		}
		internal set
		{
			totalFileBytes = value;
		}
	}

	public CabinetProgressEventArgs(CabinetProgressType progressType, string currentFileName, int currentFileNumber, int totalFiles, long currentFileBytesProcessed, long currentFileTotalBytes, int currentFolderNumber, long currentFolderBytesProcessed, long currentFolderTotalBytes, string currentCabinetName, int currentCabinetNumber, int totalCabinets, long currentCabinetBytesProcessed, long currentCabinetTotalBytes, long fileBytesProcessed, long totalFileBytes)
		: this()
	{
		this.progressType = progressType;
		this.currentFileName = currentFileName;
		this.currentFileNumber = currentFileNumber;
		this.totalFiles = totalFiles;
		this.currentFileBytesProcessed = currentFileBytesProcessed;
		this.currentFileTotalBytes = currentFileTotalBytes;
		checked
		{
			this.currentFolderNumber = (short)currentFolderNumber;
			this.currentFolderBytesProcessed = currentFolderBytesProcessed;
			this.currentFolderTotalBytes = currentFolderTotalBytes;
			this.currentCabinetName = currentCabinetName;
			this.currentCabinetNumber = (short)currentCabinetNumber;
			this.totalCabinets = (short)totalCabinets;
			this.currentCabinetBytesProcessed = currentCabinetBytesProcessed;
			this.currentCabinetTotalBytes = currentCabinetTotalBytes;
			this.fileBytesProcessed = fileBytesProcessed;
			this.totalFileBytes = totalFileBytes;
		}
	}

	internal CabinetProgressEventArgs()
	{
	}
}
