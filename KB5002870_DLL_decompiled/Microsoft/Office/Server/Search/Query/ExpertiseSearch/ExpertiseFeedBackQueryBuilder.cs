using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Core;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

internal class ExpertiseFeedBackQueryBuilder : CTSIndexQueryHelper
{
	private const string m_inputName = "input";

	private const string m_stemmerName = "stemmer";

	private const string m_marsLookupName = "marsLookup";

	private const string m_resultOutputName = "resultOutput";

	private const string m_queryOutputName = "queryOutput";

	private const string m_timeoutFieldName = "Timeout";

	private const string m_inputSchemaQueryTreeName = "QueryTree";

	private const string m_inputSchemaTenantIdName = "TenantId";

	private const string m_inputSchemaIndexSystemFieldName = "IndexSystem";

	private const string m_inputSchemaTrimHitsName = "TrimHits";

	private const string m_inputSchemaTrimOffsetName = "TrimOffset";

	private const string m_inputSchemaRankingModelIdName = "RankingModelId";

	private const string m_inputSchemaLanguageFieldName = "Language";

	private const string m_inputSchemaSortFieldName = "SortList";

	private const string m_inputSchemaExtraFieldsFieldName = "ExtraFields";

	private const string m_inputSchemaTreeNodeType = "TreeNode";

	private const string m_inputSchemaInt32Type = "Int32";

	private const string m_inputSchemaStringType = "String";

	private const string m_inputSchemaGuidType = "Guid";

	private const string m_inputSchemaListStringType = "List<String>";

	private const string m_metadataOutputFieldName = "Metadata";

	private const string m_correlationIdFieldName = "CorrelationId";

	private static string componentName = typeof(ExpertiseFeedBackQueryBuilder).Name;

	private TreeNode m_inputQueryTree;

	private TreeNode m_expertiseQueryTree;

	private IList<string> m_selectProperties;

	private QueryWord m_queryWord;

	private int m_maxRowLimit;

	private Guid m_tenantId;

	private Guid m_searchApplicationId;

	private string m_rankingModelId;

	private Guid m_correlationId;

	private Guid m_parCorrelationId;

	private IList<string> m_refinementFilters;

	private int m_docRank;

	internal IQueryPipelineService QueryPipelineService { get; private set; }

	public ExpertiseFeedBackQueryBuilder(IEvaluationService evaluationService, IOperatorDecorator decorator, IQueryPipelineService queryPipelineService, TreeNode queryTree, IList<string> searchProperties, QueryWord queryWordContainer, int maxRowCount, Guid tenantId, Guid searchApplicationId, string rankingModelId, Guid correlationId, IList<string> refinementFilters)
		: base(evaluationService, decorator)
	{
		m_inputQueryTree = queryTree;
		m_selectProperties = searchProperties;
		m_queryWord = queryWordContainer;
		m_maxRowLimit = ((maxRowCount > Constants.DefaultExpertiseMaximumRowLimit) ? Constants.DefaultExpertiseMaximumRowLimit : maxRowCount);
		m_tenantId = tenantId;
		m_searchApplicationId = searchApplicationId;
		m_rankingModelId = rankingModelId;
		m_refinementFilters = refinementFilters;
		m_parCorrelationId = correlationId;
		m_correlationId = Guid.NewGuid();
		QueryPipelineService = queryPipelineService;
		m_expertiseQueryTree = null;
		m_docRank = 0;
	}

	public bool ExecuteExpertiseQuery(out string statusMessage)
	{
		bool flag = true;
		statusMessage = null;
		string message = null;
		DateTime dateTime = DateTime.MinValue;
		DateTime maxValue = DateTime.MaxValue;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			dateTime = DateTime.UtcNow;
		}
		m_expertiseQueryTree = CreateExpertiseQueryTree(out message, ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100));
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			maxValue = DateTime.UtcNow;
			TimeSpan timeSpan = maxValue - dateTime;
			ULS.SendTraceTag(2199834u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "ExecuteExpertiseQuery_WatchAnalysis took time: {0} Milliseconds to build the expertise query tree.", new object[1] { timeSpan.TotalMilliseconds }));
		}
		if (m_expertiseQueryTree == null)
		{
			statusMessage = "Unable to build Query Tree for Expertise Feedback query." + message;
			return false;
		}
		ULS.SendTraceTag(2199836u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Executing expertise feedback query. CorrelationId: {0} Parent CorrelationId: {1}.", new object[2] { m_correlationId, m_parCorrelationId }));
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			dateTime = DateTime.UtcNow;
		}
		flag = ((CTSIndexQueryHelper)this).Execute();
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			maxValue = DateTime.UtcNow;
			TimeSpan timeSpan2 = maxValue - dateTime;
			ULS.SendTraceTag(2199837u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "ExecuteExpertiseQuery_WatchAnalysis took time: {0} Milliseconds to execute the feedback query.", new object[1] { timeSpan2.TotalMilliseconds }));
		}
		if (!flag)
		{
			statusMessage = "ExecuteExpertiseQuery has failed for one or more query records.";
		}
		return flag;
	}

	protected override OperatorFlow GetQueryFlow()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		InputOperator val = new InputOperator();
		((OperatorBase)(object)val).Label = "input";
		val.InputName = "input";
		val.Schema = new FieldDefinition[10]
		{
			new FieldDefinition("QueryTree", "TreeNode", canBeNull: false),
			new FieldDefinition("Language", "String", canBeNull: false),
			new FieldDefinition("RankingModelId", "String", canBeNull: false),
			new FieldDefinition("TenantId", "Guid", canBeNull: false),
			new FieldDefinition("TrimHits", "Int32", canBeNull: false),
			new FieldDefinition("TrimOffset", "Int32", canBeNull: false),
			new FieldDefinition("CorrelationId", "Guid", canBeNull: false),
			new FieldDefinition("SortList", "List<String>", canBeNull: false),
			new FieldDefinition("Timeout", "Int32", canBeNull: false),
			new FieldDefinition("ExtraFields", "List<String>", canBeNull: false)
		};
		InputOperator val2 = val;
		StemmerOperator stemmerOperator = new StemmerOperator();
		stemmerOperator.Label = "stemmer";
		stemmerOperator.InputField = "QueryTree";
		stemmerOperator.AnnotationName = Constants.TokenAnnotationName;
		stemmerOperator.LanguageField = "Language";
		stemmerOperator.StemmingMode = StemmerType.Optimized;
		stemmerOperator.MaxStemCount = Constants.MaxStemCount;
		stemmerOperator.StemWeight = Constants.StemWeight;
		StemmerOperator stemmerOperator2 = stemmerOperator;
		OperatorBase operatorBase = base._decorator.CreateSingleOperator(base.tenantIndexSystemMapperExpression[0]);
		MarsLookupOperator marsLookupOperator = new MarsLookupOperator();
		marsLookupOperator.Label = "marsLookup";
		marsLookupOperator.QueryTreeFieldName = "QueryTree";
		marsLookupOperator.RankingModelIdFieldName = "RankingModelId";
		marsLookupOperator.TenantIdFieldName = "TenantId";
		marsLookupOperator.TrimHitsFieldName = "TrimHits";
		marsLookupOperator.TrimOffsetFieldName = "TrimOffset";
		marsLookupOperator.ResultOutputLabel = "resultOutput";
		marsLookupOperator.QueryRecordOutputLabel = "queryOutput";
		marsLookupOperator.MetadataOutputFieldName = "Metadata";
		marsLookupOperator.CorrelationIdFieldName = "CorrelationId";
		marsLookupOperator.SortFieldName = "SortList";
		marsLookupOperator.TimeoutFieldName = "Timeout";
		marsLookupOperator.ExtraFieldsFieldName = "ExtraFields";
		marsLookupOperator.IndexSystemFieldName = "IndexSystem";
		MarsLookupOperator marsLookupOperator2 = marsLookupOperator;
		OutputOperator val3 = new OutputOperator();
		((OperatorBase)(object)val3).Label = "queryOutput";
		val3.OutputName = "queryOutput";
		OutputOperator val4 = val3;
		OutputOperator val5 = new OutputOperator();
		((OperatorBase)(object)val5).Label = "resultOutput";
		val5.OutputName = "resultOutput";
		val5.MaxMemoryInMegabytes = 12L;
		OutputOperator val6 = val5;
		OperatorFlow operatorFlow = new OperatorFlow((OperatorBase)(object)val2, stemmerOperator2, operatorBase, marsLookupOperator2, (OperatorBase)(object)val4, (OperatorBase)(object)val6);
		operatorFlow.AddEdge((OperatorBase)(object)val2, stemmerOperator2);
		operatorFlow.AddEdge(stemmerOperator2, operatorBase);
		operatorFlow.AddEdge(operatorBase, marsLookupOperator2);
		operatorFlow.AddEdge(marsLookupOperator2, (OperatorBase)(object)val4);
		operatorFlow.AddEdge(marsLookupOperator2, (OperatorBase)(object)val6);
		return operatorFlow;
	}

	protected override IList<string> QueryProperties()
	{
		return m_selectProperties;
	}

	protected override TreeNode CreateQueryTree()
	{
		return m_expertiseQueryTree;
	}

	protected override void ConfigureQuery(IUpdateableRecord record, IList<string> fieldsList)
	{
		((CTSIndexQueryHelper)this).ConfigureQuery(record, fieldsList);
		IUpdateableField obj = record["TenantId"];
		IUpdateableGuidField val = (IUpdateableGuidField)(object)((obj is IUpdateableGuidField) ? obj : null);
		val.GuidValue = m_tenantId;
		IUpdateableField obj2 = record["TrimHits"];
		IUpdateableInt32Field val2 = (IUpdateableInt32Field)(object)((obj2 is IUpdateableInt32Field) ? obj2 : null);
		val2.Int32Value = m_maxRowLimit;
		IUpdateableField obj3 = record["TrimOffset"];
		IUpdateableInt32Field val3 = (IUpdateableInt32Field)(object)((obj3 is IUpdateableInt32Field) ? obj3 : null);
		val3.Int32Value = 0;
		IUpdateableField obj4 = record["RankingModelId"];
		IUpdateableStringField val4 = (IUpdateableStringField)(object)((obj4 is IUpdateableStringField) ? obj4 : null);
		val4.StringValue = m_rankingModelId;
		IUpdateableField obj5 = record["Language"];
		IUpdateableStringField val5 = (IUpdateableStringField)(object)((obj5 is IUpdateableStringField) ? obj5 : null);
		val5.StringValue = m_queryWord.QueryLanguage;
		IUpdateableListField<string> val6 = record["SortList"] as IUpdateableListField<string>;
		val6.List = Constants.DefaultExpertiseSortProperties;
	}

	protected override void ConfigureCorrelationId(IUpdateableGuidField correlationIdField)
	{
		correlationIdField.GuidValue = m_correlationId;
	}

	protected override bool ProcessNextQueryResult(IRecord record)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		try
		{
			if (record == null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2199838u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Expertise feedback query record is 'null'. Unable to mine expertise information");
				}
				return false;
			}
			IField obj = record[MarsLookupUtils.ResultOtherFieldName];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(4321421u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : Failed to retrieve any fields for the query.");
				return false;
			}
			m_docRank++;
			string title = null;
			string authors = null;
			string path = null;
			foreach (string selectProperty in m_selectProperties)
			{
				IField val2 = val[selectProperty];
				if (val2 == null || val2.IsNull())
				{
					continue;
				}
				if (val2 is IStringField)
				{
					string stringValue = ((IStringField)val2).StringValue;
					if (string.Equals(selectProperty, "Title"))
					{
						title = stringValue;
					}
					else if (string.Equals(selectProperty, "Path"))
					{
						path = stringValue;
					}
				}
				else
				{
					if (!(val2 is IListField))
					{
						continue;
					}
					IListField val3 = (IListField)(object)((val2 is IListField) ? val2 : null);
					if (val3.Count > 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						for (int i = 0; i < val3.Count; i++)
						{
							stringBuilder.Append(val3[i].Value).Append(Constants.MultiValuePropDelimiter);
						}
						authors = stringBuilder.ToString();
					}
				}
			}
			m_queryWord.AddItem(authors, title, path, m_docRank);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2199839u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Exception: <name>{0}</name> encountered while attempting to execute the expertise feedback query.", new object[1] { ex.Message });
			result = false;
		}
		return result;
	}

	private static string ExtractRefinementFilter(string rawString)
	{
		if (string.IsNullOrEmpty(rawString))
		{
			return null;
		}
		string result = null;
		Match match = Constants.RefinementExtractorRegex.Match(rawString);
		if (match.Success)
		{
			if (string.IsNullOrEmpty(match.Value))
			{
				return null;
			}
			int num = rawString.IndexOf(match.Value);
			if (num > 0)
			{
				result = rawString.Substring(0, num);
			}
		}
		return result;
	}

	private TreeNode CreateExpertiseQueryTree(out string message, bool isLoggingEnabled)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		message = null;
		TreeNode val = m_inputQueryTree.DeepCopy();
		if (val == null)
		{
			if (isLoggingEnabled)
			{
				message = string.Format(CultureInfo.InvariantCulture, "Deep Copy of the input query tree: {0} generates an invalid tree: {1}.", new object[2] { m_inputQueryTree, val });
			}
			return null;
		}
		TreeNode val2 = UpdateQueryTree(val, null, Constants.ContentClassManagedPropertyName);
		if (val2 == null)
		{
			if (isLoggingEnabled)
			{
				message = string.Format(CultureInfo.InvariantCulture, "UpdateQueryTree was unable to update the input query tree: {0}.", new object[1] { val });
			}
			return null;
		}
		if (m_refinementFilters != null && m_refinementFilters.Count > 0)
		{
			foreach (string refinementFilter in m_refinementFilters)
			{
				string text = ExtractRefinementFilter(refinementFilter);
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				TreeNode val3 = UpdateQueryTree(val, null, text);
				if (val3 != null)
				{
					break;
				}
			}
		}
		TreeNode val4 = CreateFileExtensionRestrictionTree();
		if (val4 == null)
		{
			if (isLoggingEnabled)
			{
				message = string.Format(CultureInfo.InvariantCulture, "Failed to create an restriction tree for File extensions: {0}.", new object[1] { val4 });
			}
			return null;
		}
		AndNode val5 = new AndNode();
		((GroupNode)val5).AddNode(val);
		((GroupNode)val5).AddNode(val4);
		if (isLoggingEnabled)
		{
			message = string.Format(CultureInfo.InvariantCulture, "{0}.", new object[1] { ((object)val5).ToString() });
		}
		return (TreeNode)(object)val5;
	}

	private TreeNode CreateFileExtensionRestrictionTree()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		OrNode val = new OrNode();
		foreach (string defaultExpertiseFileExtensionType in Constants.DefaultExpertiseFileExtensionTypes)
		{
			ScopeNode val2 = new ScopeNode(Constants.FileExtensionManagedPropertyName);
			StringNode val3 = new StringNode(defaultExpertiseFileExtensionType);
			val3.Linguistics = false;
			val3.Wildcard = false;
			val3.Mode = (StringOperatorMode)1;
			((UnaryNode)val2).Node = (TreeNode)(object)val3;
			ScopeNode val4 = val2;
			((GroupNode)val).AddNode((TreeNode)(object)val4);
		}
		return (TreeNode)(object)val;
	}

	private TreeNode UpdateQueryTree(TreeNode curNode, TreeNode parNode, string scopeClassName)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		if (curNode == null)
		{
			return null;
		}
		if (((object)curNode).GetType() == typeof(ScopeNode))
		{
			ScopeNode val = (ScopeNode)(object)((curNode is ScopeNode) ? curNode : null);
			if (val.Scope.Equals(scopeClassName, StringComparison.OrdinalIgnoreCase))
			{
				TreeNode firstChild = ((TreeNode)val).FirstChild;
				if (firstChild != null)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
					{
						ULS.SendTraceTag(2450701u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "UpdateQueryTree: Found ScopeNode which meets the property Restriction: {0}. Altering the Query Tree", new object[1] { scopeClassName }));
					}
					NotNode val2 = new NotNode();
					((UnaryNode)val2).Node = (TreeNode)(object)val;
					TreeNode firstChild2 = (TreeNode)(object)val2;
					if (parNode != null)
					{
						parNode.FirstChild = firstChild2;
					}
					return (TreeNode)(object)val;
				}
				return null;
			}
			TreeNode val3 = null;
			if ((val3 = UpdateQueryTree(curNode.NextSibling, parNode, scopeClassName)) != null)
			{
				return val3;
			}
			return null;
		}
		TreeNode val4 = null;
		if ((val4 = UpdateQueryTree(curNode.FirstChild, curNode, scopeClassName)) != null)
		{
			return val4;
		}
		return UpdateQueryTree(curNode.NextSibling, parNode, scopeClassName);
	}
}
