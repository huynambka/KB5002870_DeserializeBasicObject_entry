using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001815 RID: 6165
	[XmlType("ExportObjects")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExportObjectCollection : SPBaseCollection
	{
		// Token: 0x0600FE8D RID: 65165 RVA: 0x00641B49 File Offset: 0x0063FD49
		public SPExportObjectCollection()
		{
			this.m_deployObjectList = new List<SPExportObject>();
		}

		// Token: 0x0600FE8E RID: 65166 RVA: 0x00641B5C File Offset: 0x0063FD5C
		public SPExportObjectCollection(int capacity)
		{
			this.m_deployObjectList = new List<SPExportObject>(capacity);
		}

		// Token: 0x17004E11 RID: 19985
		// (get) Token: 0x0600FE8F RID: 65167 RVA: 0x00641B70 File Offset: 0x0063FD70
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_deployObjectList.Count;
			}
		}

		// Token: 0x17004E12 RID: 19986
		// (get) Token: 0x0600FE90 RID: 65168 RVA: 0x00641B7D File Offset: 0x0063FD7D
		internal override bool IsDirty
		{
			get
			{
				return this.m_isDirty;
			}
		}

		// Token: 0x0600FE91 RID: 65169 RVA: 0x00641B85 File Offset: 0x0063FD85
		internal override object ItemAtIndex(int index)
		{
			return this.m_deployObjectList[index];
		}

		// Token: 0x17004E13 RID: 19987
		public SPExportObject this[int index]
		{
			get
			{
				return this.m_deployObjectList[index];
			}
		}

		// Token: 0x0600FE93 RID: 65171 RVA: 0x00641BA1 File Offset: 0x0063FDA1
		public void Add(SPExportObject exportObj)
		{
			if (exportObj == null)
			{
				throw new ArgumentNullException("exportObj");
			}
			exportObj.Validate();
			this.m_deployObjectList.Add(exportObj);
			this.m_isDirty = true;
		}

		// Token: 0x0600FE94 RID: 65172 RVA: 0x00641BCC File Offset: 0x0063FDCC
		public void CopyTo(SPExportObject[] exportObjArray, int index)
		{
			if (exportObjArray == null)
			{
				throw new ArgumentNullException("exportObjArray");
			}
			for (int i = 0; i < this.Count; i++)
			{
				exportObjArray.SetValue(this[i], index + i);
			}
		}

		// Token: 0x0600FE95 RID: 65173 RVA: 0x00641C08 File Offset: 0x0063FE08
		public void Clear()
		{
			this.m_deployObjectList.Clear();
		}

		// Token: 0x0600FE96 RID: 65174 RVA: 0x00641C15 File Offset: 0x0063FE15
		internal override void Undirty()
		{
			this.m_isDirty = false;
		}

		// Token: 0x04009D29 RID: 40233
		private List<SPExportObject> m_deployObjectList;

		// Token: 0x04009D2A RID: 40234
		private bool m_isDirty;
	}
}
