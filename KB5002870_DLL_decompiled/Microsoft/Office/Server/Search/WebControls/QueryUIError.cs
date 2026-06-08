using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.WebControls;

internal class QueryUIError : IQueryUIError
{
	private struct ErrorData
	{
		internal ErrorLevel el;

		internal string Message;
	}

	internal static readonly string SearchUIErrorReportCacheKey = "SearchUIErrorReportCache";

	internal static readonly string SharePointConfigurationKeyName = "Software\\Microsoft\\Office Server\\16.0";

	internal readonly string UIErrorReportKeyName = "UIErrorReport";

	private ArrayList m_rgMessageHistory;

	private ErrorLevel m_elWorstError;

	private string m_strWorstError;

	internal bool ShowMessageHistoryOnRender
	{
		get
		{
			Cache cache = HttpContext.Current.Cache;
			object obj = cache[SearchUIErrorReportCacheKey];
			bool flag = false;
			if (obj == null)
			{
				try
				{
					using (WebPartPlatform.Current.BeginSecurityContext())
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SharePointConfigurationKeyName);
						if (registryKey != null && registryKey.GetValue(UIErrorReportKeyName) != null)
						{
							flag = true;
						}
					}
				}
				catch (Exception)
				{
				}
				cache.Insert(SearchUIErrorReportCacheKey, flag, null);
			}
			else
			{
				flag = (bool)obj;
			}
			return flag;
		}
	}

	public bool IsFatal => ErrorLevel.Fatal == m_elWorstError;

	internal bool HasError => !string.IsNullOrEmpty(m_strWorstError);

	internal QueryUIError()
	{
		m_rgMessageHistory = new ArrayList();
		m_elWorstError = ErrorLevel.NoError;
	}

	internal void AddEncodedMessage(ErrorLevel el, string strEncodedMessage)
	{
		AddMessage(el, strEncodedMessage, fIsEncoded: true);
	}

	public void AddMessage(ErrorLevel el, string strMessage)
	{
		AddMessage(el, strMessage, fIsEncoded: false);
	}

	internal void AddMessage(ErrorLevel el, string strMessage, bool fIsEncoded)
	{
		string text = ((!fIsEncoded) ? WebPartPlatform.Current.HtmlEncode(strMessage) : strMessage);
		ErrorData errorData = default(ErrorData);
		errorData.el = el;
		errorData.Message = text;
		m_rgMessageHistory.Add(errorData);
		if (m_elWorstError > el)
		{
			m_elWorstError = el;
			m_strWorstError = text;
		}
	}

	public string ToHtmlString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (m_strWorstError != null && m_strWorstError.Trim().Length > 0)
		{
			switch (m_elWorstError)
			{
			case ErrorLevel.Fatal:
				stringBuilder.Append("<span class=ms-descriptiontext>");
				stringBuilder.Append(m_strWorstError);
				stringBuilder.Append("</span>");
				break;
			case ErrorLevel.Warning:
				stringBuilder.Append("<span class=ms-descriptiontext>");
				stringBuilder.Append(m_strWorstError);
				stringBuilder.Append("</span>");
				break;
			}
		}
		if (ShowMessageHistoryOnRender)
		{
			stringBuilder.Append("<DIV style=\"display:none\">");
			IEnumerator enumerator = m_rgMessageHistory.GetEnumerator();
			while (enumerator.MoveNext())
			{
				switch (((ErrorData)enumerator.Current).el)
				{
				case ErrorLevel.Fatal:
					stringBuilder.Append("Fatal error occured: ");
					break;
				case ErrorLevel.Info:
					stringBuilder.Append("Information(call stack): ");
					break;
				case ErrorLevel.Warning:
					stringBuilder.Append("Warning(from call stack): ");
					break;
				}
				stringBuilder.Append(((ErrorData)enumerator.Current).Message);
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("</DIV>");
		}
		stringBuilder.ToString();
		return stringBuilder.ToString();
	}

	internal static bool IsMalformedQueryException(Exception ex)
	{
		if (ex is AllNoiseQueryException || ex is InvalidPropertyException || ex is QueryContainsOnlyExcludedTermsException || ex is QueryMalformedException || ex is RankingModelNotFoundException || ex is ScopeNotFoundException || ex is SearchServiceNotFoundException || ex is SrhdcException || ex is FASTSearchQueryException || ex is TooComplexQueryException)
		{
			return true;
		}
		return false;
	}

	internal static string GetErrorMessageOrRedirectToErrorPage(Exception ex, bool showMessages)
	{
		if (ex == null)
		{
			return string.Empty;
		}
		if (IsMalformedQueryException(ex))
		{
			return ex.Message;
		}
		string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResults_SearchQueryExceptionMsg_Error), new object[1] { ex.GetType() });
		ULS.SendExceptionTag(1731291705u, ULSCat.msoulscat_SEARCH_Query, ex, "{0}", text);
		string msg = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchResults_SearchQueryExceptionMsg_Error), new object[1] { showMessages ? ex.ToString() : string.Empty });
		RedirectToErrorPage(msg);
		return string.Empty;
	}

	internal static void RedirectToErrorPage()
	{
		RedirectToErrorPage(string.Empty);
	}

	internal static void RedirectToErrorPage(string msg)
	{
		SPUtility.TransferToErrorPage(msg);
	}
}
