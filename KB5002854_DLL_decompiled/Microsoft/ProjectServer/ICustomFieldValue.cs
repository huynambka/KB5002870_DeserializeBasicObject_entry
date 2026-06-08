using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal interface ICustomFieldValue
{
	CustomFieldDataSet.CustomFieldsRow FieldRow { get; }

	object Value { get; set; }
}
