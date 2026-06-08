using System;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020015AC RID: 5548
	internal class ServerWebProjectItemEnum : IServerWebProjectItemEnum
	{
		// Token: 0x0600E25F RID: 57951 RVA: 0x00593BC1 File Offset: 0x00591DC1
		internal ServerWebProjectItemEnum(ServerWebFolder folder)
		{
			this._folder = folder;
		}

		// Token: 0x17004502 RID: 17666
		// (get) Token: 0x0600E260 RID: 57952 RVA: 0x00593BD0 File Offset: 0x00591DD0
		int IServerWebProjectItemEnum.Count
		{
			get
			{
				return this._folder.SPFolder.SubFolders.Count + this._folder.SPFolder.Files.Count;
			}
		}

		// Token: 0x0600E261 RID: 57953 RVA: 0x00593C00 File Offset: 0x00591E00
		int IServerWebProjectItemEnum.Next(int count, out IServerWebProjectItem[] items)
		{
			int count2 = ((IServerWebProjectItemEnum)this).Count;
			if (count > count2 - this._currentIndex)
			{
				count = count2 - this._currentIndex;
			}
			int count3 = this._folder.SPFolder.SubFolders.Count;
			items = new IServerWebProjectItem[count];
			int i = 0;
			while (i < count)
			{
				if (this._currentIndex > count3)
				{
					items[i] = new ServerWebFolder(this._folder.SPFolder.SubFolders[this._currentIndex], this._folder);
				}
				else
				{
					items[i] = new ServerWebFile(this._folder.SPFolder.Files[this._currentIndex - count3], this._folder);
				}
				i++;
				this._currentIndex++;
			}
			return count;
		}

		// Token: 0x0600E262 RID: 57954 RVA: 0x00593CC3 File Offset: 0x00591EC3
		void IServerWebProjectItemEnum.Reset()
		{
			this._currentIndex = 0;
		}

		// Token: 0x04008E89 RID: 36489
		private ServerWebFolder _folder;

		// Token: 0x04008E8A RID: 36490
		private int _currentIndex;
	}
}
