using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B9C RID: 2972
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPersistedColumnDefinitionCollection : SPPersistedChildCollection<SPPersistedColumnDefinition>
	{
		// Token: 0x06007E33 RID: 32307 RVA: 0x00398886 File Offset: 0x00396A86
		internal SPPersistedColumnDefinitionCollection(SPPersistedObject parent)
			: base(parent)
		{
		}

		// Token: 0x06007E34 RID: 32308 RVA: 0x0039888F File Offset: 0x00396A8F
		public override SPPersistedColumnDefinition Add(SPPersistedColumnDefinition columnDefinition)
		{
			return base.Add(columnDefinition);
		}

		// Token: 0x06007E35 RID: 32309 RVA: 0x00398898 File Offset: 0x00396A98
		public void Remove(SPPersistedColumnDefinition columnDefinition)
		{
			if (columnDefinition == null)
			{
				return;
			}
			this.Remove(columnDefinition.Id);
		}
	}
}
