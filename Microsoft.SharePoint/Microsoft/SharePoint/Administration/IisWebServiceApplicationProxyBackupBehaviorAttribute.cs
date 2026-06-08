using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B24 RID: 2852
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class IisWebServiceApplicationProxyBackupBehaviorAttribute : IisWebServiceBackupBehaviorAttribute
	{
		// Token: 0x06007A3F RID: 31295 RVA: 0x00385DD8 File Offset: 0x00383FD8
		public IisWebServiceApplicationProxyBackupBehaviorAttribute()
			: this(true)
		{
		}

		// Token: 0x06007A40 RID: 31296 RVA: 0x00385DE1 File Offset: 0x00383FE1
		internal IisWebServiceApplicationProxyBackupBehaviorAttribute(bool initialFlagValue)
			: base(initialFlagValue)
		{
		}

		// Token: 0x17002393 RID: 9107
		// (get) Token: 0x06007A41 RID: 31297 RVA: 0x00385DEA File Offset: 0x00383FEA
		protected SPIisWebServiceApplicationProxy ServiceApplicationProxy
		{
			get
			{
				return this.m_ApplicationProxy;
			}
		}

		// Token: 0x06007A42 RID: 31298 RVA: 0x00385DF2 File Offset: 0x00383FF2
		internal void SetServiceApplicationProxy(SPIisWebServiceApplicationProxy applicationProxy)
		{
			if (null == applicationProxy)
			{
				throw new ArgumentNullException("applicationProxy");
			}
			this.m_ApplicationProxy = applicationProxy;
		}

		// Token: 0x0400454F RID: 17743
		private SPIisWebServiceApplicationProxy m_ApplicationProxy;
	}
}
