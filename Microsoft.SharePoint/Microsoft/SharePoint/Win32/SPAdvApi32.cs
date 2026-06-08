using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002453 RID: 9299
	internal static class SPAdvApi32
	{
		// Token: 0x06016E0F RID: 93711 RVA: 0x008BCD68 File Offset: 0x008BAF68
		internal static bool GenerateProtectedKey(out byte[] rgbProtectedKey, out int sec)
		{
			rgbProtectedKey = null;
			sec = 0;
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			if (!SPAdvApi32.UnsafeNativeMethods.CryptAcquireContext(out zero, null, null, 24U, 4026531904U))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			bool flag;
			try
			{
				if (!SPAdvApi32.UnsafeNativeMethods.CryptGenKey(zero, 26128U, 16777221U, out zero2))
				{
					sec = Marshal.GetLastWin32Error();
					flag = false;
				}
				else
				{
					flag = SPAdvApi32.ExportAndProtectKey(zero2, out rgbProtectedKey, out sec);
				}
			}
			finally
			{
				if (zero2 != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptDestroyKey(zero2);
				}
				if (zero != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(zero, 0U);
				}
			}
			return flag;
		}

		// Token: 0x06016E10 RID: 93712 RVA: 0x008BCE08 File Offset: 0x008BB008
		private static bool ExportAndProtectKey(IntPtr hKey, out byte[] rgbProtectedKey, out int sec)
		{
			rgbProtectedKey = null;
			sec = 0;
			byte[] array = new byte[256];
			uint num = 256U;
			if (!SPAdvApi32.UnsafeNativeMethods.CryptExportKey(hKey, IntPtr.Zero, 8U, 0U, array, ref num))
			{
				sec = Marshal.GetLastWin32Error();
				if (sec != 234)
				{
					return false;
				}
				array = new byte[num];
				if (!SPAdvApi32.UnsafeNativeMethods.CryptExportKey(hKey, IntPtr.Zero, 8U, 0U, array, ref num))
				{
					sec = Marshal.GetLastWin32Error();
					return false;
				}
			}
			rgbProtectedKey = array;
			return true;
		}

		// Token: 0x06016E11 RID: 93713 RVA: 0x008BCE78 File Offset: 0x008BB078
		private static bool GetProviderAndKey(byte[] rgbProtectedKey, out IntPtr hProv, out IntPtr hKey, out int sec)
		{
			hProv = IntPtr.Zero;
			hKey = IntPtr.Zero;
			sec = 0;
			if (!SPAdvApi32.UnsafeNativeMethods.CryptAcquireContext(out hProv, null, null, 24U, 4026531904U))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			bool flag;
			try
			{
				if (!SPAdvApi32.UnsafeNativeMethods.CryptImportKey(hProv, rgbProtectedKey, (uint)rgbProtectedKey.Length, IntPtr.Zero, 0U, out hKey))
				{
					sec = Marshal.GetLastWin32Error();
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			catch
			{
				if (hProv != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(hProv, 0U);
				}
				throw;
			}
			return flag;
		}

		// Token: 0x06016E12 RID: 93714 RVA: 0x008BCF14 File Offset: 0x008BB114
		internal static bool DeriveProtectedKey(SecureString sstrPassphrase, out byte[] rgbProtectedKey, out int sec)
		{
			rgbProtectedKey = null;
			sec = 0;
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			IntPtr zero3 = IntPtr.Zero;
			if (!SPAdvApi32.UnsafeNativeMethods.CryptAcquireContext(out zero, null, null, 24U, 4026531904U))
			{
				sec = Marshal.GetLastWin32Error();
				return false;
			}
			bool flag;
			try
			{
				if (!SPAdvApi32.UnsafeNativeMethods.CryptCreateHash(zero, 32782U, IntPtr.Zero, 0U, out zero2))
				{
					sec = Marshal.GetLastWin32Error();
					flag = false;
				}
				else
				{
					byte[] bytes = new UnicodeEncoding().GetBytes(SPSecureString.ToString(sstrPassphrase));
					if (!SPAdvApi32.UnsafeNativeMethods.CryptHashData(zero2, bytes, (uint)bytes.Length, 0U))
					{
						sec = Marshal.GetLastWin32Error();
						flag = false;
					}
					else if (!SPAdvApi32.UnsafeNativeMethods.CryptDeriveKey(zero, 26128U, zero2, 16777221U, out zero3))
					{
						sec = Marshal.GetLastWin32Error();
						flag = false;
					}
					else
					{
						flag = SPAdvApi32.ExportAndProtectKey(zero3, out rgbProtectedKey, out sec);
					}
				}
			}
			finally
			{
				if (zero3 != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptDestroyKey(zero3);
				}
				if (zero2 != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptDestroyHash(zero2);
				}
				if (zero != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(zero, 0U);
				}
			}
			return flag;
		}

		// Token: 0x06016E13 RID: 93715 RVA: 0x008BD020 File Offset: 0x008BB220
		internal static bool EncryptWithProtectedKey(SecureString sstrPassphrase, byte[] rgbProtectedKey, out byte[] rgbEncryptedPassphrase, out int sec)
		{
			rgbEncryptedPassphrase = null;
			sec = 0;
			byte[] array = new UnicodeEncoding().GetBytes(SPSecureString.ToString(sstrPassphrase));
			if (rgbProtectedKey == null)
			{
				rgbEncryptedPassphrase = array;
				return true;
			}
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			if (!SPAdvApi32.GetProviderAndKey(rgbProtectedKey, out zero, out zero2, out sec))
			{
				return false;
			}
			bool flag;
			try
			{
				uint num = (uint)array.Length;
				uint num2 = num;
				if (!SPAdvApi32.UnsafeNativeMethods.CryptEncrypt(zero2, IntPtr.Zero, true, 0U, array, ref num2, num))
				{
					sec = Marshal.GetLastWin32Error();
					if (sec != 234)
					{
						return false;
					}
					byte[] array2 = new byte[num2];
					array.CopyTo(array2, 0);
					array = array2;
					if (!SPAdvApi32.UnsafeNativeMethods.CryptEncrypt(zero2, IntPtr.Zero, true, 0U, array, ref num, num2))
					{
						sec = Marshal.GetLastWin32Error();
						return false;
					}
				}
				rgbEncryptedPassphrase = array;
				flag = true;
			}
			finally
			{
				if (zero2 != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptDestroyKey(zero2);
				}
				if (zero != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(zero, 0U);
				}
			}
			return flag;
		}

		// Token: 0x06016E14 RID: 93716 RVA: 0x008BD110 File Offset: 0x008BB310
		internal static bool DecryptWithProtectedKey(byte[] rgbEncryptedPassphrase, byte[] rgbProtectedKey, out SecureString sstrPassphrase, out int sec)
		{
			sstrPassphrase = null;
			sec = 0;
			uint num = (uint)rgbEncryptedPassphrase.Length;
			if (rgbProtectedKey == null)
			{
				sstrPassphrase = SPSecureString.FromString(new UnicodeEncoding().GetString(rgbEncryptedPassphrase, 0, (int)num));
				return true;
			}
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			if (!SPAdvApi32.GetProviderAndKey(rgbProtectedKey, out zero, out zero2, out sec))
			{
				return false;
			}
			bool flag;
			try
			{
				byte[] array = new byte[num];
				rgbEncryptedPassphrase.CopyTo(array, 0);
				if (!SPAdvApi32.UnsafeNativeMethods.CryptDecrypt(zero2, IntPtr.Zero, true, 0U, array, ref num))
				{
					sec = Marshal.GetLastWin32Error();
					flag = false;
				}
				else
				{
					sstrPassphrase = SPSecureString.FromString(new UnicodeEncoding().GetString(array, 0, (int)num));
					flag = true;
				}
			}
			finally
			{
				if (zero2 != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptDestroyKey(zero2);
				}
				if (zero != IntPtr.Zero)
				{
					SPAdvApi32.UnsafeNativeMethods.CryptReleaseContext(zero, 0U);
				}
			}
			return flag;
		}

		// Token: 0x06016E15 RID: 93717 RVA: 0x008BD1E0 File Offset: 0x008BB3E0
		internal static string LookupAccountByWellKnownSidType(SPAdvApi32.WELL_KNOWN_SID_TYPE sidType)
		{
			int num = SPAdvApi32.SECURITY_MAX_SID_SIZE * 8;
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			string text;
			try
			{
				if (!SPAdvApi32.UnsafeNativeMethods.CreateWellKnownSid(sidType, IntPtr.Zero, intPtr, ref num))
				{
					throw new Win32Exception();
				}
				SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeUnknown;
				int num2 = 256;
				StringBuilder stringBuilder = new StringBuilder(num2);
				int num3 = 256;
				StringBuilder stringBuilder2 = new StringBuilder(num3);
				if (!SPAdvApi32.UnsafeNativeMethods.LookupAccountSid(null, intPtr, stringBuilder2, ref num3, stringBuilder, ref num2, ref sid_NAME_USE))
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

		// Token: 0x06016E16 RID: 93718 RVA: 0x008BD280 File Offset: 0x008BB480
		internal static byte[] LookupAccountName(string strAccountName)
		{
			string text;
			return SPAdvApi32.LookupAccountName(strAccountName, out text);
		}

		// Token: 0x06016E17 RID: 93719 RVA: 0x008BD298 File Offset: 0x008BB498
		internal static byte[] LookupAccountName(string strAccountName, out string strDomainName)
		{
			SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeUser;
			return SPAdvApi32.LookupAccountName(strAccountName, out strDomainName, out sid_NAME_USE);
		}

		// Token: 0x06016E18 RID: 93720 RVA: 0x008BD2B0 File Offset: 0x008BB4B0
		internal static byte[] LookupAccountName(string strAccountName, out string strDomainName, out SPAdvApi32.SID_NAME_USE sidUse)
		{
			if (strAccountName == null)
			{
				throw new ArgumentNullException("strAccountName");
			}
			int num = 0;
			int num2 = 64;
			StringBuilder stringBuilder = new StringBuilder(num2);
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			byte[] array;
			try
			{
				if (!SPAdvApi32.UnsafeNativeMethods.LookupAccountName(null, strAccountName, intPtr, ref num, stringBuilder, ref num2, out sidUse))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					if (lastWin32Error != 122)
					{
						throw new Win32Exception(lastWin32Error, strAccountName);
					}
					if (num > 0)
					{
						intPtr = Marshal.ReAllocHGlobal(intPtr, new IntPtr(num));
					}
					if (64 < num2)
					{
						stringBuilder.EnsureCapacity(num2);
					}
					if (!SPAdvApi32.UnsafeNativeMethods.LookupAccountName(null, strAccountName, intPtr, ref num, stringBuilder, ref num2, out sidUse))
					{
						throw new Win32Exception(Marshal.GetLastWin32Error(), strAccountName);
					}
				}
				array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				strDomainName = stringBuilder.ToString();
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			return array;
		}

		// Token: 0x06016E19 RID: 93721 RVA: 0x008BD380 File Offset: 0x008BB580
		internal static void LsaAddAccountRights(string strAccountName, string strUserRight)
		{
			if (strAccountName == null || strUserRight == null)
			{
				throw new ArgumentNullException();
			}
			byte[] array = SPAdvApi32.LookupAccountName(strAccountName);
			SPAdvApi32.LSA_OBJECT_ATTRIBUTES lsa_OBJECT_ATTRIBUTES = new SPAdvApi32.LSA_OBJECT_ATTRIBUTES();
			IntPtr zero;
			SPAdvApi32.NTSTATUS ntstatus = SPAdvApi32.UnsafeNativeMethods.LsaOpenPolicy(null, lsa_OBJECT_ATTRIBUTES, SPAdvApi32.PolicyAccessMask.POLICY_CREATE_ACCOUNT | SPAdvApi32.PolicyAccessMask.POLICY_LOOKUP_NAMES, out zero);
			if (ntstatus != SPAdvApi32.NTSTATUS.STATUS_SUCCESS)
			{
				throw new Win32Exception((int)ntstatus, strAccountName);
			}
			try
			{
				SPAdvApi32.LSA_UNICODE_STRING lsa_UNICODE_STRING = new SPAdvApi32.LSA_UNICODE_STRING(strUserRight);
				ntstatus = SPAdvApi32.UnsafeNativeMethods.LsaAddAccountRights(zero, array, lsa_UNICODE_STRING, 1U);
				if (ntstatus != SPAdvApi32.NTSTATUS.STATUS_SUCCESS)
				{
					throw new Win32Exception((int)ntstatus, strAccountName);
				}
			}
			finally
			{
				SPAdvApi32.UnsafeNativeMethods.LsaClose(zero);
				zero = IntPtr.Zero;
			}
		}

		// Token: 0x06016E1A RID: 93722 RVA: 0x008BD400 File Offset: 0x008BB600
		internal static bool ImpersonateAnonymousToken()
		{
			IntPtr currentThread = SPKernel32.GetCurrentThread();
			if (!(currentThread != IntPtr.Zero))
			{
				return false;
			}
			if (!SPAdvApi32.UnsafeNativeMethods.ImpersonateAnonymousToken(currentThread))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06016E1B RID: 93723 RVA: 0x008BD438 File Offset: 0x008BB638
		internal static string GetServiceControllerUsername(string username, IdentityType identityType, string servicename)
		{
			switch (identityType)
			{
			case IdentityType.LocalSystem:
				return ".\\LocalSystem";
			case IdentityType.LocalService:
				return "NT AUTHORITY\\LocalService";
			case IdentityType.NetworkService:
				return "NT AUTHORITY\\NetworkService";
			default:
				if (identityType != IdentityType.WindowsServiceVirtualAccount)
				{
					return username;
				}
				return SPUserUtility.GetNTServiceVirtualAccountName(servicename);
			}
		}

		// Token: 0x06016E1C RID: 93724 RVA: 0x008BD47C File Offset: 0x008BB67C
		internal static string GetServiceControllerPassword(IdentityType identityType, SecureString sstrPassword)
		{
			string text;
			switch (identityType)
			{
			case IdentityType.LocalSystem:
				text = string.Empty;
				break;
			case IdentityType.LocalService:
				text = string.Empty;
				break;
			case IdentityType.NetworkService:
				text = string.Empty;
				break;
			case IdentityType.SpecificUser:
				text = ((sstrPassword == null) ? string.Empty : SPSecureString.ToString(sstrPassword));
				break;
			default:
				if (identityType != IdentityType.WindowsServiceVirtualAccount)
				{
					throw new InvalidOperationException();
				}
				text = null;
				break;
			}
			return text;
		}

		// Token: 0x06016E1D RID: 93725 RVA: 0x008BD4E0 File Offset: 0x008BB6E0
		internal static bool ServiceExists(string strServiceName)
		{
			bool flag = false;
			try
			{
				using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, (SPAdvApi32.ServiceControlManagerAccessRights)131072))
				{
					if (!spserviceSafeHandle.IsInvalid)
					{
						using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, strServiceName, 1U))
						{
							flag = !spserviceSafeHandle2.IsInvalid;
						}
					}
				}
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x06016E1E RID: 93726 RVA: 0x008BD560 File Offset: 0x008BB760
		internal static void ChangeServiceConfiguration(string strServiceName, string strAccountName, SecureString sstrPassword, IdentityType identityType, bool bDontRestartService)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPAdvApi32.ChangeServiceConfiguration ({0},{1},{2},{3})", new object[] { strServiceName, strAccountName, identityType, bDontRestartService }) });
			string serviceControllerUsername = SPAdvApi32.GetServiceControllerUsername(strAccountName, identityType, strServiceName);
			string text;
			if (SPUserUtility.VirtualAccountEnabled)
			{
				text = SPAdvApi32.GetServiceControllerPassword(identityType, sstrPassword);
			}
			else
			{
				text = ((sstrPassword == null) ? string.Empty : SPSecureString.ToString(sstrPassword));
			}
			using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
			{
				if (spserviceSafeHandle.IsInvalid)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
				}
				using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, strServiceName, 3U))
				{
					if (spserviceSafeHandle2.IsInvalid)
					{
						throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
					}
					if (!SPAdvApi32.UnsafeNativeMethods.ChangeServiceConfig(spserviceSafeHandle2, SPAdvApi32.ServiceType.SERVICE_NO_CHANGE, SPAdvApi32.ServiceStartType.SERVICE_NO_CHANGE, SPAdvApi32.ServiceErrorControlType.SERVICE_NO_CHANGE, null, null, IntPtr.Zero, null, serviceControllerUsername, text, null))
					{
						throw new Win32Exception(Marshal.GetLastWin32Error(), string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[] { strServiceName, serviceControllerUsername }));
					}
					if (identityType == IdentityType.SpecificUser)
					{
						SPAdvApi32.LsaAddAccountRights(strAccountName, "SeServiceLogonRight");
					}
					if (!bDontRestartService)
					{
						SPAdvApi32.QUERY_SERVICE_CONFIG query_SERVICE_CONFIG = new SPAdvApi32.QUERY_SERVICE_CONFIG();
						int num = 0;
						if (!SPAdvApi32.UnsafeNativeMethods.QueryServiceConfig(spserviceSafeHandle2, query_SERVICE_CONFIG, Marshal.SizeOf(query_SERVICE_CONFIG), out num) && Marshal.GetLastWin32Error() != 122)
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
						}
						if (query_SERVICE_CONFIG.dwStartType != 4)
						{
							try
							{
								if (SPAdvApi32.StopService(strServiceName))
								{
									try
									{
										SPAdvApi32.StartService(strServiceName);
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to complete SPAdvApi32.StartService operation: {0}", new object[] { ex });
									}
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to complete SPAdvApi32.StopService operation: {0}", new object[] { ex2 });
								throw;
							}
						}
					}
				}
			}
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPAdvApi32.ChangeServiceConfiguration" });
		}

		// Token: 0x06016E1F RID: 93727 RVA: 0x008BD7C8 File Offset: 0x008BB9C8
		internal static void CheckRestartService(string strServiceName)
		{
			SPAdvApi32.CheckRestartService(strServiceName, false);
		}

		// Token: 0x06016E20 RID: 93728 RVA: 0x008BD7D4 File Offset: 0x008BB9D4
		internal static void CheckRestartService(string strServiceName, bool restartInDifferentProcess)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPAdvApi32.CheckRestartService({0})", new object[] { strServiceName }) });
			using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
			{
				if (spserviceSafeHandle.IsInvalid)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
				}
				using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, strServiceName, 17U))
				{
					if (spserviceSafeHandle2.IsInvalid)
					{
						throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
					}
					SPAdvApi32.QUERY_SERVICE_CONFIG query_SERVICE_CONFIG = new SPAdvApi32.QUERY_SERVICE_CONFIG();
					int num = 0;
					if (!SPAdvApi32.UnsafeNativeMethods.QueryServiceConfig(spserviceSafeHandle2, query_SERVICE_CONFIG, Marshal.SizeOf(query_SERVICE_CONFIG), out num) && Marshal.GetLastWin32Error() != 122)
					{
						throw new Win32Exception(Marshal.GetLastWin32Error(), strServiceName);
					}
					if (query_SERVICE_CONFIG.dwStartType != 4)
					{
						try
						{
							SPAdvApi32.RestartService(strServiceName, restartInDifferentProcess);
						}
						catch
						{
						}
					}
				}
			}
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { "Exiting SPAdvApi32.CheckRestartService" });
		}

		// Token: 0x06016E21 RID: 93729 RVA: 0x008BD908 File Offset: 0x008BBB08
		internal static void StartService(string strServiceName)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entered SPAdvApi32.StartService({0})", new object[] { strServiceName });
			if (!SPAdvApi32.ServiceExists(strServiceName))
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Start service {0} will not be successful. Service does not exist or is not accessible.", new object[] { strServiceName });
			}
			using (ServiceController serviceController = new ServiceController(strServiceName))
			{
				TimeSpan timeSpan = new TimeSpan(0, 0, 180);
				switch (serviceController.Status)
				{
				case ServiceControllerStatus.Stopped:
					serviceController.Start();
					break;
				case ServiceControllerStatus.StopPending:
					serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeSpan);
					serviceController.Start();
					break;
				case ServiceControllerStatus.Running:
					return;
				case ServiceControllerStatus.PausePending:
					serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeSpan);
					serviceController.Continue();
					break;
				case ServiceControllerStatus.Paused:
					serviceController.Continue();
					break;
				}
				serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
			}
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.StartService");
		}

		// Token: 0x06016E22 RID: 93730 RVA: 0x008BDA04 File Offset: 0x008BBC04
		internal static bool IsServiceRunning(string strServiceName)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Entered SPAdvApi32.IsServiceRunning({0})", new object[] { strServiceName }) });
			bool flag;
			using (ServiceController serviceController = new ServiceController(strServiceName))
			{
				flag = serviceController.Status == ServiceControllerStatus.Running;
			}
			return flag;
		}

		// Token: 0x06016E23 RID: 93731 RVA: 0x008BDA78 File Offset: 0x008BBC78
		internal static bool StopService(string strServiceName)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entered SPAdvApi32.StopService({0})", new object[] { strServiceName });
			if (!SPAdvApi32.ServiceExists(strServiceName))
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot stop service {0}. Service does not exist or is not accessible.", new object[] { strServiceName });
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.StopService without stopping service.");
				return false;
			}
			using (ServiceController serviceController = new ServiceController(strServiceName))
			{
				int num = 180;
				if (strServiceName == "AppFabricCachingService")
				{
					num = 1200;
				}
				TimeSpan timeSpan = new TimeSpan(0, 0, num);
				switch (serviceController.Status)
				{
				case ServiceControllerStatus.Stopped:
					return false;
				case ServiceControllerStatus.StartPending:
					serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
					serviceController.Stop();
					break;
				case ServiceControllerStatus.Running:
					serviceController.Stop();
					break;
				case ServiceControllerStatus.ContinuePending:
					serviceController.WaitForStatus(ServiceControllerStatus.Running, timeSpan);
					serviceController.Stop();
					break;
				case ServiceControllerStatus.PausePending:
					serviceController.WaitForStatus(ServiceControllerStatus.Paused, timeSpan);
					serviceController.Stop();
					break;
				case ServiceControllerStatus.Paused:
					serviceController.Stop();
					break;
				}
				serviceController.WaitForStatus(ServiceControllerStatus.Stopped, timeSpan);
			}
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.StopService");
			return true;
		}

		// Token: 0x06016E24 RID: 93732 RVA: 0x008BDBBC File Offset: 0x008BBDBC
		internal static bool RestartService(string serviceName)
		{
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Entered SPAdvApi32.RestartService({0})", new object[] { serviceName });
			SPAdvApi32.StopService(serviceName);
			SPAdvApi32.StartService(serviceName);
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exiting SPAdvApi32.RestartService({0})", new object[] { serviceName });
			return true;
		}

		// Token: 0x06016E25 RID: 93733 RVA: 0x008BDC14 File Offset: 0x008BBE14
		internal static bool RestartService(string serviceName, bool restartInDifferentProcess)
		{
			if (!restartInDifferentProcess)
			{
				return SPAdvApi32.RestartService(serviceName);
			}
			Process process = Process.Start(new ProcessStartInfo
			{
				FileName = SPAdministrationServiceUtilities.GetRootSetupPath("16\\bin\\stsadm.exe"),
				Arguments = "restartservice " + serviceName,
				UseShellExecute = false
			});
			DateTime dateTime = DateTime.Now.AddMinutes(10.0);
			while (!process.HasExited)
			{
				TimeSpan timeSpan = new TimeSpan(0, 0, 2);
				Thread.Sleep(timeSpan);
				if (DateTime.Now > dateTime)
				{
					break;
				}
			}
			if (!process.HasExited)
			{
				process.Kill();
				throw new InvalidOperationException();
			}
			return true;
		}

		// Token: 0x06016E26 RID: 93734 RVA: 0x008BDCB4 File Offset: 0x008BBEB4
		internal static int GetServiceStartupType(string serviceName)
		{
			using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ENUMERATE_SERVICE))
			{
				if (!spserviceSafeHandle.IsInvalid)
				{
					using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, serviceName, 1U))
					{
						if (spserviceSafeHandle2.IsInvalid)
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
						}
						SPAdvApi32.QUERY_SERVICE_CONFIG query_SERVICE_CONFIG = new SPAdvApi32.QUERY_SERVICE_CONFIG();
						int num = 0;
						if (!SPAdvApi32.UnsafeNativeMethods.QueryServiceConfig(spserviceSafeHandle2, query_SERVICE_CONFIG, Marshal.SizeOf(query_SERVICE_CONFIG), out num) && 122 != Marshal.GetLastWin32Error())
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
						}
						return query_SERVICE_CONFIG.dwStartType;
					}
				}
				throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
			}
			int num2;
			return num2;
		}

		// Token: 0x06016E27 RID: 93735 RVA: 0x008BDD68 File Offset: 0x008BBF68
		internal static void SetServiceStartupType(string serviceName, int startupType)
		{
			using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
			{
				if (!spserviceSafeHandle.IsInvalid)
				{
					using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, serviceName, 3U))
					{
						if (spserviceSafeHandle2.IsInvalid)
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
						}
						SPAdvApi32.QUERY_SERVICE_CONFIG query_SERVICE_CONFIG = new SPAdvApi32.QUERY_SERVICE_CONFIG();
						int num = 0;
						if (!SPAdvApi32.UnsafeNativeMethods.QueryServiceConfig(spserviceSafeHandle2, query_SERVICE_CONFIG, Marshal.SizeOf(query_SERVICE_CONFIG), out num) && 122 != Marshal.GetLastWin32Error())
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
						}
						if (query_SERVICE_CONFIG.dwStartType != startupType && !SPAdvApi32.UnsafeNativeMethods.ChangeServiceConfig(spserviceSafeHandle2, SPAdvApi32.ServiceType.SERVICE_NO_CHANGE, (SPAdvApi32.ServiceStartType)startupType, SPAdvApi32.ServiceErrorControlType.SERVICE_NO_CHANGE, null, null, IntPtr.Zero, null, null, null, null))
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
						}
						goto IL_00A6;
					}
					goto IL_009A;
					IL_00A6:
					return;
				}
				IL_009A:
				throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
			}
		}

		// Token: 0x06016E28 RID: 93736 RVA: 0x008BDE44 File Offset: 0x008BC044
		internal static void EnableFailureActionsForServiceErrors(string serviceName)
		{
			using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle = SPAdvApi32.UnsafeNativeMethods.OpenSCManager(null, null, SPAdvApi32.ServiceControlManagerAccessRights.SC_MANAGER_ALL_ACCESS))
			{
				if (spserviceSafeHandle.IsInvalid)
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
				}
				using (SPAdvApi32.SPServiceSafeHandle spserviceSafeHandle2 = SPAdvApi32.UnsafeNativeMethods.OpenService(spserviceSafeHandle, serviceName, 3U))
				{
					if (spserviceSafeHandle2.IsInvalid)
					{
						throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
					}
					SPAdvApi32.SERVICE_FAILURE_ACTIONS_FLAG service_FAILURE_ACTIONS_FLAG = new SPAdvApi32.SERVICE_FAILURE_ACTIONS_FLAG();
					service_FAILURE_ACTIONS_FLAG.fFailureActionsOnNonCrashFailures = true;
					IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(service_FAILURE_ACTIONS_FLAG));
					try
					{
						Marshal.StructureToPtr(service_FAILURE_ACTIONS_FLAG, intPtr, false);
						if (!SPAdvApi32.UnsafeNativeMethods.ChangeServiceConfig2(spserviceSafeHandle2, SPAdvApi32.ServiceConfigInfoLevel.SERVICE_CONFIG_FAILURE_ACTIONS_FLAG, intPtr))
						{
							throw new Win32Exception(Marshal.GetLastWin32Error(), serviceName);
						}
						ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully enabled failure actions when errors occur for the service: {0}", new object[] { serviceName });
					}
					finally
					{
						Marshal.FreeHGlobal(intPtr);
					}
				}
			}
		}

		// Token: 0x0400E9CC RID: 59852
		private const string AdvApi = "Advapi32.dll";

		// Token: 0x0400E9CD RID: 59853
		internal const uint ALG_CLASS_ANY = 0U;

		// Token: 0x0400E9CE RID: 59854
		internal const uint ALG_CLASS_DATA_ENCRYPT = 24576U;

		// Token: 0x0400E9CF RID: 59855
		internal const uint ALG_CLASS_HASH = 32768U;

		// Token: 0x0400E9D0 RID: 59856
		internal const uint ALG_CLASS_ALL = 57344U;

		// Token: 0x0400E9D1 RID: 59857
		internal const uint ALG_TYPE_ANY = 0U;

		// Token: 0x0400E9D2 RID: 59858
		internal const uint ALG_TYPE_BLOCK = 1536U;

		// Token: 0x0400E9D3 RID: 59859
		internal const uint ALG_SID_ANY = 0U;

		// Token: 0x0400E9D4 RID: 59860
		internal const uint ALG_SID_DES = 1U;

		// Token: 0x0400E9D5 RID: 59861
		internal const uint ALG_SID_3DES = 3U;

		// Token: 0x0400E9D6 RID: 59862
		internal const uint ALG_SID_3DES_112 = 9U;

		// Token: 0x0400E9D7 RID: 59863
		internal const uint ALG_SID_AES_128 = 14U;

		// Token: 0x0400E9D8 RID: 59864
		internal const uint ALG_SID_AES_192 = 15U;

		// Token: 0x0400E9D9 RID: 59865
		internal const uint ALG_SID_AES_256 = 16U;

		// Token: 0x0400E9DA RID: 59866
		internal const uint ALG_SID_AES = 17U;

		// Token: 0x0400E9DB RID: 59867
		internal const uint ALG_SID_MD5 = 3U;

		// Token: 0x0400E9DC RID: 59868
		internal const uint ALG_SID_SHA = 4U;

		// Token: 0x0400E9DD RID: 59869
		internal const uint ALG_SID_SHA1 = 4U;

		// Token: 0x0400E9DE RID: 59870
		internal const uint ALG_SID_SHA_256 = 12U;

		// Token: 0x0400E9DF RID: 59871
		internal const uint ALG_SID_SHA_384 = 13U;

		// Token: 0x0400E9E0 RID: 59872
		internal const uint ALG_SID_SHA_512 = 14U;

		// Token: 0x0400E9E1 RID: 59873
		internal const uint CALG_MD5 = 32771U;

		// Token: 0x0400E9E2 RID: 59874
		internal const uint CALG_SHA = 32772U;

		// Token: 0x0400E9E3 RID: 59875
		internal const uint CALG_SHA1 = 32772U;

		// Token: 0x0400E9E4 RID: 59876
		internal const uint CALG_DES = 26113U;

		// Token: 0x0400E9E5 RID: 59877
		internal const uint CALG_3DES_112 = 26121U;

		// Token: 0x0400E9E6 RID: 59878
		internal const uint CALG_3DES = 26115U;

		// Token: 0x0400E9E7 RID: 59879
		internal const uint CALG_AES_128 = 26126U;

		// Token: 0x0400E9E8 RID: 59880
		internal const uint CALG_AES_192 = 26127U;

		// Token: 0x0400E9E9 RID: 59881
		internal const uint CALG_AES_256 = 26128U;

		// Token: 0x0400E9EA RID: 59882
		internal const uint CALG_AES = 26129U;

		// Token: 0x0400E9EB RID: 59883
		internal const uint CALG_SHA_256 = 32780U;

		// Token: 0x0400E9EC RID: 59884
		internal const uint CALG_SHA_384 = 32781U;

		// Token: 0x0400E9ED RID: 59885
		internal const uint CALG_SHA_512 = 32782U;

		// Token: 0x0400E9EE RID: 59886
		internal const uint CRYPT_VERIFYCONTEXT = 4026531840U;

		// Token: 0x0400E9EF RID: 59887
		internal const uint CRYPT_NEWKEYSET = 8U;

		// Token: 0x0400E9F0 RID: 59888
		internal const uint CRYPT_DELETEKEYSET = 16U;

		// Token: 0x0400E9F1 RID: 59889
		internal const uint CRYPT_MACHINE_KEYSET = 32U;

		// Token: 0x0400E9F2 RID: 59890
		internal const uint CRYPT_SILENT = 64U;

		// Token: 0x0400E9F3 RID: 59891
		internal const uint CRYPT_EXPORTABLE = 1U;

		// Token: 0x0400E9F4 RID: 59892
		internal const uint CRYPT_CREATE_SALT = 4U;

		// Token: 0x0400E9F5 RID: 59893
		internal const uint CRYPT_UPDATE_KEY = 8U;

		// Token: 0x0400E9F6 RID: 59894
		internal const uint CRYPT_NO_SALT = 16U;

		// Token: 0x0400E9F7 RID: 59895
		internal const uint SIMPLEBLOB = 1U;

		// Token: 0x0400E9F8 RID: 59896
		internal const uint PUBLICKEYBLOB = 6U;

		// Token: 0x0400E9F9 RID: 59897
		internal const uint PRIVATEKEYBLOB = 7U;

		// Token: 0x0400E9FA RID: 59898
		internal const uint PLAINTEXTKEYBLOB = 8U;

		// Token: 0x0400E9FB RID: 59899
		internal const uint OPAQUEKEYBLOB = 9U;

		// Token: 0x0400E9FC RID: 59900
		internal const uint PROV_RSA_FULL = 1U;

		// Token: 0x0400E9FD RID: 59901
		internal const uint PROV_RSA_AES = 24U;

		// Token: 0x0400E9FE RID: 59902
		internal const uint CRYPTPROTECT_UI_FORBIDDEN = 1U;

		// Token: 0x0400E9FF RID: 59903
		internal const uint CRYPTPROTECT_LOCAL_MACHINE = 4U;

		// Token: 0x0400EA00 RID: 59904
		internal const uint CRYPTPROTECT_CRED_SYNC = 8U;

		// Token: 0x0400EA01 RID: 59905
		internal const uint CRYPTPROTECT_AUDIT = 16U;

		// Token: 0x0400EA02 RID: 59906
		internal const uint HP_HASHVAL = 2U;

		// Token: 0x0400EA03 RID: 59907
		internal const uint HP_HASHSIZE = 4U;

		// Token: 0x0400EA04 RID: 59908
		internal const int SID_MAX_SUB_AUTHORITIES = 15;

		// Token: 0x0400EA05 RID: 59909
		internal static readonly int SECURITY_MAX_SID_SIZE = 8 + 15 * IntPtr.Size;

		// Token: 0x02002454 RID: 9300
		[SuppressUnmanagedCodeSecurity]
		[SuppressUnmanagedCodeSecurity]
		internal class UnsafeNativeMethods
		{
			// Token: 0x06016E2A RID: 93738
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptAcquireContext(out IntPtr phProv, string pszContainer, string pszProvider, uint dwProvType, uint dwFlags);

			// Token: 0x06016E2B RID: 93739
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptReleaseContext(IntPtr hProv, uint dwFlags);

			// Token: 0x06016E2C RID: 93740
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptCreateHash(IntPtr hProv, uint Algid, IntPtr hKey, uint dwFlags, out IntPtr phHash);

			// Token: 0x06016E2D RID: 93741
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptDestroyHash(IntPtr hHash);

			// Token: 0x06016E2E RID: 93742
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptHashData(IntPtr hHash, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] pbData, uint dwDataLen, uint dwFlags);

			// Token: 0x06016E2F RID: 93743
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptDeriveKey(IntPtr hProv, uint Algid, IntPtr hBaseData, uint dwFlags, out IntPtr phKey);

			// Token: 0x06016E30 RID: 93744
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptDestroyKey(IntPtr hKey);

			// Token: 0x06016E31 RID: 93745
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptExportKey(IntPtr hKey, IntPtr hExpKey, uint dwBlobType, uint dwFlags, [MarshalAs(UnmanagedType.LPArray)] [Out] byte[] pbData, ref uint pdwDataLen);

			// Token: 0x06016E32 RID: 93746
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptImportKey(IntPtr hProv, [MarshalAs(UnmanagedType.LPArray)] [In] byte[] pbData, uint dwDataLen, IntPtr hPubKey, uint dwFlags, out IntPtr phKey);

			// Token: 0x06016E33 RID: 93747
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptGenKey(IntPtr hProv, uint Algid, uint dwFlags, out IntPtr phKey);

			// Token: 0x06016E34 RID: 93748
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CryptEncrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] byte[] pbData, ref uint pdwDataLen, uint dwBufLen);

			// Token: 0x06016E35 RID: 93749
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CryptDecrypt(IntPtr hKey, IntPtr hHash, bool Final, uint dwFlags, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] byte[] pbData, ref uint pdwDataLen);

			// Token: 0x06016E36 RID: 93750
			[DllImport("Advapi32.dll", SetLastError = true)]
			internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, out uint data, ref uint length, uint flags);

			// Token: 0x06016E37 RID: 93751
			[DllImport("Advapi32.dll", SetLastError = true)]
			internal static extern bool CryptGetHashParam(IntPtr hHash, uint param, [MarshalAs(UnmanagedType.LPArray)] [Out] byte[] digest, ref uint length, uint flags);

			// Token: 0x06016E38 RID: 93752
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern uint GetSecurityDescriptorDacl(IntPtr pSecurityDescriptor, out int lpbDaclPresent, ref IntPtr pDacl, out int lpbDaclDefaulted);

			// Token: 0x06016E39 RID: 93753
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern void BuildExplicitAccessWithName(IntPtr pExplicitAccess, string pTrusteeName, uint AccessPermissions, SPAdvApi32.ACCESS_MODE AccessMode, SPAdvApi32.INHERITANCE_MODE Inheritance);

			// Token: 0x06016E3A RID: 93754
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern uint SetEntriesInAcl(uint cCountOfExplicitEntries, IntPtr pExplicitAccess, IntPtr OldAcl, out IntPtr NewAcl);

			// Token: 0x06016E3B RID: 93755
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern uint InitializeSecurityDescriptor(IntPtr pSecurityDescriptor, SPAdvApi32.SecurityDescriptorRevision dwRevision);

			// Token: 0x06016E3C RID: 93756
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern uint SetSecurityDescriptorDacl(IntPtr pSecurityDescriptor, int bDaclPresent, IntPtr pDacl, int bDaclDefaulted);

			// Token: 0x06016E3D RID: 93757
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CreateWellKnownSid(SPAdvApi32.WELL_KNOWN_SID_TYPE WellKnownSidType, IntPtr DomainSid, IntPtr pSid, ref int cbSid);

			// Token: 0x06016E3E RID: 93758
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool LookupAccountSid(string SystemName, IntPtr Sid, StringBuilder Name, ref int cbName, StringBuilder DomainName, ref int cbDomainName, ref SPAdvApi32.SID_NAME_USE peUse);

			// Token: 0x06016E3F RID: 93759
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool LookupAccountName(string lpSystemName, string lpAccountName, IntPtr Sid, ref int cbSid, [Out] StringBuilder ReferencedDomainName, ref int cchReferencedDomainName, out SPAdvApi32.SID_NAME_USE peUse);

			// Token: 0x06016E40 RID: 93760
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool LogonUser(string UserName, string Domain, string Password, SPAdvApi32.LogonType LogonType, SPAdvApi32.LogonProvider LogonProvider, out SPAdvApi32.SPLogonUserSafeHandle phToken);

			// Token: 0x06016E41 RID: 93761
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

			// Token: 0x06016E42 RID: 93762
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool SetThreadToken(IntPtr Thread, IntPtr Token);

			// Token: 0x06016E43 RID: 93763
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool OpenThreadToken(IntPtr ThreadHandle, SPAdvApi32.TokenAccessRights DesiredAccess, bool OpenAsSelf, out IntPtr TokenHandle);

			// Token: 0x06016E44 RID: 93764
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool OpenProcessToken(IntPtr ProcessHandle, SPAdvApi32.TokenAccessRights DesiredAccess, out IntPtr TokenHandle);

			// Token: 0x06016E45 RID: 93765
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "ImpersonateSelf", SetLastError = true)]
			internal static extern bool Win32ImpersonateSelf(SPAdvApi32.SECURITY_IMPERSONATION_LEVEL ImpersonationLevel);

			// Token: 0x06016E46 RID: 93766
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CheckTokenMembership(IntPtr hToken, ref IntPtr Sid, ref bool pfIsMember);

			// Token: 0x06016E47 RID: 93767
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool ConvertStringSidToSid(string stringSid, out IntPtr pSid);

			// Token: 0x06016E48 RID: 93768
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern SPAdvApi32.NTSTATUS LsaOpenPolicy([MarshalAs(UnmanagedType.LPStruct)] SPAdvApi32.LSA_UNICODE_STRING SystemName, [MarshalAs(UnmanagedType.LPStruct)] SPAdvApi32.LSA_OBJECT_ATTRIBUTES ObjectAttributes, SPAdvApi32.PolicyAccessMask DesiredAccess, out IntPtr PolicyHandle);

			// Token: 0x06016E49 RID: 93769
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern SPAdvApi32.NTSTATUS LsaAddAccountRights(IntPtr PolicyHandle, byte[] AccountSid, [MarshalAs(UnmanagedType.LPStruct)] SPAdvApi32.LSA_UNICODE_STRING UserRights, uint CountOfRights);

			// Token: 0x06016E4A RID: 93770
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern SPAdvApi32.NTSTATUS LsaClose(IntPtr ObjectHandle);

			// Token: 0x06016E4B RID: 93771
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool ImpersonateAnonymousToken(IntPtr threadHandle);

			// Token: 0x06016E4C RID: 93772
			[DllImport("Kernel32.DLL", CharSet = CharSet.Unicode)]
			public static extern IntPtr LocalFree(IntPtr hlocal);

			// Token: 0x06016E4D RID: 93773
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern SPAdvApi32.SPServiceSafeHandle OpenSCManager(string lpMachineName, string lpDatabaseName, SPAdvApi32.ServiceControlManagerAccessRights desiredAccess);

			// Token: 0x06016E4E RID: 93774
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern SPAdvApi32.SPServiceSafeHandle OpenService(SPAdvApi32.SPServiceSafeHandle hSCManager, string lpServiceName, uint desiredAccess);

			// Token: 0x06016E4F RID: 93775
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool CloseServiceHandle(IntPtr hSCObject);

			// Token: 0x06016E50 RID: 93776
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool QueryServiceConfig(SPAdvApi32.SPServiceSafeHandle hService, IntPtr lpServiceConfig, int cbBufSize, out int cbBytesNeeded);

			// Token: 0x06016E51 RID: 93777
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool QueryServiceConfig(SPAdvApi32.SPServiceSafeHandle hService, [MarshalAs(UnmanagedType.LPStruct)] SPAdvApi32.QUERY_SERVICE_CONFIG lpServiceConfig, int cbBufSize, out int cbBytesNeeded);

			// Token: 0x06016E52 RID: 93778
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool ChangeServiceConfig(SPAdvApi32.SPServiceSafeHandle hService, SPAdvApi32.ServiceType dwServiceType, SPAdvApi32.ServiceStartType dwStartType, SPAdvApi32.ServiceErrorControlType dwErrorControl, string lpBinaryPathName, string lpLoadOrderGroup, IntPtr lpdwTagId, string lpDependencies, string lpServiceStartName, string lpPassword, string lpDisplayName);

			// Token: 0x06016E53 RID: 93779
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern bool ChangeServiceConfig2(SPAdvApi32.SPServiceSafeHandle hService, SPAdvApi32.ServiceConfigInfoLevel dwInfoLevel, IntPtr lpInfo);

			// Token: 0x06016E54 RID: 93780
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern uint QueryServiceObjectSecurity(SPAdvApi32.SPServiceSafeHandle hService, SPAdvApi32.SECURITY_INFORMATION dwSecurityInformation, IntPtr pSecurityDescriptor, uint cbBufSize, out uint cbBytesNeeded);

			// Token: 0x06016E55 RID: 93781
			[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern uint SetServiceObjectSecurity(SPAdvApi32.SPServiceSafeHandle hService, SPAdvApi32.SECURITY_INFORMATION dwSecurityInformation, IntPtr pSecurityDescriptor);
		}

		// Token: 0x02002455 RID: 9301
		internal enum WELL_KNOWN_SID_TYPE
		{
			// Token: 0x0400EA07 RID: 59911
			WinNullSid,
			// Token: 0x0400EA08 RID: 59912
			WinWorldSid,
			// Token: 0x0400EA09 RID: 59913
			WinLocalSid,
			// Token: 0x0400EA0A RID: 59914
			WinCreatorOwnerSid,
			// Token: 0x0400EA0B RID: 59915
			WinCreatorGroupSid,
			// Token: 0x0400EA0C RID: 59916
			WinCreatorOwnerServerSid,
			// Token: 0x0400EA0D RID: 59917
			WinCreatorGroupServerSid,
			// Token: 0x0400EA0E RID: 59918
			WinNtAuthoritySid,
			// Token: 0x0400EA0F RID: 59919
			WinDialupSid,
			// Token: 0x0400EA10 RID: 59920
			WinNetworkSid,
			// Token: 0x0400EA11 RID: 59921
			WinBatchSid,
			// Token: 0x0400EA12 RID: 59922
			WinInteractiveSid,
			// Token: 0x0400EA13 RID: 59923
			WinServiceSid,
			// Token: 0x0400EA14 RID: 59924
			WinAnonymousSid,
			// Token: 0x0400EA15 RID: 59925
			WinProxySid,
			// Token: 0x0400EA16 RID: 59926
			WinEnterpriseControllersSid,
			// Token: 0x0400EA17 RID: 59927
			WinSelfSid,
			// Token: 0x0400EA18 RID: 59928
			WinAuthenticatedUserSid,
			// Token: 0x0400EA19 RID: 59929
			WinRestrictedCodeSid,
			// Token: 0x0400EA1A RID: 59930
			WinTerminalServerSid,
			// Token: 0x0400EA1B RID: 59931
			WinRemoteLogonIdSid,
			// Token: 0x0400EA1C RID: 59932
			WinLogonIdsSid,
			// Token: 0x0400EA1D RID: 59933
			WinLocalSystemSid,
			// Token: 0x0400EA1E RID: 59934
			WinLocalServiceSid,
			// Token: 0x0400EA1F RID: 59935
			WinNetworkServiceSid,
			// Token: 0x0400EA20 RID: 59936
			WinBuiltinDomainSid,
			// Token: 0x0400EA21 RID: 59937
			WinBuiltinAdministratorsSid,
			// Token: 0x0400EA22 RID: 59938
			WinBuiltinUsersSid,
			// Token: 0x0400EA23 RID: 59939
			WinBuiltinGuestsSid,
			// Token: 0x0400EA24 RID: 59940
			WinBuiltinPowerUsersSid,
			// Token: 0x0400EA25 RID: 59941
			WinBuiltinAccountOperatorsSid,
			// Token: 0x0400EA26 RID: 59942
			WinBuiltinSystemOperatorsSid,
			// Token: 0x0400EA27 RID: 59943
			WinBuiltinPrintOperatorsSid,
			// Token: 0x0400EA28 RID: 59944
			WinBuiltinBackupOperatorsSid,
			// Token: 0x0400EA29 RID: 59945
			WinBuiltinReplicatorSid,
			// Token: 0x0400EA2A RID: 59946
			WinBuiltinPreWindows2000CompatibleAccessSid,
			// Token: 0x0400EA2B RID: 59947
			WinBuiltinRemoteDesktopUsersSid,
			// Token: 0x0400EA2C RID: 59948
			WinBuiltinNetworkConfigurationOperatorsSid,
			// Token: 0x0400EA2D RID: 59949
			WinAccountAdministratorSid,
			// Token: 0x0400EA2E RID: 59950
			WinAccountGuestSid,
			// Token: 0x0400EA2F RID: 59951
			WinAccountKrbtgtSid,
			// Token: 0x0400EA30 RID: 59952
			WinAccountDomainAdminsSid,
			// Token: 0x0400EA31 RID: 59953
			WinAccountDomainUsersSid,
			// Token: 0x0400EA32 RID: 59954
			WinAccountDomainGuestsSid,
			// Token: 0x0400EA33 RID: 59955
			WinAccountComputersSid,
			// Token: 0x0400EA34 RID: 59956
			WinAccountControllersSid,
			// Token: 0x0400EA35 RID: 59957
			WinAccountCertAdminsSid,
			// Token: 0x0400EA36 RID: 59958
			WinAccountSchemaAdminsSid,
			// Token: 0x0400EA37 RID: 59959
			WinAccountEnterpriseAdminsSid,
			// Token: 0x0400EA38 RID: 59960
			WinAccountPolicyAdminsSid,
			// Token: 0x0400EA39 RID: 59961
			WinAccountRasAndIasServersSid,
			// Token: 0x0400EA3A RID: 59962
			WinNTLMAuthenticationSid,
			// Token: 0x0400EA3B RID: 59963
			WinDigestAuthenticationSid,
			// Token: 0x0400EA3C RID: 59964
			WinSChannelAuthenticationSid,
			// Token: 0x0400EA3D RID: 59965
			WinThisOrganizationSid,
			// Token: 0x0400EA3E RID: 59966
			WinOtherOrganizationSid,
			// Token: 0x0400EA3F RID: 59967
			WinBuiltinIncomingForestTrustBuildersSid,
			// Token: 0x0400EA40 RID: 59968
			WinBuiltinPerfMonitoringUsersSid,
			// Token: 0x0400EA41 RID: 59969
			WinBuiltinPerfLoggingUsersSid
		}

		// Token: 0x02002456 RID: 9302
		[Flags]
		internal enum StandardAccessRights
		{
			// Token: 0x0400EA43 RID: 59971
			DELETE = 65536,
			// Token: 0x0400EA44 RID: 59972
			READ_CONTROL = 131072,
			// Token: 0x0400EA45 RID: 59973
			WRITE_DAC = 262144,
			// Token: 0x0400EA46 RID: 59974
			WRITE_OWNER = 524288,
			// Token: 0x0400EA47 RID: 59975
			SYNCHRONIZE = 1048576,
			// Token: 0x0400EA48 RID: 59976
			STANDARD_RIGHTS_REQUIRED = 983040,
			// Token: 0x0400EA49 RID: 59977
			STANDARD_RIGHTS_READ = 131072,
			// Token: 0x0400EA4A RID: 59978
			STANDARD_RIGHTS_WRITE = 131072,
			// Token: 0x0400EA4B RID: 59979
			STANDARD_RIGHTS_EXECUTE = 131072,
			// Token: 0x0400EA4C RID: 59980
			STANDARD_RIGHTS_ALL = 2031616,
			// Token: 0x0400EA4D RID: 59981
			SPECIFIC_RIGHTS_ALL = 65535,
			// Token: 0x0400EA4E RID: 59982
			ACCESS_SYSTEM_SECURITY = 16777216,
			// Token: 0x0400EA4F RID: 59983
			MAXIMUM_ALLOWED = 33554432,
			// Token: 0x0400EA50 RID: 59984
			GENERIC_READ = -2147483648,
			// Token: 0x0400EA51 RID: 59985
			GENERIC_WRITE = 1073741824,
			// Token: 0x0400EA52 RID: 59986
			GENERIC_EXECUTE = 536870912,
			// Token: 0x0400EA53 RID: 59987
			GENERIC_ALL = 268435456
		}

		// Token: 0x02002457 RID: 9303
		[Flags]
		internal enum PolicyAccessMask
		{
			// Token: 0x0400EA55 RID: 59989
			POLICY_VIEW_LOCAL_INFORMATION = 1,
			// Token: 0x0400EA56 RID: 59990
			POLICY_VIEW_AUDIT_INFORMATION = 2,
			// Token: 0x0400EA57 RID: 59991
			POLICY_GET_PRIVATE_INFORMATION = 4,
			// Token: 0x0400EA58 RID: 59992
			POLICY_TRUST_ADMIN = 8,
			// Token: 0x0400EA59 RID: 59993
			POLICY_CREATE_ACCOUNT = 16,
			// Token: 0x0400EA5A RID: 59994
			POLICY_CREATE_SECRET = 32,
			// Token: 0x0400EA5B RID: 59995
			POLICY_CREATE_PRIVILEGE = 64,
			// Token: 0x0400EA5C RID: 59996
			POLICY_SET_DEFAULT_QUOTA_LIMITS = 128,
			// Token: 0x0400EA5D RID: 59997
			POLICY_SET_AUDIT_REQUIREMENTS = 256,
			// Token: 0x0400EA5E RID: 59998
			POLICY_AUDIT_LOG_ADMIN = 512,
			// Token: 0x0400EA5F RID: 59999
			POLICY_SERVER_ADMIN = 1024,
			// Token: 0x0400EA60 RID: 60000
			POLICY_LOOKUP_NAMES = 2048,
			// Token: 0x0400EA61 RID: 60001
			POLICY_NOTIFICATION = 4096,
			// Token: 0x0400EA62 RID: 60002
			POLICY_ALL_ACCESS = 987135
		}

		// Token: 0x02002458 RID: 9304
		[Flags]
		internal enum TokenAccessRights
		{
			// Token: 0x0400EA64 RID: 60004
			TOKEN_ASSIGN_PRIMARY = 1,
			// Token: 0x0400EA65 RID: 60005
			TOKEN_DUPLICATE = 2,
			// Token: 0x0400EA66 RID: 60006
			TOKEN_IMPERSONATE = 4,
			// Token: 0x0400EA67 RID: 60007
			TOKEN_QUERY = 8,
			// Token: 0x0400EA68 RID: 60008
			TOKEN_QUERY_SOURCE = 16,
			// Token: 0x0400EA69 RID: 60009
			TOKEN_ADJUST_PRIVILEGES = 32,
			// Token: 0x0400EA6A RID: 60010
			TOKEN_ADJUST_GROUPS = 64,
			// Token: 0x0400EA6B RID: 60011
			TOKEN_ADJUST_DEFAULT = 128,
			// Token: 0x0400EA6C RID: 60012
			TOKEN_ADJUST_SESSIONID = 256
		}

		// Token: 0x02002459 RID: 9305
		internal enum SID_NAME_USE
		{
			// Token: 0x0400EA6E RID: 60014
			SidTypeUser = 1,
			// Token: 0x0400EA6F RID: 60015
			SidTypeGroup,
			// Token: 0x0400EA70 RID: 60016
			SidTypeDomain,
			// Token: 0x0400EA71 RID: 60017
			SidTypeAlias,
			// Token: 0x0400EA72 RID: 60018
			SidTypeWellKnownGroup,
			// Token: 0x0400EA73 RID: 60019
			SidTypeDeletedAccount,
			// Token: 0x0400EA74 RID: 60020
			SidTypeInvalid,
			// Token: 0x0400EA75 RID: 60021
			SidTypeUnknown,
			// Token: 0x0400EA76 RID: 60022
			SidTypeComputer
		}

		// Token: 0x0200245A RID: 9306
		internal enum LogonType
		{
			// Token: 0x0400EA78 RID: 60024
			LOGON32_LOGON_INTERACTIVE = 2,
			// Token: 0x0400EA79 RID: 60025
			LOGON32_LOGON_NETWORK,
			// Token: 0x0400EA7A RID: 60026
			LOGON32_LOGON_BATCH,
			// Token: 0x0400EA7B RID: 60027
			LOGON32_LOGON_SERVICE,
			// Token: 0x0400EA7C RID: 60028
			LOGON32_LOGON_UNLOCK = 7,
			// Token: 0x0400EA7D RID: 60029
			LOGON32_LOGON_NETWORK_CLEARTEXT,
			// Token: 0x0400EA7E RID: 60030
			LOGON32_LOGON_NEW_CREDENTIALS
		}

		// Token: 0x0200245B RID: 9307
		internal enum LogonProvider
		{
			// Token: 0x0400EA80 RID: 60032
			LOGON32_PROVIDER_DEFAULT,
			// Token: 0x0400EA81 RID: 60033
			LOGON32_PROVIDER_WINNT35,
			// Token: 0x0400EA82 RID: 60034
			LOGON32_PROVIDER_WINNT40,
			// Token: 0x0400EA83 RID: 60035
			LOGON32_PROVIDER_WINNT50
		}

		// Token: 0x0200245C RID: 9308
		internal enum SECURITY_IMPERSONATION_LEVEL
		{
			// Token: 0x0400EA85 RID: 60037
			SecurityAnonymous,
			// Token: 0x0400EA86 RID: 60038
			SecurityIdentification,
			// Token: 0x0400EA87 RID: 60039
			SecurityImpersonation,
			// Token: 0x0400EA88 RID: 60040
			SecurityDelegation
		}

		// Token: 0x0200245D RID: 9309
		internal enum NTSTATUS
		{
			// Token: 0x0400EA8A RID: 60042
			STATUS_SUCCESS,
			// Token: 0x0400EA8B RID: 60043
			STATUS_OBJECT_NAME_NOT_FOUND = -1073741772
		}

		// Token: 0x0200245E RID: 9310
		[Flags]
		internal enum SECURITY_INFORMATION
		{
			// Token: 0x0400EA8D RID: 60045
			OWNER_SECURITY_INFORMATION = 1,
			// Token: 0x0400EA8E RID: 60046
			GROUP_SECURITY_INFORMATION = 2,
			// Token: 0x0400EA8F RID: 60047
			DACL_SECURITY_INFORMATION = 4,
			// Token: 0x0400EA90 RID: 60048
			SACL_SECURITY_INFORMATION = 8,
			// Token: 0x0400EA91 RID: 60049
			LABEL_SECURITY_INFORMATION = 16,
			// Token: 0x0400EA92 RID: 60050
			UNPROTECTED_SACL_SECURITY_INFORMATION = 268435456,
			// Token: 0x0400EA93 RID: 60051
			UNPROTECTED_DACL_SECURITY_INFORMATION = 536870912,
			// Token: 0x0400EA94 RID: 60052
			PROTECTED_SACL_SECURITY_INFORMATION = 1073741824,
			// Token: 0x0400EA95 RID: 60053
			PROTECTED_DACL_SECURITY_INFORMATION = -2147483648
		}

		// Token: 0x0200245F RID: 9311
		internal enum ACCESS_MODE
		{
			// Token: 0x0400EA97 RID: 60055
			NOT_USED_ACCESS,
			// Token: 0x0400EA98 RID: 60056
			GRANT_ACCESS,
			// Token: 0x0400EA99 RID: 60057
			SET_ACCESS,
			// Token: 0x0400EA9A RID: 60058
			DENY_ACCESS,
			// Token: 0x0400EA9B RID: 60059
			REVOKE_ACCESS,
			// Token: 0x0400EA9C RID: 60060
			SET_AUDIT_SUCCESS,
			// Token: 0x0400EA9D RID: 60061
			SET_AUDIT_FAILURE
		}

		// Token: 0x02002460 RID: 9312
		internal enum INHERITANCE_MODE
		{
			// Token: 0x0400EA9F RID: 60063
			NO_INHERITANCE,
			// Token: 0x0400EAA0 RID: 60064
			SUB_OBJECTS_ONLY_INHERIT,
			// Token: 0x0400EAA1 RID: 60065
			SUB_CONTAINERS_ONLY_INHERIT,
			// Token: 0x0400EAA2 RID: 60066
			SUB_CONTAINERS_AND_OBJECTS_INHERIT,
			// Token: 0x0400EAA3 RID: 60067
			INHERIT_NO_PROPAGATE,
			// Token: 0x0400EAA4 RID: 60068
			INHERIT_ONLY = 8
		}

		// Token: 0x02002461 RID: 9313
		internal enum MULTIPLE_TRUSTEE_OPERATION : uint
		{
			// Token: 0x0400EAA6 RID: 60070
			NO_MULTIPLE_TRUSTEE,
			// Token: 0x0400EAA7 RID: 60071
			TRUSTEE_IS_IMPERSONATE
		}

		// Token: 0x02002462 RID: 9314
		internal enum TRUSTEE_FORM : uint
		{
			// Token: 0x0400EAA9 RID: 60073
			TRUSTEE_IS_SID,
			// Token: 0x0400EAAA RID: 60074
			TRUSTEE_IS_NAME,
			// Token: 0x0400EAAB RID: 60075
			TRUSTEE_BAD_FORM,
			// Token: 0x0400EAAC RID: 60076
			TRUSTEE_IS_OBJECTS_AND_SID,
			// Token: 0x0400EAAD RID: 60077
			TRUSTEE_IS_OBJECTS_AND_NAME
		}

		// Token: 0x02002463 RID: 9315
		internal enum TRUSTEE_TYPE : uint
		{
			// Token: 0x0400EAAF RID: 60079
			TRUSTEE_IS_UNKNOWN,
			// Token: 0x0400EAB0 RID: 60080
			TRUSTEE_IS_USER,
			// Token: 0x0400EAB1 RID: 60081
			TRUSTEE_IS_GROUP,
			// Token: 0x0400EAB2 RID: 60082
			TRUSTEE_IS_DOMAIN,
			// Token: 0x0400EAB3 RID: 60083
			TRUSTEE_IS_ALIAS,
			// Token: 0x0400EAB4 RID: 60084
			TRUSTEE_IS_WELL_KNOWN_GROUP,
			// Token: 0x0400EAB5 RID: 60085
			TRUSTEE_IS_DELETED,
			// Token: 0x0400EAB6 RID: 60086
			TRUSTEE_IS_INVALID,
			// Token: 0x0400EAB7 RID: 60087
			TRUSTEE_IS_COMPUTER
		}

		// Token: 0x02002464 RID: 9316
		public enum SecurityDescriptorRevision : uint
		{
			// Token: 0x0400EAB9 RID: 60089
			SECURITY_DESCRIPTOR_REVISION = 1U
		}

		// Token: 0x02002465 RID: 9317
		[StructLayout(LayoutKind.Sequential)]
		internal class SECURITY_DESCRIPTOR
		{
			// Token: 0x0400EABA RID: 60090
			internal static readonly int SizeOf = Marshal.SizeOf(typeof(SPAdvApi32.SECURITY_DESCRIPTOR));

			// Token: 0x0400EABB RID: 60091
			internal byte revision;

			// Token: 0x0400EABC RID: 60092
			internal byte size;

			// Token: 0x0400EABD RID: 60093
			internal ushort control;

			// Token: 0x0400EABE RID: 60094
			internal IntPtr owner;

			// Token: 0x0400EABF RID: 60095
			internal IntPtr group;

			// Token: 0x0400EAC0 RID: 60096
			internal IntPtr sacl;

			// Token: 0x0400EAC1 RID: 60097
			internal IntPtr dacl;
		}

		// Token: 0x02002466 RID: 9318
		[StructLayout(LayoutKind.Sequential)]
		internal class ACL
		{
			// Token: 0x0400EAC2 RID: 60098
			internal byte AclRevision;

			// Token: 0x0400EAC3 RID: 60099
			internal byte Sbz1;

			// Token: 0x0400EAC4 RID: 60100
			internal short AclSize;

			// Token: 0x0400EAC5 RID: 60101
			internal short AceCount;

			// Token: 0x0400EAC6 RID: 60102
			internal short Sbz2;
		}

		// Token: 0x02002467 RID: 9319
		[StructLayout(LayoutKind.Sequential)]
		internal class TRUSTEE
		{
			// Token: 0x0400EAC7 RID: 60103
			internal IntPtr pMultipleTrustee;

			// Token: 0x0400EAC8 RID: 60104
			internal SPAdvApi32.MULTIPLE_TRUSTEE_OPERATION MultipleTrusteeOperation;

			// Token: 0x0400EAC9 RID: 60105
			internal SPAdvApi32.TRUSTEE_FORM TrusteeForm;

			// Token: 0x0400EACA RID: 60106
			internal SPAdvApi32.TRUSTEE_TYPE TrusteeType;

			// Token: 0x0400EACB RID: 60107
			internal IntPtr ptstrName;
		}

		// Token: 0x02002468 RID: 9320
		[StructLayout(LayoutKind.Sequential)]
		internal class EXPLICIT_ACCESS
		{
			// Token: 0x0400EACC RID: 60108
			internal static readonly int SizeOf = Marshal.SizeOf(typeof(SPAdvApi32.EXPLICIT_ACCESS));

			// Token: 0x0400EACD RID: 60109
			internal uint grfAccessPermissions;

			// Token: 0x0400EACE RID: 60110
			internal SPAdvApi32.ACCESS_MODE grfAccessMode;

			// Token: 0x0400EACF RID: 60111
			internal uint grfInheritance;

			// Token: 0x0400EAD0 RID: 60112
			internal SPAdvApi32.TRUSTEE Trustee;
		}

		// Token: 0x02002469 RID: 9321
		[StructLayout(LayoutKind.Sequential)]
		internal class LSA_OBJECT_ATTRIBUTES
		{
			// Token: 0x0400EAD1 RID: 60113
			public ulong Length;

			// Token: 0x0400EAD2 RID: 60114
			public IntPtr RootDirectory = IntPtr.Zero;

			// Token: 0x0400EAD3 RID: 60115
			public IntPtr ObjectName = IntPtr.Zero;

			// Token: 0x0400EAD4 RID: 60116
			public ulong Attributes;

			// Token: 0x0400EAD5 RID: 60117
			public IntPtr SecurityDescriptor = IntPtr.Zero;

			// Token: 0x0400EAD6 RID: 60118
			public IntPtr SecurityQualityOfService = IntPtr.Zero;
		}

		// Token: 0x0200246A RID: 9322
		[StructLayout(LayoutKind.Sequential)]
		internal class LSA_UNICODE_STRING
		{
			// Token: 0x06016E5E RID: 93790 RVA: 0x008BDFC9 File Offset: 0x008BC1C9
			public LSA_UNICODE_STRING()
				: this(string.Empty)
			{
			}

			// Token: 0x06016E5F RID: 93791 RVA: 0x008BDFD6 File Offset: 0x008BC1D6
			public LSA_UNICODE_STRING(string buffer)
			{
				this.Buffer = buffer;
				if (buffer != null)
				{
					this.Length = (ushort)(this.Buffer.Length * 2);
					this.MaximumLength = this.Length;
				}
			}

			// Token: 0x06016E60 RID: 93792 RVA: 0x008BE008 File Offset: 0x008BC208
			public override string ToString()
			{
				return this.Buffer;
			}

			// Token: 0x0400EAD7 RID: 60119
			public ushort Length;

			// Token: 0x0400EAD8 RID: 60120
			public ushort MaximumLength;

			// Token: 0x0400EAD9 RID: 60121
			[MarshalAs(UnmanagedType.LPWStr)]
			public string Buffer;
		}

		// Token: 0x0200246B RID: 9323
		internal class LsaAccountRights
		{
			// Token: 0x0400EADA RID: 60122
			internal const string SE_INTERACTIVE_LOGON_NAME = "SeInteractiveLogonRight";

			// Token: 0x0400EADB RID: 60123
			internal const string SE_NETWORK_LOGON_NAME = "SeNetworkLogonRight";

			// Token: 0x0400EADC RID: 60124
			internal const string SE_BATCH_LOGON_NAME = "SeBatchLogonRight";

			// Token: 0x0400EADD RID: 60125
			internal const string SE_SERVICE_LOGON_NAME = "SeServiceLogonRight";

			// Token: 0x0400EADE RID: 60126
			internal const string SE_DENY_INTERACTIVE_LOGON_NAME = "SeDenyInteractiveLogonRight";

			// Token: 0x0400EADF RID: 60127
			internal const string SE_DENY_NETWORK_LOGON_NAME = "SeDenyNetworkLogonRight";

			// Token: 0x0400EAE0 RID: 60128
			internal const string SE_DENY_BATCH_LOGON_NAME = "SeDenyBatchLogonRight";

			// Token: 0x0400EAE1 RID: 60129
			internal const string SE_DENY_SERVICE_LOGON_NAME = "SeDenyServiceLogonRight";

			// Token: 0x0400EAE2 RID: 60130
			internal const string SE_REMOTE_INTERACTIVE_LOGON_NAME = "SeRemoteInteractiveLogonRight";

			// Token: 0x0400EAE3 RID: 60131
			internal const string SE_DENY_REMOTE_INTERACTIVE_LOGON_NAME = "SeDenyRemoteInteractiveLogonRight";

			// Token: 0x0400EAE4 RID: 60132
			internal const string SE_ASSIGNPRIMARYTOKEN_NAME = "SeAssignPrimaryTokenPrivilege";

			// Token: 0x0400EAE5 RID: 60133
			internal const string SE_INCREASE_QUOTA_NAME = "SeIncreaseQuotaPrivilege";
		}

		// Token: 0x0200246C RID: 9324
		[Flags]
		internal enum ServiceControlManagerAccessRights
		{
			// Token: 0x0400EAE7 RID: 60135
			SC_MANAGER_CONNECT = 1,
			// Token: 0x0400EAE8 RID: 60136
			SC_MANAGER_CREATE_SERVICE = 2,
			// Token: 0x0400EAE9 RID: 60137
			SC_MANAGER_ENUMERATE_SERVICE = 4,
			// Token: 0x0400EAEA RID: 60138
			SC_MANAGER_LOCK = 8,
			// Token: 0x0400EAEB RID: 60139
			SC_MANAGER_QUERY_LOCK_STATUS = 16,
			// Token: 0x0400EAEC RID: 60140
			SC_MANAGER_MODIFY_BOOT_CONFIG = 32,
			// Token: 0x0400EAED RID: 60141
			SC_MANAGER_ALL_ACCESS = 983103
		}

		// Token: 0x0200246D RID: 9325
		[Flags]
		internal enum ServiceAccessRights
		{
			// Token: 0x0400EAEF RID: 60143
			SERVICE_QUERY_CONFIG = 1,
			// Token: 0x0400EAF0 RID: 60144
			SERVICE_CHANGE_CONFIG = 2,
			// Token: 0x0400EAF1 RID: 60145
			SERVICE_QUERY_STATUS = 4,
			// Token: 0x0400EAF2 RID: 60146
			SERVICE_ENUMERATE_DEPENDENTS = 8,
			// Token: 0x0400EAF3 RID: 60147
			SERVICE_START = 16,
			// Token: 0x0400EAF4 RID: 60148
			SERVICE_STOP = 32,
			// Token: 0x0400EAF5 RID: 60149
			SERVICE_PAUSE_CONTINUE = 64,
			// Token: 0x0400EAF6 RID: 60150
			SERVICE_INTERROGATE = 128,
			// Token: 0x0400EAF7 RID: 60151
			SERVICE_USER_DEFINED_CONTROL = 256,
			// Token: 0x0400EAF8 RID: 60152
			SERVICE_ALL_ACCESS = 983551
		}

		// Token: 0x0200246E RID: 9326
		[Flags]
		internal enum ServiceType
		{
			// Token: 0x0400EAFA RID: 60154
			SERVICE_NO_CHANGE = -1,
			// Token: 0x0400EAFB RID: 60155
			SERVICE_KERNEL_DRIVER = 1,
			// Token: 0x0400EAFC RID: 60156
			SERVICE_FILE_SYSTEM_DRIVER = 2,
			// Token: 0x0400EAFD RID: 60157
			SERVICE_ADAPTER = 4,
			// Token: 0x0400EAFE RID: 60158
			SERVICE_RECOGNIZER_DRIVER = 8,
			// Token: 0x0400EAFF RID: 60159
			SERVICE_DRIVER = 11,
			// Token: 0x0400EB00 RID: 60160
			SERVICE_WIN32_OWN_PROCESS = 16,
			// Token: 0x0400EB01 RID: 60161
			SERVICE_WIN32_SHARE_PROCESS = 32,
			// Token: 0x0400EB02 RID: 60162
			SERVICE_WIN32 = 48,
			// Token: 0x0400EB03 RID: 60163
			SERVICE_INTERACTIVE_PROCESS = 256,
			// Token: 0x0400EB04 RID: 60164
			SERVICE_TYPE_ALL = 319
		}

		// Token: 0x0200246F RID: 9327
		internal enum ServiceStartType
		{
			// Token: 0x0400EB06 RID: 60166
			SERVICE_NO_CHANGE = -1,
			// Token: 0x0400EB07 RID: 60167
			SERVICE_BOOT_START,
			// Token: 0x0400EB08 RID: 60168
			SERVICE_SYSTEM_START,
			// Token: 0x0400EB09 RID: 60169
			SERVICE_AUTO_START,
			// Token: 0x0400EB0A RID: 60170
			SERVICE_DEMAND_START,
			// Token: 0x0400EB0B RID: 60171
			SERVICE_DISABLED
		}

		// Token: 0x02002470 RID: 9328
		internal enum ServiceErrorControlType
		{
			// Token: 0x0400EB0D RID: 60173
			SERVICE_NO_CHANGE = -1,
			// Token: 0x0400EB0E RID: 60174
			SERVICE_ERROR_IGNORE,
			// Token: 0x0400EB0F RID: 60175
			SERVICE_ERROR_NORMAL,
			// Token: 0x0400EB10 RID: 60176
			SERVICE_ERROR_SEVERE,
			// Token: 0x0400EB11 RID: 60177
			SERVICE_ERROR_CRITICAL
		}

		// Token: 0x02002471 RID: 9329
		internal enum ServiceConfigInfoLevel
		{
			// Token: 0x0400EB13 RID: 60179
			SERVICE_CONFIG_DESCRIPTION = 1,
			// Token: 0x0400EB14 RID: 60180
			SERVICE_CONFIG_FAILURE_ACTIONS,
			// Token: 0x0400EB15 RID: 60181
			SERVICE_CONFIG_DELAYED_AUTO_START_INFO,
			// Token: 0x0400EB16 RID: 60182
			SERVICE_CONFIG_FAILURE_ACTIONS_FLAG,
			// Token: 0x0400EB17 RID: 60183
			SERVICE_CONFIG_SERVICE_SID_INFO,
			// Token: 0x0400EB18 RID: 60184
			SERVICE_CONFIG_REQUIRED_PRIVILEGES_INFO,
			// Token: 0x0400EB19 RID: 60185
			SERVICE_CONFIG_PRESHUTDOWN_INFO
		}

		// Token: 0x02002472 RID: 9330
		[StructLayout(LayoutKind.Sequential)]
		internal class SERVICE_FAILURE_ACTIONS_FLAG
		{
			// Token: 0x0400EB1A RID: 60186
			internal bool fFailureActionsOnNonCrashFailures;
		}

		// Token: 0x02002473 RID: 9331
		[StructLayout(LayoutKind.Sequential)]
		internal class QUERY_SERVICE_CONFIG
		{
			// Token: 0x0400EB1B RID: 60187
			internal int dwServiceType;

			// Token: 0x0400EB1C RID: 60188
			internal int dwStartType;

			// Token: 0x0400EB1D RID: 60189
			internal int dwErrorControl;

			// Token: 0x0400EB1E RID: 60190
			internal IntPtr lpBinaryPathName = IntPtr.Zero;

			// Token: 0x0400EB1F RID: 60191
			internal IntPtr lpLoadOrderGroup = IntPtr.Zero;

			// Token: 0x0400EB20 RID: 60192
			internal int dwTagId;

			// Token: 0x0400EB21 RID: 60193
			internal IntPtr lpDependencies = IntPtr.Zero;

			// Token: 0x0400EB22 RID: 60194
			internal IntPtr lpServiceStartName = IntPtr.Zero;

			// Token: 0x0400EB23 RID: 60195
			internal IntPtr lpDisplayName = IntPtr.Zero;
		}

		// Token: 0x02002474 RID: 9332
		internal sealed class SPServiceSafeHandle : SafeHandle
		{
			// Token: 0x06016E64 RID: 93796 RVA: 0x008BE05F File Offset: 0x008BC25F
			private SPServiceSafeHandle()
				: base(IntPtr.Zero, true)
			{
			}

			// Token: 0x17006DB7 RID: 28087
			// (get) Token: 0x06016E65 RID: 93797 RVA: 0x008BE06D File Offset: 0x008BC26D
			public override bool IsInvalid
			{
				get
				{
					return this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x06016E66 RID: 93798 RVA: 0x008BE080 File Offset: 0x008BC280
			protected override bool ReleaseHandle()
			{
				if (!SPAdvApi32.UnsafeNativeMethods.CloseServiceHandle(this.handle))
				{
					int lastWin32Error = Marshal.GetLastWin32Error();
					throw new Win32Exception(lastWin32Error);
				}
				return true;
			}
		}

		// Token: 0x02002475 RID: 9333
		internal sealed class SPLogonUserSafeHandle : SafeHandle
		{
			// Token: 0x06016E67 RID: 93799 RVA: 0x008BE0A8 File Offset: 0x008BC2A8
			private SPLogonUserSafeHandle()
				: base(IntPtr.Zero, true)
			{
			}

			// Token: 0x17006DB8 RID: 28088
			// (get) Token: 0x06016E68 RID: 93800 RVA: 0x008BE0B6 File Offset: 0x008BC2B6
			public override bool IsInvalid
			{
				get
				{
					return this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x06016E69 RID: 93801 RVA: 0x008BE0C8 File Offset: 0x008BC2C8
			protected override bool ReleaseHandle()
			{
				return SPKernel32.CloseHandle(this.handle);
			}
		}
	}
}
