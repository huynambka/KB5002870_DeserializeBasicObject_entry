using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class PermissionOperation
{
	private const string GRANT = "GRANT";

	private const string REVOKE = "REVOKE";

	private const string DENY = "DENY";

	public static readonly PermissionOperation Grant = new PermissionOperation("GRANT");

	public static readonly PermissionOperation Revoke = new PermissionOperation("REVOKE");

	public static readonly PermissionOperation Deny = new PermissionOperation("DENY");

	private string _operation;

	private PermissionOperation(string operation)
	{
		_operation = operation;
	}

	public char GetOperationSymbol(bool allowGrant)
	{
		switch (_operation)
		{
		case "GRANT":
			if (!allowGrant)
			{
				return 'G';
			}
			return 'W';
		case "REVOKE":
			return 'R';
		case "DENY":
			return 'D';
		default:
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unhandled permission operation encountered: {0}", new object[1] { _operation }));
		}
	}

	public override string ToString()
	{
		return _operation;
	}

	public static implicit operator string(PermissionOperation operation)
	{
		return operation._operation;
	}
}
