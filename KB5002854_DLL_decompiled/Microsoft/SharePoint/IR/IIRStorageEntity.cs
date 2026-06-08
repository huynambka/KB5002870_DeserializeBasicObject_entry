using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.IR;

internal interface IIRStorageEntity
{
	IRStorageEntityBase InitFromDictionary(Dictionary<string, object> fieldValuesDict);

	Dictionary<string, object> GetAsDictionary();

	Guid GetUinqueId();
}
