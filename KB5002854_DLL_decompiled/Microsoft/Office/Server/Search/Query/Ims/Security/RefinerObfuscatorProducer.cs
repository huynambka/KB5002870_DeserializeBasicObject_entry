using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal class RefinerObfuscatorProducer : TransformationBasedProducer<RefinerObfuscatorOperator>
{
	private enum ModeTypes
	{
		Never,
		Always,
		AlwaysIfTrimmersExist,
		AlwaysIfTrimmedResult
	}

	private const int ObfuscateRange = 5;

	private const string RefinerObfuscatedPropertyBag = "IsObfuscated";

	private static string componentName = typeof(RefinerObfuscatorProducer).FullName;

	private IUpdateableRecord holder;

	private int searchAppIdFieldPos;

	private int resultTableCollFieldPos;

	private int trimDataFieldPos;

	private ModeTypes mode;

	private int thresholdPstForRefinerCount;

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		PopulateFields(record, resultTableCollFieldPos);
		if (resultTableCollFieldPos >= 0)
		{
			if (((IFieldTuple)record)[resultTableCollFieldPos] is IResultTableCollectionField resultTableCollectionField && !((IField)resultTableCollectionField).IsNull())
			{
				if (((IField)resultTableCollectionField).Value is ResultTableCollection)
				{
					ResultTableCollection val = (ResultTableCollection)((IField)resultTableCollectionField).Value;
					bool flag = ModifyResultTableColl(val, record);
					if (val.Exists((ResultType)32))
					{
						val[(ResultType)32].Properties["IsObfuscated"] = flag;
					}
					((IUpdateableField)(IUpdateableResultTableCollectionField)holder[resultTableCollFieldPos]).Value = val;
				}
				else
				{
					ULS.SendTraceTag(2199765u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Result table collection is not of expected type: " + ((IField)resultTableCollectionField).Value);
					holder[resultTableCollFieldPos].UpdateForOutput(((IFieldTuple)record)[resultTableCollFieldPos]);
				}
			}
			else
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199766u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Result table collection is empty");
				}
				holder[resultTableCollFieldPos].UpdateForOutput(((IFieldTuple)record)[resultTableCollFieldPos]);
			}
		}
		SetMetaAndNextRecord(record);
	}

	protected override void Initialize(TransformationHandler handler)
	{
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		resultTableCollFieldPos = ((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).Operator.ResultTableCollectionFieldName);
		trimDataFieldPos = ((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).Operator.TrimDataFieldName);
		searchAppIdFieldPos = ((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).Operator.SearchApplicationIdFieldName);
		if (!Enum.TryParse<ModeTypes>(((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).Operator.Mode, ignoreCase: true, out mode))
		{
			mode = ModeTypes.AlwaysIfTrimmersExist;
		}
		if (!int.TryParse(((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).Operator.ThresholdPercent, out thresholdPstForRefinerCount))
		{
			thresholdPstForRefinerCount = 5;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199767u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Field initialize: resulttable={0}, trimdata={1}, searchapp={2}, mode={3}, threshold={4}", new object[5] { resultTableCollFieldPos, trimDataFieldPos, searchAppIdFieldPos, mode, thresholdPstForRefinerCount });
		}
	}

	private bool CheckIfRegisteredPostTrimmers(IRecord record)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		bool result = false;
		Guid guid = Guid.Empty;
		IGuidField val = (IGuidField)((IFieldTuple)record)[searchAppIdFieldPos];
		if (val != null && !((IField)val).IsNull())
		{
			guid = val.GuidValue.GetValueOrDefault(Guid.Empty);
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199768u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : SearchApp field not found");
		}
		SearchServiceApplication application = SearchServiceApplication.GetApplication(guid);
		if (application.PluggableSecurityTrimmerIds != null)
		{
			bool[] array = application.PluggableSecurityTrimmerIsPrePhase.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i])
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void SetMetaAndNextRecord(IRecord r)
	{
		holder.Metadata.UpdateFrom(r.Metadata);
		((SingleOutputProducer<RefinerObfuscatorOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
	}

	private void PopulateFields(IRecord r, int skipFieldPos)
	{
		for (int i = 0; i < ((RecordProducerBase<RefinerObfuscatorOperator>)(object)this).OutputType.RecordType.Count; i++)
		{
			if (i != skipFieldPos && ((IFieldTuple)r)[i] != null)
			{
				holder[i].UpdateForOutput(((IFieldTuple)r)[i]);
			}
		}
	}

	private bool ModifyResultTableColl(ResultTableCollection resultTableCollection, IRecord record)
	{
		bool result = false;
		if (!ShouldModify(record))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2199769u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Will not obfuscate refiners.");
			}
			return result;
		}
		if (!resultTableCollection.Exists((ResultType)32))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2199770u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Will not obfuscate refiners. No results available.");
			}
			return result;
		}
		ResultTable val = resultTableCollection[(ResultType)32];
		int totalRows = val.TotalRows;
		if (totalRows <= 0)
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2199771u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Will not obfuscate refiners. Zero hits.");
			}
			return result;
		}
		result = true;
		int num = totalRows * thresholdPstForRefinerCount / 100;
		DataRowCollection resultRows = val.ResultRows;
		List<DataRow> list = new List<DataRow>();
		long num2 = 0L;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199772u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Threshold is " + num);
		}
		for (int i = 0; i < resultRows.Count; i++)
		{
			DataRow dataRow = resultRows[i];
			long num3 = (long)dataRow["RefinementCount"];
			if (num3 > num2)
			{
				num2 = num3;
			}
			if (num3 < num)
			{
				list.Add(dataRow);
			}
		}
		int num4 = 0;
		if (list.Count > 0)
		{
			for (int j = 0; j < list.Count; j++)
			{
				resultRows.Remove(list[j]);
				num4++;
			}
		}
		val.TotalRows -= num4;
		val.RowCount -= num4;
		resultRows = val.ResultRows;
		for (int k = 0; k < resultRows.Count; k++)
		{
			DataRow dataRow2 = resultRows[k];
			long num5 = (long)dataRow2["RefinementCount"];
			long num6 = num5 * 5 / num2;
			dataRow2["RefinementCount"] = num6;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2199773u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, string.Concat(componentName, " : Refiner ", dataRow2["RefinementName"], ": Count Adjusted : ", num5, " to ", num6));
			}
		}
		return result;
	}

	private bool ShouldModify(IRecord record)
	{
		bool flag = mode == ModeTypes.Always;
		if (!flag && mode == ModeTypes.AlwaysIfTrimmersExist)
		{
			flag = CheckIfRegisteredPostTrimmers(record);
		}
		if (!flag && mode == ModeTypes.AlwaysIfTrimmedResult && ((IFieldTuple)record)[trimDataFieldPos] is IUpdateableListField<bool?> val && !((IField)val).IsNull() && ((IUpdateableField)val).Value is bool?[])
		{
			bool?[] array = (bool?[])((IUpdateableField)val).Value;
			for (int i = 0; i < array.Length; i++)
			{
				if (!(array[i] ?? false))
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2199774u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : AlwaysIfTrimmedResult mode selected. Trimming has occurred. Will obfuscate.");
					}
					flag = true;
					break;
				}
			}
		}
		return flag;
	}
}
