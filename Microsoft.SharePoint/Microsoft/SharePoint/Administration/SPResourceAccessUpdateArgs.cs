using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200099D RID: 2461
	internal class SPResourceAccessUpdateArgs : EventArgs
	{
		// Token: 0x060065DD RID: 26077 RVA: 0x0030175C File Offset: 0x002FF95C
		public SPResourceAccessUpdateArgs(string resourceName, string resourceType, string securityGroup, string permission)
		{
			this.m_message = SPResource.GetString("SecureResourceSuccess", new object[] { resourceName, resourceType, securityGroup, permission });
		}

		// Token: 0x17001CE3 RID: 7395
		// (get) Token: 0x060065DE RID: 26078 RVA: 0x00301798 File Offset: 0x002FF998
		public string Message
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x04003CAF RID: 15535
		private string m_message;
	}
}
