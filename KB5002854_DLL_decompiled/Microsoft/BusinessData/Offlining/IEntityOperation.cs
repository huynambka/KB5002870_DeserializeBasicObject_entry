using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface IEntityOperation : IOperation
{
	IView View { get; }

	Identity Identity { get; }

	IEntityInstance GetPreviousState();

	IEntityInstance GetResultingState();
}
