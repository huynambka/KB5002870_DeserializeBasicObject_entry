using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal sealed class RefreshSourceDataAction : SourceDataAction
{
	internal RefreshSourceDataAction(ViewPath pathToTarget)
		: base(pathToTarget)
	{
	}

	internal override void WriteToScript(ScriptWriter scriptWriter)
	{
		scriptWriter.WriteStartArray();
		scriptWriter.WriteLiteralValue(ScriptWriter.Literal.True);
		_pathToTarget.WriteToScript(scriptWriter);
		scriptWriter.WriteEndArray();
	}
}
