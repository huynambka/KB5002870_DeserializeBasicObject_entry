using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Utilities.Cab
{
	// Token: 0x0200351B RID: 13595
	[Serializable]
	internal sealed class CabinetFileInfo : FileSystemInfo
	{
		// Token: 0x0601FADD RID: 129757 RVA: 0x00AFD2A8 File Offset: 0x00AFB4A8
		internal CabinetFileInfo(CabinetInfo cabinetInfo, string filePath)
		{
			if (cabinetInfo == null)
			{
				throw new ArgumentNullException("cabinetInfo");
			}
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			this.Cabinet = cabinetInfo;
			this.name = global::System.IO.Path.GetFileName(filePath);
			this.path = global::System.IO.Path.GetDirectoryName(filePath);
			this.attributes = FileAttributes.Normal;
			this.lastWriteTime = DateTime.MinValue;
			this.cabEnd = -1;
		}

		// Token: 0x0601FADE RID: 129758 RVA: 0x00AFD314 File Offset: 0x00AFB514
		internal CabinetFileInfo(string name, string path, int cabFolder, int cabStart, int cabEnd, FileAttributes attributes, DateTime lastWriteTime, long length)
		{
			this.name = name;
			this.path = path;
			this.exists = true;
			this.cabFolder = cabFolder;
			this.cabStart = cabStart;
			this.cabEnd = cabEnd;
			this.attributes = attributes;
			this.lastWriteTime = lastWriteTime;
			this.length = length;
			this.initialized = true;
		}

		// Token: 0x0601FADF RID: 129759 RVA: 0x00AFD374 File Offset: 0x00AFB574
		private CabinetFileInfo(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.cabinetInfo = (CabinetInfo)info.GetValue("cabinetInfo", typeof(CabinetInfo));
			this.name = info.GetString("name");
			this.path = info.GetString("path");
			this.initialized = info.GetBoolean("initialized");
			this.exists = info.GetBoolean("exists");
			this.cabFolder = info.GetInt32("cabFolder");
			this.cabStart = info.GetInt32("cabStart");
			this.cabEnd = info.GetInt32("cabEnd");
			this.attributes = (FileAttributes)info.GetValue("attributes", typeof(FileAttributes));
			this.lastWriteTime = info.GetDateTime("lastWriteTime");
			this.length = info.GetInt64("length");
		}

		// Token: 0x1700A2F2 RID: 41714
		// (get) Token: 0x0601FAE0 RID: 129760 RVA: 0x00AFD462 File Offset: 0x00AFB662
		// (set) Token: 0x0601FAE1 RID: 129761 RVA: 0x00AFD46A File Offset: 0x00AFB66A
		internal CabinetInfo Cabinet
		{
			get
			{
				return this.cabinetInfo;
			}
			set
			{
				this.cabinetInfo = value;
				this.OriginalPath = value.FullName;
				this.FullPath = value.FullName;
			}
		}

		// Token: 0x1700A2F3 RID: 41715
		// (get) Token: 0x0601FAE2 RID: 129762 RVA: 0x00AFD48B File Offset: 0x00AFB68B
		internal string CabinetName
		{
			get
			{
				if (this.Cabinet == null)
				{
					return null;
				}
				return this.Cabinet.FullName;
			}
		}

		// Token: 0x1700A2F4 RID: 41716
		// (get) Token: 0x0601FAE3 RID: 129763 RVA: 0x00AFD4A2 File Offset: 0x00AFB6A2
		internal int StartCabinetNumber
		{
			get
			{
				return this.cabStart;
			}
		}

		// Token: 0x1700A2F5 RID: 41717
		// (get) Token: 0x0601FAE4 RID: 129764 RVA: 0x00AFD4AA File Offset: 0x00AFB6AA
		// (set) Token: 0x0601FAE5 RID: 129765 RVA: 0x00AFD4B2 File Offset: 0x00AFB6B2
		internal int EndCabinetNumber
		{
			get
			{
				return this.cabEnd;
			}
			set
			{
				this.cabEnd = value;
			}
		}

		// Token: 0x1700A2F6 RID: 41718
		// (get) Token: 0x0601FAE6 RID: 129766 RVA: 0x00AFD4BB File Offset: 0x00AFB6BB
		internal int CabinetFolderNumber
		{
			get
			{
				if (!this.initialized)
				{
					this.Refresh();
				}
				return this.cabFolder;
			}
		}

		// Token: 0x1700A2F7 RID: 41719
		// (get) Token: 0x0601FAE7 RID: 129767 RVA: 0x00AFD4D1 File Offset: 0x00AFB6D1
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700A2F8 RID: 41720
		// (get) Token: 0x0601FAE8 RID: 129768 RVA: 0x00AFD4D9 File Offset: 0x00AFB6D9
		internal string Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x1700A2F9 RID: 41721
		// (get) Token: 0x0601FAE9 RID: 129769 RVA: 0x00AFD4E1 File Offset: 0x00AFB6E1
		public override string FullName
		{
			get
			{
				if (this.Cabinet != null)
				{
					return global::System.IO.Path.Combine(this.CabinetName, global::System.IO.Path.Combine(this.Path, this.Name));
				}
				return null;
			}
		}

		// Token: 0x1700A2FA RID: 41722
		// (get) Token: 0x0601FAEA RID: 129770 RVA: 0x00AFD509 File Offset: 0x00AFB709
		public override bool Exists
		{
			get
			{
				if (!this.initialized)
				{
					this.Refresh();
				}
				return this.exists;
			}
		}

		// Token: 0x1700A2FB RID: 41723
		// (get) Token: 0x0601FAEB RID: 129771 RVA: 0x00AFD51F File Offset: 0x00AFB71F
		internal long Length
		{
			get
			{
				if (!this.initialized)
				{
					this.Refresh();
				}
				return this.length;
			}
		}

		// Token: 0x1700A2FC RID: 41724
		// (get) Token: 0x0601FAEC RID: 129772 RVA: 0x00AFD535 File Offset: 0x00AFB735
		internal new FileAttributes Attributes
		{
			get
			{
				if (!this.initialized)
				{
					this.Refresh();
				}
				return this.attributes;
			}
		}

		// Token: 0x1700A2FD RID: 41725
		// (get) Token: 0x0601FAED RID: 129773 RVA: 0x00AFD54B File Offset: 0x00AFB74B
		internal new DateTime LastWriteTime
		{
			get
			{
				if (!this.initialized)
				{
					this.Refresh();
				}
				return this.lastWriteTime;
			}
		}

		// Token: 0x0601FAEE RID: 129774 RVA: 0x00AFD564 File Offset: 0x00AFB764
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			base.GetObjectData(info, context);
			info.AddValue("cabinetInfo", this.cabinetInfo);
			info.AddValue("name", this.name);
			info.AddValue("path", this.path);
			info.AddValue("initialized", this.initialized);
			info.AddValue("exists", this.exists);
			info.AddValue("cabFolder", this.cabFolder);
			info.AddValue("cabStart", this.cabStart);
			info.AddValue("cabEnd", this.cabEnd);
			info.AddValue("attributes", this.attributes);
			info.AddValue("lastWriteTime", this.lastWriteTime);
			info.AddValue("length", this.length);
		}

		// Token: 0x0601FAEF RID: 129775 RVA: 0x00AFD647 File Offset: 0x00AFB847
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x0601FAF0 RID: 129776 RVA: 0x00AFD64F File Offset: 0x00AFB84F
		public override void Delete()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0601FAF1 RID: 129777 RVA: 0x00AFD658 File Offset: 0x00AFB858
		internal new void Refresh()
		{
			base.Refresh();
			if (this.Cabinet != null)
			{
				string text = global::System.IO.Path.Combine(this.Path, this.Name);
				CabinetFileInfo file = this.Cabinet.GetFile(text);
				if (file == null)
				{
					throw new FileNotFoundException("File not found in cabinet.", text);
				}
				this.exists = file.exists;
				this.length = file.length;
				this.attributes = file.attributes;
				this.lastWriteTime = file.lastWriteTime;
				this.cabFolder = file.cabFolder;
			}
		}

		// Token: 0x0601FAF2 RID: 129778 RVA: 0x00AFD6DD File Offset: 0x00AFB8DD
		internal void CopyTo(string destFileName)
		{
			this.CopyTo(destFileName, false);
		}

		// Token: 0x0601FAF3 RID: 129779 RVA: 0x00AFD6E8 File Offset: 0x00AFB8E8
		internal void CopyTo(string destFileName, bool overwrite)
		{
			if (destFileName == null)
			{
				throw new ArgumentNullException("destFileName");
			}
			if (!overwrite && File.Exists(destFileName))
			{
				throw new IOException();
			}
			if (this.Cabinet == null)
			{
				throw new InvalidOperationException();
			}
			this.Cabinet.ExtractFile(global::System.IO.Path.Combine(this.Path, this.Name), destFileName);
		}

		// Token: 0x04019E76 RID: 106102
		private CabinetInfo cabinetInfo;

		// Token: 0x04019E77 RID: 106103
		private string name;

		// Token: 0x04019E78 RID: 106104
		private string path;

		// Token: 0x04019E79 RID: 106105
		private bool initialized;

		// Token: 0x04019E7A RID: 106106
		private bool exists;

		// Token: 0x04019E7B RID: 106107
		private int cabFolder;

		// Token: 0x04019E7C RID: 106108
		private int cabStart;

		// Token: 0x04019E7D RID: 106109
		private int cabEnd;

		// Token: 0x04019E7E RID: 106110
		private FileAttributes attributes;

		// Token: 0x04019E7F RID: 106111
		private DateTime lastWriteTime;

		// Token: 0x04019E80 RID: 106112
		private long length;
	}
}
