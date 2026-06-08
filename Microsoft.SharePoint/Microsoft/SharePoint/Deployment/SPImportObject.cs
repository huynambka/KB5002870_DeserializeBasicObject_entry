using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001826 RID: 6182
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPImportObject : SPDeploymentObject
	{
		// Token: 0x0600FF81 RID: 65409 RVA: 0x00649127 File Offset: 0x00647327
		internal SPImportObject()
		{
		}

		// Token: 0x0600FF82 RID: 65410 RVA: 0x0064912F File Offset: 0x0064732F
		internal SPImportObject(Guid objectId, SPDeploymentObjectType objectType, Guid parentId, string sourceUrl, string targetParentUrl, string targetName, bool isDependency)
			: base(objectId, objectType, parentId)
		{
			this.m_sourceUrl = sourceUrl;
			this.m_targetParentUrl = targetParentUrl;
			this.m_isDependency = isDependency;
			this.m_targetName = targetName;
		}

		// Token: 0x0600FF83 RID: 65411 RVA: 0x0064915A File Offset: 0x0064735A
		internal SPImportObject(Guid objectId, SPDeploymentObjectType objectType, string sourceUrl)
			: base(objectId, objectType, Guid.Empty)
		{
			this.m_sourceUrl = sourceUrl;
		}

		// Token: 0x17004E57 RID: 20055
		// (get) Token: 0x0600FF84 RID: 65412 RVA: 0x00649170 File Offset: 0x00647370
		// (set) Token: 0x0600FF85 RID: 65413 RVA: 0x00649178 File Offset: 0x00647378
		public string SourceUrl
		{
			get
			{
				return this.m_sourceUrl;
			}
			internal set
			{
				this.m_sourceUrl = value;
			}
		}

		// Token: 0x17004E58 RID: 20056
		// (get) Token: 0x0600FF86 RID: 65414 RVA: 0x00649181 File Offset: 0x00647381
		// (set) Token: 0x0600FF87 RID: 65415 RVA: 0x0064918C File Offset: 0x0064738C
		public string TargetParentUrl
		{
			get
			{
				return this.m_targetParentUrl;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_targetParentUrl = value;
				if (this.m_targetParentUrl.StartsWith("http"))
				{
					this.m_targetParentUrl = SPUtilityInternal.GetServerRelUrlFromFullUrl(this.m_targetParentUrl);
				}
				if (!this.m_targetParentUrl.EndsWith("/"))
				{
					this.m_targetParentUrl += "/";
				}
				if (!this.m_targetParentUrl.StartsWith("/"))
				{
					this.m_targetParentUrl = "/" + this.m_targetParentUrl;
				}
			}
		}

		// Token: 0x17004E59 RID: 20057
		// (get) Token: 0x0600FF88 RID: 65416 RVA: 0x00649221 File Offset: 0x00647421
		// (set) Token: 0x0600FF89 RID: 65417 RVA: 0x00649229 File Offset: 0x00647429
		public string TargetName
		{
			get
			{
				return this.m_targetName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (base.Type != SPDeploymentObjectType.Web)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Target name is only supported for objects of type SPDeploymentObjectType.Web", new object[0]));
				}
				this.m_targetName = value;
			}
		}

		// Token: 0x17004E5A RID: 20058
		// (get) Token: 0x0600FF8A RID: 65418 RVA: 0x00649264 File Offset: 0x00647464
		public bool IsDependency
		{
			get
			{
				return this.m_isDependency;
			}
		}

		// Token: 0x17004E5B RID: 20059
		// (get) Token: 0x0600FF8B RID: 65419 RVA: 0x0064926C File Offset: 0x0064746C
		// (set) Token: 0x0600FF8C RID: 65420 RVA: 0x00649274 File Offset: 0x00647474
		internal string ListItemTargetIntId { get; set; }

		// Token: 0x17004E5C RID: 20060
		// (get) Token: 0x0600FF8D RID: 65421 RVA: 0x0064927D File Offset: 0x0064747D
		// (set) Token: 0x0600FF8E RID: 65422 RVA: 0x00649285 File Offset: 0x00647485
		internal string ListItemSourceIntId { get; set; }

		// Token: 0x04009D90 RID: 40336
		private string m_targetParentUrl;

		// Token: 0x04009D91 RID: 40337
		private bool m_isDependency;

		// Token: 0x04009D92 RID: 40338
		private string m_sourceUrl;

		// Token: 0x04009D93 RID: 40339
		private string m_targetName;
	}
}
