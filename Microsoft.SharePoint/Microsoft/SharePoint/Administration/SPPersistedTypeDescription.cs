using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000973 RID: 2419
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPersistedTypeDescription
	{
		// Token: 0x06006404 RID: 25604 RVA: 0x002F26F4 File Offset: 0x002F08F4
		public SPPersistedTypeDescription(string typeName, string typeDescription)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			this.m_Name = typeName;
			this.m_Description = typeDescription;
		}

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x06006405 RID: 25605 RVA: 0x002F2718 File Offset: 0x002F0918
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x06006406 RID: 25606 RVA: 0x002F2720 File Offset: 0x002F0920
		public string Description
		{
			get
			{
				return this.m_Description;
			}
		}

		// Token: 0x04003BAD RID: 15277
		private string m_Name;

		// Token: 0x04003BAE RID: 15278
		private string m_Description;
	}
}
