using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal sealed class FilePickerDataSource
{
	private readonly IHttpClient httpClient;

	private readonly string sharePointServerUrl;

	public FilePickerDataSource(IDelveApiContext delveApiContext)
	{
		httpClient = delveApiContext.DataAccessFactory.CreateSharePointHttpClient();
		sharePointServerUrl = delveApiContext.SharePointServerUrl.AbsoluteUri;
	}

	public async Task<IList<DocumentMru>> GetSharePointMruData(string oneDrivepath)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string url = ConstructSharePointMruUrl(oneDrivepath);
			HttpRequestExecutor<object> sharePointRequestExecutor = GetSharePointRequestExecutor<object>("GetSharePointMruData");
			JObject val = (JObject)(await sharePointRequestExecutor.PerformGetRequestAsync(new Uri(url)).ConfigureAwait(continueOnCapturedContext: false));
			JObject content = val;
			string str = ((object)((JToken)content).SelectToken("d.results")).ToString();
			return JsonConvert.DeserializeObject<List<DocumentMru>>(str);
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException || ex is HttpResponseException)
			{
				throw;
			}
			ULS.SendTraceTag(9304013u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to get SharePoint MRU documents. Exception: {0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to get SharePoint mru documents.");
		}
	}

	public async Task<string> GetListDefaultViewId(string oneDrivepath, string listUrl)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string url = ConstructWebDefaultViewIdUrl(oneDrivepath, listUrl);
			HttpRequestExecutor<object> sharePointRequestExecutor = GetSharePointRequestExecutor<object>("GetListDefaultViewId");
			JObject val = (JObject)(await sharePointRequestExecutor.PerformPostRequestAsync(new Uri(url), new StringContent(string.Empty)).ConfigureAwait(continueOnCapturedContext: false));
			JObject content = val;
			return ((object)((JToken)content).SelectToken("d.Id")).ToString();
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException || ex is HttpResponseException)
			{
				throw;
			}
			ULS.SendTraceTag(9304014u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to get SharePoint list default view ID. Exception: {0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to get SharePoint list default view ID.");
		}
	}

	public async Task<IList<ListDataItem>> GetListDataStream(string oneDrivepath, string listUrl, string viewId, string folderUrl = null)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string url = ConstructListDataStreamUrl(oneDrivepath, listUrl, viewId, folderUrl);
			string additionalPostData = "{'parameters': {'__metadata': { 'type': 'SP.RenderListDataParameters' }, 'ViewXml': '<View><Query><OrderBy><FieldRef Name=\"FileLeafRef\" Ascending=\"true\"></FieldRef></OrderBy></Query><RowLimit Paged=\"TRUE\">50</RowLimit></View>', 'RenderOptions' : '7'}}";
			HttpRequestExecutor<object> sharePointRequestExecutor = GetSharePointRequestExecutor<object>("GetListDataStream");
			JObject val = (JObject)(await sharePointRequestExecutor.PerformPostRequestAsync(new Uri(url), new StringContent(additionalPostData)).ConfigureAwait(continueOnCapturedContext: false));
			JObject content = val;
			return ParseOneDriveDocuments(content);
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException || ex is HttpResponseException)
			{
				throw;
			}
			ULS.SendTraceTag(9304015u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to get SharePoint list data stream. Exception: {0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to get SharePoint list data stream.");
		}
	}

	public async Task<IList<ListDataItem>> GetListDataStreamWithNextHref(string oneDrivepath, string listUrl, string nextHref)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			string url = ConstructListDataStreamUrlWithNextHref(oneDrivepath, listUrl, nextHref);
			HttpRequestExecutor<object> sharePointRequestExecutor = GetSharePointRequestExecutor<object>("GetListDataStreamWithNextHref");
			JObject val = (JObject)(await sharePointRequestExecutor.PerformPostRequestAsync(new Uri(url), new StringContent(string.Empty)).ConfigureAwait(continueOnCapturedContext: false));
			JObject content = val;
			return ParseOneDriveDocuments(content);
		}
		catch (Exception ex)
		{
			if (ex is MiddleTierException || ex is HttpResponseException)
			{
				throw;
			}
			ULS.SendTraceTag(9304016u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to get SharePoint list data stream with next href. Exception: {0}", ex);
			throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.InternalApiError, "Failed to get SharePoint list data stream with next href.");
		}
	}

	private string ConstructSharePointMruUrl(string oneDrivepath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(sharePointServerUrl);
		stringBuilder.Append(oneDrivepath);
		stringBuilder.Append("_api/me/getrecentdocs");
		return stringBuilder.ToString();
	}

	private string ConstructWebDefaultViewIdUrl(string oneDrivepath, string listUrl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(sharePointServerUrl);
		stringBuilder.Append(oneDrivepath);
		stringBuilder.Append("_api/web/GetList('");
		stringBuilder.Append(WebUtility.UrlEncode(listUrl));
		stringBuilder.Append("')/DefaultView/Id");
		return stringBuilder.ToString();
	}

	private string ConstructListDataStreamUrl(string oneDrivepath, string listUrl, string viewId, string folderUrl = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(sharePointServerUrl);
		stringBuilder.Append(oneDrivepath);
		stringBuilder.Append("_api/web/GetList('");
		stringBuilder.Append(WebUtility.UrlEncode(listUrl));
		stringBuilder.Append("')/RenderListDataAsStream?View=");
		stringBuilder.Append(WebUtility.UrlEncode(viewId));
		if (!string.IsNullOrEmpty(folderUrl))
		{
			stringBuilder.Append("&RootFolder=");
			stringBuilder.Append(WebUtility.UrlEncode(folderUrl));
		}
		return stringBuilder.ToString();
	}

	private string ConstructListDataStreamUrlWithNextHref(string oneDrivepath, string listUrl, string nextHref)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(sharePointServerUrl);
		stringBuilder.Append(oneDrivepath);
		stringBuilder.Append("_api/web/GetList('");
		stringBuilder.Append(WebUtility.UrlEncode(listUrl));
		stringBuilder.Append("')/RenderListDataAsStream");
		stringBuilder.Append(nextHref);
		return stringBuilder.ToString();
	}

	private string ConstructIndexedDocumentsUrl(string queryText, string selectProperties, string top)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(sharePointServerUrl);
		stringBuilder.Append("_api/search/query?QueryText=");
		stringBuilder.Append(queryText);
		stringBuilder.Append("&SelectProperties=");
		stringBuilder.Append(selectProperties);
		stringBuilder.Append("&RowLimit=");
		stringBuilder.Append(top);
		return stringBuilder.ToString();
	}

	private HttpRequestExecutor<T> GetSharePointRequestExecutor<T>(string methodName)
	{
		DelveApiErrorContext errorContext = new DelveApiErrorContext(methodName, DelveApiErrorCode.GetFilePickerDataFailed);
		return new HttpRequestExecutor<T>(httpClient, errorContext);
	}

	private List<ListDataItem> ParseOneDriveDocuments(JObject responseValue)
	{
		string httpRoot = ((((JToken)responseValue).SelectToken("HttpRoot") == null) ? string.Empty : ((object)((JToken)responseValue).SelectToken("HttpRoot")).ToString());
		string text = null;
		if (((JToken)responseValue).SelectToken("ListData.Row") != null)
		{
			text = ((object)((JToken)responseValue).SelectToken("ListData.Row")).ToString();
		}
		else if (((JToken)responseValue).SelectToken("Row") != null)
		{
			text = ((object)((JToken)responseValue).SelectToken("Row")).ToString();
		}
		string nextHref = string.Empty;
		if (((JToken)responseValue).SelectToken("ListData.NextHref") != null)
		{
			nextHref = ((object)((JToken)responseValue).SelectToken("ListData.NextHref")).ToString();
		}
		else if (((JToken)responseValue).SelectToken("NextHref") != null)
		{
			nextHref = ((object)((JToken)responseValue).SelectToken("NextHref")).ToString();
		}
		List<ListDataItem> list = new List<ListDataItem>();
		if (!string.IsNullOrWhiteSpace(text))
		{
			list = JsonConvert.DeserializeObject<List<ListDataItem>>(text);
			foreach (ListDataItem item in list)
			{
				item.HttpRoot = httpRoot;
				item.NextHref = nextHref;
			}
		}
		return list;
	}
}
