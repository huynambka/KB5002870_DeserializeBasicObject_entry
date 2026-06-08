using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.SharePoint.Translation.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationThrottlingSettingsGet : SPGetCmdletBase<TranslationThrottlingSettings>
{
	[Parameter(Mandatory = false)]
	public SPFarm Farm { get; set; }

	protected override void InternalValidate()
	{
		if ((SPPersistedObject)(object)Farm == (SPPersistedObject)null)
		{
			Farm = SPFarm.Local;
		}
		if ((SPPersistedObject)(object)Farm == (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(TranslationResources.GetString("CannotConnectToLocalFarm")), (ErrorCategory)6, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override IEnumerable<TranslationThrottlingSettings> RetrieveDataObjects()
	{
		IEnumerable<TranslationThrottlingSettings> enumerable = null;
		TranslationThrottlingSettings translationThrottlingSettings = ((SPPersistedObject)Farm).GetChild<TranslationThrottlingSettings>(TranslationThrottlingSettings.persistedObjectName);
		if ((SPPersistedObject)(object)translationThrottlingSettings == (SPPersistedObject)null)
		{
			translationThrottlingSettings = new TranslationThrottlingSettings(Farm);
		}
		List<TranslationThrottlingSettings> list = new List<TranslationThrottlingSettings>();
		list.Add(translationThrottlingSettings);
		return list;
	}
}
