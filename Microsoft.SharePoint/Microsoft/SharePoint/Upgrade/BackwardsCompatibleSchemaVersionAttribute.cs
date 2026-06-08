using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003042 RID: 12354
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BackwardsCompatibleSchemaVersionAttribute : Attribute
	{
		// Token: 0x170099C6 RID: 39366
		// (get) Token: 0x0601DE8E RID: 122510 RVA: 0x00A521DE File Offset: 0x00A503DE
		public Version BackwardsCompatibleSchemaVersion
		{
			get
			{
				return this.m_verSchema;
			}
		}

		// Token: 0x0601DE8F RID: 122511 RVA: 0x00A521E6 File Offset: 0x00A503E6
		public BackwardsCompatibleSchemaVersionAttribute(string version)
		{
			this.m_verSchema = new Version(version);
		}

		// Token: 0x04019033 RID: 102451
		private Version m_verSchema;
	}
}
