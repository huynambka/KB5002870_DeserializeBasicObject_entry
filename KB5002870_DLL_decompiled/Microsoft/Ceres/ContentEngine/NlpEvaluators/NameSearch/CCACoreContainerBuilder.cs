using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

internal class CCACoreContainerBuilder : CTSIndexQueryHelper
{
	private const int DefaultFlowTimeout = 21600000;

	private Dictionary<string, Dictionary<long, WordProjectionMapCollection>> m_coreIndexContainerReference;

	private Guid m_hostTenantId;

	private static readonly string m_ccaMetadataFieldName = Constants.CCAMetadataFieldName;

	private static readonly string m_scopeDefinition = "contentclass";

	private static readonly string m_userProfileDefinition = "urn:content-class:spspeople";

	private static readonly string m_inputSchemaTenantIdName = "TenantId";

	private static readonly string m_timeoutFieldName = "Timeout";

	private static string componentName = typeof(CCACoreContainerBuilder).Name;

	public long UpdateCount { get; private set; }

	public long StringCount { get; private set; }

	public CCACoreContainerBuilder(IEvaluationService service, IOperatorDecorator decorator, Dictionary<string, Dictionary<long, WordProjectionMapCollection>> containerRef, Guid tenantId)
		: base(service, decorator)
	{
		m_coreIndexContainerReference = containerRef;
		m_hostTenantId = tenantId;
	}

	protected override TreeNode CreateQueryTree()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ScopeNode val = new ScopeNode(m_scopeDefinition);
		TokenNode node = new TokenNode(m_userProfileDefinition);
		((UnaryNode)val).Node = (TreeNode)(object)node;
		return (TreeNode)(object)val;
	}

	protected override IList<string> QueryProperties()
	{
		return new string[1] { m_ccaMetadataFieldName };
	}

	protected override void ConfigureQuery(IUpdateableRecord record, int chunkOffset, TreeNode treeNode, IList<string> fieldsList)
	{
		((CTSIndexQueryHelper)this).ConfigureQuery(record, chunkOffset, treeNode, fieldsList);
		IUpdateableField obj = record[m_inputSchemaTenantIdName];
		IUpdateableGuidField val = (IUpdateableGuidField)(object)((obj is IUpdateableGuidField) ? obj : null);
		val.GuidValue = m_hostTenantId;
		IUpdateableField obj2 = record[m_timeoutFieldName];
		IUpdateableInt32Field val2 = (IUpdateableInt32Field)(object)((obj2 is IUpdateableInt32Field) ? obj2 : null);
		val2.Int32Value = 21600000;
	}

	protected override void ConfigureCorrelationId(IUpdateableGuidField correlationIdField)
	{
		correlationIdField.GuidValue = Guid.NewGuid();
	}

	protected override bool ProcessNextQueryResult(IRecord record)
	{
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		try
		{
			if (record == null)
			{
				ULS.SendTraceTag(2457922u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Failed to process the query result. Input Record field is 'null'");
				return false;
			}
			UpdateCount++;
			IField obj = record["Other"];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val == null)
			{
				return true;
			}
			IField obj2 = val[m_ccaMetadataFieldName];
			IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			if (val2 == null)
			{
				return true;
			}
			string stringValue = val2.StringValue;
			if (string.IsNullOrEmpty(stringValue))
			{
				return true;
			}
			string[] array = stringValue.Split(Constants.DefaultMemoryContainerSeperator, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length == 0)
			{
				return true;
			}
			if (array.Length % 4 != 0)
			{
				ULS.SendTraceTag(2457923u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Failed to process the query result. Invalid number of parameters in the ccametadata field");
				return true;
			}
			int num = 0;
			while (num < array.Length)
			{
				string text = array[num++];
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				text = text.Trim().ToLowerInvariant();
				string text2 = array[num++];
				if (string.IsNullOrEmpty(text2))
				{
					break;
				}
				text2 = text2.Trim().ToLowerInvariant();
				if (!long.TryParse(array[num++], out var result))
				{
					break;
				}
				string text3 = array[num++];
				if (string.IsNullOrEmpty(text3))
				{
					break;
				}
				text3 = text3.Trim();
				if (m_coreIndexContainerReference.ContainsKey(text))
				{
					Dictionary<long, WordProjectionMapCollection> dictionary = m_coreIndexContainerReference[text];
					if (dictionary == null)
					{
						dictionary = new Dictionary<long, WordProjectionMapCollection>();
						m_coreIndexContainerReference[text] = dictionary;
					}
					if (dictionary.ContainsKey(result))
					{
						WordProjectionMapCollection val3 = dictionary[result];
						if (val3 == null)
						{
							val3 = (dictionary[result] = new WordProjectionMapCollection());
						}
						if (!val3.ContainsKey(text2))
						{
							val3.Insert(text2, text3);
						}
					}
					else
					{
						WordProjectionMapCollection val5 = new WordProjectionMapCollection();
						val5.Insert(text2, text3);
						dictionary[result] = val5;
					}
				}
				else
				{
					WordProjectionMapCollection val6 = new WordProjectionMapCollection();
					val6.Insert(text2, text3);
					Dictionary<long, WordProjectionMapCollection> dictionary2 = new Dictionary<long, WordProjectionMapCollection>();
					dictionary2[result] = val6;
					m_coreIndexContainerReference[text] = dictionary2;
				}
			}
			StringCount++;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2483984u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)50, componentName + " : Exception: {0} encountered while attempting to build the core memory container. StackTrace: {1}", new object[2]
			{
				ex.GetType(),
				ex.StackTrace
			});
		}
		return true;
	}
}
