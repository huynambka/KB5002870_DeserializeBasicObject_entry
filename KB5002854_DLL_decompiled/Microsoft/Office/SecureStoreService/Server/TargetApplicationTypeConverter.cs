using System;
using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.SecureStoreService.Server;

internal class TargetApplicationTypeConverter
{
	public static TargetApplicationType FromInt(int typeValue)
	{
		if (typeValue < 0 || typeValue > 5 || (typeValue & 6) == 6)
		{
			string message = Resources.ResourceManager.GetString("TargetApp_TargetApplicationType");
			throw new ArgumentException(message);
		}
		return (TargetApplicationType)typeValue;
	}

	public static int ToInt(TargetApplicationType applicationType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		return (int)applicationType;
	}
}
