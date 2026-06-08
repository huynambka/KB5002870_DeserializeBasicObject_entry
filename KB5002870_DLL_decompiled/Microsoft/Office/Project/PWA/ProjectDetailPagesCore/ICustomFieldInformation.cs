namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal interface ICustomFieldInformation
{
	bool RequiresFiltering { get; }

	string CustomFieldGuid { get; }

	string DepartmentUid { get; }
}
