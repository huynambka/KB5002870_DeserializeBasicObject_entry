using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal sealed class ValidationSourceDataAction : SourceDataAction
{
	internal ValidationSourceDataAction(ViewPath pathToTarget)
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
