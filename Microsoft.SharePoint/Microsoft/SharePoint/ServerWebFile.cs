using System;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020015AF RID: 5551
	internal class ServerWebFile : IServerWebProjectItem
	{
		// Token: 0x0600E271 RID: 57969 RVA: 0x00593E64 File Offset: 0x00592064
		internal ServerWebFile(SPFile file, ServerWebFolder parent)
		{
			this._spFile = file;
			this._parent = parent;
		}

		// Token: 0x0600E272 RID: 57970 RVA: 0x00593E7A File Offset: 0x0059207A
		private void EnsureParentFolder()
		{
			if (this._parent == null && this._spFile.ParentFolder != null)
			{
				this._parent = new ServerWebFolder(this._spFile.ParentFolder, null);
			}
		}

		// Token: 0x1700450D RID: 17677
		// (get) Token: 0x0600E273 RID: 57971 RVA: 0x00593EA8 File Offset: 0x005920A8
		string IServerWebProjectItem.Name
		{
			get
			{
				return this._spFile.Name;
			}
		}

		// Token: 0x1700450E RID: 17678
		// (get) Token: 0x0600E274 RID: 57972 RVA: 0x00593EB5 File Offset: 0x005920B5
		IServerWebProjectItem IServerWebProjectItem.Parent
		{
			get
			{
				this.EnsureParentFolder();
				return this._parent;
			}
		}

		// Token: 0x1700450F RID: 17679
		// (get) Token: 0x0600E275 RID: 57973 RVA: 0x00593EC3 File Offset: 0x005920C3
		string IServerWebProjectItem.AppRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this._spFile.Path);
			}
		}

		// Token: 0x17004510 RID: 17680
		// (get) Token: 0x0600E276 RID: 57974 RVA: 0x00593ED8 File Offset: 0x005920D8
		string IServerWebProjectItem.Contents
		{
			get
			{
				if (this._spFile.ParentFolder == null || this._spFile.ParentFolder.ParentWeb == null)
				{
					return string.Empty;
				}
				return this._spFile.ParentFolder.ParentWeb.GetFileAsString(SPResourcePath.GetDecodedUrlOrDefault(this._spFile.Path));
			}
		}

		// Token: 0x04008E90 RID: 36496
		private SPFile _spFile;

		// Token: 0x04008E91 RID: 36497
		private ServerWebFolder _parent;
	}
}
