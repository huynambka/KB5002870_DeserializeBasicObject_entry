using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012E7 RID: 4839
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeTokenCollection : SPBaseCollection
	{
		// Token: 0x0600BED0 RID: 48848 RVA: 0x004D32D2 File Offset: 0x004D14D2
		public SPChangeTokenCollection()
		{
			this.m_version = 1;
			this.m_ht = new Hashtable();
		}

		// Token: 0x0600BED1 RID: 48849 RVA: 0x004D32EC File Offset: 0x004D14EC
		public SPChangeTokenCollection(string strChangeTokenCollection)
		{
			this.m_ht = new Hashtable();
			char[] array = new char[] { '$' };
			int num = 0;
			int num2 = 0;
			foreach (string text in strChangeTokenCollection.Split(array))
			{
				switch (num)
				{
				case 0:
					this.m_version = int.Parse(text, CultureInfo.InvariantCulture);
					break;
				case 1:
					num2 = int.Parse(text, CultureInfo.InvariantCulture);
					break;
				default:
				{
					SPChangeToken spchangeToken = new SPChangeToken(text);
					this.m_ht.Add(spchangeToken.ScopeId, spchangeToken);
					break;
				}
				}
				num++;
			}
			if (num < 2)
			{
				throw new InvalidOperationException();
			}
			if (num2 != this.m_ht.Count)
			{
				throw new InvalidOperationException();
			}
			if (this.m_version != 1)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17003943 RID: 14659
		// (get) Token: 0x0600BED2 RID: 48850 RVA: 0x004D33C8 File Offset: 0x004D15C8
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003944 RID: 14660
		// (get) Token: 0x0600BED3 RID: 48851 RVA: 0x004D33CB File Offset: 0x004D15CB
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_ht.Count;
			}
		}

		// Token: 0x0600BED4 RID: 48852 RVA: 0x004D33D8 File Offset: 0x004D15D8
		public void Add(SPChangeToken changeToken)
		{
			this.Add(changeToken, false);
		}

		// Token: 0x0600BED5 RID: 48853 RVA: 0x004D33E4 File Offset: 0x004D15E4
		public void Add(SPChangeToken changeToken, bool bOverWrite)
		{
			SPChangeToken spchangeToken = (SPChangeToken)this.m_ht[changeToken.ScopeId];
			if (spchangeToken != null)
			{
				if (!bOverWrite)
				{
					throw new ArgumentException(SPResource.GetString("DuplicateChangeToken", new object[0]));
				}
				this.m_ht.Remove(changeToken.ScopeId);
			}
			this.m_ht.Add(changeToken.ScopeId, changeToken);
		}

		// Token: 0x0600BED6 RID: 48854 RVA: 0x004D345E File Offset: 0x004D165E
		public void Delete(Guid scopeId)
		{
			this.m_ht.Remove(scopeId);
		}

		// Token: 0x0600BED7 RID: 48855 RVA: 0x004D3474 File Offset: 0x004D1674
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			string text = this.m_version.ToString(CultureInfo.InvariantCulture) + "$" + this.Count.ToString(CultureInfo.InvariantCulture);
			IDictionaryEnumerator enumerator = this.m_ht.GetEnumerator();
			while (enumerator.MoveNext())
			{
				text = text + "$" + ((SPChangeToken)enumerator.Value).ToString();
			}
			return text;
		}

		// Token: 0x0600BED8 RID: 48856 RVA: 0x004D34E4 File Offset: 0x004D16E4
		public static bool operator ==(SPChangeTokenCollection changeTokenColl1, SPChangeTokenCollection changeTokenColl2)
		{
			if (changeTokenColl1 == null || changeTokenColl2 == null)
			{
				return changeTokenColl1 == changeTokenColl2;
			}
			if (changeTokenColl1.Count != changeTokenColl2.Count || changeTokenColl1.m_version != changeTokenColl2.m_version)
			{
				return false;
			}
			IDictionaryEnumerator enumerator = changeTokenColl1.m_ht.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPChangeToken spchangeToken = changeTokenColl2[(Guid)enumerator.Key];
				if (spchangeToken != (SPChangeToken)enumerator.Value)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600BED9 RID: 48857 RVA: 0x004D3558 File Offset: 0x004D1758
		public static bool operator !=(SPChangeTokenCollection changeTokenColl1, SPChangeTokenCollection changeTokenColl2)
		{
			return !(changeTokenColl1 == changeTokenColl2);
		}

		// Token: 0x0600BEDA RID: 48858 RVA: 0x004D3564 File Offset: 0x004D1764
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object o)
		{
			bool flag;
			try
			{
				flag = this == (SPChangeTokenCollection)o;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600BEDB RID: 48859 RVA: 0x004D3598 File Offset: 0x004D1798
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			int num = this.m_version;
			IDictionaryEnumerator enumerator = this.m_ht.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPChangeToken spchangeToken = (SPChangeToken)enumerator.Value;
				num ^= spchangeToken.GetHashCode();
			}
			return num;
		}

		// Token: 0x0600BEDC RID: 48860 RVA: 0x004D35D8 File Offset: 0x004D17D8
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x17003945 RID: 14661
		public SPChangeToken this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				IDictionaryEnumerator enumerator = this.m_ht.GetEnumerator();
				int num = 0;
				while (enumerator.MoveNext())
				{
					if (num == iIndex)
					{
						return (SPChangeToken)enumerator.Value;
					}
					num++;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17003946 RID: 14662
		public SPChangeToken this[Guid scopeId]
		{
			get
			{
				return (SPChangeToken)this.m_ht[scopeId];
			}
		}

		// Token: 0x0600BEDF RID: 48863 RVA: 0x004D364D File Offset: 0x004D184D
		internal override void Undirty()
		{
		}

		// Token: 0x040070A3 RID: 28835
		private Hashtable m_ht;

		// Token: 0x040070A4 RID: 28836
		private int m_version;
	}
}
