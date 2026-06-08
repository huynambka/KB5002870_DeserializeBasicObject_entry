using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("7245F1DD-477A-46F5-8BE2-4E2003715C55")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSmtpSettingsPullJobDefinition : SPAdministrationServiceJobDefinition
{
	public override string Description => SPResource.GetString("SPSmtpSettingsPullJobDescription");

	public override string DisplayName => SPResource.GetString("EmailPullJobTitle");

	public SPSmtpSettingsPullJobDefinition()
	{
	}

	public SPSmtpSettingsPullJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.None)
	{
		base.SkipOriginatingServer = true;
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPIncomingEmailServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPIncomingEmailServiceInstance>();
		try
		{
			value.GetSettingsFromIis();
		}
		catch (Exception ex)
		{
			value.LogTimerJobError("SmtpPullError", ex.Message);
		}
	}
}
