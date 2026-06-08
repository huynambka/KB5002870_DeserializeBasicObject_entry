using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Administration;

[Guid("7F6DCB2C-ED53-4576-8272-ADEF121B6F42")]
internal sealed class ContentDeploymentPathCredentialCollection : SPPersistedChildCollection<ContentDeploymentPathCredential>
{
	internal ContentDeploymentPathCredentialCollection()
		: base((SPPersistedObject)(object)Store.GetAdminWssService())
	{
	}
}
