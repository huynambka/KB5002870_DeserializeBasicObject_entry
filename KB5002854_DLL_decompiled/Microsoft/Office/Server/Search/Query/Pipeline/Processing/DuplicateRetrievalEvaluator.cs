using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Core;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.RichFields;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Ceres.SearchCore.Services.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class DuplicateRetrievalEvaluator : QueryPipelineEvaluatorBase<DuplicateRetrievalOperator>
{
	private sealed class DuplicateRetrievalProducer : QueryPipelineProducerBase<DuplicateRetrievalOperator>
	{
		private readonly IEvaluationService m_evaluationService;

		private readonly IOperatorDecorator m_decorator;

		private int m_queryTreeFieldPos;

		private int m_duplicatesQueryFieldPos;

		private int m_collapseSpecificationFieldPos;

		private int m_trimDuplicatesIncludeIdFieldPos;

		private int m_correlationIdFieldPos;

		private int m_tenantIdFieldPos;

		private int m_indexSystemFieldPos;

		private int m_searchApplicationIdFieldPosition;

		private int m_languageFieldPos;

		private Guid m_correlationId = Guid.Empty;

		private Guid m_tenantId = Guid.Empty;

		private string m_indexSystem;

		private string m_language;

		private readonly IQueryPipelineService m_queryPipelineService;

		internal DuplicateRetrievalProducer(IQueryPipelineService service, IOperatorDecorator decorator, IEvaluationService evaluationService, DuplicateRetrievalOperator op)
			: base(service)
		{
			m_evaluationService = evaluationService;
			m_decorator = decorator;
			m_queryPipelineService = service;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			m_queryTreeFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.QueryTreeFieldName);
			m_duplicatesQueryFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.DuplicatesQueryFieldName);
			m_collapseSpecificationFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.CollapseSpecificationFieldName);
			m_trimDuplicatesIncludeIdFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.TrimDuplicatesIncludeIdFieldName);
			m_correlationIdFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.CorrelationIdFieldName);
			m_tenantIdFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.TenantIdFieldName);
			m_indexSystemFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.IndexSystemFieldName);
			m_searchApplicationIdFieldPosition = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			m_languageFieldPos = ((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<DuplicateRetrievalOperator>)(object)this).Operator.LanguageField);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Expected O, but got Unknown
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected O, but got Unknown
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Expected O, but got Unknown
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected O, but got Unknown
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Expected O, but got Unknown
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Expected O, but got Unknown
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Expected O, but got Unknown
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Expected O, but got Unknown
			IUpdateableTreeNodeField val = (IUpdateableTreeNodeField)((IFieldTuple)record)[m_queryTreeFieldPos];
			TreeNode val2 = val.TreeNode;
			bool flag = false;
			IBooleanField val3 = (IBooleanField)((IFieldTuple)record)[m_duplicatesQueryFieldPos];
			if (!((IField)val3).IsNull())
			{
				flag = val3.BooleanValue;
			}
			long num = 0L;
			IInt64Field val4 = (IInt64Field)((IFieldTuple)record)[m_trimDuplicatesIncludeIdFieldPos];
			if (!((IField)val4).IsNull())
			{
				num = val4.Int64Value;
			}
			IUpdateableStringField val5 = null;
			if (m_collapseSpecificationFieldPos > 0)
			{
				val5 = (IUpdateableStringField)((IFieldTuple)record)[m_collapseSpecificationFieldPos];
			}
			IGuidField val6 = (IGuidField)((IFieldTuple)record)[m_correlationIdFieldPos];
			if (!((IField)val6).IsNull() && val6.GuidValue.HasValue)
			{
				m_correlationId = val6.GuidValue.Value;
			}
			IGuidField val7 = (IGuidField)((IFieldTuple)record)[m_tenantIdFieldPos];
			if (!((IField)val7).IsNull() && val7.GuidValue.HasValue)
			{
				m_tenantId = val7.GuidValue.Value;
			}
			IStringField val8 = (IStringField)((IFieldTuple)record)[m_indexSystemFieldPos];
			if (!((IField)val8).IsNull())
			{
				m_indexSystem = val8.StringValue;
			}
			IStringField val9 = (IStringField)((IFieldTuple)record)[m_languageFieldPos];
			if (!((IField)val9).IsNull())
			{
				m_language = val9.StringValue;
			}
			if (flag || num > 0)
			{
				Guid guid = Guid.Empty;
				IGuidField val10 = (IGuidField)((IFieldTuple)record)[m_searchApplicationIdFieldPosition];
				if (!((IField)val10).IsNull())
				{
					guid = val10.GuidValue ?? Guid.Empty;
				}
				ULSEvent.eventQueryTagCustom.Send(guid.ToString(), m_correlationId.ToString(), "duplicate");
			}
			if (flag)
			{
				ULS.SendTraceTag(930010u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "DuplicateRetrievalEvaluator: Evaluating duplicates query");
				val2 = ConvertDuplicatesNodes(val2);
				if (val5 != null && !((IField)val5).IsNull())
				{
					val5.StringValue = string.Empty;
				}
			}
			if (num > 0)
			{
				AndNode val11 = new AndNode();
				DocumentSignatureRetriever documentSignatureRetriever = new DocumentSignatureRetriever(m_evaluationService, m_decorator, m_queryPipelineService, m_correlationId, m_tenantId, m_indexSystem, m_language, num);
				TreeNode tree = documentSignatureRetriever.GetTree();
				if (tree != null)
				{
					((GroupNode)val11).AddNode(val2);
					((GroupNode)val11).AddNode(tree);
					val2 = (TreeNode)(object)val11;
					if (val5 != null && !((IField)val5).IsNull())
					{
						val5.StringValue = string.Empty;
					}
				}
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199959u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : DuplicateRetrievalProducer: Transformed tree.");
			}
			val.TreeNode = val2;
			((TransformationBasedProducer<DuplicateRetrievalOperator>)this).SetNextRecord();
		}

		private TreeNode ConvertDuplicatesNodes(TreeNode treeNode)
		{
			if (treeNode == null)
			{
				return treeNode;
			}
			long result = 0L;
			string text = null;
			if (((object)treeNode).GetType() == typeof(ScopeNode))
			{
				ScopeNode val = (ScopeNode)(object)((treeNode is ScopeNode) ? treeNode : null);
				if (val.Scope.Equals("Duplicates", StringComparison.OrdinalIgnoreCase))
				{
					TreeNode firstChild = ((TreeNode)val).FirstChild;
					if (firstChild != null)
					{
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
						{
							ULS.SendTraceTag(2199960u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : DuplicateRetrievalEvaluator: Found duplicates node");
						}
						if (((object)firstChild).GetType() == typeof(StringNode))
						{
							StringNode val2 = (StringNode)(object)((firstChild is StringNode) ? firstChild : null);
							if (!long.TryParse(val2.Text, out result))
							{
								result = 0L;
								text = val2.Text;
							}
						}
						else if (((object)firstChild).GetType() == typeof(NumericNode<int>))
						{
							NumericNode<int> val3 = firstChild as NumericNode<int>;
							result = val3.Value;
						}
						else if (((object)firstChild).GetType() == typeof(NumericNode<long>))
						{
							NumericNode<long> val4 = firstChild as NumericNode<long>;
							result = val4.Value;
						}
						else
						{
							ULS.SendTraceTag(2199961u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : DuplicateRetrievalEvaluator: Duplicates node is of string or numeric type. Not evaluating duplicates");
							ULS.SendTraceTag(930011u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DuplicateRetrievalEvaluator: Duplicates node is of string or numeric type. Not evaluating duplicates");
						}
					}
				}
			}
			TreeNode val5 = null;
			DocumentSignatureRetriever documentSignatureRetriever = null;
			if (result > 0)
			{
				documentSignatureRetriever = new DocumentSignatureRetriever(m_evaluationService, m_decorator, m_queryPipelineService, m_correlationId, m_tenantId, m_indexSystem, m_language, result);
			}
			else if (!string.IsNullOrEmpty(text))
			{
				documentSignatureRetriever = new DocumentSignatureRetriever(m_evaluationService, m_decorator, m_queryPipelineService, m_correlationId, m_tenantId, m_indexSystem, m_language, text);
			}
			if (documentSignatureRetriever != null)
			{
				val5 = documentSignatureRetriever.GetTree();
			}
			if (val5 != null)
			{
				val5.NextSibling = treeNode.NextSibling;
				treeNode = val5;
			}
			treeNode.FirstChild = ConvertDuplicatesNodes(treeNode.FirstChild);
			treeNode.NextSibling = ConvertDuplicatesNodes(treeNode.NextSibling);
			return treeNode;
		}
	}

	private class DocumentSignatureRetriever : CTSIndexQueryHelper
	{
		private const string sInputName = "input";

		private const string sIndexTokenizerName = "indexTokenizer";

		private const string sMarsLookupName = "marsLookup";

		private const string sResultOutputName = "resultOutput";

		private const string sQueryOutputName = "queryOutput";

		private const string sTimeoutFieldName = "Timeout";

		private const string sInputSchemaQueryTreeName = "QueryTree";

		private const string sInputSchemaTenantIdName = "TenantId";

		private const string sInputSchemaIndexSystemName = "IndexSystem";

		private const string sInputSchemaTrimHitsName = "TrimHits";

		private const string sInputSchemaTrimOffsetName = "TrimOffset";

		private const string sInputSchemaTreeNodeType = "TreeNode";

		private const string sInputSchemaInt32Type = "Int32";

		private const string sInputSchemaListStringType = "List<String>";

		private const string sInputSchemaStringType = "String";

		private const string sInputSchemaGuidType = "Guid";

		private const string sMetadataOutputFieldName = "Metadata";

		private const string sCorrelationIdFieldName = "CorrelationId";

		private const string sLanguageFieldName = "Language";

		private const string sOperatorModeName = "Standalone";

		private const string sExtraFieldsFieldName = "ExtraFields";

		private const string m_inputSchemaPathName = "Path";

		private IQueryPipelineService m_queryPipelineService;

		private IMarsLookupService m_lookup;

		private Guid m_correlationId;

		private Guid m_tenantId;

		private string m_indexSystem;

		private string m_language;

		private long m_docId;

		private string m_docPath;

		private List<long> m_docSignatureList = new List<long>();

		internal DocumentSignatureRetriever(IEvaluationService service, IOperatorDecorator decorator, IQueryPipelineService queryPipelineService, Guid correlationId, Guid tenantId, string indexSystem, string language, string docPath)
			: base(service, decorator)
		{
			Init(service, queryPipelineService, correlationId, tenantId, indexSystem, language, docPath, 0L);
		}

		internal DocumentSignatureRetriever(IEvaluationService service, IOperatorDecorator decorator, IQueryPipelineService queryPipelineService, Guid correlationId, Guid tenantId, string indexSystem, string language, long docId)
			: base(service, decorator)
		{
			Init(service, queryPipelineService, correlationId, tenantId, indexSystem, language, null, docId);
		}

		private void Init(IEvaluationService service, IQueryPipelineService queryPipelineService, Guid correlationId, Guid tenantId, string indexSystem, string language, string docPath, long docId)
		{
			m_queryPipelineService = queryPipelineService;
			m_correlationId = correlationId;
			m_tenantId = tenantId;
			m_indexSystem = indexSystem;
			m_language = language;
			m_docId = docId;
			m_docPath = docPath;
			QueryConfiguration queryConfiguration = queryPipelineService.GetQueryConfiguration(correlationId);
			if (queryConfiguration != null)
			{
				m_lookup = queryConfiguration.GetMarsLookupService();
			}
		}

		internal TreeNode GetTree()
		{
			TreeNode result = null;
			if (m_docId > 0)
			{
				result = GetDocumentSignatureQueryTreeFromDocId();
			}
			else if (!string.IsNullOrEmpty(m_docPath))
			{
				result = GetDocumentSignatureQueryTreeFromPath();
			}
			return result;
		}

		private TreeNode GetDocumentSignatureQueryTreeFromDocId()
		{
			long generationId = -1L;
			int num = 60000;
			List<long> list = new List<long>();
			List<string> list2 = new List<string>();
			list.Add(m_docId);
			string item = "DocumentSignature";
			list2.Add(item);
			Guid guid = Guid.NewGuid();
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199962u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : DocumentSignatureRetriever: Retrieving duplicates from Mars Lookup for DocId={0}, CorrelationId={1}, FeedbackQueryCorrelationId={2}", new object[3]
				{
					m_docId,
					m_correlationId.ToString(),
					guid.ToString()
				});
			}
			Dictionary<long, IRecord> dictionary = null;
			ULS.CorrelationStart(guid);
			try
			{
				dictionary = DisplayResults.RetrieveRecords(list, list2, m_queryPipelineService, m_lookup, generationId, num, guid, m_tenantId, Guid.Empty, m_indexSystem, "DocId");
			}
			finally
			{
				ULS.CorrelationEnd();
			}
			if ((dictionary == null || dictionary.Count == 0) && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199963u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : No records received from GetDisplayRecsFromMarsLookup for docId {0}", new object[1] { m_docId });
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				foreach (KeyValuePair<long, IRecord> item2 in dictionary)
				{
					ULS.SendTraceTag(2199964u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Document signature record: " + item2.Value);
				}
			}
			IRecord val = null;
			if (dictionary.ContainsKey(m_docId))
			{
				val = dictionary[m_docId];
			}
			if (val != null)
			{
				IField val2 = val["DocumentSignature"];
				if (val2 != null)
				{
					IListField<long?> val3 = (IListField<long?>)(object)val2;
					if (val3 != null)
					{
						IEnumerable<long?> fieldEnumerable = val3.FieldEnumerable;
						foreach (long? item3 in fieldEnumerable)
						{
							if (item3.HasValue)
							{
								m_docSignatureList.Add(item3.Value);
							}
						}
					}
					else
					{
						ULS.SendTraceTag(1062755u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DocumentSignature field must be of type IListField<Int64>. Received type is {0}", ((object)val2).GetType().ToString());
					}
				}
			}
			else
			{
				ULS.SendTraceTag(2199965u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : DocumentSignatureRetriever: No document signature records retrieved from the Mars Lookup Service for DocId={0}", new object[1] { m_docId });
				ULS.SendTraceTag(930012u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DocumentSignatureRetriever: No document signature records retrieved from the Mars Lookup Service for DocId={0}", m_docId);
			}
			return InternalGetDocumentSignatureQueryTree(m_docSignatureList);
		}

		private TreeNode GetDocumentSignatureQueryTreeFromPath()
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199966u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : DocumentSignatureRetriever: Retrieving duplicates from Mars Lookup Service for Path=\"<name>{0}</name>\"", new object[1] { m_docPath });
			}
			((CTSIndexQueryHelper)this).Execute();
			return InternalGetDocumentSignatureQueryTree(m_docSignatureList);
		}

		private TreeNode InternalGetDocumentSignatureQueryTree(List<long> docSignatureList)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Expected O, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			OrNode val = null;
			if (docSignatureList.Count > 0)
			{
				val = new OrNode();
				foreach (long docSignature in docSignatureList)
				{
					ScopeNode val2 = new ScopeNode("DocumentSignature");
					NumericNode<long> val3 = new NumericNode<long>();
					val3.Value = docSignature;
					NumericNode<long> node = val3;
					((UnaryNode)val2).Node = (TreeNode)(object)node;
					((GroupNode)val).AddNode((TreeNode)(object)val2);
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199967u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Document Signature constructed tree: " + ((object)val).ToString());
				}
			}
			else
			{
				ULS.SendTraceTag(2199968u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : DocumentSignatureRetriever: No DocumentSignatures found");
				ULS.SendTraceTag(930013u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DocumentSignatureRetriever: No DocumentSignatures found");
			}
			return (TreeNode)(object)val;
		}

		protected override TreeNode CreateQueryTree()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			ScopeNode val = new ScopeNode("Path");
			((UnaryNode)val).Node = (TreeNode)new TokenNode(UrlFunctions.NormalizePathUrlWithAppendix(m_docPath));
			ScopeNode value = val;
			TreeNodeField treeNodeField = new TreeNodeField();
			((UpdateableField)treeNodeField).Value = value;
			TreeNodeField treeNodeField2 = treeNodeField;
			return treeNodeField2.TreeNode;
		}

		protected override OperatorFlow GetQueryFlow()
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Expected O, but got Unknown
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Expected O, but got Unknown
			InputOperator val = new InputOperator();
			((OperatorBase)(object)val).Label = "input";
			val.InputName = "input";
			val.Schema = new FieldDefinition[9]
			{
				new FieldDefinition("QueryTree", "TreeNode", canBeNull: false),
				new FieldDefinition("TenantId", "Guid", canBeNull: false),
				new FieldDefinition("IndexSystem", "String", canBeNull: false),
				new FieldDefinition("TrimHits", "Int32", canBeNull: false),
				new FieldDefinition("TrimOffset", "Int32", canBeNull: false),
				new FieldDefinition("CorrelationId", "Guid", canBeNull: false),
				new FieldDefinition("Language", "String", canBeNull: false),
				new FieldDefinition("Timeout", "Int32", canBeNull: false),
				new FieldDefinition("ExtraFields", "List<String>", canBeNull: false)
			};
			InputOperator val2 = val;
			QueryIndexTokenizerOperator queryIndexTokenizerOperator = new QueryIndexTokenizerOperator();
			queryIndexTokenizerOperator.Label = "indexTokenizer";
			queryIndexTokenizerOperator.OperatorMode = "Standalone";
			queryIndexTokenizerOperator.LanguageField = "Language";
			queryIndexTokenizerOperator.QueryTreeFieldName = "QueryTree";
			queryIndexTokenizerOperator.ProcessScopes = true;
			QueryIndexTokenizerOperator queryIndexTokenizerOperator2 = queryIndexTokenizerOperator;
			MarsLookupOperator marsLookupOperator = new MarsLookupOperator();
			marsLookupOperator.Label = "marsLookup";
			marsLookupOperator.QueryTreeFieldName = "QueryTree";
			marsLookupOperator.TenantIdFieldName = "TenantId";
			marsLookupOperator.IndexSystemFieldName = "IndexSystem";
			marsLookupOperator.TrimHitsFieldName = "TrimHits";
			marsLookupOperator.TrimOffsetFieldName = "TrimOffset";
			marsLookupOperator.ResultOutputLabel = "resultOutput";
			marsLookupOperator.QueryRecordOutputLabel = "queryOutput";
			marsLookupOperator.MetadataOutputFieldName = "Metadata";
			marsLookupOperator.CorrelationIdFieldName = "CorrelationId";
			marsLookupOperator.TimeoutFieldName = "Timeout";
			marsLookupOperator.ExtraFieldsFieldName = "ExtraFields";
			MarsLookupOperator marsLookupOperator2 = marsLookupOperator;
			OutputOperator val3 = new OutputOperator();
			((OperatorBase)(object)val3).Label = "queryOutput";
			val3.OutputName = "queryOutput";
			OutputOperator val4 = val3;
			OutputOperator val5 = new OutputOperator();
			((OperatorBase)(object)val5).Label = "resultOutput";
			val5.OutputName = "resultOutput";
			OutputOperator val6 = val5;
			OperatorFlow operatorFlow = new OperatorFlow((OperatorBase)(object)val2, queryIndexTokenizerOperator2, marsLookupOperator2, (OperatorBase)(object)val4, (OperatorBase)(object)val6);
			operatorFlow.AddEdge((OperatorBase)(object)val2, queryIndexTokenizerOperator2);
			operatorFlow.AddEdge(queryIndexTokenizerOperator2, marsLookupOperator2);
			operatorFlow.AddEdge(marsLookupOperator2, (OperatorBase)(object)val4);
			operatorFlow.AddEdge(marsLookupOperator2, (OperatorBase)(object)val6);
			return operatorFlow;
		}

		protected override IList<string> QueryProperties()
		{
			return new string[1] { "DocumentSignature" };
		}

		protected override void ConfigureCorrelationId(IUpdateableGuidField correlationIdField)
		{
			correlationIdField.GuidValue = m_correlationId;
		}

		protected override void ConfigureQuery(IUpdateableRecord record, int chunkOffset, TreeNode treeNode, IList<string> fieldsList)
		{
			((CTSIndexQueryHelper)this).ConfigureQuery(record, chunkOffset, treeNode, fieldsList);
			IUpdateableField obj = record["TenantId"];
			IUpdateableGuidField val = (IUpdateableGuidField)(object)((obj is IUpdateableGuidField) ? obj : null);
			val.GuidValue = m_tenantId;
			IUpdateableField obj2 = record["IndexSystem"];
			IUpdateableStringField val2 = (IUpdateableStringField)(object)((obj2 is IUpdateableStringField) ? obj2 : null);
			val2.StringValue = m_indexSystem;
			IUpdateableField obj3 = record["Language"];
			IUpdateableStringField val3 = (IUpdateableStringField)(object)((obj3 is IUpdateableStringField) ? obj3 : null);
			val3.StringValue = m_language;
		}

		protected override void ConfigureQuery(IUpdateableRecord record, IList<string> fieldsList)
		{
			((CTSIndexQueryHelper)this).ConfigureQuery(record, fieldsList);
			IUpdateableField obj = record["TenantId"];
			IUpdateableGuidField val = (IUpdateableGuidField)(object)((obj is IUpdateableGuidField) ? obj : null);
			val.GuidValue = m_tenantId;
			IUpdateableField obj2 = record["IndexSystem"];
			IUpdateableStringField val2 = (IUpdateableStringField)(object)((obj2 is IUpdateableStringField) ? obj2 : null);
			val2.StringValue = m_indexSystem;
			IUpdateableField obj3 = record["Language"];
			IUpdateableStringField val3 = (IUpdateableStringField)(object)((obj3 is IUpdateableStringField) ? obj3 : null);
			val3.StringValue = m_language;
		}

		protected override bool ProcessNextQueryResult(IRecord record)
		{
			try
			{
				if (record == null)
				{
					ULS.SendTraceTag(930014u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DocumentSignatureRetriever: Failed to process the query result. Input Record field is null");
					return false;
				}
				IField obj = record[MarsLookupUtils.ResultOtherFieldName];
				IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
				if (val != null)
				{
					if (val["DocumentSignature"] is IListField<long?> val2)
					{
						IEnumerable<long?> fieldEnumerable = val2.FieldEnumerable;
						foreach (long? item in fieldEnumerable)
						{
							if (item.HasValue)
							{
								m_docSignatureList.Add(item.Value);
							}
						}
					}
					else
					{
						ULS.SendTraceTag(1062784u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "DocumentSignature field must be of type IListField<Int64?>.");
					}
				}
				else
				{
					ULS.SendTraceTag(4321431u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "No fields retrieved with query, cannot retrieve document signature.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2199970u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : DocumentSignatureRetriever: {0} " + Logs.ExceptionInfo(ex));
			}
			return true;
		}
	}

	internal const string DuplicatesManagedPropertyName = "Duplicates";

	internal const string DocumentSignatureManagedPropertyName = "DocumentSignature";

	private static string componentName = typeof(DuplicateRetrievalProducer).Name;

	private DuplicateRetrievalProducer _producer;

	public IEvaluationService EvaluationService { get; private set; }

	public IOperatorDecorator Decorator { get; private set; }

	internal DuplicateRetrievalEvaluator(IQueryPipelineService queryPipelineService, IEvaluationService evalulationService, IOperatorDecorator decorator)
		: base(queryPipelineService)
	{
		EvaluationService = evalulationService;
		Decorator = decorator;
		_producer = null;
	}

	protected override IRecordProducer GetProducer(DuplicateRetrievalOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		_producer = new DuplicateRetrievalProducer(base.QueryPipelineService, Decorator, EvaluationService, op);
		return (IRecordProducer)(object)_producer;
	}
}
