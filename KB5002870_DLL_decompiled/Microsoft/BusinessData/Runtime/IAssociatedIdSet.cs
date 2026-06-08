using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IAssociatedIdSet
{
	Identity GetSourceIdentity(IEntity source);

	Identity GetDestinationIdentity();
}
