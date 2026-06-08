using System.Collections.Generic;
using System.Net;
using System.Security.Principal;

namespace Microsoft.Office.Access.Services.Database;

internal interface ILoginCollection
{
	void Delete(string loginName);

	bool Exists(string loginName);

	void Enable(string loginName);

	void Disable(string loginName);

	void Create(NetworkCredential login, byte[] sid = null);

	void Update(NetworkCredential login);

	void Recreate(NetworkCredential loginCredential, byte[] sid = null);

	void Recreate(params NetworkCredential[] loginCredential);

	void Recreate(IEnumerable<NetworkCredential> logins, IDictionary<string, byte[]> sidsForLogins);

	void Recreate(IEnumerable<NetworkCredential> logins, IDictionary<string, SecurityIdentifier> sidsForLogins);

	IDictionary<string, byte[]> GetIdentifiers(IEnumerable<string> loginNames);

	List<string> List(string pattern = null, bool enabledOnly = false);

	int Count(string pattern = null, bool enabledOnly = false);

	bool IsEnabled(string loginName);
}
