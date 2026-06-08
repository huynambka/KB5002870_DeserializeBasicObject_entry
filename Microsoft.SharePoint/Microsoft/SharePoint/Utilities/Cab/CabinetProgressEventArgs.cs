using System;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x0200351E RID: 13598
	internal class CabinetProgressEventArgs : EventArgs
	{
		// Token: 0x0601FB2B RID: 129835 RVA: 0x00AFE19C File Offset: 0x00AFC39C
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

		// Token: 0x0601FB2C RID: 129836 RVA: 0x00AFE22F File Offset: 0x00AFC42F
		internal CabinetProgressEventArgs()
		{
		}

		// Token: 0x1700A308 RID: 41736
		// (get) Token: 0x0601FB2D RID: 129837 RVA: 0x00AFE237 File Offset: 0x00AFC437
		// (set) Token: 0x0601FB2E RID: 129838 RVA: 0x00AFE23F File Offset: 0x00AFC43F
		internal CabinetProgressType ProgressType
		{
			get
			{
				return this.progressType;
			}
			set
			{
				this.progressType = value;
			}
		}

		// Token: 0x1700A309 RID: 41737
		// (get) Token: 0x0601FB2F RID: 129839 RVA: 0x00AFE248 File Offset: 0x00AFC448
		// (set) Token: 0x0601FB30 RID: 129840 RVA: 0x00AFE250 File Offset: 0x00AFC450
		internal string CurrentFileName
		{
			get
			{
				return this.currentFileName;
			}
			set
			{
				this.currentFileName = value;
			}
		}

		// Token: 0x1700A30A RID: 41738
		// (get) Token: 0x0601FB31 RID: 129841 RVA: 0x00AFE259 File Offset: 0x00AFC459
		// (set) Token: 0x0601FB32 RID: 129842 RVA: 0x00AFE261 File Offset: 0x00AFC461
		internal int CurrentFileNumber
		{
			get
			{
				return this.currentFileNumber;
			}
			set
			{
				this.currentFileNumber = value;
			}
		}

		// Token: 0x1700A30B RID: 41739
		// (get) Token: 0x0601FB33 RID: 129843 RVA: 0x00AFE26A File Offset: 0x00AFC46A
		// (set) Token: 0x0601FB34 RID: 129844 RVA: 0x00AFE272 File Offset: 0x00AFC472
		internal int TotalFiles
		{
			get
			{
				return this.totalFiles;
			}
			set
			{
				this.totalFiles = value;
			}
		}

		// Token: 0x1700A30C RID: 41740
		// (get) Token: 0x0601FB35 RID: 129845 RVA: 0x00AFE27B File Offset: 0x00AFC47B
		// (set) Token: 0x0601FB36 RID: 129846 RVA: 0x00AFE283 File Offset: 0x00AFC483
		internal long CurrentFileBytesProcessed
		{
			get
			{
				return this.currentFileBytesProcessed;
			}
			set
			{
				this.currentFileBytesProcessed = value;
			}
		}

		// Token: 0x1700A30D RID: 41741
		// (get) Token: 0x0601FB37 RID: 129847 RVA: 0x00AFE28C File Offset: 0x00AFC48C
		// (set) Token: 0x0601FB38 RID: 129848 RVA: 0x00AFE294 File Offset: 0x00AFC494
		internal long CurrentFileTotalBytes
		{
			get
			{
				return this.currentFileTotalBytes;
			}
			set
			{
				this.currentFileTotalBytes = value;
			}
		}

		// Token: 0x1700A30E RID: 41742
		// (get) Token: 0x0601FB39 RID: 129849 RVA: 0x00AFE29D File Offset: 0x00AFC49D
		// (set) Token: 0x0601FB3A RID: 129850 RVA: 0x00AFE2A5 File Offset: 0x00AFC4A5
		internal int CurrentFolderNumber
		{
			get
			{
				return (int)this.currentFolderNumber;
			}
			set
			{
				this.currentFolderNumber = (short)value;
			}
		}

		// Token: 0x1700A30F RID: 41743
		// (get) Token: 0x0601FB3B RID: 129851 RVA: 0x00AFE2AF File Offset: 0x00AFC4AF
		// (set) Token: 0x0601FB3C RID: 129852 RVA: 0x00AFE2B7 File Offset: 0x00AFC4B7
		internal long CurrentFolderBytesProcessed
		{
			get
			{
				return this.currentFolderBytesProcessed;
			}
			set
			{
				this.currentFolderBytesProcessed = value;
			}
		}

		// Token: 0x1700A310 RID: 41744
		// (get) Token: 0x0601FB3D RID: 129853 RVA: 0x00AFE2C0 File Offset: 0x00AFC4C0
		// (set) Token: 0x0601FB3E RID: 129854 RVA: 0x00AFE2C8 File Offset: 0x00AFC4C8
		internal long CurrentFolderTotalBytes
		{
			get
			{
				return this.currentFolderTotalBytes;
			}
			set
			{
				this.currentFolderTotalBytes = value;
			}
		}

		// Token: 0x1700A311 RID: 41745
		// (get) Token: 0x0601FB3F RID: 129855 RVA: 0x00AFE2D1 File Offset: 0x00AFC4D1
		// (set) Token: 0x0601FB40 RID: 129856 RVA: 0x00AFE2D9 File Offset: 0x00AFC4D9
		internal string CurrentCabinetName
		{
			get
			{
				return this.currentCabinetName;
			}
			set
			{
				this.currentCabinetName = value;
			}
		}

		// Token: 0x1700A312 RID: 41746
		// (get) Token: 0x0601FB41 RID: 129857 RVA: 0x00AFE2E2 File Offset: 0x00AFC4E2
		// (set) Token: 0x0601FB42 RID: 129858 RVA: 0x00AFE2EA File Offset: 0x00AFC4EA
		internal int CurrentCabinetNumber
		{
			get
			{
				return (int)this.currentCabinetNumber;
			}
			set
			{
				this.currentCabinetNumber = (short)value;
			}
		}

		// Token: 0x1700A313 RID: 41747
		// (get) Token: 0x0601FB43 RID: 129859 RVA: 0x00AFE2F4 File Offset: 0x00AFC4F4
		// (set) Token: 0x0601FB44 RID: 129860 RVA: 0x00AFE2FC File Offset: 0x00AFC4FC
		internal int TotalCabinets
		{
			get
			{
				return (int)this.totalCabinets;
			}
			set
			{
				this.totalCabinets = (short)value;
			}
		}

		// Token: 0x1700A314 RID: 41748
		// (get) Token: 0x0601FB45 RID: 129861 RVA: 0x00AFE306 File Offset: 0x00AFC506
		// (set) Token: 0x0601FB46 RID: 129862 RVA: 0x00AFE30E File Offset: 0x00AFC50E
		internal long CurrentCabinetBytesProcessed
		{
			get
			{
				return this.currentCabinetBytesProcessed;
			}
			set
			{
				this.currentCabinetBytesProcessed = value;
			}
		}

		// Token: 0x1700A315 RID: 41749
		// (get) Token: 0x0601FB47 RID: 129863 RVA: 0x00AFE317 File Offset: 0x00AFC517
		// (set) Token: 0x0601FB48 RID: 129864 RVA: 0x00AFE31F File Offset: 0x00AFC51F
		internal long CurrentCabinetTotalBytes
		{
			get
			{
				return this.currentCabinetTotalBytes;
			}
			set
			{
				this.currentCabinetTotalBytes = value;
			}
		}

		// Token: 0x1700A316 RID: 41750
		// (get) Token: 0x0601FB49 RID: 129865 RVA: 0x00AFE328 File Offset: 0x00AFC528
		// (set) Token: 0x0601FB4A RID: 129866 RVA: 0x00AFE330 File Offset: 0x00AFC530
		internal long FileBytesProcessed
		{
			get
			{
				return this.fileBytesProcessed;
			}
			set
			{
				this.fileBytesProcessed = value;
			}
		}

		// Token: 0x1700A317 RID: 41751
		// (get) Token: 0x0601FB4B RID: 129867 RVA: 0x00AFE339 File Offset: 0x00AFC539
		// (set) Token: 0x0601FB4C RID: 129868 RVA: 0x00AFE341 File Offset: 0x00AFC541
		internal long TotalFileBytes
		{
			get
			{
				return this.totalFileBytes;
			}
			set
			{
				this.totalFileBytes = value;
			}
		}

		// Token: 0x04019E86 RID: 106118
		private CabinetProgressType progressType;

		// Token: 0x04019E87 RID: 106119
		private string currentFileName;

		// Token: 0x04019E88 RID: 106120
		private int currentFileNumber;

		// Token: 0x04019E89 RID: 106121
		private int totalFiles;

		// Token: 0x04019E8A RID: 106122
		private long currentFileBytesProcessed;

		// Token: 0x04019E8B RID: 106123
		private long currentFileTotalBytes;

		// Token: 0x04019E8C RID: 106124
		private short currentFolderNumber;

		// Token: 0x04019E8D RID: 106125
		private long currentFolderBytesProcessed;

		// Token: 0x04019E8E RID: 106126
		private long currentFolderTotalBytes;

		// Token: 0x04019E8F RID: 106127
		private string currentCabinetName;

		// Token: 0x04019E90 RID: 106128
		private short currentCabinetNumber;

		// Token: 0x04019E91 RID: 106129
		private short totalCabinets;

		// Token: 0x04019E92 RID: 106130
		private long currentCabinetBytesProcessed;

		// Token: 0x04019E93 RID: 106131
		private long currentCabinetTotalBytes;

		// Token: 0x04019E94 RID: 106132
		private long fileBytesProcessed;

		// Token: 0x04019E95 RID: 106133
		private long totalFileBytes;
	}
}
