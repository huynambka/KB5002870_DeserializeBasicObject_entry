namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public enum RecordDeclarationPermissions
{
	Invalid = 0,
	AllListContributors = 1,
	OnlyAdmins = 2,
	OnlyPolicy = int.MaxValue
}
