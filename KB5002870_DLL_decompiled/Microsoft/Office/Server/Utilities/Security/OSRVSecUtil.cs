using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.Office.Server.WebControls;
using Microsoft.Web.Administration;

namespace Microsoft.Office.Server.Utilities.Security;

internal class OSRVSecUtil
{
	private const bool s_DefaultRespectIISAnonymousSetting = true;

	internal const int SPS_SITE_PERMID = 0;

	private static Hashtable s_htIsAnonymousOn = new Hashtable();

	private static bool s_bRespectIISSettingChecked = false;

	private static bool s_bRespectIISSetting = false;

	internal static Type TYPE_INT = Type.GetType("System.Int32");

	internal static Type TYPE_BOOLEAN = Type.GetType("System.Boolean");

	internal static Type TYPE_DATETIME = Type.GetType("System.DateTime");

	internal static Type TYPE_DBNULL = Type.GetType("System.DBNull");

	internal static Type TYPE_STRING = Type.GetType("System.String");

	internal static Type TYPE_GUID = Type.GetType("System.Guid");

	internal static Type TYPE_BYTE = Type.GetType("System.Byte");

	internal static Type TYPE_OBJECT = Type.GetType("System.Object");

	internal static IIdentity CurrentUserIdentity
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.User.Identity is WindowsIdentity)
			{
				return (WindowsIdentity)current.User.Identity;
			}
			return WindowsIdentity.GetCurrent();
		}
	}

	internal static bool IsUserAuthenticated
	{
		get
		{
			if (!s_bRespectIISSettingChecked)
			{
				string webConfigEntry = AppInfo.GetWebConfigEntry("EnforceIISAnonymousSetting");
				if (webConfigEntry == null)
				{
					s_bRespectIISSetting = true;
				}
				else
				{
					try
					{
						s_bRespectIISSetting = bool.Parse(webConfigEntry);
					}
					catch
					{
						ULS.SendTraceTag(913339190u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Can't get sense out of SPS-EnforceIISAnonymousSetting");
						s_bRespectIISSetting = true;
					}
				}
				ULS.SendTraceTag(913339191u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "EnforceIISAnonymousSetting is {0}.", s_bRespectIISSetting.ToString(CultureInfo.InvariantCulture));
				s_bRespectIISSettingChecked = true;
			}
			if (!s_bRespectIISSetting)
			{
				ULS.SendTraceTag(913339192u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Based on IE to decide if user is anonymous");
				return ((WindowsIdentity)CurrentUserIdentity).IsAuthenticated;
			}
			ULS.SendTraceTag(913339193u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Based on IIS to decide if user is anonymous");
			if (HttpContext.Current == null)
			{
				return true;
			}
			string text = HttpContext.Current.Request.ServerVariables["APPL_MD_PATH"];
			object obj2 = s_htIsAnonymousOn[text];
			if (obj2 == null)
			{
				string AnonymousAccount;
				bool flag = IsIISAnonymousTurnedOn(out AnonymousAccount);
				ULS.SendTraceTag(913339233u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "IIS anonymous is " + (flag ? "ON" : "OFF") + " for " + text + " with username: " + AnonymousAccount);
				s_htIsAnonymousOn[text] = flag;
				obj2 = flag;
			}
			return !(bool)obj2;
		}
	}

	[DllImport("AdvApi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool GetTokenInformation(IntPtr hToken, int TokenInformationClass, IntPtr TokenInformation, int TokenInformationLength, out int ReturnLength);

	internal static bool IsIISAnonymousTurnedOn(out string AnonymousAccount)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		AnonymousAccount = null;
		if (HttpContext.Current == null)
		{
			return false;
		}
		HttpRequest request = HttpContext.Current.Request;
		string text = request.ServerVariables["APPL_MD_PATH"];
		string[] array = text.Split('/');
		_ = "IIS://LocalHost/W3SVC/" + array[text.StartsWith("/") ? 3 : 2] + text.Substring(text.IndexOf("/ROOT", StringComparison.OrdinalIgnoreCase));
		bool result;
		try
		{
			using (ServerApplication.BeginSecurityContext())
			{
				ServerManager val = new ServerManager();
				long siteID = Convert.ToInt64(array[text.StartsWith("/") ? 3 : 2]);
				string text2 = "/ROOT/";
				string text3 = text.Substring(checked(text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) + text2.Length));
				Site val2 = ((IEnumerable<Site>)val.Sites).First((Site s) => s.Id == siteID);
				Configuration webConfiguration = val.GetWebConfiguration(val2.Name);
				ConfigurationSection section = webConfiguration.GetSection("system.webServer/security/authentication/anonymousAuthentication", text3);
				result = (bool)((ConfigurationElement)section)["enabled"];
				AnonymousAccount = (string)((ConfigurationElement)section)["userName"];
				val.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913339186u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Exception in OSRVSecUtil.IsAnonymousTurnedOn {0}. Assume it false.", ex);
			result = false;
		}
		return result;
	}

	internal static void DealWithAnonymous(string AnonymousAccount)
	{
		ULS.SendTraceTag(913339187u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "OSRVSecUtil::DealWithAnonymous (BEGIN)");
		HttpResponse response = HttpContext.Current.Response;
		bool flag = true;
		string value = ConfigurationManager.AppSettings["UseAdminPageOnAnonymousVDir"];
		try
		{
			flag = bool.Parse(value);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913339188u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Exception in OSRVSecUtil.DealWithAnonymous: {0}.", ex);
			flag = true;
		}
		if (!flag)
		{
			response.Clear();
			response.StatusCode = 403;
			response.End();
		}
		else
		{
			string name = WindowsIdentity.GetCurrent().Name;
			if (StringSupport.StringCompareInvariantCulture(name.Substring(checked(name.LastIndexOf('\\') + 1)), AnonymousAccount, ignoreCase: true) == 0)
			{
				response.Clear();
				response.StatusCode = 401;
				response.End();
				response.Close();
			}
		}
		ULS.SendTraceTag(913339189u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "OSRVSecUtil::DealWithAnonymous (END)");
	}

	internal static byte[] GetUserSid(string strThisUserAccount, out AdvApi.SID_NAME_USE sidNameUse)
	{
		StringBuilder domainName = null;
		int cbSid = 0;
		int cbDomainName = 0;
		AdvApi.SID_NAME_USE peUse = AdvApi.SID_NAME_USE.SidTypeUnknown;
		AdvApi.SID Sid = default(AdvApi.SID);
		AdvApi.LookupAccountName(null, strThisUserAccount, out Sid, ref cbSid, domainName, ref cbDomainName, out peUse);
		if (cbSid == 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("Exception_SecurityUtility_cs1"), new object[1] { strThisUserAccount }));
		}
		domainName = new StringBuilder(cbDomainName);
		byte[] array = new byte[cbSid];
		AdvApi.LookupAccountName(null, strThisUserAccount, out Sid, ref cbSid, domainName, ref cbDomainName, out peUse);
		int num = 0;
		checked
		{
			array[num++] = Sid.Revision;
			array[num++] = Sid.SubAuthorityCount;
			for (int i = 0; i < 6; i++)
			{
				array[num++] = Sid.IdentifierAuthority.Value[i];
			}
			for (int j = 0; j < Sid.SubAuthorityCount; j++)
			{
				byte[] bytes = BitConverter.GetBytes(Sid.SubAuthority[j]);
				for (int k = 0; k < bytes.Length; k++)
				{
					array[num++] = bytes[k];
				}
			}
			sidNameUse = peUse;
			return array;
		}
	}

	private static string ReverseSidLookup(AdvApi.SID sid)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		StringBuilder stringBuilder2 = new StringBuilder(256);
		StringBuilder stringBuilder3 = new StringBuilder(256);
		AdvApi.SID_NAME_USE peUse = AdvApi.SID_NAME_USE.SidTypeUnknown;
		int cbName = 256;
		AdvApi.LookupAccountSid(null, ref sid, stringBuilder2, ref cbName, stringBuilder, ref cbName, ref peUse);
		stringBuilder3.Append(stringBuilder);
		stringBuilder3.Append('\\');
		stringBuilder3.Append(stringBuilder2);
		return stringBuilder3.ToString();
	}
}
