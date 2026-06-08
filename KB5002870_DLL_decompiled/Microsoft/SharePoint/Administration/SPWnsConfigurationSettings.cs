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

namespace Microsoft.SharePoint.Administration;

[Guid("91B99289-CBAF-4799-9382-5E7D2F659D5F")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWnsConfigurationSettings : SPPersistedObject, ISPWnsConfigurationSettings
{
	private enum ReadCertificateError
	{
		None,
		NotFound,
		MultipleCertificatesFound
	}

	[Obsolete("Please use SPBase64UrlEncoder.")]
	internal static class Base64UrlEncoder
	{
		private static char Base64Character62 = '+';

		private static char Base64Character63 = '/';

		private static char Base64PadCharacter = '=';

		private static char Base64UrlCharacter62 = '-';

		private static char Base64UrlCharacter63 = '_';

		private static string DoubleBase64PadCharacter = string.Format(CultureInfo.InvariantCulture, "{0}{0}", new object[1] { Base64PadCharacter });

		public static Encoding TextEncoding = Encoding.UTF8;

		public static string Encode(byte[] arg)
		{
			if (arg == null)
			{
				throw new ArgumentNullException("arg");
			}
			string text = Convert.ToBase64String(arg).Split(Base64PadCharacter)[0];
			return text.Replace(Base64Character62, Base64UrlCharacter62).Replace(Base64Character63, Base64UrlCharacter63);
		}

		public static string Encode(string arg)
		{
			if (string.IsNullOrWhiteSpace(arg))
			{
				throw new ArgumentNullException("arg");
			}
			return Encode(TextEncoding.GetBytes(arg));
		}

		public static byte[] DecodeBytes(string arg)
		{
			string text = arg;
			text = text.Replace(Base64UrlCharacter62, Base64Character62);
			text = text.Replace(Base64UrlCharacter63, Base64Character63);
			switch (text.Length % 4)
			{
			case 2:
				text += DoubleBase64PadCharacter;
				break;
			case 3:
				text += Base64PadCharacter;
				break;
			default:
				throw new ArgumentException("Illegal base64url string!", arg);
			case 0:
				break;
			}
			return Convert.FromBase64String(text);
		}

		public static string Decode(string arg)
		{
			return TextEncoding.GetString(DecodeBytes(arg));
		}
	}

	internal const string DefaultName = "Wns Configuration Settings";

	internal const string MaxConnectionFailureRetriesPropertyName = "Wns_MaxConnectionFailureRetries";

	internal const string MaxAuthFailureRetriesPropertyName = "Wns_MaxAuthFailureRetries";

	internal const string DefaultContinueAfterSecondsPropertyName = "Wns_DefaultContinueAfterSeconds";

	internal const string MinContinueAfterSecondsPropertyName = "Wns_MinContinueAfterSeconds";

	internal const string MaxContinueAfterSecondsPropertyName = "Wns_MaxContinueAfterSeconds";

	internal const string BatchLimitPropertyName = "Wns_BatchLimit";

	internal const string NotificationBatchTimeoutPropertyName = "Wns_NotificationBatchTimeout";

	internal const string MaxConcurrentThreadsPropertyName = "Wns_MaxConcurrentThreads";

	internal const string MaxQueueLengthPropertyName = "Wns_MaxQueueLength";

	internal const uint c_MaxAuthFailureRetries = 1u;

	internal const uint c_MaxConnectionFailureRetries = 3u;

	internal const uint c_DefaultContinueAfterSeconds = 120u;

	internal const uint c_MinContinueAfterSeconds = 30u;

	internal const uint c_MaxContinueAfterSeconds = 600u;

	internal const uint c_BatchLimit = 10u;

	internal const uint c_BatchLimitV2 = 7u;

	internal const uint c_NotificationBatchTimeout = 5000u;

	internal const uint c_MaxConcurrentThreads = 3u;

	internal const uint c_MaxQueueLength = 200u;

	internal const uint c_QueueWaitTimeLogThresholdSeconds = 60u;

	internal const int c_ServicePointConnectionLimit = 10;

	internal const int c_ServicePointConnectionLimitV2 = 30;

	internal const int c_ServicePointMaxIdleTime = 30000;

	private static readonly Guid UseUnifiedBase64UrlEncoder = new Guid("A2B4BCA6-1306-4616-8367-3913CA9DAC20");

	[Persisted]
	private Uri m_authTokenUrl;

	[Persisted]
	private string m_strChannelScope;

	[Persisted]
	private string m_strClientId;

	[Persisted]
	private long m_MaxAlertsPerListForUser = 5L;

	[Persisted]
	private long m_MaxAlertsPerList = 1000L;

	[Persisted]
	private string m_appSid;

	[Persisted]
	private string m_certificateThumbprint;

	[Persisted]
	private string[] m_notificationUrlAllowedDomains;

	[Persisted]
	private bool m_webPushEnabled;

	[Persisted]
	private SPLazyRolloverKeyPair m_webPushAppServerKeyPair;

	private bool m_webPushAppServerKeyDirty;

	private ReadOnlyCollection<string> m_readonlyNotificationUrlAllowedDomains;

	private X509Certificate2 m_clientCertificate;

	private static Guid KillWebPushEnableDefaultId = new Guid("d4d832aa-6dd3-43d6-9ceb-3d97bb4d9b0c");

	private static readonly Guid UseWebPushFrameworkKillSwitchId = new Guid("06003aa8-62b0-4945-bffb-324fdf4f2f60");

	private static Guid KillMaxQueueLengthBumpId = new Guid("b06f4093-01d1-4d9f-bf6f-4868c8d08860");

	internal long MaxAlertsPerListForUser
	{
		get
		{
			return m_MaxAlertsPerListForUser;
		}
		set
		{
			CheckWritePerms();
			m_MaxAlertsPerListForUser = value;
		}
	}

	internal long MaxAlertsPerList
	{
		get
		{
			return m_MaxAlertsPerList;
		}
		set
		{
			CheckWritePerms();
			m_MaxAlertsPerList = value;
		}
	}

	internal Uri AuthTokenUrl
	{
		get
		{
			return m_authTokenUrl;
		}
		set
		{
			CheckWritePerms();
			m_authTokenUrl = value;
		}
	}

	Uri ISPWnsConfigurationSettings.AuthTokenUrlInternal => AuthTokenUrl;

	internal string ChannelScope
	{
		get
		{
			return m_strChannelScope;
		}
		set
		{
			CheckWritePerms();
			m_strChannelScope = value;
		}
	}

	string ISPWnsConfigurationSettings.ChannelScopeInternal => ChannelScope;

	internal string ClientId
	{
		get
		{
			return m_strClientId;
		}
		set
		{
			CheckWritePerms();
			m_strClientId = value;
		}
	}

	string ISPWnsConfigurationSettings.ClientIdInternal => ClientId;

	internal string ClientSecret
	{
		get
		{
			CheckWritePerms();
			SPFarm farm = base.Farm;
			if (farm != null)
			{
				SPEncryptedString sPEncryptedString = (SPEncryptedString)farm.GetObject(string.Empty, base.Id, typeof(SPEncryptedString));
				if (sPEncryptedString != null)
				{
					return SPSecureString.ToString(sPEncryptedString.SecureStringValue);
				}
			}
			return null;
		}
		set
		{
			CheckWritePerms();
			SetClientSecret(base.Farm, ClientSecret, value);
		}
	}

	internal string ApplicationSid
	{
		get
		{
			return m_appSid;
		}
		set
		{
			CheckWritePerms();
			m_appSid = value;
		}
	}

	string ISPWnsConfigurationSettings.ApplicationSidInternal => ApplicationSid;

	internal string CertificateThumbprint
	{
		get
		{
			return m_certificateThumbprint;
		}
		set
		{
			CheckWritePerms();
			m_certificateThumbprint = value;
		}
	}

	internal ReadOnlyCollection<string> AllowedNotificationUrlDomains
	{
		get
		{
			if (m_readonlyNotificationUrlAllowedDomains == null)
			{
				m_readonlyNotificationUrlAllowedDomains = new ReadOnlyCollection<string>(m_notificationUrlAllowedDomains);
			}
			return m_readonlyNotificationUrlAllowedDomains;
		}
	}

	ReadOnlyCollection<string> ISPWnsConfigurationSettings.AllowedNotificationUrlDomainsInternal => AllowedNotificationUrlDomains;

	public bool WebPushEnabled
	{
		get
		{
			if (m_webPushEnabled)
			{
				return UseWebPushFramework;
			}
			return false;
		}
		set
		{
			if (string.IsNullOrEmpty(WebPushAppServerPublicKey))
			{
				throw new InvalidOperationException("WebPushAppServer keys are not configured.");
			}
			m_webPushEnabled = value;
		}
	}

	public string WebPushAppServerPublicKey
	{
		get
		{
			if (m_webPushAppServerKeyPair == null)
			{
				return null;
			}
			return m_webPushAppServerKeyPair.PublicKey;
		}
	}

	internal static bool UseWebPushFramework => !SPKillSwitch.IsActivated(UseWebPushFrameworkKillSwitchId, "9/14/2017", "SNAP_UseWebPushFramework");

	string ISPWnsConfigurationSettings.ClientSecretInternal => ClientSecret;

	uint ISPWnsConfigurationSettings.MaxAuthFailureRetries => 1u;

	uint ISPWnsConfigurationSettings.MaxConnectionFailureRetries => 3u;

	uint ISPWnsConfigurationSettings.DefaultContinueAfterSeconds => 120u;

	uint ISPWnsConfigurationSettings.MinContinueAfterSeconds => 30u;

	uint ISPWnsConfigurationSettings.MaxContinueAfterSeconds => 600u;

	uint ISPWnsConfigurationSettings.NotificationBatchSize => 10u;

	uint ISPWnsConfigurationSettings.NotificationBatchTimeout => 5000u;

	X509Certificate2 ISPWnsConfigurationSettings.Certificate
	{
		get
		{
			string certificateThumbprint = m_certificateThumbprint;
			bool flag = false;
			if (m_clientCertificate == null)
			{
				flag = true;
			}
			else if (!string.Equals(m_clientCertificate.Thumbprint, certificateThumbprint))
			{
				flag = true;
			}
			X509Certificate2 x509Certificate = null;
			if (flag)
			{
				if (!string.IsNullOrEmpty(certificateThumbprint))
				{
					ReadCertificateError readCertError = ReadCertificateError.None;
					x509Certificate = GetCertificate(certificateThumbprint, out readCertError);
					if (x509Certificate == null)
					{
						ULS.SendTraceTag(9204421u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "Error fetching Certificate to use with WNS. Error={0}", readCertError.ToString());
					}
				}
				m_clientCertificate = x509Certificate;
			}
			return m_clientCertificate;
		}
	}

	uint ISPWnsConfigurationSettings.MaxConcurrentThreads => 3u;

	uint ISPWnsConfigurationSettings.MaxQueueLength
	{
		get
		{
			if (SPKillSwitch.IsActivated(KillMaxQueueLengthBumpId, "1/17/2018", "SNAP_KillWnsMaxQueueLengthBump"))
			{
				return 200u;
			}
			return (uint)((int)MaxAlertsPerList * 2);
		}
	}

	public SPWnsConfigurationSettings()
	{
	}

	internal SPWnsConfigurationSettings(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	internal void InitializeSettings(SPFarm farm)
	{
		SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
		if (initializationSettings.ContainsKey("WNS_ClientScope"))
		{
			CheckWritePerms();
			try
			{
				string secret = null;
				if (!initializationSettings.TryGetSecret<string>("WNS_ClientSecret", out secret))
				{
					throw new InvalidOperationException("Could not get SkyDriveClientSyncAppSecret");
				}
				SetClientSecret(farm, null, secret);
				m_strChannelScope = initializationSettings.GetValue<string>("WNS_ClientScope");
				m_strClientId = initializationSettings.GetValue<string>("WNS_ClientId");
				m_authTokenUrl = new Uri(initializationSettings.GetValue<string>("WNS_AuthTokenUrl"));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5007112u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Ignoring error trying to configure WNS settings. {0}", ex);
			}
		}
		if (UseWebPushFramework)
		{
			if (string.IsNullOrEmpty(WebPushAppServerPublicKey))
			{
				GenerateWebPushAppServerKey();
			}
			if (!SPKillSwitch.IsActivated(KillWebPushEnableDefaultId, "1/18/2018", "SNAP_WebPushEnabledByDefault"))
			{
				WebPushEnabled = !initializationSettings.GetValue<bool>("WNS_DisableWebPush");
			}
		}
	}

	public override void Update()
	{
		if (m_webPushAppServerKeyDirty)
		{
			m_webPushAppServerKeyPair.Update();
			m_webPushAppServerKeyDirty = false;
		}
		base.Update();
	}

	public override void Delete()
	{
		base.Delete();
		if (m_webPushAppServerKeyPair != null)
		{
			m_webPushAppServerKeyPair.Delete();
		}
	}

	public string GenerateWebPushAppServerKey()
	{
		CngKeyCreationParameters cngKeyCreationParameters = new CngKeyCreationParameters();
		cngKeyCreationParameters.ExportPolicy = CngExportPolicies.AllowPlaintextExport;
		cngKeyCreationParameters.KeyCreationOptions = CngKeyCreationOptions.MachineKey;
		cngKeyCreationParameters.KeyUsage = CngKeyUsages.AllUsages;
		cngKeyCreationParameters.Provider = CngProvider.MicrosoftSoftwareKeyStorageProvider;
		cngKeyCreationParameters.UIPolicy = new CngUIPolicy(CngUIProtectionLevels.None);
		CngKeyCreationParameters creationParameters = cngKeyCreationParameters;
		using CngKey cngKey = CngKey.Create(CngAlgorithm.ECDsaP256, null, creationParameters);
		byte[] arg = cngKey.Export(CngKeyBlobFormat.EccPrivateBlob);
		string text = null;
		text = ((!SPKillSwitch.IsActivated(UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder.")) ? SPBase64UrlEncoder.Encode(arg) : Base64UrlEncoder.Encode(arg));
		SetWebPushAppServerKey(cngKey, text);
		return m_webPushAppServerKeyPair.PublicKey;
	}

	internal void SetWebPushAppServerKey(string webPushAppServerKey)
	{
		if (SPKillSwitch.IsActivated(UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
		{
			using (CngKey ecdsaP256Key = CngKey.Import(Base64UrlEncoder.DecodeBytes(webPushAppServerKey), CngKeyBlobFormat.EccPrivateBlob))
			{
				SetWebPushAppServerKey(ecdsaP256Key, webPushAppServerKey);
				return;
			}
		}
		using CngKey ecdsaP256Key2 = CngKey.Import(SPBase64UrlEncoder.DecodeBytes(webPushAppServerKey), CngKeyBlobFormat.EccPrivateBlob);
		SetWebPushAppServerKey(ecdsaP256Key2, webPushAppServerKey);
	}

	internal void SetAllowedNotificationUrlDomains(IEnumerable<string> allowedNotificationUrls)
	{
		if (allowedNotificationUrls == null)
		{
			allowedNotificationUrls = new List<string>();
		}
		m_notificationUrlAllowedDomains = allowedNotificationUrls.ToArray();
		m_readonlyNotificationUrlAllowedDomains = new ReadOnlyCollection<string>(m_notificationUrlAllowedDomains);
	}

	string ISPWnsConfigurationSettings.GetWebPushAppServerKey(string publicKey)
	{
		if (m_webPushAppServerKeyPair == null)
		{
			return null;
		}
		return m_webPushAppServerKeyPair.GetPrivateKey(publicKey);
	}

	bool ISPWnsConfigurationSettings.IsNotificationUrlAllowed(Uri notificationUrl)
	{
		if (notificationUrl == null)
		{
			throw new ArgumentNullException("notificationUrl");
		}
		if (m_notificationUrlAllowedDomains != null)
		{
			string[] notificationUrlAllowedDomains = m_notificationUrlAllowedDomains;
			foreach (string value in notificationUrlAllowedDomains)
			{
				if (notificationUrl.Host.EndsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void RecreateWebPushKeysWithSecureDBCredential()
	{
		if (m_webPushAppServerKeyPair != null)
		{
			m_webPushAppServerKeyPair.RemoveAllEncryptedStringSecrets();
			m_webPushAppServerKeyDirty = true;
			if (string.IsNullOrEmpty(WebPushAppServerPublicKey))
			{
				GenerateWebPushAppServerKey();
			}
			Update();
		}
	}

	private void SetClientSecret(SPFarm farm, string strCurrentSecret, string strNewSecret)
	{
		if (strCurrentSecret == null || !StringComparer.Ordinal.Equals(strNewSecret, strCurrentSecret))
		{
			SPEncryptedString sPEncryptedString = (SPEncryptedString)farm.GetObject(string.Empty, base.Id, typeof(SPEncryptedString));
			if (sPEncryptedString == null)
			{
				sPEncryptedString = new SPEncryptedString(string.Empty, farm.GetObject(base.Id), farmIsParent: false);
			}
			sPEncryptedString.UpdateSecureStringValue(SPSecureString.FromString(strNewSecret));
		}
	}

	private void CheckWritePerms()
	{
		SPFarm farm = base.Farm;
		if (!farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	private X509Certificate2 GetCertificate(string thumbprint, out ReadCertificateError readCertError)
	{
		readCertError = ReadCertificateError.None;
		X509Certificate2 x509Certificate = null;
		using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
		{
			try
			{
				x509Certificate = CertificateManager.GetCertificate(StoreName.My.ToString(), StoreLocation.LocalMachine, X509FindType.FindByThumbprint, thumbprint);
				if (x509Certificate == null)
				{
					readCertError = ReadCertificateError.NotFound;
				}
			}
			catch (ArgumentException)
			{
				readCertError = ReadCertificateError.MultipleCertificatesFound;
			}
			return x509Certificate;
		}
	}

	private void SetWebPushAppServerKey(CngKey ecdsaP256Key, string encodedPrivateKey)
	{
		byte[] array = ecdsaP256Key.Export(CngKeyBlobFormat.EccPublicBlob);
		byte[] array2 = new byte[array.Length + 1 - 8];
		array2[0] = 4;
		Array.Copy(array, 8, array2, 1, array.Length - 8);
		string text = null;
		text = ((!SPKillSwitch.IsActivated(UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder.")) ? SPBase64UrlEncoder.Encode(array2) : Base64UrlEncoder.Encode(array2));
		if (string.Equals(WebPushAppServerPublicKey, text, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(24932747u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "SetWebPushAppServerKey: New public key matches existing one. Skipping.");
			return;
		}
		if (m_webPushAppServerKeyPair == null)
		{
			m_webPushAppServerKeyPair = new SPLazyRolloverKeyPair(this, 24);
		}
		m_webPushAppServerKeyPair.SetKeyPair(text, encodedPrivateKey);
		m_webPushAppServerKeyDirty = true;
	}
}
