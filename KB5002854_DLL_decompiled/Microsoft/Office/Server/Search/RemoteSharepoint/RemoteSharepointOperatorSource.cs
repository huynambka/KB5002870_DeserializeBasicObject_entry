using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

[DynamicComponent]
public class RemoteSharepointOperatorSource : NamedPlugInSource<OperatorBase>
{
	protected override void AddPlugIns()
	{
		Add(typeof(RemoteSharepointOperator), () => new RemoteSharepointOperator());
	}
}
