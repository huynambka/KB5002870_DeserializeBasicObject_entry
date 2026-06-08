using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectWindowPerformanceLog : SPSimpleUsageEvent
{
	internal string UserAgent;

	internal string HostName;

	internal string PathName;

	internal long NavigationStart;

	internal long UnloadEventStart;

	internal long UnloadEventEnd;

	internal long RedirectStart;

	internal long RedirectEnd;

	internal long FetchStart;

	internal long DomainLookupStart;

	internal long DomainLookupEnd;

	internal long ConnectStart;

	internal long ConnectEnd;

	internal long RequestStart;

	internal long ResponseStart;

	internal long ResponseEnd;

	internal long DomLoading;

	internal long DomInteractive;

	internal long DomContentLoadedEventStart;

	internal long DomContentLoadedEventEnd;

	internal long DomComplete;

	internal long LoadEventStart;

	internal long LoadEventEnd;

	internal int RedirectCount;

	internal int NavigationType;

	internal int ScriptResourceCount;

	internal long ScriptResourceDownloadStart;

	internal long ScriptResourceDownloadEnd;

	internal int ThemeResourceCount;

	internal long ThemeResourceDownloadStart;

	internal long ThemeResourceDownloadEnd;

	internal int ImageResourceCount;

	internal long ImageResourceDownloadStart;

	internal long ImageResourceDownloadEnd;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("HostName", HostName);
			dictionary.Add("PathName", PathName);
			dictionary.Add("NavigationStart", NavigationStart);
			dictionary.Add("UnloadEventStart", UnloadEventStart);
			dictionary.Add("UnloadEventEnd", UnloadEventEnd);
			dictionary.Add("RedirectStart", RedirectStart);
			dictionary.Add("RedirectEnd", RedirectEnd);
			dictionary.Add("FetchStart", FetchStart);
			dictionary.Add("DomainLookupStart", DomainLookupStart);
			dictionary.Add("DomainLookupEnd", DomainLookupEnd);
			dictionary.Add("ConnectStart", ConnectStart);
			dictionary.Add("ConnectEnd", ConnectEnd);
			dictionary.Add("RequestStart", RequestStart);
			dictionary.Add("ResponseStart", ResponseStart);
			dictionary.Add("ResponseEnd", ResponseEnd);
			dictionary.Add("DomLoading", DomLoading);
			dictionary.Add("DomInteractive", DomInteractive);
			dictionary.Add("DomContentLoadedEventStart", DomContentLoadedEventStart);
			dictionary.Add("DomContentLoadedEventEnd", DomContentLoadedEventEnd);
			dictionary.Add("DomComplete", DomComplete);
			dictionary.Add("LoadEventStart", LoadEventStart);
			dictionary.Add("LoadEventEnd", LoadEventEnd);
			dictionary.Add("RedirectCount", RedirectCount);
			dictionary.Add("NavigationType", NavigationType);
			dictionary.Add("ScriptResourceCount", ScriptResourceCount);
			dictionary.Add("ScriptResourceDownloadStart", ScriptResourceDownloadStart);
			dictionary.Add("ScriptResourceDownloadEnd", ScriptResourceDownloadEnd);
			dictionary.Add("ThemeResourceCount", ThemeResourceCount);
			dictionary.Add("ThemeResourceDownloadStart", ThemeResourceDownloadStart);
			dictionary.Add("ThemeResourceDownloadEnd", ThemeResourceDownloadEnd);
			dictionary.Add("ImageResourceCount", ImageResourceCount);
			dictionary.Add("ImageResourceDownloadStart", ImageResourceDownloadStart);
			dictionary.Add("ImageResourceDownloadEnd", ImageResourceDownloadEnd);
			return dictionary;
		}
	}

	public ProjectWindowPerformanceLog(string pUserAgent, string pHostName, string pPathName, long pNavigationStart, long pUnloadEventStart, long pUnloadEventEnd, long pRedirectStart, long pRedirectEnd, long pFetchStart, long pDomainLookupStart, long pDomainLookupEnd, long pConnectStart, long pConnectEnd, long pRequestStart, long pResponseStart, long pResponseEnd, long pDomLoading, long pDomInteractive, long pDomContentLoadedEventStart, long pDomContentLoadedEventEnd, long pDomComplete, long pLoadEventStart, long pLoadEventEnd, int pRedirectCount, int pNavigationType, int pScriptResourceCount, long pScriptResourceDownloadStart, long pScriptResourceDownloadEnd, int pThemeResourceCount, long pThemeResourceDownloadStart, long pThemeResourceDownloadEnd, int pImageResourceCount, long pImageResourceDownloadStart, long pImageResourceDownloadEnd)
	{
		UserAgent = pUserAgent;
		HostName = pHostName;
		PathName = pPathName;
		NavigationStart = pNavigationStart;
		UnloadEventStart = pUnloadEventStart;
		UnloadEventEnd = pUnloadEventEnd;
		RedirectStart = pRedirectStart;
		RedirectEnd = pRedirectEnd;
		FetchStart = pFetchStart;
		DomainLookupStart = pDomainLookupStart;
		DomainLookupEnd = pDomainLookupEnd;
		ConnectStart = pConnectStart;
		ConnectEnd = pConnectEnd;
		RequestStart = pRequestStart;
		ResponseStart = pResponseStart;
		ResponseEnd = pResponseEnd;
		DomLoading = pDomLoading;
		DomInteractive = pDomInteractive;
		DomContentLoadedEventStart = pDomContentLoadedEventStart;
		DomContentLoadedEventEnd = pDomContentLoadedEventEnd;
		DomComplete = pDomComplete;
		LoadEventStart = pLoadEventStart;
		LoadEventEnd = pLoadEventEnd;
		RedirectCount = pRedirectCount;
		NavigationType = pNavigationType;
		ScriptResourceCount = pScriptResourceCount;
		ScriptResourceDownloadStart = pScriptResourceDownloadStart;
		ScriptResourceDownloadEnd = pScriptResourceDownloadEnd;
		ThemeResourceCount = pThemeResourceCount;
		ThemeResourceDownloadStart = pThemeResourceDownloadStart;
		ThemeResourceDownloadEnd = pThemeResourceDownloadEnd;
		ImageResourceCount = pImageResourceCount;
		ImageResourceDownloadStart = pImageResourceDownloadStart;
		ImageResourceDownloadEnd = pImageResourceDownloadEnd;
	}

	internal ProjectWindowPerformanceLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectWindowPerformanceLog", PropertyDictionary);
	}

	public static void WriteLog(string pUserAgent, string pHostName, string pPathName, long pNavigationStart, long pUnloadEventStart, long pUnloadEventEnd, long pRedirectStart, long pRedirectEnd, long pFetchStart, long pDomainLookupStart, long pDomainLookupEnd, long pConnectStart, long pConnectEnd, long pRequestStart, long pResponseStart, long pResponseEnd, long pDomLoading, long pDomInteractive, long pDomContentLoadedEventStart, long pDomContentLoadedEventEnd, long pDomComplete, long pLoadEventStart, long pLoadEventEnd, int pRedirectCount, int pNavigationType, int pScriptResourceCount, long pScriptResourceDownloadStart, long pScriptResourceDownloadEnd, int pThemeResourceCount, long pThemeResourceDownloadStart, long pThemeResourceDownloadEnd, int pImageResourceCount, long pImageResourceDownloadStart, long pImageResourceDownloadEnd)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("HostName", pHostName);
		dictionary.Add("PathName", pPathName);
		dictionary.Add("NavigationStart", pNavigationStart);
		dictionary.Add("UnloadEventStart", pUnloadEventStart);
		dictionary.Add("UnloadEventEnd", pUnloadEventEnd);
		dictionary.Add("RedirectStart", pRedirectStart);
		dictionary.Add("RedirectEnd", pRedirectEnd);
		dictionary.Add("FetchStart", pFetchStart);
		dictionary.Add("DomainLookupStart", pDomainLookupStart);
		dictionary.Add("DomainLookupEnd", pDomainLookupEnd);
		dictionary.Add("ConnectStart", pConnectStart);
		dictionary.Add("ConnectEnd", pConnectEnd);
		dictionary.Add("RequestStart", pRequestStart);
		dictionary.Add("ResponseStart", pResponseStart);
		dictionary.Add("ResponseEnd", pResponseEnd);
		dictionary.Add("DomLoading", pDomLoading);
		dictionary.Add("DomInteractive", pDomInteractive);
		dictionary.Add("DomContentLoadedEventStart", pDomContentLoadedEventStart);
		dictionary.Add("DomContentLoadedEventEnd", pDomContentLoadedEventEnd);
		dictionary.Add("DomComplete", pDomComplete);
		dictionary.Add("LoadEventStart", pLoadEventStart);
		dictionary.Add("LoadEventEnd", pLoadEventEnd);
		dictionary.Add("RedirectCount", pRedirectCount);
		dictionary.Add("NavigationType", pNavigationType);
		dictionary.Add("ScriptResourceCount", pScriptResourceCount);
		dictionary.Add("ScriptResourceDownloadStart", pScriptResourceDownloadStart);
		dictionary.Add("ScriptResourceDownloadEnd", pScriptResourceDownloadEnd);
		dictionary.Add("ThemeResourceCount", pThemeResourceCount);
		dictionary.Add("ThemeResourceDownloadStart", pThemeResourceDownloadStart);
		dictionary.Add("ThemeResourceDownloadEnd", pThemeResourceDownloadEnd);
		dictionary.Add("ImageResourceCount", pImageResourceCount);
		dictionary.Add("ImageResourceDownloadStart", pImageResourceDownloadStart);
		dictionary.Add("ImageResourceDownloadEnd", pImageResourceDownloadEnd);
		SPSimpleUsageEventLog.WriteLog("ProjectWindowPerformanceLog", dictionary);
	}
}
