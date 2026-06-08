using System;

namespace Microsoft.BusinessData.MetadataModel;

public interface IIdentifier : IMetadataObject, IMetadataStruct
{
	Type IdentifierType { get; }

	byte OrdinalNumber { get; }

	IEntity GetEntity();
}
