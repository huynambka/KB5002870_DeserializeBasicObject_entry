using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

[Guid("06D77FE7-5E13-46B2-90DC-ECEFD896B834")]
internal sealed class SPDistributedCacheCryptoInfo : SPPersistedObject
{
	[Persisted]
	private SPEncryptedString _securedSecretKey;

	internal byte[] SecretKey
	{
		get
		{
			if ((SPPersistedObject)(object)_securedSecretKey == (SPPersistedObject)null)
			{
				return null;
			}
			SecureString secureStringValue = _securedSecretKey.SecureStringValue;
			string text = SPDistributedCacheUtils.SecureStringToString(secureStringValue);
			return SPDistributedCacheUtils.StringToBytes(text);
		}
	}

	public SPDistributedCacheCryptoInfo()
	{
	}

	private SPDistributedCacheCryptoInfo(SPPersistedObject parent)
		: base(string.Empty, parent)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		if ((SPPersistedObject)(object)_securedSecretKey == (SPPersistedObject)null)
		{
			SPEncryptedString val = new SPEncryptedString((string)null, (SPPersistedObject)(object)this);
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				val.UpdateSecureStringValue(SPSecureString.FromString(SPDistributedCacheUtils.BytesToString(aesCryptoServiceProvider.Key)));
			}
			_securedSecretKey = val;
		}
	}

	internal static SPDistributedCacheCryptoInfo Get(SPDistributedCacheClusterInfo clusterInfo)
	{
		try
		{
			SPDistributedCacheCryptoInfo sPDistributedCacheCryptoInfo = (SPDistributedCacheCryptoInfo)(object)SPFarm.Local.GetObject(string.Empty, ((SPPersistedObject)clusterInfo).Id, typeof(SPDistributedCacheCryptoInfo));
			if ((SPPersistedObject)(object)sPDistributedCacheCryptoInfo != (SPPersistedObject)null)
			{
				return sPDistributedCacheCryptoInfo;
			}
			sPDistributedCacheCryptoInfo = new SPDistributedCacheCryptoInfo((SPPersistedObject)(object)clusterInfo);
			((SPPersistedObject)sPDistributedCacheCryptoInfo).Update();
			return sPDistributedCacheCryptoInfo;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8697677u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheCryptoInfo - Exception {0}.", ex.ToString());
			return null;
		}
	}
}
