using System;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x02001264 RID: 4708
	internal class SPAppLifecycleRemoteEventProperties
	{
		// Token: 0x0600BA92 RID: 47762 RVA: 0x004BC32C File Offset: 0x004BA52C
		public SPAppLifecycleRemoteEventProperties(Version version, Version previousVersion, Guid productId, string assetId, string contentMarket)
		{
			this.version = version;
			this.previousVersion = previousVersion;
			this.productId = productId;
			this.assetId = assetId;
			this.contentMarket = contentMarket;
		}

		// Token: 0x170037B5 RID: 14261
		// (get) Token: 0x0600BA93 RID: 47763 RVA: 0x004BC359 File Offset: 0x004BA559
		public Version Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170037B6 RID: 14262
		// (get) Token: 0x0600BA94 RID: 47764 RVA: 0x004BC361 File Offset: 0x004BA561
		public Version PreviousVersion
		{
			get
			{
				return this.previousVersion;
			}
		}

		// Token: 0x170037B7 RID: 14263
		// (get) Token: 0x0600BA95 RID: 47765 RVA: 0x004BC369 File Offset: 0x004BA569
		public Guid ProductId
		{
			get
			{
				return this.productId;
			}
		}

		// Token: 0x170037B8 RID: 14264
		// (get) Token: 0x0600BA96 RID: 47766 RVA: 0x004BC371 File Offset: 0x004BA571
		public string AssetId
		{
			get
			{
				return this.assetId;
			}
		}

		// Token: 0x170037B9 RID: 14265
		// (get) Token: 0x0600BA97 RID: 47767 RVA: 0x004BC379 File Offset: 0x004BA579
		public string ContentMarket
		{
			get
			{
				return this.contentMarket;
			}
		}

		// Token: 0x04006DF0 RID: 28144
		private Version version;

		// Token: 0x04006DF1 RID: 28145
		private Version previousVersion;

		// Token: 0x04006DF2 RID: 28146
		private Guid productId;

		// Token: 0x04006DF3 RID: 28147
		private string assetId;

		// Token: 0x04006DF4 RID: 28148
		private string contentMarket;
	}
}
