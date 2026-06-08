using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000DA3 RID: 3491
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class ExpandedCalendarItem : SPItem
	{
		// Token: 0x0600965E RID: 38494 RVA: 0x00407711 File Offset: 0x00405911
		public ExpandedCalendarItem()
		{
			this.m_fields = new Dictionary<string, object>();
		}

		// Token: 0x0600965F RID: 38495 RVA: 0x00407724 File Offset: 0x00405924
		public ExpandedCalendarItem(SPItem item)
		{
			this.ID = item.ID;
			this.m_item = item;
			this.m_fields = new Dictionary<string, object>();
		}

		// Token: 0x06009660 RID: 38496 RVA: 0x0040774A File Offset: 0x0040594A
		internal string GetFieldValueAsText(string fieldName)
		{
			if (this.m_fields.ContainsKey(fieldName))
			{
				return this.m_fields[fieldName].ToString();
			}
			return SafeFieldAccessor.GetFieldValueAsText(this.m_item, fieldName);
		}

		// Token: 0x17002D23 RID: 11555
		public override object this[string fieldName]
		{
			get
			{
				object obj;
				if (this.m_fields.ContainsKey(fieldName))
				{
					obj = this.m_fields[fieldName];
				}
				else
				{
					obj = this.m_item[fieldName];
				}
				return obj;
			}
			set
			{
				this.m_fields[fieldName] = value;
			}
		}

		// Token: 0x17002D24 RID: 11556
		// (get) Token: 0x06009663 RID: 38499 RVA: 0x004077C1 File Offset: 0x004059C1
		// (set) Token: 0x06009664 RID: 38500 RVA: 0x004077C9 File Offset: 0x004059C9
		public override int ID { get; set; }

		// Token: 0x17002D25 RID: 11557
		public override object this[int index]
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06009667 RID: 38503 RVA: 0x004077E0 File Offset: 0x004059E0
		public override void Delete()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06009668 RID: 38504 RVA: 0x004077E7 File Offset: 0x004059E7
		public override void Update()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17002D26 RID: 11558
		// (get) Token: 0x06009669 RID: 38505 RVA: 0x004077EE File Offset: 0x004059EE
		internal override SPSecurableObjectImpl SecurableObjectImpl
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17002D27 RID: 11559
		// (get) Token: 0x0600966A RID: 38506 RVA: 0x004077F5 File Offset: 0x004059F5
		public override SPBasePermissions EffectiveBasePermissions
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17002D28 RID: 11560
		// (get) Token: 0x0600966B RID: 38507 RVA: 0x004077FC File Offset: 0x004059FC
		public override SPReusableAcl ReusableAcl
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17002D29 RID: 11561
		// (get) Token: 0x0600966C RID: 38508 RVA: 0x00407803 File Offset: 0x00405A03
		public override SPSecurableObject FirstUniqueAncestorSecurableObject
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600966D RID: 38509 RVA: 0x0040780A File Offset: 0x00405A0A
		public override SPBasePermissions GetUserEffectivePermissions(string userName)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600966E RID: 38510 RVA: 0x00407811 File Offset: 0x00405A11
		public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040053BD RID: 21437
		private SPItem m_item;

		// Token: 0x040053BE RID: 21438
		private IDictionary<string, object> m_fields;
	}
}
