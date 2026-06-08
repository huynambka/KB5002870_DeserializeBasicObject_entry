using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A90 RID: 2704
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("0C74FD30-A16C-473E-9D47-291B48F61B59")]
	internal class SPSmtpSettingsPushJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06007346 RID: 29510 RVA: 0x003527C9 File Offset: 0x003509C9
		public SPSmtpSettingsPushJobDefinition()
		{
		}

		// Token: 0x06007347 RID: 29511 RVA: 0x003527D1 File Offset: 0x003509D1
		public SPSmtpSettingsPushJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.None)
		{
			base.SkipOriginatingServer = true;
		}

		// Token: 0x17002156 RID: 8534
		// (get) Token: 0x06007348 RID: 29512 RVA: 0x003527E4 File Offset: 0x003509E4
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSmtpSettingsPushJobDescription", new object[0]);
			}
		}

		// Token: 0x17002157 RID: 8535
		// (get) Token: 0x06007349 RID: 29513 RVA: 0x003527F6 File Offset: 0x003509F6
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("EmailPushJobTitle", new object[0]);
			}
		}

		// Token: 0x0600734A RID: 29514 RVA: 0x00352808 File Offset: 0x00350A08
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
}
