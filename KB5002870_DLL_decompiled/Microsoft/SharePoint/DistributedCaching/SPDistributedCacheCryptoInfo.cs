using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching;

[Guid("06D77FE7-5E13-46B2-90DC-ECEFD896B834")]
internal sealed class SPDistributedCacheCryptoInfo : SPPersistedObject
{
	[Persisted]
	private SPEncryptedString _securedSecretKey;

	internal byte[] SecretKey
	{
		get
		{
			if (_securedSecretKey == null)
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
		if (_securedSecretKey == null)
		{
			SPEncryptedString sPEncryptedString = new SPEncryptedString(null, this);
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				sPEncryptedString.UpdateSecureStringValue(SPSecureString.FromString(SPDistributedCacheUtils.BytesToString(aesCryptoServiceProvider.Key)));
			}
			_securedSecretKey = sPEncryptedString;
		}
	}

	internal static SPDistributedCacheCryptoInfo Get(SPDistributedCacheClusterInfo clusterInfo)
	{
		try
		{
			SPDistributedCacheCryptoInfo sPDistributedCacheCryptoInfo = (SPDistributedCacheCryptoInfo)SPFarm.Local.GetObject(string.Empty, clusterInfo.Id, typeof(SPDistributedCacheCryptoInfo));
			if (sPDistributedCacheCryptoInfo != null)
			{
				return sPDistributedCacheCryptoInfo;
			}
			sPDistributedCacheCryptoInfo = new SPDistributedCacheCryptoInfo(clusterInfo);
			sPDistributedCacheCryptoInfo.Update();
			return sPDistributedCacheCryptoInfo;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8697677u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "Unexpected error occurred in SPDistributedCacheCryptoInfo - Exception {0}.", ex.ToString());
			return null;
		}
	}
}
