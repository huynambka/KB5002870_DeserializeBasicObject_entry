using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Binding;

internal abstract class SourceDataAction : DataAction
{
	protected ViewPath _pathToTarget;

	internal SourceDataAction(ViewPath pathToTarget)
	{
		_pathToTarget = pathToTarget;
	}
}
