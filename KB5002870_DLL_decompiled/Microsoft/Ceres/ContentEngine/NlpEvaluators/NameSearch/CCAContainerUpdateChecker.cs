using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

internal class CCAContainerUpdateChecker : CTSIndexQueryHelper
{
	private Guid m_hostTenantId;

	private string m_propertyFieldName;

	private static readonly string m_totalHitsFieldName = "TotalHits";

	private static readonly string m_scopeDefinition = "contentclass";

	private static readonly string m_userProfileDefinition = "urn:content-class:spspeople";

	private static readonly string m_inputSchemaTenantIdName = "TenantId";

	private static readonly string m_inputSchemaTrimHitsName = "TrimHits";

	private static readonly string m_inputSchemaTrimOffsetName = "TrimOffset";

	private static string componentName = typeof(CCAContainerUpdateChecker).Name;

	public long CrawlUpdateCount { get; private set; }

	public CCAContainerUpdateChecker(IEvaluationService service, IOperatorDecorator decorator, string fieldName, Guid tenantId)
		: base(service, decorator)
	{
		m_propertyFieldName = fieldName;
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
		return new string[1] { m_propertyFieldName };
	}

	protected override void ConfigureCorrelationId(IUpdateableGuidField correlationIdField)
	{
		correlationIdField.GuidValue = Guid.NewGuid();
	}

	protected override void ConfigureQuery(IUpdateableRecord record, IList<string> fieldsList)
	{
		((CTSIndexQueryHelper)this).ConfigureQuery(record, fieldsList);
		IUpdateableField obj = record[m_inputSchemaTenantIdName];
		IUpdateableGuidField val = (IUpdateableGuidField)(object)((obj is IUpdateableGuidField) ? obj : null);
		val.GuidValue = m_hostTenantId;
		IUpdateableField obj2 = record[m_inputSchemaTrimHitsName];
		IUpdateableInt32Field val2 = (IUpdateableInt32Field)(object)((obj2 is IUpdateableInt32Field) ? obj2 : null);
		val2.Int32Value = 1;
		IUpdateableField obj3 = record[m_inputSchemaTrimOffsetName];
		IUpdateableInt32Field val3 = (IUpdateableInt32Field)(object)((obj3 is IUpdateableInt32Field) ? obj3 : null);
		val3.Int32Value = 0;
	}

	protected override bool ProcessNextQueryResult(IRecord record)
	{
		bool flag = false;
		try
		{
			if (record == null)
			{
				ULS.SendTraceTag(2457928u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Failed to process the query result. Input Record field is 'null'");
				return false;
			}
			IField obj = record["Other"];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val != null)
			{
				IField obj2 = val[m_totalHitsFieldName];
				IInt64Field val2 = (IInt64Field)(object)((obj2 is IInt64Field) ? obj2 : null);
				if (val2 != null)
				{
					CrawlUpdateCount = val2.Int64Value;
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(2457929u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)15, componentName + " : No field containing 'TotalHits' was found.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2483986u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)20, componentName + " : Exception: {0} encountered while attempting to fetch the crawl update count for Container: {1}. StackTrace: {2}", new object[3]
			{
				ex.GetType(),
				string.Equals(m_propertyFieldName, "PreferredName", StringComparison.OrdinalIgnoreCase) ? "Auxilliary" : "Core",
				ex.StackTrace
			});
		}
		return flag;
	}
}
