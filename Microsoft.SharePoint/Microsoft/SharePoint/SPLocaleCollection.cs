using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001529 RID: 5417
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPLocaleCollection : SPBaseCollection
	{
		// Token: 0x0600DDDC RID: 56796 RVA: 0x00574818 File Offset: 0x00572A18
		internal SPLocaleCollection(object[,] rgObj)
		{
			this.m_rgLocales = new ArrayList();
			int length = rgObj.GetLength(1);
			for (int i = 0; i < length; i++)
			{
				int num = Convert.ToInt32(rgObj[0, i], CultureInfo.InvariantCulture);
				string text = Convert.ToString(rgObj[1, i], CultureInfo.InvariantCulture);
				this.m_rgLocales.Add(new SPLocale(num, text));
			}
		}

		// Token: 0x0600DDDD RID: 56797 RVA: 0x00574884 File Offset: 0x00572A84
		internal SPLocaleCollection(SPLocale[] rgObj)
		{
			this.m_rgLocales = new ArrayList();
			int num = rgObj.Length;
			for (int i = 0; i < num; i++)
			{
				int lcid = rgObj[i].LCID;
				string displayName = rgObj[i].DisplayName;
				this.m_rgLocales.Add(new SPLocale(lcid, displayName));
			}
		}

		// Token: 0x1700443E RID: 17470
		// (get) Token: 0x0600DDDE RID: 56798 RVA: 0x005748D7 File Offset: 0x00572AD7
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgLocales.Count;
			}
		}

		// Token: 0x1700443F RID: 17471
		public SPLocale this[int index]
		{
			get
			{
				if (index < this.m_rgLocales.Count)
				{
					return (SPLocale)this.m_rgLocales[index];
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17004440 RID: 17472
		// (get) Token: 0x0600DDE0 RID: 56800 RVA: 0x0057490B File Offset: 0x00572B0B
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600DDE1 RID: 56801 RVA: 0x0057490E File Offset: 0x00572B0E
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600DDE2 RID: 56802 RVA: 0x00574917 File Offset: 0x00572B17
		internal override void Undirty()
		{
		}

		// Token: 0x04008BC7 RID: 35783
		private ArrayList m_rgLocales;
	}
}
