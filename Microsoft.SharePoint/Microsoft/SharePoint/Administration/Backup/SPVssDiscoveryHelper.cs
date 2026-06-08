using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C8E RID: 3214
	[Guid("90D39685-EA0E-47a9-8924-F95CA6B84A61")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPVssDiscoveryHelper : SPPersistedObject
	{
		// Token: 0x06008A20 RID: 35360 RVA: 0x003D1DA8 File Offset: 0x003CFFA8
		public SPVssDiscoveryHelper()
		{
		}

		// Token: 0x06008A21 RID: 35361 RVA: 0x003D1DB0 File Offset: 0x003CFFB0
		protected SPVssDiscoveryHelper(string name)
			: base(name, SPFarm.Local)
		{
		}

		// Token: 0x06008A22 RID: 35362 RVA: 0x003D1DBE File Offset: 0x003CFFBE
		public virtual Collection<SPVssComponentDefinition> Run()
		{
			return null;
		}

		// Token: 0x06008A23 RID: 35363 RVA: 0x003D1DC4 File Offset: 0x003CFFC4
		internal bool TestVss()
		{
			object[,] array = SPWriterServiceInstance.OnIdentify();
			SPWriterServiceInstance.OnPreBackup(array);
			SPWriterServiceInstance.OnPostRestore(array, true);
			return true;
		}
	}
}
