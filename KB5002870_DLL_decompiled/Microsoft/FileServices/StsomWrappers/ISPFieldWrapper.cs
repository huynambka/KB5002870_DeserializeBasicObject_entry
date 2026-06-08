using System;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldWrapper
{
	string CustomFormatter { get; set; }

	string DefaultFormula { get; }

	string DefaultValue { get; }

	string Description { get; set; }

	bool EnforceUniqueValues { get; set; }

	string Group { get; set; }

	bool Hidden { get; set; }

	Guid Id { get; }

	bool Indexed { get; set; }

	bool IsLookupStorageMetricsList { get; }

	bool IsLookupToDocsToStreams { get; }

	string InternalName { get; }

	bool ReadOnly { get; set; }

	bool Reorderable { get; }

	bool Required { get; set; }

	bool ShowInDisplayForm { get; }

	string Title { get; set; }

	SPFieldType Type { get; }

	string ValidationFormula { get; }

	void Delete();

	object GetFieldValue(string value);

	void Update();
}
