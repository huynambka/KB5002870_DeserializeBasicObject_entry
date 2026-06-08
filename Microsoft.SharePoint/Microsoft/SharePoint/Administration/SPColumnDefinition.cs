using System;
using System.Data;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B9B RID: 2971
	public struct SPColumnDefinition
	{
		// Token: 0x06007E25 RID: 32293 RVA: 0x0039870A File Offset: 0x0039690A
		public SPColumnDefinition(string name, SqlDbType type, int size)
		{
			this = new SPColumnDefinition(name, type, size, true);
		}

		// Token: 0x06007E26 RID: 32294 RVA: 0x00398716 File Offset: 0x00396916
		public SPColumnDefinition(string name, SqlDbType type)
		{
			this = new SPColumnDefinition(name, type, 0);
		}

		// Token: 0x06007E27 RID: 32295 RVA: 0x00398721 File Offset: 0x00396921
		internal SPColumnDefinition(string name, SqlDbType type, int size, bool indexInASC)
		{
			this.m_Name = name;
			this.m_Type = type;
			this.m_Size = size;
			this.m_IndexInASC = indexInASC;
		}

		// Token: 0x170024C2 RID: 9410
		// (get) Token: 0x06007E28 RID: 32296 RVA: 0x00398740 File Offset: 0x00396940
		// (set) Token: 0x06007E29 RID: 32297 RVA: 0x00398748 File Offset: 0x00396948
		public string Name
		{
			get
			{
				return this.m_Name;
			}
			internal set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x170024C3 RID: 9411
		// (get) Token: 0x06007E2A RID: 32298 RVA: 0x00398751 File Offset: 0x00396951
		// (set) Token: 0x06007E2B RID: 32299 RVA: 0x00398759 File Offset: 0x00396959
		public SqlDbType Type
		{
			get
			{
				return this.m_Type;
			}
			internal set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x170024C4 RID: 9412
		// (get) Token: 0x06007E2C RID: 32300 RVA: 0x00398762 File Offset: 0x00396962
		// (set) Token: 0x06007E2D RID: 32301 RVA: 0x0039876A File Offset: 0x0039696A
		public int Size
		{
			get
			{
				return this.m_Size;
			}
			internal set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x170024C5 RID: 9413
		// (get) Token: 0x06007E2E RID: 32302 RVA: 0x00398774 File Offset: 0x00396974
		internal string TypeName
		{
			get
			{
				string text = this.Type.ToString();
				if (this.Size == -1)
				{
					return text + "(max)";
				}
				if (this.Size != 0)
				{
					return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[] { text, this.Size });
				}
				return text;
			}
		}

		// Token: 0x170024C6 RID: 9414
		// (get) Token: 0x06007E2F RID: 32303 RVA: 0x003987DA File Offset: 0x003969DA
		internal bool IndexInASC
		{
			get
			{
				return this.m_IndexInASC;
			}
		}

		// Token: 0x06007E30 RID: 32304 RVA: 0x003987E4 File Offset: 0x003969E4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (!(obj is SPColumnDefinition))
			{
				return false;
			}
			SPColumnDefinition spcolumnDefinition = (SPColumnDefinition)obj;
			return this.Name == spcolumnDefinition.Name && this.Type == spcolumnDefinition.Type && this.Size == spcolumnDefinition.Size;
		}

		// Token: 0x06007E31 RID: 32305 RVA: 0x0039883B File Offset: 0x00396A3B
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06007E32 RID: 32306 RVA: 0x00398850 File Offset: 0x00396A50
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[] { this.Name, this.TypeName });
		}

		// Token: 0x04004703 RID: 18179
		private string m_Name;

		// Token: 0x04004704 RID: 18180
		private SqlDbType m_Type;

		// Token: 0x04004705 RID: 18181
		private int m_Size;

		// Token: 0x04004706 RID: 18182
		private bool m_IndexInASC;
	}
}
