using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal abstract class DataAction
{
	internal abstract void WriteToScript(ScriptWriter scriptWriter);
}
