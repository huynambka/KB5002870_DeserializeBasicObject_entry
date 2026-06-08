using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.REST;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal class QueryResultControl : Control
{
	private const string queryHashesKey = "serverQueryHashes";

	private EventWaitHandle queryWaitHandle = new AutoResetEvent(initialState: false);

	private EventWaitHandle waitTillFinished = new AutoResetEvent(initialState: false);

	private int expectedResults;

	private Queue<string> ResultQueue { get; set; }

	private HttpContext HttpContext { get; set; }

	public QueryResultControl(int expectedResults)
	{
		this.expectedResults = expectedResults;
		ResultQueue = new Queue<string>(this.expectedResults);
	}

	public static IDictionary<string, object> GetServerQueryHashes(params PulseQuery[] queries)
	{
		IDictionary<string, bool> dictionary = new Dictionary<string, bool>();
		foreach (PulseQuery pulseQuery in queries)
		{
			dictionary.Add(pulseQuery.GetQueryHash().ToString(), value: true);
		}
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.Add("serverQueryHashes", dictionary);
		return dictionary2;
	}

	private void EnableFlush()
	{
		queryWaitHandle.Set();
	}

	public override void RenderControl(HtmlTextWriter writer)
	{
		EnableFlush();
	}

	internal void Flush(string flushContent)
	{
		try
		{
			queryWaitHandle.WaitOne();
			ResultQueue.Enqueue(flushContent);
			waitTillFinished.Set();
		}
		finally
		{
			queryWaitHandle.Set();
		}
	}

	internal void Flush(PulseQuery delveQuery, SearchResult searchResult)
	{
		Flush(CreateQueryResultScript(delveQuery, searchResult));
	}

	internal void WaitTillFinished()
	{
		DateTime now = DateTime.Now;
		while (expectedResults > 0 && WaitForCallback(now))
		{
			while (ResultQueue.Count > 0)
			{
				string s = ResultQueue.Dequeue();
				HttpContext.Current.Response.Write(s);
				HttpContext.Current.Response.Flush();
				expectedResults--;
			}
		}
	}

	internal void CancelResult(PulseQuery query)
	{
		Task.Run(delegate
		{
			Flush(CreateQueryCancelScript(query));
		});
	}

	private bool WaitForCallback(DateTime startTime)
	{
		TimeSpan timeout = TimeSpan.FromSeconds(30.0).Subtract(TimeSpan.FromTicks(DateTime.Now.Subtract(startTime).Ticks));
		if (timeout.Ticks < 0)
		{
			return false;
		}
		waitTillFinished.WaitOne(timeout);
		return true;
	}

	internal static string CreateQueryCancelScript(PulseQuery query)
	{
		return string.Format("<script type=\"text/javascript\">\r\n//<![CDATA[ \r\ndelete g_configData['serverQueryData']['{0}']['{1}'];\r\nif(g_configData['serverQueryData']['serverQueryCallbacks'] && g_configData['serverQueryData']['serverQueryCallbacks']['{1}'])\r\n{{\r\n    g_configData['serverQueryData']['serverQueryCallbacks']['{1}']();\r\n}}\r\n//]]>\r\n</script>\r\n", "serverQueryHashes", query.GetQueryHash());
	}

	internal static string CreateQueryResultScript(long queryHash, string resultString)
	{
		return string.Format("<script type=\"text/javascript\">\r\n//<![CDATA[\r\nif(!g_configData['serverQueryData']['serverQueryResults'])\r\n{{\r\n\tg_configData['serverQueryData']['serverQueryResults'] = {{}};\r\n}}\r\n\r\ng_configData['serverQueryData']['serverQueryResults']['{0}'] = {{\"d\":{{\"query\":{1}}}}};\r\n\r\nif(g_configData['serverQueryData']['serverQueryCallbacks'] && g_configData['serverQueryData']['serverQueryCallbacks']['{0}'])\r\n{{\r\n\tg_configData['serverQueryData']['serverQueryCallbacks']['{0}']();\r\n}}\r\n//]]>\r\n</script>\r\n", queryHash, resultString);
	}

	private static string CreateQueryResultScript(PulseQuery delveQuery, SearchResult searchResult)
	{
		string resultString = string.Empty;
		if (searchResult == null)
		{
			ULS.SendTraceTag(6901775u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Query result is empty: {0}", delveQuery.GetType().Name);
		}
		else
		{
			resultString = ToJson(searchResult);
		}
		return CreateQueryResultScript(delveQuery.GetQueryHash(), resultString);
	}

	private static string ToJson(SearchResult searchResult)
	{
		return JsonUtility.SerializeToJson(searchResult);
	}
}
