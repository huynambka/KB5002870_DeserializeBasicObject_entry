using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal class InfoPathDataBoundControlTargetDataAction : TargetDataAction
{
	private bool _postBackOnChange;

	internal InfoPathDataBoundControlTargetDataAction(string expressionId, bool postBackOnChange)
		: base(expressionId)
	{
		_postBackOnChange = postBackOnChange;
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteValue(_postBackOnChange);
		scriptWriter.WriteEndArray();
	}
}
