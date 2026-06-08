using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001747 RID: 5959
	[Guid("91B99289-CBAF-4799-9382-5E7D2F659D5F")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWnsConfigurationSettings : SPPersistedObject, ISPWnsConfigurationSettings
	{
		// Token: 0x0600F6A7 RID: 63143 RVA: 0x00605849 File Offset: 0x00603A49
		public SPWnsConfigurationSettings()
		{
		}

		// Token: 0x0600F6A8 RID: 63144 RVA: 0x00605865 File Offset: 0x00603A65
		internal SPWnsConfigurationSettings(string name, SPWebApplication webApp)
			: base(name, webApp)
		{
		}

		// Token: 0x0600F6A9 RID: 63145 RVA: 0x00605884 File Offset: 0x00603A84
		internal void InitializeSettings(SPFarm farm)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			if (initializationSettings.ContainsKey("WNS_ClientScope"))
			{
				this.CheckWritePerms();
				try
				{
					string text = null;
					if (!initializationSettings.TryGetSecret<string>("WNS_ClientSecret", out text))
					{
						throw new InvalidOperationException("Could not get SkyDriveClientSyncAppSecret");
					}
					this.SetClientSecret(farm, null, text);
					this.m_strChannelScope = initializationSettings.GetValue<string>("WNS_ClientScope");
					this.m_strClientId = initializationSettings.GetValue<string>("WNS_ClientId");
					this.m_authTokenUrl = new Uri(initializationSettings.GetValue<string>("WNS_AuthTokenUrl"));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5007112U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ignoring error trying to configure WNS settings. {0}", new object[] { ex });
				}
			}
			if (SPWnsConfigurationSettings.UseWebPushFramework)
			{
				if (string.IsNullOrEmpty(this.WebPushAppServerPublicKey))
				{
					this.GenerateWebPushAppServerKey();
				}
				if (!SPKillSwitch.IsActivated(SPWnsConfigurationSettings.KillWebPushEnableDefaultId, "1/18/2018", "SNAP_WebPushEnabledByDefault"))
				{
					this.WebPushEnabled = !initializationSettings.GetValue<bool>("WNS_DisableWebPush");
				}
			}
		}

		// Token: 0x17004C2C RID: 19500
		// (get) Token: 0x0600F6AA RID: 63146 RVA: 0x00605988 File Offset: 0x00603B88
		// (set) Token: 0x0600F6AB RID: 63147 RVA: 0x00605990 File Offset: 0x00603B90
		internal long MaxAlertsPerListForUser
		{
			get
			{
				return this.m_MaxAlertsPerListForUser;
			}
			set
			{
				this.CheckWritePerms();
				this.m_MaxAlertsPerListForUser = value;
			}
		}

		// Token: 0x17004C2D RID: 19501
		// (get) Token: 0x0600F6AC RID: 63148 RVA: 0x0060599F File Offset: 0x00603B9F
		// (set) Token: 0x0600F6AD RID: 63149 RVA: 0x006059A7 File Offset: 0x00603BA7
		internal long MaxAlertsPerList
		{
			get
			{
				return this.m_MaxAlertsPerList;
			}
			set
			{
				this.CheckWritePerms();
				this.m_MaxAlertsPerList = value;
			}
		}

		// Token: 0x17004C2E RID: 19502
		// (get) Token: 0x0600F6AE RID: 63150 RVA: 0x006059B6 File Offset: 0x00603BB6
		// (set) Token: 0x0600F6AF RID: 63151 RVA: 0x006059BE File Offset: 0x00603BBE
		internal Uri AuthTokenUrl
		{
			get
			{
				return this.m_authTokenUrl;
			}
			set
			{
				this.CheckWritePerms();
				this.m_authTokenUrl = value;
			}
		}

		// Token: 0x17004C2F RID: 19503
		// (get) Token: 0x0600F6B0 RID: 63152 RVA: 0x006059CD File Offset: 0x00603BCD
		Uri ISPWnsConfigurationSettings.AuthTokenUrlInternal
		{
			get
			{
				return this.AuthTokenUrl;
			}
		}

		// Token: 0x17004C30 RID: 19504
		// (get) Token: 0x0600F6B1 RID: 63153 RVA: 0x006059D5 File Offset: 0x00603BD5
		// (set) Token: 0x0600F6B2 RID: 63154 RVA: 0x006059DD File Offset: 0x00603BDD
		internal string ChannelScope
		{
			get
			{
				return this.m_strChannelScope;
			}
			set
			{
				this.CheckWritePerms();
				this.m_strChannelScope = value;
			}
		}

		// Token: 0x17004C31 RID: 19505
		// (get) Token: 0x0600F6B3 RID: 63155 RVA: 0x006059EC File Offset: 0x00603BEC
		string ISPWnsConfigurationSettings.ChannelScopeInternal
		{
			get
			{
				return this.ChannelScope;
			}
		}

		// Token: 0x17004C32 RID: 19506
		// (get) Token: 0x0600F6B4 RID: 63156 RVA: 0x006059F4 File Offset: 0x00603BF4
		// (set) Token: 0x0600F6B5 RID: 63157 RVA: 0x006059FC File Offset: 0x00603BFC
		internal string ClientId
		{
			get
			{
				return this.m_strClientId;
			}
			set
			{
				this.CheckWritePerms();
				this.m_strClientId = value;
			}
		}

		// Token: 0x17004C33 RID: 19507
		// (get) Token: 0x0600F6B6 RID: 63158 RVA: 0x00605A0B File Offset: 0x00603C0B
		string ISPWnsConfigurationSettings.ClientIdInternal
		{
			get
			{
				return this.ClientId;
			}
		}

		// Token: 0x17004C34 RID: 19508
		// (get) Token: 0x0600F6B7 RID: 63159 RVA: 0x00605A14 File Offset: 0x00603C14
		// (set) Token: 0x0600F6B8 RID: 63160 RVA: 0x00605A6E File Offset: 0x00603C6E
		internal string ClientSecret
		{
			get
			{
				this.CheckWritePerms();
				SPFarm farm = base.Farm;
				if (farm != null)
				{
					SPEncryptedString spencryptedString = (SPEncryptedString)farm.GetObject(string.Empty, base.Id, typeof(SPEncryptedString));
					if (spencryptedString != null)
					{
						return SPSecureString.ToString(spencryptedString.SecureStringValue);
					}
				}
				return null;
			}
			set
			{
				this.CheckWritePerms();
				this.SetClientSecret(base.Farm, this.ClientSecret, value);
			}
		}

		// Token: 0x17004C35 RID: 19509
		// (get) Token: 0x0600F6B9 RID: 63161 RVA: 0x00605A89 File Offset: 0x00603C89
		// (set) Token: 0x0600F6BA RID: 63162 RVA: 0x00605A91 File Offset: 0x00603C91
		internal string ApplicationSid
		{
			get
			{
				return this.m_appSid;
			}
			set
			{
				this.CheckWritePerms();
				this.m_appSid = value;
			}
		}

		// Token: 0x17004C36 RID: 19510
		// (get) Token: 0x0600F6BB RID: 63163 RVA: 0x00605AA0 File Offset: 0x00603CA0
		string ISPWnsConfigurationSettings.ApplicationSidInternal
		{
			get
			{
				return this.ApplicationSid;
			}
		}

		// Token: 0x17004C37 RID: 19511
		// (get) Token: 0x0600F6BC RID: 63164 RVA: 0x00605AA8 File Offset: 0x00603CA8
		// (set) Token: 0x0600F6BD RID: 63165 RVA: 0x00605AB0 File Offset: 0x00603CB0
		internal string CertificateThumbprint
		{
			get
			{
				return this.m_certificateThumbprint;
			}
			set
			{
				this.CheckWritePerms();
				this.m_certificateThumbprint = value;
			}
		}

		// Token: 0x17004C38 RID: 19512
		// (get) Token: 0x0600F6BE RID: 63166 RVA: 0x00605ABF File Offset: 0x00603CBF
		internal ReadOnlyCollection<string> AllowedNotificationUrlDomains
		{
			get
			{
				if (this.m_readonlyNotificationUrlAllowedDomains == null)
				{
					this.m_readonlyNotificationUrlAllowedDomains = new ReadOnlyCollection<string>(this.m_notificationUrlAllowedDomains);
				}
				return this.m_readonlyNotificationUrlAllowedDomains;
			}
		}

		// Token: 0x17004C39 RID: 19513
		// (get) Token: 0x0600F6BF RID: 63167 RVA: 0x00605AE0 File Offset: 0x00603CE0
		ReadOnlyCollection<string> ISPWnsConfigurationSettings.AllowedNotificationUrlDomainsInternal
		{
			get
			{
				return this.AllowedNotificationUrlDomains;
			}
		}

		// Token: 0x17004C3A RID: 19514
		// (get) Token: 0x0600F6C0 RID: 63168 RVA: 0x00605AE8 File Offset: 0x00603CE8
		// (set) Token: 0x0600F6C1 RID: 63169 RVA: 0x00605AF9 File Offset: 0x00603CF9
		public bool WebPushEnabled
		{
			get
			{
				return this.m_webPushEnabled && SPWnsConfigurationSettings.UseWebPushFramework;
			}
			set
			{
				if (string.IsNullOrEmpty(this.WebPushAppServerPublicKey))
				{
					throw new InvalidOperationException("WebPushAppServer keys are not configured.");
				}
				this.m_webPushEnabled = value;
			}
		}

		// Token: 0x17004C3B RID: 19515
		// (get) Token: 0x0600F6C2 RID: 63170 RVA: 0x00605B1A File Offset: 0x00603D1A
		public string WebPushAppServerPublicKey
		{
			get
			{
				if (this.m_webPushAppServerKeyPair == null)
				{
					return null;
				}
				return this.m_webPushAppServerKeyPair.PublicKey;
			}
		}

		// Token: 0x17004C3C RID: 19516
		// (get) Token: 0x0600F6C3 RID: 63171 RVA: 0x00605B31 File Offset: 0x00603D31
		internal static bool UseWebPushFramework
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPWnsConfigurationSettings.UseWebPushFrameworkKillSwitchId, "9/14/2017", "SNAP_UseWebPushFramework");
			}
		}

		// Token: 0x0600F6C4 RID: 63172 RVA: 0x00605B4A File Offset: 0x00603D4A
		public override void Update()
		{
			if (this.m_webPushAppServerKeyDirty)
			{
				this.m_webPushAppServerKeyPair.Update();
				this.m_webPushAppServerKeyDirty = false;
			}
			base.Update();
		}

		// Token: 0x0600F6C5 RID: 63173 RVA: 0x00605B6C File Offset: 0x00603D6C
		public override void Delete()
		{
			base.Delete();
			if (this.m_webPushAppServerKeyPair != null)
			{
				this.m_webPushAppServerKeyPair.Delete();
			}
		}

		// Token: 0x0600F6C6 RID: 63174 RVA: 0x00605B88 File Offset: 0x00603D88
		public string GenerateWebPushAppServerKey()
		{
			CngKeyCreationParameters cngKeyCreationParameters = new CngKeyCreationParameters
			{
				ExportPolicy = new CngExportPolicies?(CngExportPolicies.AllowPlaintextExport),
				KeyCreationOptions = CngKeyCreationOptions.MachineKey,
				KeyUsage = new CngKeyUsages?(CngKeyUsages.AllUsages),
				Provider = CngProvider.MicrosoftSoftwareKeyStorageProvider,
				UIPolicy = new CngUIPolicy(CngUIProtectionLevels.None)
			};
			string publicKey;
			using (CngKey cngKey = CngKey.Create(CngAlgorithm.ECDsaP256, null, cngKeyCreationParameters))
			{
				byte[] array = cngKey.Export(CngKeyBlobFormat.EccPrivateBlob);
				string text;
				if (SPKillSwitch.IsActivated(SPWnsConfigurationSettings.UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
				{
					text = SPWnsConfigurationSettings.Base64UrlEncoder.Encode(array);
				}
				else
				{
					text = SPBase64UrlEncoder.Encode(array);
				}
				this.SetWebPushAppServerKey(cngKey, text);
				publicKey = this.m_webPushAppServerKeyPair.PublicKey;
			}
			return publicKey;
		}

		// Token: 0x0600F6C7 RID: 63175 RVA: 0x00605C54 File Offset: 0x00603E54
		internal void SetWebPushAppServerKey(string webPushAppServerKey)
		{
			if (SPKillSwitch.IsActivated(SPWnsConfigurationSettings.UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
			{
				using (CngKey cngKey = CngKey.Import(SPWnsConfigurationSettings.Base64UrlEncoder.DecodeBytes(webPushAppServerKey), CngKeyBlobFormat.EccPrivateBlob))
				{
					this.SetWebPushAppServerKey(cngKey, webPushAppServerKey);
					return;
				}
			}
			using (CngKey cngKey2 = CngKey.Import(SPBase64UrlEncoder.DecodeBytes(webPushAppServerKey), CngKeyBlobFormat.EccPrivateBlob))
			{
				this.SetWebPushAppServerKey(cngKey2, webPushAppServerKey);
			}
		}

		// Token: 0x0600F6C8 RID: 63176 RVA: 0x00605CE0 File Offset: 0x00603EE0
		internal void SetAllowedNotificationUrlDomains(IEnumerable<string> allowedNotificationUrls)
		{
			if (allowedNotificationUrls == null)
			{
				allowedNotificationUrls = new List<string>();
			}
			this.m_notificationUrlAllowedDomains = allowedNotificationUrls.ToArray<string>();
			this.m_readonlyNotificationUrlAllowedDomains = new ReadOnlyCollection<string>(this.m_notificationUrlAllowedDomains);
		}

		// Token: 0x17004C3D RID: 19517
		// (get) Token: 0x0600F6C9 RID: 63177 RVA: 0x00605D09 File Offset: 0x00603F09
		string ISPWnsConfigurationSettings.ClientSecretInternal
		{
			get
			{
				return this.ClientSecret;
			}
		}

		// Token: 0x17004C3E RID: 19518
		// (get) Token: 0x0600F6CA RID: 63178 RVA: 0x00605D11 File Offset: 0x00603F11
		uint ISPWnsConfigurationSettings.MaxAuthFailureRetries
		{
			get
			{
				return 1U;
			}
		}

		// Token: 0x17004C3F RID: 19519
		// (get) Token: 0x0600F6CB RID: 63179 RVA: 0x00605D14 File Offset: 0x00603F14
		uint ISPWnsConfigurationSettings.MaxConnectionFailureRetries
		{
			get
			{
				return 3U;
			}
		}

		// Token: 0x17004C40 RID: 19520
		// (get) Token: 0x0600F6CC RID: 63180 RVA: 0x00605D17 File Offset: 0x00603F17
		uint ISPWnsConfigurationSettings.DefaultContinueAfterSeconds
		{
			get
			{
				return 120U;
			}
		}

		// Token: 0x17004C41 RID: 19521
		// (get) Token: 0x0600F6CD RID: 63181 RVA: 0x00605D1B File Offset: 0x00603F1B
		uint ISPWnsConfigurationSettings.MinContinueAfterSeconds
		{
			get
			{
				return 30U;
			}
		}

		// Token: 0x17004C42 RID: 19522
		// (get) Token: 0x0600F6CE RID: 63182 RVA: 0x00605D1F File Offset: 0x00603F1F
		uint ISPWnsConfigurationSettings.MaxContinueAfterSeconds
		{
			get
			{
				return 600U;
			}
		}

		// Token: 0x17004C43 RID: 19523
		// (get) Token: 0x0600F6CF RID: 63183 RVA: 0x00605D26 File Offset: 0x00603F26
		uint ISPWnsConfigurationSettings.NotificationBatchSize
		{
			get
			{
				return 10U;
			}
		}

		// Token: 0x17004C44 RID: 19524
		// (get) Token: 0x0600F6D0 RID: 63184 RVA: 0x00605D2A File Offset: 0x00603F2A
		uint ISPWnsConfigurationSettings.NotificationBatchTimeout
		{
			get
			{
				return 5000U;
			}
		}

		// Token: 0x17004C45 RID: 19525
		// (get) Token: 0x0600F6D1 RID: 63185 RVA: 0x00605D34 File Offset: 0x00603F34
		X509Certificate2 ISPWnsConfigurationSettings.Certificate
		{
			get
			{
				string certificateThumbprint = this.m_certificateThumbprint;
				bool flag = false;
				if (this.m_clientCertificate == null)
				{
					flag = true;
				}
				else if (!string.Equals(this.m_clientCertificate.Thumbprint, certificateThumbprint))
				{
					flag = true;
				}
				X509Certificate2 x509Certificate = null;
				if (flag)
				{
					if (!string.IsNullOrEmpty(certificateThumbprint))
					{
						SPWnsConfigurationSettings.ReadCertificateError readCertificateError = SPWnsConfigurationSettings.ReadCertificateError.None;
						x509Certificate = this.GetCertificate(certificateThumbprint, out readCertificateError);
						if (x509Certificate == null)
						{
							ULS.SendTraceTag(9204421U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "Error fetching Certificate to use with WNS. Error={0}", new object[] { readCertificateError.ToString() });
						}
					}
					this.m_clientCertificate = x509Certificate;
				}
				return this.m_clientCertificate;
			}
		}

		// Token: 0x17004C46 RID: 19526
		// (get) Token: 0x0600F6D2 RID: 63186 RVA: 0x00605DC3 File Offset: 0x00603FC3
		uint ISPWnsConfigurationSettings.MaxConcurrentThreads
		{
			get
			{
				return 3U;
			}
		}

		// Token: 0x17004C47 RID: 19527
		// (get) Token: 0x0600F6D3 RID: 63187 RVA: 0x00605DC6 File Offset: 0x00603FC6
		uint ISPWnsConfigurationSettings.MaxQueueLength
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPWnsConfigurationSettings.KillMaxQueueLengthBumpId, "1/17/2018", "SNAP_KillWnsMaxQueueLengthBump"))
				{
					return 200U;
				}
				return (uint)this.MaxAlertsPerList * 2U;
			}
		}

		// Token: 0x0600F6D4 RID: 63188 RVA: 0x00605DED File Offset: 0x00603FED
		string ISPWnsConfigurationSettings.GetWebPushAppServerKey(string publicKey)
		{
			if (this.m_webPushAppServerKeyPair == null)
			{
				return null;
			}
			return this.m_webPushAppServerKeyPair.GetPrivateKey(publicKey);
		}

		// Token: 0x0600F6D5 RID: 63189 RVA: 0x00605E08 File Offset: 0x00604008
		bool ISPWnsConfigurationSettings.IsNotificationUrlAllowed(Uri notificationUrl)
		{
			if (notificationUrl == null)
			{
				throw new ArgumentNullException("notificationUrl");
			}
			if (this.m_notificationUrlAllowedDomains != null)
			{
				foreach (string text in this.m_notificationUrlAllowedDomains)
				{
					if (notificationUrl.Host.EndsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600F6D6 RID: 63190 RVA: 0x00605E60 File Offset: 0x00604060
		internal void RecreateWebPushKeysWithSecureDBCredential()
		{
			if (this.m_webPushAppServerKeyPair != null)
			{
				this.m_webPushAppServerKeyPair.RemoveAllEncryptedStringSecrets();
				this.m_webPushAppServerKeyDirty = true;
				if (string.IsNullOrEmpty(this.WebPushAppServerPublicKey))
				{
					this.GenerateWebPushAppServerKey();
				}
				this.Update();
			}
		}

		// Token: 0x0600F6D7 RID: 63191 RVA: 0x00605E98 File Offset: 0x00604098
		private void SetClientSecret(SPFarm farm, string strCurrentSecret, string strNewSecret)
		{
			if (strCurrentSecret == null || !StringComparer.Ordinal.Equals(strNewSecret, strCurrentSecret))
			{
				SPEncryptedString spencryptedString = (SPEncryptedString)farm.GetObject(string.Empty, base.Id, typeof(SPEncryptedString));
				if (spencryptedString == null)
				{
					spencryptedString = new SPEncryptedString(string.Empty, farm.GetObject(base.Id), false);
				}
				spencryptedString.UpdateSecureStringValue(SPSecureString.FromString(strNewSecret));
			}
		}

		// Token: 0x0600F6D8 RID: 63192 RVA: 0x00605F04 File Offset: 0x00604104
		private void CheckWritePerms()
		{
			SPFarm farm = base.Farm;
			if (!farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x0600F6D9 RID: 63193 RVA: 0x00605F38 File Offset: 0x00604138
		private X509Certificate2 GetCertificate(string thumbprint, out SPWnsConfigurationSettings.ReadCertificateError readCertError)
		{
			readCertError = SPWnsConfigurationSettings.ReadCertificateError.None;
			X509Certificate2 x509Certificate = null;
			X509Certificate2 x509Certificate2;
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				try
				{
					x509Certificate = CertificateManager.GetCertificate(StoreName.My.ToString(), StoreLocation.LocalMachine, X509FindType.FindByThumbprint, thumbprint);
					if (x509Certificate == null)
					{
						readCertError = SPWnsConfigurationSettings.ReadCertificateError.NotFound;
					}
				}
				catch (ArgumentException)
				{
					readCertError = SPWnsConfigurationSettings.ReadCertificateError.MultipleCertificatesFound;
				}
				x509Certificate2 = x509Certificate;
			}
			return x509Certificate2;
		}

		// Token: 0x0600F6DA RID: 63194 RVA: 0x00605FA0 File Offset: 0x006041A0
		private void SetWebPushAppServerKey(CngKey ecdsaP256Key, string encodedPrivateKey)
		{
			byte[] array = ecdsaP256Key.Export(CngKeyBlobFormat.EccPublicBlob);
			byte[] array2 = new byte[array.Length + 1 - 8];
			array2[0] = 4;
			Array.Copy(array, 8, array2, 1, array.Length - 8);
			string text;
			if (SPKillSwitch.IsActivated(SPWnsConfigurationSettings.UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
			{
				text = SPWnsConfigurationSettings.Base64UrlEncoder.Encode(array2);
			}
			else
			{
				text = SPBase64UrlEncoder.Encode(array2);
			}
			if (string.Equals(this.WebPushAppServerPublicKey, text, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(24932747U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "SetWebPushAppServerKey: New public key matches existing one. Skipping.");
				return;
			}
			if (this.m_webPushAppServerKeyPair == null)
			{
				this.m_webPushAppServerKeyPair = new SPLazyRolloverKeyPair(this, 24);
			}
			this.m_webPushAppServerKeyPair.SetKeyPair(text, encodedPrivateKey);
			this.m_webPushAppServerKeyDirty = true;
		}

		// Token: 0x0400993C RID: 39228
		internal const string DefaultName = "Wns Configuration Settings";

		// Token: 0x0400993D RID: 39229
		internal const string MaxConnectionFailureRetriesPropertyName = "Wns_MaxConnectionFailureRetries";

		// Token: 0x0400993E RID: 39230
		internal const string MaxAuthFailureRetriesPropertyName = "Wns_MaxAuthFailureRetries";

		// Token: 0x0400993F RID: 39231
		internal const string DefaultContinueAfterSecondsPropertyName = "Wns_DefaultContinueAfterSeconds";

		// Token: 0x04009940 RID: 39232
		internal const string MinContinueAfterSecondsPropertyName = "Wns_MinContinueAfterSeconds";

		// Token: 0x04009941 RID: 39233
		internal const string MaxContinueAfterSecondsPropertyName = "Wns_MaxContinueAfterSeconds";

		// Token: 0x04009942 RID: 39234
		internal const string BatchLimitPropertyName = "Wns_BatchLimit";

		// Token: 0x04009943 RID: 39235
		internal const string NotificationBatchTimeoutPropertyName = "Wns_NotificationBatchTimeout";

		// Token: 0x04009944 RID: 39236
		internal const string MaxConcurrentThreadsPropertyName = "Wns_MaxConcurrentThreads";

		// Token: 0x04009945 RID: 39237
		internal const string MaxQueueLengthPropertyName = "Wns_MaxQueueLength";

		// Token: 0x04009946 RID: 39238
		internal const uint c_MaxAuthFailureRetries = 1U;

		// Token: 0x04009947 RID: 39239
		internal const uint c_MaxConnectionFailureRetries = 3U;

		// Token: 0x04009948 RID: 39240
		internal const uint c_DefaultContinueAfterSeconds = 120U;

		// Token: 0x04009949 RID: 39241
		internal const uint c_MinContinueAfterSeconds = 30U;

		// Token: 0x0400994A RID: 39242
		internal const uint c_MaxContinueAfterSeconds = 600U;

		// Token: 0x0400994B RID: 39243
		internal const uint c_BatchLimit = 10U;

		// Token: 0x0400994C RID: 39244
		internal const uint c_BatchLimitV2 = 7U;

		// Token: 0x0400994D RID: 39245
		internal const uint c_NotificationBatchTimeout = 5000U;

		// Token: 0x0400994E RID: 39246
		internal const uint c_MaxConcurrentThreads = 3U;

		// Token: 0x0400994F RID: 39247
		internal const uint c_MaxQueueLength = 200U;

		// Token: 0x04009950 RID: 39248
		internal const uint c_QueueWaitTimeLogThresholdSeconds = 60U;

		// Token: 0x04009951 RID: 39249
		internal const int c_ServicePointConnectionLimit = 10;

		// Token: 0x04009952 RID: 39250
		internal const int c_ServicePointConnectionLimitV2 = 30;

		// Token: 0x04009953 RID: 39251
		internal const int c_ServicePointMaxIdleTime = 30000;

		// Token: 0x04009954 RID: 39252
		private static readonly Guid UseUnifiedBase64UrlEncoder = new Guid("A2B4BCA6-1306-4616-8367-3913CA9DAC20");

		// Token: 0x04009955 RID: 39253
		[Persisted]
		private Uri m_authTokenUrl;

		// Token: 0x04009956 RID: 39254
		[Persisted]
		private string m_strChannelScope;

		// Token: 0x04009957 RID: 39255
		[Persisted]
		private string m_strClientId;

		// Token: 0x04009958 RID: 39256
		[Persisted]
		private long m_MaxAlertsPerListForUser = 5L;

		// Token: 0x04009959 RID: 39257
		[Persisted]
		private long m_MaxAlertsPerList = 1000L;

		// Token: 0x0400995A RID: 39258
		[Persisted]
		private string m_appSid;

		// Token: 0x0400995B RID: 39259
		[Persisted]
		private string m_certificateThumbprint;

		// Token: 0x0400995C RID: 39260
		[Persisted]
		private string[] m_notificationUrlAllowedDomains;

		// Token: 0x0400995D RID: 39261
		[Persisted]
		private bool m_webPushEnabled;

		// Token: 0x0400995E RID: 39262
		[Persisted]
		private SPLazyRolloverKeyPair m_webPushAppServerKeyPair;

		// Token: 0x0400995F RID: 39263
		private bool m_webPushAppServerKeyDirty;

		// Token: 0x04009960 RID: 39264
		private ReadOnlyCollection<string> m_readonlyNotificationUrlAllowedDomains;

		// Token: 0x04009961 RID: 39265
		private X509Certificate2 m_clientCertificate;

		// Token: 0x04009962 RID: 39266
		private static Guid KillWebPushEnableDefaultId = new Guid("d4d832aa-6dd3-43d6-9ceb-3d97bb4d9b0c");

		// Token: 0x04009963 RID: 39267
		private static readonly Guid UseWebPushFrameworkKillSwitchId = new Guid("06003aa8-62b0-4945-bffb-324fdf4f2f60");

		// Token: 0x04009964 RID: 39268
		private static Guid KillMaxQueueLengthBumpId = new Guid("b06f4093-01d1-4d9f-bf6f-4868c8d08860");

		// Token: 0x02001748 RID: 5960
		private enum ReadCertificateError
		{
			// Token: 0x04009966 RID: 39270
			None,
			// Token: 0x04009967 RID: 39271
			NotFound,
			// Token: 0x04009968 RID: 39272
			MultipleCertificatesFound
		}

		// Token: 0x02001749 RID: 5961
		[Obsolete("Please use SPBase64UrlEncoder.")]
		internal static class Base64UrlEncoder
		{
			// Token: 0x0600F6DC RID: 63196 RVA: 0x00606090 File Offset: 0x00604290
			public static string Encode(byte[] arg)
			{
				if (arg == null)
				{
					throw new ArgumentNullException("arg");
				}
				string text = Convert.ToBase64String(arg).Split(new char[] { SPWnsConfigurationSettings.Base64UrlEncoder.Base64PadCharacter })[0];
				return text.Replace(SPWnsConfigurationSettings.Base64UrlEncoder.Base64Character62, SPWnsConfigurationSettings.Base64UrlEncoder.Base64UrlCharacter62).Replace(SPWnsConfigurationSettings.Base64UrlEncoder.Base64Character63, SPWnsConfigurationSettings.Base64UrlEncoder.Base64UrlCharacter63);
			}

			// Token: 0x0600F6DD RID: 63197 RVA: 0x006060E8 File Offset: 0x006042E8
			public static string Encode(string arg)
			{
				if (string.IsNullOrWhiteSpace(arg))
				{
					throw new ArgumentNullException("arg");
				}
				return SPWnsConfigurationSettings.Base64UrlEncoder.Encode(SPWnsConfigurationSettings.Base64UrlEncoder.TextEncoding.GetBytes(arg));
			}

			// Token: 0x0600F6DE RID: 63198 RVA: 0x00606110 File Offset: 0x00604310
			public static byte[] DecodeBytes(string arg)
			{
				string text = arg.Replace(SPWnsConfigurationSettings.Base64UrlEncoder.Base64UrlCharacter62, SPWnsConfigurationSettings.Base64UrlEncoder.Base64Character62);
				text = text.Replace(SPWnsConfigurationSettings.Base64UrlEncoder.Base64UrlCharacter63, SPWnsConfigurationSettings.Base64UrlEncoder.Base64Character63);
				switch (text.Length % 4)
				{
				case 0:
					goto IL_0072;
				case 2:
					text += SPWnsConfigurationSettings.Base64UrlEncoder.DoubleBase64PadCharacter;
					goto IL_0072;
				case 3:
					text += SPWnsConfigurationSettings.Base64UrlEncoder.Base64PadCharacter;
					goto IL_0072;
				}
				throw new ArgumentException("Illegal base64url string!", arg);
				IL_0072:
				return Convert.FromBase64String(text);
			}

			// Token: 0x0600F6DF RID: 63199 RVA: 0x00606195 File Offset: 0x00604395
			public static string Decode(string arg)
			{
				return SPWnsConfigurationSettings.Base64UrlEncoder.TextEncoding.GetString(SPWnsConfigurationSettings.Base64UrlEncoder.DecodeBytes(arg));
			}

			// Token: 0x04009969 RID: 39273
			private static char Base64Character62 = '+';

			// Token: 0x0400996A RID: 39274
			private static char Base64Character63 = '/';

			// Token: 0x0400996B RID: 39275
			private static char Base64PadCharacter = '=';

			// Token: 0x0400996C RID: 39276
			private static char Base64UrlCharacter62 = '-';

			// Token: 0x0400996D RID: 39277
			private static char Base64UrlCharacter63 = '_';

			// Token: 0x0400996E RID: 39278
			private static string DoubleBase64PadCharacter = string.Format(CultureInfo.InvariantCulture, "{0}{0}", new object[] { SPWnsConfigurationSettings.Base64UrlEncoder.Base64PadCharacter });

			// Token: 0x0400996F RID: 39279
			public static Encoding TextEncoding = Encoding.UTF8;
		}
	}
}
