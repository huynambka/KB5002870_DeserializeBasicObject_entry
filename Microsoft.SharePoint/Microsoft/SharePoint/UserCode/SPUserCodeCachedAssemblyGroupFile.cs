using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F9C RID: 8092
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class SPUserCodeCachedAssemblyGroupFile : ISerializable
	{
		// Token: 0x17006049 RID: 24649
		// (get) Token: 0x06013F49 RID: 81737 RVA: 0x007B9F87 File Offset: 0x007B8187
		public string FullFileName
		{
			get
			{
				return Path.Combine(this.groupRoot, this.fileName);
			}
		}

		// Token: 0x1700604A RID: 24650
		// (get) Token: 0x06013F4A RID: 81738 RVA: 0x007B9F9A File Offset: 0x007B819A
		// (set) Token: 0x06013F4B RID: 81739 RVA: 0x007B9FA2 File Offset: 0x007B81A2
		public string FileName
		{
			get
			{
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x1700604B RID: 24651
		// (get) Token: 0x06013F4C RID: 81740 RVA: 0x007B9FAB File Offset: 0x007B81AB
		// (set) Token: 0x06013F4D RID: 81741 RVA: 0x007B9FB3 File Offset: 0x007B81B3
		public string StrongName
		{
			get
			{
				return this.strongName;
			}
			set
			{
				this.strongName = value;
			}
		}

		// Token: 0x1700604C RID: 24652
		// (get) Token: 0x06013F4E RID: 81742 RVA: 0x007B9FBC File Offset: 0x007B81BC
		// (set) Token: 0x06013F4F RID: 81743 RVA: 0x007B9FC4 File Offset: 0x007B81C4
		public string GroupRoot
		{
			get
			{
				return this.groupRoot;
			}
			set
			{
				this.groupRoot = value;
			}
		}

		// Token: 0x1700604D RID: 24653
		// (get) Token: 0x06013F50 RID: 81744 RVA: 0x007B9FCD File Offset: 0x007B81CD
		// (set) Token: 0x06013F51 RID: 81745 RVA: 0x007B9FD5 File Offset: 0x007B81D5
		public long FileSize
		{
			get
			{
				return this.fileSize;
			}
			set
			{
				this.fileSize = value;
			}
		}

		// Token: 0x06013F52 RID: 81746 RVA: 0x007B9FDE File Offset: 0x007B81DE
		private SPUserCodeCachedAssemblyGroupFile()
		{
		}

		// Token: 0x06013F53 RID: 81747 RVA: 0x007B9FE6 File Offset: 0x007B81E6
		public SPUserCodeCachedAssemblyGroupFile(string groupRoot, string fileName, string strongName, long fileSize)
		{
			this.groupRoot = groupRoot;
			this.fileName = fileName;
			this.strongName = strongName;
			this.fileSize = fileSize;
		}

		// Token: 0x06013F54 RID: 81748 RVA: 0x007BA00C File Offset: 0x007B820C
		public SPUserCodeCachedAssemblyGroupFile(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.groupRoot = info.GetString("GroupRoot");
			this.fileName = info.GetString("FileName");
			this.strongName = info.GetString("StrongName");
			this.fileSize = info.GetInt64("FileSize");
		}

		// Token: 0x06013F55 RID: 81749 RVA: 0x007BA074 File Offset: 0x007B8274
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("GroupRoot", this.GroupRoot);
			info.AddValue("FileName", this.FileName);
			info.AddValue("StrongName", this.StrongName);
			info.AddValue("FileSize", this.FileSize);
		}

		// Token: 0x0400D148 RID: 53576
		private const string SerializedGroupRoot = "GroupRoot";

		// Token: 0x0400D149 RID: 53577
		private const string SerializedFileNameKey = "FileName";

		// Token: 0x0400D14A RID: 53578
		private const string SerializedStrongNameKey = "StrongName";

		// Token: 0x0400D14B RID: 53579
		private const string SerializedFileSizeKey = "FileSize";

		// Token: 0x0400D14C RID: 53580
		private string fileName;

		// Token: 0x0400D14D RID: 53581
		private string strongName;

		// Token: 0x0400D14E RID: 53582
		private string groupRoot;

		// Token: 0x0400D14F RID: 53583
		private long fileSize;
	}
}
