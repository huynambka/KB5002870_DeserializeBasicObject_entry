using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldWrapperSource
{
	IEnumerable<ISPFieldWrapper> Fields { get; }

	ISPFieldWrapper AddField(ISPFieldWrapper field);

	ISPFieldWrapper AddField(string name, SPFieldType type, bool isRequired);

	ISPFieldWrapper AddLookupField(string name, Guid lookupListId, bool isRequired);

	ISPFieldWrapper GetAvailableField(Guid id);

	ISPFieldWrapper GetAvailableField(string name);

	ISPFieldWrapper GetField(Guid id);

	ISPFieldWrapper GetField(string name);

	void Update();
}
