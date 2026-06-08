using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.PathTranslation;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.Owin;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Middleware;

namespace Microsoft.FileServices;

[ClientServiceProcessingHandler]
internal class FileServiceProcessingHandler : ClientServiceProcessingHandler
{
	private class ExpandOptionCollection : NameValueCollection
	{
		private const char Delimiter = ';';

		public ExpandOptionCollection(string str)
		{
			int length = str.Length;
			for (int i = 0; i < str.Length; i++)
			{
				int num = i;
				int num2 = -1;
				for (; i < length; i++)
				{
					switch (str[i])
					{
					case '=':
						if (num2 < 0)
						{
							num2 = i;
						}
						continue;
					default:
						continue;
					case ';':
						break;
					}
					break;
				}
				string name = null;
				string value;
				if (num2 >= 0)
				{
					name = str.Substring(num, num2 - num);
					value = str.Substring(num2 + 1, i - num2 - 1);
				}
				else
				{
					value = str.Substring(num, i - num);
				}
				base.Add(name, value);
				if (i == length - 1 && str[i] == '&')
				{
					base.Add(null, string.Empty);
				}
			}
		}

		public override string ToString()
		{
			int count = Count;
			if (count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < count; i++)
			{
				string key = GetKey(i);
				key = ((key != null) ? (key + "=") : string.Empty);
				string[] values = GetValues(i);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(';');
				}
				if (values == null || values.Length == 0)
				{
					stringBuilder.Append(key);
					continue;
				}
				for (int j = 0; j < values.Length; j++)
				{
					if (j > 0)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(key);
					stringBuilder.Append(values[j]);
				}
			}
			return stringBuilder.ToString();
		}
	}

	private static readonly Regex UrlEncodedShareIdRegex;

	private static HashSet<string> s_oDataQueryOptions;

	private static readonly EventHandler<ClientServiceEventArgs> s_onRequestExecuted;

	private ClientServiceHost m_serviceHost;

	private string m_urlPathPartition;

	private static readonly Guid Fsv2DisallowResponseEndKillSwitch;

	private static readonly Guid SetCacheControlHeadersKillSwitch;

	static FileServiceProcessingHandler()
	{
		UrlEncodedShareIdRegex = new Regex("^shares/u!(?<encodedUrl>[^/]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
		Fsv2DisallowResponseEndKillSwitch = Guid.Parse("3099e202-22a5-4cbf-b927-1827f85c52e3");
		SetCacheControlHeadersKillSwitch = Guid.Parse("95a2f3bc-a420-4342-8b2d-ba761a4fa27d");
		s_oDataQueryOptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		s_oDataQueryOptions.UnionWith(FileServiceConstants.ODataOptions.All);
		s_oDataQueryOptions.UnionWith(FileServiceConstants.ODataOptions.PrefixedAll);
		s_onRequestExecuted = OnRequestExecuted;
	}

	protected internal override void Initialize(ClientServiceHost serviceHost)
	{
		base.Initialize(serviceHost);
		m_serviceHost = serviceHost;
		m_urlPathPartition = serviceHost.RESTfulRequestPathPartition;
	}

	protected internal override bool TryGetErrorInformation(Exception ex, out ErrorInformation errorInformation)
	{
		if ("v2.0".Equals(m_urlPathPartition, StringComparison.OrdinalIgnoreCase))
		{
			for (Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.TryGetErrorInformationMonitoringData, ex); ex2 != null; ex2 = ex2.InnerException)
			{
				if (ex2 is ClientServiceException ex3)
				{
					errorInformation = ex3.ErrorInformation;
					return true;
				}
			}
		}
		errorInformation = null;
		return false;
	}

	protected internal override bool TryNormalizeRESTfulRequest(RESTfulRequestInfo originalRequest, out RESTfulRequestInfo finalNormalizedRequest)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		finalNormalizedRequest = null;
		try
		{
			if (!"v2.0".Equals(m_urlPathPartition, StringComparison.OrdinalIgnoreCase) || originalRequest == null)
			{
				return false;
			}
			if (originalRequest.Headers.ContainsKey("ODATA-VERSION") && originalRequest.Headers["ODATA-VERSION"] != null && originalRequest.Headers["ODATA-VERSION"].Equals("3.0"))
			{
				throw new NotSupportedException("OData v3 is not supported");
			}
			HttpContext current = HttpContext.Current;
			FileServiceHelper.EnqueueForDisposalOnRequestEnd((IDisposable)Selma.Get<ISelmaScope>(), "TryNormalizeRESTfulRequest");
			Selma.Set<IOwinRequest>((IOwinRequest)new OwinRequest(CreateOwinEnvironment(current)));
			if (!FeatureHelper.Instance.IsKilled(Fsv2DisallowResponseEndKillSwitch, "20180521", "Fsv2DisallowResponseEndKillSwitch") && current != null)
			{
				SPUtility.SetDisallowResponseEnd(current, true);
			}
			m_serviceHost.RequestExecuted += s_onRequestExecuted;
			PromoteQueryFromSharesEncodedUrl(originalRequest);
			finalNormalizedRequest = originalRequest;
			bool flag = NormalizeODataOptions(originalRequest.QueryString);
			PathTranslatorState pathTranslatorState = new PathTranslatorState(originalRequest.Method, originalRequest.Headers, originalRequest.Path, originalRequest.QueryString);
			PathTranslator.Translate(pathTranslatorState, PathTranslator.DefaultSteps);
			if (flag || originalRequest.Method != pathTranslatorState.HttpMethod || originalRequest.Path != pathTranslatorState.TranslatedPath)
			{
				finalNormalizedRequest = new RESTfulRequestInfo(pathTranslatorState.HttpMethod, pathTranslatorState.TranslatedPath, pathTranslatorState.QueryString, pathTranslatorState.Headers, originalRequest.Body);
			}
			return true;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.TryNormalizeRestfulRequestMonitoringData, e);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	private static IDictionary<string, object> CreateOwinEnvironment(HttpContext httpContext)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		if (httpContext != null)
		{
			HttpRequest request = httpContext.Request;
			dictionary["owin.RequestMethod"] = request.HttpMethod;
			Dictionary<string, string[]> dictionary2 = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			string[] allKeys = request.Headers.AllKeys;
			foreach (string text in allKeys)
			{
				dictionary2.Add(text, request.Headers.GetValues(text));
			}
			dictionary["owin.RequestHeaders"] = dictionary2;
			Dictionary<string, string[]> dictionary3 = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			string[] allKeys2 = request.QueryString.AllKeys;
			foreach (string text2 in allKeys2)
			{
				dictionary3.Add(text2, request.QueryString.GetValues(text2));
			}
			dictionary["Microsoft.Owin.Query#dictionary"] = dictionary3;
		}
		return dictionary;
	}

	private static void OnRequestExecuted(object sender, ClientServiceEventArgs e)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		if (current.Response != null && current.Response.Cookies != null && current.Response.Cookies.Count > 0)
		{
			try
			{
				ULS.SendTraceTag(18679821u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Removing cookies from response: {0}", new object[1] { string.Join(", ", current.Response.Cookies.AllKeys) });
				current.Response.Cookies.Clear();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18679822u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to remove cookies! {0}", new object[1] { ex });
			}
		}
		if (!FeatureHelper.Instance.IsKilled(SetCacheControlHeadersKillSwitch, "20180222", "SetCacheControlHeadersKillSwitch"))
		{
			CacheControlHelper.SetCacheControlHeaders(new HttpContextWrapper(current));
		}
	}

	private bool NormalizeODataExpandClause(ref string expandClause, out string select)
	{
		select = null;
		int length = expandClause.Length;
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		StringBuilder stringBuilder = null;
		StringBuilder stringBuilder2 = null;
		for (int i = 0; i < length; i++)
		{
			char c = expandClause[i];
			if (num3 > 0)
			{
				switch (c)
				{
				case '(':
					num3++;
					break;
				case ')':
				{
					num3--;
					if (num3 != 0)
					{
						break;
					}
					string text = expandClause.Substring(num2 + 1, num - num2 - 1);
					ExpandOptionCollection expandOptionCollection = new ExpandOptionCollection(expandClause.Substring(num + 1, i - num - 1));
					bool flag = NormalizeODataOptions(expandOptionCollection, validOptionsCheckedByExpandLogic: true);
					bool flag2 = false;
					if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.DetectActivitiesExpandForFileAnalytics, "5/13/2017", "Activities Check for File analytics") && expandClause.Substring(0, num).Equals("activities", StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
					}
					string text2 = null;
					string[] allKeys = expandOptionCollection.AllKeys;
					foreach (string text3 in allKeys)
					{
						if (text3 == "$expand")
						{
							flag = true;
							text2 = expandOptionCollection[text3];
							continue;
						}
						if (text3 == "$select")
						{
							flag = true;
							string text4 = expandOptionCollection[text3];
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder();
							}
							else
							{
								stringBuilder.Append(",");
							}
							stringBuilder.Append(text + "/").Append(text4.Replace(",", "," + text + "/"));
							continue;
						}
						if (flag2)
						{
							switch (text3)
							{
							case "$top":
							case "$filter":
							case "$skip":
								try
								{
									flag = true;
									string value = expandOptionCollection[text3];
									HttpContext.Current.Request.ServerVariables[text3] = value;
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(23127072u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Error Extracting Activities options", new object[1] { ex.Message });
								}
								continue;
							}
						}
						if (text3 == "$filter")
						{
							flag = true;
							string text5 = expandOptionCollection[text3];
							if (!string.IsNullOrEmpty(text5) && text5.IndexOf("folder ne null", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								HttpContext.Current.Request.ServerVariables["Filter"] = "folder ne null";
								continue;
							}
							string message = "Can only provide expand, select and filter=folder ne null for expand options";
							throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
						}
						string message2 = "Can only provide expand and select for expand options";
						throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
					}
					if (flag)
					{
						if (stringBuilder2 == null)
						{
							stringBuilder2 = new StringBuilder(expandClause.Substring(0, num));
						}
						if (text2 != null)
						{
							stringBuilder2.Append("," + text + "/").Append(text2.Replace(",", "," + text + "/"));
						}
					}
					break;
				}
				}
			}
			else
			{
				switch (c)
				{
				case ',':
					num2 = i;
					break;
				case '(':
					num = i;
					num3 = 1;
					continue;
				}
				stringBuilder2?.Append(c);
			}
		}
		if (stringBuilder != null)
		{
			select = stringBuilder.ToString();
		}
		if (stringBuilder2 != null)
		{
			expandClause = stringBuilder2.ToString();
			return true;
		}
		return false;
	}

	private static void PromoteQueryFromSharesEncodedUrl(RESTfulRequestInfo request)
	{
		if (request.Path == null)
		{
			return;
		}
		Match match = UrlEncodedShareIdRegex.Match(request.Path);
		if (match != null && match.Success)
		{
			string value = match.Groups["encodedUrl"].Value;
			try
			{
				string uriString = SPHttpUtility.Base64UrlDecode(value);
				Uri uri = new Uri(uriString);
				NameValueCollection c = HttpUtility.ParseQueryString(uri.Query);
				request.QueryString.Add(c);
			}
			catch (Exception)
			{
			}
		}
	}

	private bool NormalizeODataOptions(NameValueCollection options, bool validOptionsCheckedByExpandLogic = false)
	{
		bool result = false;
		StringBuilder stringBuilder = null;
		foreach (string item in options.AllKeys.Where(s_oDataQueryOptions.Contains))
		{
			bool flag = false;
			string text = item;
			if (item[0] != '$')
			{
				flag = true;
				text = '$' + item;
			}
			string expandClause = options[item];
			if (!validOptionsCheckedByExpandLogic && !FileServiceConstants.ODataOptions.PrefixedAllowed.Contains(text))
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, text + " is not supported on this API. Only URLs returned by the API can be used to page.");
			}
			if (text.Equals("$expand", StringComparison.OrdinalIgnoreCase))
			{
				string select = null;
				flag |= NormalizeODataExpandClause(ref expandClause, out select);
				if (select != null)
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(select);
					}
					else
					{
						stringBuilder.Append(",").Append(select);
					}
				}
			}
			if (flag)
			{
				result = true;
				options.Remove(item);
				options.Add(text, expandClause);
			}
		}
		if (stringBuilder != null)
		{
			string text2 = options["$select"];
			if (text2 != null)
			{
				stringBuilder.Append(",").Append(text2);
			}
			else
			{
				stringBuilder.Append(",*");
			}
			options.Remove("$select");
			options.Add("$select", stringBuilder.ToString());
		}
		if (options["$select"] != null)
		{
			bool flag2 = false;
			if (options["$select"].Contains("@"))
			{
				options["$select"] = options["$select"].Replace("@", "");
				result = (flag2 = true);
			}
			else if (options["$select"].Contains("%40"))
			{
				options["$select"] = options["$select"].Replace("%40", "");
				result = (flag2 = true);
			}
			if (flag2)
			{
				options["$select"] = options["$select"].Replace("microsoft.graph.downloadUrl", "content.downloadUrl");
			}
		}
		return result;
	}
}
