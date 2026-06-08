using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class CURLBuilder
{
	protected NameValueCollection m_nvcolParams = new NameValueCollection();

	protected string m_strPageBaseURL;

	protected ResourceFileContext m_rfc;

	private static string[] s_rgstrParamNames;

	private static string[] s_rgstrPageNames;

	public string URL
	{
		get
		{
			string text = "?";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(ResourceFilePath.GetResourceFileUrl(m_rfc, m_strPageBaseURL)));
			foreach (string key in m_nvcolParams.Keys)
			{
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, "{0}{1}={2}", new object[3]
				{
					text,
					SPHttpUtility.UrlKeyValueEncode(key),
					SPHttpUtility.UrlKeyValueEncode(m_nvcolParams[key])
				}));
				text = "&";
			}
			return stringBuilder.ToString();
		}
	}

	static CURLBuilder()
	{
		s_rgstrParamNames = new string[7] { "CatID", "Mode", "RetToCat", "AnchorID", "ConsoleView", "PageView", "ErrorText" };
		s_rgstrPageNames = Enum.GetNames(typeof(EPage));
		if (Enum.GetNames(typeof(EURLParam)).Length != s_rgstrParamNames.Length)
		{
			throw new Exception("EURLParams and s_rgstrParamNames are of different sizes!");
		}
	}

	public static void RedirectToError(LocStringId locid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		RedirectToError(StringResourceManager.GetString(locid));
	}

	public static void RedirectToError(string strErrorText)
	{
		CURLBuilder cURLBuilder = new CURLBuilder(ResourceFileContext.SiteAdminPage, EPage.Error);
		cURLBuilder.SetParam(EURLParam.ErrorText, strErrorText);
		SPUtility.Redirect(cURLBuilder.URL, (SPRedirectFlags)64, HttpContext.Current);
	}

	public static string GetParam(EURLParam parm)
	{
		return GetParam(s_rgstrParamNames[(int)parm]);
	}

	public static string GetParam(string strParam)
	{
		return SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, strParam);
	}

	public CURLBuilder(ResourceFileContext rfc, EPage epage)
		: this(s_rgstrPageNames[(int)epage] + ".aspx")
	{
		m_rfc = rfc;
	}

	public CURLBuilder(string strPage)
	{
		m_strPageBaseURL = strPage;
		CopyParam(EURLParam.CatID);
	}

	public void SetParam(EURLParam param, string strValue)
	{
		SetParam(s_rgstrParamNames[(int)param], strValue);
	}

	public void SetParam(string strParam, string strValue)
	{
		if (strValue.Length < 2048)
		{
			m_nvcolParams[strParam] = strValue;
		}
	}

	public void RemoveParam(EURLParam param)
	{
		RemoveParam(s_rgstrParamNames[(int)param]);
	}

	public void RemoveParam(string strParam)
	{
		if (m_nvcolParams[strParam] != null)
		{
			m_nvcolParams.Remove(strParam);
		}
	}

	public void CopyParam(EURLParam param)
	{
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, s_rgstrParamNames[(int)param]);
		if (value != null)
		{
			SetParam(param, value);
		}
	}

	public void CopyAllParams()
	{
		foreach (string item in HttpContext.Current.Request.QueryString)
		{
			SetParam(item, SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, item));
		}
	}
}
