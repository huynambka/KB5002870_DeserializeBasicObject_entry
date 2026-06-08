using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200164C RID: 5708
	[SubsetCallableType]
	[XmlType(TypeName = "Property")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class NameValuePair
	{
		// Token: 0x170046DC RID: 18140
		// (get) Token: 0x0600E843 RID: 59459 RVA: 0x005B192A File Offset: 0x005AFB2A
		// (set) Token: 0x0600E844 RID: 59460 RVA: 0x005B1932 File Offset: 0x005AFB32
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x170046DD RID: 18141
		// (get) Token: 0x0600E845 RID: 59461 RVA: 0x005B193B File Offset: 0x005AFB3B
		// (set) Token: 0x0600E846 RID: 59462 RVA: 0x005B1943 File Offset: 0x005AFB43
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x0400920B RID: 37387
		private string m_name;

		// Token: 0x0400920C RID: 37388
		private object m_value;
	}
}
