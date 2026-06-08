using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("8F1B4476-05D7-406d-9F65-8F4087788567")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAntivirusJobDefinition : SPAdministrationServiceJobDefinition
{
	public override string DisplayName => SPResource.GetString("AntivirusJobTitle");

	public override string Description => SPResource.GetString("SPAntivirusJobDefinitionJobDescription");

	public SPAntivirusJobDefinition()
	{
	}

	public SPAntivirusJobDefinition(string name, SPTimerService timerService)
		: base(name, timerService, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		string text = null;
		SPAdministrationOperation val = null;
		string value = null;
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			value = contentService.AntivirusSettings.AutomaticUpdateSchedule;
		}
		bool flag = false;
		if (string.IsNullOrEmpty(value))
		{
			try
			{
				val = SPAdministrationOperationClient.AdministrationOperation;
				text = val.DoGetAndClearAntivirusUpdate();
			}
			catch
			{
			}
			if (val != null && text != null && text != "0")
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag && contentService != null)
		{
			contentService.AntivirusSettings.SetVendorId();
			contentService.AntivirusSettings.IncrementVendorUpdateCount();
			contentService.Update();
		}
	}
}
