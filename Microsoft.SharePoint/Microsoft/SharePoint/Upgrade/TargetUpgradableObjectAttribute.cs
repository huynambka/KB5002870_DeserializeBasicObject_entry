using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003043 RID: 12355
	[AttributeUsage(AttributeTargets.Class)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TargetUpgradableObjectAttribute : Attribute
	{
		// Token: 0x170099C7 RID: 39367
		// (get) Token: 0x0601DE90 RID: 122512 RVA: 0x00A521FA File Offset: 0x00A503FA
		public Type TargetUpgradableObjectType
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x0601DE91 RID: 122513 RVA: 0x00A52202 File Offset: 0x00A50402
		public TargetUpgradableObjectAttribute(Type type)
		{
			this.m_type = type;
		}

		// Token: 0x04019034 RID: 102452
		private Type m_type;
	}
}
