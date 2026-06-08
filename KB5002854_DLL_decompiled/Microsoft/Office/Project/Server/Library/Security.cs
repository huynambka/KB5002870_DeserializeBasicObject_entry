namespace Microsoft.Office.Project.Server.Library;

public class Security
{
	public enum PermissionID
	{
		None,
		Read,
		ReadWrite,
		ReadOnly,
		Deny
	}

	public enum FieldAccessID
	{
		NoAccess,
		ReadAccess,
		ReadWriteAccess,
		DenyAccess
	}

	public enum FieldGroupID
	{
		NormalField,
		CostField,
		BaselineField,
		BaselineCostField
	}

	public enum SecurityPrincipalType
	{
		User,
		Group
	}

	public enum PermissionMode
	{
		SharePoint = 1,
		ProjectServer = 2,
		UninitializedSharePoint = 101,
		UninitializedProjectServer = 102
	}

	internal enum EffectiveRightsPermissionType
	{
		Global,
		Project,
		Resource,
		View
	}

	internal enum EffectiveRightMask
	{
		Allow = 2,
		Deny = 1,
		Unknown = 0
	}
}
