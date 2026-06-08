using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B78 RID: 2936
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPServiceContextNoHttpScope : IDisposable
	{
		// Token: 0x06007CF3 RID: 31987 RVA: 0x0039424A File Offset: 0x0039244A
		public SPServiceContextNoHttpScope(SPServiceContext context)
		{
			this.m_formerContext = HttpContext.Current;
			HttpContext.Current = null;
			this.m_scope = new SPServiceContextScope(context);
		}

		// Token: 0x06007CF4 RID: 31988 RVA: 0x0039426F File Offset: 0x0039246F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			HttpContext.Current = this.m_formerContext;
			this.m_scope.Dispose();
		}

		// Token: 0x04004650 RID: 18000
		private HttpContext m_formerContext;

		// Token: 0x04004651 RID: 18001
		private SPServiceContextScope m_scope;
	}
}
