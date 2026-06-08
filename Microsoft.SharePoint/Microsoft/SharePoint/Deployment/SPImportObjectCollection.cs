using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001827 RID: 6183
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPImportObjectCollection : SPBaseCollection
	{
		// Token: 0x0600FF8F RID: 65423 RVA: 0x0064928E File Offset: 0x0064748E
		public SPImportObjectCollection()
		{
			this.m_deployObjectList = new List<SPImportObject>();
		}

		// Token: 0x0600FF90 RID: 65424 RVA: 0x006492A1 File Offset: 0x006474A1
		public SPImportObjectCollection(int capacity)
		{
			this.m_deployObjectList = new List<SPImportObject>(capacity);
		}

		// Token: 0x17004E5D RID: 20061
		// (get) Token: 0x0600FF91 RID: 65425 RVA: 0x006492B5 File Offset: 0x006474B5
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_deployObjectList.Count;
			}
		}

		// Token: 0x17004E5E RID: 20062
		// (get) Token: 0x0600FF92 RID: 65426 RVA: 0x006492C2 File Offset: 0x006474C2
		internal override bool IsDirty
		{
			get
			{
				return this.m_isDirty;
			}
		}

		// Token: 0x0600FF93 RID: 65427 RVA: 0x006492CA File Offset: 0x006474CA
		internal override object ItemAtIndex(int index)
		{
			return this.m_deployObjectList[index];
		}

		// Token: 0x17004E5F RID: 20063
		public SPImportObject this[int index]
		{
			get
			{
				return this.m_deployObjectList[index];
			}
		}

		// Token: 0x0600FF95 RID: 65429 RVA: 0x006492E6 File Offset: 0x006474E6
		internal void Add(SPImportObject importObj)
		{
			if (importObj == null)
			{
				throw new ArgumentNullException("importObj");
			}
			this.m_deployObjectList.Add(importObj);
			this.m_isDirty = true;
		}

		// Token: 0x0600FF96 RID: 65430 RVA: 0x0064930C File Offset: 0x0064750C
		public void CopyTo(SPImportObject[] importObjArray, int index)
		{
			if (importObjArray == null)
			{
				throw new ArgumentNullException("importObjArray");
			}
			for (int i = 0; i < this.Count; i++)
			{
				importObjArray.SetValue(this[i], index + i);
			}
		}

		// Token: 0x0600FF97 RID: 65431 RVA: 0x00649348 File Offset: 0x00647548
		internal override void Undirty()
		{
			this.m_isDirty = false;
		}

		// Token: 0x0600FF98 RID: 65432 RVA: 0x00649354 File Offset: 0x00647554
		internal void Validate()
		{
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			foreach (SPImportObject spimportObject in this.m_deployObjectList)
			{
				if (spimportObject.Type == SPDeploymentObjectType.ListItem)
				{
					string text = null;
					if (dictionary.TryGetValue(spimportObject.ParentId, out text))
					{
						if (spimportObject.TargetParentUrl.CompareTo(text) != 0)
						{
							throw new SPException(SPResource.GetString("InvalidTargetUrl", new object[0]));
						}
					}
					else
					{
						dictionary.Add(spimportObject.ParentId, spimportObject.TargetParentUrl);
					}
				}
			}
		}

		// Token: 0x04009D96 RID: 40342
		private List<SPImportObject> m_deployObjectList;

		// Token: 0x04009D97 RID: 40343
		private bool m_isDirty;
	}
}
