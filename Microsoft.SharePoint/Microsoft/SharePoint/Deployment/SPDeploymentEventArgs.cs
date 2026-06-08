using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001803 RID: 6147
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeploymentEventArgs : EventArgs
	{
		// Token: 0x0600FE1D RID: 65053 RVA: 0x00640018 File Offset: 0x0063E218
		public SPDeploymentEventArgs(SPDeploymentStatus status, int objectsProcessed, int objectsTotal, string tempDirectoryPath)
		{
			this.m_objectsTotal = objectsTotal;
			this.m_objectsProcessed = objectsProcessed;
			this.m_status = status;
			this.m_tempDirectoryPath = tempDirectoryPath;
		}

		// Token: 0x0600FE1E RID: 65054 RVA: 0x0064003D File Offset: 0x0063E23D
		public SPDeploymentEventArgs(SPDeploymentStatus status, int objectsProcessed, int objectsTotal, string tempDirectoryPath, SPImportObjectCollection rootObjects)
		{
			this.m_objectsTotal = objectsTotal;
			this.m_objectsProcessed = objectsProcessed;
			this.m_status = status;
			this.m_tempDirectoryPath = tempDirectoryPath;
			this.m_rootObjects = rootObjects;
		}

		// Token: 0x17004DEB RID: 19947
		// (get) Token: 0x0600FE1F RID: 65055 RVA: 0x0064006A File Offset: 0x0063E26A
		public int ObjectsProcessed
		{
			get
			{
				return this.m_objectsProcessed;
			}
		}

		// Token: 0x17004DEC RID: 19948
		// (get) Token: 0x0600FE20 RID: 65056 RVA: 0x00640072 File Offset: 0x0063E272
		public int ObjectsTotal
		{
			get
			{
				return this.m_objectsTotal;
			}
		}

		// Token: 0x17004DED RID: 19949
		// (get) Token: 0x0600FE21 RID: 65057 RVA: 0x0064007A File Offset: 0x0063E27A
		public SPDeploymentStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x17004DEE RID: 19950
		// (get) Token: 0x0600FE22 RID: 65058 RVA: 0x00640082 File Offset: 0x0063E282
		public string TempDirectoryPath
		{
			get
			{
				return this.m_tempDirectoryPath;
			}
		}

		// Token: 0x17004DEF RID: 19951
		// (get) Token: 0x0600FE23 RID: 65059 RVA: 0x0064008A File Offset: 0x0063E28A
		public SPImportObjectCollection RootObjects
		{
			get
			{
				if (this.m_rootObjects == null)
				{
					this.m_rootObjects = new SPImportObjectCollection();
				}
				return this.m_rootObjects;
			}
		}

		// Token: 0x04009CA8 RID: 40104
		private int m_objectsProcessed;

		// Token: 0x04009CA9 RID: 40105
		private int m_objectsTotal;

		// Token: 0x04009CAA RID: 40106
		private SPDeploymentStatus m_status;

		// Token: 0x04009CAB RID: 40107
		private string m_tempDirectoryPath;

		// Token: 0x04009CAC RID: 40108
		private SPImportObjectCollection m_rootObjects;
	}
}
