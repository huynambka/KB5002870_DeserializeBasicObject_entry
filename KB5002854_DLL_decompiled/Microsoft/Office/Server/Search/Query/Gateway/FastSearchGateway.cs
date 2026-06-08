using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Query;
using Microsoft.SharePoint.Search.Extended.Query.Http;
using Microsoft.SharePoint.Search.Extended.Query.Query;
using Microsoft.SharePoint.Search.Extended.Query.Result;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class FastSearchGateway : AbstractSearchGateway
{
	private const string COLLAPSE_PREFIX = "batv";

	private const string SPELL_SUGGEST = "suggest";

	private const string SPELL_ON = "on";

	private const string SPELL_OFF = "off";

	private const string SIMILAR_TYPE_FIND = "find";

	private const string SIMILAR_TYPE_REFINE = "refine";

	private const string SIMILAR_TYPE_EXCLUDE = "exclude";

	private const string DEFAULT_COLLAPSE_FIELD = "documentsignature";

	private const string MAXSUMMARYLENGTH = "qtf_teaser:dynlength";

	private const string FULLTEXTINDEX = "defidx";

	private const string LOCALE_PARAMETER = "qtf_parsekw:locale";

	private const string TIMEZONE_PARAMETER = "qtf_parsekw:timezone";

	private ChannelFactory<IProxyRemoteChannel> _ChannelFactory;

	private object _ChannelFactoryLock = new object();

	private string _EndpointConfigurationName;

	private static string QRSERVERPROXY_SERVICE_POSTFIX_CLAIMS = "qrsproxyClaims";

	private TimeSpan QRSERVER_EXCLUSION_TIMEOUT = new TimeSpan(0, 0, 5, 0);

	private static Regex oscQueryRegexp = new Regex("^(path=\"[^\"]+\"([\\s]*OR[\\s]*)?)+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private RoundRobinList<string> roundRobinList;

	internal FastSearchGateway(NameValueCollection searchConfig, Hashtable mappings)
		: base(searchConfig, mappings)
	{
		InitRoundRobinList();
		ULS.SendTraceTag(1731421818u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FastSearchGateway::FastSearchGateway--Creating a new FASTSearchGateway for Query Service Location(s) {0}.", searchConfig["Com.FastSearch.Esp.Search.Wcf.Hosts"]);
	}

	internal override SearchResult ExecuteSearch(SearchRequest request, string queryString)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (IsSocialSecurityTrimmingQuery(queryString))
		{
			queryString = BuildSocialTrimmingFQLQuery(queryString);
			request.EnableFQL = true;
			ULS.SendTraceTag(1735144045u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Security Trimming query detected! Query rewritten to FQL:<PII queryString>");
		}
		IQuery query = (IQuery)new Query(queryString);
		bool excludeBodyProperty = true;
		AddSearchParameters(query, request, ref excludeBodyProperty);
		AddSecurityParameters(query, request);
		AddRefinementParameters(query, request);
		AddRefinementFilters(query, request.RefinementFilters);
		IQueryResult queryResult = GetQueryResult(query);
		FastResultExtractor fastResultExtractor = new FastResultExtractor(mappings);
		return fastResultExtractor.ExtractResults(queryResult, request, excludeBodyProperty);
	}

	internal static string BuildSocialTrimmingFQLQuery(string query)
	{
		if (string.IsNullOrEmpty(query))
		{
			return query;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("filter(meta.contentid:any(");
		string[] array = query.Split('"');
		for (int i = 1; i < array.Length; i += 2)
		{
			stringBuilder.Append("string(\"" + array[i] + "\",mode=\"phrase\"),");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		stringBuilder.Append("))");
		return stringBuilder.ToString();
	}

	internal static bool IsSocialSecurityTrimmingQuery(string queryString)
	{
		if (queryString != null && queryString.StartsWith("path=\"", StringComparison.OrdinalIgnoreCase))
		{
			return oscQueryRegexp.IsMatch(queryString);
		}
		return false;
	}

	public override void Dispose()
	{
		if (_ChannelFactory != null)
		{
			((IDisposable)_ChannelFactory).Dispose();
			_ChannelFactory = null;
		}
	}

	private void InitRoundRobinList()
	{
		roundRobinList = new RoundRobinList<string>(QRSERVER_EXCLUSION_TIMEOUT);
		string text = searchConfig["Com.FastSearch.Esp.Search.Wcf.Hosts"];
		if (!string.IsNullOrEmpty(text))
		{
			int num = 0;
			string[] array = text.Split(';');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				string text3 = text2.Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					roundRobinList.Add(text3);
					num++;
				}
				else
				{
					ULS.SendTraceTag(1684814188u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::InitRoundRobinList--QRServerLocation entry is empty! QRServerLocation config string: " + text);
				}
			}
			if (num <= 0)
			{
				ULS.SendTraceTag(1701917293u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::InitRoundRobinList--No FAST Search query location configured! QRServerLocations: " + text);
				throw new SearchServiceNotFoundException("No FAST Search Server Location configured! QRServerLocations: " + text);
			}
			return;
		}
		ULS.SendTraceTag(1701917294u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::InitRoundRobinList--No FAST Search query location configured!");
		throw new SearchServiceNotFoundException("No FAST Search query location configured");
	}

	private IQueryResult GetQueryResult(IQuery query)
	{
		//IL_00e0: Expected O, but got Unknown
		//IL_0125: Expected O, but got Unknown
		//IL_016a: Expected O, but got Unknown
		//IL_01aa: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		Exception ex = null;
		IQueryResult val = null;
		if (roundRobinList.AllExcluded)
		{
			roundRobinList.RevokeExclusion();
		}
		do
		{
			CreateProxy val2 = null;
			string qrserverLoc = roundRobinList.Next();
			if (qrserverLoc == null)
			{
				if (ex != null)
				{
					throw ex;
				}
				throw new FASTSearchQueryException("All QR Servers are excluded due to being unresponsive.");
			}
			try
			{
				if (val2 == null)
				{
					val2 = (CreateProxy)(() => GetChannel(qrserverLoc));
				}
				IFastSearchEngine val3 = SearchEngineFactory.CreateSearchEngine(val2);
				try
				{
					DateTime now = DateTime.Now;
					val = val3.Search(query);
					TimeSpan timeSpan = DateTime.Now.Subtract(now);
					ULS.SendTraceTag(1684814189u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FastSearchGateway::GetQueryResult--Elapsed time: {0} FAST backend: {1}", timeSpan.TotalMilliseconds, val.TimeUsedAsString);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			catch (UnrecognizedFieldException ex2)
			{
				UnrecognizedFieldException ex3 = ex2;
				ULS.SendTraceTag(1731487852u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FastSearchGateway::GetQueryResult--Unrecognized Field Exception searching on QRServer: {0} -- Exception: {1}", qrserverLoc, ((Exception)(object)ex3).GetType());
				throw new InvalidPropertyException(ex3.Field);
			}
			catch (MalformedQueryException ex4)
			{
				MalformedQueryException ex5 = ex4;
				ULS.SendTraceTag(1731487853u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FastSearchGateway::GetQueryResult--Malformed Query Exception searching on QRServer: {0} -- Exception: {1}", qrserverLoc, ((Exception)(object)ex5).GetType());
				throw new QueryMalformedException(((Exception)(object)ex5).Message);
			}
			catch (WildcardThresholdException ex6)
			{
				WildcardThresholdException ex7 = ex6;
				ULS.SendTraceTag(1731487854u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "FastSearchGateway::GetQueryResult--Wildcard Threshold Exception searching on QRServer: {0} -- Exception: {1}", qrserverLoc, ((Exception)(object)ex7).GetType());
				throw new TooComplexQueryException((Exception)(object)ex7);
			}
			catch (SearchEngineException ex8)
			{
				SearchEngineException ex9 = ex8;
				ULS.SendTraceTag(1731487855u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::GetQueryResult--Search Engine Exception searching on QRServer: {0} -- Putting qrserver on the exclude list for a while. Exception: {1}", qrserverLoc, ((Exception)(object)ex9).GetType());
				ex = new FASTSearchQueryException("Unable to complete query on backend " + ((Exception)(object)ex9).Message);
				roundRobinList.Exclude(qrserverLoc);
			}
			catch (TimeoutException ex10)
			{
				ULS.SendTraceTag(1731487856u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::GetQueryResult--Timeout Exception searching on QRServer: {0} -- Exception: {1}", qrserverLoc, ex10.GetType());
				throw new SearchServiceNotFoundException("Timed out communicating with query service " + qrserverLoc + "; " + ex10.Message);
			}
			catch (ObjectDisposedException ex11)
			{
				ex = new SearchServiceNotFoundException("Unable to complete query," + ex11.Message);
				roundRobinList.Exclude(qrserverLoc);
				ULS.SendTraceTag(1731487857u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::GetQueryResult--Object Disposed Exception searching on QRServer: {0}. Putting qrserver on the exclude list for a while. Exception: {1}", qrserverLoc, ex11.GetType());
				SecureDisposeChannel();
			}
			catch (CommunicationException ex12)
			{
				ex = new SearchServiceNotFoundException("Service fault communicating with query service " + qrserverLoc + "; " + ex12.Message);
				roundRobinList.Exclude(qrserverLoc);
				ULS.SendTraceTag(1731487858u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::GetQueryResult--Communication Exception searching on QRServer: {0}. Putting qrserver on the exclude list for a while. Exception: {1}", qrserverLoc, ex12.GetType());
			}
			catch (Exception ex13)
			{
				ex = new FASTSearchQueryException(ex13.Message);
				roundRobinList.Exclude(qrserverLoc);
				ULS.SendExceptionTag(1684814193u, ULSCat.msoulscat_SEARCH_Query, ex13, "FastSearchGateway::GetQueryResult--General Exception searching on QRServer: {0}. Putting qrserver on the exclude list for a while. Exception: {1}-{2}", qrserverLoc, ex13.GetType(), ex13.StackTrace);
			}
		}
		while (val == null);
		return val;
	}

	private void SecureDisposeChannel()
	{
		try
		{
			lock (_ChannelFactoryLock)
			{
				if (_ChannelFactory != null)
				{
					((IDisposable)_ChannelFactory).Dispose();
					_ChannelFactory = null;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731487859u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::SecureDisposeChannel--Current SearchFactory could not be disposed. Exception: {0}", ex.GetType());
		}
	}

	private static void AddSearchParameters(IQuery query, SearchRequest request, ref bool excludeBodyProperty)
	{
		query.SetParameter(BaseParameter.HITS, request.Hits);
		query.SetParameter(BaseParameter.OFFSET, request.Offset);
		if (request.TrimDuplicates)
		{
			string text = (string.IsNullOrEmpty(request.TrimDuplicatesOnProperty) ? "documentsignature" : request.TrimDuplicatesOnProperty.Trim());
			if (request.TrimDuplicatesIncludeId > 0)
			{
				query.AddRefinement(RefinementUtil.GetRefinement("Duplicates", text, request.TrimDuplicatesIncludeId.ToString(CultureInfo.InvariantCulture)));
			}
			else
			{
				AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.COLLAPSENUM, request.TrimDuplicatesKeepCount.ToString(CultureInfo.InvariantCulture));
				AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.COLLAPSEON, "batv" + text);
			}
		}
		if (request.MaxSummaryLength >= 0)
		{
			query.SetParameter("qtf_teaser:dynlength", request.MaxSummaryLength.ToString(CultureInfo.InvariantCulture));
		}
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.LEMMATIZE, request.EnableStemming.ToString());
		if (request.SortList != null && request.SortList.Count > 0)
		{
			AddSortbyParameter(query, request);
		}
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.NAVIGATION_HITS, request.MaxShallowRefinementHits.ToString(CultureInfo.InvariantCulture));
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SIMILAR_TO, request.SimilarTo);
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SORTSIMILAR, request.SortSimilar.ToString(CultureInfo.InvariantCulture));
		AddSimilarTypeParameter(query, request);
		SetSpellParameter(query, request);
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.FQL_FILTER, request.Filter);
		if (!string.IsNullOrEmpty(request.FullTextIndex))
		{
			query.SetParameter("defidx", request.FullTextIndex);
		}
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.RESUBMITFLAGS, ((int)request.ResubmitFlags).ToString(CultureInfo.InvariantCulture));
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.LANGUAGE, request.Language);
		if (!request.EnableFQL)
		{
			string text2 = null;
			AddSearchParameterIfNotNullOrEmpty(paramvalue: (request.KeywordQueryMode != KeywordQuerySearchMode.KWALL) ? KeywordQuerySearchMode.KWANY.ToString("G").ToLowerInvariant() : KeywordQuerySearchMode.KWALL.ToString("G").ToLowerInvariant(), query: query, param: BaseParameter.SEARCH_TYPE);
		}
		if (!string.IsNullOrEmpty(request.ContextGroupID))
		{
			string paramvalue = "ssgid::" + request.ContextGroupID + "|" + request.UserContext;
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.USER_CONTEXT, paramvalue);
		}
		AddSelectProperties(query, request, out excludeBodyProperty);
		AddLocaleParameter(query, request);
		AddTimeZoneParameter(query, request);
	}

	internal static void AddLocaleParameter(IQuery query, SearchRequest request)
	{
		if (!string.IsNullOrEmpty(request.Locale))
		{
			query.SetParameter("qtf_parsekw:locale", request.Locale);
		}
	}

	internal static void AddTimeZoneParameter(IQuery query, SearchRequest request)
	{
		query.SetParameter("qtf_parsekw:timezone", request.TimeZoneID);
	}

	internal static void AddSelectProperties(IQuery query, SearchRequest request, out bool excludeBodyProperty)
	{
		excludeBodyProperty = true;
		if (request.SelectProperties != null && request.SelectProperties.Count > 0)
		{
			bool flag = false;
			bool flag2 = false;
			StringEnumerator enumerator = request.SelectProperties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (current.ToUpperInvariant().Equals("HITHIGHLIGHTEDSUMMARY"))
					{
						flag = true;
					}
					if (current.ToUpperInvariant().Equals("BODY"))
					{
						flag2 = true;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			if (!flag2 && flag)
			{
				request.SelectProperties.Add("body");
			}
			if (flag2)
			{
				excludeBodyProperty = false;
			}
			query.Fields = SelectPropertiesIterator(request.SelectProperties);
		}
		else
		{
			query.Fields = SelectPropertiesIterator(Configuration.FASTSearchProperties);
			request.SelectProperties = Configuration.FASTSearchProperties;
		}
	}

	private static void SetSpellParameter(IQuery query, SearchRequest request)
	{
		switch (request.Spellcheck)
		{
		case SpellcheckMode.Off:
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SPELL, "off");
			break;
		case SpellcheckMode.On:
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SPELL, "on");
			break;
		case SpellcheckMode.Suggest:
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SPELL, "suggest");
			break;
		case (SpellcheckMode)3:
			break;
		}
	}

	private static void AddSimilarTypeParameter(IQuery query, SearchRequest request)
	{
		switch (request.SimilarType)
		{
		case SimilarType.Find:
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SIMILAR_TYPE, "find");
			break;
		case SimilarType.Refine:
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SIMILAR_TYPE, "refine");
			break;
		case SimilarType.Exclude:
			AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SIMILAR_TYPE, "exclude");
			break;
		case SimilarType.None:
			break;
		}
	}

	private static IEnumerable<string> SelectPropertiesIterator(StringCollection selectProperties)
	{
		StringEnumerator enumerator = selectProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				yield return enumerator.Current;
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static void AddSortbyParameter(IQuery query, SearchRequest request)
	{
		string text = "";
		foreach (Sort sort in request.SortList)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += " ";
			}
			text = ((sort.Direction != SortDirection.Descending) ? ((sort.Direction != SortDirection.FQLFormula) ? (text + string.Format(CultureInfo.InvariantCulture, "+{0}", new object[1] { sort.Property })) : string.Format(CultureInfo.InvariantCulture, "[formula:{0}]", new object[1] { sort.Property })) : (text + string.Format(CultureInfo.InvariantCulture, "-{0}", new object[1] { sort.Property })));
		}
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.SORT_BY, text, doLowercase: false);
	}

	private static void AddSearchParameterIfNotNullOrEmpty(IQuery query, BaseParameter param, string paramvalue, bool doLowercase)
	{
		if (!string.IsNullOrEmpty(paramvalue))
		{
			query.SetParameter(param, doLowercase ? paramvalue.ToLower(CultureInfo.InvariantCulture) : paramvalue);
		}
	}

	private static void AddSearchParameterIfNotNullOrEmpty(IQuery query, BaseParameter param, string paramvalue)
	{
		AddSearchParameterIfNotNullOrEmpty(query, param, paramvalue, doLowercase: false);
	}

	private static void AddSecurityParameters(IQuery query, SearchRequest request)
	{
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.QTF_SECURITY_UID, request.Sid);
	}

	internal static void AddRefinementParameters(IQuery query, SearchRequest request)
	{
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.NAVIGATORS, request.Refiners);
		bool flag = false;
		if (!string.IsNullOrEmpty(request.Refiners))
		{
			flag = true;
		}
		AddSearchParameterIfNotNullOrEmpty(query, BaseParameter.NAVIGATION, flag.ToString());
	}

	private static void AddRefinementFilters(IQuery query, StringCollection refinementFilterList)
	{
		if (refinementFilterList == null)
		{
			return;
		}
		try
		{
			StringEnumerator enumerator = refinementFilterList.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					IRefinement val = RefinementFactory.CreateRefinement(current);
					query.AddRefinement(val);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1702130233u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "FastSearchGateway::AddRefinementFilters--Invalid refinement tokens provided {0}", refinementFilterList);
			throw new FASTSearchQueryException("Invalid refinement token: " + ex.Message);
		}
	}

	private IProxyRemoteChannel GetChannel(string qrserverLocation)
	{
		DateTime now = DateTime.Now;
		Uri uri = new Uri(GetServiceAddress(qrserverLocation));
		EndpointAddress endpointAddress = new EndpointAddress(uri);
		string endpointConfigurationName = GetEndpointConfigurationName(uri);
		if (_ChannelFactory == null || endpointConfigurationName != _EndpointConfigurationName)
		{
			lock (_ChannelFactoryLock)
			{
				if (_ChannelFactory == null || endpointConfigurationName != _EndpointConfigurationName)
				{
					if (_ChannelFactory != null)
					{
						((IDisposable)_ChannelFactory).Dispose();
					}
					_ChannelFactory = CreateChannelFactory<IProxyRemoteChannel>(endpointConfigurationName);
					_EndpointConfigurationName = endpointConfigurationName;
				}
			}
		}
		IProxyRemoteChannel result = SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<IProxyRemoteChannel>(_ChannelFactory, endpointAddress);
		TimeSpan timeSpan = DateTime.Now.Subtract(now);
		ULS.SendTraceTag(1684814195u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FastSearchGateway::GetChannel--Creation time: {0}", timeSpan.TotalMilliseconds);
		return result;
	}

	protected static string GetServiceAddress(string qrserverLocation)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { qrserverLocation, QRSERVERPROXY_SERVICE_POSTFIX_CLAIMS });
	}

	protected static string GetEndpointConfigurationName(Uri address)
	{
		string text = "";
		if (null == address)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeNetTcp)
		{
			return text;
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return text + "https";
		}
		return text + "http";
	}

	private static ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		long num = Environment.TickCount;
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\FASTSearchQueryService");
		System.Configuration.Configuration configuration = ClientConfigurationManager.OpenClientConfiguration(currentGenericSetupPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)configurationChannelFactory, (SPServiceAuthenticationMode)0);
		long num2 = Environment.TickCount;
		ULS.SendTraceTag(1684814196u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "FastSearchGateway::CreateChannelFactory--Creation time: {0}ms", (num2 - num).ToString(CultureInfo.InvariantCulture));
		return configurationChannelFactory;
	}
}
