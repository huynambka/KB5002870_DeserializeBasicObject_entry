using System;

namespace Microsoft.BusinessData.MetadataModel;

public interface ILobSystemStruct : IMetadataStruct
{
	Type ConnectionManagerType { get; }

	Type SystemUtilityType { get; }

	SystemType SystemType { get; }
}
