using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

internal class DelveApiExecutorReliabilityMonitor : SPReliabilityMonitor, IDisposable
{
	private readonly Stopwatch stopWatch;

	private readonly string callerName;

	private readonly int apiVersion;

	private readonly IDelveApiContext apiContext;

	private KeyValuePair<string, string>[] logParameters;

	private bool isDisposed;

	public bool HadSuccess { get; private set; }

	public DelveApiExecutorReliabilityMonitor(IDelveApiContext apiContext, int version, uint startTag, uint successTag, uint unexpectedFailureTag, [CallerMemberName] string memberName = "")
		: base(ToSpReliabilityMonitorScenarioName(memberName), startTag, successTag, unexpectedFailureTag, (SPLogType)0)
	{
		this.apiContext = apiContext;
		apiVersion = version;
		stopWatch = Stopwatch.StartNew();
		callerName = TrimCallerName(memberName);
	}

	public void SetParameters(params KeyValuePair<string, string>[] parameters)
	{
		logParameters = parameters;
	}

	public new void Success(Dictionary<string, object> properties = null)
	{
		HadSuccess = true;
		base.Success(properties);
	}

	void IDisposable.Dispose()
	{
		if (!isDisposed)
		{
			isDisposed = true;
			CreateUsageLogData();
			Dispose();
		}
	}

	private static string TrimCallerName(string callerName)
	{
		if (callerName.EndsWith("Async"))
		{
			return callerName.Substring(0, callerName.Length - "Async".Length);
		}
		return callerName;
	}

	private static string ToSpReliabilityMonitorScenarioName(string memberName)
	{
		return $"DelveApi-Request-{TrimCallerName(memberName)}";
	}

	private void CreateUsageLogData()
	{
		try
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("apiversion", apiVersion.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("milliseconds", stopWatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("success", HadSuccess.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("version", apiContext.ClientVersion);
			dictionary.Add("platform", apiContext.ClientPlatform.ToString());
			Dictionary<string, string> dictionary2 = dictionary;
			string value = apiContext.RequestContext.Request.QueryString["ctx"];
			if (!string.IsNullOrEmpty(value))
			{
				dictionary2["ctx"] = value;
			}
			string delveClientType = apiContext.RequestContext.GetDelveClientType();
			if (!string.IsNullOrEmpty(delveClientType))
			{
				dictionary2["clienttype"] = delveClientType;
			}
			string value2 = apiContext.RequestHttpHeaders.Get("X-Delve-SessionId");
			if (!string.IsNullOrEmpty(value2))
			{
				dictionary2["sessionid"] = value2;
			}
			try
			{
				dictionary2["sitesubscriptionid"] = apiContext.SiteSubscriptionId.ToString("D", CultureInfo.InvariantCulture);
			}
			catch (MiddleTierInternalServerErrorException)
			{
			}
			if (logParameters != null)
			{
				KeyValuePair<string, string>[] array = logParameters;
				for (int i = 0; i < array.Length; i++)
				{
					KeyValuePair<string, string> keyValuePair = array[i];
					dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			string text = JsonConvert.SerializeObject((object)dictionary2);
			string output = string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { callerName, text });
			ULS.SendTraceTag(9304146u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, output);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(9304147u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "CreateusageLogData for {0} failed with exception {1}", callerName, ex2);
		}
	}
}
