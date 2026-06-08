using System.Globalization;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class RecommendationQueryPropertyProducer : ScopeIteratorProducerBase<RecommendationQueryPropertyOperator>
{
	private const char FieldSeparator = ';';

	private int recommendedforFieldPos;

	private IUpdateableStringField recsField;

	private string recommendationValue = string.Empty;

	public RecommendationQueryPropertyProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		string text = TreeNodeFunctions.TryGetString(scopeSubQueryTree);
		if (!string.IsNullOrWhiteSpace(text))
		{
			recommendationValue += (recommendationValue.Equals(string.Empty) ? text : (';' + text));
		}
		return scopeSubQueryTree;
	}

	protected override void Initialize()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize();
		recommendedforFieldPos = ((RecordProducerBase<RecommendationQueryPropertyOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<RecommendationQueryPropertyOperator>)(object)this).Operator.RecommendedforField);
		if (recommendedforFieldPos == -1)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in schema", new object[1] { ((RecordProducerBase<RecommendationQueryPropertyOperator>)(object)this).Operator.RecommendedforField }));
		}
		ref IUpdateableStringField reference = ref recsField;
		IUpdateableField obj = holder[recommendedforFieldPos];
		reference = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
	}

	protected override void ProcessRecordInScopeIterationMode()
	{
		base.ProcessRecordInScopeIterationMode();
		if (recsField != null)
		{
			((IUpdateableField)recsField).Value = recommendationValue;
		}
		recommendationValue = string.Empty;
	}
}
