using System;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.Administration;

[Serializable]
public class TrustedDataProvider : SettingsBase<TrustedDataProvider>
{
	private string dataProviderId = string.Empty;

	private int dataProviderType;

	private string dataProviderTypeDescription = string.Empty;

	public string DataProviderId
	{
		get
		{
			return dataProviderId;
		}
		set
		{
			if (!SettingsBase<TrustedDataProvider>.IsValidStringSetting(value))
			{
				throw new ArgumentException(StringResourceManager.GetString("InvalidTrustedDataProviderId"));
			}
			dataProviderId = value;
		}
	}

	public int DataProviderType
	{
		get
		{
			return dataProviderType;
		}
		set
		{
			if (value < 1)
			{
				throw new ArgumentException(StringResourceManager.GetString("InvalidTrustedDataProviderType"));
			}
			dataProviderType = value;
		}
	}

	public string DataProviderTypeDescription
	{
		get
		{
			return dataProviderTypeDescription;
		}
		set
		{
			dataProviderTypeDescription = value;
		}
	}
}
