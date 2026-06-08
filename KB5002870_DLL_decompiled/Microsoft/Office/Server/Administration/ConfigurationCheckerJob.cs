using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("889A5B42-FF7D-419e-B5E6-279A966FCF8F")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class ConfigurationCheckerJob : SPJobDefinition
{
	public ConfigurationCheckerJob()
	{
	}

	internal ConfigurationCheckerJob(SPService service)
		: base(string.Empty, service, (SPServer)null, (SPJobLockType)2)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
	}
}
