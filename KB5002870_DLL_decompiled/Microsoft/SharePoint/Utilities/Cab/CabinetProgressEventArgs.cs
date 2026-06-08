using System;

namespace Microsoft.SharePoint.Utilities.Cab;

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

	internal CabinetProgressType ProgressType
	{
		get
		{
			return progressType;
		}
		set
		{
			progressType = value;
		}
	}

	internal string CurrentFileName
	{
		get
		{
			return currentFileName;
		}
		set
		{
			currentFileName = value;
		}
	}

	internal int CurrentFileNumber
	{
		get
		{
			return currentFileNumber;
		}
		set
		{
			currentFileNumber = value;
		}
	}

	internal int TotalFiles
	{
		get
		{
			return totalFiles;
		}
		set
		{
			totalFiles = value;
		}
	}

	internal long CurrentFileBytesProcessed
	{
		get
		{
			return currentFileBytesProcessed;
		}
		set
		{
			currentFileBytesProcessed = value;
		}
	}

	internal long CurrentFileTotalBytes
	{
		get
		{
			return currentFileTotalBytes;
		}
		set
		{
			currentFileTotalBytes = value;
		}
	}

	internal int CurrentFolderNumber
	{
		get
		{
			return currentFolderNumber;
		}
		set
		{
			currentFolderNumber = (short)value;
		}
	}

	internal long CurrentFolderBytesProcessed
	{
		get
		{
			return currentFolderBytesProcessed;
		}
		set
		{
			currentFolderBytesProcessed = value;
		}
	}

	internal long CurrentFolderTotalBytes
	{
		get
		{
			return currentFolderTotalBytes;
		}
		set
		{
			currentFolderTotalBytes = value;
		}
	}

	internal string CurrentCabinetName
	{
		get
		{
			return currentCabinetName;
		}
		set
		{
			currentCabinetName = value;
		}
	}

	internal int CurrentCabinetNumber
	{
		get
		{
			return currentCabinetNumber;
		}
		set
		{
			currentCabinetNumber = (short)value;
		}
	}

	internal int TotalCabinets
	{
		get
		{
			return totalCabinets;
		}
		set
		{
			totalCabinets = (short)value;
		}
	}

	internal long CurrentCabinetBytesProcessed
	{
		get
		{
			return currentCabinetBytesProcessed;
		}
		set
		{
			currentCabinetBytesProcessed = value;
		}
	}

	internal long CurrentCabinetTotalBytes
	{
		get
		{
			return currentCabinetTotalBytes;
		}
		set
		{
			currentCabinetTotalBytes = value;
		}
	}

	internal long FileBytesProcessed
	{
		get
		{
			return fileBytesProcessed;
		}
		set
		{
			fileBytesProcessed = value;
		}
	}

	internal long TotalFileBytes
	{
		get
		{
			return totalFileBytes;
		}
		set
		{
			totalFileBytes = value;
		}
	}

	internal CabinetProgressEventArgs(CabinetProgressType progressType, string currentFileName, int currentFileNumber, int totalFiles, long currentFileBytesProcessed, long currentFileTotalBytes, int currentFolderNumber, long currentFolderBytesProcessed, long currentFolderTotalBytes, string currentCabinetName, int currentCabinetNumber, int totalCabinets, long currentCabinetBytesProcessed, long currentCabinetTotalBytes, long fileBytesProcessed, long totalFileBytes)
		: this()
	{
		this.progressType = progressType;
		this.currentFileName = currentFileName;
		this.currentFileNumber = currentFileNumber;
		this.totalFiles = totalFiles;
		this.currentFileBytesProcessed = currentFileBytesProcessed;
		this.currentFileTotalBytes = currentFileTotalBytes;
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

	internal CabinetProgressEventArgs()
	{
	}
}
