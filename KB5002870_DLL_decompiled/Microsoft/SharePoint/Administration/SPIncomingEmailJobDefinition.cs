using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("B0BDE0E6-6FB0-4f14-A93F-93170DC5B3ED")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPIncomingEmailJobDefinition : SPJobDefinition
{
	public override string Description => SPResource.GetString("IncomingEmailTimerJobDescription");

	public override string DisplayName => SPResource.GetString("IncomingEmailTimerJobTitle");

	public SPIncomingEmailJobDefinition()
	{
	}

	public SPIncomingEmailJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPServer.Local.ServiceInstances.GetValue<SPIncomingEmailServiceInstance>().ProcessEmail();
	}
}
