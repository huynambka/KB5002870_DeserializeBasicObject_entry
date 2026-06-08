using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008FD RID: 2301
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPGroupMigratorElement : SPElementDefinition
	{
		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x06005F8E RID: 24462 RVA: 0x002D81EA File Offset: 0x002D63EA
		public string Class
		{
			get
			{
				return base.GetRootAttrVal("Class");
			}
		}

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x06005F8F RID: 24463 RVA: 0x002D81F7 File Offset: 0x002D63F7
		public string Assembly
		{
			get
			{
				return base.GetRootAttrVal("Assembly");
			}
		}

		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x06005F90 RID: 24464 RVA: 0x002D8204 File Offset: 0x002D6404
		public static string RootTag
		{
			get
			{
				return "GroupMigrator";
			}
		}

		// Token: 0x04003964 RID: 14692
		private const string c_attrAssembly = "Assembly";

		// Token: 0x04003965 RID: 14693
		private const string c_attrClass = "Class";
	}
}
