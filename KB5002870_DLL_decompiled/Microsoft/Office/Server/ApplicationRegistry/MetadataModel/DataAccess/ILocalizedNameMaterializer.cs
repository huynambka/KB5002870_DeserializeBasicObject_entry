using System;
using System.Collections;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface ILocalizedNameMaterializer
{
	IDictionary GetLocalizedNamesForObject(uint metadataObjectId);
}
