using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001338 RID: 4920
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPCustomWebTemplate : SPWebTemplate
	{
		// Token: 0x0600C4FA RID: 50426 RVA: 0x004F7A2C File Offset: 0x004F5C2C
		internal SPCustomWebTemplate(int globalId, int templateId, string strName, string strTitle, string strDescription, string strImageUrl, bool bUnique, bool bHidden, uint LocaleId, string strProvisionAssembly, string strProvisionClass, string strProvisionData, bool bRootWebOnly, bool bSubWebOnly, string sFilterCategories, string sDisplayCategory)
			: base(templateId, strName, strTitle, strDescription, strImageUrl, 3, bUnique, bHidden, LocaleId, strProvisionAssembly, strProvisionClass, strProvisionData, bRootWebOnly, bSubWebOnly, sFilterCategories, sDisplayCategory, null, false, Guid.Empty, true, null)
		{
			this.m_globalId = globalId;
			this.m_strFileName = strName;
		}

		// Token: 0x0600C4FB RID: 50427 RVA: 0x004F7A74 File Offset: 0x004F5C74
		internal SPCustomWebTemplate(SPPersistedCustomWebTemplate wt)
			: base(wt.TemplateId, wt.Name, wt.Title, wt.Description, "/" + SPUtility.ContextLayoutsFolder + "/images/custprev.png", 3, false, false, wt.LocaleId, null, null, null, false, false, null, null, null, false, Guid.Empty, true, null)
		{
			this.m_templateImage = wt.TemplateImage;
			this.m_globalId = wt.GlobalId;
			this.m_strFileName = wt.FileName;
			this.m_bFarmWideTemplate = true;
		}

		// Token: 0x17003B5A RID: 15194
		// (get) Token: 0x0600C4FC RID: 50428 RVA: 0x004F7AF7 File Offset: 0x004F5CF7
		public string FileName
		{
			get
			{
				return this.m_strFileName;
			}
		}

		// Token: 0x17003B5B RID: 15195
		// (get) Token: 0x0600C4FD RID: 50429 RVA: 0x004F7AFF File Offset: 0x004F5CFF
		public int GlobalId
		{
			get
			{
				return this.m_globalId;
			}
		}

		// Token: 0x17003B5C RID: 15196
		// (get) Token: 0x0600C4FE RID: 50430 RVA: 0x004F7B07 File Offset: 0x004F5D07
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPPersistedFile TemplateImage
		{
			get
			{
				return this.m_templateImage;
			}
		}

		// Token: 0x17003B5D RID: 15197
		// (get) Token: 0x0600C4FF RID: 50431 RVA: 0x004F7B0F File Offset: 0x004F5D0F
		public override bool IsFarmWideTemplate
		{
			get
			{
				return this.m_bFarmWideTemplate;
			}
		}

		// Token: 0x040073F9 RID: 29689
		private SPPersistedFile m_templateImage;

		// Token: 0x040073FA RID: 29690
		private string m_strFileName;

		// Token: 0x040073FB RID: 29691
		private int m_globalId;

		// Token: 0x040073FC RID: 29692
		private bool m_bFarmWideTemplate;
	}
}
