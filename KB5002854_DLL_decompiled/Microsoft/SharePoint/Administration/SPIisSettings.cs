using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Web.Configuration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIisSettings : SPAutoSerializingObject
{
	private enum MarshalIndex
	{
		ServerComment,
		Path,
		ServerBindings,
		SecureBindings,
		AllowAnonymous,
		UseIntegrated,
		DisableKerberos,
		UseBasic,
		PreferredInstanceId,
		EnableClientIntegration,
		AuthenticationMode,
		ClaimsAuthenticationMode,
		ClaimsAuthenticationUrl,
		ClaimsAuthenticationProviders,
		Count
	}

	private enum BindingIndex
	{
		Port,
		HostHeader
	}

	private bool m_bSecurityPolicyChanged;

	[Persisted]
	private AuthenticationMode m_AuthMode = AuthenticationMode.Windows;

	[Persisted]
	private string m_MembershipProvider;

	[Persisted]
	private string m_RoleManager;

	[Persisted]
	private bool m_AllowAnonymous;

	[Persisted]
	private bool m_EnableClientIntegration = true;

	[Persisted]
	private Collection<SPServerBinding> m_ServerBindings;

	[Persisted]
	private Collection<SPSecureBinding> m_SecureBindings;

	[Persisted]
	private string m_ServerComment;

	[Persisted]
	private string m_Path;

	[Persisted]
	private bool m_UseIntegratedAuthentication = true;

	[Persisted]
	private bool m_UseBasicAuthentication;

	[Persisted]
	private bool m_DisableKerberos;

	[Persisted]
	private int m_PreferredInstanceId;

	[Persisted]
	private bool m_ClaimsAuthenticationEnabled;

	[Persisted]
	private string m_ClaimsAuthenticationRedirectionUrl;

	[Persisted]
	private Collection<SPAuthenticationProvider> m_ClaimAuthenticationProviders;

	[Persisted]
	private bool m_ClientObjectModelRequiresUseRemoteAPIsPermission = true;

	[Persisted]
	private Collection<string> m_ClaimProviders;

	private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

	internal bool ClaimsAuthenticationEnabled
	{
		get
		{
			return m_ClaimsAuthenticationEnabled;
		}
		set
		{
			if (value == m_ClaimsAuthenticationEnabled)
			{
				return;
			}
			m_ClaimsAuthenticationEnabled = value;
			if (m_ClaimsAuthenticationEnabled)
			{
				SPAuthenticationProvider sPAuthenticationProvider = null;
				if (m_AuthMode == AuthenticationMode.Forms)
				{
					SPFormsAuthenticationProvider sPFormsAuthenticationProvider = new SPFormsAuthenticationProvider(m_MembershipProvider, m_RoleManager);
					sPAuthenticationProvider = sPFormsAuthenticationProvider;
				}
				else
				{
					SPWindowsAuthenticationProvider sPWindowsAuthenticationProvider = new SPWindowsAuthenticationProvider();
					sPWindowsAuthenticationProvider.AllowAnonymous = AllowAnonymous;
					sPWindowsAuthenticationProvider.UseBasicAuthentication = UseBasicAuthentication;
					sPWindowsAuthenticationProvider.DisableKerberos = DisableKerberos;
					sPWindowsAuthenticationProvider.UseWindowsIntegratedAuthentication = UseWindowsIntegratedAuthentication;
					sPAuthenticationProvider = sPWindowsAuthenticationProvider;
				}
				m_AuthMode = AuthenticationMode.Forms;
				m_MembershipProvider = "i";
				m_RoleManager = "c";
				m_ClaimAuthenticationProviders = new Collection<SPAuthenticationProvider>();
				m_ClaimProviders = new Collection<string>();
				AddClaimsAuthenticationProvider(sPAuthenticationProvider);
			}
			else
			{
				SPWindowsAuthenticationProvider sPWindowsAuthenticationProvider2 = null;
				if (UseWindowsClaimsAuthenticationProvider)
				{
					sPWindowsAuthenticationProvider2 = WindowsClaimsAuthenticationProvider;
				}
				AuthenticationMode = AuthenticationMode.Windows;
				m_MembershipProvider = null;
				m_RoleManager = null;
				m_ClaimAuthenticationProviders = null;
				m_ClaimProviders = null;
				if (sPWindowsAuthenticationProvider2 != null)
				{
					AllowAnonymous = sPWindowsAuthenticationProvider2.AllowAnonymous;
					UseBasicAuthentication = sPWindowsAuthenticationProvider2.UseBasicAuthentication;
					DisableKerberos = sPWindowsAuthenticationProvider2.DisableKerberos;
					UseWindowsIntegratedAuthentication = sPWindowsAuthenticationProvider2.UseWindowsIntegratedAuthentication;
				}
			}
		}
	}

	internal string MembershipProviderName => m_MembershipProvider;

	internal string RoleManagerName => m_RoleManager;

	internal IEnumerable<string> TrustedClaimsAuthenticationProviderNames
	{
		get
		{
			foreach (SPTrustedAuthenticationProvider provider in GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
			{
				yield return provider.LoginProviderName;
			}
		}
	}

	internal IEnumerable<SPTrustedLoginProvider> TrustedClaimsAuthenticationProviders
	{
		get
		{
			foreach (SPTrustedAuthenticationProvider provider in GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
			{
				yield return provider.LoginProvider;
			}
		}
	}

	internal bool IsAnonymousOnly
	{
		get
		{
			if (AllowAnonymous && m_ClaimsAuthenticationEnabled)
			{
				if (m_ClaimAuthenticationProviders != null)
				{
					return m_ClaimAuthenticationProviders.Count == 0;
				}
				return true;
			}
			return false;
		}
	}

	internal Dictionary<string, string> Details => m_Details.Value;

	public AuthenticationMode AuthenticationMode
	{
		get
		{
			return m_AuthMode;
		}
		set
		{
			if (UseClaimsAuthentication && AuthenticationMode.Forms != value)
			{
				throw new InvalidOperationException();
			}
			if (m_AuthMode != value)
			{
				Details["AuthenticationMode"] = Convert.ToString(value);
				m_AuthMode = value;
			}
		}
	}

	[Obsolete("Use of forms based authentication has been moved to claims authentication only.", false)]
	public string MembershipProvider
	{
		get
		{
			return m_MembershipProvider;
		}
		set
		{
			if (AuthenticationMode.Windows == AuthenticationMode)
			{
				if (value != null)
				{
					throw new ArgumentException();
				}
			}
			else
			{
				ValidateProviderName(value);
			}
			m_MembershipProvider = value;
		}
	}

	[Obsolete("Use of forms based authentication has been moved to claims authentication only.", false)]
	public string RoleManager
	{
		get
		{
			return m_RoleManager;
		}
		set
		{
			if (AuthenticationMode.Windows == AuthenticationMode)
			{
				if (value != null)
				{
					throw new ArgumentException();
				}
			}
			else if (!string.IsNullOrEmpty(value))
			{
				ValidateProviderName(value);
			}
			m_RoleManager = value;
		}
	}

	public bool AllowAnonymous
	{
		get
		{
			return m_AllowAnonymous;
		}
		set
		{
			if (m_AllowAnonymous != value)
			{
				m_bSecurityPolicyChanged = true;
				Details["AllowAnonymous"] = Convert.ToString(value);
				m_AllowAnonymous = value;
			}
		}
	}

	internal bool SecurityPolicyChanged => m_bSecurityPolicyChanged;

	public bool EnableClientIntegration
	{
		get
		{
			return m_EnableClientIntegration;
		}
		set
		{
			if (m_EnableClientIntegration != value)
			{
				Details["EnableClientIntegration"] = Convert.ToString(value);
				m_EnableClientIntegration = value;
			}
		}
	}

	public Collection<SPServerBinding> ServerBindings => m_ServerBindings;

	public Collection<SPSecureBinding> SecureBindings => m_SecureBindings;

	public bool UseWindowsIntegratedAuthentication
	{
		get
		{
			bool flag = false;
			if (UseWindowsClaimsAuthenticationProvider)
			{
				return WindowsClaimsAuthenticationProvider.UseWindowsIntegratedAuthentication;
			}
			return m_UseIntegratedAuthentication;
		}
		set
		{
			if (UseWindowsIntegratedAuthentication != value)
			{
				Details["UseWindowsIntegratedAuthentication"] = Convert.ToString(value);
				if (UseWindowsClaimsAuthenticationProvider)
				{
					WindowsClaimsAuthenticationProvider.UseWindowsIntegratedAuthentication = value;
				}
				else
				{
					m_UseIntegratedAuthentication = value;
				}
			}
		}
	}

	public bool UseBasicAuthentication
	{
		get
		{
			bool flag = false;
			if (UseWindowsClaimsAuthenticationProvider)
			{
				return WindowsClaimsAuthenticationProvider.UseBasicAuthentication;
			}
			return m_UseBasicAuthentication;
		}
		set
		{
			if (UseBasicAuthentication != value)
			{
				Details["UseBasicAuthentication"] = Convert.ToString(value);
				if (UseWindowsClaimsAuthenticationProvider)
				{
					WindowsClaimsAuthenticationProvider.UseBasicAuthentication = value;
				}
				else
				{
					m_UseBasicAuthentication = value;
				}
			}
		}
	}

	public bool DisableKerberos
	{
		get
		{
			bool flag = false;
			if (UseWindowsClaimsAuthenticationProvider)
			{
				return WindowsClaimsAuthenticationProvider.DisableKerberos;
			}
			return m_DisableKerberos;
		}
		set
		{
			if (DisableKerberos != value)
			{
				Details["DisableKerberos"] = Convert.ToString(value);
				if (UseWindowsClaimsAuthenticationProvider)
				{
					WindowsClaimsAuthenticationProvider.DisableKerberos = value;
				}
				else
				{
					m_DisableKerberos = value;
				}
			}
		}
	}

	internal SPIisVirtualDirectory.AuthorizationFlags AuthorizationFlags
	{
		get
		{
			SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
			if (UseWindowsClaimsAuthenticationProvider)
			{
				authorizationFlags |= WindowsClaimsAuthenticationProvider.AuthorizationFlags;
			}
			else if (AuthenticationMode == AuthenticationMode.Windows)
			{
				if (m_UseIntegratedAuthentication)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.NTLM;
				}
				if (m_UseBasicAuthentication)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Basic;
				}
				if (m_AllowAnonymous)
				{
					authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
				}
			}
			else
			{
				authorizationFlags = SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
			}
			if (m_ClaimsAuthenticationEnabled)
			{
				authorizationFlags |= SPIisVirtualDirectory.AuthorizationFlags.Anonymous;
			}
			return authorizationFlags;
		}
	}

	public string ServerComment => m_ServerComment;

	public DirectoryInfo Path
	{
		get
		{
			new FileIOPermission(FileIOPermissionAccess.Read, m_Path).Assert();
			try
			{
				return new DirectoryInfo(m_Path);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			m_Path = value.ToString();
		}
	}

	public int PreferredInstanceId
	{
		get
		{
			return m_PreferredInstanceId;
		}
		set
		{
			m_PreferredInstanceId = value;
		}
	}

	public bool UseClaimsAuthentication => m_ClaimsAuthenticationEnabled;

	public Uri ClaimsAuthenticationRedirectionUrl
	{
		get
		{
			Uri uri = null;
			if (string.IsNullOrEmpty(m_ClaimsAuthenticationRedirectionUrl))
			{
				return null;
			}
			return new Uri(m_ClaimsAuthenticationRedirectionUrl, UriKind.RelativeOrAbsolute);
		}
		set
		{
			if (!UseClaimsAuthentication)
			{
				throw new ArgumentException(null, "value");
			}
			if (null == value)
			{
				m_ClaimsAuthenticationRedirectionUrl = null;
			}
			else
			{
				m_ClaimsAuthenticationRedirectionUrl = value.ToString();
			}
		}
	}

	public bool UseFormsClaimsAuthenticationProvider
	{
		get
		{
			if (m_ClaimsAuthenticationEnabled)
			{
				return HasClaimsAuthenticationProvider(typeof(SPFormsAuthenticationProvider));
			}
			return false;
		}
	}

	internal bool OnlyUseFormsClaimsAuthenticationProvider => UseFormsClaimsAuthenticationProvider && m_ClaimAuthenticationProviders.Count == 1;

	public SPFormsAuthenticationProvider FormsClaimsAuthenticationProvider => (SPFormsAuthenticationProvider)GetClaimsAuthenticationProvider(typeof(SPFormsAuthenticationProvider));

	public bool UseTrustedClaimsAuthenticationProvider
	{
		get
		{
			if (m_ClaimsAuthenticationEnabled)
			{
				return HasClaimsAuthenticationProvider(typeof(SPTrustedAuthenticationProvider));
			}
			return false;
		}
	}

	internal bool OnlyUseTrustedClaimsAuthenticationProvider
	{
		get
		{
			bool result = false;
			if (m_ClaimAuthenticationProviders != null && m_ClaimsAuthenticationEnabled)
			{
				foreach (SPAuthenticationProvider claimAuthenticationProvider in m_ClaimAuthenticationProviders)
				{
					if (claimAuthenticationProvider.GetType() == typeof(SPWindowsAuthenticationProvider))
					{
						result = false;
						break;
					}
					if (claimAuthenticationProvider.GetType() == typeof(SPFormsAuthenticationProvider))
					{
						result = false;
						break;
					}
					if (claimAuthenticationProvider.GetType() == typeof(SPTrustedAuthenticationProvider))
					{
						result = true;
					}
				}
			}
			return result;
		}
	}

	internal bool UseSingleTrustedClaimsAuthenticationProvider
	{
		get
		{
			bool result = false;
			if (UseTrustedClaimsAuthenticationProvider)
			{
				int num = 0;
				result = true;
				foreach (SPTrustedAuthenticationProvider claimsAuthenticationProvider in GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
				{
					_ = claimsAuthenticationProvider;
					num++;
					if (num > 1)
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}
	}

	internal SPTrustedAuthenticationProvider SingleTrustedClaimsAuthenticationProvider
	{
		get
		{
			SPTrustedAuthenticationProvider result = null;
			int num = 0;
			foreach (SPTrustedAuthenticationProvider claimsAuthenticationProvider in GetClaimsAuthenticationProviders(typeof(SPTrustedAuthenticationProvider)))
			{
				num++;
				result = claimsAuthenticationProvider;
				if (num > 1)
				{
					result = null;
					break;
				}
			}
			return result;
		}
	}

	public bool UseWindowsClaimsAuthenticationProvider
	{
		get
		{
			if (m_ClaimsAuthenticationEnabled)
			{
				return HasClaimsAuthenticationProvider(typeof(SPWindowsAuthenticationProvider));
			}
			return false;
		}
	}

	public bool OnlyUseWindowsClaimsAuthenticationProvider => UseWindowsClaimsAuthenticationProvider && m_ClaimAuthenticationProviders.Count == 1;

	public SPWindowsAuthenticationProvider WindowsClaimsAuthenticationProvider => (SPWindowsAuthenticationProvider)GetClaimsAuthenticationProvider(typeof(SPWindowsAuthenticationProvider));

	public IEnumerable<SPAuthenticationProvider> ClaimsAuthenticationProviders => m_ClaimAuthenticationProviders;

	public IEnumerable<string> ClaimsProviders
	{
		get
		{
			return m_ClaimProviders;
		}
		set
		{
			m_ClaimProviders = new Collection<string>();
			if (value == null)
			{
				return;
			}
			foreach (string item in value)
			{
				m_ClaimProviders.Add(item);
			}
		}
	}

	public bool ClientObjectModelRequiresUseRemoteAPIsPermission
	{
		get
		{
			return m_ClientObjectModelRequiresUseRemoteAPIsPermission;
		}
		set
		{
			if (m_ClientObjectModelRequiresUseRemoteAPIsPermission != value)
			{
				Details["ClientObjectModelRequiresUseRemoteAPIsPermission"] = Convert.ToString(value);
				m_ClientObjectModelRequiresUseRemoteAPIsPermission = value;
			}
		}
	}

	internal Uri GetClaimsAuthenticationLoginRedirectionUrl(bool skipMultilogonPage)
	{
		if (!m_ClaimsAuthenticationEnabled)
		{
			throw new InvalidOperationException();
		}
		Uri uri = ClaimsAuthenticationRedirectionUrl;
		if (null == uri && m_ClaimAuthenticationProviders != null)
		{
			if (m_ClaimAuthenticationProviders.Count == 1)
			{
				uri = m_ClaimAuthenticationProviders[0].AuthenticationRedirectionUrl;
			}
			else if (!skipMultilogonPage)
			{
				uri = new Uri("/_login/default.aspx", UriKind.Relative);
			}
		}
		return uri;
	}

	public static void ValidateProviderName(string name)
	{
		if (string.IsNullOrEmpty(name) || name.Length > 50 || name.IndexOf(':') >= 0 || name.Equals("c", StringComparison.OrdinalIgnoreCase) || name.Equals("i", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException();
		}
	}

	internal void UpdateServerComment(string s)
	{
		m_ServerComment = s;
	}

	internal void CopyFrom(SPIisSettings settings)
	{
		AllowAnonymous = settings.AllowAnonymous;
		ClientObjectModelRequiresUseRemoteAPIsPermission = settings.ClientObjectModelRequiresUseRemoteAPIsPermission;
		ClaimsAuthenticationEnabled = settings.ClaimsAuthenticationEnabled;
		m_ClaimAuthenticationProviders = null;
		m_ClaimProviders = null;
		if (UseClaimsAuthentication)
		{
			m_ClaimAuthenticationProviders = new Collection<SPAuthenticationProvider>();
			foreach (SPAuthenticationProvider claimsAuthenticationProvider in settings.ClaimsAuthenticationProviders)
			{
				m_ClaimAuthenticationProviders.Add(claimsAuthenticationProvider);
			}
			m_ClaimProviders = new Collection<string>();
			foreach (string claimsProvider in settings.ClaimsProviders)
			{
				m_ClaimProviders.Add(claimsProvider);
			}
		}
		AuthenticationMode = settings.AuthenticationMode;
		if (AuthenticationMode.Windows == AuthenticationMode)
		{
			UseBasicAuthentication = settings.UseBasicAuthentication;
			UseWindowsIntegratedAuthentication = settings.UseWindowsIntegratedAuthentication;
			if (UseWindowsIntegratedAuthentication)
			{
				DisableKerberos = settings.DisableKerberos;
			}
		}
		m_MembershipProvider = settings.MembershipProviderName;
		m_RoleManager = settings.RoleManagerName;
		if (UseClaimsAuthentication)
		{
			ClaimsAuthenticationRedirectionUrl = settings.ClaimsAuthenticationRedirectionUrl;
		}
		EnableClientIntegration = settings.EnableClientIntegration;
		Details.Clear();
		foreach (string key in settings.Details.Keys)
		{
			Details[key] = settings.Details[key];
		}
	}

	public void AddClaimsAuthenticationProvider(SPAuthenticationProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		if (m_ClaimAuthenticationProviders == null)
		{
			throw new ArgumentException(null, "provider");
		}
		if (m_ClaimAuthenticationProviders.Contains(provider, provider.EqualityComparer))
		{
			throw new ArgumentException(null, "provider");
		}
		m_ClaimAuthenticationProviders.Add(provider);
	}

	public void DeleteClaimsAuthenticationProvider(SPAuthenticationProvider provider)
	{
		if (provider == null)
		{
			throw new ArgumentNullException("provider");
		}
		if (m_ClaimAuthenticationProviders == null)
		{
			throw new ArgumentException(null, "provider");
		}
		if (m_ClaimAuthenticationProviders.Count == 1)
		{
			throw new ArgumentException(null, "provider");
		}
		m_ClaimAuthenticationProviders.Remove(provider);
	}

	public Uri GetClaimsAuthenticationLoginRedirectionUrl()
	{
		return GetClaimsAuthenticationLoginRedirectionUrl(skipMultilogonPage: false);
	}

	public SPIisSettings()
	{
	}

	public SPIisSettings(string serverComment, bool allowAnonymous, bool disableKerberos, SPServerBinding serverBinding, SPSecureBinding secureBinding, DirectoryInfo path)
	{
		if (serverComment == null)
		{
			throw new ArgumentNullException("serverComment");
		}
		m_AllowAnonymous = allowAnonymous;
		m_DisableKerberos = disableKerberos;
		m_ServerBindings = new Collection<SPServerBinding>();
		if (serverBinding != null)
		{
			m_ServerBindings.Add(serverBinding);
		}
		m_SecureBindings = new Collection<SPSecureBinding>();
		if (secureBinding != null)
		{
			m_SecureBindings.Add(secureBinding);
		}
		m_ServerComment = serverComment;
		if (path == null)
		{
			m_Path = SPAdministrationServiceUtilities.VdirPath;
			if (serverBinding != null)
			{
				m_Path = m_Path + serverBinding.HostHeader + serverBinding.Port;
			}
			else if (secureBinding != null)
			{
				m_Path = m_Path + secureBinding.HostHeader + secureBinding.Port;
			}
			if (Directory.Exists(m_Path))
			{
				if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					ULS.SendTraceTag(4318926u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPIisSettings: In IIS Blast mode, using existing directory '{0}'.", m_Path);
					return;
				}
				string text = m_Path + ".backup." + Guid.NewGuid();
				ULS.SendTraceTag(4318927u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPIisSettings: Directory '{0}' exists, renaming to '{1}' and will use directory '{0}'.", m_Path, text);
				Directory.Move(m_Path, text);
			}
		}
		else
		{
			m_Path = path.FullName;
		}
	}

	public static SPIisSettings CreateFromExistingWebSite(string serverComment)
	{
		if (!SPIisWebSite.LookupByServerComment(serverComment, out var instanceId))
		{
			throw new ArgumentException(SPResource.GetString("IisWebSiteDoesNotExist", serverComment));
		}
		using SPIisWebSite site = new SPIisWebSite(instanceId);
		return CreateFromExistingWebSite(site);
	}

	internal static SPIisSettings CreateFromExistingWebSite(SPIisWebSite site)
	{
		SPIisSettings sPIisSettings = null;
		using SPIisVirtualDirectory sPIisVirtualDirectory = site.RootVirtualDirectory;
		sPIisSettings = new SPIisSettings(site.ServerComment, allowAnonymous: false, disableKerberos: false, null, null, sPIisVirtualDirectory.Path);
		sPIisSettings.PreferredInstanceId = site.InstanceId;
		string[] serverBindings = site.ServerBindings;
		foreach (string binding in serverBindings)
		{
			sPIisSettings.ServerBindings.Add(new SPServerBinding(binding));
		}
		string[] secureBindings = site.SecureBindings;
		foreach (string binding2 in secureBindings)
		{
			sPIisSettings.SecureBindings.Add(new SPSecureBinding(binding2));
		}
		if ((sPIisVirtualDirectory.AuthorizationProtocols & SPIisVirtualDirectory.AuthorizationFlags.NTLM) != 0 || sPIisVirtualDirectory.AuthorizationProtocols == (SPIisVirtualDirectory.AuthorizationFlags)0)
		{
			sPIisSettings.UseWindowsIntegratedAuthentication = true;
		}
		else
		{
			sPIisSettings.UseWindowsIntegratedAuthentication = false;
		}
		if ((sPIisVirtualDirectory.AuthorizationProtocols & SPIisVirtualDirectory.AuthorizationFlags.Basic) != 0)
		{
			sPIisSettings.UseBasicAuthentication = true;
		}
		else
		{
			sPIisSettings.UseBasicAuthentication = false;
		}
		if ((sPIisVirtualDirectory.AuthorizationProtocols & SPIisVirtualDirectory.AuthorizationFlags.Anonymous) != 0)
		{
			sPIisSettings.AllowAnonymous = true;
		}
		else
		{
			sPIisSettings.AllowAnonymous = false;
		}
		string authenticationProviders = sPIisVirtualDirectory.AuthenticationProviders;
		if (authenticationProviders.Equals("NTLM", StringComparison.InvariantCultureIgnoreCase))
		{
			sPIisSettings.m_DisableKerberos = true;
		}
		return sPIisSettings;
	}

	internal SPAuthenticationProvider GetClaimsAuthenticationProvider(Type type)
	{
		SPAuthenticationProvider result = null;
		if (m_ClaimAuthenticationProviders != null)
		{
			foreach (SPAuthenticationProvider claimAuthenticationProvider in m_ClaimAuthenticationProviders)
			{
				if (claimAuthenticationProvider.GetType() == type)
				{
					result = claimAuthenticationProvider;
					break;
				}
			}
		}
		return result;
	}

	internal SPAuthenticationProvider GetClaimsAuthenticationProvider(string name)
	{
		SPAuthenticationProvider result = null;
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (m_ClaimAuthenticationProviders == null)
		{
			throw new ArgumentException(null, "name");
		}
		foreach (SPAuthenticationProvider claimAuthenticationProvider in m_ClaimAuthenticationProviders)
		{
			if (string.Equals(name, claimAuthenticationProvider.Name, StringComparison.OrdinalIgnoreCase))
			{
				result = claimAuthenticationProvider;
				break;
			}
		}
		return result;
	}

	internal IEnumerable<SPAuthenticationProvider> GetClaimsAuthenticationProviders(Type type)
	{
		if (null == type)
		{
			throw new ArgumentNullException("type");
		}
		if (m_ClaimAuthenticationProviders == null)
		{
			yield break;
		}
		foreach (SPAuthenticationProvider provider in m_ClaimAuthenticationProviders)
		{
			if (provider.GetType() == type)
			{
				yield return provider;
			}
		}
	}

	internal SPTrustedAuthenticationProvider GetTrustedAuthenticationProvider(string trustedLoginProviderName)
	{
		SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider = null;
		if (trustedLoginProviderName == null)
		{
			throw new ArgumentNullException("trustedLoginProviderName");
		}
		if (m_ClaimAuthenticationProviders != null)
		{
			foreach (SPAuthenticationProvider claimAuthenticationProvider in m_ClaimAuthenticationProviders)
			{
				sPTrustedAuthenticationProvider = claimAuthenticationProvider as SPTrustedAuthenticationProvider;
				if (sPTrustedAuthenticationProvider == null || !string.Equals(trustedLoginProviderName, sPTrustedAuthenticationProvider.LoginProviderName, StringComparison.OrdinalIgnoreCase))
				{
					sPTrustedAuthenticationProvider = null;
					continue;
				}
				break;
			}
		}
		return sPTrustedAuthenticationProvider;
	}

	public void ReplaceClaimsAuthenticationProviders(IEnumerable<SPAuthenticationProvider> providers)
	{
		if (providers == null)
		{
			throw new ArgumentNullException("providers");
		}
		if (providers.Count() == 0 && !AllowAnonymous)
		{
			throw new ArgumentException(null, "providers");
		}
		Collection<SPAuthenticationProvider> claimAuthenticationProviders = m_ClaimAuthenticationProviders;
		try
		{
			m_ClaimAuthenticationProviders = new Collection<SPAuthenticationProvider>();
			foreach (SPAuthenticationProvider provider in providers)
			{
				AddClaimsAuthenticationProvider(provider);
			}
		}
		catch
		{
			m_ClaimAuthenticationProviders = claimAuthenticationProviders;
			throw;
		}
	}

	internal bool IsClaimProviderConfigured(string claimProviderName)
	{
		if (string.IsNullOrEmpty(claimProviderName))
		{
			return false;
		}
		if (ClaimsAuthenticationProviders != null)
		{
			SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider = null;
			foreach (SPAuthenticationProvider claimsAuthenticationProvider in ClaimsAuthenticationProviders)
			{
				if (claimsAuthenticationProvider.ClaimProviderName == null)
				{
					if (claimsAuthenticationProvider is SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider2 && string.Equals(claimProviderName, sPTrustedAuthenticationProvider2.LoginProvider.ClaimProvider.Name, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				else if (string.Equals(claimProviderName, claimsAuthenticationProvider.ClaimProviderName, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		if (ClaimsProviders != null)
		{
			foreach (string claimsProvider in ClaimsProviders)
			{
				if (string.Equals(claimProviderName, claimsProvider, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool HasClaimsAuthenticationProvider(Type type)
	{
		bool result = false;
		if (m_ClaimAuthenticationProviders != null)
		{
			foreach (SPAuthenticationProvider claimAuthenticationProvider in m_ClaimAuthenticationProviders)
			{
				if (claimAuthenticationProvider.GetType() == type)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal object MarshalForAdminService()
	{
		object[] array = new object[14]
		{
			ServerComment,
			Path.ToString(),
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		object[] array2 = new object[ServerBindings.Count];
		for (int i = 0; i < ServerBindings.Count; i++)
		{
			array2[i] = new object[2]
			{
				ServerBindings[i].Port,
				ServerBindings[i].HostHeader
			};
		}
		array[2] = array2;
		object[] array3 = new object[SecureBindings.Count];
		for (int j = 0; j < SecureBindings.Count; j++)
		{
			array3[j] = new object[2]
			{
				SecureBindings[j].Port,
				SecureBindings[j].HostHeader
			};
		}
		array[3] = array3;
		array[4] = AllowAnonymous;
		array[5] = UseWindowsIntegratedAuthentication;
		array[6] = DisableKerberos;
		array[7] = UseBasicAuthentication;
		array[8] = PreferredInstanceId;
		array[9] = EnableClientIntegration;
		array[10] = AuthenticationMode;
		array[11] = UseClaimsAuthentication;
		array[12] = ClaimsAuthenticationRedirectionUrl;
		object[] array4 = null;
		if (m_ClaimAuthenticationProviders != null)
		{
			array4 = new object[m_ClaimAuthenticationProviders.Count];
			for (int k = 0; k < m_ClaimAuthenticationProviders.Count; k++)
			{
				array4[k] = m_ClaimAuthenticationProviders[k].MarshalForAdminService;
			}
		}
		array[13] = array4;
		return array;
	}
}
