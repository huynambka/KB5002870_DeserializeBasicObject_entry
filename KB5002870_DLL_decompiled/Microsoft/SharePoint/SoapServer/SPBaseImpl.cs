using System;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Services;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

internal class SPBaseImpl
{
	internal const int cCharsMaxWebUrl = 236;

	internal const int cCharsMaxWebName = 128;

	internal const int cTrySubWeb = 10000;

	internal const int cCharsMakeUnique = 6;

	protected WebService m_WebService;

	protected SPSite Site
	{
		get
		{
			SPSite contextSite = SPControl.GetContextSite(Context);
			if (contextSite == null)
			{
				Send404();
			}
			return contextSite;
		}
	}

	protected HttpContext Context => m_WebService.Context;

	protected GenericService WebService => m_WebService as GenericService;

	protected virtual bool ThrowOriginalExceptionOnGetSPList => false;

	internal SPWeb Web
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (contextWeb == null)
			{
				Send404();
			}
			if (!contextWeb.Exists)
			{
				Send404();
			}
			return contextWeb;
		}
	}

	protected SPBaseImpl(WebService webService)
	{
		if (webService == null)
		{
			throw new ArgumentNullException();
		}
		m_WebService = webService;
	}

	internal void Send404()
	{
		Send404(m_WebService.Context);
	}

	internal static void Send404(HttpContext ctx)
	{
		SPUtilityInternal.Send404(ctx);
	}

	internal void EnsureUserAuthenticationIfAnonymousDisallowed()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		SPWeb web = Web;
		if (web != null && SPUtilityInternal.IsUserAuthenticated)
		{
			return;
		}
		CodeToRunWithElevatedSite val = null;
		bool allowAnonymousAccess = false;
		if (web != null)
		{
			if (val == null)
			{
				val = (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					allowAnonymousAccess = elevatedWeb.AllowAnonymousAccess;
				};
			}
			SPSecurity.RunWithElevatedSiteAndWeb(web, val);
		}
		if (!allowAnonymousAccess)
		{
			SPUtility.EnsureAuthentication(web);
		}
	}

	internal SPList GetSPList(string strListName)
	{
		return GetSPList(strListName, bGetMetaData: true, bGetSecurityData: false);
	}

	internal SPList GetSPList(string strListName, bool bGetMetaData)
	{
		return GetSPList(strListName, bGetMetaData, bGetSecurityData: false);
	}

	internal SPList GetSPList(string strListName, bool bGetMetaData, bool bGetSecurityData)
	{
		SPList val = null;
		try
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			if (contextWeb == null)
			{
				Send404();
			}
			return GetSPList(contextWeb, strListName, bGetMetaData, bGetSecurityData);
		}
		catch (COMException ex)
		{
			Guid guid = default(Guid);
			if (ex.ErrorCode == -2113929210 && SPUtility.TryParseGuid(strListName, ref guid))
			{
				Guid webIdOfList = Web.GetWebIdOfList(guid);
				if (webIdOfList != Guid.Empty && webIdOfList != Web.ID)
				{
					SPWeb spWeb = Web.Site.OpenWeb(webIdOfList);
					return GetSPList(spWeb, strListName, bGetMetaData, bGetSecurityData);
				}
				throw;
			}
			throw;
		}
	}

	protected SPView GetSPView(string strListName, string strViewID)
	{
		return GetSPView(GetSPList(strListName), strViewID);
	}

	internal SPView GetSPView(SPList spList, string strViewID)
	{
		if (spList == null)
		{
			throw new ArgumentNullException();
		}
		try
		{
			SPViewCollection views = spList.Views;
			if (SPUtility.IsGuid(strViewID))
			{
				return views[new Guid(strViewID)];
			}
			return spList.DefaultView;
		}
		catch (ArgumentException)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)5, new object[0]);
		}
	}

	internal static SPView GetSPView(SPViewCollection spViews, SPView defaultView, string strViewID)
	{
		if (spViews == null)
		{
			throw new ArgumentNullException();
		}
		try
		{
			if (SPUtility.IsGuid(strViewID))
			{
				return spViews[new Guid(strViewID)];
			}
			return defaultView;
		}
		catch (ArgumentException)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)5, new object[0]);
		}
	}

	internal SPList GetSPList(SPWeb spWeb, string strListName)
	{
		return GetSPList(spWeb, strListName, bGetMetaData: true, bGetSecurityData: false);
	}

	protected SPList GetSPList(SPWeb spWeb, string strListName, bool bGetMetaData)
	{
		return GetSPList(spWeb, strListName, bGetMetaData, bGetSecurityData: false);
	}

	protected SPList GetSPList(SPWeb spWeb, string strListName, bool bGetMetaData, bool bGetSecurityData)
	{
		if (spWeb == null || strListName == null)
		{
			throw new ArgumentNullException();
		}
		SPList result = null;
		if (strListName == "UserInfo")
		{
			result = spWeb.SiteUserInfoList;
		}
		else if (!SPUtility.IsGuid(strListName))
		{
			result = GetSPListByTitle(spWeb, strListName);
		}
		else
		{
			try
			{
				result = spWeb.Lists.GetList(new Guid(strListName), bGetMetaData, bGetSecurityData);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2195999u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Exception caught for spWeb.Lists.GetList call: {0}", new object[1] { ex });
				bool flag = false;
				try
				{
					result = GetSPListByTitle(spWeb, strListName);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2196000u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Exception caught for GetSPListByTitle call: {0}", new object[1] { ex2 });
					if (!ThrowOriginalExceptionOnGetSPList)
					{
						throw;
					}
					flag = true;
				}
				if (flag)
				{
					throw;
				}
			}
		}
		return result;
	}

	protected SPList GetSPListByTitle(SPWeb spWeb, string strListName)
	{
		if (spWeb == null || strListName == null)
		{
			throw new ArgumentNullException();
		}
		try
		{
			spWeb.Lists.IncludeRootFolder = true;
			return spWeb.Lists[strListName];
		}
		catch (ArgumentException)
		{
			throw SoapErrors.MakeCOMException((SoapErrorsEnum)6, new object[0]);
		}
	}

	protected SPView GetDefaultSPView(SPList spList)
	{
		if (spList == null)
		{
			throw new ArgumentNullException();
		}
		return GetSPView(spList, null);
	}

	protected SPView GetDefaultSPView(string strListName)
	{
		return GetDefaultSPView(GetSPList(strListName));
	}

	internal string MakeSubwebNameLegal(SPWeb spWeb, string strSubWeb)
	{
		string text = "";
		int num = 236 - spWeb.Url.Length;
		if (num > 128)
		{
			num = 128;
		}
		strSubWeb = strSubWeb.Trim();
		int length = strSubWeb.Length;
		if (strSubWeb.Length > num - 6)
		{
			strSubWeb = strSubWeb.Substring(0, num - 6);
			length = strSubWeb.Length;
		}
		int i;
		for (i = 0; i < length; i++)
		{
			char c = strSubWeb[i];
			if (!SPUrlUtility.IsLegalCharInUrl(c) || c == '+' || c == '.')
			{
				c = '_';
			}
			text += c;
		}
		length = text.Length;
		for (i = 0; i < length && (text[i] == '_' || text[i] == ' '); i++)
		{
		}
		if (i > 0)
		{
			text = text.Substring(i);
		}
		return text.Trim();
	}

	internal void AvoidInUseUrl(SPWeb spWeb, string strSubWeb, string strInUse, ref bool fExists, ref bool[] fExistsExt)
	{
		if (SPUtilityInternal.StsCompareStrings(strInUse, strSubWeb))
		{
			fExists = true;
		}
		else
		{
			if (!SPUtilityInternal.StsStartsWith(strInUse, strSubWeb))
			{
				return;
			}
			string text = strInUse.Substring(strSubWeb.Length);
			if (text.Length >= 3 && text.StartsWith("(") && text.EndsWith(")"))
			{
				text = text.Substring(1, text.Length - 2);
				int num = Convert.ToInt32(text);
				if (num >= 1 && num < 10000)
				{
					fExistsExt[num] = true;
				}
			}
		}
	}

	internal string MakeSubwebUnique(SPWeb spWeb, ref string strSubWebIn)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		try
		{
			bool[] fExistsExt = new bool[10000];
			string text = MakeSubwebNameLegal(spWeb, strSubWebIn);
			if (text == "")
			{
				return Guid.NewGuid().ToString();
			}
			spWeb.Lists.IncludeRootFolder = true;
			bool fExists = false;
			for (int i = 0; i < 10000; i++)
			{
				fExistsExt[i] = false;
			}
			string[] names = spWeb.Webs.Names;
			for (int j = 0; j < names.Length; j++)
			{
				AvoidInUseUrl(spWeb, text, names[j], ref fExists, ref fExistsExt);
			}
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				foreach (SPList item in (SPBaseCollection)spWeb.Lists)
				{
					SPList val2 = item;
					try
					{
						AvoidInUseUrl(spWeb, text, val2.RootFolder.Url, ref fExists, ref fExistsExt);
					}
					catch
					{
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (!fExists)
			{
				return text;
			}
			for (int i = 1; i < 10000; i++)
			{
				if (!fExistsExt[i])
				{
					if (text == strSubWebIn)
					{
						strSubWebIn = text + "(" + Convert.ToString(i) + ")";
					}
					return text + "(" + Convert.ToString(i) + ")";
				}
			}
		}
		catch
		{
		}
		return Guid.NewGuid().ToString();
	}
}
