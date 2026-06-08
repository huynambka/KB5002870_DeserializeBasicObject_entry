using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200067F RID: 1663
	internal class SPAppRuntimeMetadata
	{
		// Token: 0x0600419B RID: 16795 RVA: 0x0020C108 File Offset: 0x0020A308
		internal SPAppRuntimeMetadata(SPAppRuntimeMetadataCollection metadataCollection, Guid appInstanceId)
		{
			this.m_appInstanceId = appInstanceId;
			this.m_appRuntimeMetadataCollection = metadataCollection;
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x0600419C RID: 16796 RVA: 0x0020C11E File Offset: 0x0020A31E
		internal Guid AppInstanceId
		{
			get
			{
				return this.m_appInstanceId;
			}
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x0020C126 File Offset: 0x0020A326
		internal Dictionary<string, string> GetTokens()
		{
			this.EnsureDataFetched();
			return this.m_baseTokens;
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x0020C134 File Offset: 0x0020A334
		internal string GetOAuthAppId()
		{
			this.EnsureDataFetched();
			return this.m_oauthAppId;
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x0020C142 File Offset: 0x0020A342
		internal bool GetIsUpgrading()
		{
			this.EnsureDataFetched();
			return this.m_isUpgrading;
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x0020C150 File Offset: 0x0020A350
		internal bool GetIsInstalled()
		{
			this.EnsureDataFetched();
			return this.m_isInstalled;
		}

		// Token: 0x060041A1 RID: 16801 RVA: 0x0020C15E File Offset: 0x0020A35E
		internal bool GetIsKilled()
		{
			this.EnsureDataFetched();
			return this.m_isKilled;
		}

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x0020C16C File Offset: 0x0020A36C
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x0020C174 File Offset: 0x0020A374
		internal bool DataFetched
		{
			get
			{
				return this.m_dataFetched;
			}
			set
			{
				this.m_dataFetched = value;
			}
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x0020C17D File Offset: 0x0020A37D
		internal void SetRuntimeMetaData(string oAuthAppId, bool isUpgrading, bool isInstalled, bool isKilled)
		{
			this.m_oauthAppId = oAuthAppId;
			this.m_isUpgrading = isUpgrading;
			this.m_isInstalled = isInstalled;
			this.m_isKilled = isKilled;
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x0020C19C File Offset: 0x0020A39C
		internal void AddToken(string valueKey, string value)
		{
			if (this.m_baseTokens == null)
			{
				this.m_baseTokens = new Dictionary<string, string>(StringComparer.Ordinal);
			}
			this.m_baseTokens[valueKey] = value;
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x0020C1C3 File Offset: 0x0020A3C3
		private void EnsureDataFetched()
		{
			if (!this.m_dataFetched)
			{
				this.m_appRuntimeMetadataCollection.EnsureFetchedAppInstanceIdData(this.m_appInstanceId);
			}
		}

		// Token: 0x04002A36 RID: 10806
		private Guid m_appInstanceId;

		// Token: 0x04002A37 RID: 10807
		private SPAppRuntimeMetadataCollection m_appRuntimeMetadataCollection;

		// Token: 0x04002A38 RID: 10808
		private bool m_dataFetched;

		// Token: 0x04002A39 RID: 10809
		private Dictionary<string, string> m_baseTokens;

		// Token: 0x04002A3A RID: 10810
		private string m_oauthAppId;

		// Token: 0x04002A3B RID: 10811
		private bool m_isUpgrading;

		// Token: 0x04002A3C RID: 10812
		private bool m_isInstalled;

		// Token: 0x04002A3D RID: 10813
		private bool m_isKilled;
	}
}
