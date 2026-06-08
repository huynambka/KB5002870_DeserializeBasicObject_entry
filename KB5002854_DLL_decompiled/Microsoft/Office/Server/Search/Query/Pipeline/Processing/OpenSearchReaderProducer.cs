using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Linq;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Pipeline.Connectors;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class OpenSearchReaderProducer : BasicReaderProducer<OpenSearchReaderOperator>
{
	private static string componentName = typeof(OpenSearchReaderProducer).FullName;

	private static readonly int DefaultRowLimit = 40;

	private static readonly int DefaultStartRow = 0;

	private static readonly Regex ParameterRegex = new Regex("\\{(?<Optional>\\??)(?<varName>\\w+(:\\w+)?)\\}");

	private readonly IQueryPipelineService QueryPipelineService;

	private readonly OpenSearchReaderProducerResultHelper ResultHelper;

	private int SearchApplicationIdInputFieldPosition;

	private int ParentCorrelationIdFieldPosition;

	private int CorrelationIdFieldPosition;

	private int SourceIdFieldPosition;

	private int QueryTreeFieldPosition;

	private int RowLimitFieldPosition;

	private int StartRowFieldPosition;

	private int LocaleFieldPosition;

	private int PropertyBagFieldPosition;

	private int ResultOutputIndex;

	private QueryConfiguration QueryConfiguration;

	internal OpenSearchReaderProducer(IQueryPipelineService queryPipelineService)
	{
		QueryPipelineService = queryPipelineService;
		ResultHelper = new OpenSearchReaderProducerResultHelper();
	}

	protected override void Initialize()
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		base.Initialize();
		IRecordTypeDescriptor recordType = ((OperatorBase)(object)((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator).SingleInput.RecordSetType.RecordType;
		SearchApplicationIdInputFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.SearchApplicationIdFieldName);
		ParentCorrelationIdFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.ParentCorrelationIdFieldName);
		CorrelationIdFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.CorrelationIdFieldName);
		SourceIdFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.SourceIdFieldName);
		QueryTreeFieldPosition = recordType.Position(((BasicReaderOperator<OpenSearchReaderOperator>)((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator).QueryTreeFieldName);
		RowLimitFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.RowLimitFieldName);
		StartRowFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.StartRowFieldName);
		LocaleFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.LocaleFieldName);
		PropertyBagFieldPosition = recordType.Position(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.PropertyBagFieldName);
		ResultOutputIndex = ((OperatorBase)(object)((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator).GetOutputPositionForDownstream(((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator.ResultOutputLabel);
		IRecordSetTypeDescriptor recordSetType = ((OperatorBase)(object)((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator).Outputs[ResultOutputIndex].RecordSetType;
		ResultHelper.InitializeForOutput(recordSetType.RecordType);
		((MultiOutputProducer<OpenSearchReaderOperator>)this).SetOutputProperties(ResultOutputIndex, new RecordSetProperties(recordSetType, (IRecord)(object)ResultHelper.Holder));
	}

	public override void ProcessRecord(IRecord record)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		base.ProcessRecord(record);
		try
		{
			_ = DateTime.UtcNow;
			Guid searchApplicationId = ReadGuid(record, SearchApplicationIdInputFieldPosition);
			Guid parentCorrelationId = ReadGuid(record, ParentCorrelationIdFieldPosition);
			Guid correlationId = ReadGuid(record, CorrelationIdFieldPosition);
			Guid sourceId = ReadGuid(record, SourceIdFieldPosition);
			TreeNode queryTree = Read<TreeNode, ITreeNodeField>(record, QueryTreeFieldPosition);
			IField obj = ((IFieldTuple)record)[PropertyBagFieldPosition];
			IBucketField propertyBag = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			int requestedHits = ReadOrDefault<int, IInt32Field>(record, RowLimitFieldPosition, DefaultRowLimit);
			int requestedOffset = ReadOrDefault<int, IInt32Field>(record, StartRowFieldPosition, DefaultStartRow);
			string language = ReadLocale(record, LocaleFieldPosition);
			XDocument results = Process(searchApplicationId, parentCorrelationId, correlationId, sourceId, queryTree, propertyBag, requestedHits, requestedOffset, language);
			ResultHelper.InitializeResults(results, QueryConfiguration, sourceId);
			((MultiOutputProducer<OpenSearchReaderOperator>)this).SetNextRecords(ResultOutputIndex, ResultHelper.EnumerateResults().GetEnumerator());
			if (QueryOutputProducer.MetadataHolder != null)
			{
				((IUpdateableInt64Field)((IBucketField)QueryOutputProducer.MetadataHolder)["TotalHits"]).Int64Value = ((ResultHelper.TotalHits > 0) ? ResultHelper.TotalHits : ResultHelper.RowCount);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2200016u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Unable to complete OpenSearch communication. " + Logs.ExceptionInfo(ex));
			throw ex;
		}
		ProduceQueryOutput();
	}

	private XDocument Process(Guid searchApplicationId, Guid parentCorrelationId, Guid correlationId, Guid sourceId, TreeNode queryTree, IBucketField propertyBag, int requestedHits, int requestedOffset, string language)
	{
		QueryConfiguration = GetQueryConfiguration(parentCorrelationId, correlationId);
		ISource source = QueryConfiguration.GetSource(sourceId);
		string connectionUrlTemplate = source.ConnectionUrlTemplate;
		int? num = source.ConnectionTimeout;
		int? num2 = source.MaximumResponseLength;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200018u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Source attributes: [connectionUrlTemplate={0}], [connectionTimeout={1}], [maximumResponseLength={2}]", new object[3] { connectionUrlTemplate, num, num2 });
		}
		if (num.HasValue && num <= 0)
		{
			num = null;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200019u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : ConnectionTimeout set to NULL since the input value is invalid.");
			}
		}
		if (num2.HasValue)
		{
			int? num3 = num2;
			if ((num3.GetValueOrDefault() == 0 && num3.HasValue) || num2 < -1)
			{
				num2 = null;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200020u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : MaximumResponseLength set to NULL since the input value is invalid.");
				}
			}
		}
		string query = ComputeQueryUrl(connectionUrlTemplate, queryTree, requestedHits, requestedOffset, source.IndexOffset, language);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200021u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Query");
		}
		WebProxy proxy = ReadWebProxy(searchApplicationId);
		return ProcessQuery(query, QueryConfiguration, language, proxy, num, num2, source.AuthInfo, propertyBag);
	}

	private XDocument ProcessQuery(string query, QueryConfiguration queryConfiguration, string language, WebProxy proxy, int? connectionTimeout, int? maximumResponseLength, AuthenticationInformation authInfo, IBucketField propertyBag)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected I4, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		if (authInfo == null)
		{
			throw new ArgumentNullException("authInfo");
		}
		if (string.IsNullOrWhiteSpace(query))
		{
			throw new ArgumentNullException("query");
		}
		string errorPage = null;
		ICredentials networkCredential = null;
		CookieCollection cookieCollection = null;
		string username = null;
		string password = null;
		string domain = null;
		string authType = null;
		FederationAuthType authenticationType = authInfo.AuthenticationType;
		switch ((int)authenticationType)
		{
		case 2:
			ReadAccountAuthCredentials(authInfo, ref username, ref password);
			authType = "Basic";
			break;
		case 15:
			networkCredential = ReadPerUserCredentials(propertyBag);
			authType = "Basic";
			break;
		case 13:
			ReadAccountAuthCredentials(authInfo, ref username, ref password);
			authType = "Digest";
			break;
		case 14:
			networkCredential = ReadPerUserCredentials(propertyBag);
			authType = "Digest";
			break;
		case 11:
			ReadAccountAuthCredentials(authInfo, ref username, ref password);
			authType = "NTLM";
			break;
		case 12:
			networkCredential = ReadPerUserCredentials(propertyBag);
			authType = "NTLM";
			break;
		case 7:
			authType = "Kerberos";
			break;
		case 3:
		case 16:
		{
			FormsAuthCredentials val3 = (FormsAuthCredentials)authInfo.Data;
			if (val3.Cookies == null)
			{
				val3.Cookies = new CookieCollection();
			}
			cookieCollection = val3.Cookies;
			string authSubmissionPath = val3.AuthSubmissionPath;
			errorPage = val3.ErrorPageUrl;
			string authSubmissionMethod = val3.AuthSubmissionMethod;
			Dictionary<string, string> dictionary = (Dictionary<string, string>)((SecurableAuthData)val3).NameValuePairs;
			Dictionary<string, SecureString> dictionary2 = (Dictionary<string, SecureString>)((SecurableAuthData)val3).SecureableNameValuePairs;
			networkCredential = (ICredentials)new FormsCredentials(authSubmissionPath, errorPage, dictionary, dictionary2, authSubmissionMethod, cookieCollection);
			authType = val3.AuthSchemeName;
			break;
		}
		case 17:
		{
			networkCredential = ReadPerUserCredentials(propertyBag);
			cookieCollection = ((CookieCredentials)(FormsCredentials)networkCredential).Cookies;
			FormsAuthCredentials val2 = (FormsAuthCredentials)authInfo.Data;
			authType = val2.AuthSchemeName;
			break;
		}
		case 8:
			networkCredential = ReadPerUserCredentials(propertyBag);
			cookieCollection = ((CookieCredentials)(FormsCredentials)networkCredential).Cookies;
			errorPage = ((CookieCredentials)(FormsCredentials)networkCredential).ErrorPage.AbsoluteUri;
			authType = "FormsAuth";
			break;
		case 4:
		{
			CookieAuthData val = (CookieAuthData)authInfo.Data;
			if (val.Cookies == null)
			{
				val.Cookies = new CookieCollection();
			}
			cookieCollection = val.Cookies;
			errorPage = val.ErrorPageUrl;
			networkCredential = (ICredentials)new CookieCredentials(cookieCollection);
			((CookieCredentials)networkCredential).ErrorPage = new Uri(errorPage);
			authType = "CookieAuth";
			break;
		}
		case 9:
			networkCredential = ReadPerUserCredentials(propertyBag);
			cookieCollection = ((CookieCredentials)networkCredential).Cookies;
			errorPage = ((CookieCredentials)networkCredential).ErrorPage.AbsoluteUri;
			authType = "CookieAuth";
			break;
		case 10:
			ReadSsoAuthData(queryConfiguration, authInfo, ref username, ref password, ref authType, ref errorPage, ref networkCredential);
			break;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2200024u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : authType: [{0}]", new object[1] { authType });
		}
		switch (authType)
		{
		case "Basic":
		case "Digest":
			if (networkCredential == null)
			{
				networkCredential = new NetworkCredential(username, password);
			}
			break;
		case "NTLM":
			if (networkCredential != null)
			{
				break;
			}
			if (username != null)
			{
				string[] array = username.Split('\\');
				if (array.Length > 1)
				{
					domain = array[0];
					username = array[1];
				}
			}
			networkCredential = new NetworkCredential(username, password, domain);
			break;
		}
		return ProcessQuery(query, authInfo.AuthenticationType, authType, language, proxy, connectionTimeout, maximumResponseLength, networkCredential, cookieCollection, errorPage);
	}

	private XDocument ProcessQuery(string query, FederationAuthType federationAuthType, string authType, string language, WebProxy proxy, int? connectionTimeout, int? maximumResponseLength, ICredentials networkCredential, CookieCollection cookies, string errorPage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		switch ((int)federationAuthType)
		{
		default:
			switch (federationAuthType - 5)
			{
			case 2:
			{
				if (!SPSecurityContext.IsWindowsIdentityAvailable)
				{
					return OpenSearchReaderConnector.GetXmlFromUrl(query, language, proxy, connectionTimeout, maximumResponseLength, CredentialCache.DefaultCredentials, null, null);
				}
				using WindowsIdentity windowsIdentity = SPSecurityContext.GetWindowsIdentity();
				if (windowsIdentity == null)
				{
					ULS.SendTraceTag(2200025u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Unable to get the Windows Identity while making web request");
					return null;
				}
				using (Microsoft.Office.Server.Security.SecurityContext.Impersonate(windowsIdentity.Token))
				{
					return OpenSearchReaderConnector.GetXmlFromUrl(query, language, proxy, connectionTimeout, maximumResponseLength, CredentialCache.DefaultCredentials, null, null);
				}
			}
			case 0:
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					return OpenSearchReaderConnector.GetXmlFromUrl(query, language, proxy, connectionTimeout, maximumResponseLength, CredentialCache.DefaultCredentials, null, null);
				}
			default:
			{
				CredentialCache credentialCache = new CredentialCache();
				Uri uriPrefix = new Uri(query);
				credentialCache.Add(uriPrefix, authType, (NetworkCredential)networkCredential);
				return OpenSearchReaderConnector.GetXmlFromUrl(query, language, proxy, connectionTimeout, maximumResponseLength, credentialCache, cookies, errorPage);
			}
			}
		case 0:
			return OpenSearchReaderConnector.GetXmlFromUrl(query, language, proxy, connectionTimeout, maximumResponseLength, null, null, null);
		case 1:
			return OpenSearchReaderConnector.GetXmlFromUrl(query, language, proxy, connectionTimeout, maximumResponseLength, CredentialCache.DefaultCredentials, null, null);
		}
	}

	private string ComputeQueryUrl(string urlTemplate, TreeNode queryTree, int requestedHits, int requestedOffset, int indexOffset, string language)
	{
		ResultHelper.InitializeForRequest();
		string value = HttpUtility.UrlEncode(TreeNodeToOpenSearchQueryGenerator.GenerateOpenSearchSearchString(queryTree));
		int val = requestedOffset + (indexOffset - Source.DefaultIndexOffset);
		string value2 = HttpUtility.UrlEncode(Math.Max(val, 0).ToString(CultureInfo.InvariantCulture));
		string value3 = HttpUtility.UrlEncode(requestedHits.ToString(CultureInfo.InvariantCulture));
		Dictionary<string, string> replacements = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
		{
			{ "searchTerms", value },
			{ "itemsPerPage", value3 },
			{ "count", value3 },
			{ "startIndex", value2 },
			{ "zeroBasedStartIndex", value2 },
			{ "startItem", value2 },
			{ "startPage", value2 },
			{ "language", language },
			{ "inputEncoding", "utf-8" },
			{ "outputEncoding", "utf-8" }
		};
		return ParameterRegex.Replace(urlTemplate, delegate(Match match)
		{
			string value4 = match.Groups["varName"].Value;
			return (!replacements.ContainsKey(value4)) ? string.Empty : replacements[value4];
		});
	}

	private static WebProxy ReadWebProxy(Guid searchApplicationId)
	{
		if (!searchApplicationId.Equals(Guid.Empty))
		{
			SearchServiceApplication application = SearchServiceApplication.GetApplication(searchApplicationId);
			if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
			{
				SearchProxyInfo proxyInfo = application.GetProxyInfo();
				if (proxyInfo != null)
				{
					return proxyInfo.CrawlProxy;
				}
			}
		}
		return null;
	}

	private QueryConfiguration GetQueryConfiguration(Guid parentCorrelationId, Guid correlationId)
	{
		QueryConfiguration queryConfiguration = null;
		if (parentCorrelationId != Guid.Empty)
		{
			queryConfiguration = QueryPipelineService.GetQueryConfiguration(parentCorrelationId);
		}
		if (queryConfiguration == null && correlationId != Guid.Empty)
		{
			queryConfiguration = QueryPipelineService.GetQueryConfiguration(correlationId);
		}
		if (queryConfiguration == null)
		{
			throw new Exception($"Unable to retrieve Query Configuration: [correlationId={correlationId}], [parentCorrelationId={parentCorrelationId}]");
		}
		return queryConfiguration;
	}

	private static void ReadAccountAuthCredentials(AuthenticationInformation authInfo, ref string username, ref string password)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		AccountAuthCredentials val = (AccountAuthCredentials)authInfo.Data;
		username = val.UserName;
		password = val.Password;
	}

	private static ICredentials ReadPerUserCredentials(IBucketField propertyBag)
	{
		if (propertyBag != null && !((IField)propertyBag).IsNull())
		{
			string text = null;
			string text2 = null;
			IField val = propertyBag["OpenSearch_PerUserAuth_Username"];
			if (val != null && val.Value != null && val.Value is string userName)
			{
				IField val2 = propertyBag["OpenSearch_PerUserAuth_Password"];
				if (val2 != null && val2.Value != null && val2.Value is string password)
				{
					return new NetworkCredential(userName, password);
				}
			}
		}
		return null;
	}

	private static void ReadSsoAuthData(QueryConfiguration queryConfiguration, AuthenticationInformation authInfo, ref string username, ref string password, ref string authType, ref string errorPage, ref ICredentials networkCredential)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected I4, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		if (SearchHelper.IsSearchSKU)
		{
			throw new NotImplementedException(StringResourceManager.GetString((LocStringId)2263));
		}
		ISecureStoreProvider val = SecureStoreProviderFactory.Create();
		if (val == null)
		{
			throw new InvalidOperationException("The Secure Store Application associated with this web part cannot be found.");
		}
		SsoAuthData val2 = (SsoAuthData)authInfo.Data;
		SecureStoreCredentialCollection val3 = null;
		StringCollection stringCollection = new StringCollection();
		try
		{
			SPServiceContextScope val4 = new SPServiceContextScope(queryConfiguration.ServiceContext);
			try
			{
				val3 = val.GetCredentials(val2.SsoAppId);
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
			if (val3 != null)
			{
				string text = null;
				string text2 = null;
				foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)val3)
				{
					SecureStoreCredential val5 = item;
					if (val5 == null)
					{
						continue;
					}
					SecureStoreCredentialType credentialType = val5.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
					case 5:
						if (text == null)
						{
							text = (username = SecureStringToString(val5.Credential));
						}
						break;
					case 1:
					case 6:
						if (text2 == null)
						{
							text2 = (password = SecureStringToString(val5.Credential));
						}
						break;
					case 4:
						stringCollection.Add(SecureStringToString(val5.Credential));
						break;
					}
				}
			}
		}
		finally
		{
			if (val3 != null)
			{
				val3.Dispose();
			}
		}
		authType = val2.AuthScheme;
		switch (authType)
		{
		case "CookieAuth":
		{
			CookieCollection cookieCollection = new CookieCollection();
			StringEnumerator enumerator2 = stringCollection.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current = enumerator2.Current;
					string[] array = current.Split('=');
					cookieCollection.Add(new Cookie(array[0], array[1]));
				}
			}
			finally
			{
				if (enumerator2 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			networkCredential = (ICredentials)new CookieCredentials(cookieCollection);
			break;
		}
		default:
		{
			string formsPage = null;
			string getMethod = null;
			Dictionary<string, string> dictionary = SplitEvidence(stringCollection, ref formsPage, ref errorPage, ref getMethod);
			networkCredential = (ICredentials)new FormsCredentials(formsPage, errorPage, dictionary, getMethod, (CookieCollection)null);
			break;
		}
		case "None":
		case "Anonymous":
		case "Basic":
		case "Digest":
		case "NTLM":
		case "Kerberos":
		case "Negotiate":
			break;
		}
	}

	private static Dictionary<string, string> SplitEvidence(StringCollection evidence, ref string formsPage, ref string errorPage, ref string getMethod)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		StringEnumerator enumerator = evidence.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				string[] array = current.Split('=');
				switch (array[0])
				{
				case "FormsPageUrl":
					formsPage = array[1];
					break;
				case "ErrorPageUrl":
					errorPage = array[1];
					break;
				case "Method":
					getMethod = array[1];
					break;
				default:
					dictionary[array[0]] = array[1];
					break;
				}
			}
			return dictionary;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static string SecureStringToString(SecureString secureString)
	{
		if (secureString == null)
		{
			return null;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = Marshal.SecureStringToBSTR(secureString);
			return Marshal.PtrToStringBSTR(intPtr);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeBSTR(intPtr);
			}
		}
	}

	private T Read<T, U>(IRecord record, int position) where U : class, IField
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		string arg = null;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			arg = ((record == null || record.Descriptor == null || record.Descriptor.Type[position] == null) ? position.ToString() : record.Descriptor.Type[position].Name);
		}
		U val = ((IFieldTuple)record)[position] as U;
		if (val == null || ((IField)val/*cast due to .constrained prefix*/).IsNull() || ((IField)val).Value == null)
		{
			EvaluationException ex = new EvaluationException($"Field is null: [position={position}], [name={arg}].");
			ex.OriginatingOperator = (OperatorBase)(object)((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator;
			throw ex;
		}
		try
		{
			T result = (T)((IField)val).Value;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2200026u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Read value: [position={0}]", new object[1] { position });
			}
			return result;
		}
		catch (Exception ex2)
		{
			EvaluationException ex3 = new EvaluationException(ex2);
			ex3.OriginatingOperator = (OperatorBase)(object)((RecordProducerBase<OpenSearchReaderOperator>)(object)this).Operator;
			throw ex3;
		}
	}

	private T ReadOrDefault<T, U>(IRecord record, int position, T defaultValue = default(T)) where U : class, IField
	{
		try
		{
			return Read<T, U>(record, position);
		}
		catch
		{
			return defaultValue;
		}
	}

	private Guid ReadGuid(IRecord record, int position)
	{
		return ReadOrDefault<Guid, IGuidField>(record, position, default(Guid));
	}

	private string ReadLocale(IRecord record, int localeFieldName)
	{
		try
		{
			return new CultureInfo(ReadOrDefault<int, IInt32Field>(record, localeFieldName, 0)).Name;
		}
		catch
		{
			return CultureInfo.CurrentCulture.Name;
		}
	}
}
