using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class FilterDataSourceAction : SourceDataAction
{
	private string _expressionId;

	private bool _useViewPathForPredicate;

	private bool _isComplex;

	private bool _hasFilterRefreshed;

	internal FilterDataSourceAction(ViewPath pathToTarget, string expressionId, bool useViewPathForPredicate, bool complexity, bool hasFilterRefreshed)
		: base(pathToTarget)
	{
		_expressionId = expressionId;
		_useViewPathForPredicate = useViewPathForPredicate;
		_isComplex = complexity;
		_hasFilterRefreshed = hasFilterRefreshed;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.True);
		scriptWriter.WriteValue(_useViewPathForPredicate);
		scriptWriter.WriteValue(_isComplex);
		scriptWriter.WriteValue(_hasFilterRefreshed);
		_pathToTarget.WriteToScript(scriptWriter);
		if (!_isComplex)
		{
			scriptWriter.WriteVariableReference(_expressionId);
		}
		scriptWriter.WriteEndArray();
	}
}
