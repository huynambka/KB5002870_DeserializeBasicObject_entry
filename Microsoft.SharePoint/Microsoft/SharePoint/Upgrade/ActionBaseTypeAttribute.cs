using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003040 RID: 12352
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ActionBaseTypeAttribute : Attribute
	{
		// Token: 0x170099BE RID: 39358
		// (get) Token: 0x0601DE7A RID: 122490 RVA: 0x00A52062 File Offset: 0x00A50262
		public Type ActionBaseType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x0601DE7B RID: 122491 RVA: 0x00A5206A File Offset: 0x00A5026A
		public ActionBaseTypeAttribute(Type type)
		{
			this.m_type = type;
		}

		// Token: 0x0401902C RID: 102444
		private Type m_type;
	}
}
