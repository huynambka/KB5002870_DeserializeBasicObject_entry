using System;
using System.Globalization;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SecureStoreConfig
{
	public const int MaxPurgeAuditDays = 365;

	private int purgeAuditDays;

	private bool enableAudit;

	public int PurgeAuditDays
	{
		get
		{
			return purgeAuditDays;
		}
		set
		{
			if (value > 365)
			{
				string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Config_PurgeAuditDaysTooLarge"), new object[2] { 365, value });
				throw new ArgumentException(message);
			}
			purgeAuditDays = value;
		}
	}

	public bool EnableAudit
	{
		get
		{
			return enableAudit;
		}
		set
		{
			enableAudit = value;
		}
	}

	public SecureStoreConfig(int purgeAuditDays, bool enableAudit)
	{
		PurgeAuditDays = purgeAuditDays;
		EnableAudit = enableAudit;
	}
}
