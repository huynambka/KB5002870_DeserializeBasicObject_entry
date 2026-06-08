using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface IAssociationGroup : IMetadataObject, IMetadataStruct
{
	bool IsBound { get; }

	IEntityReference DestinationReference { get; }

	IEntityReferenceCollection SourceReferences { get; }

	IEntity GetDestination();

	INamespacedEntityDictionaryDictionary GetSources();

	INamedAssociationDictionary GetNavigators();

	INamedAssociationDictionary GetReverseNavigators();

	IAssociation GetAssociator();

	IAssociation GetDisassociator();

	IAssociation GetBulkAssociatedIdEnumerator(IEntity source);

	IAssociation GetReverseBulkAssociatedIdEnumerator();

	INamedAssociationDictionary GetBulkNavigators();

	INamedAssociationDictionary GetReverseBulkNavigators();

	bool IsReverse(IAssociation association);
}
