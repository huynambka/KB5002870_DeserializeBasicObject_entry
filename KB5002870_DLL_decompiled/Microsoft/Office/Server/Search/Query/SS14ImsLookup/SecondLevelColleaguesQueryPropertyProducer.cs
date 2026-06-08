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

internal class SecondLevelColleaguesQueryPropertyProducer : ScopeIteratorProducerBase<SecondLevelColleaguesQueryPropertyOperator>
{
	private const char FieldSeparator = ';';

	private int secondLevelColleaguesFieldPos;

	private IUpdateableStringField secondLevelColleaguesField;

	private string secondLevelColleaguesValue = string.Empty;

	public SecondLevelColleaguesQueryPropertyProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override TreeNode ProcessScopeSubQueryTree(TreeNode scopeSubQueryTree)
	{
		string text = TreeNodeFunctions.TryGetString(scopeSubQueryTree);
		if (!string.IsNullOrWhiteSpace(text))
		{
			secondLevelColleaguesValue += (secondLevelColleaguesValue.Equals(string.Empty) ? text : (';' + text));
		}
		return scopeSubQueryTree;
	}

	protected override void Initialize()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize();
		secondLevelColleaguesFieldPos = ((RecordProducerBase<SecondLevelColleaguesQueryPropertyOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecondLevelColleaguesQueryPropertyOperator>)(object)this).Operator.SecondLevelColleaguesField);
		if (secondLevelColleaguesFieldPos == -1)
		{
			throw new EvaluationException(string.Format(CultureInfo.InvariantCulture, "Cannot locate field {0} in schema", new object[1] { ((RecordProducerBase<SecondLevelColleaguesQueryPropertyOperator>)(object)this).Operator.SecondLevelColleaguesField }));
		}
		ref IUpdateableStringField reference = ref secondLevelColleaguesField;
		IUpdateableField obj = holder[secondLevelColleaguesFieldPos];
		reference = (IUpdateableStringField)(object)((obj is IUpdateableStringField) ? obj : null);
	}

	protected override void ProcessRecordInScopeIterationMode()
	{
		base.ProcessRecordInScopeIterationMode();
		if (secondLevelColleaguesField != null)
		{
			((IUpdateableField)secondLevelColleaguesField).Value = secondLevelColleaguesValue;
		}
		secondLevelColleaguesValue = string.Empty;
	}
}
