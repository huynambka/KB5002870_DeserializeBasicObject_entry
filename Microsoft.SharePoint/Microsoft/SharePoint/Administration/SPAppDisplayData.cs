using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000674 RID: 1652
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppDisplayData
	{
		// Token: 0x0600411A RID: 16666 RVA: 0x00208E9C File Offset: 0x0020709C
		internal SPAppDisplayData(XmlNode appDisplayDataDef)
		{
			this.appDisplayDataDef = appDisplayDataDef;
		}

		// Token: 0x170011E3 RID: 4579
		// (get) Token: 0x0600411B RID: 16667 RVA: 0x00208EAB File Offset: 0x002070AB
		public Uri ThumbnailUrl
		{
			get
			{
				this.EnsureAppDisplayData();
				return this.thumbnailUrl;
			}
		}

		// Token: 0x170011E4 RID: 4580
		// (get) Token: 0x0600411C RID: 16668 RVA: 0x00208EB9 File Offset: 0x002070B9
		public Uri LaunchUrl
		{
			get
			{
				this.EnsureAppDisplayData();
				return this.launchUrl;
			}
		}

		// Token: 0x170011E5 RID: 4581
		// (get) Token: 0x0600411D RID: 16669 RVA: 0x00208EC7 File Offset: 0x002070C7
		public bool ShowInStoreFront
		{
			get
			{
				return this.appDisplayDataDef != null;
			}
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x00208ED8 File Offset: 0x002070D8
		private void EnsureAppDisplayData()
		{
			if (!this.appDisplayDataInitialized && this.appDisplayDataDef != null)
			{
				this.appDisplayDataInitialized = true;
				string text = SPUtility.XmlGetAttrVal(this.appDisplayDataDef, "ThumbnailUrl");
				if (!Uri.TryCreate(text, UriKind.RelativeOrAbsolute, out this.thumbnailUrl))
				{
					this.thumbnailUrl = null;
				}
				string text2 = SPUtility.XmlGetAttrVal(this.appDisplayDataDef, "LaunchUrl");
				if (!Uri.TryCreate(text2, UriKind.RelativeOrAbsolute, out this.launchUrl))
				{
					this.launchUrl = null;
				}
			}
		}

		// Token: 0x040029DD RID: 10717
		private const string TagThumbnailUrl = "ThumbnailUrl";

		// Token: 0x040029DE RID: 10718
		private const string TagLaunchUrl = "LaunchUrl";

		// Token: 0x040029DF RID: 10719
		private Uri thumbnailUrl;

		// Token: 0x040029E0 RID: 10720
		private Uri launchUrl;

		// Token: 0x040029E1 RID: 10721
		private XmlNode appDisplayDataDef;

		// Token: 0x040029E2 RID: 10722
		private bool appDisplayDataInitialized;
	}
}
