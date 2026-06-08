using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using System.Xml;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Metabase;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Web.Administration;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal static class SPProvisioningAssistant
{
	[Serializable]
	internal enum SPGroupsEnum
	{
		WSS_WPG,
		WSS_ADMIN_WPG,
		IIS_WPG,
		WSS_RESTRICTED_WPG,
		PerformanceMonitorUsers,
		Administrators
	}

	[Serializable]
	internal enum OverwriteSetting
	{
		Always,
		IfOlder,
		Never,
		FileHash
	}

	internal class VirtualDirectorySettings
	{
		public const string ROOT_URL_PATH = "/";

		private string m_applicationPath = "/";

		private string m_virtualDirectoryPath = "/";

		private bool m_allowAnonymousAccess;

		private bool m_inheritParentAuth = true;

		public string ApplicationPath
		{
			get
			{
				return m_applicationPath;
			}
			set
			{
				m_applicationPath = value;
			}
		}

		public string VirtualDirectoryPath
		{
			get
			{
				return m_virtualDirectoryPath;
			}
			set
			{
				m_virtualDirectoryPath = value;
			}
		}

		public string ApplicationPoolName { get; set; }

		public AccessFlags AccessFlags { get; set; }

		public string Url { get; set; }

		public bool AllowAnonymousAccess
		{
			get
			{
				return m_allowAnonymousAccess;
			}
			set
			{
				m_allowAnonymousAccess = value;
			}
		}

		public bool InheritParentAuthorizationFlags
		{
			get
			{
				return m_inheritParentAuth;
			}
			set
			{
				m_inheritParentAuth = value;
			}
		}

		public string SetupPath { get; set; }

		public string SiteRelativePhysicalPath { get; set; }

		public string RequestPath
		{
			get
			{
				string text = string.Empty;
				if (ApplicationPath != "/")
				{
					text += ApplicationPath;
				}
				if (VirtualDirectoryPath != "/")
				{
					text += VirtualDirectoryPath;
				}
				return text + "/";
			}
		}

		public string GetPhysicalPath(string sitePhysicalPath)
		{
			if (SetupPath != null)
			{
				return SPAdministrationServiceUtilities.GetRootSetupPath(SetupPath);
			}
			if (SiteRelativePhysicalPath == null)
			{
				throw new InvalidOperationException();
			}
			return sitePhysicalPath + "\\" + SiteRelativePhysicalPath;
		}

		public string GetLocation(string serverComment)
		{
			string text = serverComment;
			if (ApplicationPath != "/")
			{
				text += ApplicationPath;
			}
			if (VirtualDirectoryPath != "/")
			{
				text += VirtualDirectoryPath;
			}
			return text;
		}
	}

	[SuppressUnmanagedCodeSecurity]
	private class UnsafeNativeMethods
	{
		[DllImport("CRYPT32", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr CertOpenStore(int storeProvider, int encodingType, int hcryptProv, int flags, string pvPara);

		[DllImport("CRYPT32", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool CertCloseStore(IntPtr storeProvider, int flags);
	}

	private class NativeMethods
	{
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref int peUse);

		[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
		internal static extern bool ConvertStringSidToSid(string stringSid, out IntPtr sid);
	}

	internal const string VERSION_14_STRING = "14";

	internal const string VERSION_FILESYSTEM_STRING = "16";

	internal const string VERSION_COMPAT_STRING = "15";

	private const string USER_BIN_SVC_URL = "_vti_bin";

	internal const string USER_BIN_STS_SVC_URL = "_vti_bin/sts";

	private const string USER_LAYOUTS_URL = "_layouts";

	private const string USER_LAYOUTS_COMPAT_URL = "_layouts/15";

	private const string USER_PVT_SVC_URL = "_vti_pvt";

	private const string USER_IMAGES_URL = "_layouts/images";

	private const string USER_VERSION_IMAGES_COMPAT_URL = "_layouts/15/images";

	private const string USER_INC_URL = "_layouts/inc";

	private const string USER_VERSION_COMPAT_INC_URL = "_layouts/15/inc";

	private const string USER_STYLES_URL = "_layouts/styles";

	private const string USER_COMPAT_STYLES_URL = "_layouts/15/styles";

	private const string USER_COMPAT_FONTS_URL = "_layouts/15/fonts";

	private const string USER_CLIENTBIN_URL = "_layouts/ClientBin";

	private const string USER_COMPAT_CLIENTBIN_URL = "_layouts/15/ClientBin";

	private const string USER_WPRESOURCES_URL = "_wpresources";

	private const string USER_CONTROLTEMPLATES_URL = "_controltemplates";

	private const string USER_BIN_SVC_FILESYSTEM_PATH = "16\\isapi";

	private const string USER_BIN_STS_SVC_FILESYSTEM_PATH = "16\\isapi\\sts";

	private const string USER_WPRESOURCES_PATH = "wpresources";

	private const string USER_LAYOUTS_FILESYSTEM_PATH = "16\\template\\layouts";

	private const string USER_LAYOUTS_14_PATH = "14\\template\\layouts";

	private const string USER_INC_FILESYSTEM_PATH = "16\\template\\layouts\\inc";

	private const string USER_INC_14_PATH = "14\\template\\layouts\\inc";

	private const string USER_CLIENTBIN_FILESYSTEM_PATH = "16\\template\\layouts\\clientbin";

	private const string USER_CLIENTBIN_14_PATH = "14\\template\\layouts\\clientbin";

	private const string USER_IMAGES_FILESYSTEM_PATH = "16\\template\\images";

	private const string USER_IMAGES_14_PATH = "14\\template\\images";

	private const string USER_CONTROLTEMPLATES_FILESYSTEM_PATH = "16\\template\\controltemplates";

	private const string USER_CONTROLTEMPLATES_14_PATH = "14\\template\\controltemplates";

	internal const string USER_BIN_STS_SVC_ENDPOINT_FILE = "spsecuritytokenservice.svc";

	internal const string USER_BIN_STS_SVC_ENDPOINT_URL = "_vti_bin/sts/spsecuritytokenservice.svc";

	private const string GLOBALASAX_CONTENT = "<%@ Assembly Name=\"Microsoft.SharePoint\"%><%@ Application Language=\"C#\" Inherits=\"Microsoft.SharePoint.ApplicationRuntime.SPHttpApplication\" %>";

	internal const string SECURITY_TOKEN_SERVICE_APPLICATION_POOL_NAME = "SecurityTokenServiceApplicationPool";

	internal const string SECURITY_TOKEN_SERVICE_APPLICATION_POOL_SID = "IIS APPPOOL\\SecurityTokenServiceApplicationPool";

	private const string REGISTRY_PATH_TCP = "SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters";

	private const string REGISTRY_PATH_BACKUPTCP = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions16.0\\WSS";

	private const string REGISTRY_KEY_MAXUSERPORT = "MaxUserPort";

	private const string REGISTRY_KEY_TIMEDWAITDELAY = "TCPTimedWaitDelay";

	private const string SERVICE_IISADMIN = "iisadmin";

	internal const string USER_IDFXPASSIVEAUTH_URL = "_login";

	internal const string USER_IDFXPASSIVEAUTH_FORMS_URL = "_forms";

	internal const string USER_IDFXPASSIVEAUTH_WINDOWS_URL = "_windows";

	internal const string USER_IDFXPASSIVEAUTH_TRUSTEDPROVIDER_URL = "_trust";

	private const string USER_IDFXPASSIVEAUTH_PATH = "16\\template\\identitymodel\\login";

	private const string USER_IDFXPASSIVEAUTH_FORMS_PATH = "_forms";

	private const string USER_IDFXPASSIVEAUTH_WINDOWS_PATH = "16\\template\\identitymodel\\windows";

	private const string USER_IDFXPASSIVEAUTH_TRUSTEDPROVIDER_PATH = "_trust";

	private const string ADMIN_SOAP_URL = "_vti_adm";

	private const string ADMIN_SETTINGS_URL = "_admin";

	private const string WILDCARD_EXTENSION = "*,";

	private const string V_ALLOW_EXTENSION = "1";

	private const string V_DENY_EXTENSION = "0";

	private const string V_ALLOW_UI_TO_DELETE = "1";

	private const string V_DENY_UI_TO_DELETE = "0";

	private const string V_STS_GROUP_ID_V4 = "Microsoft SharePoint Foundation 2010";

	private const string V_ADMINUI_WEB_SVC_EXT_DESCRIPTION_V4 = "Microsoft SharePoint Foundation 2010";

	private const string AUTHOR_EXT_PATH = "16\\isapi\\_vti_aut\\author.dll";

	private const string ADMIN_EXT_PATH = "16\\isapi\\_vti_adm\\admin.dll";

	private const string SHTML_EXT_PATH = "16\\isapi\\shtml.dll";

	private const string OWSSVR_EXT_PATH = "16\\isapi\\owssvr.dll";

	internal const int CERT_STORE_PROV_SYSTEM = 10;

	internal const int CERT_SYSTEM_STORE_LOCAL_MACHINE = 131072;

	private const string SharePointOU = "OU=SharePoint";

	private const string SharePointO = "O=Microsoft";

	internal static readonly string WEB_CONFIG_FILESYSTEM_PATH = "16\\config";

	internal static string[] s_AnonymousLayoutsRequests = new string[3] { "/_layouts/scriptresx.ashx", "/_layouts/15/scriptresx.ashx", "/_layouts/15/preauth.ashx" };

	internal static string[] s_AnonymousRootRequests = new string[3] { "/favicon.ico", "/webresource.axd", "/scriptresource.axd" };

	internal static string[] s_AnonymousVtiBinRequests = new string[2] { "/_vti_bin/sharedaccess.asmx", "/_vti_bin/publiccdn.ashx" };

	private static string[] s_NonAnonymousAuthSections = new string[5] { "basicAuthentication", "clientCertificateMappingAuthentication", "digestAuthentication", "iisClientCertificateMappingAuthentication", "windowsAuthentication" };

	private static string[][] MIME_MAP_ADDITIONS = new string[42][]
	{
		new string[2] { ".xlsb", "application/vnd.ms-excel.sheet.binary.macroEnabled.12" },
		new string[2] { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
		new string[2] { ".xlsm", "application/vnd.ms-excel.sheet.macroEnabled.12" },
		new string[2] { ".xlam", "application/vnd.ms-excel.addin.macroEnabled.12" },
		new string[2] { ".xltx", "application/vnd.openxmlformats-officedocument.spreadsheetml.template" },
		new string[2] { ".xltm", "application/vnd.ms-excel.template.macroEnabled.12" },
		new string[2] { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
		new string[2] { ".dotx", "application/vnd.openxmlformats-officedocument.wordprocessingml.template" },
		new string[2] { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" },
		new string[2] { ".potx", "application/vnd.openxmlformats-officedocument.presentationml.template" },
		new string[2] { ".pptm", "application/vnd.ms-powerpoint.presentation.macroEnabled.12" },
		new string[2] { ".ppsx", "application/vnd.openxmlformats-officedocument.presentationml.slideshow" },
		new string[2] { ".ppsm", "application/vnd.ms-powerpoint.slideshow.macroEnabled.12" },
		new string[2] { ".ppam", "application/vnd.ms-powerpoint.addin.macroEnabled.12" },
		new string[2] { ".xps", "application/vnd.ms-xpsdocument" },
		new string[2] { ".odc", "text/x-ms-odc" },
		new string[2] { ".odp", "application/vnd.oasis.opendocument.presentation" },
		new string[2] { ".ods", "application/vnd.oasis.opendocument.spreadsheet" },
		new string[2] { ".odt", "application/vnd.oasis.opendocument.text" },
		new string[2] { ".vdw", "application/vnd.visio.webdrawing" },
		new string[2] { ".vsdx", "application/vnd.ms-visio.drawing" },
		new string[2] { ".vsdm", "application/vnd.ms-visio.drawing.macroEnabled" },
		new string[2] { ".vssx", "application/vnd.ms-visio.stencil" },
		new string[2] { ".vssm", "application/vnd.ms-visio.stencil.macroEnabled" },
		new string[2] { ".vstx", "application/vnd.ms-visio.template" },
		new string[2] { ".vstm", "application/vnd.ms-visio.template.macroEnabled" },
		new string[2] { ".accdt", "application/msaccess.template" },
		new string[2] { ".mp4", "video/mp4" },
		new string[2] { ".oga", "audio/ogg" },
		new string[2] { ".ogg", "application/ogg" },
		new string[2] { ".ogv", "video/ogg" },
		new string[2] { ".webm", "video/webm" },
		new string[2] { ".cachemanifest", "text/cache-manifest" },
		new string[2] { ".eot", "application/vnd.ms-fontobject" },
		new string[2] { ".woff", "application/font-woff" },
		new string[2] { ".msg", "application/vnd.ms-outlook" },
		new string[2] { ".eml", "application/eml" },
		new string[2] { ".themedcss", "text/css" },
		new string[2] { ".themedbmp", "image/bmp" },
		new string[2] { ".themedjpg", "image/jpeg" },
		new string[2] { ".themedpng", "image/png" },
		new string[2] { ".themedgif", "image/gif" }
	};

	private static readonly VirtualDirectorySettings s_LayoutsImagesDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/images",
		Url = "_layouts/images",
		SetupPath = "14\\template\\images",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsCurrentVersionImagesDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/15/images",
		Url = "_layouts/15/images",
		SetupPath = "16\\template\\images",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsIncDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/inc",
		Url = "_layouts/inc",
		SetupPath = "14\\template\\layouts\\inc",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsCurrentVersionIncDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/15/inc",
		Url = "_layouts/15/inc",
		SetupPath = "16\\template\\layouts\\inc",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsStylesDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/styles",
		Url = "_layouts/styles",
		SetupPath = "14\\template\\layouts\\styles",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsCurrentVersionStylesDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/15/styles",
		Url = "_layouts/15/styles",
		SetupPath = "16\\template\\layouts\\styles",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsClientBinDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/ClientBin",
		Url = "_layouts/ClientBin",
		SetupPath = "14\\template\\layouts\\clientbin",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsCurrentVersionClientBinDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/15/ClientBin",
		Url = "_layouts/15/ClientBin",
		SetupPath = "16\\template\\layouts\\clientbin",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	private static readonly VirtualDirectorySettings s_LayoutsCurrentVersionFontsDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_layouts/15/fonts",
		Url = "_layouts/15/fonts",
		SetupPath = "16\\template\\layouts\\fonts",
		AccessFlags = AccessFlags.MD_ACCESS_READ,
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	internal static readonly VirtualDirectorySettings[] s_AnonymousLayoutsDirectorySettings = new VirtualDirectorySettings[9] { s_LayoutsImagesDirectorySettings, s_LayoutsIncDirectorySettings, s_LayoutsStylesDirectorySettings, s_LayoutsCurrentVersionImagesDirectorySettings, s_LayoutsCurrentVersionIncDirectorySettings, s_LayoutsCurrentVersionStylesDirectorySettings, s_LayoutsClientBinDirectorySettings, s_LayoutsCurrentVersionClientBinDirectorySettings, s_LayoutsCurrentVersionFontsDirectorySettings };

	private static readonly VirtualDirectorySettings s_VtiBinAnonsvcDirectorySettings = new VirtualDirectorySettings
	{
		VirtualDirectoryPath = "/_vti_bin/anonsvc",
		Url = "_vti_bin/anonsvc",
		SetupPath = "16\\isapi\\anonsvc",
		AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT),
		AllowAnonymousAccess = true,
		InheritParentAuthorizationFlags = false
	};

	internal static readonly VirtualDirectorySettings[] s_AnonymousVtiBinDirectorySettings = new VirtualDirectorySettings[1] { s_VtiBinAnonsvcDirectorySettings };

	private static readonly VirtualDirectorySettings[] s_VirtualDirectoriesClaimsAuth = new VirtualDirectorySettings[1]
	{
		new VirtualDirectorySettings
		{
			ApplicationPath = "/_vti_bin/sts",
			ApplicationPoolName = "SecurityTokenServiceApplicationPool",
			Url = "_vti_bin/sts",
			SetupPath = "16\\isapi\\sts",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT),
			AllowAnonymousAccess = true,
			InheritParentAuthorizationFlags = false
		}
	};

	private static readonly VirtualDirectorySettings[] s_VirtualDirectories = new VirtualDirectorySettings[9]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_vti_bin",
			Url = "_vti_bin",
			SetupPath = "16\\isapi",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		},
		s_VtiBinAnonsvcDirectorySettings,
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts",
			Url = "_layouts",
			SetupPath = "14\\template\\layouts",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		},
		s_LayoutsImagesDirectorySettings,
		s_LayoutsIncDirectorySettings,
		s_LayoutsStylesDirectorySettings,
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_wpresources",
			Url = "_wpresources",
			SetupPath = "wpresources",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		},
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_controltemplates",
			Url = "_controltemplates",
			SetupPath = "14\\template\\controltemplates",
			AccessFlags = AccessFlags.MD_ACCESS_READ
		},
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/ClientBin",
			Url = "_layouts/ClientBin",
			SetupPath = "16\\template\\layouts\\clientbin",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_SCRIPT)
		}
	};

	private static readonly VirtualDirectorySettings[] s_VirtualDirectoriesCurrentVersion = new VirtualDirectorySettings[5]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_layouts/15",
			Url = "_layouts/15",
			SetupPath = "16\\template\\layouts",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		},
		s_LayoutsCurrentVersionImagesDirectorySettings,
		s_LayoutsCurrentVersionIncDirectorySettings,
		s_LayoutsCurrentVersionStylesDirectorySettings,
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_controltemplates/15",
			Url = "_controltemplates/15",
			SetupPath = "16\\template\\controltemplates",
			AccessFlags = AccessFlags.MD_ACCESS_READ
		}
	};

	private static readonly VirtualDirectorySettings[] s_ClaimsAuthVirtualDirectories = new VirtualDirectorySettings[1]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_login",
			Url = "_login",
			SetupPath = "16\\template\\identitymodel\\login",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT),
			AllowAnonymousAccess = true
		}
	};

	private static readonly VirtualDirectorySettings[] s_ClaimsAuthWindowsVirtualDirectories = new VirtualDirectorySettings[1]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_windows",
			Url = "_windows",
			SetupPath = "16\\template\\identitymodel\\windows",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		}
	};

	private static readonly VirtualDirectorySettings[] s_ClaimsAuthFormsVirtualDirectories = new VirtualDirectorySettings[1]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_forms",
			Url = "_forms",
			SiteRelativePhysicalPath = "_forms",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT),
			AllowAnonymousAccess = true
		}
	};

	private static readonly VirtualDirectorySettings[] s_ClaimsAuthTrustedProviderVirtualDirectories = new VirtualDirectorySettings[1]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_trust",
			Url = "_trust",
			SiteRelativePhysicalPath = "_trust",
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT),
			AllowAnonymousAccess = true
		}
	};

	private static readonly string ADMIN_SOAP_PATH = "16\\admisapi";

	private static readonly string ADMIN_SETTINGS_PATH = "16\\template\\admin";

	private static readonly VirtualDirectorySettings[] s_AdminVirtualDirectories = new VirtualDirectorySettings[2]
	{
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_vti_adm",
			Url = "_vti_adm",
			SetupPath = ADMIN_SOAP_PATH,
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		},
		new VirtualDirectorySettings
		{
			VirtualDirectoryPath = "/_admin",
			Url = "_admin",
			SetupPath = ADMIN_SETTINGS_PATH,
			AccessFlags = (AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT)
		}
	};

	internal static readonly string CurrentBinaryVersion = GetBinaryVersion(GetBuildVersion()).ToString();

	internal static readonly string CurrentBuildVersion = GetBuildVersion().ToString();

	private static readonly string[] s_WebServersExtensionPaths = new string[4] { "16\\isapi\\_vti_aut\\author.dll", "16\\isapi\\_vti_adm\\admin.dll", "16\\isapi\\shtml.dll", "16\\isapi\\owssvr.dll" };

	private static NTAccount UserProcessGroup => new NTAccount(SPConstants.WorkerProcessGroupName);

	private static NTAccount AdminProcessGroup => new NTAccount(SPConstants.AdminWorkerProcessGroupName);

	internal static NTAccount FarmAdminGroup => new NTAccount(SPConstants.FarmAdminGroupName);

	internal static Version GetBuildVersion()
	{
		return new Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);
	}

	internal static Version GetBinaryVersion(Version buildVersion)
	{
		return new Version(buildVersion.Major, 0, 0, buildVersion.Build);
	}

	public static void ProvisionApplicationPool(string applicationPoolId, int identityType, string username, SecureString secStrPassword)
	{
		ULS.SendTraceTag(959865716u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionApplicationPool({0},{1},{2},****)", new object[3] { applicationPoolId, identityType, username }));
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			if (SPUserUtility.VirtualAccountEnabled && identityType == 4)
			{
				ULS.SendTraceTag(25486594u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring IIS application pool '{0}' is created with identity type '{1}' before configuring it.", applicationPoolId, identityType);
				using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolId);
				sPIisApplicationPool.Provision();
				sPIisApplicationPool.CurrentIdentityType = (IdentityType)identityType;
				sPIisApplicationPool.Update();
			}
			AddGroupMember(username, SPGroupsEnum.IIS_WPG);
			if (identityType == 3 || identityType == 4)
			{
				AddGroupMember(username, SPGroupsEnum.PerformanceMonitorUsers);
			}
			ULS.SendTraceTag(959865717u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Adding the application pool, {0}, to the metabase.", applicationPoolId);
			using (SPIisApplicationPool sPIisApplicationPool2 = new SPIisApplicationPool(applicationPoolId))
			{
				sPIisApplicationPool2.Provision();
				ULS.SendTraceTag(959865718u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting application pool defaults in the metabase.", applicationPoolId);
				sPIisApplicationPool2.CurrentIdentityType = (IdentityType)identityType;
				if (identityType == 3)
				{
					sPIisApplicationPool2.Username = username;
					sPIisApplicationPool2.Password = secStrPassword;
				}
				if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					sPIisApplicationPool2.IdleTimeout = new TimeSpan(0L);
					sPIisApplicationPool2.PeriodicRestartTime = 0u;
					sPIisApplicationPool2.LogEventOnRecycle = true;
					sPIisApplicationPool2.RapidFailProtectionMaxCrashes = 10;
					sPIisApplicationPool2.ManagedRuntimeVersion = "v4.0";
					Random random = new Random();
					int num = random.Next(1, 3);
					int num2 = random.Next(0, 59);
					sPIisApplicationPool2.PeriodicRestartSchedule = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
					{
						num.ToString("00", CultureInfo.InvariantCulture),
						num2.ToString("00", CultureInfo.InvariantCulture)
					});
					ULS.SendTraceTag(959865720u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to set the managed pipeline mode for the application pool.", applicationPoolId);
					sPIisApplicationPool2.ManagedPipelineMode = PipelineMode.Integrated;
				}
				else
				{
					ULS.SendTraceTag(5645655u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping configuration of application pool {0} except for identity.", applicationPoolId);
				}
				ULS.SendTraceTag(959865719u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Committing application property changes.", applicationPoolId);
				sPIisApplicationPool2.Update();
				ULS.SendTraceTag(959865721u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The managed pipeline mode was set successfully.", applicationPoolId);
			}
			SPIisApplicationPool.EnableLoadUserProfile(applicationPoolId);
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				ULS.SendTraceTag(1668166263u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding the application pool ({0}) from the SharePoint global module precondition list.", applicationPoolId);
				SPApplicationHostConfiguration.EnsureGlobalModuleAppPool(applicationPoolId);
			}
			else
			{
				ULS.SendTraceTag(5645656u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping global module configuration for application pool {0}.", applicationPoolId);
			}
		}
		ULS.SendTraceTag(959865904u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.ProvisionApplicationPool");
	}

	private static bool ApplicationPoolIsInUse(string applicationPoolId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		try
		{
			ServerManager val = new ServerManager();
			try
			{
				foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)val.Sites)
				{
					foreach (Application item2 in (ConfigurationElementCollectionBase<Application>)(object)item.Applications)
					{
						if (item2.ApplicationPoolName.Equals(applicationPoolId, StringComparison.InvariantCultureIgnoreCase))
						{
							return true;
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959865905u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error occured while attempting to determine if the application pool {0} is in use.  Delete the application pool manually if it is unused. {1}", applicationPoolId, ex.ToString());
		}
		return false;
	}

	public static void UnprovisionApplicationPool(string applicationPoolId)
	{
		ULS.SendTraceTag(959865906u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionApplicationPool({0})", new object[1] { applicationPoolId }));
		if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			ULS.SendTraceTag(5325580u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping removal of application pool {0}.", applicationPoolId);
		}
		else
		{
			using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
			{
				if (ApplicationPoolIsInUse(applicationPoolId))
				{
					ULS.SendTraceTag(959865907u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The application pool, {0}, is in use and cannot be deleted.", applicationPoolId);
				}
				else
				{
					ULS.SendTraceTag(1668166264u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing the application pool ({0}) from the SharePoint global module precondition list.", applicationPoolId);
					SPApplicationHostConfiguration.RemoveGlobalModuleAppPool(applicationPoolId);
					try
					{
						using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolId);
						sPIisApplicationPool.Unprovision();
					}
					catch (COMException)
					{
					}
				}
			}
		}
		ULS.SendTraceTag(959865908u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.UnprovisionApplicationPool");
	}

	public static void EnableIisIntegratedMode(string applicationPoolId)
	{
		ULS.SendTraceTag(963472230u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.EnableIisIntegratedMode({0})", new object[1] { applicationPoolId }));
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolId);
			sPIisApplicationPool.ManagedPipelineMode = PipelineMode.Integrated;
			sPIisApplicationPool.Update();
		}
		ULS.SendTraceTag(963472231u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.EnableIisIntegratedMode");
	}

	public static void SetManagedRuntimeVersion(string applicationPoolId)
	{
		ULS.SendTraceTag(1802057333u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.SetManagedRuntimeVersion({0})", new object[1] { applicationPoolId }));
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolId);
			sPIisApplicationPool.ManagedRuntimeVersion = "v4.0";
			sPIisApplicationPool.Update();
		}
		ULS.SendTraceTag(1802057334u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.SetManagedRuntimeVersion");
	}

	public static void AddCertificateToStore(int certSystemStoreType, string storeName, SecureString certData, SecureString certPassword)
	{
		AddCertificateToStore(certSystemStoreType, storeName, certData, certPassword, null);
	}

	public static void AddCertificateToStore(int certSystemStoreType, string storeName, SecureString certData, SecureString certPassword, CryptoKeySecurity certKeySecurity)
	{
		X509Store x509Store = null;
		bool flag = false;
		IntPtr intPtr = IntPtr.Zero;
		X509KeyStorageFlags x509KeyStorageFlags = X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet;
		try
		{
			if (certSystemStoreType == 131072)
			{
				x509Store = new X509Store(storeName, StoreLocation.LocalMachine);
				x509KeyStorageFlags |= X509KeyStorageFlags.MachineKeySet;
			}
			else
			{
				intPtr = UnsafeNativeMethods.CertOpenStore(10, 0, 0, certSystemStoreType, storeName);
				x509Store = new X509Store(intPtr);
			}
			byte[] rawData = Convert.FromBase64String(SPSecureString.ToString(certData));
			X509Certificate2 x509Certificate = new X509Certificate2();
			if (certPassword == null)
			{
				x509Certificate.Import(rawData);
			}
			else
			{
				x509Certificate.Import(rawData, certPassword, x509KeyStorageFlags);
			}
			x509Store.Open(OpenFlags.ReadWrite | OpenFlags.OpenExistingOnly);
			flag = true;
			if (!x509Store.Certificates.Contains(x509Certificate))
			{
				if (certKeySecurity != null && x509Certificate.HasPrivateKey)
				{
					CertificateManager.SetKeyContainerSecurity(x509Certificate, certKeySecurity);
				}
				x509Store.Add(x509Certificate);
			}
		}
		finally
		{
			if (flag)
			{
				x509Store.Close();
			}
			if (IntPtr.Zero != intPtr)
			{
				UnsafeNativeMethods.CertCloseStore(intPtr, 0);
			}
		}
	}

	public static void ProvisionProcessIdentity(string strUserName, SecureString secStrPassword, IdentityType identityType, bool isAdminProcess, bool isWindowsService, bool needsLaunchOnBehalfOfPrivileges, string strServiceName, bool delayRestartTimer)
	{
		ULS.SendTraceTag(959865909u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionProcessIdentity({0},{1},{2},{3},{4},{5})", strUserName, identityType, isAdminProcess, isWindowsService, strServiceName, delayRestartTimer));
		if (isAdminProcess)
		{
			AddGroupMember(strUserName, SPGroupsEnum.WSS_ADMIN_WPG);
			AddGroupMember(strUserName, SPGroupsEnum.IIS_WPG);
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(strUserName))
			{
				AddGroupMember(strUserName, SPGroupsEnum.WSS_RESTRICTED_WPG);
			}
			else
			{
				SetGroupMember(strUserName, SPGroupsEnum.WSS_RESTRICTED_WPG);
			}
		}
		else
		{
			AddGroupMember(strUserName, SPGroupsEnum.WSS_WPG);
		}
		if (needsLaunchOnBehalfOfPrivileges)
		{
			AddLaunchOnBehalfOfPrivileges(strUserName);
		}
		if (isWindowsService)
		{
			SPAdvApi32.ChangeServiceConfiguration(strServiceName, strUserName, secStrPassword, identityType, delayRestartTimer);
		}
		if (delayRestartTimer)
		{
			Thread thread = new Thread((ThreadStart)SPAdministrationOperation.DelayRestartTimerThreadProc);
			thread.Start();
		}
		ULS.SendTraceTag(959865910u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.ProvisionProcessIdentity");
	}

	public static void ProvisionWebApplication(string webApplicationName, string applicationPoolName, SPIisSettings[] settings, bool adminWebApp)
	{
		ULS.SendTraceTag(959865911u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ProvisionApplicationPool({0}, {1}, <iisSettings>)", new object[2] { webApplicationName, applicationPoolName }));
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			foreach (SPIisSettings sPIisSettings in settings)
			{
				string serverComment = sPIisSettings.ServerComment;
				SPIisWebSite sPIisWebSite = null;
				int instanceId;
				try
				{
					ULS.SendTraceTag(959865912u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Provisioning Iis Web Site {0}", new object[1] { serverComment }));
					if (!IsNtfs(sPIisSettings.Path))
					{
						bool flag = false;
						string wWWRootPath = SPAdministrationServiceUtilities.WWWRootPath;
						if (!string.IsNullOrEmpty(wWWRootPath))
						{
							string text = sPIisSettings.Path.ToString();
							int num = text.IndexOf(wWWRootPath.Substring(1));
							if (num != -1)
							{
								text = wWWRootPath + text.Substring(num + wWWRootPath.Length - 1);
								DirectoryInfo path = new DirectoryInfo(text);
								if (IsNtfs(path))
								{
									sPIisSettings.Path = path;
									flag = true;
								}
							}
						}
						if (!flag)
						{
							throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The filesystem path for the IIS web site does not point to an NTFS drive.  SharePoint requires all web servers in the farm to be configured identically.  This requirement extends to drive letter names."));
						}
					}
					if (SPIisWebSite.LookupByServerComment(serverComment, out instanceId))
					{
						ULS.SendTraceTag(959865913u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Found an iis web site named {0}", new object[1] { serverComment }));
						StopSitesWithMatchingBindings(sPIisSettings);
						sPIisWebSite = new SPIisWebSite(instanceId);
					}
					else
					{
						ULS.SendTraceTag(959865953u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Did not find iis web site named {0}", new object[1] { serverComment }));
						StopSitesWithMatchingBindings(sPIisSettings);
						instanceId = SPIisWebSite.GetUnusedInstanceId(sPIisSettings.PreferredInstanceId);
						if (!SPIisProvisioningAssistant.StaticDeploymentEnabled && Directory.Exists(sPIisSettings.Path.FullName))
						{
							string text2 = sPIisSettings.Path.FullName + ".backup." + Guid.NewGuid();
							ULS.SendTraceTag(4334471u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPProvisioningAssistant.ProvisionWebApplication: Directory '{0}' exists, renaming to '{1}' and will use directory '{0}'.", sPIisSettings.Path, text2);
							Directory.Move(sPIisSettings.Path.FullName, text2);
						}
						string fullName = sPIisSettings.Path.FullName;
						sPIisWebSite = new SPIisWebSite(instanceId, serverComment, fullName);
						if (sPIisSettings.PreferredInstanceId != instanceId)
						{
							ULS.SendMappedEventTag(959865954u, ULSEvent.eventWSS_IisInstanceIdInUse, string.Format(CultureInfo.InvariantCulture, "When provisioning the IIS Web Site {0}, SharePoint was unable to use the preferred instance id, {1}.A new random id, {2}, was used instead.  This may break load-balanced scenarios which require the instance id to be consistent accross all web front end machines.  To fix this, you will need to change the instance id of the web site using id {1} to use a new id using IIS management tools.  Then, you will need to change the id of the SharePoint web site from {2} to {1}.", new object[3] { sPIisSettings.ServerComment, sPIisSettings.PreferredInstanceId, instanceId }));
						}
					}
					ApplySettingsToSite(sPIisWebSite, sPIisSettings, applicationPoolName, adminWebApp);
				}
				finally
				{
					sPIisWebSite?.Dispose();
				}
				using (SPIisWebSite sPIisWebSite2 = new SPIisWebSite(instanceId))
				{
					sPIisWebSite2.Start();
				}
				using (SPIisWebSite sPIisWebSite3 = new SPIisWebSite(instanceId))
				{
					try
					{
						ULS.SendTraceTag(959865955u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to set the HttpErrorsExistingResponse for the iis web site, {0}.", sPIisSettings.ServerComment);
						sPIisWebSite3.HttpErrorsExistingResponse = HttpErrorsExistingResponseOptions.PassThrough;
						sPIisWebSite3.Update();
						ULS.SendTraceTag(959865956u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "HttpErrorsExistingResponse was set successfully.");
					}
					catch
					{
						ULS.SendTraceTag(959865957u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "HttpErrorsExistingResponse could not be set successfully.  This may be expected for some versions of IIS.");
					}
				}
				List<string> addresses = new List<string>();
				List<int> list = new List<int>();
				foreach (SPServerBinding serverBinding in sPIisSettings.ServerBindings)
				{
					list.Add(serverBinding.Port);
				}
				foreach (SPSecureBinding secureBinding in sPIisSettings.SecureBindings)
				{
					list.Add(secureBinding.Port);
				}
				SPFirewallAssistant.CreateOpenTcpPortRule(sPIisSettings.ServerComment, addresses, list, !adminWebApp);
			}
			EnsureMimeMap();
		}
		ULS.SendTraceTag(959865958u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.ProvisionWebApplication");
	}

	public static void UnprovisionWebApplication(bool deleteWebSites, string[] serverComments)
	{
		ULS.SendTraceTag(959865959u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Entered SPProvisioningAssistant.UnprovisionWebApplication");
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			foreach (string text in serverComments)
			{
				ULS.SendTraceTag(959865960u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Unprovisioning Iis Web Site {0}", new object[1] { text }));
				if (!SPIisWebSite.LookupByServerComment(text, out var instanceId))
				{
					continue;
				}
				ULS.SendTraceTag(959865961u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "{0} exists on the local box.  Unprovisioning will continue.", new object[1] { text }));
				SPIisWebSite sPIisWebSite;
				using (sPIisWebSite = new SPIisWebSite(instanceId))
				{
					DirectoryInfo directoryInfo = null;
					try
					{
						using SPIisVirtualDirectory sPIisVirtualDirectory = sPIisWebSite.RootVirtualDirectory;
						directoryInfo = sPIisVirtualDirectory.Path;
						using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(sPIisVirtualDirectory.ApplicationPoolId);
						sPIisApplicationPool.Recycle();
					}
					catch
					{
					}
					try
					{
						sPIisWebSite.Stop();
					}
					catch
					{
					}
					if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
					{
						ULS.SendTraceTag(4781852u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping removal of site {0}.", text);
					}
					else if (deleteWebSites)
					{
						ULS.SendTraceTag(959865962u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The administrator has chosen to completely delete {0}.", text);
						sPIisWebSite.Unprovision();
						try
						{
							if (directoryInfo != null)
							{
								DeleteFileOrDirectory(directoryInfo);
							}
						}
						catch
						{
						}
					}
					else
					{
						ULS.SendTraceTag(959865963u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The administrator has chosen to partially unprovision {0}.", text);
						ULS.SendTraceTag(959865964u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting SharePoint virtual directories under {0}.", text);
						try
						{
							DeleteVirtualDirectories(sPIisWebSite, s_VirtualDirectories);
							DeleteVirtualDirectories(sPIisWebSite, s_VirtualDirectoriesCurrentVersion);
							DeleteVirtualDirectories(sPIisWebSite, s_VirtualDirectoriesClaimsAuth);
							DeleteStaticVirtualDirectories(sPIisWebSite);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(959865965u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while deleting SharePoint virtual directories under {0}.  This error will be ignored and unprovisioning will continue: {1}", text, ex.ToString());
						}
						using SPIisVirtualDirectory sPIisVirtualDirectory2 = sPIisWebSite.RootVirtualDirectory;
						ULS.SendTraceTag(959865966u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing the asp.net *script map from {0}.", text);
						try
						{
							RemoveAspNetAsWildCardScriptMap(sPIisVirtualDirectory2, clearParentScriptMaps: false);
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(959865967u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing the asp.net *script map from {0}. This error will be ignored and unprovisioning will continue: {1}", text, ex2.ToString());
						}
						ULS.SendTraceTag(959865968u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing core web.config settings from {0}.", text);
						try
						{
							CleanupWebConfig(sPIisVirtualDirectory2);
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(959865969u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing core web.config settings from {0}. This error will be ignored and unprovisioning will continue: {1}", text, ex3.ToString());
						}
						ULS.SendTraceTag(959865970u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing services.cnf from virtual directory of {0}.", text);
						try
						{
							DeleteFileOrDirectory(new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\services.cnf"));
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(959865971u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing services.cnf from {0}. This IIS site cannot be re-used until it is removed: {1}", text, ex4.ToString());
						}
						ULS.SendTraceTag(959865972u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing version information from service.cnf in virtual directory of {0}.", text);
						try
						{
							FileInfo fileInfo = new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\service.cnf");
							FileInfo fileInfo2 = new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\service.cnf.temp");
							using (StreamReader streamReader = new StreamReader(fileInfo.FullName))
							{
								using StreamWriter streamWriter = fileInfo2.CreateText();
								string text2 = null;
								string str = string.Format(CultureInfo.InvariantCulture, SPConstants.vtiMetadictFormat, new object[1] { CurrentBinaryVersion });
								while ((text2 = streamReader.ReadLine()) != null)
								{
									if (!SPUtilityInternal.StsCompareStrings(text2, SPConstants.vtiEncoding) && !SPUtilityInternal.StsCompareStrings(text2, str))
									{
										streamWriter.WriteLine(text2);
									}
								}
							}
							File.Replace(fileInfo2.FullName, fileInfo.FullName, null);
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(959865973u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing version information from service.cnf in virtual directory of {0}. This IIS site cannot be re-used until it is removed: {1}", text, ex5.ToString());
						}
						ULS.SendTraceTag(1668166265u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Removing buildversion.cnf from virtual directory of {0}.", text);
						try
						{
							DeleteFileOrDirectory(new FileInfo(directoryInfo.FullName + "\\_vti_pvt\\buildversion.cnf"));
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(1668166266u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The following error happened while removing buildversion.cnf from {0}. This IIS site cannot be re-used until it is removed: {1}", text, ex6.ToString());
						}
						sPIisVirtualDirectory2.Update();
					}
				}
				SPFirewallAssistant.DeleteRule(text);
			}
		}
		ULS.SendTraceTag(959865974u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.UnprovisionWebApplication");
	}

	public static void ChangeSiteBindings(string fromServerComment, int fromPort, string fromHost, int toPort, string toHost, bool bSecure)
	{
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			if (!SPIisWebSite.LookupByServerComment(fromServerComment, out var instanceId))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "CantFindIISInstanceFromName", fromServerComment));
			}
			using SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
			string[] array = ((!bSecure) ? sPIisWebSite.ServerBindings : sPIisWebSite.SecureBindings);
			for (int i = 0; i < array.Length; i++)
			{
				if (!SPServerBinding.TryParseBinding(array[i], out var ipAddress, out var port, out var hostHeader))
				{
					ULS.SendTraceTag(24499106u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, binding: {0}.", array[i]);
				}
				else if (port == fromPort && string.Compare(hostHeader, fromHost, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					array[i] = ipAddress + ":" + toPort.ToString(CultureInfo.InvariantCulture) + ":" + toHost.Trim();
					if (bSecure)
					{
						sPIisWebSite.SecureBindings = array;
					}
					else
					{
						sPIisWebSite.ServerBindings = array;
					}
					sPIisWebSite.Update();
					sPIisWebSite.Restart();
					return;
				}
			}
		}
		throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "CantFindIISBindingFromUrl", fromServerComment, fromHost, fromPort.ToString(CultureInfo.InvariantCulture), CultureInfo.CurrentCulture));
	}

	internal static void DeleteFileOrDirectory(FileSystemInfo fi)
	{
		try
		{
			if (!fi.Exists)
			{
				return;
			}
			string fullName = fi.FullName;
			fullName = fullName.TrimEnd('\\');
			fullName += string.Format(CultureInfo.InvariantCulture, ".{0}.tmp", new object[1] { Guid.NewGuid() });
			try
			{
				MoveFileOrDirectory(fi, fullName, ignoreNotFound: true);
			}
			finally
			{
				if (fi is DirectoryInfo)
				{
					Directory.Delete(fullName, recursive: true);
				}
				else
				{
					File.Delete(fullName);
				}
			}
		}
		catch (DirectoryNotFoundException)
		{
		}
		catch (FileNotFoundException)
		{
		}
	}

	private static void EmptyFileOrDirectory(FileSystemInfo fi, string emptyToPath)
	{
		try
		{
			ULS.SendTraceTag(6693140u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Emptying {0} to {1}", new object[2] { fi.FullName, emptyToPath }));
			if (!fi.Exists)
			{
				return;
			}
			if (fi is DirectoryInfo directoryInfo)
			{
				List<Exception> list = new List<Exception>();
				if (!Directory.Exists(emptyToPath))
				{
					Directory.CreateDirectory(emptyToPath);
				}
				try
				{
					foreach (FileInfo item in directoryInfo.EnumerateFiles())
					{
						try
						{
							string newPath = Path.Combine(emptyToPath, string.Format(CultureInfo.InvariantCulture, "{0}.{1}.empty.tmp", new object[2]
							{
								item.Name,
								Guid.NewGuid()
							}));
							MoveFileOrDirectory(item, newPath);
						}
						catch (IOException ex)
						{
							list.Add(ex);
							ULS.SendTraceTag(6693141u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Moving file '{0}' to '{1}' failed: {2}", new object[3] { item.FullName, emptyToPath, ex }));
						}
					}
					foreach (DirectoryInfo item2 in directoryInfo.EnumerateDirectories())
					{
						string text = Path.Combine(emptyToPath, string.Format(CultureInfo.InvariantCulture, "{0}.{1}.empty.tmp", new object[2]
						{
							item2.Name,
							Guid.NewGuid()
						}));
						try
						{
							MoveFileOrDirectory(item2, text);
						}
						catch (IOException ex2)
						{
							list.Add(ex2);
							string text2 = Path.Combine(emptyToPath, string.Format(CultureInfo.InvariantCulture, "{0}.{1}.rec.tmp", new object[2]
							{
								item2.Name,
								Guid.NewGuid()
							}));
							ULS.SendTraceTag(6693142u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Emptying '{0}' to '{1}' failed, trying to empty that directory to '{2}': {3}", item2.FullName, text, text2, ex2));
							EmptyFileOrDirectory(item2, text2);
						}
					}
					if (list.Count != 0)
					{
						throw new AggregateException(string.Format(CultureInfo.InvariantCulture, "Failed to empty '{0}'", new object[1] { fi.FullName }), list);
					}
					return;
				}
				finally
				{
					ULS.SendTraceTag(6693143u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Trying to delete the target path '{0}'", new object[1] { emptyToPath }));
					try
					{
						Directory.Delete(emptyToPath, recursive: true);
					}
					catch (IOException ex3)
					{
						ULS.SendTraceTag(6693144u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Failed to delete the target path '{0}': {1}", new object[2] { emptyToPath, ex3 }));
					}
				}
			}
			ULS.SendTraceTag(6693145u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Trying to delete the file to empty path '{0}'", new object[1] { fi.FullName }));
			fi.Delete();
		}
		catch (DirectoryNotFoundException)
		{
		}
		catch (FileNotFoundException)
		{
		}
	}

	internal static void EmptyFileOrDirectory(FileSystemInfo fi)
	{
		if (fi.Exists)
		{
			string fullName = fi.FullName;
			fullName = fullName.TrimEnd('\\');
			fullName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.tmp", new object[2]
			{
				fullName,
				Guid.NewGuid()
			});
			EmptyFileOrDirectory(fi, fullName);
		}
	}

	internal static void MoveFileOrDirectory(FileSystemInfo fi, string newPath, bool ignoreNotFound = false)
	{
		int num = 0;
		string fullName = fi.FullName;
		Exception ex;
		while (true)
		{
			ex = null;
			try
			{
				if (fi is DirectoryInfo directoryInfo)
				{
					DirectorySecurity directorySecurity = directoryInfo.GetAccessControl();
					if (!directorySecurity.AreAccessRulesCanonical)
					{
						directorySecurity = CreateDuplicateAcl(directorySecurity);
					}
					directoryInfo.MoveTo(newPath);
					directoryInfo.SetAccessControl(directorySecurity);
					return;
				}
				FileInfo fileInfo = fi as FileInfo;
				FileSecurity fileSecurity = fileInfo.GetAccessControl();
				if (!fileSecurity.AreAccessRulesCanonical)
				{
					fileSecurity = CreateDuplicateAcl(fileSecurity);
				}
				fileInfo.MoveTo(newPath);
				fileInfo.SetAccessControl(fileSecurity);
				return;
			}
			catch (FileNotFoundException ex2)
			{
				ex = ex2;
				if (ignoreNotFound)
				{
					num = SPConstants.MaxFileAccessAttempts + 1;
				}
			}
			catch (IOException ex3)
			{
				ex = ex3;
			}
			catch (SecurityException ex4)
			{
				ex = ex4;
			}
			catch (UnauthorizedAccessException ex5)
			{
				ex = ex5;
			}
			ULS.SendTraceTag(6693146u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception during move {0} => {1}, attempt {2}/{3} retrying in {4}: {5}", fullName, newPath, num, SPConstants.MaxFileAccessAttempts, GetDelay(num), ex));
			if (num > SPConstants.MaxFileAccessAttempts)
			{
				break;
			}
			Thread.Sleep(GetDelay(num));
			num++;
		}
		throw ex;
	}

	public static void DoAdditionalWssWebApplicationProvisioning(SPIisSettings[] settingsCollection, bool adminSite)
	{
		ULS.SendTraceTag(959865975u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Entered SPProvisioningAssistant.DoAdditionalWssWebApplicationProvisioning");
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			AddIsapiExtensionRestriction();
			foreach (SPIisSettings sPIisSettings in settingsCollection)
			{
				ULS.SendTraceTag(2172998u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Performing initial cleanup for {0}", new object[1] { sPIisSettings.ServerComment }));
				if (SPIisProvisioningAssistant.StaticDeploymentEnabled)
				{
					ULS.SendTraceTag(4318923u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "IISBlast is enabled, skipping delete of _forms and _trust directories for site {0}.", sPIisSettings.ServerComment);
				}
				else
				{
					DeleteFileOrDirectory(new DirectoryInfo(sPIisSettings.Path.ToString() + "\\_forms"));
					DeleteFileOrDirectory(new DirectoryInfo(sPIisSettings.Path.ToString() + "\\_trust"));
				}
				if (!SPIisWebSite.LookupByServerComment(sPIisSettings.ServerComment, out var instanceId))
				{
					throw new InvalidOperationException();
				}
				using SPIisWebSite site = new SPIisWebSite(instanceId);
				DeleteVirtualDirectories(site, s_ClaimsAuthWindowsVirtualDirectories);
				DeleteVirtualDirectories(site, s_ClaimsAuthFormsVirtualDirectories);
				DeleteVirtualDirectories(site, s_ClaimsAuthVirtualDirectories);
			}
			foreach (SPIisSettings sPIisSettings2 in settingsCollection)
			{
				if (sPIisSettings2.IsAnonymousOnly)
				{
					ULS.SendTraceTag(2238107u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Skipping IisSetting", new object[1] { sPIisSettings2.ServerComment }));
					continue;
				}
				ULS.SendTraceTag(959865976u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Performing additional provisioning for {0}", new object[1] { sPIisSettings2.ServerComment }));
				if (!SPIisWebSite.LookupByServerComment(sPIisSettings2.ServerComment, out var instanceId2))
				{
					throw new InvalidOperationException();
				}
				using (SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId2))
				{
					CreateVirtualDirectories(sPIisSettings2.ServerComment, adminSite);
					SetupClaimsAuthDirectories(sPIisSettings2);
					SetupClaimsAuthVirtualDirectories(sPIisWebSite, sPIisSettings2);
					using SPIisVirtualDirectory sPIisVirtualDirectory = sPIisWebSite.RootVirtualDirectory;
					AddCustomHeaders(sPIisVirtualDirectory, sPIisSettings2.EnableClientIntegration);
					if (sPIisSettings2.AuthenticationMode == AuthenticationMode.Windows || sPIisSettings2.UseClaimsAuthentication)
					{
						SetAuthenticationProviders(sPIisVirtualDirectory, sPIisSettings2.DisableKerberos);
					}
					SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = sPIisVirtualDirectory.AuthorizationProtocols & (SPIisVirtualDirectory.AuthorizationFlags.MD5 | SPIisVirtualDirectory.AuthorizationFlags.Passport);
					sPIisVirtualDirectory.AuthorizationProtocols = sPIisSettings2.AuthorizationFlags | authorizationFlags;
					sPIisWebSite.Update();
					sPIisVirtualDirectory.Update();
				}
				EnsureAnonAccessSettings(sPIisSettings2.ServerComment);
			}
		}
		ULS.SendTraceTag(959865977u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.DoAdditionalWssWebApplicationProvisioning");
	}

	internal static void UpgradeVirtualDirectorySettings(int instanceId, bool isAdminSite)
	{
		using (SPIisWebSite site = new SPIisWebSite(instanceId))
		{
			DeleteStaticVirtualDirectories(site);
			DeleteVirtualDirectories(site, s_AnonymousLayoutsDirectorySettings);
		}
		string siteName = SPApplicationHostConfiguration.GetSiteName(instanceId);
		CreateVirtualDirectories(siteName, isAdminSite);
		EnsureAnonAccessSettings(siteName);
		EnsureAnonymousAuthorizationSettings(siteName);
	}

	internal static void EnsureAnonAccessSettings(string serverComment)
	{
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
			Site val = manager.Sites[serverComment];
			Application val2 = val.Applications["/"];
			string physicalPath = val2.VirtualDirectories["/"].PhysicalPath;
			SetAccessPolicy(applicationHostConfiguration, serverComment, AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT);
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/authentication/windowsAuthentication", serverComment);
			((ConfigurationElement)section).SetAttributeValue("useKernelMode", (object)false);
			EnsureAnonAccessWebConfig(serverComment, physicalPath, s_AnonymousLayoutsDirectorySettings);
			VirtualDirectorySettings[] array = s_AnonymousLayoutsDirectorySettings;
			foreach (VirtualDirectorySettings virtualDirectorySettings in array)
			{
				EnsureAnonAccess(applicationHostConfiguration, virtualDirectorySettings.GetLocation(serverComment));
			}
			string[] array2 = s_AnonymousLayoutsRequests;
			foreach (string text in array2)
			{
				EnsureAnonAccess(applicationHostConfiguration, serverComment + text);
			}
			VirtualDirectorySettings[] array3 = DiscoverLcidNamedDirectories().ToArray();
			EnsureAnonAccessWebConfig(serverComment, physicalPath, array3);
			VirtualDirectorySettings[] array4 = array3;
			foreach (VirtualDirectorySettings virtualDirectorySettings2 in array4)
			{
				EnsureAnonAccess(applicationHostConfiguration, virtualDirectorySettings2.GetLocation(serverComment));
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("16\\template\\layouts"));
			if (directoryInfo.Exists)
			{
				FileInfo[] files = directoryInfo.GetFiles("*.js");
				foreach (FileInfo fileInfo in files)
				{
					EnsureAnonAccess(applicationHostConfiguration, serverComment + "/_layouts/15/" + fileInfo.Name);
				}
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("14\\template\\layouts"));
			if (directoryInfo2.Exists)
			{
				FileInfo[] files2 = directoryInfo.GetFiles("*.js");
				foreach (FileInfo fileInfo2 in files2)
				{
					EnsureAnonAccess(applicationHostConfiguration, serverComment + "/_layouts/" + fileInfo2.Name);
				}
				EnsureAnonAccess(applicationHostConfiguration, serverComment + "/_layouts/15/start.aspx");
			}
			string[] array5 = s_AnonymousRootRequests;
			foreach (string text2 in array5)
			{
				EnsureAnonAccess(applicationHostConfiguration, serverComment + text2);
			}
			EnsureAnonAccessWebConfig(serverComment, physicalPath, s_AnonymousVtiBinDirectorySettings);
			VirtualDirectorySettings[] array6 = s_AnonymousVtiBinDirectorySettings;
			foreach (VirtualDirectorySettings virtualDirectorySettings3 in array6)
			{
				EnsureAnonAccess(applicationHostConfiguration, virtualDirectorySettings3.GetLocation(serverComment));
			}
			string[] array7 = s_AnonymousVtiBinRequests;
			foreach (string text3 in array7)
			{
				EnsureAnonAccess(applicationHostConfiguration, serverComment + text3);
			}
			return true;
		});
	}

	public static void ProvisionIisApplicationPool(string name, ApplicationPoolIdentityType identityType, string userName, SecureString password, TimeSpan idleTimeout, TimeSpan periodicRestartTime)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (ApplicationPoolIdentityType.Configurable == identityType && userName == null)
		{
			throw new ArgumentNullException("userName");
		}
		using (SPIisProvisioningAssistant.ProvisioningLock.Acquire())
		{
			if (userName != null)
			{
				AddGroupMember(userName, SPGroupsEnum.IIS_WPG);
				AddGroupMember(userName, SPGroupsEnum.WSS_WPG);
				if (ApplicationPoolIdentityType.Configurable == identityType)
				{
					AddGroupMember(userName, SPGroupsEnum.PerformanceMonitorUsers);
				}
			}
			WebService webService = null;
			ApplicationPoolCollection applicationPoolCollection = null;
			try
			{
				webService = Microsoft.SharePoint.Metabase.Metabase.Local.WebService;
				applicationPoolCollection = webService.ApplicationPools;
				ApplicationPool applicationPool = applicationPoolCollection[name];
				if (applicationPool == null)
				{
					ULS.SendTraceTag(959865978u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating application pool '{0}'.", name);
					applicationPool = applicationPoolCollection.Add(name);
					if (ApplicationPoolIdentityType.Configurable == identityType)
					{
						ULS.SendTraceTag(959866160u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool identity to '{0}'.", userName);
						applicationPool.UserName = userName;
						applicationPool.Password = SPSecureString.ToString(password);
					}
					else
					{
						ULS.SendTraceTag(959866161u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool identity type to '{0}'.", identityType.ToString());
						applicationPool.IdentityType = identityType;
					}
					ULS.SendTraceTag(959866162u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Setting application pool '{0}' properties.", name);
					applicationPool.IdleTimeout = idleTimeout;
					applicationPool.PeriodicRestartTime = periodicRestartTime;
					applicationPool.LogEventOnRecycle = ApplicationPoolRecycleReason.Any;
					ULS.SendTraceTag(959866163u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Committing application pool '{0}' settings.", name);
					applicationPool.Update();
					ULS.SendTraceTag(959866164u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Application pool '{0}' created.", name);
				}
				else if (ApplicationPoolIdentityType.Configurable == identityType)
				{
					if (identityType != applicationPool.IdentityType || string.Compare(applicationPool.UserName, userName, StringComparison.OrdinalIgnoreCase) != 0 || string.Compare(applicationPool.Password, (password == null) ? null : SPSecureString.ToString(password), StringComparison.Ordinal) != 0)
					{
						ULS.SendTraceTag(959866165u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating identity for application pool '{0}' to '{1}'.", name, userName);
						applicationPool.UserName = userName;
						applicationPool.Password = SPSecureString.ToString(password);
						applicationPool.Update();
						ULS.SendTraceTag(959866166u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Identity for application pool '{0}' updated to '{1}'.", name, userName);
					}
				}
				else if (identityType != applicationPool.IdentityType)
				{
					ULS.SendTraceTag(959866167u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating identity type for application pool '{0}' to '{1}'.", name, identityType.ToString());
					applicationPool.IdentityType = identityType;
					applicationPool.Update();
					ULS.SendTraceTag(959866168u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Identity type for application pool '{0}' updated to '{1}'.", name, identityType.ToString());
				}
				if (ApplicationPoolIdentityType.Configurable == identityType)
				{
					AddLaunchOnBehalfOfPrivileges(userName);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959866169u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", ex.ToString());
				throw;
			}
			finally
			{
				webService?.Dispose();
			}
		}
	}

	internal static void AddLaunchOnBehalfOfPrivileges(string userName)
	{
		ULS.SendTraceTag(963864947u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to give SE_ASSIGNPRIMARYTOKEN_NAME privilege to application pool user {0}", userName);
		SPAdvApi32.LsaAddAccountRights(userName, "SeAssignPrimaryTokenPrivilege");
		ULS.SendTraceTag(963864948u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Attempting to give SE_INCREASE_QUOTA_NAME privilege to application pool user {0}", userName);
		SPAdvApi32.LsaAddAccountRights(userName, "SeIncreaseQuotaPrivilege");
	}

	public static void ProvisionIisWebSite(string serverComment, string[] serverBindings, string[] secureBindings, AuthenticationMethods authenticationMethods, string[] authenticationProviders, string path, Microsoft.SharePoint.Metabase.AccessFlags accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps, string sslCertificateSubjectName)
	{
	}

	public static void UnprovisionIisWebSite(string serverComment, bool removeApplicationPools)
	{
	}

	public static void ProvisionIisVirtualDirectory(string serverComment, string virtualPath, string name, string path, Microsoft.SharePoint.Metabase.AccessFlags accessFlags, string applicationName, string applicationPoolId, string[] scriptMaps)
	{
	}

	public static void UnprovisionAllIisVirtualDirectories(string serverComment, string virtualPath, string[] exceptions, bool removeApplicationPools)
	{
	}

	public static void UnprovisionIisVirtualDirectory(string serverComment, string virtualPath, string name, bool removeApplicationPool)
	{
	}

	internal static int GetDelay(int attempt)
	{
		attempt += 3;
		if (attempt < 30)
		{
			int num = 1 << attempt;
			if (num < SPConstants.MaxFileAccessDelay)
			{
				return num;
			}
		}
		return SPConstants.MaxFileAccessDelay;
	}

	public static bool IsFileOlder(string file1, string file2)
	{
		if (!File.Exists(file1))
		{
			return true;
		}
		if (!File.Exists(file2))
		{
			return false;
		}
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(file1);
		FileVersionInfo versionInfo2 = FileVersionInfo.GetVersionInfo(file2);
		if (!string.IsNullOrEmpty(versionInfo.FileVersion) && !string.IsNullOrEmpty(versionInfo2.FileVersion))
		{
			Version version = null;
			Version version2 = null;
			bool flag = true;
			try
			{
				version = new Version(versionInfo.FileVersion);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647933556u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The file '{0}' has an invalid version number '{1}'. Exception: {2}", file1, versionInfo.FileVersion, ex.Message);
				flag = false;
			}
			try
			{
				version2 = new Version(versionInfo2.FileVersion);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1647933557u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The file '{0}' has an invalid version number '{1}'. Exception: {2}", file2, versionInfo2.FileVersion, ex2.Message);
				flag = false;
			}
			if (flag && version != null && version2 != null && version != version2)
			{
				return version < version2;
			}
		}
		FileInfo fileInfo = new FileInfo(file1);
		FileInfo fileInfo2 = new FileInfo(file2);
		fileInfo.Refresh();
		fileInfo2.Refresh();
		return fileInfo.LastWriteTimeUtc < fileInfo2.LastWriteTimeUtc;
	}

	public static void ReplaceFile(FileInfo fi, string newPath, string newPathBackup, bool ignoreMetadataErrors)
	{
		ULS.SendTraceTag(18429696u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ReplaceFile({0}, {1}, {2}, {3})", fi.ToString(), newPath, newPathBackup, ignoreMetadataErrors.ToString(CultureInfo.InvariantCulture)));
		int num = 0;
		while (true)
		{
			try
			{
				FileInfo fileInfo = null;
				if (!string.IsNullOrEmpty(newPathBackup))
				{
					fileInfo = new FileInfo(newPathBackup);
					DeleteFileOrDirectory(fileInfo);
				}
				FileInfo fileInfo2 = new FileInfo(newPath);
				if (fileInfo2.Exists)
				{
					File.Replace(fi.FullName, newPath, newPathBackup, ignoreMetadataErrors);
				}
				else
				{
					FileInfo fi2 = new FileInfo(fi.FullName);
					MoveFileOrDirectory(fi2, newPath);
				}
				if (fileInfo != null)
				{
					fileInfo.Refresh();
					DeleteFileOrDirectory(fileInfo);
				}
				break;
			}
			catch (IOException ex)
			{
				if (num > SPConstants.MaxFileAccessAttempts)
				{
					ULS.SendTraceTag(18429697u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "File replace from {0} to {1} failed: {2}", new object[3]
					{
						fi.ToString(),
						newPath,
						ex.ToString()
					}));
					throw;
				}
				Thread.Sleep(GetDelay(num));
			}
			num++;
		}
	}

	public static void CopyFile(FileInfo fi, string newPath, bool overwrite)
	{
		ULS.SendTraceTag(959866476u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.CopyFile({0}, {1}, {2})", new object[3]
		{
			fi.ToString(),
			newPath,
			overwrite.ToString(CultureInfo.InvariantCulture)
		}));
		int num = 0;
		while (true)
		{
			try
			{
				fi.CopyTo(newPath, overwrite);
				break;
			}
			catch (IOException ex)
			{
				if (num > SPConstants.MaxFileAccessAttempts)
				{
					ULS.SendTraceTag(959866477u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "File copy from {0} to {1} failed: {2}", new object[3]
					{
						fi.ToString(),
						newPath,
						ex.ToString()
					}));
					throw;
				}
				Thread.Sleep(GetDelay(num));
			}
			catch (UnauthorizedAccessException ex2)
			{
				try
				{
					if (overwrite)
					{
						FileAttributes attributes = File.GetAttributes(newPath);
						if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
						{
							File.SetAttributes(newPath, attributes & ~FileAttributes.ReadOnly);
							fi.CopyTo(newPath, overwrite);
							break;
						}
					}
					throw ex2;
				}
				catch
				{
					throw ex2;
				}
			}
			num++;
		}
	}

	public static void CopyDirectory(DirectoryInfo di, string newPath, SPAclGroupAccessLevel accessLevel, bool recursive, OverwriteSetting over)
	{
		ULS.SendTraceTag(959866478u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.CopyDirectory({0}, {1}, {2})", new object[3]
		{
			di.ToString(),
			newPath,
			recursive.ToString(CultureInfo.InvariantCulture)
		}));
		CreateDirectory(new DirectoryInfo(newPath), accessLevel);
		newPath += "\\";
		FileInfo[] files = di.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			bool flag = File.Exists(newPath + fileInfo.Name);
			bool flag2 = over == OverwriteSetting.Always || (over == OverwriteSetting.IfOlder && flag && IsFileOlder(newPath + fileInfo.Name, fileInfo.FullName));
			if (over == OverwriteSetting.FileHash && flag)
			{
				flag2 = IsFileHashDifference(fileInfo.FullName, newPath + fileInfo.Name);
			}
			if (!flag || flag2)
			{
				CopyFile(fileInfo, newPath + fileInfo.Name, overwrite: true);
			}
		}
		if (recursive)
		{
			DirectoryInfo[] directories = di.GetDirectories();
			foreach (DirectoryInfo directoryInfo in directories)
			{
				CopyDirectory(directoryInfo, newPath + directoryInfo.Name, accessLevel, recursive: true, over);
			}
		}
	}

	public static DirectoryInfo CreateDirectory(DirectoryInfo di, SPAclGroupAccessLevel accessLevel)
	{
		ULS.SendTraceTag(959866479u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.CreateDirectory({0}, Secure admin access: {1})", new object[2]
		{
			di.FullName,
			accessLevel.ToString()
		}));
		DirectorySecurity commonAclEx = GetCommonAclEx(new DirectorySecurity(), accessLevel);
		if (di.Exists)
		{
			di.SetAccessControl(commonAclEx);
		}
		else
		{
			di.Create(commonAclEx);
		}
		return di;
	}

	internal static T CreateDuplicateAcl<T>(T fs) where T : FileSystemSecurity, new()
	{
		T result = new T();
		Type typeFromHandle = typeof(SecurityIdentifier);
		foreach (FileSystemAccessRule accessRule in fs.GetAccessRules(includeExplicit: true, includeInherited: true, typeFromHandle))
		{
			result.AddAccessRule(accessRule);
		}
		Type typeFromHandle2 = typeof(SecurityIdentifier);
		foreach (FileSystemAuditRule auditRule in fs.GetAuditRules(includeExplicit: true, includeInherited: true, typeFromHandle2))
		{
			result.AddAuditRule(auditRule);
		}
		return result;
	}

	internal static RegistrySecurity CreateDuplicateAcl<T>(RegistrySecurity fs)
	{
		RegistrySecurity registrySecurity = new RegistrySecurity();
		foreach (RegistryAccessRule accessRule in fs.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
		{
			registrySecurity.AddAccessRule(accessRule);
		}
		foreach (RegistryAuditRule auditRule in fs.GetAuditRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier)))
		{
			registrySecurity.AddAuditRule(auditRule);
		}
		return registrySecurity;
	}

	internal static T GetCommonAclEx<T>(T fs, SPAclGroupAccessLevel groupAccessLevels) where T : FileSystemSecurity, new()
	{
		InheritanceFlags inheritanceFlags = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
		if (typeof(T) == typeof(FileSecurity))
		{
			inheritanceFlags = InheritanceFlags.None;
		}
		if (!fs.AreAccessRulesCanonical)
		{
			fs = CreateDuplicateAcl(fs);
		}
		FileSystemAccessRule rule = new FileSystemAccessRule(AdminProcessGroup, FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
		fs.AddAccessRule(rule);
		switch (groupAccessLevels & SPAclGroupAccessLevel.WSSWPG_GroupMask)
		{
		case SPAclGroupAccessLevel.WSSWPG_ReadExecute:
		{
			FileSystemAccessRule rule3 = new FileSystemAccessRule(UserProcessGroup, FileSystemRights.ReadAndExecute, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
			fs.AddAccessRule(rule3);
			break;
		}
		case SPAclGroupAccessLevel.WSSWPG_Full:
		{
			FileSystemAccessRule rule2 = new FileSystemAccessRule(UserProcessGroup, FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
			fs.AddAccessRule(rule2);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("groupAccessLevels");
		case SPAclGroupAccessLevel.None:
			break;
		}
		if (groupAccessLevels.HasFlag(SPAclGroupAccessLevel.LocalUsers_ReadExecute))
		{
			FileSystemAccessRule rule4 = new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null), FileSystemRights.ReadAndExecute, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
			fs.AddAccessRule(rule4);
		}
		FileSystemAccessRule rule5 = new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
		fs.AddAccessRule(rule5);
		FileSystemAccessRule rule6 = new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
		fs.AddAccessRule(rule6);
		if (!SPNetApi32.CanAddMembersToLocalGroups)
		{
			FileSystemAccessRule rule7 = new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
			fs.AddAccessRule(rule7);
		}
		return fs;
	}

	public static void ResetAcl(FileSystemInfo fi, SPAclGroupAccessLevel accessLevel, bool append)
	{
		ULS.SendTraceTag(959866480u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Entered SPProvisioningAssistant.ResetAcl({0}, {1})", new object[2]
		{
			fi.ToString(),
			append.ToString(CultureInfo.InvariantCulture)
		}));
		if (!fi.Exists)
		{
			ULS.SendTraceTag(959866481u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "{0}", string.Format(CultureInfo.InvariantCulture, "ResetAclFailed because {0} doesn't exist.", new object[1] { fi.ToString() }));
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "AclSetFailedBecauseFileNotFound", fi.FullName));
		}
		if (fi.GetType() == typeof(FileInfo))
		{
			FileSecurity fileSecurity = ((!append) ? new FileSecurity() : File.GetAccessControl(fi.FullName, AccessControlSections.All));
			if (!fileSecurity.AreAccessRulesCanonical)
			{
				fileSecurity = CreateDuplicateAcl(fileSecurity);
			}
			File.SetAccessControl(fi.FullName, GetCommonAclEx(fileSecurity, accessLevel));
		}
		else
		{
			DirectorySecurity directorySecurity = ((!append) ? new DirectorySecurity() : Directory.GetAccessControl(fi.FullName, AccessControlSections.All));
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = CreateDuplicateAcl(directorySecurity);
			}
			Directory.SetAccessControl(fi.FullName, GetCommonAclEx(directorySecurity, accessLevel));
		}
	}

	public static void EnsureMimeMap()
	{
		ULS.SendTraceTag(963864949u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Entering SPProvisioningAssistant.EnsureMimeMap");
		using (SPIisMimeMap sPIisMimeMap = new SPIisMimeMap())
		{
			sPIisMimeMap.Remove(".ai");
			Dictionary<string, string> mimeMap = sPIisMimeMap.MimeMap;
			string[][] mIME_MAP_ADDITIONS = MIME_MAP_ADDITIONS;
			foreach (string[] array in mIME_MAP_ADDITIONS)
			{
				mimeMap[array[0]] = array[1];
			}
			sPIisMimeMap.MimeMap = mimeMap;
			sPIisMimeMap.Update();
		}
		ULS.SendTraceTag(963864950u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", "Exiting SPProvisioningAssistant.EnsureMimeMap");
	}

	public static void EnsureGlobalAsax(string globalAsaxPath)
	{
		FileInfo fileInfo = new FileInfo(globalAsaxPath);
		if (fileInfo.Exists)
		{
			return;
		}
		ULS.SendTraceTag(959866482u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "Writing global.asax file to {0}", new object[1] { fileInfo.FullName }));
		FileStream fileStream = fileInfo.Create();
		if (!fileStream.CanWrite)
		{
			fileStream = fileInfo.OpenWrite();
		}
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			streamWriter.Write("<%@ Assembly Name=\"Microsoft.SharePoint\"%><%@ Application Language=\"C#\" Inherits=\"Microsoft.SharePoint.ApplicationRuntime.SPHttpApplication\" %>");
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959866483u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "{0}", string.Format(CultureInfo.InvariantCulture, "global.asax write failed: {0}", new object[1] { ex.ToString() }));
			throw;
		}
	}

	public static void ConfigureRequestManagementRegistryValues()
	{
		using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters");
		if (registryKey == null)
		{
			return;
		}
		int num = (int)registryKey.GetValue("MaxUserPort", -1);
		int num2 = (int)registryKey.GetValue("TCPTimedWaitDelay", -1);
		using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions16.0\\WSS"))
		{
			if (registryKey2 != null)
			{
				if (num != -1)
				{
					registryKey2.SetValue("MaxUserPort", num);
				}
				if (num2 != -1)
				{
					registryKey2.SetValue("TCPTimedWaitDelay", num2);
				}
			}
		}
		registryKey.SetValue("MaxUserPort", 65534, RegistryValueKind.DWord);
		registryKey.SetValue("TCPTimedWaitDelay", 30, RegistryValueKind.DWord);
		SPAdvApi32.RestartService("iisadmin");
	}

	public static void UnconfigureRequestManagementRegistryValues()
	{
		int num = -1;
		int num2 = -1;
		using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions16.0\\WSS"))
		{
			if (registryKey != null)
			{
				num = (int)registryKey.GetValue("MaxUserPort", -1);
				num2 = (int)registryKey.GetValue("TCPTimedWaitDelay", -1);
				if (num != -1)
				{
					registryKey.DeleteValue("MaxUserPort");
				}
				if (num2 != -1)
				{
					registryKey.DeleteValue("TCPTimedWaitDelay");
				}
			}
		}
		using RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SYSTEM\\CurrentControlSet\\Services\\Tcpip\\Parameters");
		if (registryKey2 != null)
		{
			registryKey2.DeleteValue("MaxUserPort");
			registryKey2.DeleteValue("TCPTimedWaitDelay");
			if (num != -1)
			{
				registryKey2.SetValue("MaxUserPort", num);
			}
			if (num2 != -1)
			{
				registryKey2.SetValue("TCPTimedWaitDelay", num2);
			}
			SPAdvApi32.RestartService("iisadmin");
		}
	}

	internal static void UpdateGroupMembers(string[] loginsToAdd, string[] loginsToRemove, SPGroupsEnum group)
	{
		if (loginsToRemove != null)
		{
			foreach (string text in loginsToRemove)
			{
				if (!string.IsNullOrEmpty(text))
				{
					RemoveGroupMember(text, group);
				}
			}
		}
		if (loginsToAdd == null)
		{
			return;
		}
		foreach (string text2 in loginsToAdd)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				AddGroupMember(text2, group);
			}
		}
	}

	internal static void AddGroupMember(string username, SPGroupsEnum group)
	{
		ULS.SendTraceTag(959866484u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Adding {0} to local group {1}.", username, group.ToString());
		switch (group)
		{
		case SPGroupsEnum.WSS_WPG:
			SPNetApi32.NetLocalGroupAddMember(SPConstants.WorkerProcessGroupName, username);
			break;
		case SPGroupsEnum.WSS_ADMIN_WPG:
			SPNetApi32.NetLocalGroupAddMember(SPConstants.AdminWorkerProcessGroupName, username);
			break;
		case SPGroupsEnum.IIS_WPG:
			try
			{
				SPNetApi32.NetLocalGroupAddMember(SPNetApi32.IisWorkerProcessGroupName, username);
				break;
			}
			catch
			{
				break;
			}
		case SPGroupsEnum.PerformanceMonitorUsers:
			SPNetApi32.NetLocalGroupAddMember(GetWellKnownAccountName(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid), username);
			break;
		case SPGroupsEnum.WSS_RESTRICTED_WPG:
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
			{
				SPNetApi32.NetLocalGroupAddMember(SPConstants.FarmAdminGroupName, username);
				break;
			}
			throw new NotSupportedException();
		case SPGroupsEnum.Administrators:
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
			{
				SPNetApi32.NetLocalGroupAddMember(GetWellKnownAccountName(WellKnownSidType.BuiltinAdministratorsSid), username);
				break;
			}
			throw new NotSupportedException();
		default:
			throw new NotSupportedException();
		}
	}

	internal static void RemoveGroupMember(string username, SPGroupsEnum group)
	{
		switch (group)
		{
		case SPGroupsEnum.WSS_WPG:
			SPNetApi32.NetLocalGroupDelMember(SPConstants.WorkerProcessGroupName, username);
			break;
		case SPGroupsEnum.WSS_ADMIN_WPG:
			SPNetApi32.NetLocalGroupDelMember(SPConstants.AdminWorkerProcessGroupName, username);
			break;
		case SPGroupsEnum.IIS_WPG:
			SPNetApi32.NetLocalGroupDelMember(SPNetApi32.IisWorkerProcessGroupName, username);
			break;
		case SPGroupsEnum.PerformanceMonitorUsers:
			SPNetApi32.NetLocalGroupDelMember(GetWellKnownAccountName(WellKnownSidType.BuiltinPerformanceMonitoringUsersSid), username);
			break;
		case SPGroupsEnum.WSS_RESTRICTED_WPG:
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
			{
				SPNetApi32.NetLocalGroupDelMember(SPConstants.FarmAdminGroupName, username);
				break;
			}
			throw new NotSupportedException();
		case SPGroupsEnum.Administrators:
			if (SPUserUtility.VirtualAccountEnabled && SPUserUtility.IsVirtualAccount(username))
			{
				SPNetApi32.NetLocalGroupDelMember(GetWellKnownAccountName(WellKnownSidType.BuiltinAdministratorsSid), username);
				break;
			}
			throw new NotSupportedException();
		default:
			throw new NotSupportedException();
		}
	}

	internal static void SetGroupMember(string username, SPGroupsEnum group)
	{
		ULS.SendTraceTag(36442134u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting {0} as the member of local group {1}.", username, group.ToString());
		if (group == SPGroupsEnum.WSS_RESTRICTED_WPG)
		{
			SPNetApi32.NetLocalGroupSetMember(SPConstants.FarmAdminGroupName, username);
			return;
		}
		throw new NotSupportedException();
	}

	internal static string GetWellKnownAccountName(WellKnownSidType sid)
	{
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(sid, null);
		NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
		int startIndex = nTAccount.Value.IndexOf("\\", StringComparison.Ordinal) + 1;
		return nTAccount.Value.Substring(startIndex);
	}

	internal static void SetupClaimsAuthDirectories(SPIisSettings settings)
	{
		if (settings.UseClaimsAuthentication && settings.UseFormsClaimsAuthenticationProvider)
		{
			CreateDirectory(new DirectoryInfo(settings.Path.ToString() + "\\_forms"), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		}
		if (settings.UseClaimsAuthentication && settings.UseTrustedClaimsAuthenticationProvider)
		{
			CreateDirectory(new DirectoryInfo(settings.Path.ToString() + "\\_trust"), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		}
	}

	internal static void SetupClaimsAuthVirtualDirectories(SPIisWebSite site, SPIisSettings settings)
	{
		string serverComment = site.ServerComment;
		if (settings.UseClaimsAuthentication)
		{
			CreateVirtualDirectories(serverComment, s_ClaimsAuthVirtualDirectories);
			if (settings.UseFormsClaimsAuthenticationProvider)
			{
				CreateVirtualDirectories(serverComment, s_ClaimsAuthFormsVirtualDirectories);
			}
			if (settings.UseWindowsClaimsAuthenticationProvider)
			{
				SPWindowsAuthenticationProvider windowsClaimsAuthenticationProvider = settings.WindowsClaimsAuthenticationProvider;
				CreateVirtualDirectories(serverComment, s_ClaimsAuthWindowsVirtualDirectories, windowsClaimsAuthenticationProvider.AuthorizationFlags);
			}
			if (settings.UseTrustedClaimsAuthenticationProvider)
			{
				CreateVirtualDirectories(serverComment, s_ClaimsAuthTrustedProviderVirtualDirectories);
			}
		}
	}

	internal static void CreateClaimsVirtualDirectories(string serverComment)
	{
		CreateVirtualDirectories(serverComment, s_VirtualDirectoriesClaimsAuth);
	}

	internal static void CreateVirtualDirectories(string serverComment, bool adminSite)
	{
		CreateVirtualDirectories(serverComment, s_VirtualDirectories);
		CreateVirtualDirectories(serverComment, s_VirtualDirectoriesCurrentVersion);
		CreateClaimsVirtualDirectories(serverComment);
		CreateStaticVirtualDirectories(serverComment);
		if (adminSite)
		{
			CreateVirtualDirectories(serverComment, s_AdminVirtualDirectories);
		}
	}

	private static void CreateStaticVirtualDirectories(string serverComment)
	{
		ULS.SendTraceTag(1668100462u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating applications for static content under {0}.", serverComment);
		try
		{
			VirtualDirectorySettings[] virtualDirectories = DiscoverLcidNamedDirectories().ToArray();
			CreateVirtualDirectories(serverComment, virtualDirectories);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1668100463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error happened while converting the path to an application.  Static content in this directory may be served more slowly than necessary.  This non-critical error will be ignored and unprovisioning will continue: {0}", ex.ToString());
		}
	}

	private static void EnsureAnonAccess(Configuration appConfig, string location)
	{
		ConfigurationSection section = appConfig.GetSection("system.webServer/security/authentication/anonymousAuthentication", location);
		((ConfigurationElement)section).SetAttributeValue("enabled", (object)true);
		string[] array = s_NonAnonymousAuthSections;
		foreach (string text in array)
		{
			ConfigurationSection section2 = appConfig.GetSection("system.webServer/security/authentication/" + text, location);
			((ConfigurationElement)section2).SetAttributeValue("enabled", (object)false);
		}
	}

	private static void EnsureAnonAccessWebConfig(string siteName, string sitePhysicalPath, VirtualDirectorySettings[] virtualDirectories)
	{
		ULS.SendTraceTag(1668100464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Creating web.config files allowing anonymous access to static files.");
		foreach (VirtualDirectorySettings virtualDirectorySettings in virtualDirectories)
		{
			try
			{
				string physicalPath = virtualDirectorySettings.GetPhysicalPath(sitePhysicalPath);
				DirectoryInfo directoryInfo = new DirectoryInfo(physicalPath);
				if (directoryInfo == null || !directoryInfo.Exists)
				{
					ULS.SendTraceTag(1668100465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The filesystem directory for the {0} virtual directory under the {1} site could not be found.  A web.config file allowing anonymous access to this directory could not be created.  Some static content such as images or scripts may be inaccessible, especially in forms/claims authentication modes.  Create a new web.config file with an authorization node allowing all users to bypass this error.", virtualDirectorySettings.Url, siteName);
					continue;
				}
				FileInfo fileInfo = new FileInfo(Path.Combine(directoryInfo.FullName, "web.config"));
				if (fileInfo.Exists)
				{
					ULS.SendTraceTag(1668100466u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "An existing web.config file was found in the vdir.");
					continue;
				}
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Indent = true;
				using XmlWriter xmlWriter = XmlWriter.Create(fileInfo.FullName, xmlWriterSettings);
				xmlWriter.WriteStartDocument(standalone: true);
				xmlWriter.WriteStartElement("configuration");
				xmlWriter.WriteStartElement("system.web");
				xmlWriter.WriteStartElement("authorization");
				xmlWriter.WriteStartElement("allow");
				xmlWriter.WriteAttributeString("users", "*");
				xmlWriter.Close();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668100467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A non-critical error occured while creating a web.config for static content.  The error will be ignored and unprovisioning will continue.  Some static content such as images or scripts may be inaccessible, especially in forms/claims authentication modes.  Create a new web.config file with an authorization node allowing all users to bypass this error. {0}", ex.ToString());
			}
		}
	}

	internal static void EnsureAnonymousAuthorizationSettings(string siteName)
	{
		ULS.SendTraceTag(1731343154u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Ensuring the anonymous authorization settings are configured for site: {0}.", siteName);
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			bool flag = false;
			Configuration webConfiguration = manager.GetWebConfiguration(siteName, "/");
			string[] array = s_AnonymousRootRequests;
			foreach (string text in array)
			{
				flag |= AuthorizeEveryone(webConfiguration, text.Substring("/".Length));
			}
			Configuration webConfiguration2 = manager.GetWebConfiguration(siteName, "/_vti_bin/");
			string[] array2 = s_AnonymousVtiBinRequests;
			foreach (string text2 in array2)
			{
				flag |= AuthorizeEveryone(webConfiguration2, text2.Substring("/_vti_bin/".Length));
			}
			Configuration webConfiguration3 = manager.GetWebConfiguration(siteName, "/_layouts/");
			string[] array3 = s_AnonymousLayoutsRequests;
			foreach (string text3 in array3)
			{
				flag |= AuthorizeEveryone(webConfiguration3, text3.Substring("/_layouts/".Length));
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("16\\template\\layouts"));
			if (directoryInfo.Exists)
			{
				FileInfo[] files = directoryInfo.GetFiles("*.js");
				foreach (FileInfo fileInfo in files)
				{
					flag |= AuthorizeEveryone(webConfiguration3, fileInfo.Name);
				}
			}
			return flag;
		});
	}

	private static bool AuthorizeEveryone(Configuration webConfig, string location)
	{
		ConfigurationSection section = webConfig.GetSection("system.web/authorization", location);
		ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
		if (((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Count > 0)
		{
			ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)[0];
			if (string.Equals(val.ElementTagName, "allow", StringComparison.OrdinalIgnoreCase) && string.Equals(val.Attributes["users"].Value as string, "*", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		ConfigurationElement val2 = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("allow");
		val2.Attributes["users"].Value = "*";
		((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).AddAt(0, val2);
		return true;
	}

	private static void DeleteStaticVirtualDirectories(SPIisWebSite site)
	{
		ULS.SendTraceTag(1668100468u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting applications for static content under {0}.", site.ServerComment);
		try
		{
			DeleteVirtualDirectories(site, DiscoverLcidNamedDirectories().ToArray());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1668100469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The following error happened while deleting the application.  This non-critical error will be ignored and unprovisioning will continue: {0}", ex.ToString());
		}
	}

	private static List<VirtualDirectorySettings> DiscoverLcidNamedDirectories()
	{
		List<VirtualDirectorySettings> list = new List<VirtualDirectorySettings>();
		DirectoryInfo directoryInfo = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("16\\template\\layouts"));
		if (directoryInfo.Exists)
		{
			ULS.SendTraceTag(1668100470u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning {0} for subdirectories that look like lcids.", directoryInfo.FullName);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				string name = directoryInfo2.Name;
				if (int.TryParse(name, out var result))
				{
					ULS.SendTraceTag(1668100471u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found {0}.  This will be made into an application.", result);
					list.Add(new VirtualDirectorySettings
					{
						VirtualDirectoryPath = "/_layouts/15/" + name,
						Url = "_layouts/15/" + name,
						SetupPath = "16\\template\\layouts\\" + name,
						AccessFlags = AccessFlags.MD_ACCESS_READ,
						AllowAnonymousAccess = true,
						InheritParentAuthorizationFlags = false
					});
				}
			}
		}
		DirectoryInfo directoryInfo3 = new DirectoryInfo(SPAdministrationServiceUtilities.GetRootSetupPath("14\\template\\layouts"));
		if (directoryInfo3.Exists)
		{
			ULS.SendTraceTag(561674u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Scanning {0} for subdirectories that look like lcids.", directoryInfo3.FullName);
			DirectoryInfo[] directories2 = directoryInfo3.GetDirectories();
			foreach (DirectoryInfo directoryInfo4 in directories2)
			{
				string name2 = directoryInfo4.Name;
				if (int.TryParse(name2, out var result2))
				{
					ULS.SendTraceTag(561675u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found {0}.  This will be made into an application.", result2);
					list.Add(new VirtualDirectorySettings
					{
						VirtualDirectoryPath = "/_layouts/" + name2,
						Url = "_layouts/" + name2,
						SetupPath = "14\\template\\layouts\\" + name2,
						AccessFlags = AccessFlags.MD_ACCESS_READ,
						AllowAnonymousAccess = true,
						InheritParentAuthorizationFlags = false
					});
				}
			}
		}
		return list;
	}

	private static void CreateVirtualDirectories(string serverComment, VirtualDirectorySettings[] virtualDirectories)
	{
		CreateVirtualDirectories(serverComment, virtualDirectories, null);
	}

	private static void CreateVirtualDirectories(string serverComment, VirtualDirectorySettings[] virtualDirectories, SPIisVirtualDirectory.AuthorizationFlags? additionalAuthorization)
	{
		if (virtualDirectories.Length == 0)
		{
			return;
		}
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
			Site val = manager.Sites[serverComment];
			Application val2 = val.Applications["/"];
			string physicalPath = val2.VirtualDirectories["/"].PhysicalPath;
			VirtualDirectorySettings[] array = virtualDirectories;
			foreach (VirtualDirectorySettings virtualDirectorySettings in array)
			{
				string physicalPath2 = virtualDirectorySettings.GetPhysicalPath(physicalPath);
				DirectoryInfo directoryInfo = new DirectoryInfo(physicalPath2);
				if (!directoryInfo.Exists)
				{
					Directory.CreateDirectory(physicalPath2);
				}
				Application val3 = val.Applications[virtualDirectorySettings.ApplicationPath];
				if (val3 == null)
				{
					if (!string.Equals(virtualDirectorySettings.VirtualDirectoryPath, "/", StringComparison.OrdinalIgnoreCase))
					{
						throw new NotSupportedException();
					}
					ULS.SendTraceTag(959866488u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Creating a new application for the virtual directory.");
					val3 = val.Applications.Add(virtualDirectorySettings.ApplicationPath, physicalPath2);
					if (string.IsNullOrEmpty(virtualDirectorySettings.ApplicationPoolName))
					{
						val3.ApplicationPoolName = val2.ApplicationPoolName;
					}
					else
					{
						val3.ApplicationPoolName = virtualDirectorySettings.ApplicationPoolName;
					}
				}
				else
				{
					VirtualDirectory val4 = val3.VirtualDirectories[virtualDirectorySettings.VirtualDirectoryPath];
					if (val4 == null)
					{
						ULS.SendTraceTag(959866485u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Creating the virtual directory {0} ({1}).", virtualDirectorySettings.Url, physicalPath2);
						val3.VirtualDirectories.Add(virtualDirectorySettings.VirtualDirectoryPath, physicalPath2);
					}
					else
					{
						val4.PhysicalPath = physicalPath2;
					}
				}
				string location = virtualDirectorySettings.GetLocation(serverComment);
				ULS.SendTraceTag(959866487u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting the virtual directory access flags to {0}.", (int)virtualDirectorySettings.AccessFlags);
				SetAccessPolicy(applicationHostConfiguration, location, virtualDirectorySettings.AccessFlags);
				if (!virtualDirectorySettings.InheritParentAuthorizationFlags)
				{
					ULS.SendTraceTag(963864951u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Configuring the virtual directory to specific access.");
					SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = (SPIisVirtualDirectory.AuthorizationFlags)0;
					if (additionalAuthorization.HasValue)
					{
						authorizationFlags |= additionalAuthorization.Value;
					}
					SetAuthFlags(applicationHostConfiguration, location, authorizationFlags);
				}
				if (virtualDirectorySettings.AllowAnonymousAccess)
				{
					ULS.SendTraceTag(959866490u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Configuring the virtual directory to allow anonymous access.");
					SetAuthentication(applicationHostConfiguration, location, "anonymousAuthentication", isEnabled: true);
				}
				ULS.SendTraceTag(959866672u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Configuring the virtual directory content expiration.");
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent", location);
				ConfigurationElement childElement = ((ConfigurationElement)section).GetChildElement("clientCache");
				childElement.SetAttributeValue("cacheControlMode", (object)"UseMaxAge");
				childElement.SetAttributeValue("cacheControlMaxAge", (object)new TimeSpan(365, 0, 0, 0));
			}
			return true;
		});
	}

	private static void SetAuthFlags(Configuration appconfig, string location, SPIisVirtualDirectory.AuthorizationFlags authFlags)
	{
		SetAuthentication(appconfig, location, "anonymousAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.Anonymous & authFlags) != 0);
		SetAuthentication(appconfig, location, "basicAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.Basic & authFlags) != 0);
		SetAuthentication(appconfig, location, "windowsAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.NTLM & authFlags) != 0);
		SetAuthentication(appconfig, location, "digestAuthentication", (SPIisVirtualDirectory.AuthorizationFlags.MD5 & authFlags) != 0);
		if ((SPIisVirtualDirectory.AuthorizationFlags.Passport & authFlags) != 0)
		{
			ULS.SendTraceTag(1701995833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Passport authentication is no longer supported, use ADFS instead. Location: {0}", location);
		}
	}

	private static void SetAuthentication(Configuration appConfig, string location, string authenticationName, bool isEnabled)
	{
		ConfigurationSection section = appConfig.GetSection("system.webServer/security/authentication/" + authenticationName, location);
		((ConfigurationElement)section).SetAttributeValue("enabled", (object)isEnabled);
	}

	private static void SetAccessPolicy(Configuration appConfig, string location, AccessFlags accessFlags)
	{
		string text = string.Empty;
		if ((accessFlags & AccessFlags.MD_ACCESS_READ) != 0)
		{
			text = "Read";
		}
		if ((accessFlags & AccessFlags.MD_ACCESS_EXECUTE) != 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ", ";
			}
			text += "Execute";
		}
		if ((accessFlags & AccessFlags.MD_ACCESS_SCRIPT) != 0)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ", ";
			}
			text += "Script";
		}
		ConfigurationSection section = appConfig.GetSection("system.webServer/handlers", location);
		((ConfigurationElement)section).SetAttributeValue("accessPolicy", (object)text);
	}

	internal static void DeleteVirtualDirectories(SPIisWebSite site, VirtualDirectorySettings[] virtualDirectories)
	{
		using SPIisVirtualDirectory parent = site.RootVirtualDirectory;
		foreach (VirtualDirectorySettings virtualDirectorySettings in virtualDirectories)
		{
			using SPIisVirtualDirectory sPIisVirtualDirectory = new SPIisVirtualDirectory(parent, virtualDirectorySettings.Url);
			sPIisVirtualDirectory.Unprovision();
		}
	}

	private static void StopSitesWithMatchingBindings(SPIisSettings settings)
	{
		int instanceId;
		foreach (SPServerBinding serverBinding in settings.ServerBindings)
		{
			string text = serverBinding.HostHeader;
			bool requireHighMatchLevel = true;
			if (string.IsNullOrEmpty(text))
			{
				text = Environment.MachineName;
				requireHighMatchLevel = false;
			}
			UriBuilder uriBuilder = new UriBuilder("http", text, serverBinding.Port);
			if (SPIisWebSite.Lookup(uriBuilder.Uri, requireHighMatchLevel, out instanceId))
			{
				using SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
				ULS.SendTraceTag(959866673u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Stopping existing IIS Site {0} because its bindings match another site.", instanceId);
				sPIisWebSite.Stop();
			}
		}
		foreach (SPSecureBinding secureBinding in settings.SecureBindings)
		{
			string text2 = secureBinding.HostHeader;
			bool requireHighMatchLevel2 = true;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = Environment.MachineName;
				requireHighMatchLevel2 = false;
			}
			UriBuilder uriBuilder2 = new UriBuilder("https", text2, secureBinding.Port);
			if (SPIisWebSite.Lookup(uriBuilder2.Uri, requireHighMatchLevel2, out instanceId))
			{
				using SPIisWebSite sPIisWebSite2 = new SPIisWebSite(instanceId);
				ULS.SendTraceTag(959866674u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Stopping existing IIS Site {0} because its bindings match another site.", instanceId);
				sPIisWebSite2.Stop();
			}
		}
	}

	internal static Version GetVersionOnIisWebSite(int iisInstanceId)
	{
		Version result = null;
		DirectoryInfo rootVirtualDirectoryPhysicalPath;
		using (SPIisWebSite sPIisWebSite = new SPIisWebSite(iisInstanceId))
		{
			if (sPIisWebSite.CurrentSite == null)
			{
				return null;
			}
			rootVirtualDirectoryPhysicalPath = sPIisWebSite.GetRootVirtualDirectoryPhysicalPath();
		}
		if (rootVirtualDirectoryPhysicalPath == null || !rootVirtualDirectoryPhysicalPath.Exists)
		{
			return null;
		}
		FileInfo fileInfo = new FileInfo(rootVirtualDirectoryPhysicalPath.FullName + "\\_vti_pvt\\service.cnf");
		if (!fileInfo.Exists)
		{
			return result;
		}
		using (StreamReader streamReader = fileInfo.OpenText())
		{
			streamReader.ReadLine();
			string text = streamReader.ReadLine();
			if (text == null || text.Length <= 23)
			{
				return result;
			}
			string version = text.Substring(23);
			try
			{
				result = new Version(version);
			}
			catch (FormatException)
			{
			}
		}
		return result;
	}

	internal static Version GetBuildVersionOnIisWebSite(int iisInstanceId)
	{
		Version result = null;
		DirectoryInfo rootVirtualDirectoryPhysicalPath;
		using (SPIisWebSite sPIisWebSite = new SPIisWebSite(iisInstanceId))
		{
			if (sPIisWebSite == null)
			{
				return null;
			}
			rootVirtualDirectoryPhysicalPath = sPIisWebSite.GetRootVirtualDirectoryPhysicalPath();
		}
		if (rootVirtualDirectoryPhysicalPath == null || !rootVirtualDirectoryPhysicalPath.Exists)
		{
			return null;
		}
		FileInfo fileInfo = new FileInfo(rootVirtualDirectoryPhysicalPath.FullName + "\\_vti_pvt\\buildversion.cnf");
		if (!fileInfo.Exists)
		{
			return GetVersionOnIisWebSite(iisInstanceId);
		}
		using (StreamReader streamReader = fileInfo.OpenText())
		{
			streamReader.ReadLine();
			string text = streamReader.ReadLine();
			if (text == null || text.Length <= 20)
			{
				return result;
			}
			string version = text.Substring(20);
			try
			{
				result = new Version(version);
			}
			catch (FormatException)
			{
			}
		}
		return result;
	}

	private static void ApplySettingsToSite(SPIisWebSite site, SPIisSettings settings, string applicationPoolName, bool adminWebApp)
	{
		if (adminWebApp)
		{
			ULS.SendTraceTag(37041542u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "adminWebApp is true {0}", new object[1] { settings.ServerComment }));
		}
		else
		{
			ULS.SendTraceTag(37041543u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "adminWebApp is false {0}", new object[1] { settings.ServerComment }));
		}
		if (adminWebApp || GetVersionOnIisWebSite(site.InstanceId) == null)
		{
			bool flag = false;
			bool flag2 = false;
			if (site.Exists)
			{
				if (site.ServerBindings.Length > 0 && settings.ServerBindings.Count > 0)
				{
					flag = site.ServerPorts[0] == settings.ServerBindings[0].Port;
				}
				if (site.SecureBindings.Length > 0 && settings.SecureBindings.Count > 0)
				{
					flag2 = site.SecurePorts[0] == settings.SecureBindings[0].Port;
				}
			}
			if (!flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				if (site.Exists && !adminWebApp)
				{
					string[] serverBindings = site.ServerBindings;
					string[] array = serverBindings;
					foreach (string key in array)
					{
						dictionary[key] = null;
					}
				}
				foreach (SPServerBinding serverBinding in settings.ServerBindings)
				{
					dictionary[string.Format(CultureInfo.InvariantCulture, ":{0}:{1}", new object[2] { serverBinding.Port, serverBinding.HostHeader })] = null;
				}
				string[] array2 = new string[dictionary.Count];
				dictionary.Keys.CopyTo(array2, 0);
				site.ServerBindings = array2;
			}
			if (!flag2)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				if (!adminWebApp)
				{
					string[] secureBindings = site.SecureBindings;
					string[] array3 = secureBindings;
					foreach (string key2 in array3)
					{
						dictionary2[key2] = null;
					}
				}
				foreach (SPSecureBinding secureBinding in settings.SecureBindings)
				{
					dictionary2[string.Format(CultureInfo.InvariantCulture, ":{0}:{1}", new object[2] { secureBinding.Port, secureBinding.HostHeader })] = null;
				}
				string[] array4 = new string[dictionary2.Count];
				dictionary2.Keys.CopyTo(array4, 0);
				site.SecureBindings = array4;
			}
			if (!site.Exists || !flag || !flag2)
			{
				site.Update();
			}
		}
		using SPIisVirtualDirectory appVdir = site.RootVirtualDirectory;
		ApplySettingsToVirtualDirectory(appVdir, settings, applicationPoolName);
	}

	private static void ApplySettingsToVirtualDirectory(SPIisVirtualDirectory appVdir, SPIisSettings settings, string applicationPoolName)
	{
		appVdir.IsApplication = true;
		SPIisVirtualDirectory.AuthorizationFlags authorizationFlags = appVdir.AuthorizationProtocols & (SPIisVirtualDirectory.AuthorizationFlags.MD5 | SPIisVirtualDirectory.AuthorizationFlags.Passport);
		appVdir.AuthorizationProtocols = settings.AuthorizationFlags | authorizationFlags;
		appVdir.AccessFlags = AccessFlags.MD_ACCESS_READ | AccessFlags.MD_ACCESS_EXECUTE | AccessFlags.MD_ACCESS_SCRIPT;
		CreateDirectory(settings.Path, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
		appVdir.Path = settings.Path;
		appVdir.ApplicationPoolId = applicationPoolName;
		appVdir.Update();
	}

	internal static void AddCustomHeaders(SPIisVirtualDirectory virtualDirectory, bool enableClientIntegration)
	{
		List<string> list = new List<string>();
		string[] customHeaders = virtualDirectory.CustomHeaders;
		foreach (string text in customHeaders)
		{
			if (string.IsNullOrWhiteSpace(text.Split(":".ToCharArray(), 2)[1]))
			{
				if (text.StartsWith("X-Powered-By: ", StringComparison.OrdinalIgnoreCase))
				{
					list.Add("X-Powered-By: ASP.NET");
				}
			}
			else if (!text.StartsWith("MicrosoftSharePointTeamServices: ", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
		if (enableClientIntegration)
		{
			ULS.SendTraceTag(959866675u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Add the version {0} to the root of virtual directory {1}.", "MicrosoftSharePointTeamServices: " + CurrentBinaryVersion, virtualDirectory.ApplicationPoolId);
			list.Add("MicrosoftSharePointTeamServices: " + CurrentBinaryVersion);
		}
		virtualDirectory.CustomHeaders = list.ToArray();
	}

	public static void RemoveAspNetAsWildCardScriptMap(SPIisVirtualDirectory virtualDirectory, bool clearParentScriptMaps)
	{
		bool flag = false;
		List<string> list = new List<string>();
		string[] scriptMaps = virtualDirectory.ScriptMaps;
		foreach (string text in scriptMaps)
		{
			if (text.StartsWith("*,") && text.IndexOf(SPIisWebSite.ASPNET_ISAPI_DLL) != -1)
			{
				flag = true;
			}
			else if (!list.Contains(text))
			{
				list.Add(text);
			}
		}
		if (flag || clearParentScriptMaps)
		{
			virtualDirectory.ScriptMaps = list.ToArray();
		}
	}

	private static void SetAuthenticationProviders(SPIisVirtualDirectory vdir, bool disableKerberos)
	{
		string authenticationProviders = (disableKerberos ? "NTLM" : "Negotiate,NTLM");
		vdir.AuthenticationProviders = authenticationProviders;
	}

	internal static int RegisterAspNetClientFiles()
	{
		int result = 0;
		try
		{
			string runtimeDirectory = RuntimeEnvironment.GetRuntimeDirectory();
			string text = runtimeDirectory;
			if (!text.EndsWith("\\"))
			{
				text += "\\";
			}
			text += SPIisWebSite.ASPNETRegistrationTool;
			result = SPAdministrationServiceUtilities.RunCommand(text, " -c", new TimeSpan(0, 0, 90));
		}
		catch
		{
			ULS.SendTraceTag(959866676u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Asp.Net client files could not be registered.  This may be expected on some platforms.");
		}
		return result;
	}

	internal static void AddIsapiExtensionRestriction()
	{
		RemoveIsapiExtensionRestriction();
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/isapiCgiRestriction");
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			string[] array = s_WebServersExtensionPaths;
			foreach (string strSubdir in array)
			{
				string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath(strSubdir);
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("add");
				val["path"] = rootSetupPath;
				val["allowed"] = true;
				val["groupId"] = "Microsoft SharePoint Foundation 2010";
				val["description"] = "Microsoft SharePoint Foundation 2010";
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
			return true;
		});
	}

	internal static void RemoveIsapiExtensionRestriction()
	{
		RemoveIsapiExtensionRestriction("Microsoft SharePoint Foundation 2010");
	}

	internal static void RemoveIsapiExtensionRestriction(string sectionName)
	{
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/security/isapiCgiRestriction");
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			List<ConfigurationElement> list = new List<ConfigurationElement>((IEnumerable<ConfigurationElement>)collection);
			foreach (ConfigurationElement item in list)
			{
				string text = (string)item.GetAttributeValue("groupId");
				if (text.Equals(sectionName))
				{
					((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Remove(item);
				}
			}
			return true;
		});
	}

	internal static bool IsFileHashDifference(string path1, string path2)
	{
		using MD5 mD = MD5.Create();
		byte[] first = mD.ComputeHash(File.ReadAllBytes(path1));
		byte[] second = mD.ComputeHash(File.ReadAllBytes(path2));
		return !first.SequenceEqual(second);
	}

	internal static void CleanupWebConfig(SPIisVirtualDirectory vdir)
	{
		DirectoryInfo path = vdir.Path;
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path.FullName + "\\web.config");
		XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/system.web/httpHandlers");
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("remove[@path=\"*\"]");
			if (xmlNode2 is XmlElement)
			{
				xmlNode.RemoveChild(xmlNode2);
			}
			xmlNode2 = xmlNode.SelectSingleNode("add[@path=\"*\"]");
			if (xmlNode2 is XmlElement)
			{
				xmlNode.RemoveChild(xmlNode2);
			}
		}
		XmlNode xmlNode3 = xmlDocument.SelectSingleNode("configuration/system.web/httpModules");
		if (xmlNode3 != null)
		{
			XmlNode xmlNode4 = xmlNode3.SelectSingleNode("add[@name=\"SPRequest\"]");
			if (xmlNode4 is XmlElement)
			{
				xmlNode3.RemoveChild(xmlNode4);
			}
		}
		XmlNode xmlNode5 = xmlDocument.SelectSingleNode("configuration/configSections");
		if (xmlNode5 != null)
		{
			XmlNode xmlNode6 = xmlNode5.SelectSingleNode("sectionGroup[@name=\"SharePoint\"]");
			if (xmlNode6 is XmlElement)
			{
				xmlNode5.RemoveChild(xmlNode6);
			}
		}
		XmlNode xmlNode7 = xmlDocument.SelectSingleNode("configuration");
		if (xmlNode7 != null)
		{
			XmlNode xmlNode8 = xmlNode7.SelectSingleNode("SharePoint");
			if (xmlNode8 is XmlElement)
			{
				xmlNode7.RemoveChild(xmlNode8);
			}
		}
		xmlDocument.Save(path.FullName + "\\web.config");
	}

	private static bool IsNtfs(DirectoryInfo path)
	{
		StringBuilder stringBuilder = new StringBuilder(80);
		uint lpVolumeSerialNumber = 0u;
		uint lpMaximumComponentLength = 0u;
		SPKernel32.FileSystemFlags lpFileSystemFlags = (SPKernel32.FileSystemFlags)0u;
		StringBuilder stringBuilder2 = new StringBuilder(80);
		SPKernel32.GetVolumeInformation(path.Root.ToString(), stringBuilder, stringBuilder.Capacity, ref lpVolumeSerialNumber, ref lpMaximumComponentLength, ref lpFileSystemFlags, stringBuilder2, stringBuilder2.Capacity);
		return (lpFileSystemFlags & SPKernel32.FileSystemFlags.FILE_PERSISTENT_ACLS) != 0;
	}
}
