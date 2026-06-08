using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014CC RID: 5324
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLink
	{
		// Token: 0x0600D7F8 RID: 55288 RVA: 0x00551B10 File Offset: 0x0054FD10
		internal SPLink(SPWeb web, char cStatus, string sUrl, string sUrlParameter, Guid gWebId, Guid gFieldId)
		{
			this.m_cStatus = cStatus;
			if (sUrl.Length > 0 && sUrl[0] == '/')
			{
				this.m_sServerRelativeUrl = sUrl;
			}
			else if (SPUtility.IsAbsoluteUrl(sUrl))
			{
				this.m_sServerRelativeUrl = null;
				this.m_sAbsoluteUrl = sUrl;
			}
			else
			{
				this.m_sServerRelativeUrl = web.GetServerRelativeUrlFromUrl(sUrl, true, false);
			}
			if (this.m_sAbsoluteUrl == null)
			{
				this.m_sAbsoluteUrl = web.Site.MakeFullUrl(this.m_sServerRelativeUrl);
			}
			this.m_sUrlParameter = sUrlParameter;
			this.m_gWebId = gWebId;
			this.m_gFieldId = gFieldId;
		}

		// Token: 0x17004226 RID: 16934
		// (get) Token: 0x0600D7F9 RID: 55289 RVA: 0x00551BA5 File Offset: 0x0054FDA5
		[PoundPercentUnsafe(ID = "e3589687-f3ba-4e67-b45f-66f99211923d", AlternateNotImplemented = true)]
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_sServerRelativeUrl;
			}
		}

		// Token: 0x17004227 RID: 16935
		// (get) Token: 0x0600D7FA RID: 55290 RVA: 0x00551BAD File Offset: 0x0054FDAD
		[PoundPercentUnsafe(ID = "d1db81ba-8316-4634-b338-b22d67db965f", AlternateNotImplemented = true)]
		public string Url
		{
			get
			{
				return this.m_sAbsoluteUrl;
			}
		}

		// Token: 0x17004228 RID: 16936
		// (get) Token: 0x0600D7FB RID: 55291 RVA: 0x00551BB5 File Offset: 0x0054FDB5
		public bool IsInternal
		{
			get
			{
				return this.m_cStatus != 'U';
			}
		}

		// Token: 0x17004229 RID: 16937
		// (get) Token: 0x0600D7FC RID: 55292 RVA: 0x00551BC4 File Offset: 0x0054FDC4
		public bool IsBroken
		{
			get
			{
				return this.m_cStatus == 'N';
			}
		}

		// Token: 0x1700422A RID: 16938
		// (get) Token: 0x0600D7FD RID: 55293 RVA: 0x00551BD0 File Offset: 0x0054FDD0
		public bool IsToFolder
		{
			get
			{
				return this.m_cStatus == 'W' || this.m_cStatus == 'D';
			}
		}

		// Token: 0x1700422B RID: 16939
		// (get) Token: 0x0600D7FE RID: 55294 RVA: 0x00551BE8 File Offset: 0x0054FDE8
		[PoundPercentUnsafe(ID = "7e5e4448-19ec-42d8-9e52-87ff8bf65db0", AlternateNotImplemented = true)]
		public string UrlParameter
		{
			get
			{
				return this.m_sUrlParameter;
			}
		}

		// Token: 0x1700422C RID: 16940
		// (get) Token: 0x0600D7FF RID: 55295 RVA: 0x00551BF0 File Offset: 0x0054FDF0
		public Guid WebId
		{
			get
			{
				return this.m_gWebId;
			}
		}

		// Token: 0x1700422D RID: 16941
		// (get) Token: 0x0600D800 RID: 55296 RVA: 0x00551BF8 File Offset: 0x0054FDF8
		internal Guid FieldId
		{
			get
			{
				return this.m_gFieldId;
			}
		}

		// Token: 0x0400882E RID: 34862
		private char m_cStatus;

		// Token: 0x0400882F RID: 34863
		private string m_sAbsoluteUrl;

		// Token: 0x04008830 RID: 34864
		private string m_sServerRelativeUrl;

		// Token: 0x04008831 RID: 34865
		private string m_sUrlParameter;

		// Token: 0x04008832 RID: 34866
		private Guid m_gWebId;

		// Token: 0x04008833 RID: 34867
		private Guid m_gFieldId;
	}
}
