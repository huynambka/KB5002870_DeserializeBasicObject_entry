using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016DD RID: 5853
	internal class ExecutingTransformRequest : SPExecutingConversionRequest
	{
		// Token: 0x0600EDF5 RID: 60917 RVA: 0x005D39BC File Offset: 0x005D1BBC
		internal ExecutingTransformRequest()
		{
		}

		// Token: 0x0600EDF6 RID: 60918 RVA: 0x005D39C4 File Offset: 0x005D1BC4
		internal ExecutingTransformRequest(SPContentDatabase contentDatabase)
		{
			this.m_ContentDatabase = contentDatabase;
		}

		// Token: 0x170048C2 RID: 18626
		// (get) Token: 0x0600EDF7 RID: 60919 RVA: 0x005D39D3 File Offset: 0x005D1BD3
		internal bool SendNotification
		{
			get
			{
				return !string.IsNullOrEmpty(base.PeopleToAlert);
			}
		}

		// Token: 0x170048C3 RID: 18627
		// (get) Token: 0x0600EDF8 RID: 60920 RVA: 0x005D39E3 File Offset: 0x005D1BE3
		// (set) Token: 0x0600EDF9 RID: 60921 RVA: 0x005D39EB File Offset: 0x005D1BEB
		internal string ChildFileName
		{
			get
			{
				return this.strChildFileName;
			}
			set
			{
				this.strChildFileName = value;
				this.strChildFileNameEncoded = SPHttpUtility.HtmlEncode(value);
			}
		}

		// Token: 0x170048C4 RID: 18628
		// (get) Token: 0x0600EDFA RID: 60922 RVA: 0x005D3A00 File Offset: 0x005D1C00
		internal string ChildFileNameEncoded
		{
			get
			{
				return this.strChildFileNameEncoded;
			}
		}

		// Token: 0x170048C5 RID: 18629
		// (get) Token: 0x0600EDFB RID: 60923 RVA: 0x005D3A08 File Offset: 0x005D1C08
		// (set) Token: 0x0600EDFC RID: 60924 RVA: 0x005D3A10 File Offset: 0x005D1C10
		internal string ChildFileUrl
		{
			get
			{
				return this.strChildFileUrl;
			}
			set
			{
				this.strChildFileUrl = value;
			}
		}

		// Token: 0x170048C6 RID: 18630
		// (get) Token: 0x0600EDFD RID: 60925 RVA: 0x005D3A19 File Offset: 0x005D1C19
		// (set) Token: 0x0600EDFE RID: 60926 RVA: 0x005D3A21 File Offset: 0x005D1C21
		internal string ParentFileName
		{
			get
			{
				return this.strParentFileName;
			}
			set
			{
				this.strParentFileName = value;
			}
		}

		// Token: 0x170048C7 RID: 18631
		// (get) Token: 0x0600EDFF RID: 60927 RVA: 0x005D3A2A File Offset: 0x005D1C2A
		// (set) Token: 0x0600EE00 RID: 60928 RVA: 0x005D3A32 File Offset: 0x005D1C32
		internal string ParentFileUrl
		{
			get
			{
				return this.strParentFileUrl;
			}
			set
			{
				this.strParentFileUrl = value;
			}
		}

		// Token: 0x170048C8 RID: 18632
		// (get) Token: 0x0600EE01 RID: 60929 RVA: 0x005D3A3C File Offset: 0x005D1C3C
		internal string ChildFileNameLinked
		{
			get
			{
				return string.Concat(new string[] { "<a href=\"", this.ChildFileUrl, "\">", this.ChildFileNameEncoded, "</a>" });
			}
		}

		// Token: 0x170048C9 RID: 18633
		// (get) Token: 0x0600EE02 RID: 60930 RVA: 0x005D3A80 File Offset: 0x005D1C80
		internal string ParentFileNameLinked
		{
			get
			{
				return string.Concat(new string[] { "<a href=\"", this.ParentFileUrl, "\">", this.ParentFileName, "</a>" });
			}
		}

		// Token: 0x170048CA RID: 18634
		// (get) Token: 0x0600EE03 RID: 60931 RVA: 0x005D3AC4 File Offset: 0x005D1CC4
		internal string ParentFileUrlLinked
		{
			get
			{
				return string.Concat(new string[] { "<a href=\"", this.ParentFileUrl, "\">", this.ParentFileUrl, "</a>" });
			}
		}

		// Token: 0x04009563 RID: 38243
		protected string strChildFileName;

		// Token: 0x04009564 RID: 38244
		protected string strChildFileNameEncoded;

		// Token: 0x04009565 RID: 38245
		protected string strChildFileUrl;

		// Token: 0x04009566 RID: 38246
		protected string strParentFileName;

		// Token: 0x04009567 RID: 38247
		protected string strParentFileUrl;

		// Token: 0x04009568 RID: 38248
		protected SPContentDatabase m_ContentDatabase;
	}
}
