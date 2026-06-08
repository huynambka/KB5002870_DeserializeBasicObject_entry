using System;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C9A RID: 3226
	internal abstract class SPBackupDevice
	{
		// Token: 0x1700294F RID: 10575
		// (get) Token: 0x06008A58 RID: 35416
		// (set) Token: 0x06008A59 RID: 35417
		public abstract string Location { get; set; }

		// Token: 0x17002950 RID: 10576
		// (get) Token: 0x06008A5A RID: 35418 RVA: 0x003D39D0 File Offset: 0x003D1BD0
		public virtual int BlockSize
		{
			get
			{
				return -1;
			}
		}
	}
}
