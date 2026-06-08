using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

[SuppressUnmanagedCodeSecurity]
internal class UnsafeNativeMethods
{
	internal enum NET_API_STATUS
	{
		NERR_Success = 0,
		ERROR_ACCESS_DENIED = 5,
		ERROR_NONE_MAPPED = 1332,
		ERROR_NO_SUCH_MEMBER = 1387,
		ERROR_MEMBER_NOT_IN_ALIAS = 1377,
		ERROR_MEMBER_IN_ALIAS = 1378,
		ERROR_INVALID_MEMBER = 1388,
		ERROR_NO_SUCH_ALIAS = 1376,
		ERROR_ALIAS_EXISTS = 1379,
		NERR_BASE = 2100,
		NERR_UnknownDevDir = 2116,
		NERR_RedirectedPath = 2117,
		NERR_DuplicateShare = 2118,
		NERR_GroupNotFound = 2220,
		NERR_UserNotFound = 2221,
		NERR_NotPrimary = 2226,
		NERR_SpeGroupOp = 2234,
		NERR_UserInGroup = 2236,
		NERR_NetNameNotFound = 2310,
		NERR_InvalidComputer = 2351
	}

	private struct LOCALGROUP_MEMBERS_INFO_3
	{
		internal IntPtr lgrmi3_domainandname;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal class CRYPTPROTECT_PROMPTSTRUCT
	{
		internal int cbSize = Marshal.SizeOf(typeof(CRYPTPROTECT_PROMPTSTRUCT));

		internal int dwPromptFlags;

		internal IntPtr hwndApp = NullPtr;

		internal string szPrompt;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct DATA_BLOB
	{
		internal int cbData;

		internal IntPtr pbData;
	}

	internal enum DBTYPEENUM : ushort
	{
		DBTYPE_EMPTY = 0,
		DBTYPE_NULL = 1,
		DBTYPE_I2 = 2,
		DBTYPE_I4 = 3,
		DBTYPE_R4 = 4,
		DBTYPE_R8 = 5,
		DBTYPE_CY = 6,
		DBTYPE_DATE = 7,
		DBTYPE_BSTR = 8,
		DBTYPE_IDISPATCH = 9,
		DBTYPE_ERROR = 10,
		DBTYPE_BOOL = 11,
		DBTYPE_VARIANT = 12,
		DBTYPE_IUNKNOWN = 13,
		DBTYPE_DECIMAL = 14,
		DBTYPE_UI1 = 17,
		DBTYPE_ARRAY = 8192,
		DBTYPE_BYREF = 16384,
		DBTYPE_I1 = 16,
		DBTYPE_UI2 = 18,
		DBTYPE_UI4 = 19,
		DBTYPE_I8 = 20,
		DBTYPE_UI8 = 21,
		DBTYPE_GUID = 72,
		DBTYPE_VECTOR = 4096,
		DBTYPE_RESERVED = 32768,
		DBTYPE_BYTES = 128,
		DBTYPE_STR = 129,
		DBTYPE_WSTR = 130,
		DBTYPE_NUMERIC = 131,
		DBTYPE_UDT = 132,
		DBTYPE_DBDATE = 133,
		DBTYPE_DBTIME = 134,
		DBTYPE_DBTIMESTAMP = 135
	}

	[Flags]
	internal enum _SCHEMAPROPFLAGS : uint
	{
		Schma_Indexable = 0x100u,
		Schma_Retrievable = 0x200u,
		Schma_Scoped = 0x400u
	}

	internal enum _SCHEMA_RESTRICTION_LENGTH : uint
	{
		SchmaDefaultMaxIndexedStringLengthInWChars = 64u,
		SchmaDefaultMaxNonIndexedStringLengthInWChars = 4000u,
		SchmaDefaultMaxRetrievalLengthInWChars = 65536u,
		SchmaDefaultDecimalPlaces = 4u,
		SchmaMaxDecimalPlaces = 15u
	}

	internal enum DBCOMMANDOPENUM : uint
	{
		DBOP_scalar_constant,
		DBOP_DEFAULT,
		DBOP_NULL,
		DBOP_bookmark_name,
		DBOP_catalog_name,
		DBOP_column_name,
		DBOP_schema_name,
		DBOP_outall_name,
		DBOP_qualifier_name,
		DBOP_qualified_column_name,
		DBOP_table_name,
		DBOP_nested_table_name,
		DBOP_nested_column_name,
		DBOP_row,
		DBOP_table,
		DBOP_sort,
		DBOP_distinct,
		DBOP_distinct_order_preserving,
		DBOP_alias,
		DBOP_cross_join,
		DBOP_union_join,
		DBOP_inner_join,
		DBOP_left_semi_join,
		DBOP_right_semi_join,
		DBOP_left_anti_semi_join,
		DBOP_right_anti_semi_join,
		DBOP_left_outer_join,
		DBOP_right_outer_join,
		DBOP_full_outer_join,
		DBOP_natural_join,
		DBOP_natural_left_outer_join,
		DBOP_natural_right_outer_join,
		DBOP_natural_full_outer_join,
		DBOP_set_intersection,
		DBOP_set_union,
		DBOP_set_left_difference,
		DBOP_set_right_difference,
		DBOP_set_anti_difference,
		DBOP_bag_intersection,
		DBOP_bag_union,
		DBOP_bag_left_difference,
		DBOP_bag_right_difference,
		DBOP_bag_anti_difference,
		DBOP_division,
		DBOP_relative_sampling,
		DBOP_absolute_sampling,
		DBOP_transitive_closure,
		DBOP_recursive_union,
		DBOP_aggregate,
		DBOP_remote_table,
		DBOP_select,
		DBOP_order_preserving_select,
		DBOP_project,
		DBOP_project_order_preserving,
		DBOP_top,
		DBOP_top_percent,
		DBOP_top_plus_ties,
		DBOP_top_percent_plus_ties,
		DBOP_rank,
		DBOP_rank_ties_equally,
		DBOP_rank_ties_equally_and_skip,
		DBOP_navigate,
		DBOP_nesting,
		DBOP_unnesting,
		DBOP_nested_apply,
		DBOP_cross_tab,
		DBOP_is_NULL,
		DBOP_is_NOT_NULL,
		DBOP_equal,
		DBOP_not_equal,
		DBOP_less,
		DBOP_less_equal,
		DBOP_greater,
		DBOP_greater_equal,
		DBOP_equal_all,
		DBOP_not_equal_all,
		DBOP_less_all,
		DBOP_less_equal_all,
		DBOP_greater_all,
		DBOP_greater_equal_all,
		DBOP_equal_any,
		DBOP_not_equal_any,
		DBOP_less_any,
		DBOP_less_equal_any,
		DBOP_greater_any,
		DBOP_greater_equal_any,
		DBOP_anybits,
		DBOP_allbits,
		DBOP_anybits_any,
		DBOP_allbits_any,
		DBOP_anybits_all,
		DBOP_allbits_all,
		DBOP_between,
		DBOP_between_unordered,
		DBOP_match,
		DBOP_match_unique,
		DBOP_match_partial,
		DBOP_match_partial_unique,
		DBOP_match_full,
		DBOP_match_full_unique,
		DBOP_scalar_parameter,
		DBOP_scalar_function,
		DBOP_plus,
		DBOP_minus,
		DBOP_times,
		DBOP_over,
		DBOP_div,
		DBOP_modulo,
		DBOP_power,
		DBOP_like,
		DBOP_sounds_like,
		DBOP_like_any,
		DBOP_like_all,
		DBOP_is_INVALID,
		DBOP_is_TRUE,
		DBOP_is_FALSE,
		DBOP_and,
		DBOP_or,
		DBOP_xor,
		DBOP_equivalent,
		DBOP_not,
		DBOP_implies,
		DBOP_overlaps,
		DBOP_case_condition,
		DBOP_case_value,
		DBOP_nullif,
		DBOP_cast,
		DBOP_coalesce,
		DBOP_position,
		DBOP_extract,
		DBOP_char_length,
		DBOP_octet_length,
		DBOP_bit_length,
		DBOP_substring,
		DBOP_upper,
		DBOP_lower,
		DBOP_trim,
		DBOP_translate,
		DBOP_convert,
		DBOP_string_concat,
		DBOP_current_date,
		DBOP_current_time,
		DBOP_current_timestamp,
		DBOP_content_select,
		DBOP_content,
		DBOP_content_freetext,
		DBOP_content_proximity,
		DBOP_content_vector_or,
		DBOP_delete,
		DBOP_update,
		DBOP_insert,
		DBOP_min,
		DBOP_max,
		DBOP_count,
		DBOP_sum,
		DBOP_avg,
		DBOP_any_sample,
		DBOP_stddev,
		DBOP_stddev_pop,
		DBOP_var,
		DBOP_var_pop,
		DBOP_first,
		DBOP_last,
		DBOP_in,
		DBOP_exists,
		DBOP_unique,
		DBOP_subset,
		DBOP_proper_subset,
		DBOP_superset,
		DBOP_proper_superset,
		DBOP_disjoint,
		DBOP_defined_by_GUID,
		DBOP_text_command,
		DBOP_SQL_select,
		DBOP_prior_command_tree,
		DBOP_add_columns,
		DBOP_column_list_anchor,
		DBOP_column_list_element,
		DBOP_command_list_anchor,
		DBOP_command_list_element,
		DBOP_from_list_anchor,
		DBOP_from_list_element,
		DBOP_project_list_anchor,
		DBOP_project_list_element,
		DBOP_row_list_anchor,
		DBOP_row_list_element,
		DBOP_scalar_list_anchor,
		DBOP_scalar_list_element,
		DBOP_set_list_anchor,
		DBOP_set_list_element,
		DBOP_sort_list_anchor,
		DBOP_sort_list_element,
		DBOP_alter_character_set,
		DBOP_alter_collation,
		DBOP_alter_domain,
		DBOP_alter_index,
		DBOP_alter_procedure,
		DBOP_alter_schema,
		DBOP_alter_table,
		DBOP_alter_trigger,
		DBOP_alter_view,
		DBOP_coldef_list_anchor,
		DBOP_coldef_list_element,
		DBOP_create_assertion,
		DBOP_create_character_set,
		DBOP_create_collation,
		DBOP_create_domain,
		DBOP_create_index,
		DBOP_create_procedure,
		DBOP_create_schema,
		DBOP_create_synonym,
		DBOP_create_table,
		DBOP_create_temporary_table,
		DBOP_create_translation,
		DBOP_create_trigger,
		DBOP_create_view,
		DBOP_drop_assertion,
		DBOP_drop_character_set,
		DBOP_drop_collation,
		DBOP_drop_domain,
		DBOP_drop_index,
		DBOP_drop_procedure,
		DBOP_drop_schema,
		DBOP_drop_synonym,
		DBOP_drop_table,
		DBOP_drop_translation,
		DBOP_drop_trigger,
		DBOP_drop_view,
		DBOP_foreign_key,
		DBOP_grant_privileges,
		DBOP_index_list_anchor,
		DBOP_index_list_element,
		DBOP_primary_key,
		DBOP_property_list_anchor,
		DBOP_property_list_element,
		DBOP_referenced_table,
		DBOP_rename_object,
		DBOP_revoke_privileges,
		DBOP_schema_authorization,
		DBOP_unique_key,
		DBOP_scope_list_anchor,
		DBOP_scope_list_element,
		DBOP_content_table
	}

	private const string AdvApi = "Advapi32.dll";

	private const string NetApi = "netapi32.dll";

	private const string Crypt = "crypt32.dll";

	private const string Kernel = "kernel32.dll";

	internal const int PromptOnProtect = 2;

	internal const int PromptOnUnprotect = 1;

	internal const int UIForbidden = 1;

	internal const int PromptStrong = 8;

	internal const int LocalMachine = 4;

	internal const int CredSync = 8;

	internal const int Audit = 16;

	internal const int NoRecovery = 32;

	internal const int VerifyProtection = 64;

	private const uint FACILITY_WIN32 = 7u;

	internal static IntPtr NullPtr = IntPtr.Zero;

	[DllImport("netapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern NET_API_STATUS NetApiBufferFree(IntPtr bufptr);

	[DllImport("netapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern NET_API_STATUS NetLocalGroupGetMembers(string serverName, string groupName, int level, ref IntPtr siPtr, int prefmaxlen, ref uint entriesread, ref uint totalEntries, IntPtr resumehandle);

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	internal static extern bool CryptProtectData(ref DATA_BLOB dataIn, string szDataDescr, IntPtr optionalEntropy, IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, ref DATA_BLOB pDataOut);

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	internal static extern bool CryptUnprotectData(ref DATA_BLOB dataIn, StringBuilder ppszDataDescr, IntPtr optionalEntropy, IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, ref DATA_BLOB pDataOut);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
	internal static extern IntPtr LocalFree(IntPtr hMem);

	[DllImport("kernel32.dll")]
	internal static extern uint GetLastError();

	internal static void UnencryptKey(byte[] data, string name, ref string strPassword)
	{
		DATA_BLOB dataIn = new DATA_BLOB
		{
			cbData = data.Length
		};
		try
		{
			dataIn.pbData = Marshal.AllocHGlobal(dataIn.cbData);
			Marshal.Copy(data, 0, dataIn.pbData, dataIn.cbData);
			DATA_BLOB pDataOut = default(DATA_BLOB);
			bool flag = CryptUnprotectData(ref dataIn, new StringBuilder(name), NullPtr, NullPtr, NullPtr, 5, ref pDataOut);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (flag)
			{
				strPassword = Marshal.PtrToStringUni(pDataOut.pbData, pDataOut.cbData / 2);
				for (int i = 0; i < pDataOut.cbData; i++)
				{
					Marshal.WriteByte(pDataOut.pbData, i, 0);
				}
				IntPtr intPtr = LocalFree(pDataOut.pbData);
				if (intPtr != IntPtr.Zero)
				{
					int lastWin32Error2 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1684891190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CryptUnprotectData - LocalFree failed with error {0}.", lastWin32Error2);
				}
			}
			else
			{
				ULS.SendTraceTag(1684891191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CryptUnprotectData failed with error {0}.", lastWin32Error);
			}
		}
		finally
		{
			if (dataIn.pbData != NullPtr)
			{
				Marshal.FreeHGlobal(dataIn.pbData);
			}
		}
	}

	internal static void EncryptKey(SecureString data, string desc, out byte[] cipherText)
	{
		cipherText = null;
		DATA_BLOB dataIn = new DATA_BLOB
		{
			cbData = data.Length * 2
		};
		DATA_BLOB pDataOut = default(DATA_BLOB);
		try
		{
			dataIn.pbData = Marshal.AllocHGlobal(dataIn.cbData);
			IntPtr ptr = Marshal.SecureStringToBSTR(data);
			for (int i = 0; i < dataIn.cbData; i++)
			{
				Marshal.WriteByte(dataIn.pbData, i, Marshal.ReadByte(ptr, i));
			}
			Marshal.FreeBSTR(ptr);
			bool flag = CryptProtectData(ref dataIn, desc, NullPtr, NullPtr, NullPtr, 1, ref pDataOut);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (flag)
			{
				cipherText = new byte[pDataOut.cbData];
				Marshal.Copy(pDataOut.pbData, cipherText, 0, pDataOut.cbData);
				IntPtr intPtr = LocalFree(pDataOut.pbData);
				if (intPtr != IntPtr.Zero)
				{
					int lastWin32Error2 = Marshal.GetLastWin32Error();
					ULS.SendTraceTag(1684891192u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CryptProtectData - LocalFree failed with error {0}.", lastWin32Error2);
				}
			}
			else
			{
				ULS.SendTraceTag(1684891193u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CryptProtectData failed with error {0}.", lastWin32Error);
			}
		}
		finally
		{
			if (dataIn.pbData != NullPtr)
			{
				Marshal.FreeHGlobal(dataIn.pbData);
			}
		}
	}

	internal static void NetLocalGroupGetMembers(string groupName)
	{
		IntPtr siPtr = IntPtr.Zero;
		uint entriesread = 0u;
		uint totalEntries = 0u;
		NET_API_STATUS nET_API_STATUS = NetLocalGroupGetMembers(null, groupName, 3, ref siPtr, -1, ref entriesread, ref totalEntries, IntPtr.Zero);
		Marshal.GetLastWin32Error();
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
		{
			uint num = HRESULT_FROM_WIN32(nET_API_STATUS);
			ULS.SendTraceTag(1684891440u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "NetLocalGroupGetMembers failed with error {0}.", num);
			return;
		}
		ULS.SendTraceTag(1684891441u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Group {0}...", "<PII groupName>");
		for (int i = 0; i < entriesread; i++)
		{
			ULS.SendTraceTag(1684891442u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Group {0}: {1}", "<PII groupName>", "<PII currentUserName>");
		}
		nET_API_STATUS = NetApiBufferFree(siPtr);
		Marshal.GetLastWin32Error();
		if (nET_API_STATUS != NET_API_STATUS.NERR_Success)
		{
			uint num2 = HRESULT_FROM_WIN32(nET_API_STATUS);
			ULS.SendTraceTag(1684891443u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "NetApiBufferFree failed with error {0}.", num2);
		}
	}

	internal static uint HRESULT_FROM_WIN32(NET_API_STATUS win32Error)
	{
		return (uint)((win32Error & (NET_API_STATUS)65535) | (NET_API_STATUS)458752 | (NET_API_STATUS)(-2147483648));
	}

	internal static void TraceLocalGroups()
	{
		if (!ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("Groups for process identity '", 500);
		stringBuilder.Append(WindowsIdentity.GetCurrent().Name);
		stringBuilder.Append("': ");
		foreach (IdentityReference group in WindowsIdentity.GetCurrent().Groups)
		{
			stringBuilder.Append("'");
			try
			{
				stringBuilder.Append(group.Translate(typeof(NTAccount)));
			}
			catch (IdentityNotMappedException)
			{
				stringBuilder.Append(group.Value);
			}
			stringBuilder.Append("', ");
		}
		ULS.SendTraceTag(1684891444u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}", stringBuilder);
		NetLocalGroupGetMembers("WSS_WPG");
		NetLocalGroupGetMembers("WSS_ADMIN_WPG");
	}
}
