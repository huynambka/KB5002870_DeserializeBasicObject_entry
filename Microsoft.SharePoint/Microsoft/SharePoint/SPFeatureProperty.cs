using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E0 RID: 5088
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFeatureProperty
	{
		// Token: 0x17003D61 RID: 15713
		// (get) Token: 0x0600CB46 RID: 52038 RVA: 0x005174B8 File Offset: 0x005156B8
		public string Name
		{
			get
			{
				return this.m_sName;
			}
		}

		// Token: 0x17003D62 RID: 15714
		// (get) Token: 0x0600CB47 RID: 52039 RVA: 0x005174C0 File Offset: 0x005156C0
		// (set) Token: 0x0600CB48 RID: 52040 RVA: 0x005174C8 File Offset: 0x005156C8
		public string Value
		{
			get
			{
				return this.m_sValue;
			}
			set
			{
				this.m_sValue = value;
				if (this.m_propsParent != null)
				{
					this.m_propsParent.MarkDirty();
				}
			}
		}

		// Token: 0x17003D63 RID: 15715
		// (set) Token: 0x0600CB49 RID: 52041 RVA: 0x005174E4 File Offset: 0x005156E4
		internal SPFeaturePropertyCollection ParentPropertyCollection
		{
			set
			{
				this.m_propsParent = value;
			}
		}

		// Token: 0x0600CB4A RID: 52042 RVA: 0x005174ED File Offset: 0x005156ED
		public SPFeatureProperty(string propName, string propValue)
			: this(null, propName, propValue)
		{
		}

		// Token: 0x0600CB4B RID: 52043 RVA: 0x005174F8 File Offset: 0x005156F8
		internal SPFeatureProperty(SPFeaturePropertyCollection propCollection, string propName, string propValue)
		{
			this.m_propsParent = propCollection;
			this.m_sName = propName;
			this.m_sValue = propValue;
		}

		// Token: 0x040082ED RID: 33517
		private SPFeaturePropertyCollection m_propsParent;

		// Token: 0x040082EE RID: 33518
		private string m_sName;

		// Token: 0x040082EF RID: 33519
		private string m_sValue;
	}
}
