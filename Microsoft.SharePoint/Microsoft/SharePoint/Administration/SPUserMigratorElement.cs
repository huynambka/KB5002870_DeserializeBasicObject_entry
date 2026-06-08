using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A4A RID: 2634
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUserMigratorElement : SPElementDefinition
	{
		// Token: 0x17001F22 RID: 7970
		// (get) Token: 0x06006DF0 RID: 28144 RVA: 0x003379E4 File Offset: 0x00335BE4
		public string Class
		{
			get
			{
				return base.GetRootAttrVal("Class");
			}
		}

		// Token: 0x17001F23 RID: 7971
		// (get) Token: 0x06006DF1 RID: 28145 RVA: 0x003379F1 File Offset: 0x00335BF1
		public string Assembly
		{
			get
			{
				return base.GetRootAttrVal("Assembly");
			}
		}

		// Token: 0x17001F24 RID: 7972
		// (get) Token: 0x06006DF2 RID: 28146 RVA: 0x003379FE File Offset: 0x00335BFE
		public static string RootTag
		{
			get
			{
				return "UserMigrator";
			}
		}

		// Token: 0x04004055 RID: 16469
		internal const string m_attrAssembly = "Assembly";

		// Token: 0x04004056 RID: 16470
		internal const string m_attrClass = "Class";
	}
}
