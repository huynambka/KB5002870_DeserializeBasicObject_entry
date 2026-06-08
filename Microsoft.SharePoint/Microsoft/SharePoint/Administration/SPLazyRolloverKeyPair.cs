using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006BC RID: 1724
	internal sealed class SPLazyRolloverKeyPair : SPAutoSerializingObject
	{
		// Token: 0x0600439B RID: 17307 RVA: 0x00217B89 File Offset: 0x00215D89
		public SPLazyRolloverKeyPair()
		{
		}

		// Token: 0x0600439C RID: 17308 RVA: 0x00217BA7 File Offset: 0x00215DA7
		public SPLazyRolloverKeyPair(SPPersistedObject parent, int lazyExpirationHours)
		{
			this.m_parent = parent;
			this.m_history = new List<SPKeyPairHistoryEntry>();
			this.m_lazyExpirationHours = lazyExpirationHours;
		}

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x0600439D RID: 17309 RVA: 0x00217BDE File Offset: 0x00215DDE
		public string PublicKey
		{
			get
			{
				return this.m_publicKey;
			}
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x00217C04 File Offset: 0x00215E04
		public string GetPrivateKey(string publicKey)
		{
			if (string.IsNullOrEmpty(publicKey))
			{
				throw new ArgumentNullException("publicKey");
			}
			string text = null;
			if (publicKey == this.m_publicKey)
			{
				text = this.m_privateKeyObjectName;
			}
			else
			{
				DateTime utcNow = this.DateTimeProvider.UtcNow;
				foreach (SPKeyPairHistoryEntry spkeyPairHistoryEntry in this.m_history)
				{
					if (!spkeyPairHistoryEntry.Expired(utcNow) && spkeyPairHistoryEntry.PublicKey == publicKey)
					{
						text = spkeyPairHistoryEntry.PrivateKeyObjectName;
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			SPSecureDBCredential privateKey = this.GetPrivateKeySecureDBCredential(text);
			if (privateKey == null)
			{
				ULS.SendTraceTag(24932692U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to find a SPEncryptedString for private key Name:{0}", new object[] { text });
				throw new InvalidOperationException("Unable to find a SPEncryptedString for a given private key object name");
			}
			string result = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				result = privateKey.Password;
			});
			return result;
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x00217D24 File Offset: 0x00215F24
		public void SetKeyPair(string publicKey, string privateKey)
		{
			if (string.IsNullOrEmpty(publicKey))
			{
				throw new ArgumentNullException("publicKey");
			}
			if (privateKey == null || privateKey.Length <= 0)
			{
				throw new ArgumentNullException("privateKey");
			}
			if (this.m_publicKey != null)
			{
				this.MoveCurrentKeyPairToHistory();
			}
			this.m_publicKey = publicKey;
			this.m_privateKeyObjectName = "LRKP" + Guid.NewGuid().ToString();
			SPSecureDBCredential spsecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings(this.m_privateKeyObjectName, true, SPUtilityInternal.VKEY_FPSECredentials, this.m_parent);
			spsecureDBCredential.Username = "UserName";
			spsecureDBCredential.Password = privateKey;
			this.m_secretsPendingUpdate.Add(spsecureDBCredential);
		}

		// Token: 0x060043A0 RID: 17312 RVA: 0x00217DC9 File Offset: 0x00215FC9
		public void Update()
		{
			this.CommitNewPrivateKeys();
			this.RemoveExpiredHistoryEntries();
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x00217DD8 File Offset: 0x00215FD8
		public void Delete()
		{
			if (this.m_privateKeyObjectName != null)
			{
				this.DeletePrivateKeySecureDBCredential(this.m_privateKeyObjectName);
			}
			foreach (SPKeyPairHistoryEntry spkeyPairHistoryEntry in this.m_history)
			{
				this.DeletePrivateKeySecureDBCredential(spkeyPairHistoryEntry.PrivateKeyObjectName);
			}
			this.m_history.Clear();
		}

		// Token: 0x060043A2 RID: 17314 RVA: 0x00217E50 File Offset: 0x00216050
		protected override void OnDeserialization()
		{
			this.m_parent = this.m_ContainingObject;
			base.OnDeserialization();
		}

		// Token: 0x060043A3 RID: 17315 RVA: 0x00217E64 File Offset: 0x00216064
		internal void RemoveAllEncryptedStringSecrets()
		{
			if (this.m_privateKeyObjectName != null && this.DeletePrivateKeyEncryptedString(this.m_privateKeyObjectName))
			{
				this.m_publicKey = null;
				this.m_privateKeyObjectName = null;
			}
			for (int i = this.m_history.Count - 1; i >= 0; i--)
			{
				SPKeyPairHistoryEntry spkeyPairHistoryEntry = this.m_history[i];
				if (this.DeletePrivateKeyEncryptedString(spkeyPairHistoryEntry.PrivateKeyObjectName))
				{
					this.m_history.Remove(spkeyPairHistoryEntry);
				}
			}
		}

		// Token: 0x060043A4 RID: 17316 RVA: 0x00217ED8 File Offset: 0x002160D8
		private void MoveCurrentKeyPairToHistory()
		{
			SPKeyPairHistoryEntry spkeyPairHistoryEntry = new SPKeyPairHistoryEntry(this.m_publicKey, this.m_privateKeyObjectName, this.DateTimeProvider.UtcNow.AddHours((double)this.m_lazyExpirationHours));
			this.m_history.Add(spkeyPairHistoryEntry);
		}

		// Token: 0x060043A5 RID: 17317 RVA: 0x00217F20 File Offset: 0x00216120
		private void CommitNewPrivateKeys()
		{
			foreach (SPSecureDBCredential spsecureDBCredential in this.m_secretsPendingUpdate)
			{
				spsecureDBCredential.Update();
			}
			this.m_secretsPendingUpdate.Clear();
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x00217F80 File Offset: 0x00216180
		private void RemoveExpiredHistoryEntries()
		{
			for (int i = this.m_history.Count - 1; i >= 0; i--)
			{
				SPKeyPairHistoryEntry spkeyPairHistoryEntry = this.m_history[i];
				if (spkeyPairHistoryEntry.Expired(this.DateTimeProvider.UtcNow))
				{
					this.DeletePrivateKeySecureDBCredential(spkeyPairHistoryEntry.PrivateKeyObjectName);
					this.m_history.Remove(spkeyPairHistoryEntry);
				}
			}
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x00217FDE File Offset: 0x002161DE
		private SPEncryptedString GetPrivateKeyEncryptedString(string name)
		{
			return this.m_parent.GetChild<SPEncryptedString>(name);
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x00217FEC File Offset: 0x002161EC
		private bool DeletePrivateKeyEncryptedString(string name)
		{
			SPEncryptedString privateKeyEncryptedString = this.GetPrivateKeyEncryptedString(name);
			if (privateKeyEncryptedString != null)
			{
				privateKeyEncryptedString.Delete();
				return true;
			}
			return false;
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x00218014 File Offset: 0x00216214
		private SPSecureDBCredential GetPrivateKeySecureDBCredential(string name)
		{
			foreach (SPSecureDBCredential spsecureDBCredential in this.m_secretsPendingUpdate)
			{
				if (string.Equals(spsecureDBCredential.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return spsecureDBCredential;
				}
			}
			return this.m_parent.GetChild<SPSecureDBCredential>(name);
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x00218084 File Offset: 0x00216284
		private void DeletePrivateKeySecureDBCredential(string name)
		{
			SPSecureDBCredential privateKeySecureDBCredential = this.GetPrivateKeySecureDBCredential(name);
			if (privateKeySecureDBCredential != null)
			{
				privateKeySecureDBCredential.Delete();
			}
		}

		// Token: 0x04002B22 RID: 11042
		[Persisted]
		private int m_lazyExpirationHours;

		// Token: 0x04002B23 RID: 11043
		[Persisted]
		private string m_publicKey;

		// Token: 0x04002B24 RID: 11044
		[Persisted]
		private string m_privateKeyObjectName;

		// Token: 0x04002B25 RID: 11045
		[Persisted]
		private List<SPKeyPairHistoryEntry> m_history;

		// Token: 0x04002B26 RID: 11046
		private List<SPSecureDBCredential> m_secretsPendingUpdate = new List<SPSecureDBCredential>();

		// Token: 0x04002B27 RID: 11047
		internal IDateTimeProvider DateTimeProvider = SystemDateTimeProvider.Instance;

		// Token: 0x04002B28 RID: 11048
		private SPPersistedObject m_parent;
	}
}
