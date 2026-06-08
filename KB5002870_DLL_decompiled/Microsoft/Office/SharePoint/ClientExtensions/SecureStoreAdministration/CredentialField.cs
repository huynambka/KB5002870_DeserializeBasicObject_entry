using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

internal class CredentialField
{
	internal string fieldName;

	internal bool isMasked;

	internal SecureStoreCredentialType credentialType;

	internal CredentialField(string name, bool masked, SecureStoreCredentialType fieldType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		fieldName = name;
		isMasked = masked;
		credentialType = fieldType;
	}
}
