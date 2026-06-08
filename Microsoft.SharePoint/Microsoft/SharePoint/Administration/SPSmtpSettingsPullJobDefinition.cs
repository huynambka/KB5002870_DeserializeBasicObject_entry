using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A91 RID: 2705
	[Guid("7245F1DD-477A-46F5-8BE2-4E2003715C55")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPSmtpSettingsPullJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x0600734B RID: 29515 RVA: 0x00352854 File Offset: 0x00350A54
		public SPSmtpSettingsPullJobDefinition()
		{
		}

		// Token: 0x0600734C RID: 29516 RVA: 0x0035285C File Offset: 0x00350A5C
		public SPSmtpSettingsPullJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.None)
		{
			base.SkipOriginatingServer = true;
		}

		// Token: 0x17002158 RID: 8536
		// (get) Token: 0x0600734D RID: 29517 RVA: 0x0035286F File Offset: 0x00350A6F
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSmtpSettingsPullJobDescription", new object[0]);
			}
		}

		// Token: 0x17002159 RID: 8537
		// (get) Token: 0x0600734E RID: 29518 RVA: 0x00352881 File Offset: 0x00350A81
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("EmailPullJobTitle", new object[0]);
			}
		}

		// Token: 0x0600734F RID: 29519 RVA: 0x00352894 File Offset: 0x00350A94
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
}
