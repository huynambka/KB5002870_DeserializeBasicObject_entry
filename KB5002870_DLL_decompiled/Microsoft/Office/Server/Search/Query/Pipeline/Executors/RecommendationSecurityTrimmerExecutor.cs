using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.ServiceModel.Security;
using Microsoft.Ceres.ContentEngine.Util;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Engine.Executor;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Executors;

internal sealed class RecommendationSecurityTrimmerExecutor : QueryPipelineFlowExecutor
{
	private const string QueryTreeFieldName = "QueryTree";

	private const string QueryFieldName = "Query";

	private const string QueryTextFieldName = "QueryText";

	private const string RecommendedForScopeName = "recommendedfor";

	private const string PathScopeName = "Path";

	private const string AnalyticsPathScopeName = "AnalyticsPath";

	private const string RecommendationsSecurityTrimmingCategoryName = "RecommendationsSecurityTrimming";

	private const int MaxRecommendedForQueries = 200;

	private static string componentName = typeof(RecommendationSecurityTrimmerExecutor).FullName;

	private IUpdateableRecord secTrimQueryRecordHolder;

	private IUpdateableTreeNodeField queryTreeHolderField;

	private IUpdateableStringField queryHolderField;

	private IUpdateableStringField queryTextHolderField;

	private IndexLookupExecutor IndexLookupExecutor { get; set; }

	internal RecommendationSecurityTrimmerExecutor(FlowExecutorDescriptor descriptor, OperatorExecutorFactory operatorExecutorFactory, IQueryPipelineService queryPipelineService)
		: base(descriptor, operatorExecutorFactory, queryPipelineService)
	{
	}

	protected override OperatorGraph SetupGraph()
	{
		OperatorFlow operatorFlow = new OperatorFlow(base.InputOperator, base.OutputOperator);
		operatorFlow.AddEdge(base.InputOperator, base.OutputOperator);
		return operatorFlow;
	}

	protected override void SetupExecutors()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		FlowExecutorDescriptor descriptor = (FlowExecutorDescriptor)(object)new IndexLookupExecutorDescriptor(((FlowExecutor)this).Descriptor.InputDescriptor);
		QueryPipelineFlowExecutor executorForOperator = ((QueryPipelineComponent)base.QueryPipelineService).GetExecutorForOperator("IndexLookupExecutor", descriptor, base.ParentFlowName);
		IndexLookupExecutor = (IndexLookupExecutor)executorForOperator;
		queryTreeHolderField = (IUpdateableTreeNodeField)base.InputHolder.Holder["QueryTree"];
		queryHolderField = (IUpdateableStringField)base.InputHolder.Holder["Query"];
		queryTextHolderField = (IUpdateableStringField)base.InputHolder.Holder["QueryText"];
		secTrimQueryRecordHolder = ((IRecord)base.InputHolder.Holder).Descriptor.CreateUpdatableRecord();
		base.OutputProperties = base.InputHolder.OutputProperties;
	}

	protected override IRecord ExecuteCore(IRecord inputRecord)
	{
		StartTimer("RecommendationsSecurityTrimming");
		bool flag = DictionaryFunctions.GetResourceProperty("Microsoft.RecommendationsProperties", "securityTrimmingEnabled") != "False";
		IRecord val;
		try
		{
			val = base.InputHolder.ProcessRecord(inputRecord);
			if (flag)
			{
				val = RunRecommendationSecurityTrimming(val);
			}
		}
		finally
		{
			StopTimer("RecommendationsSecurityTrimming");
		}
		return val;
	}

	private IRecord RunRecommendationSecurityTrimming(IRecord record)
	{
		Dictionary<string, string> recommendedForUrls = null;
		FindRecommendedForUrls(queryTreeHolderField.TreeNode, ref recommendedForUrls);
		if (recommendedForUrls != null)
		{
			if (recommendedForUrls.Count > 200)
			{
				throw new SecurityAccessDeniedException("Recommendations");
			}
			IRecord val = DoSecurityTrimming(record, recommendedForUrls);
			if (val == null)
			{
				throw new SecurityAccessDeniedException("Recommendations");
			}
			record = val;
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2404998u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : No recommendedfor:URL to process");
		}
		return record;
	}

	private IRecord DoSecurityTrimming(IRecord record, Dictionary<string, string> recommendedForUrls)
	{
		IRecord recordForSecurityTrimming = GetRecordForSecurityTrimming(record, recommendedForUrls);
		if (recordForSecurityTrimming == null)
		{
			ULS.SendTraceTag(2404999u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not create record for security trimming");
			return null;
		}
		try
		{
			recordForSecurityTrimming = IndexLookupExecutor.Execute(recordForSecurityTrimming);
			IField obj = recordForSecurityTrimming["Metadata"];
			IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
			if (val == null)
			{
				ULS.SendTraceTag(2405000u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not retrieve query metadata from record");
				return null;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2405001u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Got metadata output");
				ULS.SendTraceTag(2405002u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Got record output");
			}
			string value = val["TotalHits"].Value.ToString();
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(2405003u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not retrieve total hits from field");
				return null;
			}
			int num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2405004u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Applied security trimming. Asked for {0} URIs, got {1} results.", new object[2] { recommendedForUrls.Count, num });
			}
			record = TrimRecommendedForUrlsFromQuery(recordForSecurityTrimming, recommendedForUrls);
			return record;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2405005u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Failed to send security trimming query : {0}", new object[1] { Logs.ExceptionInfo(ex) });
			return null;
		}
	}

	private IRecord TrimRecommendedForUrlsFromQuery(IRecord trimmedResultRecord, Dictionary<string, string> recommendedForUrls)
	{
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		ResultTableCollection resultTableCollectionValue = ((IResultTableCollectionField)trimmedResultRecord["result"]).ResultTableCollectionValue;
		HashSet<string> hashSet = new HashSet<string>();
		int num = 0;
		foreach (ResultTable item in resultTableCollectionValue)
		{
			foreach (DataRow row in item.Table.Rows)
			{
				string text = string.Empty;
				try
				{
					if (!DBNull.Value.Equals(row["AnalyticsPath"]))
					{
						text = (string)row["AnalyticsPath"];
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(5812898u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "Non-existing managed property is tried populated. {0} ", new object[1] { Logs.ExceptionInfo((Exception)ex) });
				}
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
				hashSet.Add(UrlFunctions.NormalizePathUrlWithAppendix((string)row["Path"]));
				num++;
			}
		}
		if (num > hashSet.Count)
		{
			ULS.SendTraceTag(2405006u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Results from security trimming query contained {0} duplicates", new object[1] { num - hashSet.Count });
		}
		IEnumerable<string> enumerable = recommendedForUrls.Keys.Except(hashSet);
		int num2 = enumerable.Count();
		if (num2 == 0)
		{
			return (IRecord)(object)base.InputHolder.Holder;
		}
		ULS.SendTraceTag(2405007u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, componentName + " : " + $"Applying security trimming. {num2} of {recommendedForUrls.Count} URI(s) will be trimmed from query");
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			foreach (string item2 in enumerable)
			{
				ULS.SendTraceTag(2405008u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "URL <name>{0}</name> was security trimmed", new object[1] { item2 }));
			}
		}
		TreeNode treeNode = queryTreeHolderField.TreeNode;
		AndNode val = new AndNode();
		string text2 = queryHolderField.StringValue;
		((GroupNode)val).AddNode(treeNode);
		foreach (string item3 in enumerable)
		{
			FilterNode val2 = CreateScopeFilterNode("recommendedfor", recommendedForUrls[item3], notFilter: true);
			((GroupNode)val).AddNode((TreeNode)(object)val2);
			text2 += string.Format(CultureInfo.InvariantCulture, " -{0}={1}", new object[2]
			{
				"recommendedfor",
				recommendedForUrls[item3]
			});
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2405009u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Modified QueryTree");
		}
		queryHolderField.StringValue = text2;
		queryTextHolderField.StringValue = text2;
		queryTreeHolderField.TreeNode = (TreeNode)(object)val;
		return (IRecord)(object)base.InputHolder.Holder;
	}

	private IRecord GetRecordForSecurityTrimming(IRecord record, Dictionary<string, string> recommendedForUrls)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		IUpdateableRecord rec = secTrimQueryRecordHolder;
		if (rec == null)
		{
			return null;
		}
		rec.UpdateFrom(record);
		rec["QueryTree"].Value = ((TreeNode)rec["QueryTree"].Value).DeepCopy();
		ReplaceFieldValue(ref rec, "Timeout", 5000);
		ReplaceFieldValue(ref rec, "TrimHits", 200);
		ReplaceFieldValue(ref rec, "TrimOffset", 0);
		ReplaceFieldValue(ref rec, "Query", string.Empty);
		ReplaceFieldValue(ref rec, "QueryText", string.Empty);
		ReplaceFieldValue(ref rec, "SearchTerms", string.Empty);
		ReplaceFieldValue(ref rec, "SummaryLength", 0);
		ReplaceFieldValue(ref rec, "TrimDuplicates", value: false);
		ReplaceFieldValue(ref rec, "MaxSnippetLength", 0);
		ReplaceFieldValue(ref rec, "DesiredSnippetLength", 0);
		ReplaceFieldValue(ref rec, "SelectProperties", new List<string> { "WorkId", "Path", "AnalyticsPath" });
		ReplaceFieldValue(ref rec, "PropertyBag", new List<KeyValuePair<FieldOccurrence, IField>>());
		ReplaceFieldValue(ref rec, "SortList", new List<string>());
		ReplaceFieldValue(ref rec, "RefinersList", new List<string>());
		ReplaceFieldValue(ref rec, "RefinersFromSharePoint", string.Empty);
		ReplaceFieldValue(ref rec, "Id", default(Guid).ToString());
		ReplaceFieldValue(ref rec, "SourceId", default(Guid));
		ReplaceFieldValue(ref rec, "CollapseSpecification", string.Empty);
		AndNode val = new AndNode();
		OrNode val2 = new OrNode();
		foreach (string key in recommendedForUrls.Keys)
		{
			FilterNode val3 = CreateScopeFilterNode("Path", key);
			((GroupNode)val2).AddNode((TreeNode)(object)val3);
			FilterNode val4 = CreateScopeFilterNode("AnalyticsPath", key);
			((GroupNode)val2).AddNode((TreeNode)(object)val4);
		}
		((GroupNode)val).AddNode((TreeNode)(object)val2);
		TreeNode contentClassFilterNode = LinguisticQueryProcessingUtils.GetContentClassFilterNode(queryTreeHolderField.TreeNode);
		if (contentClassFilterNode != null)
		{
			((GroupNode)val).AddNode(contentClassFilterNode);
		}
		rec["QueryTree"].Value = val;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2405011u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : New record for trimming");
		}
		return (IRecord)(object)rec;
	}

	private static FilterNode CreateScopeFilterNode(string scope, string filter, bool notFilter = false)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		FilterNode val = new FilterNode();
		ScopeNode val2 = new ScopeNode(scope);
		TokenNode node = new TokenNode(filter);
		if (notFilter)
		{
			NotNode val3 = new NotNode();
			((UnaryNode)val3).Node = (TreeNode)(object)val2;
			NotNode node2 = val3;
			((UnaryNode)val).Node = (TreeNode)(object)node2;
		}
		else
		{
			((UnaryNode)val).Node = (TreeNode)(object)val2;
		}
		((UnaryNode)val2).Node = (TreeNode)(object)node;
		return val;
	}

	private void ReplaceFieldValue<T>(ref IUpdateableRecord rec, string fieldName, T value)
	{
		try
		{
			rec[fieldName].Value = value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2405012u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Could not override query field: {0}", new object[1] { Logs.ExceptionInfo(ex) });
		}
	}

	private void FindRecommendedForUrls(TreeNode treeNode, ref Dictionary<string, string> recommendedForUrls)
	{
		if (treeNode == null)
		{
			return;
		}
		if (((object)treeNode).GetType() == typeof(ScopeNode))
		{
			ScopeNode val = (ScopeNode)(object)((treeNode is ScopeNode) ? treeNode : null);
			if (val.Scope == "recommendedfor")
			{
				TreeNode firstChild = ((TreeNode)val).FirstChild;
				if (((object)firstChild).GetType() == typeof(BoundaryNode))
				{
					firstChild = firstChild.FirstChild;
				}
				if (firstChild != null && ((object)firstChild).GetType() == typeof(TokenNode))
				{
					TokenNode val2 = (TokenNode)(object)((firstChild is TokenNode) ? firstChild : null);
					string token = val2.Token;
					if (!string.IsNullOrWhiteSpace(token) && token.IndexOf("://", 0, Math.Min(15, token.Length)) != -1)
					{
						if (recommendedForUrls == null)
						{
							recommendedForUrls = new Dictionary<string, string>();
						}
						recommendedForUrls[UrlFunctions.NormalizeUrlWithAppendix(token)] = token;
					}
				}
			}
		}
		FindRecommendedForUrls(treeNode.FirstChild, ref recommendedForUrls);
		FindRecommendedForUrls(treeNode.NextSibling, ref recommendedForUrls);
	}

	protected override IRecord ExecuteCore(KeywordQueryProperties keywordProperties)
	{
		throw new NotImplementedException();
	}

	protected override void OnDispose()
	{
		((FlowExecutor)this).OnDispose();
		if (IndexLookupExecutor != null)
		{
			((QueryPipelineComponent)base.QueryPipelineService).ReleaseExecutorForOperator("IndexLookupExecutor", IndexLookupExecutor);
			IndexLookupExecutor = null;
		}
	}

	public override void Reset()
	{
		base.Reset();
		if (IndexLookupExecutor != null)
		{
			((FlowExecutor)IndexLookupExecutor).Reset();
		}
	}
}
