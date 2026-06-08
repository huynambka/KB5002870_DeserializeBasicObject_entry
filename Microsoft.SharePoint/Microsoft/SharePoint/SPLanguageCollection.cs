using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014CB RID: 5323
	[ClientCallableType(Name = "LanguageCollection", ServerTypeId = "A3BACB34-297F-4EB5-A478-9F0820B247AC", CollectionChildItemType = typeof(SPLanguage), CollectionIndexerMethodClientName = "GetById")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPLanguageCollection : SPBaseCollection
	{
		// Token: 0x0600D7F0 RID: 55280 RVA: 0x0055197C File Offset: 0x0054FB7C
		internal SPLanguageCollection(object[,] rgObj)
		{
			this.m_rgCollection = new ArrayList();
			int length = rgObj.GetLength(1);
			for (int i = 0; i < length; i++)
			{
				int num = Convert.ToInt32(rgObj[0, i], CultureInfo.InvariantCulture);
				string text = Convert.ToString(rgObj[1, i], CultureInfo.InvariantCulture);
				SPLanguage splanguage = new SPLanguage(num, text, null);
				this.m_rgCollection.Add(splanguage);
			}
		}

		// Token: 0x0600D7F1 RID: 55281 RVA: 0x005519EC File Offset: 0x0054FBEC
		internal SPLanguageCollection(SPLanguage[] rgObj)
		{
			this.m_rgCollection = new ArrayList();
			int num = rgObj.Length;
			for (int i = 0; i < num; i++)
			{
				int lcid = rgObj[i].LCID;
				string displayName = rgObj[i].DisplayName;
				string languageTag = rgObj[i].LanguageTag;
				SPLanguage splanguage = new SPLanguage(lcid, displayName, languageTag);
				this.m_rgCollection.Add(splanguage);
			}
		}

		// Token: 0x17004223 RID: 16931
		// (get) Token: 0x0600D7F2 RID: 55282 RVA: 0x00551A4F File Offset: 0x0054FC4F
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgCollection.Count;
			}
		}

		// Token: 0x17004224 RID: 16932
		public SPLanguage this[int index]
		{
			get
			{
				if (index >= 0 && index < this.m_rgCollection.Count)
				{
					return (SPLanguage)this.m_rgCollection[index];
				}
				throw new ArgumentOutOfRangeException("index", SPResource.GetString("CollectionIndexOutOfRange", new object[0]));
			}
		}

		// Token: 0x17004225 RID: 16933
		// (get) Token: 0x0600D7F4 RID: 55284 RVA: 0x00551A9C File Offset: 0x0054FC9C
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600D7F5 RID: 55285 RVA: 0x00551AA0 File Offset: 0x0054FCA0
		[ClientCallableMethod(CacheReturnValue = true)]
		internal SPLanguage GetById(int id)
		{
			foreach (object obj in this.m_rgCollection)
			{
				SPLanguage splanguage = (SPLanguage)obj;
				if (splanguage.LCID == id)
				{
					return splanguage;
				}
			}
			return null;
		}

		// Token: 0x0600D7F6 RID: 55286 RVA: 0x00551B04 File Offset: 0x0054FD04
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0600D7F7 RID: 55287 RVA: 0x00551B0D File Offset: 0x0054FD0D
		internal override void Undirty()
		{
		}

		// Token: 0x0400882D RID: 34861
		private ArrayList m_rgCollection;
	}
}
