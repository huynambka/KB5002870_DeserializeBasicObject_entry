using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002005 RID: 8197
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPADOperationsScope : IDisposable
	{
		// Token: 0x0601437F RID: 82815 RVA: 0x007D1CCE File Offset: 0x007CFECE
		public SPADOperationsScope()
		{
			this.Push();
		}

		// Token: 0x06014380 RID: 82816 RVA: 0x007D1CDC File Offset: 0x007CFEDC
		public SPADOperationsScope(bool includeUnlicencedUsers)
		{
			this.m_IncludeUnlicencedUsers = includeUnlicencedUsers;
			this.Push();
		}

		// Token: 0x17006141 RID: 24897
		// (get) Token: 0x06014381 RID: 82817 RVA: 0x007D1CF1 File Offset: 0x007CFEF1
		public static SPADOperationsScope Current
		{
			get
			{
				return SPADOperationsScope.s_CurrentScope;
			}
		}

		// Token: 0x17006142 RID: 24898
		// (get) Token: 0x06014382 RID: 82818 RVA: 0x007D1CF8 File Offset: 0x007CFEF8
		public bool IncludeUnlicencedUsers
		{
			get
			{
				return this.m_IncludeUnlicencedUsers;
			}
		}

		// Token: 0x06014383 RID: 82819 RVA: 0x007D1D00 File Offset: 0x007CFF00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Pop();
		}

		// Token: 0x06014384 RID: 82820 RVA: 0x007D1D08 File Offset: 0x007CFF08
		private void Push()
		{
			this.m_Parent = SPADOperationsScope.s_CurrentScope;
			SPADOperationsScope.s_CurrentScope = this;
		}

		// Token: 0x06014385 RID: 82821 RVA: 0x007D1D1B File Offset: 0x007CFF1B
		private void Pop()
		{
			if (this != SPADOperationsScope.s_CurrentScope)
			{
				ULS.SendTraceTag(2623239U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "This SPADOperationsScope is being disposed out of order.");
				throw new InvalidOperationException();
			}
			SPADOperationsScope.s_CurrentScope = this.m_Parent;
		}

		// Token: 0x0400D3D5 RID: 54229
		[ThreadStatic]
		private static SPADOperationsScope s_CurrentScope;

		// Token: 0x0400D3D6 RID: 54230
		private SPADOperationsScope m_Parent;

		// Token: 0x0400D3D7 RID: 54231
		private bool m_IncludeUnlicencedUsers;
	}
}
