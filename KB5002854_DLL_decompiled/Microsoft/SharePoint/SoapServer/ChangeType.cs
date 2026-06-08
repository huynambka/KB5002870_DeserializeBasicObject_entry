namespace Microsoft.SharePoint.SoapServer;

public enum ChangeType
{
	Unchanged,
	Add,
	Delete,
	UpdateShallow,
	UpdateDeep,
	UpdateSecurity,
	UpdateSecurityScope,
	RenameMove
}
