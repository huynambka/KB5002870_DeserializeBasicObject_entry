using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001492 RID: 5266
	[ClientCallableType(Name = "FolderCollectionAddParameters", ServerTypeId = "{80315927-dc9d-47d8-a95d-b776a33373be}", ValueObject = true)]
	[SubsetCallableType]
	public class SPFolderCreationInformation
	{
		// Token: 0x1700413D RID: 16701
		// (get) Token: 0x0600D582 RID: 54658 RVA: 0x00548B57 File Offset: 0x00546D57
		// (set) Token: 0x0600D583 RID: 54659 RVA: 0x00548B5F File Offset: 0x00546D5F
		[ClientCallable]
		public bool Overwrite
		{
			get
			{
				return this.m_overwrite;
			}
			set
			{
				this.m_overwrite = value;
			}
		}

		// Token: 0x1700413E RID: 16702
		// (get) Token: 0x0600D584 RID: 54660 RVA: 0x00548B68 File Offset: 0x00546D68
		// (set) Token: 0x0600D585 RID: 54661 RVA: 0x00548B70 File Offset: 0x00546D70
		[ClientCallable]
		public bool EnsureUniqueFileName { get; set; }

		// Token: 0x040086E9 RID: 34537
		private bool m_overwrite;
	}
}
