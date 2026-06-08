using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008A0 RID: 2208
	[Guid("2CF8688B-9998-4E9F-B435-CDBE31951BDA")]
	internal class SPFarmEncryptionData : SPPersistedObject
	{
		// Token: 0x1700197D RID: 6525
		// (get) Token: 0x06005B19 RID: 23321 RVA: 0x002B98E0 File Offset: 0x002B7AE0
		internal bool ReadyToValidatePassphrase
		{
			get
			{
				return null != this.m_rgbEncryptedId;
			}
		}

		// Token: 0x1700197E RID: 6526
		// (get) Token: 0x06005B1A RID: 23322 RVA: 0x002B98EE File Offset: 0x002B7AEE
		// (set) Token: 0x06005B1B RID: 23323 RVA: 0x002B98F6 File Offset: 0x002B7AF6
		internal byte[] StoredFarmEncryptionKey
		{
			get
			{
				return this.m_rgbStoredFarmEncryptionKey;
			}
			set
			{
				if (SPCredentialManager.ArrayEquals(this.m_rgbStoredFarmEncryptionKey, value))
				{
					return;
				}
				this.m_rgbStoredFarmEncryptionKey = value;
				this.Update();
			}
		}

		// Token: 0x1700197F RID: 6527
		// (get) Token: 0x06005B1C RID: 23324 RVA: 0x002B9914 File Offset: 0x002B7B14
		internal byte[] OldStoredFarmEncryptionKey
		{
			get
			{
				return this.m_rgbOldStoredFarmEncryptionKey;
			}
		}

		// Token: 0x06005B1D RID: 23325 RVA: 0x002B991C File Offset: 0x002B7B1C
		internal void DoBackup()
		{
			byte[] storedFarmEncryptionKey = this.StoredFarmEncryptionKey;
			if (SPCredentialManager.ArrayEquals(this.m_rgbOldStoredFarmEncryptionKey, storedFarmEncryptionKey))
			{
				return;
			}
			this.m_rgbOldStoredFarmEncryptionKey = storedFarmEncryptionKey;
			this.Update();
		}

		// Token: 0x06005B1E RID: 23326 RVA: 0x002B994C File Offset: 0x002B7B4C
		internal void ClearBackup()
		{
			if (this.m_rgbOldStoredFarmEncryptionKey == null)
			{
				return;
			}
			this.m_rgbOldStoredFarmEncryptionKey = null;
			this.Update();
		}

		// Token: 0x06005B1F RID: 23327 RVA: 0x002B9964 File Offset: 0x002B7B64
		internal void OnMasterPassphraseUpdate()
		{
			this.StoredFarmEncryptionKey = SPCredentialManager.StoredFarmEncryptionKey;
			SecureString secureString = SPSecureString.FromString(base.Farm.Id.ToString());
			byte[] array = SPCredentialManager.EncryptWithKey(secureString, SPCredentialManager.MasterKey);
			if (SPCredentialManager.ArrayEquals(this.m_rgbEncryptedId, array))
			{
				return;
			}
			this.m_rgbEncryptedId = array;
			this.Update();
		}

		// Token: 0x06005B20 RID: 23328 RVA: 0x002B99C4 File Offset: 0x002B7BC4
		internal bool MasterPassphraseIsValid(SecureString masterPassphrase)
		{
			try
			{
				byte[] array = SPCredentialManager.CreateKey(true, masterPassphrase);
				return this.PassphraseKeyIsValid(array);
			}
			catch (Exception ex)
			{
				string message = ex.Message;
				ULS.SendTraceTag(1647392818U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception while validating passphrase: {0}", new object[] { message });
			}
			return false;
		}

		// Token: 0x06005B21 RID: 23329 RVA: 0x002B9A28 File Offset: 0x002B7C28
		internal bool PassphraseKeyIsValid(byte[] rgbKey)
		{
			try
			{
				SecureString secureString = SPCredentialManager.DecryptWithKey(this.StoredFarmEncryptionKey, rgbKey);
				ULS.SendTraceTag(1715041141U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully decrypted farm encryption key in SPFarm.PassphraseKeyIsValid");
				secureString.Dispose();
				SecureString secureString2 = SPCredentialManager.DecryptWithKey(this.m_rgbEncryptedId, rgbKey);
				ULS.SendTraceTag(1715041142U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully decrypted farm ID in SPFarm.PassphraseKeyIsValid");
				string text = SPSecureString.ToString(secureString2);
				secureString2.Dispose();
				return base.Farm.Id.ToString() == text;
			}
			catch (Exception ex)
			{
				string message = ex.Message;
				ULS.SendTraceTag(1680960117U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception while validating passphrase key: {0}", new object[] { message });
			}
			return false;
		}

		// Token: 0x06005B22 RID: 23330 RVA: 0x002B9AF8 File Offset: 0x002B7CF8
		internal static SPFarmEncryptionData GetFromFarm(SPFarm farm)
		{
			SPFarmEncryptionData spfarmEncryptionData = farm.GetChild<SPFarmEncryptionData>("SPFarmEncryptionData");
			if (null == spfarmEncryptionData)
			{
				spfarmEncryptionData = new SPFarmEncryptionData(farm);
			}
			return spfarmEncryptionData;
		}

		// Token: 0x06005B23 RID: 23331 RVA: 0x002B9B22 File Offset: 0x002B7D22
		public SPFarmEncryptionData()
		{
		}

		// Token: 0x06005B24 RID: 23332 RVA: 0x002B9B2A File Offset: 0x002B7D2A
		public SPFarmEncryptionData(SPFarm farm)
			: base("SPFarmEncryptionData", farm)
		{
		}

		// Token: 0x040036EE RID: 14062
		private const string m_name = "SPFarmEncryptionData";

		// Token: 0x040036EF RID: 14063
		[Persisted]
		private byte[] m_rgbEncryptedId;

		// Token: 0x040036F0 RID: 14064
		[Persisted]
		private byte[] m_rgbStoredFarmEncryptionKey;

		// Token: 0x040036F1 RID: 14065
		[Persisted]
		private byte[] m_rgbOldStoredFarmEncryptionKey;
	}
}
