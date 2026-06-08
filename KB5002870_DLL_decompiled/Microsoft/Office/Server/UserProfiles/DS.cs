using System;
using System.Collections;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.Protocols;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Server.UserProfiles;

internal class DS
{
	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal class DSNativeMethods
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct DOMAIN_CONTROLLER_INFO
		{
			public string DomainControllerName;

			public string DomainControllerAddress;

			public uint DomainControllerAddressType;

			public GUID DomainGuid;

			public string DomainName;

			public string DnsForestName;

			public uint Flags;

			public string DcSiteName;

			public string ClientSiteName;
		}

		public struct GUID
		{
			public uint Data1;

			public ushort Data2;

			public ushort Data3;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public byte[] Data4;
		}

		public const uint DNS_ERROR_RCODE_NAME_ERROR = 9003u;

		public const uint DS_AVOID_SELF = 16384u;

		public const uint DS_BACKGROUND_ONLY = 256u;

		public const uint DS_DIRECTORY_SERVICE_PREFERRED = 32u;

		public const uint DS_DIRECTORY_SERVICE_REQUIRED = 16u;

		public const uint DS_FORCE_REDISCOVERY = 1u;

		public const uint DS_GC_SERVER_REQUIRED = 64u;

		public const uint DS_GOOD_TIMESERV_PREFERRED = 8192u;

		public const uint DS_IP_REQUIRED = 512u;

		public const uint DS_IS_DNS_NAME = 131072u;

		public const uint DS_IS_FLAT_NAME = 65536u;

		public const uint DS_KDC_REQUIRED = 1024u;

		public const uint DS_NOTIFY_AFTER_SITE_RECORDS = 2u;

		public const uint DS_ONLY_DO_SITE_NAME = 1u;

		public const uint DS_ONLY_LDAP_NEEDED = 32768u;

		public const uint DS_PDC_REQUIRED = 128u;

		public const uint DS_RETURN_DNS_NAME = 1073741824u;

		public const uint DS_RETURN_FLAT_NAME = 2147483648u;

		public const uint DS_TIMESERV_REQUIRED = 2048u;

		public const uint DS_WRITABLE_REQUIRED = 4096u;

		public const uint ERROR_DS_GC_NOT_AVAILABLE = 8217u;

		public const uint ERROR_FILEMARK_DETECTED = 1101u;

		public const uint ERROR_NO_MORE_ITEMS = 259u;

		[DllImport("dummy")]
		public static extern int DsGetDcNameW(string ComputerName, string DomainName, IntPtr DomainGUID, string SiteName, uint Flags, out IntPtr DomainControllerInfo);

		[DllImport("dummy")]
		public static extern int NetApiBufferFree(IntPtr Buffer);

		[DllImport("dummy")]
		public static extern int DsGetDcOpen(string DnsName, uint OptionFlags, string SiteName, IntPtr DomainGuid, string DnsForestName, uint DcFlags, out IntPtr RetGetDcContext);

		[DllImport("dummy")]
		public static extern void DsGetDcClose(IntPtr GetDcContextHandle);

		[DllImport("dummy")]
		public static extern int DsGetDcNext(IntPtr GetDcContextHandle, out IntPtr SockAddressCount, out IntPtr SockAddresses, out IntPtr DnsHostName);
	}

	public const int DEFAULT_LDAP_PORT = 389;

	public const int DEFAULT_PAGESIZE = 10;

	public const int DEFAULT_TIMEOUT = 120;

	public const string SchemaDisplayName = "lDAPDisplayName";

	public static string GetLDAPURL(string server, int port, string pathDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string EncodeDistinguishedNameForLDAPString(string strDistinguishedName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetCurrentDomainName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetFirstNamingAttribute(string DN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetRootDSEEntry(string entryName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static AuthenticationTypes GetDSAuth(bool isAD, bool useSSL)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static string GetRootNamingContext(string server, int port)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static string GetServerRootDSEEntry(string strServer, string entryName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static string GetServerDNS(string serverDN)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static DSNativeMethods.DOMAIN_CONTROLLER_INFO GetDomainControllerInfo(string strDomain)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetDCName(string strDomain)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetDomainDNSName(string strDomain)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Array EnumerateDCs(string strDomain)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Security.SecurityContext getRevertedSecurityContextIfUnderWebContext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool getPropertyDefinition(object SchemaContainer, string propertyName, ref Microsoft.Office.Server.UserProfiles.ImportAttribute propertyDefinition)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void GetAttributesForClassFromAbstractSchema(DirectoryEntry objAbstractSchemaDE, ref SortedList attributes, ref Hashtable ldapPropertyDefinitions)
	{
	}

	internal static ResultPropertyCollection GetUserPropCollectionByAccountName(string strAccountName, UserFormat unt)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static ResultPropertyCollection GetUserPropCollectionBySID(byte[] rgbySID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool QueryADForFirstResult(DirectoryEntry searchRoot, string query, string[] wantedProperties, out ResultPropertyCollection entityProperties)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static bool SearchAD(DirectoryEntry searchRoot, string query, string[] wantedProperties, TimeSpan timeout, int maxResults, bool sort, string sortByPropertyName, out IList<ResultPropertyCollection> foundEntities)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool TryGetBinaryAttributeValue(SearchResultEntry adEntry, string attributeName, out byte[] value, bool ignoreEmptyValue = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool TryGetStringAttributeValue(SearchResultEntry adEntry, string attributeName, out string value, bool ignoreEmptyValue = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static byte[] GetSID(string strAccountName, UserFormat unt)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetAccountName(byte[] rgbySID, UserFormat unt)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static byte[] GetSID(ResultPropertyCollection propcol)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetAccountName(ResultPropertyCollection propcol, UserFormat unt)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static string GetProp(ResultPropertyCollection propcol, string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static string[] GetPropValues(ResultPropertyCollection propcol, string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static T GetFirstPropValue<T>(ResultPropertyCollection propcol, string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static T[] GetAllPropValues<T>(ResultPropertyCollection propcol, string propName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ProcessPreferredName(string strPreferredName, string strAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static char[] GetAccountDelimiters()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
