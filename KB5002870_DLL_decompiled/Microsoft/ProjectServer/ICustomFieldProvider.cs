using System;
using System.Collections.Generic;

namespace Microsoft.ProjectServer;

internal interface ICustomFieldProvider
{
	IReadOnlyList<string> FieldNames { get; }

	CustomFieldCollection FieldCollection { get; }

	ICustomFieldValue this[Guid fieldId] { get; }
}
