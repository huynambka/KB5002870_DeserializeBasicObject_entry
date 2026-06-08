using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class ServerUtils
{
	private const string unauthKeyName = "PPSUnauthorizedAccessDetected";

	private const string unsafeKeyName = "AllowUnsafeUpdates";

	public static string DecimalPoint => Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator;

	public static string ThousandSeparator => Thread.CurrentThread.CurrentCulture.NumberFormat.NumberGroupSeparator;

	public static bool UnauthorizedAccessDetected
	{
		get
		{
			if (ContextExtension.Current != null)
			{
				if (ContextExtension.Current.Items.ContainsKey("PPSUnauthorizedAccessDetected"))
				{
					return (bool)ContextExtension.Current.Items["PPSUnauthorizedAccessDetected"];
				}
				return false;
			}
			if (HttpContext.Current != null)
			{
				if (HttpContext.Current.Items.Contains("PPSUnauthorizedAccessDetected"))
				{
					return (bool)HttpContext.Current.Items["PPSUnauthorizedAccessDetected"];
				}
				return false;
			}
			return false;
		}
		set
		{
			if (ContextExtension.Current != null)
			{
				ContextExtension.Current.Items["PPSUnauthorizedAccessDetected"] = value;
				return;
			}
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["PPSUnauthorizedAccessDetected"] = value;
				return;
			}
			throw new InvalidOperationException();
		}
	}

	public static bool AllowUnsafeUpdates
	{
		get
		{
			if (ContextExtension.Current != null)
			{
				if (ContextExtension.Current.Items.ContainsKey("AllowUnsafeUpdates"))
				{
					return (bool)ContextExtension.Current.Items["AllowUnsafeUpdates"];
				}
				return false;
			}
			if (HttpContext.Current != null)
			{
				if (HttpContext.Current.Items.Contains("AllowUnsafeUpdates"))
				{
					return (bool)HttpContext.Current.Items["AllowUnsafeUpdates"];
				}
				return false;
			}
			return false;
		}
		set
		{
			if (ContextExtension.Current != null)
			{
				ContextExtension.Current.Items["AllowUnsafeUpdates"] = value;
				return;
			}
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["AllowUnsafeUpdates"] = value;
				return;
			}
			throw new InvalidOperationException();
		}
	}

	public static int CreateStackTraceId(Exception e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		string text = e.StackTrace;
		int num = 0;
		int length = text.Length;
		for (int i = 0; i < 4; i++)
		{
			int num2 = text.IndexOf(")", num, StringComparison.Ordinal);
			if (num2 <= 0)
			{
				break;
			}
			num = num2 + 1;
			if (num == length)
			{
				break;
			}
		}
		if (num > 0)
		{
			text = text.Substring(0, num);
		}
		string s = Helper.HashString(text).Substring(0, 4);
		return int.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
	}

	private static Exception HandleUnknownException(BpmException bpmEx)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		Exception ex = (Exception)(((object)bpmEx.NativeException) ?? ((object)bpmEx));
		int num = CreateStackTraceId(ex);
		if (!(ex is ThreadAbortException))
		{
			ULSEvent.eventPpsUnexpectedError_ds.Send(num, ex.ToString());
		}
		string format = ServerCommonResources.GetString("ErrorCode_UnexpectedError");
		string text = string.Format(CultureInfo.CurrentCulture, format, new object[1] { num });
		BpmException ex2 = new BpmException(text, ex, (ErrorCode)0);
		ex2.EventLogged = true;
		return (Exception)(object)ex2;
	}

	public static Exception HandleException(string message, Exception ex, ErrorCode code)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		BpmException ex2 = (BpmException)(((object)((ex is BpmException) ? ex : null)) ?? ((object)new BpmException(message, ex, code)));
		if (!ShouldLog())
		{
			ex2.EventLogged = true;
		}
		if (ex2.EventLogged)
		{
			return (Exception)(object)ex2;
		}
		if ((int)ex2.ErrorCode == 0)
		{
			return HandleUnknownException(ex2);
		}
		Logger.Error(((Exception)(object)ex2).Message, (Exception)(((object)ex2.NativeException) ?? ((object)ex2)), ex2.ErrorCode);
		ex2.EventLogged = true;
		return (Exception)(object)ex2;
	}

	public static Exception HandleException(Exception ex)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		BpmException ex2 = (BpmException)(((object)((ex is BpmException) ? ex : null)) ?? ((object)new BpmException(string.Empty, ex, (ErrorCode)0)));
		return HandleException(((Exception)(object)ex2).Message, (Exception)(object)ex2, ex2.ErrorCode);
	}

	public static CultureInfo GetCurrentCulture()
	{
		return Thread.CurrentThread.CurrentCulture;
	}

	public static void SetThreadCultures()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (ServerUrl.CompatibilityLevel != 14)
		{
			return;
		}
		try
		{
			if (SPContext.Current != null)
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)SPContext.Current.RegionalSettings.LocaleId);
				if (Thread.CurrentThread.CurrentCulture.LCID != cultureInfo.LCID)
				{
					Thread.CurrentThread.CurrentCulture = cultureInfo;
				}
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (UnauthorizedAccessException ex2)
		{
			throw new BpmException(ServerCommonResources.GetString("ErrorCode_InvalidPermission"), (Exception)ex2, (ErrorCode)10);
		}
		catch (Exception ex3)
		{
			throw new BpmException(string.Empty, ex3, (ErrorCode)0);
		}
	}

	public static string GetCurrentUserName()
	{
		string text = "";
		if (IsAnonymousUser())
		{
			return "i:Anonymous";
		}
		if (Thread.CurrentPrincipal is ClaimsPrincipal && Thread.CurrentPrincipal.Identity != null)
		{
			if (SPSecurityContext.IsWindowsIdentityAvailable)
			{
				return GetCurrentUserWindowsIdentityName();
			}
			return SPUtility.FormatAccountName(Thread.CurrentPrincipal.Identity.Name);
		}
		if (SPContext.Current != null)
		{
			if (SPContext.Current.Web.CurrentUser != null)
			{
				return ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
			}
			return "i:Anonymous";
		}
		if (Thread.CurrentPrincipal is WindowsPrincipal && Thread.CurrentPrincipal.Identity != null)
		{
			return Thread.CurrentPrincipal.Identity.Name;
		}
		throw new InvalidOperationException();
	}

	public static string GetCurrentUserDisplayName()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		string result = "";
		if (IsAnonymousUser())
		{
			result = ServerCommonResources.GetString("Anonymous");
		}
		else if (SPContext.Current != null)
		{
			result = ((SPContext.Current.Web.CurrentUser == null) ? ServerCommonResources.GetString("Anonymous") : ((SPPrincipal)SPContext.Current.Web.CurrentUser).Name);
		}
		else
		{
			Guid siteCollectionID = ServerUrl.GetSiteCollectionID();
			SPUrlZone webApplicationZone = ServerUrl.GetWebApplicationZone();
			SPSite val = new SPSite(siteCollectionID, webApplicationZone);
			try
			{
				result = ((val.RootWeb.CurrentUser == null) ? ServerCommonResources.GetString("Anonymous") : ((SPPrincipal)val.RootWeb.CurrentUser).Name);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return result;
	}

	public static string GetCurrentUserWindowsIdentityName()
	{
		if (!IsAnonymousUser())
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is ClaimsIdentity) ? identity : null);
			if (val != null)
			{
				bool? flag = null;
				string text = null;
				foreach (Claim claim in val.Claims)
				{
					if (SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claim.ClaimType))
					{
						text = claim.Value;
						if (flag.HasValue)
						{
							break;
						}
					}
					else if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType))
					{
						flag = string.Equals(claim.Value, SPIdentityProviderTypes.Windows, StringComparison.OrdinalIgnoreCase);
						if (text != null)
						{
							break;
						}
					}
				}
				if (flag.HasValue && flag.Value)
				{
					return text;
				}
			}
			if (Thread.CurrentPrincipal.Identity is WindowsIdentity windowsIdentity)
			{
				return windowsIdentity.Name;
			}
		}
		throw new InvalidOperationException();
	}

	public static string GetAbsoluteLocation(RepositoryLocation location)
	{
		string result = string.Empty;
		if (location != null)
		{
			try
			{
				result = Helper.CombineUrls(ServerUrl.ServerAbsolute, ((object)location).ToString());
			}
			catch (Exception)
			{
				result = ((object)location).ToString();
			}
		}
		return result;
	}

	public static bool IsAnonymousUser()
	{
		if (!Thread.CurrentPrincipal.Identity.IsAuthenticated)
		{
			return true;
		}
		if (Thread.CurrentPrincipal.Identity is WindowsIdentity && ((WindowsIdentity)Thread.CurrentPrincipal.Identity).IsAnonymous)
		{
			return true;
		}
		if (Thread.CurrentPrincipal.Identity.Name.ToUpperInvariant().Contains("NT AUTHORITY\\IUSR"))
		{
			return true;
		}
		return false;
	}

	public static bool IsAccessDeniedException(Exception ex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		if (ex == null)
		{
			return false;
		}
		if (ex is UnauthorizedAccessException)
		{
			return true;
		}
		BpmException ex2 = (BpmException)(object)((ex is BpmException) ? ex : null);
		if (ex2 != null)
		{
			ErrorCode errorCode = ex2.ErrorCode;
			switch (errorCode - 10)
			{
			default:
				switch (errorCode - 20810)
				{
				case 0:
				case 1:
				case 2:
				case 3:
				case 4:
				case 7:
				case 8:
				case 9:
				case 10:
					break;
				default:
					goto end_IL_0024;
				}
				goto case 0;
			case 0:
			case 1:
				{
					return true;
				}
				end_IL_0024:
				break;
			}
		}
		return false;
	}

	public static bool ShouldLog()
	{
		try
		{
			if (!IsAnonymousUser())
			{
				return true;
			}
			return !UnauthorizedAccessDetected;
		}
		catch
		{
			return true;
		}
	}

	public static SecureString MakeSecureString(string str)
	{
		if (str == null)
		{
			return null;
		}
		SecureString secureString = new SecureString();
		foreach (char c in str)
		{
			secureString.AppendChar(c);
		}
		secureString.MakeReadOnly();
		return secureString;
	}

	public static string SecureStringToString(SecureString src)
	{
		string text = null;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(src);
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			if (IntPtr.Zero != intPtr)
			{
				Marshal.ZeroFreeBSTR(intPtr);
			}
		}
	}

	public static DateTime GetCurrentUserNow()
	{
		DateTime utcNow = DateTime.UtcNow;
		SPTimeZone currentUserTimezone = GetCurrentUserTimezone();
		if (currentUserTimezone != null)
		{
			return currentUserTimezone.UTCToLocalTime(utcNow);
		}
		return utcNow.ToLocalTime();
	}

	private static SPTimeZone GetCurrentUserTimezone()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		if (SPContext.Current != null)
		{
			if (SPContext.Current.RegionalSettings != null)
			{
				return SPContext.Current.RegionalSettings.TimeZone;
			}
			if (SPContext.Current.Web != null && SPContext.Current.Web.RegionalSettings != null)
			{
				return SPContext.Current.Web.RegionalSettings.TimeZone;
			}
			return null;
		}
		Guid siteCollectionID = ServerUrl.GetSiteCollectionID();
		if (siteCollectionID != Guid.Empty)
		{
			SPSite val = new SPSite(siteCollectionID, ServerUrl.GetWebApplicationZone());
			try
			{
				if (val.RootWeb == null)
				{
					return null;
				}
				if (val.RootWeb.CurrentUser != null && val.RootWeb.CurrentUser.RegionalSettings != null)
				{
					return val.RootWeb.CurrentUser.RegionalSettings.TimeZone;
				}
				if (val.RootWeb.RegionalSettings != null)
				{
					return val.RootWeb.RegionalSettings.TimeZone;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return null;
	}

	public static string GetTempFileForCurrentUser()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		string userName = ((!IsAnonymousUser() && SPSecurityContext.IsWindowsIdentityAvailable) ? GetCurrentUserWindowsIdentityName() : string.Empty);
		string fileName = string.Empty;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			fileName = Path.GetTempFileName();
			FileSecurity fileSecurity = new FileSecurity(fileName, AccessControlSections.Access);
			if (!string.IsNullOrEmpty(userName))
			{
				fileSecurity.AddAccessRule(new FileSystemAccessRule(userName, FileSystemRights.Read, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
				fileSecurity.AddAccessRule(new FileSystemAccessRule(userName, FileSystemRights.Write, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
				fileSecurity.AddAccessRule(new FileSystemAccessRule(userName, FileSystemRights.Delete, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			}
			fileSecurity.AddAccessRule(new FileSystemAccessRule("IUSR", FileSystemRights.Read, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			fileSecurity.AddAccessRule(new FileSystemAccessRule("IUSR", FileSystemRights.Write, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			fileSecurity.AddAccessRule(new FileSystemAccessRule("IUSR", FileSystemRights.Delete, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
			File.SetAccessControl(fileName, fileSecurity);
		});
		return fileName;
	}
}
