using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Processing;

namespace Microsoft.Office.Server.Search.TermStore;

[DynamicComponent]
public class TermStoreEvaluatorBinderSource : AbstractContainerManaged
{
	[Exposed]
	public IEvaluatorBinder TermStoreEvaluatorBinder => (IEvaluatorBinder)(object)new TermStoreEvaluatorBinder();
}
