using System;
using System.Data;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C0F RID: 3087
	internal class SPUsageColumnDefinition
	{
		// Token: 0x06008532 RID: 34098 RVA: 0x003B5294 File Offset: 0x003B3494
		public SPUsageColumnDefinition(string name, SqlDbType type, int length, int position)
		{
			if (string.IsNullOrEmpty(name))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(7648221U, ULSCat.msoulscat_WSS_General, "name", typeof(ArgumentNullException));
			}
			this.m_name = name;
			this.m_type = type;
			this.m_length = length;
			this.m_position = position;
		}

		// Token: 0x170027AD RID: 10157
		// (get) Token: 0x06008533 RID: 34099 RVA: 0x003B52F1 File Offset: 0x003B34F1
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170027AE RID: 10158
		// (get) Token: 0x06008534 RID: 34100 RVA: 0x003B52F9 File Offset: 0x003B34F9
		public SqlDbType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x170027AF RID: 10159
		// (get) Token: 0x06008535 RID: 34101 RVA: 0x003B5301 File Offset: 0x003B3501
		public int Length
		{
			get
			{
				return this.m_length;
			}
		}

		// Token: 0x170027B0 RID: 10160
		// (get) Token: 0x06008536 RID: 34102 RVA: 0x003B5309 File Offset: 0x003B3509
		public int Position
		{
			get
			{
				return this.m_position;
			}
		}

		// Token: 0x06008537 RID: 34103 RVA: 0x003B5314 File Offset: 0x003B3514
		public override bool Equals(object obj)
		{
			if (obj == null || typeof(string) != obj.GetType())
			{
				return false;
			}
			string text = (string)obj;
			return string.Compare(this.m_name, text, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06008538 RID: 34104 RVA: 0x003B5356 File Offset: 0x003B3556
		public static bool operator ==(SPUsageColumnDefinition compare1, SPUsageColumnDefinition compare2)
		{
			return (compare1 == null && compare2 == null) || ((compare1 != null || compare2 == null) && (compare1 == null || compare2 != null) && compare1.Equals(compare2.Name));
		}

		// Token: 0x06008539 RID: 34105 RVA: 0x003B537A File Offset: 0x003B357A
		public static bool operator !=(SPUsageColumnDefinition compare1, SPUsageColumnDefinition compare2)
		{
			return (compare1 != null || compare2 != null) && ((compare1 == null && compare2 != null) || (compare1 != null && compare2 == null) || !compare1.Equals(compare2.Name));
		}

		// Token: 0x0600853A RID: 34106 RVA: 0x003B53A1 File Offset: 0x003B35A1
		public override int GetHashCode()
		{
			return this.m_name.GetHashCode();
		}

		// Token: 0x04004AB8 RID: 19128
		private string m_name;

		// Token: 0x04004AB9 RID: 19129
		private SqlDbType m_type;

		// Token: 0x04004ABA RID: 19130
		private int m_length = -1;

		// Token: 0x04004ABB RID: 19131
		private int m_position;
	}
}
