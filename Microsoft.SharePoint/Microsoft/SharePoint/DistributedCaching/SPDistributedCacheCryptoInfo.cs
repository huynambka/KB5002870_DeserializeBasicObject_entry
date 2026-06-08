using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A29 RID: 6697
	[Guid("06D77FE7-5E13-46B2-90DC-ECEFD896B834")]
	internal sealed class SPDistributedCacheCryptoInfo : SPPersistedObject
	{
		// Token: 0x06010CF6 RID: 68854 RVA: 0x006816F6 File Offset: 0x0067F8F6
		public SPDistributedCacheCryptoInfo()
		{
		}

		// Token: 0x06010CF7 RID: 68855 RVA: 0x00681700 File Offset: 0x0067F900
		private SPDistributedCacheCryptoInfo(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
			if (this._securedSecretKey == null)
			{
				SPEncryptedString spencryptedString = new SPEncryptedString(null, this);
				using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
				{
					spencryptedString.UpdateSecureStringValue(SPSecureString.FromString(SPDistributedCacheUtils.BytesToString(aesCryptoServiceProvider.Key)));
				}
				this._securedSecretKey = spencryptedString;
			}
		}

		// Token: 0x06010CF8 RID: 68856 RVA: 0x00681770 File Offset: 0x0067F970
		internal static SPDistributedCacheCryptoInfo Get(SPDistributedCacheClusterInfo clusterInfo)
		{
			SPDistributedCacheCryptoInfo spdistributedCacheCryptoInfo2;
			try
			{
				SPDistributedCacheCryptoInfo spdistributedCacheCryptoInfo = (SPDistributedCacheCryptoInfo)SPFarm.Local.GetObject(string.Empty, clusterInfo.Id, typeof(SPDistributedCacheCryptoInfo));
				if (spdistributedCacheCryptoInfo != null)
				{
					spdistributedCacheCryptoInfo2 = spdistributedCacheCryptoInfo;
				}
				else
				{
					spdistributedCacheCryptoInfo = new SPDistributedCacheCryptoInfo(clusterInfo);
					spdistributedCacheCryptoInfo.Update();
					spdistributedCacheCryptoInfo2 = spdistributedCacheCryptoInfo;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8697677U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheCryptoInfo - Exception {0}.", new object[] { ex.ToString() });
				spdistributedCacheCryptoInfo2 = null;
			}
			return spdistributedCacheCryptoInfo2;
		}

		// Token: 0x17005321 RID: 21281
		// (get) Token: 0x06010CF9 RID: 68857 RVA: 0x00681800 File Offset: 0x0067FA00
		internal byte[] SecretKey
		{
			get
			{
				if (this._securedSecretKey == null)
				{
					return null;
				}
				SecureString secureStringValue = this._securedSecretKey.SecureStringValue;
				string text = SPDistributedCacheUtils.SecureStringToString(secureStringValue);
				return SPDistributedCacheUtils.StringToBytes(text);
			}
		}

		// Token: 0x0400ACEB RID: 44267
		[Persisted]
		private SPEncryptedString _securedSecretKey;
	}
}
