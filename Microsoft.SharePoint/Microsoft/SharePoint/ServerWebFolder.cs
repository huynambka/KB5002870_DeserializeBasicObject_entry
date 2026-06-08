using System;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint
{
	// Token: 0x020015AD RID: 5549
	internal class ServerWebFolder : IServerWebFolderProjectItem, IServerWebProjectItem
	{
		// Token: 0x0600E263 RID: 57955 RVA: 0x00593CCC File Offset: 0x00591ECC
		internal ServerWebFolder(SPFolder folder, ServerWebFolder parent)
		{
			this._spFolder = folder;
			this._parent = parent;
		}

		// Token: 0x17004503 RID: 17667
		// (get) Token: 0x0600E264 RID: 57956 RVA: 0x00593CE2 File Offset: 0x00591EE2
		internal SPFolder SPFolder
		{
			get
			{
				return this._spFolder;
			}
		}

		// Token: 0x0600E265 RID: 57957 RVA: 0x00593CEA File Offset: 0x00591EEA
		private void EnsureParentFolder()
		{
			if (this._parent == null && this._spFolder.ParentFolder != null)
			{
				this._parent = new ServerWebFolder(this._spFolder.ParentFolder, null);
			}
		}

		// Token: 0x17004504 RID: 17668
		// (get) Token: 0x0600E266 RID: 57958 RVA: 0x00593D18 File Offset: 0x00591F18
		IServerWebProjectItemEnum IServerWebFolderProjectItem.Children
		{
			get
			{
				return new ServerWebProjectItemEnum(this);
			}
		}

		// Token: 0x17004505 RID: 17669
		// (get) Token: 0x0600E267 RID: 57959 RVA: 0x00593D20 File Offset: 0x00591F20
		string IServerWebProjectItem.Name
		{
			get
			{
				return this._spFolder.Name;
			}
		}

		// Token: 0x17004506 RID: 17670
		// (get) Token: 0x0600E268 RID: 57960 RVA: 0x00593D2D File Offset: 0x00591F2D
		IServerWebProjectItem IServerWebProjectItem.Parent
		{
			get
			{
				this.EnsureParentFolder();
				return this._parent;
			}
		}

		// Token: 0x17004507 RID: 17671
		// (get) Token: 0x0600E269 RID: 57961 RVA: 0x00593D3B File Offset: 0x00591F3B
		string IServerWebProjectItem.AppRelativeUrl
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(this._spFolder.Path);
			}
		}

		// Token: 0x17004508 RID: 17672
		// (get) Token: 0x0600E26A RID: 57962 RVA: 0x00593D4D File Offset: 0x00591F4D
		string IServerWebProjectItem.Contents
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x04008E8B RID: 36491
		private SPFolder _spFolder;

		// Token: 0x04008E8C RID: 36492
		private ServerWebFolder _parent;
	}
}
