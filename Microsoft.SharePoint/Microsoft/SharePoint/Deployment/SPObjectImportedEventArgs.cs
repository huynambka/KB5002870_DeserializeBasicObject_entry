using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001805 RID: 6149
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPObjectImportedEventArgs : EventArgs
	{
		// Token: 0x0600FE29 RID: 65065 RVA: 0x006400EA File Offset: 0x0063E2EA
		public SPObjectImportedEventArgs(SPDeploymentObjectType type, string sourceUrl, string targetUrl, Guid sourceId, Guid tagetId)
		{
			this.m_sourceUrl = sourceUrl;
			this.m_targetUrl = targetUrl;
			this.m_sourceId = sourceId;
			this.m_targetId = tagetId;
			this.m_type = type;
		}

		// Token: 0x0600FE2A RID: 65066 RVA: 0x00640118 File Offset: 0x0063E318
		internal SPObjectImportedEventArgs(SPDeploymentObjectType type, DeploymentObject deployObject, SPObjectImportedEventArgs.TargetURLAndIdCallback callback)
		{
			this.m_sourceUrl = deployObject.Url;
			this.m_targetUrl = null;
			this.m_sourceId = deployObject.Id;
			this.m_targetId = Guid.Empty;
			this.m_type = type;
			this.m_deployObject = deployObject;
			this.m_targetUrlIdCallback = callback;
		}

		// Token: 0x17004DF4 RID: 19956
		// (get) Token: 0x0600FE2B RID: 65067 RVA: 0x0064016A File Offset: 0x0063E36A
		public string SourceUrl
		{
			get
			{
				return this.m_sourceUrl;
			}
		}

		// Token: 0x17004DF5 RID: 19957
		// (get) Token: 0x0600FE2C RID: 65068 RVA: 0x00640172 File Offset: 0x0063E372
		public string TargetUrl
		{
			get
			{
				if (this.m_targetUrlIdCallback != null)
				{
					this.m_targetUrlIdCallback(this.m_deployObject, out this.m_targetUrl, out this.m_targetId);
					this.m_targetUrlIdCallback = null;
					this.m_deployObject = null;
				}
				return this.m_targetUrl;
			}
		}

		// Token: 0x17004DF6 RID: 19958
		// (get) Token: 0x0600FE2D RID: 65069 RVA: 0x006401AD File Offset: 0x0063E3AD
		public Guid SourceId
		{
			get
			{
				return this.m_sourceId;
			}
		}

		// Token: 0x17004DF7 RID: 19959
		// (get) Token: 0x0600FE2E RID: 65070 RVA: 0x006401B5 File Offset: 0x0063E3B5
		public Guid TargetId
		{
			get
			{
				if (this.m_targetUrlIdCallback != null)
				{
					this.m_targetUrlIdCallback(this.m_deployObject, out this.m_targetUrl, out this.m_targetId);
					this.m_targetUrlIdCallback = null;
					this.m_deployObject = null;
				}
				return this.m_targetId;
			}
		}

		// Token: 0x17004DF8 RID: 19960
		// (get) Token: 0x0600FE2F RID: 65071 RVA: 0x006401F0 File Offset: 0x0063E3F0
		public SPDeploymentObjectType Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x04009CB1 RID: 40113
		private string m_sourceUrl;

		// Token: 0x04009CB2 RID: 40114
		private string m_targetUrl;

		// Token: 0x04009CB3 RID: 40115
		private Guid m_sourceId;

		// Token: 0x04009CB4 RID: 40116
		private Guid m_targetId;

		// Token: 0x04009CB5 RID: 40117
		private SPDeploymentObjectType m_type;

		// Token: 0x04009CB6 RID: 40118
		private SPObjectImportedEventArgs.TargetURLAndIdCallback m_targetUrlIdCallback;

		// Token: 0x04009CB7 RID: 40119
		private DeploymentObject m_deployObject;

		// Token: 0x02001806 RID: 6150
		// (Invoke) Token: 0x0600FE31 RID: 65073
		internal delegate void TargetURLAndIdCallback(DeploymentObject deployObject, out string targetUrl, out Guid targetId);
	}
}
