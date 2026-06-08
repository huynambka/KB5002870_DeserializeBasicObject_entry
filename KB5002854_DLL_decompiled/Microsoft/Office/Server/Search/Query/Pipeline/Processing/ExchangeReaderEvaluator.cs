using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Flighting;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class ExchangeReaderEvaluator : QueryPipelineEvaluatorBase<ExchangeReaderOperator>
{
	private sealed class ExchangeReaderProducer : QueryPipelineProducerBase<ExchangeReaderOperator>
	{
		internal struct ExchangeEvaluatorStateObject
		{
			internal Guid SourceId;

			internal Guid PartitionId;

			internal QueryConfiguration QueryConfiguration;

			internal string QueryText;

			internal List<string> Properties;

			internal List<string> RefinementFilters;

			internal string SourcesXml;

			internal bool TrimDuplicates;

			internal string Locale;

			internal int RowLimit;

			internal int StartRow;

			internal Guid SiteId;

			internal Dictionary<string, string> FederationSettings;

			internal int Timeout;

			internal string[] SelectProperties;
		}

		private const string Federation_Settings_Prefix = "Discovery_FederationSettings_Prefix";

		private const string UPN = "UPN";

		private int _searchApplicationIdInputFieldPosition;

		private int _timeZoneIdInputFieldPosition;

		private int _queryTextInputFieldPosition;

		private int _correlationIdInputFieldPosition;

		private int _refinementFiltersInputFieldPosition;

		private int _propertyBagInputFieldPosition;

		private int _sourceIdInputFieldPosition;

		private int _trimDuplicatesInputFieldPosition;

		private int _localeInputFieldPosition;

		private int _partitionIdInputFieldPosition;

		private int _rowLimitInputFieldPosition;

		private int _startRowInputFieldPosition;

		private int _siteIdInputFieldPosition;

		private IUpdateableResultTableCollectionField ResultField;

		private static readonly int DefaultRowLimit = 40;

		private static readonly int DefaultStartRow = 0;

		private static readonly int DefaultTimeOut = 60000;

		internal ExchangeReaderProducer(IQueryPipelineService service)
			: base(service)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			_searchApplicationIdInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			_timeZoneIdInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.TimeZoneIDFieldName);
			_queryTextInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.QueryTextFieldName);
			_correlationIdInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.CorrelationIdFieldName);
			_refinementFiltersInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.RefinementFiltersFieldName);
			_propertyBagInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.PropertyBagFieldName);
			_sourceIdInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SourceIdFieldName);
			_trimDuplicatesInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.TrimDuplicatesFieldName);
			_localeInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.LocaleFieldName);
			_partitionIdInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.PartitionIdFieldName);
			_rowLimitInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.RowLimitFieldName);
			_startRowInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.StartRowFieldName);
			_siteIdInputFieldPosition = ((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.SiteIdFieldName);
			ResultField = (IUpdateableResultTableCollectionField)handler.GetHolderFor(((RecordProducerBase<ExchangeReaderOperator>)(object)this).Operator.ResultCollectionFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected O, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected O, but got Unknown
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Expected O, but got Unknown
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Expected O, but got Unknown
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Expected O, but got Unknown
			//IL_0410: Unknown result type (might be due to invalid IL or missing references)
			//IL_0417: Expected O, but got Unknown
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0453: Expected O, but got Unknown
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Expected O, but got Unknown
			//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ab: Expected O, but got Unknown
			Guid searchServiceApplicationId = Guid.Empty;
			IGuidField val = (IGuidField)((IFieldTuple)record)[_searchApplicationIdInputFieldPosition];
			if (!((IField)val).IsNull())
			{
				searchServiceApplicationId = val.GuidValue ?? Guid.Empty;
			}
			IInt32Field val2 = (IInt32Field)((IFieldTuple)record)[_timeZoneIdInputFieldPosition];
			if (!((IField)val2).IsNull())
			{
				_ = val2.Int32Value;
			}
			string queryText = string.Empty;
			IStringField val3 = (IStringField)((IFieldTuple)record)[_queryTextInputFieldPosition];
			if (!((IField)val3).IsNull())
			{
				queryText = val3.StringValue;
			}
			bool trimDuplicates = false;
			IBooleanField val4 = (IBooleanField)((IFieldTuple)record)[_trimDuplicatesInputFieldPosition];
			if (!((IField)val4).IsNull())
			{
				trimDuplicates = val4.BooleanValue;
			}
			string locale = "en-us";
			IInt32Field val5 = (IInt32Field)((IFieldTuple)record)[_localeInputFieldPosition];
			if (!((IField)val5).IsNull() && val5.Int32Value != 0)
			{
				CultureInfo cultureInfo = new CultureInfo(val5.Int32Value);
				locale = cultureInfo.Name;
			}
			IGuidField val6 = (IGuidField)((IFieldTuple)record)[_sourceIdInputFieldPosition];
			if (((IField)val6).IsNull())
			{
				throw new ArgumentException("SourceId is null");
			}
			Guid sourceId = val6.GuidValue ?? Guid.Empty;
			_ = string.Empty;
			string[] array = null;
			QueryConfiguration queryConfiguration = null;
			if ((int)(IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition] != 0)
			{
				Guid? guidValue = ((IGuidField)((IFieldTuple)record)[_correlationIdInputFieldPosition]).GuidValue;
				if (guidValue.HasValue)
				{
					Guid value = guidValue.Value;
					queryConfiguration = base.QueryPipelineService.GetQueryConfiguration(value);
					if (queryConfiguration == null)
					{
						throw new ArgumentException("QueryConfiguration is null");
					}
					string[] array2 = (string[])((IFieldTuple)record)[_refinementFiltersInputFieldPosition].Value;
					List<string> refinementFilters = new List<string>();
					if (array2 != null)
					{
						refinementFilters = new List<string>(array2);
					}
					bool flag = true;
					IBucketField val7 = (IBucketField)((IFieldTuple)record)[_propertyBagInputFieldPosition];
					string sourcesXml = string.Empty;
					int timeout = DefaultTimeOut;
					List<string> list = new List<string>();
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					if (!((IField)val7).IsNull())
					{
						IField val8 = val7["Discovery_Properties"];
						if (val8 != null && val8.Value != null)
						{
							if (val8.Value is string item)
							{
								list.Add(item);
							}
							else
							{
								list = new List<string>((string[])val8.Value);
							}
						}
						IField val9 = val7["Discovery_Sources"];
						if (val9 == null || string.IsNullOrEmpty(sourcesXml = ((object)val9).ToString()))
						{
							if (!VariantConfiguration.IsFeatureEnabled((ExpFeatureId)2))
							{
								ULS.SendTraceTag(1062622u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Discovery_Sources property is missing in the query propertybag");
								throw new ArgumentException(StringResourceManager.GetString((LocStringId)3363));
							}
							ULS.SendTraceTag(4023559u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeResultSource feature is enabled");
							flag = false;
						}
						IField val10 = val7["Discovery_FederationSettings_Keys"];
						if (val10 != null && val10.Value != null)
						{
							dictionary = new Dictionary<string, string>();
							for (int i = 0; i < val7.FieldCount; i++)
							{
								if (val7.Name(i).StartsWith("Discovery_FederationSettings_Prefix"))
								{
									string key = val7.Name(i).Substring("Discovery_FederationSettings_Prefix".Length);
									dictionary.Add(key, (string)val7[i].Value);
								}
							}
						}
						else if (val7["SelectProperties"] != null)
						{
							array = val7["SelectProperties"].Value as string[];
							ULS.SendTraceTag(4023564u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "SelectProperties found on propertybag");
						}
						IField val11 = val7["Timeout"];
						if (val11 != null && val11.Value != null && val11.Value is int)
						{
							timeout = (int)val11.Value;
						}
						base.SearchServiceApplicationId = searchServiceApplicationId;
						IGuidField val12 = (IGuidField)((IFieldTuple)record)[_partitionIdInputFieldPosition];
						Guid partitionId = val12.GuidValue ?? Guid.Empty;
						int rowLimit = DefaultRowLimit;
						IInt32Field val13 = (IInt32Field)((IFieldTuple)record)[_rowLimitInputFieldPosition];
						if (!((IField)val13).IsNull())
						{
							rowLimit = val13.Int32Value;
						}
						int startRow = DefaultStartRow;
						IInt32Field val14 = (IInt32Field)((IFieldTuple)record)[_startRowInputFieldPosition];
						if (!((IField)val14).IsNull())
						{
							startRow = val14.Int32Value;
						}
						Guid siteId = Guid.Empty;
						IGuidField val15 = (IGuidField)((IFieldTuple)record)[_siteIdInputFieldPosition];
						if (!((IField)val15).IsNull())
						{
							siteId = val15.GuidValue ?? Guid.Empty;
						}
						ExchangeEvaluatorStateObject exchangeEvaluatorStateObject = new ExchangeEvaluatorStateObject
						{
							SourceId = sourceId,
							PartitionId = partitionId,
							QueryConfiguration = queryConfiguration,
							QueryText = queryText,
							Properties = list,
							RefinementFilters = refinementFilters,
							SourcesXml = sourcesXml,
							TrimDuplicates = trimDuplicates,
							Locale = locale,
							RowLimit = rowLimit,
							StartRow = startRow,
							SiteId = siteId,
							FederationSettings = dictionary,
							Timeout = timeout
						};
						if (!flag)
						{
							if (array != null)
							{
								exchangeEvaluatorStateObject.SelectProperties = array;
							}
							else
							{
								ULS.SendTraceTag(4023565u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeReaderEvaluator:ExecuteInboxQuery. No selectProperties");
								exchangeEvaluatorStateObject.SelectProperties = new string[0];
							}
						}
						if (flag)
						{
							ExecutionContext.Run(queryConfiguration.UserContext, ExecuteDiscoveryQuery, exchangeEvaluatorStateObject);
						}
						else
						{
							ExecutionContext.Run(queryConfiguration.UserContext, ExecuteInboxQuery, exchangeEvaluatorStateObject);
						}
						((TransformationBasedProducer<ExchangeReaderOperator>)this).SetNextRecord();
						return;
					}
					ULS.SendTraceTag(1062623u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Discovery_Sources & Discovery_Properties is missing in the query propertybag");
					throw new ArgumentException(StringResourceManager.GetString((LocStringId)3363));
				}
				throw new ArgumentException("Correlation ID is null");
			}
			throw new ArgumentException("Correlation ID is null");
		}

		private void ExecuteInboxQuery(object state)
		{
			//IL_0261: Expected O, but got Unknown
			//IL_0186: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected O, but got Unknown
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected O, but got Unknown
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Expected O, but got Unknown
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Expected O, but got Unknown
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Expected O, but got Unknown
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Expected O, but got Unknown
			ExchangeEvaluatorStateObject stateObj = (ExchangeEvaluatorStateObject)state;
			string currentUserPrincipalName = GetCurrentUserPrincipalName();
			if (string.IsNullOrEmpty(currentUserPrincipalName))
			{
				throw new ArgumentException("upn");
			}
			stateObj.FederationSettings["UPN"] = currentUserPrincipalName;
			stateObj.FederationSettings["Realm"] = ExchangeUtility.GetRealmFromEmail(currentUserPrincipalName);
			ULS.SendTraceTag(4023566u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeReaderEvaluator:ExecuteInboxQuery: set realm {0}", stateObj.FederationSettings["Realm"]);
			ISource source = GetSource(stateObj);
			FederationConfig val = new FederationConfig();
			val.Id = source.Id;
			val.WebserviceUrl = source.ConnectionUrlTemplate;
			FederationConfig val2 = val;
			val2.Type = DiscoveryFederationConstants.ExchangeFederationType;
			ExchangeWrapper val3 = new ExchangeWrapper(val2);
			val3.Deduplication = stateObj.TrimDuplicates;
			val3.Language = stateObj.Locale;
			val3.RowLimit = stateObj.RowLimit;
			val3.StartRow = stateObj.StartRow;
			val3.Timeout = stateObj.Timeout;
			ExchangeWrapper val4 = val3;
			SearchServiceApplication application = SearchServiceApplication.GetApplication(base.SearchServiceApplicationId);
			SPServiceContext serviceContext = GetServiceContext(stateObj);
			SPServiceContextScope val5 = new SPServiceContextScope(serviceContext);
			try
			{
				if (source.ConnectionUrlTemplate.Equals("http://auto?autodiscover=true", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(4023567u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "No EWS endpoint on result source. Triggering autodiscovery");
					throw new ExchangeConnectionException();
				}
				ResultField.ResultTableCollectionValue = val4.ExecuteInboxQuery(stateObj.QueryText, stateObj.FederationSettings, stateObj.SelectProperties);
			}
			catch (ExchangeConnectionException ex)
			{
				ExchangeConnectionException ex2 = ex;
				ULS.SendTraceTag(4023568u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeReaderProducer:ExecuteInboxQuery. Encountered ExchangeConnectionException. {0}", Logs.ExceptionInfo((Exception)(object)ex2));
				if (source.ConnectionUrlTemplate.ToUpperInvariant().Contains("autodiscover=true".ToUpperInvariant()))
				{
					ExchangeSettings exchangeSettings = new ExchangeSettings(stateObj.FederationSettings);
					string eWSEndpoint = GetEWSEndpoint(exchangeSettings);
					if (!string.IsNullOrEmpty(eWSEndpoint))
					{
						ULS.SendTraceTag(4023569u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeReaderProducer:ExecuteInboxQuery. Found a new endpoint using autodiscover: {0}", eWSEndpoint);
						eWSEndpoint += "?autodiscover=true";
						UpdateResultSourceUrlTemplate(application, eWSEndpoint, stateObj);
						try
						{
							ResultField.ResultTableCollectionValue = val4.ExecuteInboxQuery(stateObj.QueryText, stateObj.FederationSettings, stateObj.SelectProperties);
							return;
						}
						catch (ExchangeConnectionException ex3)
						{
							ExchangeConnectionException ex4 = ex3;
							ULS.SendTraceTag(4023570u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "Another Exchange Connection Exception occured after doing autodiscovery. this is unexpected {0}", Logs.ExceptionInfo((Exception)(object)ex4));
							throw new CommunicationException();
						}
					}
					ULS.SendTraceTag(4023571u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeReaderProducer:ExecuteInboxQuery. Endpoint returned from autodiscover service is null");
					throw new CommunicationException();
				}
				ULS.SendTraceTag(4023572u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExchangeReaderProducer:ExecuteInboxQuery. Autodiscover is not enabled. Throwing a CommunicationException");
				throw new CommunicationException();
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}

		private void ExecuteDiscoveryQuery(object state)
		{
			//IL_017c: Expected O, but got Unknown
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Expected O, but got Unknown
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected O, but got Unknown
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Expected O, but got Unknown
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected O, but got Unknown
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Expected O, but got Unknown
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Expected O, but got Unknown
			//IL_029d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Expected O, but got Unknown
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Expected O, but got Unknown
			ExchangeEvaluatorStateObject stateObj = (ExchangeEvaluatorStateObject)state;
			ISource source = GetSource(stateObj);
			SearchServiceApplication application = SearchServiceApplication.GetApplication(base.SearchServiceApplicationId);
			Guid guid = Guid.Empty;
			if (stateObj.PartitionId != SPServiceApplicationUtilities.DefaultPartitionId)
			{
				guid = stateObj.PartitionId;
			}
			SPServiceContext serviceContext = stateObj.QueryConfiguration.ServiceContext;
			List<FederationConfig> sSAFederationConfigs = DiscoveryManager.GetSSAFederationConfigs(application);
			FederationConfig val = null;
			if (sSAFederationConfigs != null)
			{
				foreach (FederationConfig item in sSAFederationConfigs)
				{
					if (item.Id == source.Id && item.Type == DiscoveryFederationConstants.ExchangeFederationType)
					{
						val = item;
					}
				}
			}
			if (val == null)
			{
				val = new FederationConfig();
				val.Id = source.Id;
				val.Type = DiscoveryFederationConstants.ExchangeFederationType;
				val.WebserviceUrl = source.ConnectionUrlTemplate;
			}
			ExchangeWrapper val2 = new ExchangeWrapper(val);
			val2.Deduplication = stateObj.TrimDuplicates;
			val2.Language = stateObj.Locale;
			val2.RowLimit = stateObj.RowLimit;
			val2.StartRow = stateObj.StartRow;
			val2.Timeout = stateObj.Timeout;
			SPServiceContextScope val3 = new SPServiceContextScope(serviceContext);
			try
			{
				ResultField.ResultTableCollectionValue = val2.ExecuteDiscoveryQuery(stateObj.QueryText, stateObj.Properties, stateObj.RefinementFilters, stateObj.SourcesXml, stateObj.FederationSettings, stateObj.Locale);
			}
			catch (ExchangeConnectionException ex)
			{
				ExchangeConnectionException ex2 = ex;
				ULS.SendTraceTag(1898062u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExchangeReaderProducer:ExecuteExchangeQuery. Encountered ExchangeConnectionException");
				if (source.ConnectionUrlTemplate.Contains("autodiscover=true"))
				{
					ExchangeSettings exchangeSettings = new ExchangeSettings(stateObj.FederationSettings);
					string text = null;
					Uri ewsUrl = ExchangeUtility.GetEwsUrl(exchangeSettings);
					if (ewsUrl != null)
					{
						text = ewsUrl.AbsoluteUri;
					}
					if (!string.IsNullOrEmpty(text))
					{
						text += "?autodiscover=true";
						FederationManager val4 = new FederationManager(application);
						SearchObjectOwner val5 = new SearchObjectOwner(Guid.Empty, stateObj.SiteId, guid, ((SPPersistedObject)((SPPersistedObject)application).Farm).Id);
						SourceRecord sourceRecord = val4.GetSourceRecord(val.Id, val5, true);
						sourceRecord.ConnectionUrlTemplate = text;
						val4.UpdateSource(sourceRecord, true);
						ULS.SendTraceTag(1898063u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "DiscoveryManager: UpdateExchangeEWSUrl -- Updated EWS Url to <name>{0}</name>", sourceRecord.ConnectionUrlTemplate);
						ResultField.ResultTableCollectionValue = val2.ExecuteDiscoveryQuery(stateObj.QueryText, stateObj.Properties, stateObj.RefinementFilters, stateObj.SourcesXml, stateObj.FederationSettings, stateObj.Locale);
						return;
					}
					ULS.SendTraceTag(1898064u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExchangeReaderProducer:ExecuteExchangeQuery. Endpoint returned from autodiscover service is null");
					throw ex2;
				}
				ULS.SendTraceTag(1898065u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ExchangeReaderProducer:ExecuteExchangeQuery. Autodiscover is not enabled. Rethrowing the exception");
				throw ex2;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}

		private static SPServiceContext GetServiceContext(ExchangeEvaluatorStateObject stateObj)
		{
			return stateObj.QueryConfiguration.ServiceContext;
		}

		private static string GetCurrentUserPrincipalName()
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val == null || !((IIdentity)val).IsAuthenticated)
			{
				throw new UnauthorizedAccessException();
			}
			Claim val2 = ((IEnumerable<Claim>)val.Claims).FirstOrDefault((Claim p) => SPClaimTypes.Equals(SPClaimTypes.UserPrincipalName, p.ClaimType));
			if (val2 == null)
			{
				return string.Empty;
			}
			return val2.Value;
		}

		private static ISource GetSource(ExchangeEvaluatorStateObject stateObj)
		{
			ISource source = stateObj.QueryConfiguration.GetSource(stateObj.SourceId);
			if (source == null)
			{
				ULS.SendTraceTag(4023573u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exchange SourceId {0} is not valid", stateObj.SourceId);
				throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Exchange SourceId {0} is not valid", new object[1] { stateObj.SourceId }));
			}
			return source;
		}

		private static void UpdateResultSourceUrlTemplate(SearchServiceApplication application, string url, ExchangeEvaluatorStateObject stateObj)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			FederationManager val = new FederationManager(application);
			ISource source = GetSource(stateObj);
			SourceRecord sourceRecord = val.GetSourceRecord(source.Id, source.Owner, true);
			sourceRecord.ConnectionUrlTemplate = url;
			val.UpdateSource(sourceRecord, true);
			ULS.SendTraceTag(4023574u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "ExecuteInboxQuery - Updated EWS Url to <name>{0}</name>", url);
		}

		private static string GetEWSEndpoint(ExchangeSettings exchangeSettings)
		{
			Uri ewsUrl = ExchangeUtility.GetEwsUrl(exchangeSettings);
			if (ewsUrl != null)
			{
				return ewsUrl.AbsoluteUri;
			}
			return null;
		}
	}

	internal ExchangeReaderEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(ExchangeReaderOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new ExchangeReaderProducer(base.QueryPipelineService);
	}
}
