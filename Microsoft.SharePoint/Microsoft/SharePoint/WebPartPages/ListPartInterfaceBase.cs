using System;
using System.Collections.Specialized;
using System.Data;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E66 RID: 11878
	internal abstract class ListPartInterfaceBase
	{
		// Token: 0x170094DE RID: 38110
		// (get) Token: 0x0601CB0E RID: 117518 RVA: 0x009C97F2 File Offset: 0x009C79F2
		// (set) Token: 0x0601CB0F RID: 117519 RVA: 0x009C97FA File Offset: 0x009C79FA
		public SPViewFieldCollection ViewFields
		{
			get
			{
				return this.viewFieldsCache;
			}
			set
			{
				this.viewFieldsCache = value;
			}
		}

		// Token: 0x170094DF RID: 38111
		// (get) Token: 0x0601CB10 RID: 117520 RVA: 0x009C9803 File Offset: 0x009C7A03
		// (set) Token: 0x0601CB11 RID: 117521 RVA: 0x009C980B File Offset: 0x009C7A0B
		public SPList List
		{
			get
			{
				return this.list;
			}
			set
			{
				this.list = value;
			}
		}

		// Token: 0x170094E0 RID: 38112
		// (get) Token: 0x0601CB12 RID: 117522 RVA: 0x009C9814 File Offset: 0x009C7A14
		// (set) Token: 0x0601CB13 RID: 117523 RVA: 0x009C981C File Offset: 0x009C7A1C
		public int MaxConnections
		{
			get
			{
				return this.maxConnections;
			}
			set
			{
				this.maxConnections = value;
			}
		}

		// Token: 0x170094E1 RID: 38113
		// (get) Token: 0x0601CB14 RID: 117524 RVA: 0x009C9825 File Offset: 0x009C7A25
		// (set) Token: 0x0601CB15 RID: 117525 RVA: 0x009C982D File Offset: 0x009C7A2D
		public int ConnectionCount
		{
			get
			{
				return this.connectionCount;
			}
			set
			{
				this.connectionCount = value;
			}
		}

		// Token: 0x170094E2 RID: 38114
		// (get) Token: 0x0601CB16 RID: 117526 RVA: 0x009C9836 File Offset: 0x009C7A36
		// (set) Token: 0x0601CB17 RID: 117527 RVA: 0x009C983E File Offset: 0x009C7A3E
		public ConnectionRunAt RunAt
		{
			get
			{
				return this.runAt;
			}
			set
			{
				this.runAt = value;
			}
		}

		// Token: 0x170094E3 RID: 38115
		// (get) Token: 0x0601CB18 RID: 117528 RVA: 0x009C9847 File Offset: 0x009C7A47
		// (set) Token: 0x0601CB19 RID: 117529 RVA: 0x009C984F File Offset: 0x009C7A4F
		public string InterfaceName
		{
			get
			{
				return this.interfaceName;
			}
			set
			{
				this.interfaceName = value;
			}
		}

		// Token: 0x170094E4 RID: 38116
		// (get) Token: 0x0601CB1A RID: 117530 RVA: 0x009C9858 File Offset: 0x009C7A58
		// (set) Token: 0x0601CB1B RID: 117531 RVA: 0x009C9860 File Offset: 0x009C7A60
		public string InterfaceType
		{
			get
			{
				return this.interfaceType;
			}
			set
			{
				this.interfaceType = value;
			}
		}

		// Token: 0x170094E5 RID: 38117
		// (get) Token: 0x0601CB1C RID: 117532 RVA: 0x009C9869 File Offset: 0x009C7A69
		// (set) Token: 0x0601CB1D RID: 117533 RVA: 0x009C9871 File Offset: 0x009C7A71
		public string InterfaceParameter
		{
			get
			{
				return this.interfaceParameter;
			}
			set
			{
				this.interfaceParameter = value;
			}
		}

		// Token: 0x170094E6 RID: 38118
		// (get) Token: 0x0601CB1E RID: 117534 RVA: 0x009C987A File Offset: 0x009C7A7A
		// (set) Token: 0x0601CB1F RID: 117535 RVA: 0x009C9882 File Offset: 0x009C7A82
		public string MenuName
		{
			get
			{
				return this.menuName;
			}
			set
			{
				this.menuName = value;
			}
		}

		// Token: 0x170094E7 RID: 38119
		// (get) Token: 0x0601CB20 RID: 117536 RVA: 0x009C988B File Offset: 0x009C7A8B
		// (set) Token: 0x0601CB21 RID: 117537 RVA: 0x009C9893 File Offset: 0x009C7A93
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x0601CB22 RID: 117538 RVA: 0x009C989C File Offset: 0x009C7A9C
		public virtual void FireInitIfAppropriate()
		{
		}

		// Token: 0x0601CB23 RID: 117539 RVA: 0x009C989E File Offset: 0x009C7A9E
		public virtual void FireMainIfAppropriate()
		{
		}

		// Token: 0x0601CB24 RID: 117540 RVA: 0x009C98A0 File Offset: 0x009C7AA0
		public virtual InitEventArgs GetInitEventArgs()
		{
			return null;
		}

		// Token: 0x0601CB25 RID: 117541 RVA: 0x009C98A3 File Offset: 0x009C7AA3
		public virtual void EnsureNecessaryFields()
		{
		}

		// Token: 0x0601CB26 RID: 117542 RVA: 0x009C98A5 File Offset: 0x009C7AA5
		public static bool FieldShouldBeHidden(string fieldName)
		{
			return fieldName == "SelectTitle" || fieldName == "Edit" || fieldName == "URLNoMenu";
		}

		// Token: 0x0601CB27 RID: 117543 RVA: 0x009C98D0 File Offset: 0x009C7AD0
		protected void MatchViewToData(ref DataTable dataTable)
		{
			if (this.fViewAndDataMatch)
			{
				return;
			}
			if (dataTable != null && this.viewFieldsCache != null)
			{
				DataColumnCollection columns = dataTable.Columns;
				StringCollection stringCollection = this.viewFieldsCache.ToStringCollection();
				if (stringCollection != null && columns != null)
				{
					int i = 0;
					while (i < stringCollection.Count)
					{
						if (ListPartInterfaceBase.FieldShouldBeHidden(stringCollection[i]))
						{
							stringCollection.RemoveAt(i);
						}
						else
						{
							i++;
						}
					}
					if (columns.Count > stringCollection.Count)
					{
						while (stringCollection.Count < columns.Count && columns.CanRemove(columns[stringCollection.Count]))
						{
							columns.RemoveAt(stringCollection.Count);
						}
					}
					this.fViewAndDataMatch = true;
				}
			}
		}

		// Token: 0x04017F03 RID: 98051
		protected WebPart myParentWebPart;

		// Token: 0x04017F04 RID: 98052
		protected int maxConnections;

		// Token: 0x04017F05 RID: 98053
		private int connectionCount;

		// Token: 0x04017F06 RID: 98054
		private ConnectionRunAt runAt;

		// Token: 0x04017F07 RID: 98055
		private string interfaceName;

		// Token: 0x04017F08 RID: 98056
		private string interfaceType;

		// Token: 0x04017F09 RID: 98057
		private string interfaceParameter;

		// Token: 0x04017F0A RID: 98058
		private string menuName;

		// Token: 0x04017F0B RID: 98059
		private string description;

		// Token: 0x04017F0C RID: 98060
		protected SPViewFieldCollection viewFieldsCache;

		// Token: 0x04017F0D RID: 98061
		protected SPList list;

		// Token: 0x04017F0E RID: 98062
		protected bool fViewAndDataMatch;
	}
}
