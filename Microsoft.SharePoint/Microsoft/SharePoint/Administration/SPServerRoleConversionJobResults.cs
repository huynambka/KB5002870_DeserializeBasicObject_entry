using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009BA RID: 2490
	[Guid("3BE528FE-562F-442D-9D6F-4459988EA3D3")]
	internal sealed class SPServerRoleConversionJobResults : SPPersistedObject
	{
		// Token: 0x17001D52 RID: 7506
		// (get) Token: 0x0600671B RID: 26395 RVA: 0x00308AA9 File Offset: 0x00306CA9
		// (set) Token: 0x0600671C RID: 26396 RVA: 0x00308AB1 File Offset: 0x00306CB1
		public bool Succeeded
		{
			get
			{
				return this.m_Succeeded;
			}
			set
			{
				this.m_Succeeded = value;
			}
		}

		// Token: 0x0600671D RID: 26397 RVA: 0x00308ABA File Offset: 0x00306CBA
		public SPServerRoleConversionJobResults()
		{
		}

		// Token: 0x0600671E RID: 26398 RVA: 0x00308AC9 File Offset: 0x00306CC9
		public SPServerRoleConversionJobResults(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x04003D70 RID: 15728
		[Persisted]
		private bool m_Succeeded = true;
	}
}
