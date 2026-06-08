using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.TermStore.Operators;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.TermStore.Processing;

internal class TermStoreLookupEvaluator : ProducerEvaluator<TermStoreLookupOperator>
{
	private sealed class TermStoreLookupProducer : SingleOutputProducer<TermStoreLookupOperator>
	{
		private static Dictionary<Guid, int> tenantsDictionaryTermCount = new Dictionary<Guid, int>();

		private int inSSAPos;

		private int inTenantPos;

		private int inTermSetPos;

		private int inParentTermPos;

		private int inLogicalDictionaryIdPos;

		private int outLabelPos;

		private int outTenantPos;

		private int outLCIDPos;

		private int outIsDefaultPos;

		private int outIsAvailableForTaggingPos;

		private int outTermPos;

		private int outCustomPropertiesPos;

		private int outLogicalDictionaryId;

		private IUpdateableRecord holder;

		private IUpdateableStringField outLabel;

		private IUpdateableGuidField outTenant;

		private IUpdateableBooleanField outIsDefault;

		private IUpdateableBooleanField outIsAvailableForTagging;

		private IUpdateableInt32Field outLCID;

		private IUpdateableGuidField outTerm;

		private IUpdateableBucketField outCustomProperties;

		private IUpdateableInt32Field outLogicalDictionary;

		private MetadataWebServiceApplicationProxy currentProxy;

		private Guid currentSSAId;

		private int recordsProduced;

		private Guid prevTenantId;

		private int prevTermCount;

		private Guid correlationForUls = Guid.Empty;

		private readonly bool taxonomyPushFeatureEnabled = SearchTaxonomyStore.IsTaxonomyPushFeatureEnabled();

		private static string GetParentInternalId(Guid? parentTermId, List<SharedTerm> sharedTerms, Guid? tenantId, Guid? termSetId)
		{
			if (parentTermId.HasValue)
			{
				int num = FindInternalId(sharedTerms, parentTermId.Value);
				if (num < 0)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
					{
						ULS.SendTraceTag(2220164u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "{0} : Unable to locate Parent Term {1} inside a TermSet {2}/{3}.", ComponentName, parentTermId, tenantId, termSetId));
					}
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "parentInternal ID = [{0}]", new object[1] { num }));
				}
				return num.ToString();
			}
			return null;
		}

		public TermStoreLookupProducer(TermStoreLookupOperator op)
		{
		}

		protected override void Initialize()
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Expected O, but got Unknown
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Expected O, but got Unknown
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Expected O, but got Unknown
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Expected O, but got Unknown
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Expected O, but got Unknown
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Expected O, but got Unknown
			//IL_026e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0278: Expected O, but got Unknown
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Expected O, but got Unknown
			currentProxy = null;
			IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType);
			holder = val.CreateUpdatableRecord();
			((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
			inSSAPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("SSA");
			inTenantPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("Tenant");
			inTermSetPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("TermSet");
			inParentTermPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("ParentTerm");
			inLogicalDictionaryIdPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position("LogicalDictionary");
			outLabelPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("Label");
			outTenantPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("Tenant");
			outTermPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("Term");
			outLCIDPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("LCID");
			outIsDefaultPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("isDefault");
			outIsAvailableForTaggingPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("isAvailableForTagging");
			outCustomPropertiesPos = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("CustomProperties");
			outLogicalDictionaryId = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).OutputType.RecordType.Position("LogicalDictionary");
			outLabel = (IUpdateableStringField)holder[outLabelPos];
			outTenant = (IUpdateableGuidField)holder[outTenantPos];
			outTerm = (IUpdateableGuidField)holder[outTermPos];
			outLCID = (IUpdateableInt32Field)holder[outLCIDPos];
			outIsDefault = (IUpdateableBooleanField)holder[outIsDefaultPos];
			outIsAvailableForTagging = (IUpdateableBooleanField)holder[outIsAvailableForTaggingPos];
			outCustomProperties = (IUpdateableBucketField)holder[outCustomPropertiesPos];
			outLogicalDictionary = (IUpdateableInt32Field)holder[outLogicalDictionaryId];
			if (!string.IsNullOrEmpty(((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId) && Guid.TryParse(((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, out var result))
			{
				correlationForUls = result;
			}
		}

		public override void Flush()
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2220130u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Done reading termstore (Flush called): {0} records was produced", new object[1] { recordsProduced });
			}
			currentProxy = null;
			recordsProduced = 0;
			tenantsDictionaryTermCount.Clear();
			prevTenantId = Guid.Empty;
			prevTermCount = 0;
		}

		public override void ProcessRecord(IRecord record)
		{
			if (correlationForUls != Guid.Empty)
			{
				ULS.CorrelationStart(correlationForUls);
			}
			try
			{
				if (taxonomyPushFeatureEnabled)
				{
					ProcessFlightedRecordInternal(record);
				}
				else
				{
					ProcessRecordInternal(record);
				}
			}
			finally
			{
				if (correlationForUls != Guid.Empty)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private void ProcessFlightedRecordInternal(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[inSSAPos]).GuidValue;
			Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[inTenantPos]).GuidValue;
			Guid? guidValue3 = ((IGuidField)((IFieldTuple)record)[inTermSetPos]).GuidValue;
			Guid? guidValue4 = ((IGuidField)((IFieldTuple)record)[inParentTermPos]).GuidValue;
			int? nullableInt32Value = ((IInt32Field)((IFieldTuple)record)[inLogicalDictionaryIdPos]).NullableInt32Value;
			VerifyRecordValues(guidValue, guidValue3);
			ULS.SendTraceTag(23377355u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "{0} : Start reading termstore ssa:{1}/tenant:{2}/termset:{3}/parent:{4}/ldid:{5} use Verbose to log every next input record", new object[6] { ComponentName, guidValue, guidValue2, guidValue3, guidValue4, nullableInt32Value });
			SearchTaxonomyStore searchTaxonomyStore = new SearchTaxonomyStore(guidValue.Value);
			List<SharedTerm> taxonomyTerms = searchTaxonomyStore.GetTaxonomyTerms(GetRawPartitionId(guidValue2), guidValue3.Value);
			ULS.SendTraceTag(23377356u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "{0} : terms loaded: {1}", new object[2] { ComponentName, taxonomyTerms.Count });
			try
			{
				string parentInternalId = GetParentInternalId(guidValue4, taxonomyTerms, guidValue2, guidValue3);
				base.SetNextRecords(GenerateEnumerator(taxonomyTerms, parentInternalId, nullableInt32Value, guidValue));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23438292u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Exception occured: {0}", new object[1] { ex });
			}
		}

		private void ProcessRecordInternal(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			Guid? guidValue = ((IGuidField)((IFieldTuple)record)[inSSAPos]).GuidValue;
			Guid? guidValue2 = ((IGuidField)((IFieldTuple)record)[inTenantPos]).GuidValue;
			Guid? guidValue3 = ((IGuidField)((IFieldTuple)record)[inTermSetPos]).GuidValue;
			Guid? guidValue4 = ((IGuidField)((IFieldTuple)record)[inParentTermPos]).GuidValue;
			int? nullableInt32Value = ((IInt32Field)((IFieldTuple)record)[inLogicalDictionaryIdPos]).NullableInt32Value;
			VerifyRecordValues(guidValue, guidValue3);
			if ((SPPersistedObject)(object)currentProxy == (SPPersistedObject)null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2220131u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Start reading termstore ssa:{0}/tenant:{1}/termset:{2}/parent:{3}/ldid:{4} use Verbose to log every next input record", new object[5] { guidValue, guidValue2, guidValue3, guidValue4, nullableInt32Value });
				}
				currentProxy = FindMMAProxy(guidValue.Value, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName);
				currentSSAId = guidValue.Value;
			}
			else if (guidValue.Value != currentSSAId)
			{
				HandleException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.TermStoreLookupEvaluator_Format_UnexpectedSsaChange), new object[2] { guidValue, currentSSAId }), guidValue, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName, throwException: true);
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2220160u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": Processing ssa:{0}/tenant:{1}/termset:{2}/parent:{3}/ldid:{4}", new object[5] { guidValue, guidValue2, guidValue3, guidValue4, nullableInt32Value });
			}
			Guid rawPartitionId = GetRawPartitionId(guidValue2);
			List<SharedTerm> termSetWithAllTerms;
			try
			{
				termSetWithAllTerms = GetTermSetWithAllTerms(rawPartitionId, guidValue3.Value);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.TermStoreLookupEvaluator_Format_UnableToRetrieveTermsFromTermstore), new object[1] { ex.Message });
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2220161u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + " : Unable to retrieve terms from TermStore. Exception:{0}", new object[1] { Logs.ExceptionInfo(ex) });
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2220162u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + " : " + text);
				}
				HandleException(text, guidValue, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName, throwException: true);
				return;
			}
			if (termSetWithAllTerms == null || termSetWithAllTerms.Count == 0)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
				{
					ULS.SendTraceTag(2220163u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + " : TermSet {0}/{1} is empty or does not exist. Skipping.", new object[2] { guidValue2, guidValue3 });
				}
				return;
			}
			try
			{
				string parentInternalId = GetParentInternalId(guidValue4, termSetWithAllTerms, guidValue2, guidValue3);
				base.SetNextRecords(GenerateEnumerator(termSetWithAllTerms, parentInternalId, nullableInt32Value, guidValue));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(23438293u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Exception occured: {0}", new object[1] { ex2 });
			}
		}

		private void VerifyRecordValues(Guid? ssaId, Guid? termSetId)
		{
			if (!ssaId.HasValue)
			{
				HandleException(StringResourceManager.GetString(LocStringId.TermStoreLookupEvaluator_SsaNullInput), null, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName, throwException: true);
			}
			if (!termSetId.HasValue)
			{
				HandleException(StringResourceManager.GetString(LocStringId.TermStoreLookupEvaluator_NullTermsetUnexpected), ssaId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName, throwException: true);
			}
		}

		private Guid GetRawPartitionId(Guid? siteSubscriptionId)
		{
			if (siteSubscriptionId.HasValue)
			{
				if (taxonomyPushFeatureEnabled)
				{
					return siteSubscriptionId.Value;
				}
				return currentProxy.GetRawPartitionId(siteSubscriptionId.Value);
			}
			if ((!((SPPersistedObject)(object)currentProxy != (SPPersistedObject)null) || !currentProxy.IsPartitioned) && !((SPPersistedObject)(object)currentProxy == (SPPersistedObject)null))
			{
				return MetadataWebServiceApplicationProxy.DefaultRawPartitionId;
			}
			return Guid.Empty;
		}

		private List<SharedTerm> GetTermSetWithAllTerms(Guid partitionId, Guid termSetId)
		{
			DataAccessManager dam = new DataAccessManager(currentProxy, partitionId);
			if (partitionId != Guid.Empty || !currentProxy.GetIsServiceDataMapEnabled())
			{
				return dam.GetTermSetWithAllTerms(termSetId, includeDeprecated: false, limitMembership: true);
			}
			ULS.SendTraceTag(7353477u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Iterating through all mapped databases to fetch all terms in term sets with ID '{0}'", new object[1] { termSetId });
			List<SharedTerm> terms = new List<SharedTerm>();
			SearchServiceApplication.ExecuteForEachTaxonomyDatabase(currentProxy, delegate(Guid databaseId)
			{
				List<SharedTerm> termSetWithAllTermsForDatabase = dam.GetTermSetWithAllTermsForDatabase(databaseId, termSetId, includeDeprecated: false, limitMembership: true);
				ULS.SendTraceTag(7353478u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Found {0} terms in database '{1}'", new object[2] { termSetWithAllTermsForDatabase.Count, databaseId });
				terms.AddRange(termSetWithAllTermsForDatabase);
				return true;
			});
			ULS.SendTraceTag(7353479u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Found {0} terms across all databases", new object[1] { terms.Count });
			return terms;
		}

		private IEnumerator<IRecord> GenerateEnumerator(IList<SharedTerm> sharedTerms, string parentInternalIdString, int? logicalDictionaryId, Guid? ssaId)
		{
			long totalTermLabels = 0L;
			outLogicalDictionary.NullableInt32Value = logicalDictionaryId;
			foreach (SharedTerm sharedTerm in sharedTerms)
			{
				if (parentInternalIdString != null && !IsSelfOrDescendant(parentInternalIdString, sharedTerm))
				{
					continue;
				}
				if (sharedTerm.Memberships.Count == 1)
				{
					SharedTermMembership value = sharedTerm.Memberships.First().Value;
					Dictionary<string, string> localCustomProperties = value.LocalCustomProperties;
					outCustomProperties.Clear();
					foreach (KeyValuePair<string, string> customProperty in sharedTerm.CustomProperties)
					{
						if (!localCustomProperties.ContainsKey(customProperty.Key))
						{
							outCustomProperties.AddField(customProperty.Key, (IField)(object)StandardFields.GetStandardStringField(customProperty.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
						}
					}
					foreach (KeyValuePair<string, string> item in localCustomProperties)
					{
						outCustomProperties.AddField(item.Key, (IField)(object)StandardFields.GetStandardStringField(item.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
					}
					outIsAvailableForTagging.BooleanValue = value.IsAvailableForTagging;
					outTerm.GuidValue = sharedTerm.UniqueId;
					outTenant.GuidValue = sharedTerm.PartitionId;
					bool sizeLimitReached = false;
					totalTermLabels += sharedTerm.DefaultLabels.Count + sharedTerm.NonDefaultLabels.Count;
					foreach (KeyValuePair<int, string> defLabel in sharedTerm.DefaultLabels)
					{
						if (!CheckTentantSizeLimit(sharedTerm.PartitionId, ssaId) && ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.SizeLimit > 0)
						{
							sizeLimitReached = true;
							break;
						}
						IUpdateableStringField obj = outLabel;
						KeyValuePair<int, string> keyValuePair = defLabel;
						obj.StringValue = keyValuePair.Value;
						IUpdateableInt32Field obj2 = outLCID;
						KeyValuePair<int, string> keyValuePair2 = defLabel;
						obj2.Int32Value = keyValuePair2.Key;
						outIsDefault.BooleanValue = true;
						recordsProduced++;
						yield return (IRecord)(object)holder;
					}
					foreach (KeyValuePair<int, List<string>> nonDefLabelsForLanguage in sharedTerm.NonDefaultLabels)
					{
						if (sizeLimitReached)
						{
							break;
						}
						KeyValuePair<int, List<string>> keyValuePair3 = nonDefLabelsForLanguage;
						foreach (string nonDefLabel in keyValuePair3.Value)
						{
							if (((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.SizeLimit > 0 && !CheckTentantSizeLimit(sharedTerm.PartitionId, ssaId))
							{
								sizeLimitReached = true;
								break;
							}
							outLabel.StringValue = nonDefLabel;
							IUpdateableInt32Field obj3 = outLCID;
							KeyValuePair<int, List<string>> keyValuePair4 = nonDefLabelsForLanguage;
							obj3.Int32Value = keyValuePair4.Key;
							outIsDefault.BooleanValue = false;
							recordsProduced++;
							yield return (IRecord)(object)holder;
						}
					}
				}
				else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2220165u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "{0} : Term {1} is ignored because it is a member of multiple termsets (not fixed yet)", new object[2] { ComponentName, sharedTerm.UniqueId });
				}
			}
			long totalTermsOutput = tenantsDictionaryTermCount.Values.Sum();
			UpdatePerformanceCounters(totalTermsOutput);
			if (correlationForUls != Guid.Empty)
			{
				ULS.CorrelationStart(correlationForUls);
			}
			ULSEvent.eventLinguisticsTermStoreLookupCompleted.Send(ULS.LogSourceName, ssaId ?? Guid.Empty, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName, totalTermLabels, (long)tenantsDictionaryTermCount.Count, totalTermsOutput);
			ULSEvent.eventLinguisticsTermStoreLookupCompletedMonitoring.Send(ULS.LogSourceName, ssaId ?? Guid.Empty, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.CorrelationId, ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName, totalTermLabels, (long)tenantsDictionaryTermCount.Count, totalTermsOutput);
			if (correlationForUls != Guid.Empty)
			{
				ULS.CorrelationEnd();
			}
		}

		private static bool IsSelfOrDescendant(string termInternalIdString, SharedTerm candidate)
		{
			if (candidate.Memberships.Count != 1)
			{
				return false;
			}
			string idPath = candidate.Memberships.First().Value.IdPath;
			string[] source = idPath.Split("\\".ToCharArray());
			if (source.Contains(termInternalIdString))
			{
				return true;
			}
			return false;
		}

		private static int FindInternalId(List<SharedTerm> sharedTerms, Guid termId)
		{
			foreach (SharedTerm sharedTerm in sharedTerms)
			{
				if (sharedTerm.UniqueId == termId)
				{
					return sharedTerm.Id;
				}
			}
			return -1;
		}

		private static MetadataWebServiceApplicationProxy FindMMAProxy(Guid searchServiceApplicationId, string correlationId, string dictionaryName)
		{
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Invalid comparison between Unknown and I4
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			SearchServiceApplication searchServiceApplication = null;
			foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				searchServiceApplication = item as SearchServiceApplication;
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && ((SPPersistedObject)searchServiceApplication).Id == searchServiceApplicationId)
				{
					break;
				}
			}
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				HandleException(StringResourceManager.GetString(LocStringId.TermStoreLookupEvaluator_UnableToLocateSsa), searchServiceApplicationId, correlationId, dictionaryName, throwException: true);
			}
			SPObjectStatus managedMetaDataServiceStatus = searchServiceApplication.GetManagedMetaDataServiceStatus();
			if ((int)managedMetaDataServiceStatus != 0)
			{
				string text = (((int)managedMetaDataServiceStatus == 1) ? "Managed Metadata Service has not been provisioned." : string.Format(CultureInfo.CurrentCulture, "Managed Metadata Service has a status of :{0}", new object[1] { managedMetaDataServiceStatus }));
				ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, correlationId, searchServiceApplicationId, ((object)(Components)6).ToString(), dictionaryName, text);
				ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, correlationId, searchServiceApplicationId, ((object)(Components)6).ToString(), dictionaryName, text);
				throw new EvaluationException(text);
			}
			try
			{
				return searchServiceApplication.FindDefaultMMAProxy();
			}
			catch (InvalidOperationException ex)
			{
				string text2 = ex.ToString();
				ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, correlationId, searchServiceApplicationId, dictionaryName, ((object)(Components)6).ToString(), text2);
				ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, correlationId, searchServiceApplicationId, dictionaryName, ((object)(Components)6).ToString(), text2);
				throw new EvaluationException(text2);
			}
		}

		private static void HandleException(string errorMessage, Guid? applicationId, string correlationId, string dictionaryName, bool throwException)
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			applicationId = applicationId ?? Guid.Empty;
			ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, correlationId, applicationId.Value, dictionaryName, ((object)(Components)6).ToString(), errorMessage);
			ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, correlationId, applicationId.Value, dictionaryName, ((object)(Components)6).ToString(), errorMessage);
			if (throwException)
			{
				throw new EvaluationException(errorMessage);
			}
		}

		private bool CheckTentantSizeLimit(Guid tenantId, Guid? ssaId)
		{
			ssaId = ssaId ?? Guid.Empty;
			int value = prevTermCount;
			if (tenantId == prevTenantId || tenantsDictionaryTermCount.TryGetValue(tenantId, out value))
			{
				prevTenantId = tenantId;
				if (value >= ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.SizeLimit)
				{
					if (tenantsDictionaryTermCount[tenantId] != ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.SizeLimit + 1)
					{
						ULS.SendTraceTag(2393376u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, "{0} : Tenant {1} has reached the maximum number of terms for dictionary {2}. Maximum number of terms allowed {3}. No more terms will be added for this tenant.", new object[4]
						{
							ComponentName,
							tenantId,
							((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.DictionaryName,
							((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.SizeLimit
						});
					}
					tenantsDictionaryTermCount[tenantId] = (prevTermCount = ((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.SizeLimit + 1);
					return false;
				}
				tenantsDictionaryTermCount[tenantId] = (prevTermCount = value + 1);
			}
			else
			{
				tenantsDictionaryTermCount.Add(tenantId, 1);
				prevTenantId = tenantId;
				prevTermCount = 1;
			}
			return true;
		}

		private void UpdatePerformanceCounters(long count)
		{
			switch (((RecordProducerBase<TermStoreLookupOperator>)(object)this).Operator.TermSetDictionaryType)
			{
			case TermStoreLookupOperator.DicionaryType.CompanyInclusionDictionary:
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.CompanyInclusionDictionaryTerms, count);
				break;
			case TermStoreLookupOperator.DicionaryType.CompanyExclusionDictionary:
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.CompanyExclusionDictionaryTerms, count);
				break;
			case TermStoreLookupOperator.DicionaryType.SpellingInclusionDictionary:
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingInclusionDictionaryTerms, count);
				break;
			case TermStoreLookupOperator.DicionaryType.SpellingExclusionDictionary:
				ULS.PerfmonInstanceIncrement(PerformanceCounters.PerfCounterInstance, (PCIDBase)(object)PCID.QuerySpellingExclusionDictionaryTerms, count);
				break;
			}
		}
	}

	private static readonly string ComponentName = typeof(TermStoreLookupEvaluator).Name;

	protected override IRecordProducer GetProducer(TermStoreLookupOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new TermStoreLookupProducer(op);
	}
}
