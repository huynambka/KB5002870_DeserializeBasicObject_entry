using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Security;

[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
internal static class LdapNativeMethods
{
	internal static class AuthenticationConstants
	{
		internal const uint LDAP_AUTH_DIGEST = 16518u;

		internal const uint LDAP_AUTH_DPA = 8326u;

		internal const uint LDAP_AUTH_EXTERNAL = 166u;

		internal const uint LDAP_AUTH_MSN = 2182u;

		internal const uint LDAP_AUTH_NEGOTIATE = 1158u;

		internal const uint LDAP_AUTH_NTLM = 4230u;

		internal const uint LDAP_AUTH_OTHERKIND = 134u;

		internal const uint LDAP_AUTH_SICILY = 646u;

		internal const uint LDAP_AUTH_SIMPLE = 128u;

		internal const uint LDAP_AUTH_SSPI = 1158u;
	}

	internal enum LDAP_RETCODE
	{
		LDAP_ADMIN_LIMIT_EXCEEDED = 11,
		LDAP_AFFECTS_MULTIPLE_DSAS = 71,
		LDAP_ALIAS_DEREF_PROBLEM = 36,
		LDAP_ALIAS_PROBLEM = 33,
		LDAP_ALREADY_EXISTS = 68,
		LDAP_ATTRIBUTE_OR_VALUE_EXISTS = 20,
		LDAP_AUTH_METHOD_NOT_SUPPORTED = 7,
		LDAP_AUTH_UNKNOWN = 86,
		LDAP_BUSY = 51,
		LDAP_CLIENT_LOOP = 96,
		LDAP_COMPARE_FALSE = 5,
		LDAP_COMPARE_TRUE = 6,
		LDAP_CONFIDENTIALITY_REQUIRED = 13,
		LDAP_CONNECT_ERROR = 91,
		LDAP_CONSTRAINT_VIOLATION = 19,
		LDAP_CONTROL_NOT_FOUND = 93,
		LDAP_DECODING_ERROR = 84,
		LDAP_ENCODING_ERROR = 83,
		LDAP_FILTER_ERROR = 87,
		LDAP_INAPPROPRIATE_AUTH = 48,
		LDAP_INAPPROPRIATE_MATCHING = 18,
		LDAP_INSUFFICIENT_RIGHTS = 50,
		LDAP_INVALID_CREDENTIALS = 49,
		LDAP_INVALID_DN_SYNTAX = 34,
		LDAP_INVALID_SYNTAX = 21,
		LDAP_IS_LEAF = 35,
		LDAP_LOCAL_ERROR = 82,
		LDAP_LOOP_DETECT = 54,
		LDAP_MORE_RESULTS_TO_RETURN = 95,
		LDAP_NAMING_VIOLATION = 64,
		LDAP_NOT_ALLOWED_ON_NONLEAF = 66,
		LDAP_NOT_ALLOWED_ON_RDN = 67,
		LDAP_NOT_SUPPORTED = 92,
		LDAP_NO_MEMORY = 90,
		LDAP_NO_OBJECT_CLASS_MODS = 69,
		LDAP_NO_RESULTS_RETURNED = 94,
		LDAP_NO_SUCH_ATTRIBUTE = 16,
		LDAP_NO_SUCH_OBJECT = 32,
		LDAP_OBJECT_CLASS_VIOLATION = 65,
		LDAP_OFFSET_RANGE_ERROR = 61,
		LDAP_OPERATIONS_ERROR = 1,
		LDAP_OTHER = 80,
		LDAP_PARAM_ERROR = 89,
		LDAP_PARTIAL_RESULTS = 9,
		LDAP_PROTOCOL_ERROR = 2,
		LDAP_REFERRAL = 10,
		LDAP_REFERRAL_LIMIT_EXCEEDED = 97,
		LDAP_REFERRAL_V2 = 9,
		LDAP_RESULTS_TOO_LARGE = 70,
		LDAP_SASL_BIND_IN_PROGRESS = 14,
		LDAP_SERVER_DOWN = 81,
		LDAP_SIZELIMIT_EXCEEDED = 4,
		LDAP_SORT_CONTROL_MISSING = 60,
		LDAP_STRONG_AUTH_REQUIRED = 8,
		LDAP_SUCCESS = 0,
		LDAP_TIMELIMIT_EXCEEDED = 3,
		LDAP_TIMEOUT = 85,
		LDAP_UNAVAILABLE = 52,
		LDAP_UNAVAILABLE_CRIT_EXTENSION = 12,
		LDAP_UNDEFINED_TYPE = 17,
		LDAP_UNWILLING_TO_PERFORM = 53,
		LDAP_USER_CANCELLED = 88,
		LDAP_VIRTUAL_LIST_VIEW_ERROR = 76
	}

	internal static class Options
	{
		internal const int LDAP_OPT_API_FEATURE_INFO = 21;

		internal const int LDAP_OPT_API_INFO = 0;

		internal const int LDAP_OPT_CACHE_ENABLE = 15;

		internal const int LDAP_OPT_CACHE_FN_PTRS = 13;

		internal const int LDAP_OPT_CACHE_STRATEGY = 14;

		internal const int LDAP_OPT_DEREF = 2;

		internal const int LDAP_OPT_DESC = 1;

		internal const int LDAP_OPT_FAST_CONCURRENT_BIND = 65;

		internal const int LDAP_OPT_IO_FN_PTRS = 11;

		internal const int LDAP_OPT_OFF = 0;

		internal const int LDAP_OPT_ON = 1;

		internal const int LDAP_OPT_PROTOCOL_VERSION = 17;

		internal const int LDAP_OPT_REBIND_ARG = 7;

		internal const int LDAP_OPT_REBIND_FN = 6;

		internal const int LDAP_OPT_REFERRALS = 8;

		internal const int LDAP_OPT_REFERRAL_HOP_LIMIT = 16;

		internal const int LDAP_OPT_RESTART = 9;

		internal const int LDAP_OPT_SIZELIMIT = 3;

		internal const int LDAP_OPT_SSL = 10;

		internal const int LDAP_OPT_THREAD_FN_PTRS = 5;

		internal const int LDAP_OPT_TIMELIMIT = 4;

		internal const int LDAP_OPT_VERSION = 17;
	}

	internal static class SearchScopes
	{
		internal const uint LDAP_SCOPE_BASE = 0u;

		internal const uint LDAP_SCOPE_ONELEVEL = 1u;

		internal const uint LDAP_SCOPE_SUBTREE = 2u;
	}

	[DllImport("dummy")]
	internal static extern IntPtr ldap_sslinit(string hostName, uint port, int secureBit);

	[DllImport("dummy")]
	internal static extern IntPtr ldap_open(string hostName, uint port);

	[DllImport("dummy")]
	internal static extern uint ldap_connect(IntPtr ldapConnection, IntPtr timeout);

	[DllImport("dummy")]
	internal static extern uint ldap_bind_s(IntPtr ldapConnection, string dn, string password, uint authenticationMethod);

	[DllImport("dummy")]
	internal static extern uint ldap_set_option(IntPtr ldapConnection, int option, UIntPtr value);

	[DllImport("dummy")]
	internal static extern uint ldap_search_s(IntPtr ldapConnection, string dnBase, uint scope, string filter, string[] attributes, uint attributesOnlyBit, out IntPtr ldapMessage);

	[DllImport("dummy")]
	internal static extern IntPtr ldap_first_entry(IntPtr ldapConnection, IntPtr searchResult);

	[DllImport("dummy")]
	internal static extern IntPtr ldap_next_entry(IntPtr ldapConnection, IntPtr searchResult);

	[DllImport("dummy")]
	internal static extern IntPtr ldap_get_dn(IntPtr ldapConnection, IntPtr entry);

	[DllImport("dummy")]
	internal static extern void ldap_memfree(IntPtr pString);

	[DllImport("dummy")]
	internal static extern uint ldap_msgfree(IntPtr ldapMessage);

	[DllImport("dummy")]
	internal static extern uint ldap_value_free(IntPtr values);

	[DllImport("dummy")]
	internal static extern uint ldap_unbind(IntPtr ldapConnection);

	[DllImport("dummy")]
	internal static extern uint LdapGetLastError();
}
