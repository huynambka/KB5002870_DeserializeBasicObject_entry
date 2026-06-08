using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000889 RID: 2185
	[Guid("5F5CB964-874A-41af-8319-09FBF606BAC3")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPEncryptedString : SPPersistedObject
	{
		// Token: 0x0600599E RID: 22942 RVA: 0x002B1E00 File Offset: 0x002B0000
		public SPEncryptedString()
		{
		}

		// Token: 0x0600599F RID: 22943 RVA: 0x002B1E1A File Offset: 0x002B001A
		public SPEncryptedString(string name, SPPersistedObject owner)
			: this(name, owner, true)
		{
		}

		// Token: 0x060059A0 RID: 22944 RVA: 0x002B1E28 File Offset: 0x002B0028
		public SPEncryptedString(string name, SPPersistedObject owner, bool farmIsParent)
			: base((name != null) ? name : Guid.NewGuid().ToString("D"), farmIsParent ? owner.Farm : owner)
		{
			this.m_OwnerId = owner.Id;
		}

		// Token: 0x17001908 RID: 6408
		// (get) Token: 0x060059A1 RID: 22945 RVA: 0x002B1E7D File Offset: 0x002B007D
		public Guid OwnerId
		{
			get
			{
				return this.m_OwnerId;
			}
		}

		// Token: 0x17001909 RID: 6409
		// (get) Token: 0x060059A2 RID: 22946 RVA: 0x002B1E88 File Offset: 0x002B0088
		public SecureString SecureStringValue
		{
			get
			{
				this.CheckCredentialLock();
				SecureString secureStringValue = this.GetSecureStringValue();
				this.CheckCredentialLock();
				return secureStringValue;
			}
		}

		// Token: 0x1700190A RID: 6410
		// (get) Token: 0x060059A3 RID: 22947 RVA: 0x002B1EA9 File Offset: 0x002B00A9
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("EncryptedStringTypeName", new object[0]);
			}
		}

		// Token: 0x060059A4 RID: 22948 RVA: 0x002B1EBB File Offset: 0x002B00BB
		public void UpdateSecureStringValue(SecureString value)
		{
			this.CheckCredentialLock();
			this.SetSecureStringValue(value);
			base.Update();
			this.CheckCredentialLock();
		}

		// Token: 0x060059A5 RID: 22949 RVA: 0x002B1ED6 File Offset: 0x002B00D6
		public override void Update()
		{
			if (this.m_ThrowOnUpdate)
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialUpdateEncryptedString", new object[0]));
			}
			this.CheckCredentialLock();
			base.Update();
			this.m_ThrowOnUpdate = true;
			this.CheckCredentialLock();
		}

		// Token: 0x060059A6 RID: 22950 RVA: 0x002B1F10 File Offset: 0x002B0110
		internal void UpgradeToV4Encryption()
		{
			bool fallBackToV3RegKey = SPCredentialManager.FallBackToV3RegKey;
			try
			{
				if (null != base.Farm && null == SPCredentialManager.Farm)
				{
					SPCredentialManager.Farm = base.Farm;
				}
				SPCredentialManager.FallBackToV3RegKey = true;
				SecureString secureStringValue = this.SecureStringValue;
				this.SetSecureStringValue(secureStringValue);
				this.UpdateInternal();
			}
			finally
			{
				SPCredentialManager.FallBackToV3RegKey = fallBackToV3RegKey;
			}
		}

		// Token: 0x060059A7 RID: 22951 RVA: 0x002B1F80 File Offset: 0x002B0180
		internal void GetAndCacheSecureStringValue(byte[] rgbAlternateKey)
		{
			if (!this.m_IsSecureStringSet)
			{
				this.m_SecureStringValue = this.GetSecureStringValue(rgbAlternateKey);
				this.m_IsSecureStringSet = true;
			}
		}

		// Token: 0x060059A8 RID: 22952 RVA: 0x002B1F9E File Offset: 0x002B019E
		internal SecureString GetSecureStringValue()
		{
			return this.GetSecureStringValue(null);
		}

		// Token: 0x060059A9 RID: 22953 RVA: 0x002B1FA8 File Offset: 0x002B01A8
		internal SecureString GetSecureStringValue(byte[] rgbAlternateKey)
		{
			ULS.SendTraceTag(926037357U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entering SPEncryptedString.GetSecureStringValue({0},{1})", new object[] { base.Id, this.m_OwnerId }) });
			SecureString secureString = null;
			try
			{
				secureString = SPCredentialManager.DecryptWithMasterKey(this.m_EncryptedString, base.Farm);
			}
			catch
			{
				if (rgbAlternateKey == null)
				{
					throw;
				}
				secureString = this.DecryptWithCustomKey(rgbAlternateKey);
			}
			ULS.SendTraceTag(926037358U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPEncryptedString.GetSecureStringValue");
			return secureString;
		}

		// Token: 0x060059AA RID: 22954 RVA: 0x002B2058 File Offset: 0x002B0258
		internal SecureString DecryptWithCustomKey(byte[] rgbAlternateKey)
		{
			return SPCredentialManager.DecryptWithKey(this.m_EncryptedString, rgbAlternateKey);
		}

		// Token: 0x060059AB RID: 22955 RVA: 0x002B2066 File Offset: 0x002B0266
		internal void UpdateCachedSecureStringValue()
		{
			if (!this.m_IsSecureStringSet)
			{
				throw new InvalidOperationException();
			}
			this.SetSecureStringValue(this.m_SecureStringValue);
			base.Update();
			this.m_SecureStringValue.Dispose();
			this.m_SecureStringValue = null;
			this.m_IsSecureStringSet = false;
		}

		// Token: 0x060059AC RID: 22956 RVA: 0x002B20A4 File Offset: 0x002B02A4
		internal void SetSecureStringValue(SecureString sstrValue)
		{
			ULS.SendTraceTag(926037359U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entering SPEncryptedString.SetSecureStringValue({0},{1})", new object[] { base.Id, this.m_OwnerId }) });
			byte[] array = SPCredentialManager.EncryptWithMasterKey(sstrValue);
			this.m_EncryptedString = array;
			ULS.SendTraceTag(926037360U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPEncryptedString.SetSecureStringValue");
		}

		// Token: 0x060059AD RID: 22957 RVA: 0x002B2129 File Offset: 0x002B0329
		internal void UpdateInternal()
		{
			base.Update();
		}

		// Token: 0x060059AE RID: 22958 RVA: 0x002B2131 File Offset: 0x002B0331
		private void CheckCredentialLock()
		{
			if (SPFarm.Joined && SPEncryptedString.CredentialLockExists(base.Farm))
			{
				throw new InvalidOperationException(SPResource.GetString("CredentialLockActive", new object[0]));
			}
		}

		// Token: 0x060059AF RID: 22959 RVA: 0x002B2160 File Offset: 0x002B0360
		internal static bool CredentialLockExists(SPFarm farm)
		{
			SPTimerService timerService = farm.TimerService;
			if (timerService == null)
			{
				return false;
			}
			SPMasterPassphraseDeploymentJobDefinition value = timerService.JobDefinitions.GetValue<SPMasterPassphraseDeploymentJobDefinition>("job-admin-passphrase-change");
			return !(value == null);
		}

		// Token: 0x04003669 RID: 13929
		[Persisted]
		private byte[] m_EncryptedString;

		// Token: 0x0400366A RID: 13930
		[Persisted]
		private Guid m_OwnerId = Guid.Empty;

		// Token: 0x0400366B RID: 13931
		private SecureString m_SecureStringValue;

		// Token: 0x0400366C RID: 13932
		private bool m_IsSecureStringSet;

		// Token: 0x0400366D RID: 13933
		private bool m_ThrowOnUpdate = true;
	}
}
