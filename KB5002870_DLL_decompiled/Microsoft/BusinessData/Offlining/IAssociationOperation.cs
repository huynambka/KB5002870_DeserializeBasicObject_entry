using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

public interface IAssociationOperation : IOperation
{
	IAssociation Association { get; }

	IEntityInstanceReferenceCollection Sources { get; }

	EntityInstanceReference Destination { get; }
}
