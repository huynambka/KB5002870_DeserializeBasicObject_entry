using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B23 RID: 2851
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class IisWebServiceApplicationBackupBehaviorAttribute : IisWebServiceBackupBehaviorAttribute
	{
		// Token: 0x06007A3B RID: 31291 RVA: 0x00385DA1 File Offset: 0x00383FA1
		public IisWebServiceApplicationBackupBehaviorAttribute()
			: this(true)
		{
		}

		// Token: 0x06007A3C RID: 31292 RVA: 0x00385DAA File Offset: 0x00383FAA
		internal IisWebServiceApplicationBackupBehaviorAttribute(bool initialFlagValue)
			: base(initialFlagValue)
		{
		}

		// Token: 0x17002392 RID: 9106
		// (get) Token: 0x06007A3D RID: 31293 RVA: 0x00385DB3 File Offset: 0x00383FB3
		protected SPIisWebServiceApplication ServiceApplication
		{
			get
			{
				return this.m_Application;
			}
		}

		// Token: 0x06007A3E RID: 31294 RVA: 0x00385DBB File Offset: 0x00383FBB
		internal void SetServiceApplication(SPIisWebServiceApplication application)
		{
			if (null == application)
			{
				throw new ArgumentNullException("application");
			}
			this.m_Application = application;
		}

		// Token: 0x0400454E RID: 17742
		private SPIisWebServiceApplication m_Application;
	}
}
