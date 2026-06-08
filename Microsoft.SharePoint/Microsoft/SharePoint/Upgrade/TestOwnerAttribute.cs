using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200303E RID: 12350
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TestOwnerAttribute : Attribute
	{
		// Token: 0x170099BC RID: 39356
		// (get) Token: 0x0601DE76 RID: 122486 RVA: 0x00A52034 File Offset: 0x00A50234
		public string TestOwner
		{
			get
			{
				return this.m_strTestOwner;
			}
		}

		// Token: 0x0601DE77 RID: 122487 RVA: 0x00A5203C File Offset: 0x00A5023C
		public TestOwnerAttribute(string testowner)
		{
			this.m_strTestOwner = testowner;
		}

		// Token: 0x0401902A RID: 102442
		private string m_strTestOwner;
	}
}
