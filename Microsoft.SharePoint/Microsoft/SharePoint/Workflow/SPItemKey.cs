using System;
using System.ComponentModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B6 RID: 9398
	[NoNameChangeOnRemoteAuthoring]
	[ProxyTypeConverter(typeof(StringConverter))]
	[Serializable]
	public sealed class SPItemKey
	{
		// Token: 0x17006DE1 RID: 28129
		// (get) Token: 0x06016F54 RID: 94036 RVA: 0x008C08FB File Offset: 0x008BEAFB
		// (set) Token: 0x06016F55 RID: 94037 RVA: 0x008C0903 File Offset: 0x008BEB03
		public string Key
		{
			get
			{
				return this.key;
			}
			set
			{
				this.key = value;
			}
		}

		// Token: 0x17006DE2 RID: 28130
		// (get) Token: 0x06016F56 RID: 94038 RVA: 0x008C090C File Offset: 0x008BEB0C
		// (set) Token: 0x06016F57 RID: 94039 RVA: 0x008C0914 File Offset: 0x008BEB14
		public int Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x06016F58 RID: 94040 RVA: 0x008C091D File Offset: 0x008BEB1D
		public SPItemKey()
		{
			this.Key = string.Empty;
			this.Id = -1;
		}

		// Token: 0x06016F59 RID: 94041 RVA: 0x008C0937 File Offset: 0x008BEB37
		public SPItemKey(int id)
		{
			this.Key = id.ToString();
			this.Id = id;
		}

		// Token: 0x06016F5A RID: 94042 RVA: 0x008C0954 File Offset: 0x008BEB54
		public SPItemKey(string key)
		{
			this.Key = key;
			try
			{
				this.Id = int.Parse(key);
			}
			catch (FormatException)
			{
				this.Id = -1;
			}
			catch (OverflowException)
			{
				this.Id = -1;
			}
		}

		// Token: 0x06016F5B RID: 94043 RVA: 0x008C09AC File Offset: 0x008BEBAC
		public override int GetHashCode()
		{
			return this.Id ^ this.Key.GetHashCode();
		}

		// Token: 0x06016F5C RID: 94044 RVA: 0x008C09C0 File Offset: 0x008BEBC0
		public override bool Equals(object rhs)
		{
			if (rhs is SPItemKey)
			{
				if (SPItemKey.IsEmpty(this))
				{
					return SPItemKey.IsEmpty((SPItemKey)rhs);
				}
				return this.Key == ((SPItemKey)rhs).Key && this.Id == ((SPItemKey)rhs).Id;
			}
			else
			{
				if (rhs is int)
				{
					return this.Id == (int)rhs;
				}
				return rhs is string && this.Key == (string)rhs;
			}
		}

		// Token: 0x06016F5D RID: 94045 RVA: 0x008C0A4C File Offset: 0x008BEC4C
		public static bool operator ==(SPItemKey lhs, SPItemKey rhs)
		{
			return (lhs == null && rhs == null) || (lhs != null && rhs != null && lhs.Equals(rhs));
		}

		// Token: 0x06016F5E RID: 94046 RVA: 0x008C0A74 File Offset: 0x008BEC74
		public static bool operator !=(SPItemKey lhs, SPItemKey rhs)
		{
			return (lhs != null || rhs != null) && (lhs == null || rhs == null || !lhs.Equals(rhs));
		}

		// Token: 0x06016F5F RID: 94047 RVA: 0x008C0AA0 File Offset: 0x008BECA0
		public static bool operator ==(SPItemKey lhs, object rhs)
		{
			return (lhs == null && rhs == null) || (lhs != null && rhs != null && lhs.Equals(rhs));
		}

		// Token: 0x06016F60 RID: 94048 RVA: 0x008C0AC8 File Offset: 0x008BECC8
		public static bool operator !=(SPItemKey lhs, object rhs)
		{
			return (lhs != null || rhs != null) && (lhs == null || rhs == null || !lhs.Equals(rhs));
		}

		// Token: 0x17006DE3 RID: 28131
		// (get) Token: 0x06016F61 RID: 94049 RVA: 0x008C0AF1 File Offset: 0x008BECF1
		public static SPItemKey Empty
		{
			get
			{
				return new SPItemKey();
			}
		}

		// Token: 0x06016F62 RID: 94050 RVA: 0x008C0AF8 File Offset: 0x008BECF8
		public static bool IsEmpty(SPItemKey itemKey)
		{
			return null == itemKey || (itemKey.Id == -1 && string.IsNullOrEmpty(itemKey.Key));
		}

		// Token: 0x06016F63 RID: 94051 RVA: 0x008C0B1B File Offset: 0x008BED1B
		public override string ToString()
		{
			return this.Key;
		}

		// Token: 0x06016F64 RID: 94052 RVA: 0x008C0B23 File Offset: 0x008BED23
		internal SPListItem GetItemByIdFromList(SPList list)
		{
			if (list == null)
			{
				throw SPUtility.GetStandardArgumentException("list");
			}
			if (list.HasExternalDataSource)
			{
				return list.DataSource.GetListItemByBdcIdentity(list.Items, this.Key);
			}
			return list.GetItemById(this.Id);
		}

		// Token: 0x0400EEF0 RID: 61168
		[Persisted]
		private string key;

		// Token: 0x0400EEF1 RID: 61169
		[Persisted]
		private int id;
	}
}
