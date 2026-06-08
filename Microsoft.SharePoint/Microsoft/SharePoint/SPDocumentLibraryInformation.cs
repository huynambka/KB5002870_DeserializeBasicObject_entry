using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x02001712 RID: 5906
	[ClientCallableType(ServerTypeId = "FB3DDD20-725D-4C42-8C72-34C5EFC2A0B4", Name = "DocumentLibraryInformation", ValueObject = true)]
	internal sealed class SPDocumentLibraryInformation
	{
		// Token: 0x0600F45A RID: 62554 RVA: 0x005FAB87 File Offset: 0x005F8D87
		internal SPDocumentLibraryInformation(string title, string absoluteUrl, string serverRelativeUrl, string internalName, DateTime modified, string modifiedFriendlyDisplay)
		{
			this.m_title = title;
			this.m_absoluteUrl = absoluteUrl;
			this.m_serverRelativeUrl = serverRelativeUrl;
			this.m_internalName = internalName;
			this.m_modified = modified;
			this.m_modifiedFriendlyDisplay = modifiedFriendlyDisplay;
		}

		// Token: 0x17004B43 RID: 19267
		// (get) Token: 0x0600F45B RID: 62555 RVA: 0x005FABBC File Offset: 0x005F8DBC
		[ClientCallableProperty]
		public string Title
		{
			get
			{
				return this.m_title;
			}
		}

		// Token: 0x17004B44 RID: 19268
		// (get) Token: 0x0600F45C RID: 62556 RVA: 0x005FABC4 File Offset: 0x005F8DC4
		[ClientCallableProperty]
		public string AbsoluteUrl
		{
			get
			{
				return this.m_absoluteUrl;
			}
		}

		// Token: 0x17004B45 RID: 19269
		// (get) Token: 0x0600F45D RID: 62557 RVA: 0x005FABCC File Offset: 0x005F8DCC
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "908a6938-65c3-4370-bed2-5f90bb628660")]
		[ClientCallableProperty]
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17004B46 RID: 19270
		// (get) Token: 0x0600F45E RID: 62558 RVA: 0x005FABD4 File Offset: 0x005F8DD4
		public string InternalName
		{
			get
			{
				return this.m_internalName;
			}
		}

		// Token: 0x17004B47 RID: 19271
		// (get) Token: 0x0600F45F RID: 62559 RVA: 0x005FABDC File Offset: 0x005F8DDC
		[ClientCallableProperty]
		public DateTime Modified
		{
			get
			{
				return this.m_modified;
			}
		}

		// Token: 0x17004B48 RID: 19272
		// (get) Token: 0x0600F460 RID: 62560 RVA: 0x005FABE4 File Offset: 0x005F8DE4
		[ClientCallableProperty]
		public string ModifiedFriendlyDisplay
		{
			get
			{
				return this.m_modifiedFriendlyDisplay;
			}
		}

		// Token: 0x040097C0 RID: 38848
		private string m_title;

		// Token: 0x040097C1 RID: 38849
		private string m_absoluteUrl;

		// Token: 0x040097C2 RID: 38850
		private string m_serverRelativeUrl;

		// Token: 0x040097C3 RID: 38851
		private string m_internalName;

		// Token: 0x040097C4 RID: 38852
		private DateTime m_modified;

		// Token: 0x040097C5 RID: 38853
		private string m_modifiedFriendlyDisplay;
	}
}
