using System;
using System.ComponentModel;
using System.DirectoryServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A6C RID: 6764
	internal class SPEWSUtil
	{
		// Token: 0x06010F22 RID: 69410 RVA: 0x0069131C File Offset: 0x0068F51C
		internal static bool IsMailNickNameUnique(string MailNickName)
		{
			if (string.IsNullOrEmpty(MailNickName))
			{
				return false;
			}
			DirectoryEntry directoryEntry = null;
			DirectoryEntry directoryEntry2 = null;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					directoryEntry = new DirectoryEntry(SPEWSUtil.LDAP_PREFIX + "RootDSE");
					SPEWSUtil.EnsureCredentialsOnADObj(directoryEntry);
					if (directoryEntry == null)
					{
						throw new ADObjectNotFoundException("Object LDAP://RootDSE was not found on the ldap server");
					}
					PropertyValueCollection propertyValueCollection = directoryEntry.Properties["defaultNamingContext"];
					if (propertyValueCollection == null || propertyValueCollection.Count <= 0)
					{
						throw new ADException("Could not get the defaultNamingContext for the LDSP://RootDSE");
					}
					string text = propertyValueCollection[0] as string;
					if (string.IsNullOrEmpty(text))
					{
						throw new ADException("namingContext for the LDSP://RootDSE is null or empty");
					}
					directoryEntry2 = new DirectoryEntry(SPEWSUtil.LDAP_PREFIX + text);
					if (directoryEntry2 == null)
					{
						throw new ADObjectNotFoundException("Object " + SPEWSUtil.LDAP_PREFIX + text + " was not found on the ldap server");
					}
					using (DirectorySearcher directorySearcher = new DirectorySearcher(directoryEntry2))
					{
						directorySearcher.Filter = "(mailNickname=" + MailNickName + ")";
						SearchResult searchResult = directorySearcher.FindOne();
						if (searchResult != null)
						{
							return false;
						}
					}
				}
			}
			catch (COMException ex)
			{
				SPEWSUtil.ThrowADException("SPEWSUtil::IsMailNickNameUnique", ex);
			}
			catch (ADException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				throw new ADException("Exception was thrown in IsMailNickNameUnique while searching for entries with mailNickName: " + MailNickName, ex2);
			}
			finally
			{
				if (directoryEntry != null)
				{
					directoryEntry.Close();
					directoryEntry.Dispose();
				}
				if (directoryEntry2 != null)
				{
					directoryEntry2.Close();
					directoryEntry2.Dispose();
				}
			}
			return true;
		}

		// Token: 0x06010F23 RID: 69411 RVA: 0x00691510 File Offset: 0x0068F710
		internal static void ValidateADContainerValue(string strDistName)
		{
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					using (DirectoryEntry directoryEntry = new DirectoryEntry(SPEWSUtil.LDAP_PREFIX + strDistName))
					{
						SPEWSUtil.EnsureCredentialsOnADObj(directoryEntry);
						if (directoryEntry == null || directoryEntry.Name == null)
						{
							throw new ADObjectNotFoundException("Object " + strDistName + " was not found on the ldap server");
						}
					}
				}
			}
			catch (COMException ex)
			{
				SPEWSUtil.ThrowADException("SPEWSUtil::ValidateADContainerValue", ex);
			}
			catch (Exception ex2)
			{
				throw new ADException("Exception was thrown in ValidateADContainerValue while validating container " + strDistName, ex2);
			}
		}

		// Token: 0x06010F24 RID: 69412 RVA: 0x006915CC File Offset: 0x0068F7CC
		internal static bool IsValidContactAlias(string Alias)
		{
			return !string.IsNullOrEmpty(Alias) && Alias.IndexOf(";") < 0;
		}

		// Token: 0x06010F25 RID: 69413 RVA: 0x006915E7 File Offset: 0x0068F7E7
		internal static bool IsValidDistributionGroupAlias(string Alias)
		{
			return !string.IsNullOrEmpty(Alias) && Alias.IndexOf(";") < 0;
		}

		// Token: 0x06010F26 RID: 69414 RVA: 0x00691604 File Offset: 0x0068F804
		internal static void ThrowADException(string MethodName, COMException ex)
		{
			SPEWSUtil.LogCOMException(MethodName, ex);
			uint errorCode = (uint)ex.ErrorCode;
			if (errorCode == 2147942405U)
			{
				throw new ADAccessDeniedException(MethodName + ":Access was denied to the object", ex);
			}
			if (errorCode == 2147950640U)
			{
				throw new ADObjectNotFoundException(MethodName + "Object was not found on the ldap server", ex);
			}
			if (errorCode != 2147950650U)
			{
				throw new ADException(MethodName + ":Exception was thrown", ex);
			}
			throw new ADServerDownException(MethodName + ":Could not contact the domain server", ex);
		}

		// Token: 0x06010F27 RID: 69415 RVA: 0x00691684 File Offset: 0x0068F884
		internal static RequestStatus LogCOMException(string MethodName, COMException ex)
		{
			uint errorCode = (uint)ex.ErrorCode;
			if (errorCode <= 2147947410U)
			{
				if (errorCode == 2147942405U)
				{
					ULS.SendTraceTag(947548773U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Access Denied");
					return RequestStatus.AccessDenied;
				}
				if (errorCode == 2147947410U)
				{
					ULS.SendTraceTag(947548776U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Object already exists");
					return RequestStatus.DuplicateAlias;
				}
			}
			else
			{
				if (errorCode == 2147950640U)
				{
					ULS.SendTraceTag(947548775U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Object Not Found");
					return RequestStatus.ObjectNotFound;
				}
				if (errorCode == 2147950650U)
				{
					ULS.SendTraceTag(947548774U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Server Unavailable");
					return RequestStatus.ServerUnavailable;
				}
			}
			ULS.SendTraceTag(947548777U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName);
			return RequestStatus.InternalError;
		}

		// Token: 0x06010F28 RID: 69416 RVA: 0x0069177C File Offset: 0x0068F97C
		internal static void LogException(string MethodName, Exception ex)
		{
			ULS.SendTraceTag(947548778U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName);
		}

		// Token: 0x06010F29 RID: 69417 RVA: 0x0069179C File Offset: 0x0068F99C
		internal static void SPEWSLog(string Message)
		{
			ULS.SendTraceTag(947548779U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { Message });
		}

		// Token: 0x06010F2A RID: 69418 RVA: 0x006917CC File Offset: 0x0068F9CC
		internal static bool CheckCurrentUserIsAppPoolAccount()
		{
			SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
			return SPEWSUtil.UserInServicePools(user, SPWebService.ContentService) || SPEWSUtil.UserInServicePools(user, SPWebService.AdministrationService);
		}

		// Token: 0x06010F2B RID: 69419 RVA: 0x00691804 File Offset: 0x0068FA04
		private static bool UserInServicePools(SecurityIdentifier user, SPWebService service)
		{
			if (user == null || service == null)
			{
				return false;
			}
			foreach (SPApplicationPool spapplicationPool in service.ApplicationPools)
			{
				if (user == spapplicationPool.GetCurrentSecurityIdentifier())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06010F2C RID: 69420 RVA: 0x00691874 File Offset: 0x0068FA74
		internal static DistributionGroupFlags ConvertIntegerToDistributionGroupFlags(int flag)
		{
			if (flag == 1)
			{
				return DistributionGroupFlags.OnlyAllowAuthenticatedEmail;
			}
			return DistributionGroupFlags.None;
		}

		// Token: 0x06010F2D RID: 69421 RVA: 0x00691880 File Offset: 0x0068FA80
		internal static RequestStatus ConvertIntegerToErrorRequestStatus(int ErrorCode)
		{
			RequestStatus requestStatus = RequestStatus.InternalError;
			if (ErrorCode > 0 && ErrorCode <= 10)
			{
				requestStatus = (RequestStatus)ErrorCode;
			}
			return requestStatus;
		}

		// Token: 0x06010F2E RID: 69422 RVA: 0x0069189C File Offset: 0x0068FA9C
		internal static string TranslateUserName(string name, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			string text = null;
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					try
					{
						using (SafeDirectoryServiceHandle safeDirectoryServiceHandle = SafeDirectoryServiceHandle.Bind())
						{
							int num = NativeMethods.DsCrackNames(safeDirectoryServiceHandle, DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[] { name }, out intPtr);
							if (num != 0)
							{
								throw new Win32Exception(num);
							}
							if (IntPtr.Zero == intPtr)
							{
								throw new InvalidOperationException(SPResource.GetString("DSCrackNamesUnexpectedError", new object[] { name }));
							}
							DS_NAME_RESULT ds_NAME_RESULT = (DS_NAME_RESULT)Marshal.PtrToStructure(intPtr, typeof(DS_NAME_RESULT));
							if (ds_NAME_RESULT.cItems != 1)
							{
								throw new InvalidOperationException(SPResource.GetString("DSCrackNamesNoResult", new object[] { name }));
							}
							IntPtr prItem = ds_NAME_RESULT.prItem;
							DS_NAME_RESULT_ITEM ds_NAME_RESULT_ITEM = (DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(prItem, typeof(DS_NAME_RESULT_ITEM));
							if (ds_NAME_RESULT_ITEM.Status != DS_NAME_ERROR.DS_NAME_NO_ERROR)
							{
								throw new InvalidOperationException(SPResource.GetString("DSCrackNamesErrorStatus", new object[] { name, ds_NAME_RESULT_ITEM.Status }));
							}
							text = ds_NAME_RESULT_ITEM.Name;
						}
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							NativeMethods.DsFreeNameResult(intPtr);
							intPtr = IntPtr.Zero;
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return text;
		}

		// Token: 0x06010F2F RID: 69423 RVA: 0x00691A5C File Offset: 0x0068FC5C
		internal static string TranslateUser(string member)
		{
			if (string.IsNullOrEmpty(member))
			{
				throw new ArgumentNullException(member);
			}
			if (SPClaimEncodingManager.IsEncodedClaim(member) && SPClaimEncodingManager.IsEncodedClaimUser(member))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(member);
				if (spclaim != null && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, spclaim.OriginalIssuer))
				{
					member = spclaim.Value;
				}
			}
			return SPEWSUtil.TranslateUserName(member, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME, DS_NAME_FORMAT.DS_FQDN_1779_NAME);
		}

		// Token: 0x06010F30 RID: 69424 RVA: 0x00691AB8 File Offset: 0x0068FCB8
		public static void EnsureCredentialsOnADObj(DirectoryEntry adEntry)
		{
			if (string.IsNullOrEmpty(SPEWSUtil.s_strADUserName))
			{
				SPPeoplePickerSearchActiveDirectoryDomain incomingEmailAccountToModifyAD = SPWebService.ContentService.IncomingEmailAccountToModifyAD;
				if (incomingEmailAccountToModifyAD != null)
				{
					SPEWSUtil.s_strADUserName = incomingEmailAccountToModifyAD.LoginName;
					SPEWSUtil.s_strADPassword = incomingEmailAccountToModifyAD.Password;
				}
			}
			if (!string.IsNullOrEmpty(SPEWSUtil.s_strADUserName) && SPEWSUtil.s_strADPassword != null)
			{
				adEntry.Username = SPEWSUtil.s_strADUserName;
				adEntry.Password = SPSecureString.ToString(SPEWSUtil.s_strADPassword);
			}
		}

		// Token: 0x0400ADB2 RID: 44466
		private const string ROOTDSE = "RootDSE";

		// Token: 0x0400ADB3 RID: 44467
		private static string LDAP_PREFIX = "LDAP://";

		// Token: 0x0400ADB4 RID: 44468
		private static string s_strADUserName = null;

		// Token: 0x0400ADB5 RID: 44469
		private static SecureString s_strADPassword = null;
	}
}
