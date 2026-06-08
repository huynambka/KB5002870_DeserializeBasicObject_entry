namespace Microsoft.Office.Server.Auditing;

public enum Operation : byte
{
	None,
	Create,
	Read,
	Update,
	Delete,
	Execute,
	EscalatePrivilege
}
