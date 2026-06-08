using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037E5 RID: 14309
	[SuppressUnmanagedCodeSecurity]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal sealed class AdvApi
	{
		// Token: 0x0602111D RID: 135453 RVA: 0x00B7B83D File Offset: 0x00B79A3D
		private AdvApi()
		{
		}

		// Token: 0x0602111E RID: 135454 RVA: 0x00B7B848 File Offset: 0x00B79A48
		public static bool ConvertStringSidToSid(string strSid, out AdvApi.SID Sid)
		{
			IntPtr intPtr = (IntPtr)0;
			if (AdvApi.ConvertStringSidToSid(strSid, out intPtr))
			{
				Sid = (AdvApi.SID)Marshal.PtrToStructure(intPtr, typeof(AdvApi.SID));
				AdvApi.LocalFree(intPtr);
				return true;
			}
			Sid = default(AdvApi.SID);
			return false;
		}

		// Token: 0x0602111F RID: 135455 RVA: 0x00B7B894 File Offset: 0x00B79A94
		public static bool NetUserGetInfo(string servername, string username, int level, ref AdvApi._USER_INFO_10 info)
		{
			IntPtr intPtr;
			int num = AdvApi.NetUserGetInfo(servername, username, level, out intPtr);
			if (username.IndexOf('\\') > 0)
			{
				username = username.Substring(username.IndexOf('\\'));
			}
			AdvApi.NetUserGetInfo(servername, username, level, out intPtr);
			if (num == 0)
			{
				info = (AdvApi._USER_INFO_10)Marshal.PtrToStructure(intPtr, typeof(AdvApi._USER_INFO_10));
				return true;
			}
			return false;
		}

		// Token: 0x1700A7BF RID: 42943
		// (get) Token: 0x06021120 RID: 135456 RVA: 0x00B7B8F4 File Offset: 0x00B79AF4
		public static string str_EveryoneAccount
		{
			get
			{
				AdvApi.SID sid = default(AdvApi.SID);
				AdvApi.SID_IDENTIFIER_AUTHORITY sid_IDENTIFIER_AUTHORITY = default(AdvApi.SID_IDENTIFIER_AUTHORITY);
				sid_IDENTIFIER_AUTHORITY.Value = new byte[] { 0, 0, 0, 0, 0, 1 };
				int[] array = new int[15];
				sid.SubAuthority = array;
				sid.IdentifierAuthority = sid_IDENTIFIER_AUTHORITY;
				if (!AdvApi.InitializeSid(ref sid, ref sid_IDENTIFIER_AUTHORITY, 1))
				{
					return null;
				}
				sid.SubAuthority[0] = 0;
				StringBuilder stringBuilder = new StringBuilder(256);
				StringBuilder stringBuilder2 = new StringBuilder(256);
				int num = 256;
				int num2 = 256;
				AdvApi.SID_NAME_USE sid_NAME_USE = AdvApi.SID_NAME_USE.SidTypeUnknown;
				if (!AdvApi.LookupAccountSid(null, ref sid, stringBuilder, ref num, stringBuilder2, ref num2, ref sid_NAME_USE))
				{
					return null;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06021121 RID: 135457 RVA: 0x00B7B99C File Offset: 0x00B79B9C
		public static bool IsCurrentUserMemberOfLocalAdmin()
		{
			AdvApi.SID sid = default(AdvApi.SID);
			AdvApi.SID_IDENTIFIER_AUTHORITY sid_IDENTIFIER_AUTHORITY = default(AdvApi.SID_IDENTIFIER_AUTHORITY);
			bool flag = false;
			sid_IDENTIFIER_AUTHORITY.Value = new byte[] { 0, 0, 0, 0, 0, 5 };
			int[] array = new int[15];
			array[0] = 32;
			array[1] = 544;
			sid.SubAuthority = array;
			sid.IdentifierAuthority = sid_IDENTIFIER_AUTHORITY;
			if (!AdvApi.InitializeSid(ref sid, ref sid_IDENTIFIER_AUTHORITY, 2))
			{
				throw new Win32Exception();
			}
			IntPtr intPtr = new IntPtr(0);
			if (!AdvApi.IsValidSid(ref sid))
			{
				throw new Win32Exception();
			}
			if (!AdvApi.CheckTokenMembership(intPtr, ref sid, ref flag))
			{
				throw new Win32Exception();
			}
			return flag;
		}

		// Token: 0x1700A7C0 RID: 42944
		// (get) Token: 0x06021122 RID: 135458 RVA: 0x00B7BA38 File Offset: 0x00B79C38
		public static byte[] EveryoneSID
		{
			get
			{
				AdvApi.SID sid = default(AdvApi.SID);
				AdvApi.SID_IDENTIFIER_AUTHORITY sid_IDENTIFIER_AUTHORITY = default(AdvApi.SID_IDENTIFIER_AUTHORITY);
				sid_IDENTIFIER_AUTHORITY.Value = new byte[] { 0, 0, 0, 0, 0, 1 };
				int[] array = new int[15];
				sid.SubAuthority = array;
				sid.IdentifierAuthority = sid_IDENTIFIER_AUTHORITY;
				if (!AdvApi.InitializeSid(ref sid, ref sid_IDENTIFIER_AUTHORITY, 1))
				{
					return null;
				}
				sid.SubAuthority[0] = 0;
				if (!AdvApi.IsValidSid(ref sid))
				{
					return null;
				}
				int lengthSid = AdvApi.GetLengthSid(ref sid);
				byte[] array2 = new byte[lengthSid];
				if (array2 == null || lengthSid <= 8)
				{
					return null;
				}
				int num = 0;
				array2[num++] = sid.Revision;
				array2[num++] = sid.SubAuthorityCount;
				int num2 = 0;
				while (num2 < 6 && num < lengthSid)
				{
					array2[num++] = sid.IdentifierAuthority.Value[num2];
					num2++;
				}
				if (num2 < 6)
				{
					return null;
				}
				num2 = 0;
				while (num2 < (int)sid.SubAuthorityCount && num < lengthSid)
				{
					byte[] bytes = BitConverter.GetBytes(sid.SubAuthority[num2]);
					for (int i = 0; i < bytes.Length; i++)
					{
						array2[num++] = bytes[i];
					}
					num2++;
				}
				if (num2 < (int)sid.SubAuthorityCount)
				{
					return null;
				}
				return (byte[])array2.Clone();
			}
		}

		// Token: 0x06021123 RID: 135459 RVA: 0x00B7BB88 File Offset: 0x00B79D88
		internal static void LsaAddAccountRights(string accountName, string userRight)
		{
			if (accountName == null)
			{
				throw new ArgumentNullException("accountName");
			}
			if (userRight == null)
			{
				throw new ArgumentNullException("userRight");
			}
			byte[] array = AdvApi.LookupAccountName(accountName);
			LSA_OBJECT_ATTRIBUTES lsa_OBJECT_ATTRIBUTES = new LSA_OBJECT_ATTRIBUTES();
			IntPtr zero;
			NTSTATUS ntstatus = AdvApi.LsaOpenPolicy(null, lsa_OBJECT_ATTRIBUTES, PolicyAccessMask.POLICY_CREATE_ACCOUNT | PolicyAccessMask.POLICY_LOOKUP_NAMES, out zero);
			if (ntstatus == NTSTATUS.STATUS_SUCCESS)
			{
				try
				{
					LSA_UNICODE_STRING lsa_UNICODE_STRING = new LSA_UNICODE_STRING(userRight);
					ntstatus = AdvApi.LsaAddAccountRights(zero, array, lsa_UNICODE_STRING, 1U);
					if (ntstatus != NTSTATUS.STATUS_SUCCESS)
					{
						throw new Win32Exception(AdvApi.LsaNtStatusToWinError(ntstatus));
					}
					return;
				}
				finally
				{
					AdvApi.LsaClose(zero);
					zero = IntPtr.Zero;
				}
			}
			throw new Win32Exception(AdvApi.LsaNtStatusToWinError(ntstatus));
		}

		// Token: 0x06021124 RID: 135460 RVA: 0x00B7BC20 File Offset: 0x00B79E20
		internal static string LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE sidType)
		{
			int num = AdvApi.SECURITY_MAX_SID_SIZE * 8;
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			string text;
			try
			{
				if (!AdvApi.CreateWellKnownSid(sidType, IntPtr.Zero, intPtr, ref num))
				{
					throw new Win32Exception();
				}
				AdvApi.SID_NAME_USE sid_NAME_USE = AdvApi.SID_NAME_USE.SidTypeUnknown;
				int num2 = 256;
				StringBuilder stringBuilder = new StringBuilder(num2);
				int num3 = 256;
				StringBuilder stringBuilder2 = new StringBuilder(num3);
				if (!AdvApi.LookupAccountSid(null, intPtr, stringBuilder2, ref num3, stringBuilder, ref num2, ref sid_NAME_USE))
				{
					throw new Win32Exception();
				}
				text = stringBuilder + "\\" + stringBuilder2;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			return text;
		}

		// Token: 0x06021125 RID: 135461 RVA: 0x00B7BCC0 File Offset: 0x00B79EC0
		internal static string LookupAccountByStringSid(string sid)
		{
			IntPtr zero;
			if (AdvApi.ConvertStringSidToSid(sid, out zero))
			{
				try
				{
					AdvApi.SID_NAME_USE sid_NAME_USE = AdvApi.SID_NAME_USE.SidTypeUnknown;
					int num = 256;
					StringBuilder stringBuilder = new StringBuilder(num);
					int num2 = 256;
					StringBuilder stringBuilder2 = new StringBuilder(num2);
					if (AdvApi.LookupAccountSid(null, zero, stringBuilder2, ref num2, stringBuilder, ref num, ref sid_NAME_USE))
					{
						return stringBuilder + "\\" + stringBuilder2;
					}
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				finally
				{
					Kernel.LocalFree(zero);
					zero = IntPtr.Zero;
				}
			}
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}

		// Token: 0x06021126 RID: 135462 RVA: 0x00B7BD54 File Offset: 0x00B79F54
		internal static byte[] LookupAccountName(string accountName)
		{
			string text;
			return AdvApi.LookupAccountName(accountName, out text);
		}

		// Token: 0x06021127 RID: 135463 RVA: 0x00B7BD6C File Offset: 0x00B79F6C
		internal static string GetLoginFromAccountName(string accountName)
		{
			string text;
			AdvApi.LookupAccountName(accountName, out text);
			return text.TrimEnd(new char[0]) + "\\" + accountName.TrimStart(new char[0]);
		}

		// Token: 0x06021128 RID: 135464 RVA: 0x00B7BDA4 File Offset: 0x00B79FA4
		internal static byte[] LookupAccountName(string accountName, out string domainName)
		{
			AdvApi.SID_NAME_USE sid_NAME_USE;
			return AdvApi.LookupAccountName(accountName, out domainName, out sid_NAME_USE);
		}

		// Token: 0x06021129 RID: 135465 RVA: 0x00B7BDBC File Offset: 0x00B79FBC
		internal static byte[] LookupAccountName(string accountName, out string domainName, out AdvApi.SID_NAME_USE use)
		{
			if (accountName == null)
			{
				throw new ArgumentNullException("accountName");
			}
			int num = 64;
			int num2 = 64;
			StringBuilder stringBuilder = new StringBuilder(num2);
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			byte[] array;
			try
			{
				if (!AdvApi.LookupAccountName(null, accountName, intPtr, ref num, stringBuilder, ref num2, out use))
				{
					if (122 != Marshal.GetLastWin32Error())
					{
						throw new Win32Exception();
					}
					if (64 < num)
					{
						intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr(num));
					}
					if (64 < num2)
					{
						stringBuilder.EnsureCapacity(num2);
					}
					if (!AdvApi.LookupAccountName(null, accountName, intPtr, ref num, stringBuilder, ref num2, out use))
					{
						throw new Win32Exception();
					}
				}
				array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				domainName = stringBuilder.ToString();
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			return array;
		}

		// Token: 0x0602112A RID: 135466 RVA: 0x00B7BE80 File Offset: 0x00B7A080
		public static int GetUserNameEx(AdvApi.EXTENDED_NAME_FORMAT NameFormat, StringBuilder lpNameBuffer, ref ulong nSize)
		{
			int userNameEx = (int)AdvApi.NativeMethods.GetUserNameEx(NameFormat, lpNameBuffer, ref nSize);
			if (userNameEx == 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return userNameEx;
		}

		// Token: 0x0602112B RID: 135467 RVA: 0x00B7BEA8 File Offset: 0x00B7A0A8
		public static int DsBind(StringBuilder DomainController, StringBuilder DnsDomainName, out IntPtr hDS)
		{
			int num = AdvApi.NativeMethods.DsBind(DomainController, DnsDomainName, out hDS);
			if (num != 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return num;
		}

		// Token: 0x0602112C RID: 135468 RVA: 0x00B7BED0 File Offset: 0x00B7A0D0
		public static int DsUnBind(IntPtr hDS)
		{
			int num = AdvApi.NativeMethods.DsUnBind(hDS);
			if (num != 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return num;
		}

		// Token: 0x0602112D RID: 135469 RVA: 0x00B7BEF4 File Offset: 0x00B7A0F4
		public static int DsCrackNames(AdvApi.SafeDirectoryServiceHandle hDS, AdvApi.DS_NAME_FLAGS flags, AdvApi.DS_NAME_FORMAT formatOffered, AdvApi.DS_NAME_FORMAT formatDesired, int cNames, string[] rpNames, out IntPtr ppResult)
		{
			int num = AdvApi.NativeMethods.DsCrackNames(hDS, flags, formatOffered, formatDesired, cNames, rpNames, out ppResult);
			if (num != 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return num;
		}

		// Token: 0x0602112E RID: 135470 RVA: 0x00B7BF20 File Offset: 0x00B7A120
		public static void DsFreeNameResult(IntPtr pResult)
		{
			AdvApi.NativeMethods.DsFreeNameResult(pResult);
		}

		// Token: 0x0602112F RID: 135471 RVA: 0x00B7BF28 File Offset: 0x00B7A128
		public static bool ConvertSidToStringSid(ref AdvApi.SID Sid, out IntPtr StringSid)
		{
			if (!AdvApi.NativeMethods.ConvertSidToStringSid(ref Sid, out StringSid))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021130 RID: 135472 RVA: 0x00B7BF3F File Offset: 0x00B7A13F
		public static bool LookupAccountSid(string SystemName, ref AdvApi.SID Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref AdvApi.SID_NAME_USE peUse)
		{
			if (!AdvApi.NativeMethods.LookupAccountSid(SystemName, ref Sid, Name, ref cbName, DomainName, ref cbDomainName, ref peUse))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021131 RID: 135473 RVA: 0x00B7BF60 File Offset: 0x00B7A160
		public static bool LookupAccountName(string strlpSystemName, string strAccountName, out AdvApi.SID Sid, ref int cbSid, StringBuilder DomainName, ref int cbDomainName, out AdvApi.SID_NAME_USE peUse)
		{
			bool flag = AdvApi.NativeMethods.LookupAccountName(strlpSystemName, strAccountName, out Sid, ref cbSid, DomainName, ref cbDomainName, out peUse);
			if (!flag)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 122)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
			return flag;
		}

		// Token: 0x06021132 RID: 135474 RVA: 0x00B7BF93 File Offset: 0x00B7A193
		public static bool ConvertStringSidToSid(string strSid, out IntPtr pSid)
		{
			if (!AdvApi.NativeMethods.ConvertStringSidToSid(strSid, out pSid))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021133 RID: 135475 RVA: 0x00B7BFAC File Offset: 0x00B7A1AC
		public static IntPtr LocalFree(IntPtr hMem)
		{
			IntPtr intPtr = AdvApi.NativeMethods.LocalFree(hMem);
			if (intPtr != IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return intPtr;
		}

		// Token: 0x06021134 RID: 135476 RVA: 0x00B7BFDC File Offset: 0x00B7A1DC
		public static int NetUserGetInfo(string servername, string username, int level, out IntPtr pInfo)
		{
			int num = NetApi.NetUserGetInfo(servername, username, level, out pInfo);
			if (num != 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return num;
		}

		// Token: 0x06021135 RID: 135477 RVA: 0x00B7C002 File Offset: 0x00B7A202
		public static bool InitializeSid(ref AdvApi.SID Sid, ref AdvApi.SID_IDENTIFIER_AUTHORITY pIdentifierAuthority, byte nSubAuthorityCount)
		{
			if (!AdvApi.NativeMethods.InitializeSid(ref Sid, ref pIdentifierAuthority, nSubAuthorityCount))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021136 RID: 135478 RVA: 0x00B7C01A File Offset: 0x00B7A21A
		public static bool CheckTokenMembership(IntPtr hToken, ref AdvApi.SID Sid, ref bool pfIsMember)
		{
			if (!AdvApi.NativeMethods.CheckTokenMembership(hToken, ref Sid, ref pfIsMember))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021137 RID: 135479 RVA: 0x00B7C032 File Offset: 0x00B7A232
		public static bool IsValidSid(ref AdvApi.SID Sid)
		{
			if (!AdvApi.NativeMethods.IsValidSid(ref Sid))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021138 RID: 135480 RVA: 0x00B7C048 File Offset: 0x00B7A248
		public static int GetLengthSid(ref AdvApi.SID Sid)
		{
			return AdvApi.NativeMethods.GetLengthSid(ref Sid);
		}

		// Token: 0x06021139 RID: 135481 RVA: 0x00B7C050 File Offset: 0x00B7A250
		public static int GetSidLengthRequired(byte nSubAuthorityCount)
		{
			return AdvApi.NativeMethods.GetSidLengthRequired(nSubAuthorityCount);
		}

		// Token: 0x0602113A RID: 135482 RVA: 0x00B7C058 File Offset: 0x00B7A258
		public static bool LogonUser(string UserName, string Domain, string Password, AdvApi.LogonType LogonType, AdvApi.LogonProvider LogonProvider, out IntPtr phToken)
		{
			if (!AdvApi.NativeMethods.LogonUser(UserName, Domain, Password, LogonType, LogonProvider, out phToken))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602113B RID: 135483 RVA: 0x00B7C075 File Offset: 0x00B7A275
		public static bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes)
		{
			if (!AdvApi.NativeMethods.GetDiskFreeSpaceEx(directoryName, out freeBytesAvailable, out totalNumberOfBytes, out totalNumberOfFreeBytes))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602113C RID: 135484 RVA: 0x00B7C08E File Offset: 0x00B7A28E
		internal static bool DuplicateToken(IntPtr existingTokenHandle, SECURITY_IMPERSONATION_LEVEL impersonationLevel, out IntPtr duplicateTokenHandle)
		{
			if (!AdvApi.NativeMethods.DuplicateToken(existingTokenHandle, impersonationLevel, out duplicateTokenHandle))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602113D RID: 135485 RVA: 0x00B7C0A6 File Offset: 0x00B7A2A6
		internal static bool ImpersonateLoggedOnUser(IntPtr hToken)
		{
			if (!AdvApi.NativeMethods.ImpersonateLoggedOnUser(hToken))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602113E RID: 135486 RVA: 0x00B7C0BC File Offset: 0x00B7A2BC
		internal static bool ImpersonateSelf(SECURITY_IMPERSONATION_LEVEL ImpersonationLevel)
		{
			if (!AdvApi.NativeMethods.ImpersonateSelf(ImpersonationLevel))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602113F RID: 135487 RVA: 0x00B7C0D2 File Offset: 0x00B7A2D2
		internal static bool RevertToSelf()
		{
			if (!AdvApi.NativeMethods.RevertToSelf())
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021140 RID: 135488 RVA: 0x00B7C0E7 File Offset: 0x00B7A2E7
		internal static bool OpenProcessToken(IntPtr ProcessHandle, TokenAccessRights DesiredAccess, out IntPtr TokenHandle)
		{
			if (!AdvApi.NativeMethods.OpenProcessToken(ProcessHandle, DesiredAccess, out TokenHandle))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021141 RID: 135489 RVA: 0x00B7C0FF File Offset: 0x00B7A2FF
		internal static bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle)
		{
			return AdvApi.NativeMethods.OpenThreadToken(ThreadHandle, DesiredAccess, OpenAsSelf, out TokenHandle);
		}

		// Token: 0x06021142 RID: 135490 RVA: 0x00B7C10A File Offset: 0x00B7A30A
		internal static bool SetThreadToken(IntPtr Thread, IntPtr Token)
		{
			if (!AdvApi.NativeMethods.SetThreadToken(Thread, Token))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021143 RID: 135491 RVA: 0x00B7C121 File Offset: 0x00B7A321
		internal static NTSTATUS LsaOpenPolicy(LSA_UNICODE_STRING SystemName, LSA_OBJECT_ATTRIBUTES ObjectAttributes, PolicyAccessMask DesiredAccess, out IntPtr PolicyHandle)
		{
			return AdvApi.NativeMethods.LsaOpenPolicy(SystemName, ObjectAttributes, DesiredAccess, out PolicyHandle);
		}

		// Token: 0x06021144 RID: 135492 RVA: 0x00B7C12C File Offset: 0x00B7A32C
		internal static NTSTATUS LsaStorePrivateData(IntPtr PolicyHandle, LSA_UNICODE_STRING KeyName, LSA_UNICODE_STRING PrivateData)
		{
			return AdvApi.NativeMethods.LsaStorePrivateData(PolicyHandle, KeyName, PrivateData);
		}

		// Token: 0x06021145 RID: 135493 RVA: 0x00B7C136 File Offset: 0x00B7A336
		internal static NTSTATUS LsaRetrievePrivateData(IntPtr PolicyHandle, LSA_UNICODE_STRING KeyName, out LSA_UNICODE_STRING PrivateData)
		{
			return AdvApi.NativeMethods.LsaRetrievePrivateData(PolicyHandle, KeyName, out PrivateData);
		}

		// Token: 0x06021146 RID: 135494 RVA: 0x00B7C140 File Offset: 0x00B7A340
		private static NTSTATUS LsaAddAccountRights(IntPtr PolicyHandle, byte[] AccountSid, LSA_UNICODE_STRING UserRights, uint CountOfRights)
		{
			return AdvApi.NativeMethods.LsaAddAccountRights(PolicyHandle, AccountSid, UserRights, CountOfRights);
		}

		// Token: 0x06021147 RID: 135495 RVA: 0x00B7C14B File Offset: 0x00B7A34B
		internal static NTSTATUS LsaFreeMemory(IntPtr Buffer)
		{
			return AdvApi.NativeMethods.LsaFreeMemory(Buffer);
		}

		// Token: 0x06021148 RID: 135496 RVA: 0x00B7C153 File Offset: 0x00B7A353
		internal static NTSTATUS LsaFreeMemory(LSA_UNICODE_STRING Buffer)
		{
			return AdvApi.NativeMethods.LsaFreeMemory(Buffer);
		}

		// Token: 0x06021149 RID: 135497 RVA: 0x00B7C15B File Offset: 0x00B7A35B
		internal static NTSTATUS LsaClose(IntPtr ObjectHandle)
		{
			return AdvApi.NativeMethods.LsaClose(ObjectHandle);
		}

		// Token: 0x0602114A RID: 135498 RVA: 0x00B7C163 File Offset: 0x00B7A363
		internal static int LsaNtStatusToWinError(NTSTATUS status)
		{
			return AdvApi.NativeMethods.LsaNtStatusToWinError(status);
		}

		// Token: 0x0602114B RID: 135499 RVA: 0x00B7C16B File Offset: 0x00B7A36B
		private static bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref AdvApi.SID_NAME_USE peUse)
		{
			if (!AdvApi.NativeMethods.LookupAccountSid(SystemName, Sid, Name, ref cbName, DomainName, ref cbDomainName, ref peUse))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602114C RID: 135500 RVA: 0x00B7C18C File Offset: 0x00B7A38C
		internal static NTSTATUS CrackSingleName(AdvApi.DS_NAME_FORMAT FormatOffered, bool PerformAtGC, LSA_UNICODE_STRING NameInput, LSA_UNICODE_STRING Prefix, AdvApi.DS_NAME_FORMAT RequestedFormat, out LSA_UNICODE_STRING CrackedName, out LSA_UNICODE_STRING DnsDomainName, out uint SubStatus)
		{
			NTSTATUS ntstatus = AdvApi.NativeMethods.CrackSingleName(FormatOffered, PerformAtGC, NameInput, Prefix, RequestedFormat, out CrackedName, out DnsDomainName, out SubStatus);
			if (ntstatus != NTSTATUS.STATUS_SUCCESS)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return ntstatus;
		}

		// Token: 0x0602114D RID: 135501 RVA: 0x00B7C1BA File Offset: 0x00B7A3BA
		private static bool CreateWellKnownSid(AdvApi.WELL_KNOWN_SID_TYPE WellKnownSidType, IntPtr DomainSid, IntPtr pSid, ref int cbSid)
		{
			if (!AdvApi.NativeMethods.CreateWellKnownSid(WellKnownSidType, DomainSid, pSid, ref cbSid))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x0602114E RID: 135502 RVA: 0x00B7C1D3 File Offset: 0x00B7A3D3
		internal static bool IsWellKnownSid(byte[] pSid, AdvApi.WELL_KNOWN_SID_TYPE WellKnownSidType)
		{
			return AdvApi.NativeMethods.IsWellKnownSid(pSid, WellKnownSidType);
		}

		// Token: 0x0602114F RID: 135503 RVA: 0x00B7C1DC File Offset: 0x00B7A3DC
		internal static bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out AdvApi.SID_NAME_USE peUse)
		{
			bool flag = AdvApi.NativeMethods.LookupAccountName(lpSystemName, lpAccountName, Sid, ref cbSid, ReferencedDomainName, ref cchReferencedDomainName, out peUse);
			if (!flag)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 122)
				{
					throw new Win32Exception(lastWin32Error);
				}
			}
			return flag;
		}

		// Token: 0x06021150 RID: 135504 RVA: 0x00B7C210 File Offset: 0x00B7A410
		internal static IntPtr OpenSCManager(string lpMachineName, string lpDatabaseName, ServiceControlManagerAccessRights desiredAccess)
		{
			IntPtr intPtr = AdvApi.NativeMethods.OpenSCManager(lpMachineName, lpDatabaseName, desiredAccess);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return intPtr;
		}

		// Token: 0x06021151 RID: 135505 RVA: 0x00B7C240 File Offset: 0x00B7A440
		internal static IntPtr OpenService(IntPtr hSCManager, string lpServiceName, ServiceAccessRights desiredAccess)
		{
			IntPtr intPtr = AdvApi.NativeMethods.OpenService(hSCManager, lpServiceName, desiredAccess);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return intPtr;
		}

		// Token: 0x06021152 RID: 135506 RVA: 0x00B7C26F File Offset: 0x00B7A46F
		internal static bool CloseServiceHandle(IntPtr hSCObject)
		{
			if (!AdvApi.NativeMethods.CloseServiceHandle(hSCObject))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021153 RID: 135507 RVA: 0x00B7C288 File Offset: 0x00B7A488
		internal static bool ChangeServiceConfig(IntPtr hService, ServiceType serviceType, ServiceStartType startType, ServiceErrorControlType errorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName)
		{
			if (!AdvApi.NativeMethods.ChangeServiceConfig(hService, serviceType, startType, errorControl, lpBinaryPathName, lpLoadOrderGroup, lpdwTagId, lpDependencies, lpServiceStartName, lpPassword, lpDisplayName))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021154 RID: 135508 RVA: 0x00B7C2BC File Offset: 0x00B7A4BC
		internal static Win32Error RegCreateKeyEx(UIntPtr hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, RegistryAccessRights samDesired, SECURITY_ATTRIBUTES lpSecurityAttributes, out UIntPtr phkResult, out int lpdwDisposition)
		{
			return AdvApi.NativeMethods.RegCreateKeyEx(hKey, lpSubKey, Reserved, lpClass, dwOptions, samDesired, lpSecurityAttributes, out phkResult, out lpdwDisposition);
		}

		// Token: 0x06021155 RID: 135509 RVA: 0x00B7C2DC File Offset: 0x00B7A4DC
		internal static Win32Error RegDeleteKey(UIntPtr hKey, string lpSubKey)
		{
			return AdvApi.NativeMethods.RegDeleteKey(hKey, lpSubKey);
		}

		// Token: 0x06021156 RID: 135510 RVA: 0x00B7C2E5 File Offset: 0x00B7A4E5
		internal static Win32Error RegOpenKeyEx(UIntPtr hKey, string lpSubKey, int ulOptions, RegistryAccessRights samDesired, out UIntPtr phkResult)
		{
			return AdvApi.NativeMethods.RegOpenKeyEx(hKey, lpSubKey, ulOptions, samDesired, out phkResult);
		}

		// Token: 0x06021157 RID: 135511 RVA: 0x00B7C2F2 File Offset: 0x00B7A4F2
		internal static Win32Error RegCloseKey(UIntPtr hKey)
		{
			return AdvApi.NativeMethods.RegCloseKey(hKey);
		}

		// Token: 0x06021158 RID: 135512 RVA: 0x00B7C2FA File Offset: 0x00B7A4FA
		internal static Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, ref int lpData, int cbData)
		{
			return AdvApi.NativeMethods.RegSetValueEx(hKey, lpValueName, Reserved, dwType, ref lpData, cbData);
		}

		// Token: 0x06021159 RID: 135513 RVA: 0x00B7C309 File Offset: 0x00B7A509
		internal static Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, string lpData, int cbData)
		{
			return AdvApi.NativeMethods.RegSetValueEx(hKey, lpValueName, Reserved, dwType, lpData, cbData);
		}

		// Token: 0x0602115A RID: 135514 RVA: 0x00B7C318 File Offset: 0x00B7A518
		internal static Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, [Out] byte[] lpData, ref int lpcbData)
		{
			return AdvApi.NativeMethods.RegQueryValueEx(hKey, lpValueName, lpReserved, ref lpType, lpData, ref lpcbData);
		}

		// Token: 0x0602115B RID: 135515 RVA: 0x00B7C327 File Offset: 0x00B7A527
		internal static Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, ref int lpData, ref int lpcbData)
		{
			return AdvApi.NativeMethods.RegQueryValueEx(hKey, lpValueName, lpReserved, ref lpType, ref lpData, ref lpcbData);
		}

		// Token: 0x0602115C RID: 135516 RVA: 0x00B7C336 File Offset: 0x00B7A536
		internal static Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, StringBuilder lpData, ref int lpcbData)
		{
			return AdvApi.NativeMethods.RegQueryValueEx(hKey, lpValueName, lpReserved, ref lpType, lpData, ref lpcbData);
		}

		// Token: 0x0602115D RID: 135517 RVA: 0x00B7C345 File Offset: 0x00B7A545
		internal static Win32Error RegDeleteValue(UIntPtr hKey, string lpValueName)
		{
			return AdvApi.NativeMethods.RegDeleteValue(hKey, lpValueName);
		}

		// Token: 0x0602115E RID: 135518 RVA: 0x00B7C350 File Offset: 0x00B7A550
		internal static string GetNT4AccountName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			string text2;
			if (0 >= name.IndexOf('@'))
			{
				if (0 >= name.IndexOf('\\'))
				{
					string text = null;
					AdvApi.SID_NAME_USE sid_NAME_USE;
					AdvApi.LookupAccountName(name, out text, out sid_NAME_USE);
					text2 = text + "\\" + name;
				}
				else
				{
					text2 = name;
				}
			}
			else
			{
				text2 = AdvApi.TranslateUserName(name, AdvApi.DS_NAME_FORMAT.DS_USER_PRINCIPAL_NAME, AdvApi.DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME);
			}
			return text2;
		}

		// Token: 0x0602115F RID: 135519 RVA: 0x00B7C3B0 File Offset: 0x00B7A5B0
		private static string TranslateUserName(string name, AdvApi.DS_NAME_FORMAT formatOffered, AdvApi.DS_NAME_FORMAT formatDesired)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			string text = null;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				using (AdvApi.SafeDirectoryServiceHandle safeDirectoryServiceHandle = AdvApi.SafeDirectoryServiceHandle.Bind())
				{
					int num = AdvApi.NativeMethods.DsCrackNames(safeDirectoryServiceHandle, AdvApi.DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[] { name }, out intPtr);
					if (num != 0)
					{
						throw new Win32Exception(num);
					}
					if (IntPtr.Zero == intPtr)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An unexpected error occurred while translating user name '{0}' to a Windows account name.", new object[] { name }));
					}
					AdvApi.DS_NAME_RESULT ds_NAME_RESULT = (AdvApi.DS_NAME_RESULT)Marshal.PtrToStructure(intPtr, typeof(AdvApi.DS_NAME_RESULT));
					if (ds_NAME_RESULT.cItems != 1)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Name '{0}' could not translated to a Windows account name.", new object[] { name }));
					}
					IntPtr prItem = ds_NAME_RESULT.prItem;
					AdvApi.DS_NAME_RESULT_ITEM ds_NAME_RESULT_ITEM = (AdvApi.DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(prItem, typeof(AdvApi.DS_NAME_RESULT_ITEM));
					if (ds_NAME_RESULT_ITEM.status != AdvApi.DS_NAME_ERROR.DS_NAME_NO_ERROR)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An error occurred while translating user name '{0}' to a Windows account name. ({1})", new object[] { name, ds_NAME_RESULT_ITEM.status }));
					}
					text = ds_NAME_RESULT_ITEM.pName;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					AdvApi.NativeMethods.DsFreeNameResult(intPtr);
					intPtr = IntPtr.Zero;
				}
			}
			return text;
		}

		// Token: 0x0401AD62 RID: 109922
		public const int SECURITY_BUILTIN_DOMAIN_RID = 32;

		// Token: 0x0401AD63 RID: 109923
		public const int DOMAIN_ALIAS_RID_ADMINS = 544;

		// Token: 0x0401AD64 RID: 109924
		internal const int SID_MAX_SUB_AUTHORITIES = 15;

		// Token: 0x0401AD65 RID: 109925
		internal static readonly int SECURITY_MAX_SID_SIZE = 8 + 15 * IntPtr.Size;

		// Token: 0x020037E6 RID: 14310
		public enum SID_AUTHORITY
		{
			// Token: 0x0401AD67 RID: 109927
			SECURITY_NULL_SID_AUTHORITY,
			// Token: 0x0401AD68 RID: 109928
			SECURITY_WORLD_SID_AUTHORITY,
			// Token: 0x0401AD69 RID: 109929
			SECURITY_LOCAL_SID_AUTHORITY,
			// Token: 0x0401AD6A RID: 109930
			SECURITY_CREATOR_SID_AUTHORITY,
			// Token: 0x0401AD6B RID: 109931
			SECURITY_NT_AUTHORITY = 5
		}

		// Token: 0x020037E7 RID: 14311
		public enum RID_AUTHORITY
		{
			// Token: 0x0401AD6D RID: 109933
			SECURITY_WORLD_RID
		}

		// Token: 0x020037E8 RID: 14312
		public struct SID_IDENTIFIER_AUTHORITY
		{
			// Token: 0x0401AD6E RID: 109934
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
			public byte[] Value;
		}

		// Token: 0x020037E9 RID: 14313
		public struct SID
		{
			// Token: 0x0401AD6F RID: 109935
			public byte Revision;

			// Token: 0x0401AD70 RID: 109936
			public byte SubAuthorityCount;

			// Token: 0x0401AD71 RID: 109937
			[MarshalAs(UnmanagedType.Struct)]
			public AdvApi.SID_IDENTIFIER_AUTHORITY IdentifierAuthority;

			// Token: 0x0401AD72 RID: 109938
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
			public int[] SubAuthority;
		}

		// Token: 0x020037EA RID: 14314
		public enum SID_NAME_USE
		{
			// Token: 0x0401AD74 RID: 109940
			SidTypeUser = 1,
			// Token: 0x0401AD75 RID: 109941
			SidTypeGroup,
			// Token: 0x0401AD76 RID: 109942
			SidTypeDomain,
			// Token: 0x0401AD77 RID: 109943
			SidTypeAlias,
			// Token: 0x0401AD78 RID: 109944
			SidTypeWellKnownGroup,
			// Token: 0x0401AD79 RID: 109945
			SidTypeDeletedAccount,
			// Token: 0x0401AD7A RID: 109946
			SidTypeInvalid,
			// Token: 0x0401AD7B RID: 109947
			SidTypeUnknown,
			// Token: 0x0401AD7C RID: 109948
			SidTypeComputer
		}

		// Token: 0x020037EB RID: 14315
		public struct LUID
		{
			// Token: 0x0401AD7D RID: 109949
			public long LowPart;

			// Token: 0x0401AD7E RID: 109950
			public long HighPart;
		}

		// Token: 0x020037EC RID: 14316
		public struct LUID_AND_ATTRIBUTES
		{
			// Token: 0x0401AD7F RID: 109951
			[MarshalAs(UnmanagedType.Struct)]
			public AdvApi.LUID Luid;

			// Token: 0x0401AD80 RID: 109952
			public long Attributes;
		}

		// Token: 0x020037ED RID: 14317
		public struct TOKEN_PRIVILEGES
		{
			// Token: 0x0401AD81 RID: 109953
			public long PrivilegeCount;

			// Token: 0x0401AD82 RID: 109954
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
			public AdvApi.LUID_AND_ATTRIBUTES[] Privileges;
		}

		// Token: 0x020037EE RID: 14318
		public enum LogonType
		{
			// Token: 0x0401AD84 RID: 109956
			Interactive = 2,
			// Token: 0x0401AD85 RID: 109957
			Network,
			// Token: 0x0401AD86 RID: 109958
			Batch,
			// Token: 0x0401AD87 RID: 109959
			Service,
			// Token: 0x0401AD88 RID: 109960
			Unlock = 7,
			// Token: 0x0401AD89 RID: 109961
			ClearText,
			// Token: 0x0401AD8A RID: 109962
			NewCredentials
		}

		// Token: 0x020037EF RID: 14319
		public enum LogonProvider
		{
			// Token: 0x0401AD8C RID: 109964
			Default,
			// Token: 0x0401AD8D RID: 109965
			WinNT35,
			// Token: 0x0401AD8E RID: 109966
			WinNT40,
			// Token: 0x0401AD8F RID: 109967
			WinNT50
		}

		// Token: 0x020037F0 RID: 14320
		public enum DS_NAME_FLAGS
		{
			// Token: 0x0401AD91 RID: 109969
			DS_NAME_NO_FLAGS,
			// Token: 0x0401AD92 RID: 109970
			DS_NAME_FLAG_SYNTACTICAL_ONLY,
			// Token: 0x0401AD93 RID: 109971
			DS_NAME_FLAG_EVAL_AT_DC
		}

		// Token: 0x020037F1 RID: 14321
		public enum DS_NAME_FORMAT
		{
			// Token: 0x0401AD95 RID: 109973
			DS_UNKNOWN_NAME,
			// Token: 0x0401AD96 RID: 109974
			DS_FQDN_1779_NAME,
			// Token: 0x0401AD97 RID: 109975
			DS_NT4_ACCOUNT_NAME,
			// Token: 0x0401AD98 RID: 109976
			DS_DISPLAY_NAME,
			// Token: 0x0401AD99 RID: 109977
			DS_UNIQUE_ID_NAME = 6,
			// Token: 0x0401AD9A RID: 109978
			DS_CANONICAL_NAME,
			// Token: 0x0401AD9B RID: 109979
			DS_USER_PRINCIPAL_NAME,
			// Token: 0x0401AD9C RID: 109980
			DS_CANONICAL_NAME_EX,
			// Token: 0x0401AD9D RID: 109981
			DS_SERVICE_PRINCIPAL_NAME,
			// Token: 0x0401AD9E RID: 109982
			DS_SID_OR_SID_HISTORY_NAME
		}

		// Token: 0x020037F2 RID: 14322
		public struct DS_NAME_RESULT
		{
			// Token: 0x0401AD9F RID: 109983
			public int cItems;

			// Token: 0x0401ADA0 RID: 109984
			public IntPtr prItem;
		}

		// Token: 0x020037F3 RID: 14323
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct DS_NAME_RESULT_ITEM
		{
			// Token: 0x0401ADA1 RID: 109985
			public AdvApi.DS_NAME_ERROR status;

			// Token: 0x0401ADA2 RID: 109986
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pDomain;

			// Token: 0x0401ADA3 RID: 109987
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pName;
		}

		// Token: 0x020037F4 RID: 14324
		public enum DS_NAME_ERROR
		{
			// Token: 0x0401ADA5 RID: 109989
			DS_NAME_NO_ERROR,
			// Token: 0x0401ADA6 RID: 109990
			DS_NAME_ERROR_RESOLVING,
			// Token: 0x0401ADA7 RID: 109991
			DS_NAME_ERROR_NOT_FOUND,
			// Token: 0x0401ADA8 RID: 109992
			DS_NAME_ERROR_NOT_UNIQUE,
			// Token: 0x0401ADA9 RID: 109993
			DS_NAME_ERROR_NO_MAPPING,
			// Token: 0x0401ADAA RID: 109994
			DS_NAME_ERROR_DOMAIN_ONLY,
			// Token: 0x0401ADAB RID: 109995
			DS_NAME_ERROR_NO_SYNTACTICAL_MAPPING
		}

		// Token: 0x020037F5 RID: 14325
		public enum EXTENDED_NAME_FORMAT
		{
			// Token: 0x0401ADAD RID: 109997
			NameUnknown,
			// Token: 0x0401ADAE RID: 109998
			NameFullyQualifiedDN,
			// Token: 0x0401ADAF RID: 109999
			NameSamCompatible,
			// Token: 0x0401ADB0 RID: 110000
			NameDisplay,
			// Token: 0x0401ADB1 RID: 110001
			NameUniqueId = 6,
			// Token: 0x0401ADB2 RID: 110002
			NameCanonical,
			// Token: 0x0401ADB3 RID: 110003
			NameUserPrincipal,
			// Token: 0x0401ADB4 RID: 110004
			NameCanonicalEx,
			// Token: 0x0401ADB5 RID: 110005
			NameServicePrincipal,
			// Token: 0x0401ADB6 RID: 110006
			NameDnsDomain = 12
		}

		// Token: 0x020037F6 RID: 14326
		public struct _USER_INFO_10
		{
			// Token: 0x0401ADB7 RID: 110007
			[MarshalAs(UnmanagedType.LPWStr)]
			public string name;

			// Token: 0x0401ADB8 RID: 110008
			[MarshalAs(UnmanagedType.LPWStr)]
			public string comment;

			// Token: 0x0401ADB9 RID: 110009
			[MarshalAs(UnmanagedType.LPWStr)]
			public string usr_comment;

			// Token: 0x0401ADBA RID: 110010
			[MarshalAs(UnmanagedType.LPWStr)]
			public string fullname;
		}

		// Token: 0x020037F7 RID: 14327
		internal enum WELL_KNOWN_SID_TYPE
		{
			// Token: 0x0401ADBC RID: 110012
			WinNullSid,
			// Token: 0x0401ADBD RID: 110013
			WinWorldSid,
			// Token: 0x0401ADBE RID: 110014
			WinLocalSid,
			// Token: 0x0401ADBF RID: 110015
			WinCreatorOwnerSid,
			// Token: 0x0401ADC0 RID: 110016
			WinCreatorGroupSid,
			// Token: 0x0401ADC1 RID: 110017
			WinCreatorOwnerServerSid,
			// Token: 0x0401ADC2 RID: 110018
			WinCreatorGroupServerSid,
			// Token: 0x0401ADC3 RID: 110019
			WinNtAuthoritySid,
			// Token: 0x0401ADC4 RID: 110020
			WinDialupSid,
			// Token: 0x0401ADC5 RID: 110021
			WinNetworkSid,
			// Token: 0x0401ADC6 RID: 110022
			WinBatchSid,
			// Token: 0x0401ADC7 RID: 110023
			WinInteractiveSid,
			// Token: 0x0401ADC8 RID: 110024
			WinServiceSid,
			// Token: 0x0401ADC9 RID: 110025
			WinAnonymousSid,
			// Token: 0x0401ADCA RID: 110026
			WinProxySid,
			// Token: 0x0401ADCB RID: 110027
			WinEnterpriseControllersSid,
			// Token: 0x0401ADCC RID: 110028
			WinSelfSid,
			// Token: 0x0401ADCD RID: 110029
			WinAuthenticatedUserSid,
			// Token: 0x0401ADCE RID: 110030
			WinRestrictedCodeSid,
			// Token: 0x0401ADCF RID: 110031
			WinTerminalServerSid,
			// Token: 0x0401ADD0 RID: 110032
			WinRemoteLogonIdSid,
			// Token: 0x0401ADD1 RID: 110033
			WinLogonIdsSid,
			// Token: 0x0401ADD2 RID: 110034
			WinLocalSystemSid,
			// Token: 0x0401ADD3 RID: 110035
			WinLocalServiceSid,
			// Token: 0x0401ADD4 RID: 110036
			WinNetworkServiceSid,
			// Token: 0x0401ADD5 RID: 110037
			WinBuiltinDomainSid,
			// Token: 0x0401ADD6 RID: 110038
			WinBuiltinAdministratorsSid,
			// Token: 0x0401ADD7 RID: 110039
			WinBuiltinUsersSid,
			// Token: 0x0401ADD8 RID: 110040
			WinBuiltinGuestsSid,
			// Token: 0x0401ADD9 RID: 110041
			WinBuiltinPowerUsersSid,
			// Token: 0x0401ADDA RID: 110042
			WinBuiltinAccountOperatorsSid,
			// Token: 0x0401ADDB RID: 110043
			WinBuiltinSystemOperatorsSid,
			// Token: 0x0401ADDC RID: 110044
			WinBuiltinPrintOperatorsSid,
			// Token: 0x0401ADDD RID: 110045
			WinBuiltinBackupOperatorsSid,
			// Token: 0x0401ADDE RID: 110046
			WinBuiltinReplicatorSid,
			// Token: 0x0401ADDF RID: 110047
			WinBuiltinPreWindows2000CompatibleAccessSid,
			// Token: 0x0401ADE0 RID: 110048
			WinBuiltinRemoteDesktopUsersSid,
			// Token: 0x0401ADE1 RID: 110049
			WinBuiltinNetworkConfigurationOperatorsSid,
			// Token: 0x0401ADE2 RID: 110050
			WinAccountAdministratorSid,
			// Token: 0x0401ADE3 RID: 110051
			WinAccountGuestSid,
			// Token: 0x0401ADE4 RID: 110052
			WinAccountKrbtgtSid,
			// Token: 0x0401ADE5 RID: 110053
			WinAccountDomainAdminsSid,
			// Token: 0x0401ADE6 RID: 110054
			WinAccountDomainUsersSid,
			// Token: 0x0401ADE7 RID: 110055
			WinAccountDomainGuestsSid,
			// Token: 0x0401ADE8 RID: 110056
			WinAccountComputersSid,
			// Token: 0x0401ADE9 RID: 110057
			WinAccountControllersSid,
			// Token: 0x0401ADEA RID: 110058
			WinAccountCertAdminsSid,
			// Token: 0x0401ADEB RID: 110059
			WinAccountSchemaAdminsSid,
			// Token: 0x0401ADEC RID: 110060
			WinAccountEnterpriseAdminsSid,
			// Token: 0x0401ADED RID: 110061
			WinAccountPolicyAdminsSid,
			// Token: 0x0401ADEE RID: 110062
			WinAccountRasAndIasServersSid,
			// Token: 0x0401ADEF RID: 110063
			WinNTLMAuthenticationSid,
			// Token: 0x0401ADF0 RID: 110064
			WinDigestAuthenticationSid,
			// Token: 0x0401ADF1 RID: 110065
			WinSChannelAuthenticationSid,
			// Token: 0x0401ADF2 RID: 110066
			WinThisOrganizationSid,
			// Token: 0x0401ADF3 RID: 110067
			WinOtherOrganizationSid,
			// Token: 0x0401ADF4 RID: 110068
			WinBuiltinIncomingForestTrustBuildersSid,
			// Token: 0x0401ADF5 RID: 110069
			WinBuiltinPerfMonitoringUsersSid,
			// Token: 0x0401ADF6 RID: 110070
			WinBuiltinPerfLoggingUsersSid
		}

		// Token: 0x020037F8 RID: 14328
		internal static class NativeMethods
		{
			// Token: 0x06021161 RID: 135521
			[DllImport("secur32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern byte GetUserNameEx(AdvApi.EXTENDED_NAME_FORMAT NameFormat, StringBuilder lpNameBuffer, ref ulong nSize);

			// Token: 0x06021162 RID: 135522
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern int DsBind(StringBuilder DomainController, StringBuilder DnsDomainName, out IntPtr hDS);

			// Token: 0x06021163 RID: 135523
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern int DsUnBind(IntPtr hDS);

			// Token: 0x06021164 RID: 135524
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern int DsCrackNames(AdvApi.SafeDirectoryServiceHandle hDS, AdvApi.DS_NAME_FLAGS flags, AdvApi.DS_NAME_FORMAT formatOffered, AdvApi.DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] rpNames, out IntPtr ppResult);

			// Token: 0x06021165 RID: 135525
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			public static extern void DsFreeNameResult(IntPtr pResult);

			// Token: 0x06021166 RID: 135526
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool ConvertSidToStringSid(ref AdvApi.SID Sid, out IntPtr StringSid);

			// Token: 0x06021167 RID: 135527
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool LookupAccountSid(string SystemName, ref AdvApi.SID Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref AdvApi.SID_NAME_USE peUse);

			// Token: 0x06021168 RID: 135528
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool LookupAccountName(string strlpSystemName, string strAccountName, out AdvApi.SID Sid, ref int cbSid, StringBuilder DomainName, ref int cbDomainName, out AdvApi.SID_NAME_USE peUse);

			// Token: 0x06021169 RID: 135529
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool ConvertStringSidToSid(string strSid, out IntPtr pSid);

			// Token: 0x0602116A RID: 135530
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern IntPtr LocalFree(IntPtr hMem);

			// Token: 0x0602116B RID: 135531
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool InitializeSid(ref AdvApi.SID Sid, ref AdvApi.SID_IDENTIFIER_AUTHORITY pIdentifierAuthority, byte nSubAuthorityCount);

			// Token: 0x0602116C RID: 135532
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool CheckTokenMembership(IntPtr hToken, ref AdvApi.SID Sid, ref bool pfIsMember);

			// Token: 0x0602116D RID: 135533
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool IsValidSid(ref AdvApi.SID Sid);

			// Token: 0x0602116E RID: 135534
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			public static extern int GetLengthSid(ref AdvApi.SID Sid);

			// Token: 0x0602116F RID: 135535
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			public static extern int GetSidLengthRequired(byte nSubAuthorityCount);

			// Token: 0x06021170 RID: 135536
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool LogonUser(string UserName, string Domain, string Password, AdvApi.LogonType LogonType, AdvApi.LogonProvider LogonProvider, out IntPtr phToken);

			// Token: 0x06021171 RID: 135537
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);

			// Token: 0x06021172 RID: 135538
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool DuplicateToken(IntPtr existingTokenHandle, SECURITY_IMPERSONATION_LEVEL impersonationLevel, out IntPtr duplicateTokenHandle);

			// Token: 0x06021173 RID: 135539
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

			// Token: 0x06021174 RID: 135540
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool ImpersonateSelf(SECURITY_IMPERSONATION_LEVEL ImpersonationLevel);

			// Token: 0x06021175 RID: 135541
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool RevertToSelf();

			// Token: 0x06021176 RID: 135542
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool OpenProcessToken(IntPtr ProcessHandle, TokenAccessRights DesiredAccess, out IntPtr TokenHandle);

			// Token: 0x06021177 RID: 135543
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool OpenThreadToken(IntPtr ThreadHandle, TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);

			// Token: 0x06021178 RID: 135544
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

			// Token: 0x06021179 RID: 135545
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaOpenPolicy([MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING SystemName, [MarshalAs(UnmanagedType.LPStruct)] LSA_OBJECT_ATTRIBUTES ObjectAttributes, PolicyAccessMask DesiredAccess, out IntPtr PolicyHandle);

			// Token: 0x0602117A RID: 135546
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaStorePrivateData(IntPtr PolicyHandle, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING KeyName, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING PrivateData);

			// Token: 0x0602117B RID: 135547
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaRetrievePrivateData(IntPtr PolicyHandle, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING KeyName, [MarshalAs(UnmanagedType.LPStruct)] out LSA_UNICODE_STRING PrivateData);

			// Token: 0x0602117C RID: 135548
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaAddAccountRights(IntPtr PolicyHandle, byte[] AccountSid, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING UserRights, uint CountOfRights);

			// Token: 0x0602117D RID: 135549
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaFreeMemory(IntPtr Buffer);

			// Token: 0x0602117E RID: 135550
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaFreeMemory([MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING Buffer);

			// Token: 0x0602117F RID: 135551
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern NTSTATUS LsaClose(IntPtr ObjectHandle);

			// Token: 0x06021180 RID: 135552
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern int LsaNtStatusToWinError(NTSTATUS status);

			// Token: 0x06021181 RID: 135553
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref AdvApi.SID_NAME_USE peUse);

			// Token: 0x06021182 RID: 135554
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern NTSTATUS CrackSingleName(AdvApi.DS_NAME_FORMAT FormatOffered, bool PerformAtGC, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING NameInput, [MarshalAs(UnmanagedType.LPStruct)] LSA_UNICODE_STRING Prefix, AdvApi.DS_NAME_FORMAT RequestedFormat, [MarshalAs(UnmanagedType.LPStruct)] out LSA_UNICODE_STRING CrackedName, [MarshalAs(UnmanagedType.LPStruct)] out LSA_UNICODE_STRING DnsDomainName, out uint SubStatus);

			// Token: 0x06021183 RID: 135555
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CreateWellKnownSid(AdvApi.WELL_KNOWN_SID_TYPE WellKnownSidType, IntPtr DomainSid, IntPtr pSid, ref int cbSid);

			// Token: 0x06021184 RID: 135556
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool IsWellKnownSid(byte[] pSid, AdvApi.WELL_KNOWN_SID_TYPE WellKnownSidType);

			// Token: 0x06021185 RID: 135557
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out AdvApi.SID_NAME_USE peUse);

			// Token: 0x06021186 RID: 135558
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern IntPtr OpenSCManager(string lpMachineName, string lpDatabaseName, ServiceControlManagerAccessRights desiredAccess);

			// Token: 0x06021187 RID: 135559
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern IntPtr OpenService(IntPtr hSCManager, string lpServiceName, ServiceAccessRights desiredAccess);

			// Token: 0x06021188 RID: 135560
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CloseServiceHandle(IntPtr hSCObject);

			// Token: 0x06021189 RID: 135561
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool ChangeServiceConfig(IntPtr hService, ServiceType serviceType, ServiceStartType startType, ServiceErrorControlType errorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName);

			// Token: 0x0602118A RID: 135562
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegCreateKeyEx(UIntPtr hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, RegistryAccessRights samDesired, SECURITY_ATTRIBUTES lpSecurityAttributes, out UIntPtr phkResult, out int lpdwDisposition);

			// Token: 0x0602118B RID: 135563
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegDeleteKey(UIntPtr hKey, string lpSubKey);

			// Token: 0x0602118C RID: 135564
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegOpenKeyEx(UIntPtr hKey, string lpSubKey, int ulOptions, RegistryAccessRights samDesired, out UIntPtr phkResult);

			// Token: 0x0602118D RID: 135565
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegCloseKey(UIntPtr hKey);

			// Token: 0x0602118E RID: 135566
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, ref int lpData, int cbData);

			// Token: 0x0602118F RID: 135567
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegSetValueEx(UIntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, string lpData, int cbData);

			// Token: 0x06021190 RID: 135568
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, [Out] byte[] lpData, ref int lpcbData);

			// Token: 0x06021191 RID: 135569
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, ref int lpData, ref int lpcbData);

			// Token: 0x06021192 RID: 135570
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegQueryValueEx(UIntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, StringBuilder lpData, ref int lpcbData);

			// Token: 0x06021193 RID: 135571
			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern Win32Error RegDeleteValue(UIntPtr hKey, string lpValueName);
		}

		// Token: 0x020037F9 RID: 14329
		internal sealed class SafeDirectoryServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
		{
			// Token: 0x06021194 RID: 135572 RVA: 0x00B7C545 File Offset: 0x00B7A745
			private SafeDirectoryServiceHandle()
				: base(true)
			{
			}

			// Token: 0x06021195 RID: 135573 RVA: 0x00B7C54E File Offset: 0x00B7A74E
			public static AdvApi.SafeDirectoryServiceHandle Bind()
			{
				return AdvApi.SafeDirectoryServiceHandle.Bind(null, null);
			}

			// Token: 0x06021196 RID: 135574 RVA: 0x00B7C558 File Offset: 0x00B7A758
			public static AdvApi.SafeDirectoryServiceHandle Bind(string domainControllerName, string dnsDomainName)
			{
				AdvApi.SafeDirectoryServiceHandle safeDirectoryServiceHandle;
				int num = AdvApi.SafeDirectoryServiceHandle.DsBind(domainControllerName, dnsDomainName, out safeDirectoryServiceHandle);
				if (num != 0)
				{
					safeDirectoryServiceHandle.SetHandleAsInvalid();
					throw new Win32Exception(num);
				}
				return safeDirectoryServiceHandle;
			}

			// Token: 0x06021197 RID: 135575 RVA: 0x00B7C580 File Offset: 0x00B7A780
			protected override bool ReleaseHandle()
			{
				return 0 == AdvApi.SafeDirectoryServiceHandle.DsUnBind(this.handle);
			}

			// Token: 0x06021198 RID: 135576
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			private static extern int DsBind(string domainControllerName, string dnsDomainName, out AdvApi.SafeDirectoryServiceHandle directoryServiceHandle);

			// Token: 0x06021199 RID: 135577
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
			private static extern int DsUnBind(IntPtr directoryServiceHandle);
		}
	}
}
