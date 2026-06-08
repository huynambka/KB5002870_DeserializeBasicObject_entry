using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface IAssociation : IMethodInstance, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct
{
	IAssociationGroup AssociationGroup { get; }

	bool IsBound { get; }

	IEntityReference DestinationReference { get; }

	IEntityReferenceCollection SourceReferences { get; }

	IEntity GetDestination();

	INamespacedEntityDictionaryDictionary GetSources();
}
