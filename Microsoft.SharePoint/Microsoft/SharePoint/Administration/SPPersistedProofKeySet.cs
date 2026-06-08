using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Office.OpenWebApplication;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E6 RID: 2278
	[Guid("F5DB12D5-1C7F-49FC-AB0B-06ADAD30607C")]
	internal class SPPersistedProofKeySet : SPPersistedObject
	{
		// Token: 0x17001A5A RID: 6746
		// (get) Token: 0x06005E1A RID: 24090 RVA: 0x002CDA55 File Offset: 0x002CBC55
		internal string Old
		{
			get
			{
				return this._old;
			}
		}

		// Token: 0x17001A5B RID: 6747
		// (get) Token: 0x06005E1B RID: 24091 RVA: 0x002CDA5D File Offset: 0x002CBC5D
		internal string Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x06005E1C RID: 24092 RVA: 0x002CDA65 File Offset: 0x002CBC65
		// (set) Token: 0x06005E1D RID: 24093 RVA: 0x002CDA6D File Offset: 0x002CBC6D
		internal string DiscoveryEndpoint
		{
			get
			{
				return this._discoveryEndpoint;
			}
			set
			{
				this._discoveryEndpoint = value;
				this.Update();
			}
		}

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x06005E1E RID: 24094 RVA: 0x002CDA7C File Offset: 0x002CBC7C
		internal string ServerHash
		{
			get
			{
				return this._serverHash;
			}
		}

		// Token: 0x17001A5E RID: 6750
		// (get) Token: 0x06005E1F RID: 24095 RVA: 0x002CDA84 File Offset: 0x002CBC84
		internal string ServerName
		{
			get
			{
				return this.Name.Substring("WopiProofKeySet_".Length);
			}
		}

		// Token: 0x06005E20 RID: 24096 RVA: 0x002CDA9B File Offset: 0x002CBC9B
		internal static string NameFromServerName(string serverName)
		{
			return "WopiProofKeySet_" + serverName;
		}

		// Token: 0x06005E21 RID: 24097 RVA: 0x002CDAA8 File Offset: 0x002CBCA8
		public SPPersistedProofKeySet()
		{
		}

		// Token: 0x06005E22 RID: 24098 RVA: 0x002CDAB0 File Offset: 0x002CBCB0
		internal SPPersistedProofKeySet(string serverName, ProofKeySet keys, string discoveryEndpoint)
			: base(SPPersistedProofKeySet.NameFromServerName(serverName), SPFileUrlRedirectManager.Local)
		{
			this._old = keys.Old;
			this._current = keys.Current;
			this._discoveryEndpoint = discoveryEndpoint;
			byte[] bytes = new UTF8Encoding().GetBytes(serverName);
			byte[] array = SHA1.Create().ComputeHash(bytes);
			this._serverHash = Convert.ToBase64String(array);
		}

		// Token: 0x06005E23 RID: 24099 RVA: 0x002CDB14 File Offset: 0x002CBD14
		internal void UpdateKeyData(ProofKeySet proofKeys)
		{
			if (this._old == proofKeys.Old && this._current == proofKeys.Current)
			{
				ULS.SendTraceTag(2212307U, ULSCat.msoulscat_WSS_WOPI, ULSTraceLevel.Verbose, "WOPI Proof Keys - Existing keys match updated values for server {0}", new object[] { this.ServerName });
				return;
			}
			this._old = proofKeys.Old;
			this._current = proofKeys.Current;
			this.Update();
		}

		// Token: 0x040038BC RID: 14524
		private const string ProofKeyNamePrefix = "WopiProofKeySet_";

		// Token: 0x040038BD RID: 14525
		[Persisted]
		private string _old;

		// Token: 0x040038BE RID: 14526
		[Persisted]
		private string _current;

		// Token: 0x040038BF RID: 14527
		[Persisted]
		private string _discoveryEndpoint;

		// Token: 0x040038C0 RID: 14528
		[Persisted]
		private readonly string _serverHash;
	}
}
