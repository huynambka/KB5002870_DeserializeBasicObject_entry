using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

public class QueryParameterNormalizerEvaluator : ProducerEvaluator<QueryParameterNormalizerOperator>
{
	private sealed class QueryParameterNormalizerProducer : QueryNormalizerProducer<QueryParameterNormalizerOperator>
	{
		[Flags]
		private enum SortFormula
		{
			None = 0,
			DocId = 1,
			Rank = 2,
			Sqrt = 4,
			Exp = 8,
			Log = 0x10,
			Abs = 0x20,
			Ceil = 0x40,
			Floor = 0x80,
			Round = 0x100,
			Sin = 0x200,
			Cos = 0x400,
			Tan = 0x800,
			Asin = 0x1000,
			Acos = 0x2000,
			Atan = 0x4000,
			Pow = 0x8000,
			Atan2 = 0x10000,
			Bucket = 0x20000,
			Errtolast = 0x40000,
			Formula = 0x80000,
			Random = 0x100000,
			Seed = 0x200000,
			Hashfield = 0x400000,
			Addtorankmax = 0x800000
		}

		private const string NoSortSpec = "+[docid]";

		private static readonly Guid QueryNormalizerSchemaLoggingKillswitch = new Guid("618C9B29-E7C9-4A92-B866-614447CBCC82");

		private static readonly string QueryNormalizerSchemaLoggingKillswitchModifiedDate = "2017/3/27";

		private static readonly string QueryNormalizerSchemaLoggingKillswitchDescription = "QueryNormalizerSchemaLoggingKillswitch";

		private readonly Dictionary<string, SortFormula> sortFormulaKeyWords = new Dictionary<string, SortFormula>
		{
			{
				"docid",
				SortFormula.DocId
			},
			{
				"rank",
				SortFormula.Rank
			},
			{
				"sqrt",
				SortFormula.Sqrt
			},
			{
				"exp",
				SortFormula.Exp
			},
			{
				"log",
				SortFormula.Log
			},
			{
				"abs",
				SortFormula.Abs
			},
			{
				"ceil",
				SortFormula.Ceil
			},
			{
				"floor",
				SortFormula.Floor
			},
			{
				"round",
				SortFormula.Round
			},
			{
				"sin",
				SortFormula.Sin
			},
			{
				"cos",
				SortFormula.Cos
			},
			{
				"tan",
				SortFormula.Tan
			},
			{
				"asin",
				SortFormula.Asin
			},
			{
				"acos",
				SortFormula.Acos
			},
			{
				"atan",
				SortFormula.Atan
			},
			{
				"pow",
				SortFormula.Pow
			},
			{
				"atan2",
				SortFormula.Atan2
			},
			{
				"bucket",
				SortFormula.Bucket
			},
			{
				"errtolast",
				SortFormula.Errtolast
			},
			{
				"formula",
				SortFormula.Formula
			},
			{
				"random",
				SortFormula.Random
			},
			{
				"seed",
				SortFormula.Seed
			},
			{
				"hashfield",
				SortFormula.Hashfield
			},
			{
				"addtorankmax",
				SortFormula.Addtorankmax
			}
		};

		private readonly Dictionary<string, string> fieldNameSortSpecMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "Rank", "[rank]" },
			{ "IndexDocId", "[docid]" }
		};

		private readonly Dictionary<string, string> specialFieldMapping = new Dictionary<string, string>
		{
			{ "Rank", "rank" },
			{ "DocId", "docid" }
		};

		internal QueryParameterNormalizerProducer(IEvaluationContext context)
			: base(context)
		{
		}

		protected override void ProcessRecordInStandaloneMode()
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			//IL_0217: Expected O, but got Unknown
			//IL_0262: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Expected O, but got Unknown
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected O, but got Unknown
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Expected O, but got Unknown
			//IL_0298: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Expected O, but got Unknown
			IUpdateableGuidField val = (IUpdateableGuidField)holder[((QueryNormalizerOperator<QueryParameterNormalizerOperator>)(object)((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator).TenantIdFieldName];
			IUpdateableGuidField val2 = (IUpdateableGuidField)holder[((QueryNormalizerOperator<QueryParameterNormalizerOperator>)(object)((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator).SiteCollectionIdFieldName];
			IUpdateableStringField val3 = (IUpdateableStringField)holder[((QueryNormalizerOperator<QueryParameterNormalizerOperator>)(object)((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator).IndexSystemFieldName];
			IUpdateableListField<string> val4 = (IUpdateableListField<string>)(object)holder[((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator.SortSpecFieldName];
			Guid tenantIdValue = val.GuidValue ?? Guid.Empty;
			Guid siteCollectionIdValue = val2.GuidValue ?? Guid.Empty;
			string stringValue = val3.StringValue;
			SortFormula usedFormula = SortFormula.None;
			SchemaUsageAnalyzer val5 = null;
			SchemaUsageAnalyzer val6 = null;
			if (!KillSwitch.IsActivated(QueryNormalizerSchemaLoggingKillswitch, QueryNormalizerSchemaLoggingKillswitchModifiedDate, QueryNormalizerSchemaLoggingKillswitchDescription))
			{
				val5 = new SchemaUsageAnalyzer();
				val6 = new SchemaUsageAnalyzer();
			}
			IList<string> list = val4.List;
			bool flag = false;
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator.BucketFieldName))
			{
				IBucketField val7 = (IBucketField)holder[((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator.BucketFieldName];
				if (val7.Position(PropertiesContractVersionPropertyName) < 0)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(2461852u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, "PropertiesContractVersion is not found in bucket. Assuming 15 mode.");
					}
				}
				else
				{
					IField val8 = val7[PropertiesContractVersionPropertyName];
					if (val8 != null && ((string)val8.Value == "14.0.0.0" || (string)val8.Value == "14.5.0.0"))
					{
						flag = true;
					}
				}
			}
			if (flag && list != null && list.Count == 1 && (string.Equals(list[0], "+default", StringComparison.OrdinalIgnoreCase) || string.Equals(list[0], "-default", StringComparison.OrdinalIgnoreCase)))
			{
				List<string> list2 = new List<string>();
				list2.Add("-Rank");
				list2.Add("+IndexDocId");
				list = list2;
			}
			IList<string> list3;
			try
			{
				list3 = NormalizeSortSpecs(list, tenantIdValue, siteCollectionIdValue, stringValue, flag, val5, ref usedFormula);
			}
			catch (SchemaException ex)
			{
				SchemaException ex2 = ex;
				ULS.SendTraceTag(2409681u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Invalid sort specification : " + Logs.ExceptionInfo((Exception)(object)ex2));
				throw new EvaluationException("Invalid sort specification: " + ((Exception)(object)ex2).Message, (Exception)new InvalidSortSpecException("Invalid sort specification: " + ((Exception)(object)ex2).Message, (Exception)(object)ex2));
			}
			val4.List = list3;
			if (Fields.IsFieldNameSet(((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator.CollapseSpecificationFieldName))
			{
				IUpdateableStringField val9 = (IUpdateableStringField)holder[((RecordProducerBase<QueryParameterNormalizerOperator>)(object)this).Operator.CollapseSpecificationFieldName];
				if (!string.IsNullOrEmpty(val9.StringValue))
				{
					try
					{
						val9.StringValue = NormalizeCollapseSpec(val9.StringValue, tenantIdValue, siteCollectionIdValue, stringValue, val6);
					}
					catch (InvalidCollapseSpecException ex3)
					{
						ULS.SendTraceTag(2461853u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "Invalid collapse specification : " + Logs.ExceptionInfo((Exception)ex3));
						throw new EvaluationException("Invalid collapse specification", (Exception)ex3);
					}
				}
			}
			if (!KillSwitch.IsActivated(QueryNormalizerSchemaLoggingKillswitch, QueryNormalizerSchemaLoggingKillswitchModifiedDate, QueryNormalizerSchemaLoggingKillswitchDescription) && val5 != null && val6 != null)
			{
				string text = string.Format("SSU={0},SSUPL=[{1}],SFK=[{2}],CSU={3},CSUPL=[{4}]", val5, string.Join(",", val5.GetPids()), usedFormula, val6, string.Join(",", val6.GetPids()));
				ULS.SendTraceTag(22333464u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, text);
			}
		}

		private IList<string> NormalizeSortSpecs(IEnumerable<string> sortSpecs, Guid tenantIdValue, Guid siteCollectionIdValue, string indexSystemValue, bool backwardCompatibleMode, SchemaUsageAnalyzer schemaAnalyzer, ref SortFormula usedFormula)
		{
			List<string> list = new List<string>();
			if (sortSpecs != null)
			{
				foreach (string sortSpec in sortSpecs)
				{
					string item = ParseSortSpecAndNormalize(sortSpec, tenantIdValue, siteCollectionIdValue, indexSystemValue, backwardCompatibleMode, schemaAnalyzer, ref usedFormula);
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				list.Add("+[docid]");
			}
			return list;
		}

		private string ParseSortSpecAndNormalize(string sortSpec, Guid tenantIdValue, Guid siteCollectionIdValue, string indexSystemValue, bool backwardCompatibleMode, SchemaUsageAnalyzer schemaAnalyzer, ref SortFormula usedFormula)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(sortSpec))
			{
				throw new SchemaException("Sort Spec cannot be null or empty");
			}
			if (sortSpec.Contains(" "))
			{
				throw new SchemaException("Sort Spec '" + sortSpec + "' cannot contain space.");
			}
			if (sortSpec.EndsWith("]"))
			{
				if (sortSpec.StartsWith("+["))
				{
					return NormalizeSortFormula(sortSpec, tenantIdValue, siteCollectionIdValue, indexSystemValue, "+[", schemaAnalyzer, ref usedFormula);
				}
				if (sortSpec.StartsWith("-["))
				{
					return NormalizeSortFormula(sortSpec, tenantIdValue, siteCollectionIdValue, indexSystemValue, "-[", schemaAnalyzer, ref usedFormula);
				}
				if (sortSpec.StartsWith("["))
				{
					return NormalizeSortFormula(sortSpec, tenantIdValue, siteCollectionIdValue, indexSystemValue, "[", schemaAnalyzer, ref usedFormula);
				}
				throw new SchemaException("Sort Spec '" + sortSpec + "' is not in a correct format.");
			}
			if (sortSpec.StartsWith("+"))
			{
				return NormalizeSortField(sortSpec, tenantIdValue, siteCollectionIdValue, indexSystemValue, '+', backwardCompatibleMode, schemaAnalyzer);
			}
			if (sortSpec.StartsWith("-"))
			{
				return NormalizeSortField(sortSpec, tenantIdValue, siteCollectionIdValue, indexSystemValue, '-', backwardCompatibleMode, schemaAnalyzer);
			}
			throw new SchemaException("Sort Spec '" + sortSpec + "' is not in a correct format.");
		}

		private string NormalizeSortField(string sortSpec, Guid tenantIdValue, Guid siteCollectionIdValue, string indexSystemValue, char preceedingChar, bool backwardCompatibleMode, SchemaUsageAnalyzer schemaAnalyzer)
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			string text = sortSpec.Substring(1);
			if (backwardCompatibleMode && text == "default")
			{
				text = "Rank";
				preceedingChar = '-';
			}
			if (fieldNameSortSpecMapping.ContainsKey(text))
			{
				return preceedingChar + fieldNameSortSpecMapping[text];
			}
			string physicalFieldName = GetPhysicalFieldName(tenantIdValue, siteCollectionIdValue, indexSystemValue, text, schemaAnalyzer);
			if (physicalFieldName == null)
			{
				throw new SchemaException("Sort Spec '" + sortSpec + "' refers to a field which is not found in schema.");
			}
			if (!IsSortableField(tenantIdValue, siteCollectionIdValue, indexSystemValue, text))
			{
				throw new SchemaException("Sort Spec '" + sortSpec + "' refers to a field which is not marked as sortable in the schema.");
			}
			physicalFieldName = HandleSpecialFields(physicalFieldName);
			if (text.Equals(physicalFieldName))
			{
				return sortSpec;
			}
			return preceedingChar + physicalFieldName;
		}

		private string NormalizeSortFormula(string sortSpec, Guid tenantIdValue, Guid siteCollectionIdValue, string indexSystemValue, string preceedingChars, SchemaUsageAnalyzer schemaAnalyzer, ref SortFormula usedFormula)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			string text = sortSpec.Substring(preceedingChars.Length, sortSpec.Length - preceedingChars.Length - 1);
			if (text.Contains("[") || text.Contains("]"))
			{
				throw new SchemaException("Sort Spec '" + sortSpec + "' formula cannot contain '[' or ']'");
			}
			string pattern = "[a-zA-Z][a-zA-Z0-9]*";
			Regex regex = new Regex(pattern);
			MatchCollection matchCollection = regex.Matches(sortSpec);
			StringBuilder stringBuilder = new StringBuilder(sortSpec);
			foreach (object item in matchCollection)
			{
				string text2 = item.ToString();
				if (!sortFormulaKeyWords.TryGetValue(text2, out var value))
				{
					string text3 = Normalize(tenantIdValue, siteCollectionIdValue, indexSystemValue, text2, schemaAnalyzer);
					if (specialFieldMapping.ContainsKey(text3))
					{
						text3 = specialFieldMapping[text3];
					}
					if (!text3.Equals(text2))
					{
						stringBuilder.Replace(text2, text3);
					}
				}
				else
				{
					usedFormula |= value;
				}
			}
			return stringBuilder.ToString();
		}

		private string NormalizeCollapseSpec(string collapseSpec, Guid tenantIdValue, Guid siteCollectionIdValue, string indexSystemValue, SchemaUsageAnalyzer schemaAnalyzer)
		{
			char[] array = new char[1] { ' ' };
			string[] array2 = collapseSpec.Trim(array).Split(array, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array2.Length; i++)
			{
				string[] array3 = array2[i].Split(':');
				if (array3.Length < 1 || array3.Length > 2)
				{
					throw new InvalidCollapseSpecException("Wrong syntax. Not expecting more than one colon in section '" + array2[i] + "'");
				}
				string[] array4 = array3[0].Split(',');
				for (int j = 0; j < array4.Length; j++)
				{
					string physicalFieldName = GetPhysicalFieldName(tenantIdValue, siteCollectionIdValue, indexSystemValue, array4[j], schemaAnalyzer);
					if (physicalFieldName == null)
					{
						throw new InvalidCollapseSpecException("Collapse spec refers to a field which is not found in schema: '" + array4[j] + "'");
					}
					array4[j] = physicalFieldName;
				}
				string text = "";
				if (array3.Length == 2)
				{
					if (!int.TryParse(array3[1], out var result))
					{
						throw new InvalidCollapseSpecException("The number of duplicates to keep for section " + array3[0] + " refers to a non-integer: '" + array3[1] + "'");
					}
					if (result < 1)
					{
						throw new InvalidCollapseSpecException("The number of duplicates to keep for section " + array3[0] + " refers to an integer that is not positive: " + array3[1]);
					}
					text = ":" + array3[1];
				}
				string text2 = string.Join(",", array4) + text;
				array2[i] = text2;
			}
			return string.Join(" ", array2);
		}

		private string HandleSpecialFields(string field)
		{
			if (fieldNameSortSpecMapping.ContainsKey(field))
			{
				field = fieldNameSortSpecMapping[field];
			}
			return field;
		}
	}

	private static string PropertiesContractVersionPropertyName = "PropertiesContractVersion";

	protected override IRecordProducer GetProducer(QueryParameterNormalizerOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new QueryParameterNormalizerProducer(context);
	}
}
