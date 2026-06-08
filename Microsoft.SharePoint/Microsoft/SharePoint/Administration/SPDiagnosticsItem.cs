using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000859 RID: 2137
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDiagnosticsItem
	{
		// Token: 0x060057AA RID: 22442 RVA: 0x002A414B File Offset: 0x002A234B
		public SPDiagnosticsItem(string name, uint messageId, uint itemId, bool hidden)
			: this(name, null, messageId, itemId, hidden)
		{
		}

		// Token: 0x060057AB RID: 22443 RVA: 0x002A4159 File Offset: 0x002A2359
		public SPDiagnosticsItem(string name, string localizedName, uint messageId, uint itemId, bool hidden)
		{
			this.m_name = name;
			this.m_localizedName = localizedName;
			this.m_messageId = messageId;
			this.m_itemId = itemId;
			this.m_hidden = hidden;
		}

		// Token: 0x17001870 RID: 6256
		// (get) Token: 0x060057AC RID: 22444 RVA: 0x002A4186 File Offset: 0x002A2386
		public uint MessageId
		{
			get
			{
				return this.m_messageId;
			}
		}

		// Token: 0x17001871 RID: 6257
		// (get) Token: 0x060057AD RID: 22445 RVA: 0x002A418E File Offset: 0x002A238E
		public bool Hidden
		{
			get
			{
				return this.m_hidden;
			}
		}

		// Token: 0x17001872 RID: 6258
		// (get) Token: 0x060057AE RID: 22446 RVA: 0x002A4196 File Offset: 0x002A2396
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17001873 RID: 6259
		// (get) Token: 0x060057AF RID: 22447 RVA: 0x002A419E File Offset: 0x002A239E
		// (set) Token: 0x060057B0 RID: 22448 RVA: 0x002A41B0 File Offset: 0x002A23B0
		public string LocalizedName
		{
			get
			{
				return this.m_localizedName ?? this.m_name;
			}
			internal set
			{
				this.m_localizedName = value;
			}
		}

		// Token: 0x17001874 RID: 6260
		// (get) Token: 0x060057B1 RID: 22449 RVA: 0x002A41B9 File Offset: 0x002A23B9
		// (set) Token: 0x060057B2 RID: 22450 RVA: 0x002A41C1 File Offset: 0x002A23C1
		public uint Id
		{
			get
			{
				return this.m_itemId;
			}
			internal set
			{
				this.m_itemId = value;
			}
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x002A41CA File Offset: 0x002A23CA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.m_name;
		}

		// Token: 0x0400355F RID: 13663
		private readonly string m_name;

		// Token: 0x04003560 RID: 13664
		private readonly uint m_messageId;

		// Token: 0x04003561 RID: 13665
		private uint m_itemId;

		// Token: 0x04003562 RID: 13666
		private readonly bool m_hidden;

		// Token: 0x04003563 RID: 13667
		private string m_localizedName;
	}
}
