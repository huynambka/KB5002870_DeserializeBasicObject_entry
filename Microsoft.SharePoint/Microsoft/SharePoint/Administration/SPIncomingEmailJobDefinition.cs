using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A8F RID: 2703
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("B0BDE0E6-6FB0-4f14-A93F-93170DC5B3ED")]
	internal class SPIncomingEmailJobDefinition : SPJobDefinition
	{
		// Token: 0x06007341 RID: 29505 RVA: 0x0035277B File Offset: 0x0035097B
		public SPIncomingEmailJobDefinition()
		{
		}

		// Token: 0x06007342 RID: 29506 RVA: 0x00352783 File Offset: 0x00350983
		public SPIncomingEmailJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		// Token: 0x17002154 RID: 8532
		// (get) Token: 0x06007343 RID: 29507 RVA: 0x0035278F File Offset: 0x0035098F
		public override string Description
		{
			get
			{
				return SPResource.GetString("IncomingEmailTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x17002155 RID: 8533
		// (get) Token: 0x06007344 RID: 29508 RVA: 0x003527A1 File Offset: 0x003509A1
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("IncomingEmailTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x06007345 RID: 29509 RVA: 0x003527B3 File Offset: 0x003509B3
		public override void Execute(Guid targetInstanceId)
		{
			SPServer.Local.ServiceInstances.GetValue<SPIncomingEmailServiceInstance>().ProcessEmail();
		}
	}
}
