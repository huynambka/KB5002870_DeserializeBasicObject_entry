namespace Microsoft.Office.Access.Services.Database;

internal interface IUserCollection
{
	void Create(string userName, string loginName, string schema = null);

	void Delete(string userName);

	bool Exists(string userName);

	void Update(string loginName, string userName);

	void Recreate(string userName, string loginName);

	void GrantPermission(string userName, string permissionLevel);

	void ConfigureProxy();

	int Count(string pattern);

	byte[] GetLoginIdentifier(string userName);
}
