namespace Microsoft.SharePoint.BusinessData.SharedService;

internal sealed class SQLSecurable
{
	public enum SecurableType
	{
		StoredProcedure,
		ScalarValuedFunction,
		InlineTableValuedFunction,
		MultilineTableValuedFunction,
		Table,
		UserDefinedType
	}

	public enum SecurablePermissions
	{
		NONE = 0,
		SELECT = 1,
		INSERT = 2,
		UPDATE = 4,
		DELETE = 8,
		EXECUTE = 0x10
	}

	public readonly SecurableType Type;

	public readonly SecurablePermissions Permissions;

	public SQLSecurable(SecurableType type, SecurablePermissions permissions)
	{
		Type = type;
		Permissions = permissions;
	}
}
