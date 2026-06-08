using System;
using System.Collections;
using System.Text;
using System.Web;
using System.Web.Caching;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class QueryUIError
{
	internal enum ErrorLevel
	{
		Fatal = 1,
		Warning = 2,
		Info = 3,
		NoError = 99
	}

	private struct ErrorData
	{
		internal ErrorLevel el;

		internal string Message;
	}

	internal const string SearchUIErrorReportCacheKey = "SearchUIErrorReportCache";

	internal const string SharePointConfigurationKeyName = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	internal readonly string UIErrorReportKeyName = "UIErrorReport";

	private ArrayList m_rgMessageHistory;

	private ErrorLevel m_elWorstError;

	private string m_strWorstError;

	private bool ShowMessageHistoryOnRender
	{
		get
		{
			Cache cache = HttpContext.Current.Cache;
			object obj = cache["SearchUIErrorReportCache"];
			bool flag = false;
			if (obj == null)
			{
				try
				{
					using (PortalApplication.BeginSecurityContext())
					{
						using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
						if (registryKey != null && registryKey.GetValue(UIErrorReportKeyName) != null)
						{
							flag = true;
						}
					}
				}
				catch (Exception)
				{
				}
				cache.Insert("SearchUIErrorReportCache", flag, null);
			}
			else
			{
				flag = (bool)obj;
			}
			return flag;
		}
	}

	internal bool IsFatal => ErrorLevel.Fatal == m_elWorstError;

	internal bool HasError
	{
		get
		{
			if (m_strWorstError == null)
			{
				return m_strWorstError.Length > 0;
			}
			return true;
		}
	}

	internal QueryUIError()
	{
		m_rgMessageHistory = new ArrayList();
		m_elWorstError = ErrorLevel.NoError;
	}

	internal void AddEncodedMessage(ErrorLevel el, string strEncodedMessage)
	{
		AddMessage(el, strEncodedMessage, fIsEncoded: true);
	}

	internal void AddMessage(ErrorLevel el, string strMessage)
	{
		AddMessage(el, strMessage, fIsEncoded: false);
	}

	internal void AddMessage(ErrorLevel el, string strMessage, bool fIsEncoded)
	{
		string text = ((!fIsEncoded) ? SPHttpUtility.HtmlEncode(strMessage) : strMessage);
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

	internal string ToHtmlString()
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
}
