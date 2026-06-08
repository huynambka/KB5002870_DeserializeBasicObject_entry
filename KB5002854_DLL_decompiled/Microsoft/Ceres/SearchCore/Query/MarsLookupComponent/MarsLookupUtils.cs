using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Core.Exchange.Regions;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;

public static class MarsLookupUtils
{
	internal enum OperationType
	{
		QueryExecution,
		DocSumRetrieval,
		GraphQueryExecution,
		TermStatisticsRetrieval,
		TermFrequencyRetrieval,
		CacheWarmup
	}

	internal const int TermFrequencyPageSize = 1000;

	internal const int TermFrequencyMaxCutoff = 10000000;

	public const string IndexName = "FSIndex";

	public const string GraphIndexName = "GraphIndex";

	public const string SearchTermsFieldName = "SearchTerms";

	internal const string PrivacyIndicatorFieldName = "PrivacyIndicator";

	internal const string PrivateDocumentIndicator = "0";

	internal const string DocumentResultsFieldName = "Results";

	internal const string RefinerFieldName = "AggrData";

	internal const string QueryGenerationFieldName = "QueryGeneration";

	internal const string IsPartialFieldName = "IsPartial";

	internal const string RoutingIdFieldName = "RoutingId";

	internal const string MloRegistryKey = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0\\Search\\MLO\\";

	private static readonly LogContext log = new LogContext(typeof(MarsLookupUtils));

	internal static readonly ITypeDescriptor QueryTreeFieldType = (ITypeDescriptor)(object)TreeNodeType.Instance;

	internal static readonly ITypeDescriptor TenantIdFieldType = (ITypeDescriptor)(object)BuiltInTypes.GuidType;

	internal static readonly ITypeDescriptor SiteCollectionIdFieldType = TenantIdFieldType;

	internal static readonly ITypeDescriptor IndexSystemNameFieldType = (ITypeDescriptor)(object)BuiltInTypes.StringType;

	internal static readonly ITypeDescriptor MetadataFieldType = (ITypeDescriptor)(object)BuiltInTypes.BucketType;

	internal static readonly ITypeDescriptor TermStatisticsFieldType = (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.BlobType);

	internal static string ResultRankFieldName = "Rank";

	internal static string ResultDocIdFieldName = "DocId";

	internal static string ResultInternalSortBlobFieldName = "FS_InternalSortBlob";

	internal static string ResultInternalCollapseValueFieldName = "FS_InternalCollapseValues";

	internal static string ResultOtherFieldName = "Other";

	internal static string RankDetailFieldName = "RankDetail";

	internal static string CollapsingStatusFieldName = "CollapsingStatus";

	internal static string CollapseCountsFieldName = "fcocount";

	internal static string RefinerNameFieldName = "Name";

	internal static string RefinerDisplayNameFieldName = "DisplayName";

	internal static string RefinerTypeFieldName = "Type";

	internal static string RefinerModifierFieldName = "Modifier";

	internal static string RefinerScoreFieldName = "Score";

	internal static string RefinerUniqueCountFieldName = "UniqueCount";

	internal static string RefinerHitCountFieldName = "HitCount";

	internal static string RefinerNonZeroCountFieldName = "NonZeroCount";

	internal static string RefinerRatioFieldName = "Ratio";

	internal static string RefinerMinFieldName = "Min";

	internal static string RefinerMaxFieldName = "Max";

	internal static string RefinerMeanFieldName = "Mean";

	internal static string RefinerEntropyFieldName = "Entropy";

	internal static string RefinerSumFieldName = "Sum";

	internal static string RefinerEntryNameFieldName = "EntryName";

	internal static string RefinerEntryModifierFieldName = "EntryModifier";

	internal static string RefinerEntryCountFieldName = "EntryCount";

	internal static string ResultIdFieldName = "Id";

	internal static string ResultFromFieldName = "From";

	internal static string ResultWeightFieldName = "Weight";

	internal static string ResultTypeFieldName = "Type";

	internal static string ResultSourceFieldName = "Source";

	internal static string ResultIsPublicFieldName = "IsPublic";

	internal static string ResultDateTimeFieldName = "DateTime";

	internal static string DefaultIndexScope = "content";

	public static byte[] ToByteArray(this string val)
	{
		return EncodingUtils.DefaultEncoding.GetBytes(val);
	}

	public static string ToString(byte[] val)
	{
		return EncodingUtils.DefaultEncoding.GetString(val);
	}

	internal static EvaluationNodeGroup SingleNodeGroup(string nodeName)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		EvaluationNodeGroup val = new EvaluationNodeGroup((EvaluationNode[])(object)new EvaluationNode[1]
		{
			new EvaluationNode(nodeName)
		});
		val.Name = "Fragment." + nodeName;
		return val;
	}

	public static bool IsRankDetail(FieldSpec fieldSpec)
	{
		return fieldSpec.Name.Equals(RankDetailFieldName, StringComparison.InvariantCultureIgnoreCase);
	}

	public static bool IsPrivacyIndicator(FieldSpec fieldSpec)
	{
		return fieldSpec.Name.Equals("PrivacyIndicator", StringComparison.InvariantCultureIgnoreCase);
	}

	public static bool IsCollapsingStatus(FieldSpec fieldSpec)
	{
		return fieldSpec.Name.Equals(CollapsingStatusFieldName, StringComparison.OrdinalIgnoreCase);
	}

	public static bool IsCollapseCounts(FieldSpec fieldSpec)
	{
		return fieldSpec.Name.Equals(CollapseCountsFieldName, StringComparison.OrdinalIgnoreCase);
	}

	public static IList<long> GetDocIdList(this IResultSet resultSet)
	{
		return resultSet.Results.Select((IResult res) => res.MarsDocumentId).ToList();
	}

	public static IEnumerable<FieldSpec> GetFieldSpecs(this ISchemaCatalogLookup lookup, int schemaId, IEnumerable<string> fields, Func<string, bool> uniqueField, Action<string> missingFields, bool normalizeNames = true)
	{
		string correctName = default(string);
		foreach (string field in fields)
		{
			IndexSystemField indexSystemField = lookup.GetIndexField(schemaId, field, ref correctName);
			if (!ValidateField((IIndexSystemField)(object)indexSystemField))
			{
				missingFields?.Invoke(field);
				continue;
			}
			string outputName = (normalizeNames ? correctName : field);
			if (!uniqueField(outputName.ToLowerInvariant()))
			{
				ULS.SendTraceTag(17368149u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Skipping requested field with pid {0} because this is a duplicate request", new object[1] { indexSystemField.Pid }));
			}
			else
			{
				yield return CreateFieldSpec(indexSystemField, outputName);
			}
		}
	}

	public static FieldSpec GetFieldSpec(this ISchemaCatalogLookup lookup, int schemaId, string field, Func<string, bool> uniqueField, out bool skipped, bool normalizeNames = true)
	{
		string text = default(string);
		IndexSystemField indexField = lookup.GetIndexField(schemaId, field, ref text);
		if (!ValidateField((IIndexSystemField)(object)indexField))
		{
			skipped = false;
			return null;
		}
		string text2 = (normalizeNames ? text : field);
		if (!uniqueField(text2.ToLowerInvariant()))
		{
			skipped = true;
			ULS.SendTraceTag(17368150u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Skipping requested field with pid {0} because this is a duplicate request", new object[1] { indexField.Pid }));
			return null;
		}
		skipped = false;
		return CreateFieldSpec(indexField, text2);
	}

	private static bool ValidateField(IIndexSystemField field)
	{
		if (field == null || !FlagHelpers.Retrievable(field))
		{
			return false;
		}
		return true;
	}

	internal static int ValidateRefinerOutput(OperatorStatus status, IList<string> refiners, bool isRefinerFieldNameSet, string refinerOutputLabel, ReadOnlyCollection<Edge> outputs, out bool use)
	{
		if ((refiners == null || refiners.Count == 0) && !isRefinerFieldNameSet)
		{
			use = false;
			return 0;
		}
		use = true;
		if (refinerOutputLabel == null)
		{
			status.AddError("No refiner output label specified");
			return 0;
		}
		bool found;
		int output = GetOutput(refinerOutputLabel, out found, outputs);
		if (!found)
		{
			status.AddError(string.Format(CultureInfo.InvariantCulture, "Unable to locate refiner output with label {0}", new object[1] { refinerOutputLabel }));
		}
		return output;
	}

	internal static IRecordSetTypeDescriptor ConstructRefinerOutput()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence(RefinerNameFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 0, false));
		list.Add(new FieldOccurrence(RefinerDisplayNameFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 1, false));
		list.Add(new FieldOccurrence(RefinerTypeFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 2, false));
		list.Add(new FieldOccurrence(RefinerModifierFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 3, false));
		list.Add(new FieldOccurrence(RefinerScoreFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 4));
		list.Add(new FieldOccurrence(RefinerUniqueCountFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, 5));
		list.Add(new FieldOccurrence(RefinerHitCountFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, 6));
		list.Add(new FieldOccurrence(RefinerNonZeroCountFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, 7));
		list.Add(new FieldOccurrence(RefinerRatioFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 8));
		list.Add(new FieldOccurrence(RefinerMinFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 9));
		list.Add(new FieldOccurrence(RefinerMaxFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 10));
		list.Add(new FieldOccurrence(RefinerMeanFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 11));
		list.Add(new FieldOccurrence(RefinerEntropyFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 12));
		list.Add(new FieldOccurrence(RefinerSumFieldName, (ITypeDescriptor)(object)BuiltInTypes.DoubleType, 13));
		list.Add(new FieldOccurrence(RefinerEntryNameFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 14, false));
		list.Add(new FieldOccurrence(RefinerEntryModifierFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, 15, false));
		list.Add(new FieldOccurrence(RefinerEntryCountFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, 16, false));
		List<FieldOccurrence> list2 = list;
		return RecordSetTypeDescriptors.Create(0, (IEnumerable<FieldOccurrence>)null, list2.ToArray());
	}

	public static int GetOutput(string label, out bool found, ICollection<Edge> outputs)
	{
		if (label == null)
		{
			found = false;
			return 0;
		}
		int num = 0;
		found = true;
		Queue<OperatorBase> queue = new Queue<OperatorBase>();
		foreach (Edge output in outputs)
		{
			queue.Clear();
			queue.Enqueue(output.Target);
			while (queue.Count > 0)
			{
				OperatorBase operatorBase = queue.Dequeue();
				if (operatorBase.Label == label)
				{
					return num;
				}
				if (operatorBase.InputCount >= 2)
				{
					continue;
				}
				foreach (Edge output2 in operatorBase.Outputs)
				{
					queue.Enqueue(output2.Target);
				}
			}
			num++;
		}
		found = false;
		return 0;
	}

	public static FieldSpec CreateFieldSpec(IndexSystemField indexSystemField, string correctName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FieldSpec val = new FieldSpec();
		val.Name = indexSystemField.Name;
		val.ResultName = correctName;
		val.FieldType = indexSystemField.Type;
		val.Pid = indexSystemField.Pid;
		val.MultiValue = indexSystemField.HasMultipleValues;
		return val;
	}

	public static int GetSchemaId<T>(this BasicMarsLookupOperator<T> op, ISchemaCatalogLookup schemaLookup, IRecord record, out string indexSystemName, out Guid tenantId) where T : BasicMarsLookupOperator<T>
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Guid guid = Guid.Empty;
		indexSystemName = op.GetIndexSystemName(record);
		tenantId = op.GetTenantId(record);
		if (!string.IsNullOrWhiteSpace(op.SiteCollectionIdFieldName))
		{
			guid = ((IGuidField)record[op.SiteCollectionIdFieldName]).GuidValue ?? Guid.Empty;
		}
		if (!string.IsNullOrWhiteSpace(op.TenantIdFieldName) || !string.IsNullOrWhiteSpace(op.SiteCollectionIdFieldName))
		{
			return schemaLookup.GetSchemaId(tenantId, guid, indexSystemName);
		}
		return schemaLookup.GetSchemaId(indexSystemName);
	}

	public static RefinerSpec NormalizeRefiner(this ISchemaCatalogLookup lookup, int schemaId, string refinerString)
	{
		if (refinerString == null)
		{
			return null;
		}
		int num = refinerString.IndexOf('(');
		string text = ((num < 0) ? refinerString : refinerString.Substring(0, num));
		string physicalFieldName = lookup.GetPhysicalFieldName(schemaId, text);
		if (physicalFieldName == null)
		{
			ULS.SendTraceTag(2408775u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Will not create refiner for unknown field " + text, new object[0]));
			return null;
		}
		string text2 = default(string);
		IndexSystemField indexField = lookup.GetIndexField(schemaId, text, ref text2);
		if (indexField == null || indexField.Refiner == null)
		{
			ULS.SendTraceTag(2408776u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Will not create refiner for non-refinable field " + text, new object[0]));
			return null;
		}
		RefinerSpec refinerSpec = new RefinerSpec();
		refinerSpec.NormalizedName = physicalFieldName;
		refinerSpec.ResultName = text;
		refinerSpec.NormalizedSpec = ((num < 0) ? physicalFieldName : (physicalFieldName + refinerString.Substring(num)));
		return refinerSpec;
	}

	internal static bool ResolvePropertyBagField(string propertyBagFieldName, string field, out ITypeDescriptor typeDescriptor, out string fieldName)
	{
		typeDescriptor = null;
		fieldName = null;
		if (propertyBagFieldName != null && field.StartsWith(propertyBagFieldName + "<", StringComparison.Ordinal))
		{
			int num = field.IndexOf(">.", StringComparison.Ordinal);
			if (num > -1 && num > propertyBagFieldName.Length + 1 && num + 2 < field.Length - 1)
			{
				string text = field.Substring(propertyBagFieldName.Length + 1, num - (propertyBagFieldName.Length + 1));
				try
				{
					typeDescriptor = TypeRegistry.Singleton.GetType((Uri)null, text);
					fieldName = field.Substring(num + 2);
					return true;
				}
				catch (TypeNotFoundException)
				{
					ULS.SendTraceTag(19247562u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Unable to resolve property back field type {0} that was extracted from {1}", new object[2] { text, propertyBagFieldName }));
				}
			}
		}
		return false;
	}
}
