using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000092 RID: 146
	internal class ProjectWindowPerformanceLog : SPSimpleUsageEvent
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x0007E110 File Offset: 0x0007C310
		public ProjectWindowPerformanceLog(string pUserAgent, string pHostName, string pPathName, long pNavigationStart, long pUnloadEventStart, long pUnloadEventEnd, long pRedirectStart, long pRedirectEnd, long pFetchStart, long pDomainLookupStart, long pDomainLookupEnd, long pConnectStart, long pConnectEnd, long pRequestStart, long pResponseStart, long pResponseEnd, long pDomLoading, long pDomInteractive, long pDomContentLoadedEventStart, long pDomContentLoadedEventEnd, long pDomComplete, long pLoadEventStart, long pLoadEventEnd, int pRedirectCount, int pNavigationType, int pScriptResourceCount, long pScriptResourceDownloadStart, long pScriptResourceDownloadEnd, int pThemeResourceCount, long pThemeResourceDownloadStart, long pThemeResourceDownloadEnd, int pImageResourceCount, long pImageResourceDownloadStart, long pImageResourceDownloadEnd)
		{
			this.UserAgent = pUserAgent;
			this.HostName = pHostName;
			this.PathName = pPathName;
			this.NavigationStart = pNavigationStart;
			this.UnloadEventStart = pUnloadEventStart;
			this.UnloadEventEnd = pUnloadEventEnd;
			this.RedirectStart = pRedirectStart;
			this.RedirectEnd = pRedirectEnd;
			this.FetchStart = pFetchStart;
			this.DomainLookupStart = pDomainLookupStart;
			this.DomainLookupEnd = pDomainLookupEnd;
			this.ConnectStart = pConnectStart;
			this.ConnectEnd = pConnectEnd;
			this.RequestStart = pRequestStart;
			this.ResponseStart = pResponseStart;
			this.ResponseEnd = pResponseEnd;
			this.DomLoading = pDomLoading;
			this.DomInteractive = pDomInteractive;
			this.DomContentLoadedEventStart = pDomContentLoadedEventStart;
			this.DomContentLoadedEventEnd = pDomContentLoadedEventEnd;
			this.DomComplete = pDomComplete;
			this.LoadEventStart = pLoadEventStart;
			this.LoadEventEnd = pLoadEventEnd;
			this.RedirectCount = pRedirectCount;
			this.NavigationType = pNavigationType;
			this.ScriptResourceCount = pScriptResourceCount;
			this.ScriptResourceDownloadStart = pScriptResourceDownloadStart;
			this.ScriptResourceDownloadEnd = pScriptResourceDownloadEnd;
			this.ThemeResourceCount = pThemeResourceCount;
			this.ThemeResourceDownloadStart = pThemeResourceDownloadStart;
			this.ThemeResourceDownloadEnd = pThemeResourceDownloadEnd;
			this.ImageResourceCount = pImageResourceCount;
			this.ImageResourceDownloadStart = pImageResourceDownloadStart;
			this.ImageResourceDownloadEnd = pImageResourceDownloadEnd;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0007E230 File Offset: 0x0007C430
		internal ProjectWindowPerformanceLog()
		{
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0007E238 File Offset: 0x0007C438
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "UserAgent", this.UserAgent },
					{ "HostName", this.HostName },
					{ "PathName", this.PathName },
					{ "NavigationStart", this.NavigationStart },
					{ "UnloadEventStart", this.UnloadEventStart },
					{ "UnloadEventEnd", this.UnloadEventEnd },
					{ "RedirectStart", this.RedirectStart },
					{ "RedirectEnd", this.RedirectEnd },
					{ "FetchStart", this.FetchStart },
					{ "DomainLookupStart", this.DomainLookupStart },
					{ "DomainLookupEnd", this.DomainLookupEnd },
					{ "ConnectStart", this.ConnectStart },
					{ "ConnectEnd", this.ConnectEnd },
					{ "RequestStart", this.RequestStart },
					{ "ResponseStart", this.ResponseStart },
					{ "ResponseEnd", this.ResponseEnd },
					{ "DomLoading", this.DomLoading },
					{ "DomInteractive", this.DomInteractive },
					{ "DomContentLoadedEventStart", this.DomContentLoadedEventStart },
					{ "DomContentLoadedEventEnd", this.DomContentLoadedEventEnd },
					{ "DomComplete", this.DomComplete },
					{ "LoadEventStart", this.LoadEventStart },
					{ "LoadEventEnd", this.LoadEventEnd },
					{ "RedirectCount", this.RedirectCount },
					{ "NavigationType", this.NavigationType },
					{ "ScriptResourceCount", this.ScriptResourceCount },
					{ "ScriptResourceDownloadStart", this.ScriptResourceDownloadStart },
					{ "ScriptResourceDownloadEnd", this.ScriptResourceDownloadEnd },
					{ "ThemeResourceCount", this.ThemeResourceCount },
					{ "ThemeResourceDownloadStart", this.ThemeResourceDownloadStart },
					{ "ThemeResourceDownloadEnd", this.ThemeResourceDownloadEnd },
					{ "ImageResourceCount", this.ImageResourceCount },
					{ "ImageResourceDownloadStart", this.ImageResourceDownloadStart },
					{ "ImageResourceDownloadEnd", this.ImageResourceDownloadEnd }
				};
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0007E529 File Offset: 0x0007C729
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectWindowPerformanceLog", this.PropertyDictionary);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0007E53C File Offset: 0x0007C73C
		public static void WriteLog(string pUserAgent, string pHostName, string pPathName, long pNavigationStart, long pUnloadEventStart, long pUnloadEventEnd, long pRedirectStart, long pRedirectEnd, long pFetchStart, long pDomainLookupStart, long pDomainLookupEnd, long pConnectStart, long pConnectEnd, long pRequestStart, long pResponseStart, long pResponseEnd, long pDomLoading, long pDomInteractive, long pDomContentLoadedEventStart, long pDomContentLoadedEventEnd, long pDomComplete, long pLoadEventStart, long pLoadEventEnd, int pRedirectCount, int pNavigationType, int pScriptResourceCount, long pScriptResourceDownloadStart, long pScriptResourceDownloadEnd, int pThemeResourceCount, long pThemeResourceDownloadStart, long pThemeResourceDownloadEnd, int pImageResourceCount, long pImageResourceDownloadStart, long pImageResourceDownloadEnd)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectWindowPerformanceLog", new Dictionary<string, object>
			{
				{ "UserAgent", pUserAgent },
				{ "HostName", pHostName },
				{ "PathName", pPathName },
				{ "NavigationStart", pNavigationStart },
				{ "UnloadEventStart", pUnloadEventStart },
				{ "UnloadEventEnd", pUnloadEventEnd },
				{ "RedirectStart", pRedirectStart },
				{ "RedirectEnd", pRedirectEnd },
				{ "FetchStart", pFetchStart },
				{ "DomainLookupStart", pDomainLookupStart },
				{ "DomainLookupEnd", pDomainLookupEnd },
				{ "ConnectStart", pConnectStart },
				{ "ConnectEnd", pConnectEnd },
				{ "RequestStart", pRequestStart },
				{ "ResponseStart", pResponseStart },
				{ "ResponseEnd", pResponseEnd },
				{ "DomLoading", pDomLoading },
				{ "DomInteractive", pDomInteractive },
				{ "DomContentLoadedEventStart", pDomContentLoadedEventStart },
				{ "DomContentLoadedEventEnd", pDomContentLoadedEventEnd },
				{ "DomComplete", pDomComplete },
				{ "LoadEventStart", pLoadEventStart },
				{ "LoadEventEnd", pLoadEventEnd },
				{ "RedirectCount", pRedirectCount },
				{ "NavigationType", pNavigationType },
				{ "ScriptResourceCount", pScriptResourceCount },
				{ "ScriptResourceDownloadStart", pScriptResourceDownloadStart },
				{ "ScriptResourceDownloadEnd", pScriptResourceDownloadEnd },
				{ "ThemeResourceCount", pThemeResourceCount },
				{ "ThemeResourceDownloadStart", pThemeResourceDownloadStart },
				{ "ThemeResourceDownloadEnd", pThemeResourceDownloadEnd },
				{ "ImageResourceCount", pImageResourceCount },
				{ "ImageResourceDownloadStart", pImageResourceDownloadStart },
				{ "ImageResourceDownloadEnd", pImageResourceDownloadEnd }
			});
		}

		// Token: 0x040003A1 RID: 929
		internal string UserAgent;

		// Token: 0x040003A2 RID: 930
		internal string HostName;

		// Token: 0x040003A3 RID: 931
		internal string PathName;

		// Token: 0x040003A4 RID: 932
		internal long NavigationStart;

		// Token: 0x040003A5 RID: 933
		internal long UnloadEventStart;

		// Token: 0x040003A6 RID: 934
		internal long UnloadEventEnd;

		// Token: 0x040003A7 RID: 935
		internal long RedirectStart;

		// Token: 0x040003A8 RID: 936
		internal long RedirectEnd;

		// Token: 0x040003A9 RID: 937
		internal long FetchStart;

		// Token: 0x040003AA RID: 938
		internal long DomainLookupStart;

		// Token: 0x040003AB RID: 939
		internal long DomainLookupEnd;

		// Token: 0x040003AC RID: 940
		internal long ConnectStart;

		// Token: 0x040003AD RID: 941
		internal long ConnectEnd;

		// Token: 0x040003AE RID: 942
		internal long RequestStart;

		// Token: 0x040003AF RID: 943
		internal long ResponseStart;

		// Token: 0x040003B0 RID: 944
		internal long ResponseEnd;

		// Token: 0x040003B1 RID: 945
		internal long DomLoading;

		// Token: 0x040003B2 RID: 946
		internal long DomInteractive;

		// Token: 0x040003B3 RID: 947
		internal long DomContentLoadedEventStart;

		// Token: 0x040003B4 RID: 948
		internal long DomContentLoadedEventEnd;

		// Token: 0x040003B5 RID: 949
		internal long DomComplete;

		// Token: 0x040003B6 RID: 950
		internal long LoadEventStart;

		// Token: 0x040003B7 RID: 951
		internal long LoadEventEnd;

		// Token: 0x040003B8 RID: 952
		internal int RedirectCount;

		// Token: 0x040003B9 RID: 953
		internal int NavigationType;

		// Token: 0x040003BA RID: 954
		internal int ScriptResourceCount;

		// Token: 0x040003BB RID: 955
		internal long ScriptResourceDownloadStart;

		// Token: 0x040003BC RID: 956
		internal long ScriptResourceDownloadEnd;

		// Token: 0x040003BD RID: 957
		internal int ThemeResourceCount;

		// Token: 0x040003BE RID: 958
		internal long ThemeResourceDownloadStart;

		// Token: 0x040003BF RID: 959
		internal long ThemeResourceDownloadEnd;

		// Token: 0x040003C0 RID: 960
		internal int ImageResourceCount;

		// Token: 0x040003C1 RID: 961
		internal long ImageResourceDownloadStart;

		// Token: 0x040003C2 RID: 962
		internal long ImageResourceDownloadEnd;
	}
}
