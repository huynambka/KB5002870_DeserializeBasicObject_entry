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

internal class CCAAuxilliaryContainerBuilder : CTSIndexQueryHelper
{
	private const int DefaultFlowTimeout = 21600000;

	private HashSet<string> m_fullNameMappingReference;

	private Guid m_hostTenantId;

	private static readonly string m_preferredFieldName = Constants.CCAPreferredName;

	private static readonly string m_scopeDefinition = "contentclass";

	private static readonly string m_userProfileDefinition = "urn:content-class:spspeople";

	private static readonly string m_inputSchemaTenantIdName = "TenantId";

	private static readonly string m_timeoutFieldName = "Timeout";

	private static string componentName = typeof(CCAAuxilliaryContainerBuilder).Name;

	public long UpdateCount { get; private set; }

	public long StringCount { get; private set; }

	public CCAAuxilliaryContainerBuilder(IEvaluationService service, IOperatorDecorator decorator, HashSet<string> fullNameMappingRef, Guid tenantId)
		: base(service, decorator)
	{
		m_fullNameMappingReference = fullNameMappingRef;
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
		return new string[1] { m_preferredFieldName };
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
		try
		{
			if (record == null)
			{
				ULS.SendTraceTag(2457925u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Failed to process the query result. Input Record field is 'null'");
				return false;
			}
			UpdateCount++;
			IField obj = record["Other"];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val == null)
			{
				return true;
			}
			IField obj2 = val[m_preferredFieldName];
			IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			if (val2 == null)
			{
				ULS.SendTraceTag(2457926u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Failed to process the query result. PreferredNameField is 'null'");
				return false;
			}
			string stringValue = val2.StringValue;
			string text = Utilities.CleanUpString(stringValue);
			if (!string.IsNullOrEmpty(text))
			{
				m_fullNameMappingReference.Add(text);
			}
			StringCount++;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2483985u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)50, componentName + " : Exception: {0} encountered while attempting to build the auxillary memory container. StackTrace: {1}", new object[2]
			{
				ex.GetType(),
				ex.StackTrace
			});
		}
		return true;
	}
}
