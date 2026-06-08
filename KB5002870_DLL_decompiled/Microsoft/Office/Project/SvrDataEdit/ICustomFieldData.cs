using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ICustomFieldData
{
	bool HasCustomFields { get; }

	object GetCustomFieldValue(Guid propertyID);

	void SetCustomFieldValue(Guid propertyID, object value, bool multivalued);

	void CopyCustomFieldValuesTo(Dictionary<Guid, object> table);

	string GetCustomFieldName(Guid propertyID);

	void SetCustomFieldName(Guid propertyID, string propertyName);

	void CopyCustomFieldNamesTo(Dictionary<Guid, string> table);
}
