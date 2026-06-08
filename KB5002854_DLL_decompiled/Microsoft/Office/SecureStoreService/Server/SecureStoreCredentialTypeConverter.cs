using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SecureStoreCredentialTypeConverter
{
	public static SecureStoreCredentialType FromInt(int typeValue)
	{
		if (typeValue < 0 || typeValue > 8)
		{
			string message = Resources.ResourceManager.GetString("Cred_UableToConvertToSecureStoreCredentialType");
			throw new ArgumentException(message, "typeValue");
		}
		return (SecureStoreCredentialType)typeValue;
	}

	public static int ToInt(SecureStoreCredentialType applicationType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		return (int)applicationType;
	}
}
