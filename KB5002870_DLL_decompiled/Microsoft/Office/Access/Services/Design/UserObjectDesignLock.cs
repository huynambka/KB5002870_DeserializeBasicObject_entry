using System.Data;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.Design;

internal class UserObjectDesignLock : DesignLock
{
	public UserObjectDesignLock(IDatabaseConfiguration configuration)
		: base(configuration)
	{
	}

	protected override void SetLockCommandTextAndType(SecureSqlCommand command)
	{
		command.CommandType = CommandType.StoredProcedure;
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "UserObjectApplicationDesignLockSet");
	}
}
