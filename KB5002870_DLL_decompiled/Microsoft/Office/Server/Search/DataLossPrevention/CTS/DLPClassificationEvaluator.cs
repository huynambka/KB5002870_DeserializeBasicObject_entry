using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.Compliance.DLP;
using Microsoft.Office.CompliancePolicy.Classification;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

internal class DLPClassificationEvaluator : ProducerEvaluator<DLPClassificationOperator>
{
	internal class DLPClassificationProducer : DLPClassificationProducerBase
	{
		private const string SiteCollectionIdFieldName = "sitecollectionid";

		private const string DocumentCreatedByFieldName = "CreatedBy";

		private const string DocumentCreatedTimeFieldName = "Created";

		private const string DocumentLastModifiedByFieldName = "ModifiedBy";

		private const string DocumentLastModifiedTimeFieldName = "LastModifiedTime";

		private const string DocumentName = "Filename";

		private const string DocumentLastModified = "ModifiedBy";

		private const string Label = "ComplianceTag";

		private const string LabelNameKey = "tagName";

		private const char ClassificationResultDelimiter = ',';

		private const char ClassificationPropertyDelimiter = ':';

		private const int ElapsedTimeLoggingThreshold = 100;

		private static readonly Guid MSOTenantIdAccessKillSwitch = new Guid("8896fd08-9849-4c75-9f7f-e08eb41ddccf");

		private static readonly string SearchVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;

		private Stopwatch sw;

		private FASTClassificationItem classificationItem;

		private int pathPosition = -1;

		private int tenantIdPosition = -1;

		internal DLPClassificationProducer(ClassificationConfiguration classificationConfiguration)
			: base(classificationConfiguration)
		{
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			pathPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.PathField, throwOnFailure: true);
			tenantIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.TenantIdField, throwOnFailure: true);
			sw = new Stopwatch();
			classificationItem = new FASTClassificationItem(DLPClassificationProducerBase.ruleStore, (IDLPClassificationOperator)(object)((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Expected O, but got Unknown
			//IL_0779: Unknown result type (might be due to invalid IL or missing references)
			//IL_0780: Expected O, but got Unknown
			//IL_080a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0814: Expected O, but got Unknown
			//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ac: Expected O, but got Unknown
			//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ea: Expected O, but got Unknown
			//IL_0b11: Unknown result type (might be due to invalid IL or missing references)
			//IL_0b18: Expected O, but got Unknown
			//IL_0acc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ad3: Expected O, but got Unknown
			//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a9: Expected O, but got Unknown
			//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0a14: Expected O, but got Unknown
			AbortCallback val = null;
			string text = null;
			if (record == null)
			{
				throw new ArgumentNullException("record");
			}
			IField val2 = ((IFieldTuple)record)[pathPosition];
			if (val2 != null)
			{
				text = val2.Value as string;
			}
			if (string.IsNullOrEmpty(text))
			{
				((TransformationBasedProducer<DLPClassificationOperator>)this).SetNextRecord();
				return;
			}
			bool? recordFieldValue = DLPUtilities.GetRecordFieldValue<bool?>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.IsDocumentFieldName);
			if (recordFieldValue.HasValue && !recordFieldValue.Value)
			{
				ULS.SendTraceTag(18490777u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Skip Classification because the record is not a document.");
				((TransformationBasedProducer<DLPClassificationOperator>)this).SetNextRecord();
				return;
			}
			Guid tenantIdFromRecord = DLPUtilities.GetTenantIdFromRecord(record, tenantIdPosition, throwOnFailure: true);
			string scenarioName = string.Format(CultureInfo.InvariantCulture, "DLP.Operator.CTS.Classify [Correlation:{0}]", new object[1] { ULS.CorrelationGet() });
			uint startTag = TaggingUtilities.ReserveTag(18405583u);
			uint successTag = TaggingUtilities.ReserveTag(18405584u);
			uint unexpectedFailureTag = TaggingUtilities.ReserveTag(18405585u);
			Guid siteSubscriptionID = tenantIdFromRecord;
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, string.Empty, siteSubscriptionID, null, null, (SPLogType)1);
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			Guid? guid = null;
			IField recordField = DLPUtilities.GetRecordField(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.ContentBucketField, throwOnFailure: false);
			IBucketField val3 = (IBucketField)(object)((recordField is IBucketField) ? recordField : null);
			if (val3 != null)
			{
				guid = DLPUtilities.GetBucketFieldValue<Guid?>(val3, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.UniqueIdField);
			}
			long characterProcessingLimit = ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.CharacterProcessingLimit;
			dictionary["SiteSubscriptionId"] = tenantIdFromRecord;
			dictionary["Path"] = text;
			dictionary["UniqueId"] = (guid.HasValue ? guid.Value : Guid.Empty);
			dictionary["CharacterProcessingLimit"] = characterProcessingLimit;
			try
			{
				sw.Restart();
				Guid guid2 = (SPKillSwitch.IsActivated(MSOTenantIdAccessKillSwitch, "8/11/2017", "Kill Switch for Mso TenantId Access") ? tenantIdFromRecord : DLPUtilities.GetMsoTenantId(tenantIdFromRecord, ClassificationConstants.OobPackageId));
				ClassificationService classificationService = GetClassificationService(guid2);
				FASTClassificationItem obj = classificationItem;
				FASTClassificationStoreBase obj2 = DLPClassificationProducerBase.ruleStore;
				IRecord holder = ((RecordProducerBase<DLPClassificationOperator>)(object)this).OutputProperties.Holder;
				string text2 = text;
				if (val == null)
				{
					val = (AbortCallback)(() => ((RecordProducerBase<DLPClassificationOperator>)(object)this).Aborted);
				}
				obj.Reset(obj2, tenantIdFromRecord, guid2, holder, text2, true, val);
				bool flag = classificationService.Classify((IClassificationItem)classificationItem);
				bool flag2 = false;
				if (DLPUtilities.ShouldSaveClassificationContext(tenantIdFromRecord))
				{
					IEnumerable<KeyValuePair<string, string>> offsetStrings = classificationItem.OffsetStrings;
					if (offsetStrings != null)
					{
						IEnumerable<ClassificationContext> classificationContextObjects = DLPUtilities.GetClassificationContextObjects(offsetStrings, classificationItem.TextReader, tenantIdFromRecord);
						classificationItem.SetClassificationContextProperty(classificationContextObjects);
						flag2 = true;
					}
				}
				sw.Stop();
				dictionary["ItemClassified"] = flag;
				dictionary["ResultCount"] = classificationItem.ResultCount;
				dictionary["TimeSpent"] = sw.ElapsedMilliseconds;
				dictionary["IsExcelAlternateFeedUsed"] = classificationItem.IsExcelAlternateFeedUsed;
				dictionary["CharactersProcessed"] = classificationItem.CharactersProcessed;
				dictionary["TotalContentLength"] = classificationItem.ContentLength;
				dictionary["ProcessingAborted"] = classificationItem.ProcessingAborted;
				dictionary["ClassificationResults"] = classificationItem.ClassificationResults;
				dictionary["MergeCount"] = classificationItem.MergeCount;
				dictionary["ContextSaved"] = flag2;
				if (Flighting.IsFeatureEnabled("IPDlpSearchClassificationLogging", guid2))
				{
					ULS.SendTraceTag(18405586u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPClassificationEvaluator.ProcessRecordCore :: tenantId={0}; path={1}; classified={2}; results={3}; ms={4}; excelAlternateFeed={5}; charactersProcessed={6}; totalContentLength={7}; aborted={8}; classificationHits={9}; merges={10}; UniqueId={11}", new object[12]
					{
						guid2,
						text,
						flag,
						classificationItem.ResultCount,
						sw.ElapsedMilliseconds,
						classificationItem.IsExcelAlternateFeedUsed,
						classificationItem.CharactersProcessed,
						classificationItem.ContentLength,
						classificationItem.ProcessingAborted,
						classificationItem.ClassificationResults,
						classificationItem.MergeCount,
						guid.HasValue ? guid.Value : Guid.Empty
					});
				}
				if (classificationItem.ResultCount > 0 || sw.ElapsedMilliseconds >= 100)
				{
					if (!Flighting.IsFeatureEnabled("IPDlpSearchClassificationLogging", guid2))
					{
						ULS.SendTraceTag(18405586u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPClassificationEvaluator.ProcessRecordCore :: tenantId={0}; path={1}; classified={2}; results={3}; ms={4}; excelAlternateFeed={5}; charactersProcessed={6}; totalContentLength={7}; aborted={8}; classificationHits={9}; merges={10}; UniqueId={11}", new object[12]
						{
							guid2,
							text,
							flag,
							classificationItem.ResultCount,
							sw.ElapsedMilliseconds,
							classificationItem.IsExcelAlternateFeedUsed,
							classificationItem.CharactersProcessed,
							classificationItem.ContentLength,
							classificationItem.ProcessingAborted,
							classificationItem.ClassificationResults,
							classificationItem.MergeCount,
							guid.HasValue ? guid.Value : Guid.Empty
						});
					}
					if (Flighting.IsFeatureEnabled("IPClassificationSLAPILogging", TimeSpan.FromHours(1.0)) && classificationItem.ResultCount > 0)
					{
						Guid guid3 = DLPUtilities.GetRecordFieldValue<Guid?>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, "sitecollectionid") ?? Guid.Empty;
						Guid guid4 = (guid.HasValue ? guid.Value : Guid.Empty);
						string recordFieldValue2 = DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.FileExtensionField);
						string recordFieldValue3 = DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, "CreatedBy");
						DateTime dateTime = DateTime.MinValue;
						DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, "ModifiedBy");
						DateTime dateTime2 = DLPUtilities.GetRecordFieldValue<DateTime?>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, "LastModifiedTime") ?? DateTime.MinValue;
						string recordFieldValue4 = DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, "Filename");
						string recordFieldValue5 = DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, "ModifiedBy");
						string value = string.Empty;
						IField recordField2 = DLPUtilities.GetRecordField(record, ((RecordProducerBase<DLPClassificationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<DLPClassificationOperator>)(object)this).Operator.ManagedPropertiesField, throwOnFailure: false);
						IBucketField val4 = (IBucketField)(object)((recordField2 is IBucketField) ? recordField2 : null);
						if (val4 != null)
						{
							dateTime = DLPUtilities.GetBucketFieldValue<DateTime?>(val4, "Created") ?? DateTime.MinValue;
							value = DLPUtilities.GetBucketFieldValue<string>(val4, "ComplianceTag") ?? string.Empty;
						}
						ComplianceDLPSharePointAuditRecord val5 = new ComplianceDLPSharePointAuditRecord();
						((BaseAuditRecord)val5).Id = Guid.NewGuid();
						((BaseAuditRecord)val5).RecordType = (AuditLogRecordType)11;
						((BaseAuditRecord)val5).CreationTime = DateTime.UtcNow;
						((BaseAuditRecord)val5).Operation = "DlpClassifiction";
						((BaseAuditRecord)val5).OrganizationId = guid2;
						((BaseAuditRecord)val5).UserType = (UserType)4;
						((BaseAuditRecord)val5).UserKey = "DLPClassification";
						((AuditRecord)val5).ObjectId = Guid.Empty.ToString();
						((AuditRecord)val5).UserId = Guid.Empty.ToString();
						((BaseAuditRecord)val5).Purpose = (PurposeType)1;
						val5.SharePointMetaData = new SharePointMetaDataInfo();
						val5.SharePointMetaData.ItemCreationTime = dateTime;
						val5.SharePointMetaData.SiteCollectionGuid = guid3;
						val5.SharePointMetaData.FileOwner = recordFieldValue3;
						val5.SharePointMetaData.FilePathUrl = text;
						val5.SharePointMetaData.UniqueID = guid4;
						val5.SharePointMetaData.ItemLastModifiedTime = dateTime2;
						val5.SharePointMetaData.FileName = recordFieldValue4;
						val5.SharePointMetaData.From = recordFieldValue5;
						((ComplianceDLPBaseAuditRecord)val5).PolicyDetails = new List<PolicyMatchInfo>
						{
							new PolicyMatchInfo()
						};
						((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].PolicyId = Guid.Empty;
						((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules = new List<RuleMatchInfo>
						{
							new RuleMatchInfo()
						};
						((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].RuleId = Guid.Empty;
						string[] array = classificationItem.ClassificationResults.Split(',');
						if (array != null)
						{
							string[] array2 = array;
							foreach (string text3 in array2)
							{
								string[] array3 = text3.Split(':');
								if (array3.Length == 3 && Guid.TryParse(array3[0], out var result) && int.TryParse(array3[1], out var result2) && int.TryParse(array3[2], out var result3))
								{
									SensitiveInformationInfo val6 = new SensitiveInformationInfo();
									val6.SensitiveType = result;
									val6.Count = result2;
									val6.Confidence = result3;
									if (((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched == null)
									{
										((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched = new ConditionMatchInfo();
										((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched.SensitiveInformation = new List<SensitiveInformationInfo>();
									}
									((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched.SensitiveInformation.Add(val6);
								}
							}
						}
						if (!string.IsNullOrWhiteSpace(value))
						{
							if (((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched.OtherConditions == null)
							{
								((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched.OtherConditions = new List<NameValuePair>();
							}
							NameValuePair val7 = new NameValuePair();
							val7.Name = "tagName";
							val7.Value = value;
							((ComplianceDLPBaseAuditRecord)val5).PolicyDetails[0].Rules[0].ConditionsMatched.OtherConditions.Add(val7);
						}
						RecordSerializer val8 = new RecordSerializer();
						string value2;
						try
						{
							value2 = val8.Write((BaseAuditRecord)(object)val5);
						}
						finally
						{
							((IDisposable)val8)?.Dispose();
						}
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						dictionary2["SearchVersion"] = SearchVersion;
						dictionary2["TenantId"] = guid2;
						dictionary2["SiteCollectionId"] = guid3;
						dictionary2["DocumentUniqueId"] = guid4;
						dictionary2["DocumentFileExtension"] = recordFieldValue2;
						dictionary2["DocumentCreatedTime"] = dateTime;
						dictionary2["DocumentLastModifiedTime"] = dateTime2;
						dictionary2["IsClassified"] = flag;
						dictionary2["IsProcessingAborted"] = classificationItem.ProcessingAborted;
						dictionary2["ProcessingTimeInMilliseconds"] = sw.ElapsedMilliseconds;
						dictionary2["ContentLength"] = classificationItem.ContentLength;
						dictionary2["CharactersProcessed"] = classificationItem.CharactersProcessed;
						dictionary2["ResultCount"] = classificationItem.ResultCount;
						dictionary2["ClassificationResults"] = classificationItem.ClassificationResults;
						dictionary2["SerializedData"] = value2;
						SPSimpleUsageEventLog.WriteLog("DLPClassificationResultLog", dictionary2);
					}
				}
				((TransformationBasedProducer<DLPClassificationOperator>)this).SetNextRecord();
				if (classificationItem.ProcessingAborted)
				{
					ULS.SendTraceTag(18409042u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "DLPClassificationEvaluator.ProcessRecordCore :: Processing has been aborted :: tenantId={0}; path={1}; ms={2}; charactersProcessed={3}; totalContentLength={4};", new object[5] { guid2, text, sw.ElapsedMilliseconds, classificationItem.CharactersProcessed, classificationItem.ContentLength });
					if (classificationItem.CharactersProcessed >= characterProcessingLimit)
					{
						DLPUtilities.LogExpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405588u), "Character process limit was reached.", dictionary);
					}
					else
					{
						DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405589u), "Classification was aborted.", dictionary);
					}
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (ThreadAbortException ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18405590u), ex);
			}
			catch (OutOfMemoryException ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18405591u), ex2);
				throw;
			}
			catch (COMException value3)
			{
				dictionary["COMException"] = value3;
				((TransformationBasedProducer<DLPClassificationOperator>)this).SetNextRecord();
				DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(19695059u), "Classification Engine throw exception", dictionary);
			}
			catch (Exception value4)
			{
				dictionary["Exception"] = value4;
				((TransformationBasedProducer<DLPClassificationOperator>)this).SetNextRecord();
				DLPUtilities.LogUnexpectedFailure(sPReliabilityMonitor, TaggingUtilities.ReserveTag(18405592u), "Classification failed with exception", dictionary);
			}
			finally
			{
				try
				{
					classificationItem.ReleaseObjects();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(19964234u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "Release classification item resources throw exception: {0}", new object[1] { ex3 });
				}
			}
		}
	}

	protected override IRecordProducer GetProducer(DLPClassificationOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		if (op == null)
		{
			throw new ArgumentNullException("op");
		}
		try
		{
			ULS.SendTraceTag(18359839u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPClassificationEvaluator.GetProducer :: Using Operator :: {0}", new object[1] { op });
			return (IRecordProducer)(object)new DLPClassificationProducer(op.ClassificationConfiguration);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(18359840u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "Exception in DLPClassificationEvaluator.GetProducer :: {0}", new object[1] { ex3 });
		}
		return null;
	}
}
