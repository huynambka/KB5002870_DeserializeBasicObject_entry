using System.Globalization;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class ConditionalSourceDataAction : SourceDataAction
{
	private string _expressionId;

	private ViewPath _conditionalFormattingTarget;

	private int _formattingIndex;

	private bool _formattingDisable;

	private bool _formattingVisibility;

	private bool _targetFlag;

	internal ConditionalSourceDataAction(ViewPath pathToTarget, string expressionId, ViewPath pathToFormattingTarget, int conditionalFormattingCounter, bool disableFlag, bool visibleFlag, bool _calculationTargetFlag)
		: base(pathToTarget)
	{
		_expressionId = expressionId;
		_conditionalFormattingTarget = pathToFormattingTarget;
		_formattingIndex = conditionalFormattingCounter;
		_formattingDisable = disableFlag;
		_formattingVisibility = visibleFlag;
		_targetFlag = _calculationTargetFlag;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		_pathToTarget.WriteToScript(scriptWriter);
		scriptWriter.WriteVariableReference(_expressionId);
		_conditionalFormattingTarget.WriteToScript(scriptWriter);
		scriptWriter.WriteVariableReference(_formattingIndex.ToString(CultureInfo.InvariantCulture));
		scriptWriter.WriteValue(_formattingDisable);
		scriptWriter.WriteValue(_formattingVisibility);
		scriptWriter.WriteValue(_targetFlag);
		scriptWriter.WriteEndArray();
	}
}
