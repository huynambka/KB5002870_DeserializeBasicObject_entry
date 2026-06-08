using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA6 RID: 2726
	[Guid("54CA12DB-C7A7-4AA8-87F5-D79D62933F2A")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPRegistryUpdateJobDefinition : SPJobDefinition
	{
		// Token: 0x1700218C RID: 8588
		// (get) Token: 0x060073D8 RID: 29656 RVA: 0x00354E34 File Offset: 0x00353034
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("RegistryUpdateJobDefinition", new object[] { this.m_keyName });
			}
		}

		// Token: 0x1700218D RID: 8589
		// (get) Token: 0x060073D9 RID: 29657 RVA: 0x00354E5C File Offset: 0x0035305C
		public override string Description
		{
			get
			{
				return SPResource.GetString("RegistryUpdateJobDescription", new object[0]);
			}
		}

		// Token: 0x060073DA RID: 29658 RVA: 0x00354E6E File Offset: 0x0035306E
		public SPRegistryUpdateJobDefinition()
		{
		}

		// Token: 0x060073DB RID: 29659 RVA: 0x00354E76 File Offset: 0x00353076
		[Obsolete("Use the simplified SPRegistryUpdateJobDefinition constructor", false)]
		public SPRegistryUpdateJobDefinition(string keyPath, string keyName, string value, SPService service, SPServer originatingServer)
			: this(keyPath, keyName, value, service)
		{
		}

		// Token: 0x060073DC RID: 29660 RVA: 0x00354E83 File Offset: 0x00353083
		public SPRegistryUpdateJobDefinition(string keyPath, string keyName, string value, SPService service)
			: base("Updating registry key " + keyName, service, null, SPJobLockType.None)
		{
			this.m_keyPath = keyPath;
			this.m_keyName = keyName;
			this.m_value = value;
			base.SkipOriginatingServer = true;
		}

		// Token: 0x060073DD RID: 29661 RVA: 0x00354EB8 File Offset: 0x003530B8
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				SPUtilityInternal.SetLocalMachineRegistryValue(this.m_keyPath, this.m_keyName, this.m_value);
			}
			catch (Exception ex)
			{
				ULSEvent.eventULS7042.Send(this.m_keyPath, this.m_keyName, this.m_value, ex.Message);
			}
		}

		// Token: 0x040042FC RID: 17148
		[Persisted]
		private string m_keyPath;

		// Token: 0x040042FD RID: 17149
		[Persisted]
		private string m_keyName;

		// Token: 0x040042FE RID: 17150
		[Persisted]
		private string m_value;
	}
}
