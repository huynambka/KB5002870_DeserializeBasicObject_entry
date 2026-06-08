using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200097F RID: 2431
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPPrefix : SPAutoSerializingObject
	{
		// Token: 0x17001C7D RID: 7293
		// (get) Token: 0x06006492 RID: 25746 RVA: 0x002F68AA File Offset: 0x002F4AAA
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17001C7E RID: 7294
		// (get) Token: 0x06006493 RID: 25747 RVA: 0x002F68B2 File Offset: 0x002F4AB2
		public SPPrefixType PrefixType
		{
			get
			{
				return this.m_Type;
			}
		}

		// Token: 0x06006494 RID: 25748 RVA: 0x002F68BA File Offset: 0x002F4ABA
		internal SPPrefix(string name, SPPrefixType type)
		{
			this.m_Name = name;
			this.m_Type = type;
		}

		// Token: 0x06006495 RID: 25749 RVA: 0x002F68D0 File Offset: 0x002F4AD0
		public SPPrefix()
		{
		}

		// Token: 0x06006496 RID: 25750 RVA: 0x002F68D8 File Offset: 0x002F4AD8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			if (this.m_hashValue == 0)
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.Name))
				{
					text = this.Name;
				}
				this.m_hashValue = (int)(this.PrefixType ^ (SPPrefixType)text.GetHashCode());
			}
			return this.m_hashValue;
		}

		// Token: 0x06006497 RID: 25751 RVA: 0x002F6920 File Offset: 0x002F4B20
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			if (o == null)
			{
				return false;
			}
			SPPrefix spprefix = o as SPPrefix;
			if (spprefix == null)
			{
				return false;
			}
			string text = this.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			string text2 = spprefix.Name;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = string.Empty;
			}
			return this.PrefixType == spprefix.PrefixType && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04003BF3 RID: 15347
		public const int MaxPrefixLength = 55;

		// Token: 0x04003BF4 RID: 15348
		[Persisted]
		private string m_Name;

		// Token: 0x04003BF5 RID: 15349
		[Persisted]
		private SPPrefixType m_Type;

		// Token: 0x04003BF6 RID: 15350
		private int m_hashValue;
	}
}
