using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Ceres.SearchCore.Services.Schema;
using no.fast.cheetah;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

public static class DisplayResults
{
	private static string componentName = typeof(DisplayResults).Name;

	public static Dictionary<long, IRecord> RetrieveRecords(IList<long> docIds, IList<string> fieldsList, IQueryPipelineService queryPipelineService, IMarsLookupService lookup, long generationId, long timeout, Guid correlationId, Guid tenantId, Guid siteCollectionId, string indexSystem, string docIdFieldName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<long, IRecord> dictionary = new Dictionary<long, IRecord>();
		if (lookup == null)
		{
			return dictionary;
		}
		long num;
		if (generationId != -1)
		{
			num = generationId;
		}
		else
		{
			GenerationId last = GenerationId.Last;
			num = ((GenerationId)(ref last)).AsInt64();
		}
		long value = num;
		byte[] array = Packer.Pack((ICheetahMessage)(object)QueryTreeSerializer.ToCheetah((TreeNode)new StringNode(""), null, correlationId, tenantId));
		ISchemaCatalogLookup schemaLookup = MarsLookupOperatorSource.GetSchemaLookup();
		int schemaId = schemaLookup.GetSchemaId(tenantId, siteCollectionId, indexSystem);
		ISet<string> missing = new HashSet<string>();
		HashSet<string> hashSet = new HashSet<string>();
		IList<FieldSpec> list = schemaLookup.GetFieldSpecs(schemaId, fieldsList, hashSet.Add, delegate(string m)
		{
			missing.Add(m);
		}).ToArray();
		QueryResult val = null;
		try
		{
			val = lookup.DescribeResults(array, tenantId, Guid.Empty, correlationId, string.Empty, docIds, list, (long?)value, indexSystem, TimeSpan.FromMilliseconds(timeout));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2200265u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Call to DescribeResults thrown an exception " + Logs.ExceptionInfo(ex));
			return dictionary;
		}
		RecordTypeDescriptorBuilder val2 = RecordTypeDescriptors.Builder();
		int num2 = 0;
		FieldOccurrence val3 = new FieldOccurrence(docIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, num2++, false);
		val2.AddField(val3);
		foreach (FieldSpec item in list)
		{
			val3 = item.ToFieldOccurrence(num2++);
			val2.AddField(val3);
		}
		IRecordTypeDescriptor val4 = val2.Build();
		IRecordImplDescriptor val5 = RecordImplDescriptors.StandardImplementation(val4);
		StringBuilder stringBuilder = new StringBuilder();
		for (int num3 = 0; num3 < val.ReturnedResults; num3++)
		{
			IUpdateableRecord val6 = val5.CreateUpdatableRecord();
			for (int num4 = 0; num4 < val.FieldResults.Count; num4++)
			{
				IFieldResultsReader val7 = val.FieldResults[num4];
				if (num3 == 0)
				{
					stringBuilder.AppendFormat("'{0}', ", val7.Name);
				}
				if (val4.Contains(val7.Name))
				{
					val7.TransferValueToField(num3, val6[val7.Name]);
				}
				else if (num3 == 0)
				{
					ULS.SendTraceTag(2200266u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Call to MLO returned field '" + val7.Name + "' which we did not request");
				}
			}
			((IUpdateableInt64Field)val6[0]).Int64Value = val.DocIds[num3];
			dictionary[val.DocIds[num3]] = (IRecord)(object)val6;
		}
		ULS.SendTraceTag(2200267u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Call to MLO returned fields: " + stringBuilder.ToString());
		return dictionary;
	}
}
