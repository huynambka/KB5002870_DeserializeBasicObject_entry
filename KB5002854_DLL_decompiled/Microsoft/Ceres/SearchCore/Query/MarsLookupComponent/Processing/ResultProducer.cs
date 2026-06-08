using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class ResultProducer
{
	private IUpdateableRecord resultOutputHolder;

	private IUpdateableField[] resultHolderFields;

	private IUpdateableDoubleField rankField;

	private IUpdateableInt64Field docIdField;

	private IUpdateableBucketField otherField;

	private bool useOtherField;

	private int[] fieldMappings;

	private QueryResult results;

	private int index;

	private int opCount;

	private string[] extraFieldNames;

	private IUpdateableField[] extraFields;

	private ITypeDescriptor[] extraFieldTypes;

	internal IUpdateableRecord Holder => resultOutputHolder;

	internal void Initialize(IRecordTypeDescriptor resultOutputType)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		resultHolderFields = (IUpdateableField[])(object)new IUpdateableField[resultOutputType.Count];
		useOtherField = resultOutputType.Contains(MarsLookupUtils.ResultOtherFieldName);
		fieldMappings = new int[resultOutputType.Count - (useOtherField ? 3 : 2)];
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(resultOutputType);
		resultOutputHolder = val.CreateUpdatableRecord();
		resultHolderFields = ((IEnumerable)resultOutputHolder).Cast<IUpdateableField>().ToArray();
		int i = 0;
		int num = 0;
		for (; i < resultOutputType.Count; i++)
		{
			if (resultOutputType[i].Name.Equals(MarsLookupUtils.ResultRankFieldName))
			{
				rankField = (IUpdateableDoubleField)resultOutputHolder[i];
				continue;
			}
			if (resultOutputType[i].Name.Equals(MarsLookupUtils.ResultDocIdFieldName))
			{
				docIdField = (IUpdateableInt64Field)resultOutputHolder[i];
				continue;
			}
			if (resultOutputType[i].Name.Equals(MarsLookupUtils.ResultOtherFieldName))
			{
				otherField = (IUpdateableBucketField)resultOutputHolder[i];
				continue;
			}
			fieldMappings[num++] = i;
			resultHolderFields[i] = resultOutputHolder[i];
		}
	}

	internal void InitQueryResult(QueryResult newResults, int newOpCount, IList<FieldSpec> completeFieldSpecs)
	{
		results = newResults;
		opCount = newOpCount;
		index = 0;
		if (useOtherField)
		{
			otherField.Clear();
		}
		if (completeFieldSpecs != null)
		{
			extraFields = (IUpdateableField[])(object)new IUpdateableField[completeFieldSpecs.Count - opCount];
			extraFieldNames = new string[completeFieldSpecs.Count - opCount];
			extraFieldTypes = (ITypeDescriptor[])(object)new ITypeDescriptor[completeFieldSpecs.Count - opCount];
			for (int i = opCount; i < completeFieldSpecs.Count; i++)
			{
				ITypeDescriptor val = completeFieldSpecs[i].FindFieldTypeDescriptor();
				extraFields[i - opCount] = FieldImplRegistry.Singleton.StandardImplementation(val).CreateField();
				extraFieldNames[i - opCount] = completeFieldSpecs[i].ResultName;
				extraFieldTypes[i - opCount] = val;
			}
		}
	}

	internal void ProduceNextResult(List<List<int>> queryFieldSpecsToCompleteFieldSpecsMapping, bool requestSortBlob = false, bool requestCollapseValues = false)
	{
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		//IL_023c: Expected O, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		if (index == results.ReturnedResults)
		{
			return;
		}
		rankField.DoubleValue = results.Ranks[index];
		docIdField.Int64Value = results.DocIds[index];
		if ((results.FieldResults != null || requestSortBlob) && useOtherField)
		{
			otherField.Clear();
		}
		if (results.FieldResults != null)
		{
			int num3 = 0;
			foreach (IFieldResultsReader fieldResult in results.FieldResults)
			{
				if (num3 >= queryFieldSpecsToCompleteFieldSpecsMapping.Count)
				{
					ULS.SendTraceTag(19694612u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, $"Index system returned more fields than requested, skipping {results.FieldResults.Count - queryFieldSpecsToCompleteFieldSpecsMapping.Count} fields");
					break;
				}
				foreach (int item in queryFieldSpecsToCompleteFieldSpecsMapping[num3])
				{
					try
					{
						IUpdateableField val = ((item < opCount) ? resultHolderFields[fieldMappings[item]] : extraFields[item - opCount]);
						if (MarsLookupUtils.CollapsingStatusFieldName == fieldResult.Name)
						{
							((IUpdateableInt64Field)val).Int64Value = (results.CollapsingStatuses[index] ? 1 : 0);
						}
						else
						{
							try
							{
								fieldResult.TransferValueToField(index, val);
							}
							catch (IndexOutOfRangeException)
							{
								val.Value = null;
								num++;
							}
						}
						if (item >= opCount)
						{
							otherField.AddField(extraFieldNames[item - opCount], (IField)(object)extraFields[item - opCount], extraFieldTypes[item - opCount]);
						}
					}
					catch (IndexOutOfRangeException)
					{
						num++;
						num2++;
					}
				}
				num3++;
			}
		}
		if (requestSortBlob)
		{
			IUpdateableStringField val2 = (IUpdateableStringField)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.StringType).CreateField();
			IUpdateableStringField val3 = val2;
			val3 = val2;
			val3.StringValue = Convert.ToBase64String(results.SortBlobData[index]);
			if (otherField.SetField(MarsLookupUtils.ResultInternalSortBlobFieldName, (IField)(object)val3, (ITypeDescriptor)(object)BuiltInTypes.StringType) != null)
			{
				ULS.SendTraceTag(22361028u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, $"Conflict on fieldname {MarsLookupUtils.ResultInternalSortBlobFieldName}. Overriding with internal value since it is explicityly requested.");
			}
		}
		if (requestCollapseValues)
		{
			ICollapseValues collapseValues = results.CollapseValues[index];
			IUpdateableStringField val4 = (IUpdateableStringField)FieldImplRegistry.Singleton.StandardImplementation((ITypeDescriptor)(object)BuiltInTypes.StringType).CreateField();
			val4.StringValue = ConvertCollapseValuesToString(collapseValues);
			if (otherField.SetField(MarsLookupUtils.ResultInternalCollapseValueFieldName, (IField)(object)val4, (ITypeDescriptor)(object)BuiltInTypes.BlobType) != null)
			{
				ULS.SendTraceTag(22152836u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, $"Conflict on fieldname {MarsLookupUtils.ResultInternalCollapseValueFieldName}. Overriding with internal value since it is explicityly requested.");
			}
		}
		if (num > 0)
		{
			ULS.SendTraceTag(17368151u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, $"Unable to transfer one or more fields. DocId:{docIdField.Int64Value}, Missed Fields:{num}, Invalid mappings:{num2}");
		}
		index++;
	}

	private string ConvertCollapseValuesToString(ICollapseValues collapseValues)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < collapseValues.Values.Count; i++)
		{
			stringBuilder.Append(string.Format("{0}::{1}", "C", collapseValues.Values[i].CollSpecIndex));
			for (int j = 0; j < collapseValues.Values[i].Entries.Count; j++)
			{
				stringBuilder.Append("<<");
				stringBuilder.Append(string.Format("{0}::{1},", "I", collapseValues.Values[i].Entries[j].Intvalue));
				stringBuilder.Append(string.Format("{0}::{1},", "P", collapseValues.Values[i].Entries[j].Prop));
				stringBuilder.Append(string.Format("{0}::{1}", "V", collapseValues.Values[i].Entries[j].Value));
			}
			if (i + 1 < collapseValues.Values.Count)
			{
				stringBuilder.Append(";;");
			}
		}
		return stringBuilder.ToString();
	}
}
