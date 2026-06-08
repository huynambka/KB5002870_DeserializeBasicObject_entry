using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IDataClassMaterializer : IMetadataObjectMaterializer
{
	uint[] GetDataClassIdsForSystem(uint systemId);

	NamedDataClassDictionary GetNamedDataClassDictionary(uint[] dataClassIds);
}
