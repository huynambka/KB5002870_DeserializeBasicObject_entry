using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal interface ISecretRoll
{
	TaskSuccess SecretRoll();

	TaskSuccess RollbackSecretRoll(bool overwrite);
}
