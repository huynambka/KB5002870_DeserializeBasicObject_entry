using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IEntityMaterializer : IMetadataObjectMaterializer
{
	uint[] GetEntityIdsForSystem(uint lobSystemId);

	uint[] GetSourceEntityIdsForAssociation(uint associationId);

	uint GetDestinationEntityIdForAssociation(uint associationId);

	NamedEntityDictionary GetNamedEntityDictionary(uint[] entityIds);
}
