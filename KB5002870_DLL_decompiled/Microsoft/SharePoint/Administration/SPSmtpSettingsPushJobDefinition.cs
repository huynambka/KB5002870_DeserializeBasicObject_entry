using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("0C74FD30-A16C-473E-9D47-291B48F61B59")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSmtpSettingsPushJobDefinition : SPAdministrationServiceJobDefinition
{
	public override string Description => SPResource.GetString("SPSmtpSettingsPushJobDescription");

	public override string DisplayName => SPResource.GetString("EmailPushJobTitle");

	public SPSmtpSettingsPushJobDefinition()
	{
	}

	public SPSmtpSettingsPushJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.None)
	{
		base.SkipOriginatingServer = true;
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPIncomingEmailServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPIncomingEmailServiceInstance>();
		try
		{
			value.PushSettingsToIis();
		}
		catch (Exception ex)
		{
			value.LogTimerJobError("SmtpPushError", ex.Message);
		}
	}
}
