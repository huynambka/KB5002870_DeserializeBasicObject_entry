using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Compliance.Policy.DLP.XPL.Client;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

internal class DLPExpressLaneClientProducer : SingleOutputProducer<DLPExpressLaneClientOperator>
{
	internal const string ClassificationCountFieldName = "ClassificationCount";

	internal const string ClassificationTypeFieldName = "ClassificationType";

	internal const string ClassificationConfidenceFieldName = "ClassificationConfidence";

	internal const string ContentDbIdFieldName = "ContentDatabaseId";

	internal const string PolicyTagsFieldName = "PolicyTags";

	internal const string ItemUniqueIdFieldName = "UniqueID";

	internal const string ViewableByExernalUsersFieldName = "ViewableByExternalUsers";

	private readonly IDLPExpressLaneClient _expressLaneClient;

	private readonly IClientFASTConfigurationService _configuration;

	private readonly DLPExpressLaneTaskManager _taskManager;

	private readonly DLPExpressLaneClientOperator op;

	public DLPExpressLaneClientProducer(DLPExpressLaneClientOperator op, IExpressLaneClientFactory expressLaneClientFactory)
	{
		this.op = op;
		_expressLaneClient = expressLaneClientFactory.ExpressLaneClientInstance;
		_configuration = expressLaneClientFactory.ConfigurationInstance;
		_taskManager = new DLPExpressLaneTaskManager(expressLaneClientFactory.LoggingInstance, cancelLongRunTasks: true, 1000);
	}

	public override void ProcessRecord(IRecord record)
	{
		if (!DLPExpressLaneClientEvaluator.IsFeatureEnabled())
		{
			base.SetNextRecord(record);
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DLP.Operator.CTS.ExpressLane", TaggingUtilities.ReserveTag(17342872u), TaggingUtilities.ReserveTag(17342873u), TaggingUtilities.ReserveTag(17342874u), (SPLogType)0);
		try
		{
			ProcessRecordInternal(record);
			base.SetNextRecord(record);
			sPReliabilityMonitor.Success();
		}
		catch (DLPExpressLaneException ex)
		{
			base.SetNextRecord(record);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17879041u), ex);
		}
		catch (Exception ex2)
		{
			base.SetNextRecord(record);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17879042u), ex2);
		}
	}

	private void ProcessRecordInternal(IRecord record)
	{
		if (!ShouldSendDataToExpressLane(record))
		{
			return;
		}
		string recordFieldValue = DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.PathFieldName);
		Guid? recordFieldValue2 = DLPUtilities.GetRecordFieldValue<Guid?>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.TenantIdFieldName);
		if (string.IsNullOrEmpty(recordFieldValue))
		{
			throw new DLPExpressLaneInvalidArgumentException("Cannot find record path");
		}
		if (!recordFieldValue2.HasValue)
		{
			throw new DLPExpressLaneInvalidArgumentException("Cannot find subscription id");
		}
		DLPExpressLaneFastClientContext dLPExpressLaneFastClientContext = new DLPExpressLaneFastClientContext(recordFieldValue2.Value, recordFieldValue);
		SPComplianceDocRecord docRecord = GetDocRecord(record, recordFieldValue2, dLPExpressLaneFastClientContext.TenantId);
		ULS.SendTraceTag(17342876u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DLPExpressLaneClientProducer: prepare sending data to web service");
		SendData(dLPExpressLaneFastClientContext, docRecord);
		if (((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).Operator.DebugMode)
		{
			try
			{
				List<SPComplianceDocRecord> list = new List<SPComplianceDocRecord>();
				list.Add(docRecord);
				string text = DocRecordUtils.SerializeDocRecords(list);
				ULS.SendTraceTag(17897542u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "DebugMode Dump:{0}", new object[1] { text });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17897543u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "Dump debug data throw exception: {0}", new object[1] { ex });
			}
		}
	}

	protected override void ReleaseManagedResources()
	{
		((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).ReleaseManagedResources();
		ULS.SendTraceTag(17440777u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Disposing...");
		_expressLaneClient.Dispose();
	}

	private bool ShouldSendDataToExpressLane(IRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		bool? recordFieldValue = DLPUtilities.GetRecordFieldValue<bool?>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.IsDocumentFieldName);
		if (!recordFieldValue.HasValue)
		{
			ULS.SendTraceTag(17949699u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "ShouldSendDataToExpressLane: cannot find IsDocument field, return false");
			return false;
		}
		if (!recordFieldValue.Value)
		{
			ULS.SendTraceTag(17949700u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "ShouldSendDataToExpressLane: return false because the record is not a document");
			return false;
		}
		IUpdateableBucketField managedPropertiesBucketField = GetManagedPropertiesBucketField(record);
		if (managedPropertiesBucketField == null)
		{
			throw new DLPExpressLaneInvalidArgumentException("managedBucketField is null");
		}
		DateTime? recordFieldValue2 = DLPUtilities.GetRecordFieldValue<DateTime?>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.LastModifiedTimeFieldName);
		string[] bucketFieldValueForArray = GetBucketFieldValueForArray<string>(managedPropertiesBucketField, "ClassificationType");
		long[] bucketFieldValueForArray2 = GetBucketFieldValueForArray<long>(managedPropertiesBucketField, "PolicyTags");
		if (!recordFieldValue2.HasValue)
		{
			ULS.SendTraceTag(17342880u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "ShouldSendDataToExpressLane: return false because cannot find Last Modified Time");
			return false;
		}
		int processTimeSpanInSeconds = _configuration.ProcessTimeSpanInSeconds;
		DateTime dateTime = DateTime.UtcNow.AddSeconds(-processTimeSpanInSeconds);
		if (recordFieldValue2.Value < dateTime)
		{
			ULS.SendTraceTag(17342881u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "ShouldSendDataToExpressLane: return false because the document was not modified within {0} seconds hence was skipped by design", new object[1] { processTimeSpanInSeconds });
			return false;
		}
		bool flag = bucketFieldValueForArray != null && bucketFieldValueForArray.Length > 0;
		bool flag2 = bucketFieldValueForArray2 != null && bucketFieldValueForArray2.Length > 0;
		if (flag || flag2)
		{
			ULS.SendTraceTag(17342882u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "ShouldSendDataToExpressLane: return true because there have classification results or policy tags");
			return true;
		}
		ULS.SendTraceTag(17342883u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "ShouldSendDataToExpressLane: return false");
		return false;
	}

	internal void SendData(DLPExpressLaneFastClientContext clientContext, SPComplianceDocRecord itemToSend)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DLPExpressLaneClient.SendData", TaggingUtilities.ReserveTag(17879043u), TaggingUtilities.ReserveTag(17879044u), TaggingUtilities.ReserveTag(17879045u), (SPLogType)0);
		ULS.SendTraceTag(17949701u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Skip sending data to web service because flight is not turned on.");
		try
		{
			X509Certificate2 clientCertificate = _configuration.ClientCertificate;
			if (clientCertificate != null)
			{
				ULS.SendTraceTag(18112797u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)100, "Get client certificate successfully.");
				sPReliabilityMonitor.Success();
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18112798u), "Client certificate returned null.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18112799u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "Getting client certificate thrown exception: {0}.", new object[1] { ex });
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18112800u), ex);
		}
	}

	internal SPComplianceDocRecord GetDocRecord(IRecord record, Guid? subscriptionId, Guid? tenantId)
	{
		IUpdateableBucketField managedPropertiesBucketField = GetManagedPropertiesBucketField(record);
		if (managedPropertiesBucketField == null)
		{
			throw new DLPExpressLaneInvalidArgumentException("managedBucketField is null");
		}
		SPComplianceDocRecord sPComplianceDocRecord = new SPComplianceDocRecord();
		sPComplianceDocRecord.ClassificationConfidence = GetBucketFieldValueForArray<long>(managedPropertiesBucketField, "ClassificationConfidence");
		sPComplianceDocRecord.ClassificationCount = GetBucketFieldValueForArray<long>(managedPropertiesBucketField, "ClassificationCount");
		sPComplianceDocRecord.ClassificationType = GetBucketFieldValueForArray<string>(managedPropertiesBucketField, "ClassificationType");
		sPComplianceDocRecord.ContentClass = DLPUtilities.GetRecordFieldValue<string>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.ContentClassFieldName);
		sPComplianceDocRecord.DatabaseId = DLPUtilities.GetBucketFieldValue<Guid?>((IBucketField)(object)managedPropertiesBucketField, "ContentDatabaseId");
		sPComplianceDocRecord.ItemUniqueId = DLPUtilities.GetBucketFieldValue<Guid?>((IBucketField)(object)managedPropertiesBucketField, "UniqueID");
		sPComplianceDocRecord.LastModifiedTimeUTC = DLPUtilities.GetRecordFieldValue<DateTime?>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.LastModifiedTimeFieldName);
		sPComplianceDocRecord.PolicyTags = GetBucketFieldValueForArray<long>(managedPropertiesBucketField, "PolicyTags");
		sPComplianceDocRecord.SiteId = DLPUtilities.GetRecordFieldValue<Guid?>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.SiteIdFieldName);
		sPComplianceDocRecord.SiteSubscriptionId = subscriptionId;
		sPComplianceDocRecord.TenantId = tenantId;
		sPComplianceDocRecord.WebId = DLPUtilities.GetRecordFieldValue<Guid?>(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.WebIdFieldName);
		sPComplianceDocRecord.ViewableByExternalUsers = DLPUtilities.GetBucketFieldValue<bool>((IBucketField)(object)managedPropertiesBucketField, "ViewableByExternalUsers");
		return sPComplianceDocRecord;
	}

	internal IUpdateableBucketField GetManagedPropertiesBucketField(IRecord record)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		return (IUpdateableBucketField)DLPUtilities.GetRecordField(record, ((RecordProducerBase<DLPExpressLaneClientOperator>)(object)this).InputProperties.RecordSetType.RecordType, op.ManagedPropertiesFieldName, throwOnFailure: true);
	}

	private T[] GetBucketFieldValueForArray<T>(IUpdateableBucketField bucketField, string fieldName)
	{
		if (string.IsNullOrWhiteSpace(fieldName))
		{
			throw new ArgumentException("Parameter fieldName should not be null or empty");
		}
		if (typeof(T) == typeof(long))
		{
			return (T[])(object)GetBucketFieldValueForLongArray(bucketField, fieldName);
		}
		return DLPUtilities.GetBucketFieldValue<ICollection<T>>((IBucketField)(object)bucketField, fieldName)?.ToArray();
	}

	private long[] GetBucketFieldValueForLongArray(IUpdateableBucketField bucket, string fieldName)
	{
		ICollection<long?> bucketFieldValue = DLPUtilities.GetBucketFieldValue<ICollection<long?>>((IBucketField)(object)bucket, fieldName);
		if (bucketFieldValue == null)
		{
			return null;
		}
		long?[] array = bucketFieldValue.ToArray();
		long[] array2 = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = (array[i].HasValue ? array[i].Value : 0);
		}
		return array2;
	}
}
