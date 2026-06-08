using System;
using System.Globalization;
using System.Reflection;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
internal sealed class SPScenarioState
{
	private SPScenarioContext m_ScenarioContext;

	private SPScenarioStateType m_StateType;

	private string m_SectionTitle;

	private string m_CurrentPageUrl;

	private string m_NextPageUrl;

	private string m_NextPageCallback;

	private string m_CancelPageUrl;

	private string m_CompletionPageUrl;

	[NonSerialized]
	private Page m_Page;

	internal string SectionTitle => m_SectionTitle;

	internal bool IsEndState
	{
		get
		{
			if (StateType == SPScenarioStateType.End)
			{
				return true;
			}
			return false;
		}
	}

	internal bool Visited => CurrentPage != null;

	private string NextPageUrl => m_NextPageUrl;

	private string NextPageCallback => m_NextPageCallback;

	private string CurrentPageUrl => m_CurrentPageUrl;

	private string CancelPageUrl => m_CancelPageUrl;

	private string CompletionPageUrl => m_CompletionPageUrl;

	private SPScenarioStateType StateType => m_StateType;

	internal Page CurrentPage
	{
		get
		{
			return m_Page;
		}
		set
		{
			m_Page = value;
		}
	}

	private SPScenarioContext Context => m_ScenarioContext;

	internal SPScenarioState(SPScenarioContext context, string sectionTitle, string currentPageUrl, string nextPageUrl, string nextPageCallback, string cancelPageUrl, string completionPageUrl, SPScenarioStateType stateType)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(sectionTitle))
		{
			throw new ArgumentNullException("sectionTitle");
		}
		if (string.IsNullOrEmpty(currentPageUrl))
		{
			throw new ArgumentNullException("currentPageUrl");
		}
		if (string.IsNullOrEmpty(cancelPageUrl))
		{
			throw new ArgumentNullException("cancelPageUrl");
		}
		if (string.IsNullOrEmpty(nextPageUrl) && string.IsNullOrEmpty(nextPageCallback) && string.IsNullOrEmpty(completionPageUrl))
		{
			throw new ArgumentException();
		}
		if (string.IsNullOrEmpty(nextPageUrl) && string.IsNullOrEmpty(nextPageCallback) && !string.IsNullOrEmpty(completionPageUrl) && stateType != SPScenarioStateType.End)
		{
			throw new ArgumentException("stateType");
		}
		m_ScenarioContext = context;
		m_SectionTitle = sectionTitle;
		m_CurrentPageUrl = GetNormalizedUrlValue(currentPageUrl);
		m_CancelPageUrl = GetNormalizedUrlValue(cancelPageUrl);
		m_CompletionPageUrl = GetNormalizedUrlValue(completionPageUrl);
		m_NextPageUrl = GetNormalizedUrlValue(nextPageUrl);
		m_NextPageCallback = nextPageCallback;
		m_StateType = stateType;
	}

	internal static string GetNormalizedUrlValue(string pageUrl)
	{
		string text = pageUrl;
		if (!string.IsNullOrEmpty(text))
		{
			text = HttpUtility.UrlDecode(text);
			text = text.ToLowerInvariant();
		}
		return text;
	}

	internal bool IsValid(Page page)
	{
		string normalizedUrlValue = GetNormalizedUrlValue(page.Request.Url.LocalPath.Trim('/'));
		string text = CurrentPageUrl.Trim('/');
		if (!normalizedUrlValue.Equals(text, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1920625763u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The current state '{0}' doesn't match the Page '{1}'", text, normalizedUrlValue);
			return false;
		}
		CurrentPage = page;
		return true;
	}

	internal string ChangeState(bool redirect, bool cancel)
	{
		string empty = string.Empty;
		bool flag = false;
		if (cancel)
		{
			empty = CancelPageUrl;
			Context.TearDownSessionContext(CurrentPage);
		}
		else if (StateType == SPScenarioStateType.End)
		{
			empty = CompletionPageUrl;
			Context.TearDownSessionContext(CurrentPage);
		}
		else
		{
			empty = EvaluateNextPageUrl();
			flag = true;
			Context.ChangeState(empty);
		}
		string text = "scenarioId=" + SPHttpUtility.UrlKeyValueEncode(Context.ScenarioId);
		SPUtility.DetermineRedirectUrl(empty, SPRedirectFlags.UseSource, HttpContext.Current, flag ? text : null, out var urlRedirect);
		if (redirect)
		{
			SPUtility.Redirect(empty, SPRedirectFlags.UseSource, HttpContext.Current, flag ? text : null);
		}
		return urlRedirect;
	}

	private string EvaluateNextPageUrl()
	{
		string text = string.Empty;
		Type baseType = CurrentPage.GetType().BaseType;
		if (!string.IsNullOrEmpty(NextPageCallback))
		{
			try
			{
				text = (string)baseType.InvokeMember(NextPageCallback, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, CurrentPage, null, CultureInfo.CurrentCulture);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1920625771u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Callback to method '{0}' on page '{1}' failed with exception '{2}'.", NextPageCallback, baseType.ToString(), ex.ToString());
				if (string.IsNullOrEmpty(NextPageUrl))
				{
					throw;
				}
				ULS.SendTraceTag(1920625772u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The scenario will fallback to NextPageUrl '{0}' specified in xml file.", NextPageUrl);
				text = NextPageUrl;
			}
		}
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(NextPageUrl))
		{
			text = NextPageUrl;
		}
		return GetNormalizedUrlValue(text);
	}
}
