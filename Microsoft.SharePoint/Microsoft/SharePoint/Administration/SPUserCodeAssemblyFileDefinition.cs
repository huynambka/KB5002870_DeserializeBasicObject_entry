using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F98 RID: 8088
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodeAssemblyFileDefinition
	{
		// Token: 0x17006042 RID: 24642
		// (get) Token: 0x06013F1E RID: 81694 RVA: 0x007B8B43 File Offset: 0x007B6D43
		// (set) Token: 0x06013F1F RID: 81695 RVA: 0x007B8B4B File Offset: 0x007B6D4B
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

		// Token: 0x17006043 RID: 24643
		// (get) Token: 0x06013F20 RID: 81696 RVA: 0x007B8B54 File Offset: 0x007B6D54
		// (set) Token: 0x06013F21 RID: 81697 RVA: 0x007B8B5C File Offset: 0x007B6D5C
		public byte[] FileContents
		{
			get
			{
				return this.fileContents;
			}
			set
			{
				this.fileContents = value;
			}
		}

		// Token: 0x17006044 RID: 24644
		// (get) Token: 0x06013F22 RID: 81698 RVA: 0x007B8B65 File Offset: 0x007B6D65
		// (set) Token: 0x06013F23 RID: 81699 RVA: 0x007B8B6D File Offset: 0x007B6D6D
		public Stream FileStream
		{
			get
			{
				return this.fileStream;
			}
			set
			{
				this.fileStream = value;
			}
		}

		// Token: 0x0400D133 RID: 53555
		private string fileName;

		// Token: 0x0400D134 RID: 53556
		private byte[] fileContents;

		// Token: 0x0400D135 RID: 53557
		private Stream fileStream;
	}
}
