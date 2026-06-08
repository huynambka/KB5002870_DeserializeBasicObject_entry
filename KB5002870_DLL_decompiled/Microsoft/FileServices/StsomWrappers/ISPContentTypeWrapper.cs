using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPContentTypeWrapper
{
	string Description { get; set; }

	IEnumerable<ISPFieldLinkWrapper> FieldLinks { get; }

	string Group { get; set; }

	bool Hidden { get; set; }

	string Id { get; }

	ISPWebWrapper InheritedFromWeb { get; }

	string Name { get; set; }

	ISPContentTypeWrapper Parent { get; }

	bool ReadOnly { get; set; }

	bool Sealed { get; set; }

	ISPFieldLinkWrapper AddFieldLink(ISPFieldWrapper fieldWrapper);

	void Delete();

	void DeleteFieldLink(ISPFieldLinkWrapper fieldLinkWrapper);

	ISPFieldLinkWrapper GetFieldLink(Guid id);

	void Update();
}
