namespace Microsoft.SharePoint.Administration;

public enum SPVirtualServerState
{
	Ready = 1,
	NeedExtend = 2,
	NeedUpgrade = 4,
	NotAdministrable = 8,
	NotNTFS = 0x10
}
