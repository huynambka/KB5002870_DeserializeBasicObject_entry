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

namespace Microsoft.SharePoint.EmailIntegration;

internal class SPEWSUtil
{
	private const string ROOTDSE = "RootDSE";

	private static string LDAP_PREFIX = "LDAP://";

	private static string s_strADUserName = null;

	private static SecureString s_strADPassword = null;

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
				directoryEntry = new DirectoryEntry(LDAP_PREFIX + "RootDSE");
				EnsureCredentialsOnADObj(directoryEntry);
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
				directoryEntry2 = new DirectoryEntry(LDAP_PREFIX + text);
				if (directoryEntry2 == null)
				{
					throw new ADObjectNotFoundException("Object " + LDAP_PREFIX + text + " was not found on the ldap server");
				}
				using DirectorySearcher directorySearcher = new DirectorySearcher(directoryEntry2);
				directorySearcher.Filter = "(mailNickname=" + MailNickName + ")";
				SearchResult searchResult = directorySearcher.FindOne();
				if (searchResult != null)
				{
					return false;
				}
			}
		}
		catch (COMException ex)
		{
			ThrowADException("SPEWSUtil::IsMailNickNameUnique", ex);
		}
		catch (ADException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			throw new ADException("Exception was thrown in IsMailNickNameUnique while searching for entries with mailNickName: " + MailNickName, ex3);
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

	internal static void ValidateADContainerValue(string strDistName)
	{
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				using DirectoryEntry directoryEntry = new DirectoryEntry(LDAP_PREFIX + strDistName);
				EnsureCredentialsOnADObj(directoryEntry);
				if (directoryEntry == null || directoryEntry.Name == null)
				{
					throw new ADObjectNotFoundException("Object " + strDistName + " was not found on the ldap server");
				}
			}
		}
		catch (COMException ex)
		{
			ThrowADException("SPEWSUtil::ValidateADContainerValue", ex);
		}
		catch (Exception ex2)
		{
			throw new ADException("Exception was thrown in ValidateADContainerValue while validating container " + strDistName, ex2);
		}
	}

	internal static bool IsValidContactAlias(string Alias)
	{
		if (!string.IsNullOrEmpty(Alias) && Alias.IndexOf(";") < 0)
		{
			return true;
		}
		return false;
	}

	internal static bool IsValidDistributionGroupAlias(string Alias)
	{
		if (!string.IsNullOrEmpty(Alias) && Alias.IndexOf(";") < 0)
		{
			return true;
		}
		return false;
	}

	internal static void ThrowADException(string MethodName, COMException ex)
	{
		LogCOMException(MethodName, ex);
		switch ((uint)ex.ErrorCode)
		{
		case 2147942405u:
			throw new ADAccessDeniedException(MethodName + ":Access was denied to the object", ex);
		case 2147950650u:
			throw new ADServerDownException(MethodName + ":Could not contact the domain server", ex);
		case 2147950640u:
			throw new ADObjectNotFoundException(MethodName + "Object was not found on the ldap server", ex);
		default:
			throw new ADException(MethodName + ":Exception was thrown", ex);
		}
	}

	internal static RequestStatus LogCOMException(string MethodName, COMException ex)
	{
		switch ((uint)ex.ErrorCode)
		{
		case 2147942405u:
			ULS.SendTraceTag(947548773u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Access Denied");
			return RequestStatus.AccessDenied;
		case 2147950650u:
			ULS.SendTraceTag(947548774u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Server Unavailable");
			return RequestStatus.ServerUnavailable;
		case 2147950640u:
			ULS.SendTraceTag(947548775u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Object Not Found");
			return RequestStatus.ObjectNotFound;
		case 2147947410u:
			ULS.SendTraceTag(947548776u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName + "::Object already exists");
			return RequestStatus.DuplicateAlias;
		default:
			ULS.SendTraceTag(947548777u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName);
			return RequestStatus.InternalError;
		}
	}

	internal static void LogException(string MethodName, Exception ex)
	{
		ULS.SendTraceTag(947548778u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, ex.ToString() + MethodName);
	}

	internal static void SPEWSLog(string Message)
	{
		ULS.SendTraceTag(947548779u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", Message);
	}

	internal static bool CheckCurrentUserIsAppPoolAccount()
	{
		SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
		if (UserInServicePools(user, SPWebService.ContentService))
		{
			return true;
		}
		if (UserInServicePools(user, SPWebService.AdministrationService))
		{
			return true;
		}
		return false;
	}

	private static bool UserInServicePools(SecurityIdentifier user, SPWebService service)
	{
		if (user == null || service == null)
		{
			return false;
		}
		foreach (SPApplicationPool applicationPool in service.ApplicationPools)
		{
			if (user == applicationPool.GetCurrentSecurityIdentifier())
			{
				return true;
			}
		}
		return false;
	}

	internal static DistributionGroupFlags ConvertIntegerToDistributionGroupFlags(int flag)
	{
		if (flag == 1)
		{
			return DistributionGroupFlags.OnlyAllowAuthenticatedEmail;
		}
		return DistributionGroupFlags.None;
	}

	internal static RequestStatus ConvertIntegerToErrorRequestStatus(int ErrorCode)
	{
		RequestStatus result = RequestStatus.InternalError;
		if (ErrorCode > 0 && ErrorCode <= 10)
		{
			result = (RequestStatus)ErrorCode;
		}
		return result;
	}

	internal static string TranslateUserName(string name, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		string text = null;
		IntPtr ppResult = IntPtr.Zero;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				try
				{
					using SafeDirectoryServiceHandle hDS = SafeDirectoryServiceHandle.Bind();
					int num = NativeMethods.DsCrackNames(hDS, DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[1] { name }, out ppResult);
					if (num != 0)
					{
						throw new Win32Exception(num);
					}
					if (IntPtr.Zero == ppResult)
					{
						throw new InvalidOperationException(SPResource.GetString("DSCrackNamesUnexpectedError", name));
					}
					DS_NAME_RESULT dS_NAME_RESULT = (DS_NAME_RESULT)Marshal.PtrToStructure(ppResult, typeof(DS_NAME_RESULT));
					if (dS_NAME_RESULT.cItems != 1)
					{
						throw new InvalidOperationException(SPResource.GetString("DSCrackNamesNoResult", name));
					}
					IntPtr prItem = dS_NAME_RESULT.prItem;
					DS_NAME_RESULT_ITEM dS_NAME_RESULT_ITEM = (DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(prItem, typeof(DS_NAME_RESULT_ITEM));
					if (dS_NAME_RESULT_ITEM.Status != DS_NAME_ERROR.DS_NAME_NO_ERROR)
					{
						throw new InvalidOperationException(SPResource.GetString("DSCrackNamesErrorStatus", name, dS_NAME_RESULT_ITEM.Status));
					}
					return dS_NAME_RESULT_ITEM.Name;
				}
				finally
				{
					if (ppResult != IntPtr.Zero)
					{
						NativeMethods.DsFreeNameResult(ppResult);
						ppResult = IntPtr.Zero;
					}
				}
			}
		}
		catch
		{
			throw;
		}
	}

	internal static string TranslateUser(string member)
	{
		string text = null;
		if (string.IsNullOrEmpty(member))
		{
			throw new ArgumentNullException(member);
		}
		if (SPClaimEncodingManager.IsEncodedClaim(member) && SPClaimEncodingManager.IsEncodedClaimUser(member))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(member);
			if (sPClaim != null && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, sPClaim.OriginalIssuer))
			{
				member = sPClaim.Value;
			}
		}
		return TranslateUserName(member, DS_NAME_FORMAT.DS_NT4_ACCOUNT_NAME, DS_NAME_FORMAT.DS_FQDN_1779_NAME);
	}

	public static void EnsureCredentialsOnADObj(DirectoryEntry adEntry)
	{
		if (string.IsNullOrEmpty(s_strADUserName))
		{
			SPPeoplePickerSearchActiveDirectoryDomain incomingEmailAccountToModifyAD = SPWebService.ContentService.IncomingEmailAccountToModifyAD;
			if (incomingEmailAccountToModifyAD != null)
			{
				s_strADUserName = incomingEmailAccountToModifyAD.LoginName;
				s_strADPassword = incomingEmailAccountToModifyAD.Password;
			}
		}
		if (!string.IsNullOrEmpty(s_strADUserName) && s_strADPassword != null)
		{
			adEntry.Username = s_strADUserName;
			adEntry.Password = SPSecureString.ToString(s_strADPassword);
		}
	}
}
