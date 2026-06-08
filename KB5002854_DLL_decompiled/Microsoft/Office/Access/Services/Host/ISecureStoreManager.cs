using System.Security;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.Host;

internal interface ISecureStoreManager
{
	void CreateLogin(string loginTargetApplicationId, string userName, SecureString password);

	void DeleteLogin(string loginTargetApplicationId);

	void SetLogin(string loginTargetApplicationId, string userName, SecureString password);

	LoginConfiguration GetLogin(string loginTargetApplicationId);

	bool LoginExists(string loginTargetApplicationId);

	bool TryGetLogin(string loginTargetApplicationId, out LoginConfiguration loginConfiguration);

	void CreateLongCredential(string id, string credential);

	void DeleteLongCredential(string id);

	void SetLongCredential(string id, string credential);

	string GetLongCredential(string id);
}
