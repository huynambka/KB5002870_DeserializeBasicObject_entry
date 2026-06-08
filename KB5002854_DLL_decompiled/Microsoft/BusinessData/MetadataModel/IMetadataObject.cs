using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface IMetadataObject : IMetadataStruct
{
	INamedPropertyDictionary GetProperties();

	bool ContainsLocalizedDisplayName();

	string GetLocalizedDisplayName();

	ILocalizedNameDictionary GetLocalizedNames();

	string GetDefaultDisplayName();
}
