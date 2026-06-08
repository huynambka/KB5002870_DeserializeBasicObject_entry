using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Core;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class DeepLinksQueryHelper : CTSIndexQueryHelper
{
	private const string sViewTitleSeparator = " - ";

	private const string sInputName = "input";

	private const string sSecurityPreFilterName = "securityprefilter";

	private const string sMarsLookupName = "marsLookup";

	private const string sResultOutputName = "resultOutput";

	private const string sQueryOutputName = "queryOutput";

	private const string sTimeoutFieldName = "Timeout";

	private const string sInputSchemaQueryTreeName = "QueryTree";

	private const string sInputSchemaTenantIdName = "TenantId";

	private const string sInputSchemaTrimHitsName = "TrimHits";

	private const string sInputSchemaTrimOffsetName = "TrimOffset";

	private const string sInputSchemaTreeNodeType = "TreeNode";

	private const string sInputSchemaInt32Type = "Int32";

	private const string sInputSchemaListStringType = "List<String>";

	private const string sInputSchemaGuidType = "Guid";

	private const string sInputSchemaStringType = "String";

	private const string sInputSchemaDocACLName = "docacl";

	private const string sMetadataOutputFieldName = "Metadata";

	private const string sCorrelationIdFieldName = "CorrelationId";

	private const string sExtraFieldsFieldName = "ExtraFields";

	private const string sInputIndexSystemFieldName = "IndexSystem";

	private const string sPropertyBagFieldName = "PropertyBag";

	private const string sPropertyBagType = "Bucket";

	private static string componentName = typeof(DeepLinksQueryHelper).Name;

	private static readonly string sPathFieldName = "OriginalPath";

	private static readonly string sTitleFieldName = "Title";

	private static readonly string sSiteTitleFieldName = "SiteTitle";

	private static readonly string sIndexDocIdFieldName = "IndexDocId";

	private Dictionary<string, string> m_dDeepLinks;

	private string m_docacl;

	private Guid m_hostTenantId;

	private Guid m_correlationId;

	private string m_routingId;

	public DeepLinksQueryHelper(IEvaluationService service, IOperatorDecorator decorator, Dictionary<string, string> dDeepLinks, string docacl, Guid tenantId, Guid correlationId, string routingId)
		: base(service, decorator)
	{
		m_dDeepLinks = dDeepLinks;
		m_docacl = docacl;
		m_hostTenantId = tenantId;
		m_correlationId = correlationId;
		m_routingId = routingId;
	}

	protected override TreeNode CreateQueryTree()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (string key in m_dDeepLinks.Keys)
		{
			ScopeNode val2 = new ScopeNode(sIndexDocIdFieldName);
			((UnaryNode)val2).Node = (TreeNode)(object)new NumericNode<long>
			{
				Value = long.Parse(key)
			};
			ScopeNode val3 = val2;
			((GroupNode)val).AddNode((TreeNode)(object)val3);
		}
		return (TreeNode)(object)val;
	}

	protected override OperatorFlow GetQueryFlow()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		InputOperator val = new InputOperator();
		((OperatorBase)(object)val).Label = "input";
		val.InputName = "input";
		val.Schema = new FieldDefinition[9]
		{
			new FieldDefinition("QueryTree", "TreeNode", canBeNull: false),
			new FieldDefinition("TenantId", "Guid", canBeNull: false),
			new FieldDefinition("TrimHits", "Int32", canBeNull: false),
			new FieldDefinition("TrimOffset", "Int32", canBeNull: false),
			new FieldDefinition("docacl", "String", canBeNull: false),
			new FieldDefinition("CorrelationId", "Guid", canBeNull: false),
			new FieldDefinition("Timeout", "Int32", canBeNull: false),
			new FieldDefinition("ExtraFields", "List<String>", canBeNull: true),
			new FieldDefinition("PropertyBag", "Bucket", canBeNull: false)
		};
		InputOperator val2 = val;
		SecurityPreFilterOperator val3 = new SecurityPreFilterOperator();
		((OperatorBase)(object)val3).Label = "securityprefilter";
		val3.QueryTreeFieldName = "QueryTree";
		val3.SecurityFieldName = "docacl";
		SecurityPreFilterOperator val4 = val3;
		OperatorBase operatorBase = base._decorator.CreateSingleOperator(base.tenantIndexSystemMapperExpression[0]);
		MarsLookupOperator marsLookupOperator = new MarsLookupOperator();
		marsLookupOperator.Label = "marsLookup";
		marsLookupOperator.QueryTreeFieldName = "QueryTree";
		marsLookupOperator.TenantIdFieldName = "TenantId";
		marsLookupOperator.TrimHitsFieldName = "TrimHits";
		marsLookupOperator.TrimOffsetFieldName = "TrimOffset";
		marsLookupOperator.ResultOutputLabel = "resultOutput";
		marsLookupOperator.QueryRecordOutputLabel = "queryOutput";
		marsLookupOperator.MetadataOutputFieldName = "Metadata";
		marsLookupOperator.CorrelationIdFieldName = "CorrelationId";
		marsLookupOperator.TimeoutFieldName = "Timeout";
		marsLookupOperator.Hints = (QueryHints)1;
		marsLookupOperator.ExtraFieldsFieldName = "ExtraFields";
		marsLookupOperator.IndexSystemFieldName = "IndexSystem";
		marsLookupOperator.ClaimSetFieldName = "docacl";
		marsLookupOperator.PropertyBagFieldName = "PropertyBag";
		MarsLookupOperator marsLookupOperator2 = marsLookupOperator;
		OutputOperator val5 = new OutputOperator();
		((OperatorBase)(object)val5).Label = "queryOutput";
		val5.OutputName = "queryOutput";
		OutputOperator val6 = val5;
		OutputOperator val7 = new OutputOperator();
		((OperatorBase)(object)val7).Label = "resultOutput";
		val7.OutputName = "resultOutput";
		OutputOperator val8 = val7;
		OperatorFlow operatorFlow = new OperatorFlow((OperatorBase)(object)val2, (OperatorBase)(object)val4, operatorBase, marsLookupOperator2, (OperatorBase)(object)val6, (OperatorBase)(object)val8);
		operatorFlow.AddEdge((OperatorBase)(object)val2, (OperatorBase)(object)val4);
		operatorFlow.AddEdge((OperatorBase)(object)val4, operatorBase);
		operatorFlow.AddEdge(operatorBase, marsLookupOperator2);
		operatorFlow.AddEdge(marsLookupOperator2, (OperatorBase)(object)val6);
		operatorFlow.AddEdge(marsLookupOperator2, (OperatorBase)(object)val8);
		return operatorFlow;
	}

	protected override IList<string> QueryProperties()
	{
		return new string[4] { sPathFieldName, sTitleFieldName, sSiteTitleFieldName, sIndexDocIdFieldName };
	}

	protected override void ConfigureQuery(IUpdateableRecord record, IList<string> fieldsList)
	{
		((CTSIndexQueryHelper)this).ConfigureQuery(record, fieldsList);
		IUpdateableField obj = record["TenantId"];
		IUpdateableGuidField val = (IUpdateableGuidField)(object)((obj is IUpdateableGuidField) ? obj : null);
		val.GuidValue = m_hostTenantId;
		IUpdateableField obj2 = record["TrimHits"];
		IUpdateableInt32Field val2 = (IUpdateableInt32Field)(object)((obj2 is IUpdateableInt32Field) ? obj2 : null);
		val2.Int32Value = m_dDeepLinks.Count;
		IUpdateableField obj3 = record["TrimOffset"];
		IUpdateableInt32Field val3 = (IUpdateableInt32Field)(object)((obj3 is IUpdateableInt32Field) ? obj3 : null);
		val3.Int32Value = 0;
		IUpdateableField obj4 = record["docacl"];
		IUpdateableStringField val4 = (IUpdateableStringField)(object)((obj4 is IUpdateableStringField) ? obj4 : null);
		val4.StringValue = m_docacl;
		IUpdateableField obj5 = record["PropertyBag"];
		IUpdateableBucketField val5 = (IUpdateableBucketField)(object)((obj5 is IUpdateableBucketField) ? obj5 : null);
		val5.AddField("RoutingId", (IField)(object)StandardFields.GetStandardStringField(m_routingId), (ITypeDescriptor)(object)BuiltInTypes.StringType);
	}

	protected override void ConfigureCorrelationId(IUpdateableGuidField correlationIdField)
	{
		correlationIdField.GuidValue = m_correlationId;
	}

	protected override bool ProcessNextQueryResult(IRecord record)
	{
		bool result = true;
		try
		{
			if (record == null)
			{
				ULS.SendTraceTag(2199954u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to process the query result. Input Record field is 'null'");
				return false;
			}
			IField obj = record[MarsLookupUtils.ResultOtherFieldName];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(4321430u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Failed to process the query result. Bucket field is 'null'");
				return false;
			}
			IField obj2 = val[sPathFieldName];
			IStringField val2 = (IStringField)(object)((obj2 is IStringField) ? obj2 : null);
			IField obj3 = val[sTitleFieldName];
			IStringField val3 = (IStringField)(object)((obj3 is IStringField) ? obj3 : null);
			IField obj4 = val[sSiteTitleFieldName];
			IStringField val4 = (IStringField)(object)((obj4 is IStringField) ? obj4 : null);
			IField obj5 = val[sIndexDocIdFieldName];
			IInt64Field val5 = (IInt64Field)(object)((obj5 is IInt64Field) ? obj5 : null);
			if (val2 == null)
			{
				ULS.SendTraceTag(2199955u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to process the query result. Field:{0} is 'null'", new object[1] { sPathFieldName });
				return false;
			}
			if (val3 == null)
			{
				ULS.SendTraceTag(2199956u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to process the query result. Field:{0} is 'null'", new object[1] { sTitleFieldName });
				return false;
			}
			if (val5 == null)
			{
				ULS.SendTraceTag(2199957u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to process the query result. Field:{0} is 'null'", new object[1] { sIndexDocIdFieldName });
				return false;
			}
			if (val4 == null)
			{
				ULS.SendTraceTag(2228831u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Failed to process the query result. Field:{0} is 'null'", new object[1] { sSiteTitleFieldName });
				return false;
			}
			string stringValue = val2.StringValue;
			string text = val3.StringValue;
			string stringValue2 = val4.StringValue;
			string key = val5.Int64Value.ToString();
			if (string.IsNullOrEmpty(stringValue) || string.IsNullOrEmpty(text))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(stringValue2) && text.Length > stringValue2.Length + " - ".Length && text.StartsWith(stringValue2, StringComparison.Ordinal) && text.Substring(stringValue2.Length).StartsWith(" - ", StringComparison.Ordinal))
			{
				text = text.Substring(stringValue2.Length + " - ".Length);
			}
			stringValue = stringValue.Replace("%", "%%");
			stringValue = stringValue.Replace(" ", "%20");
			text = text.Replace("%", "%%");
			text = text.Replace(" ", "%20");
			if (m_dDeepLinks.ContainsKey(key))
			{
				m_dDeepLinks[key] = stringValue + " " + text;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2199958u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Exception: {0} encountered while attempting to process security trimmed deeplinks.", new object[1] { Logs.ExceptionInfo(ex) });
			result = false;
		}
		return result;
	}
}
