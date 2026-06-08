using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[DynamicComponent]
public class EvaluatorBinderSource : AbstractContainerManaged
{
	private readonly EvaluatorBinder binder = new EvaluatorBinder();

	private static INodeLocal nodeLocal;

	[Exposed]
	public IEvaluatorBinder EvaluatorBinder => (IEvaluatorBinder)(object)binder;

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			return nodeLocal;
		}
		set
		{
			nodeLocal = value;
		}
	}

	internal static INodeLocal GetNodeLocal()
	{
		return nodeLocal;
	}
}
