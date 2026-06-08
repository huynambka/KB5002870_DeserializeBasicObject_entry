using System;

namespace Microsoft.Office.Access.Services.Database;

internal interface IServer : IDisposable
{
	string Name { get; }

	ServerType Type { get; }

	Guid ReferenceId { get; }

	IDatabaseServerConfiguration Configuration { get; }

	IServer SecondaryServer { get; }

	IDatabaseCollection Databases { get; }

	ILoginCollection Logins { get; }

	bool UserHasPrivilege(ServerPrivileges privilege);
}
