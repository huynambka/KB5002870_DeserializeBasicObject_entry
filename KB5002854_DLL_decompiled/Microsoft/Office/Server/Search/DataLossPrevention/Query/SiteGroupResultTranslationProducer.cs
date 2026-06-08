using System;
using System.Collections.Generic;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

internal class SiteGroupResultTranslationProducer : TransformationBasedProducer<SiteGroupResultTranslationOperator>
{
	private int otherPosition = -1;

	private int partitionIdPosition = -1;

	private Guid tenantId = Guid.Empty;

	protected override void Initialize(TransformationHandler handler)
	{
		otherPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<SiteGroupResultTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<SiteGroupResultTranslationOperator>)(object)this).Operator.OtherFieldName, true);
		partitionIdPosition = DLPUtilities.GetFieldPosition(((RecordProducerBase<SiteGroupResultTranslationOperator>)(object)this).InputProperties.RecordSetType.RecordType, ((RecordProducerBase<SiteGroupResultTranslationOperator>)(object)this).Operator.PartitionIdFieldName, true);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		if (record == null)
		{
			throw new ArgumentNullException("record");
		}
		tenantId = DLPUtilities.GetTenantIdFromRecord(record, partitionIdPosition, true);
		IField obj = ((IFieldTuple)record)[otherPosition];
		IUpdateableBucketField val = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
		IStringField siteTemplateField = null;
		IUpdateableListField<string> siteGroupField = null;
		bool flag = false;
		bool flag2 = false;
		if (val != null)
		{
			for (int i = 0; i < ((IBucketField)val).FieldCount; i++)
			{
				if (flag && flag2)
				{
					break;
				}
				string text = ((IBucketField)val).Name(i);
				if (string.Equals(text, "SiteTemplate", StringComparison.OrdinalIgnoreCase))
				{
					IField obj2 = ((IBucketField)val)[text];
					siteTemplateField = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
					flag2 = true;
				}
				else if (string.Equals(text, "SiteGroup", StringComparison.OrdinalIgnoreCase))
				{
					siteGroupField = ((IBucketField)val)[text] as IUpdateableListField<string>;
					flag = true;
				}
			}
			if (flag && flag2)
			{
				PerformTranslation(siteTemplateField, siteGroupField);
			}
			else if (flag)
			{
				ULS.SendTraceTag(19175388u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "SiteGroupResultTranslationProducer.ProcessRecordCore :: tenantId={0}; Found SiteGroup select property but SiteTemplate property does not exist. Give up.", new object[1] { tenantId });
			}
		}
		else
		{
			ULS.SendTraceTag(18409090u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, "SiteGroupResultTranslationProducer.ProcessRecordCore :: tenantId={0}; The 'Other' field in the record was null, so we cannot do any SiteGroup result-set translation.", new object[1] { tenantId });
		}
		base.SetNextRecord();
	}

	private void PerformTranslation(IStringField siteTemplateField, IUpdateableListField<string> siteGroupField)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["TenantId"] = tenantId;
		if (siteTemplateField == null || ((IField)siteTemplateField).Value == null)
		{
			ULS.SendTraceTag(18409092u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "Site template field was not a valid field: {0} [LogData:{1}]", new object[2]
			{
				(siteTemplateField == null) ? "siteTemplateField is null" : "siteTemplateField.Value is null",
				DLPUtilities.SerializeLogData(dictionary)
			});
		}
		else if (siteGroupField == null)
		{
			ULS.SendTraceTag(18409093u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "Site group field was not IUpdateableListField<string>. [{0}]", new object[1] { DLPUtilities.SerializeLogData(dictionary) });
		}
		else
		{
			IList<string> list = SiteGroupTranslator.SiteGroups(((IField)siteTemplateField).Value.ToString());
			siteGroupField.List = list;
		}
	}
}
