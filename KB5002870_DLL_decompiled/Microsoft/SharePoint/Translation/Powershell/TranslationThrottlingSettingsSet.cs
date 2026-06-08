using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.SharePoint.Translation.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationThrottlingSettingsSet : SPSetCmdletBase<TranslationThrottlingSettings>
{
	private TranslationThrottlingSettings settings;

	private SPFarm localFarm;

	[Parameter(Mandatory = false)]
	public int? SiteQuota { get; set; }

	[Parameter(Mandatory = false)]
	public int? TenantQuota { get; set; }

	protected override void InternalValidate()
	{
		localFarm = SPFarm.Local;
		if ((SPPersistedObject)(object)localFarm == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(TranslationResources.GetString("CannotConnectToLocalFarm")), (ErrorCategory)6, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		settings = ((SPPersistedObject)localFarm).GetChild<TranslationThrottlingSettings>(TranslationThrottlingSettings.persistedObjectName);
		if ((SPPersistedObject)(object)settings == (SPPersistedObject)null)
		{
			settings = new TranslationThrottlingSettings(localFarm);
		}
		if (!SiteQuota.HasValue && !TenantQuota.HasValue)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(TranslationResources.GetString("MustSpecifyTranslationSettingsArgument")), (ErrorCategory)6, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		try
		{
			if (SiteQuota.HasValue)
			{
				settings.SiteQuota = SiteQuota.Value;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentOutOfRangeException(TranslationResources.GetString("SiteQuotaOutOfRangeMessage")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		try
		{
			if (TenantQuota.HasValue)
			{
				settings.TenantQuota = TenantQuota.Value;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentOutOfRangeException(TranslationResources.GetFormattedString("TenantQuotaOutOfRangeMessage", settings.SiteQuota)), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		((SPPersistedObject)settings).Update();
	}
}
