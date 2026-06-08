using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200339D RID: 13213
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPSkySyncRedirHandler : IDisposable
	{
		// Token: 0x17009FE5 RID: 40933
		// (get) Token: 0x0601EEEA RID: 126698 RVA: 0x00AA9B21 File Offset: 0x00AA7D21
		internal HttpContext Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x17009FE6 RID: 40934
		// (get) Token: 0x0601EEEB RID: 126699 RVA: 0x00AA9B29 File Offset: 0x00AA7D29
		internal Uri RedirectUri
		{
			get
			{
				if (!this.m_isValidated)
				{
					throw new InvalidOperationException();
				}
				return this.m_uriRedirect;
			}
		}

		// Token: 0x0601EEEC RID: 126700 RVA: 0x00AA9B40 File Offset: 0x00AA7D40
		internal SPSkySyncRedirHandler(HttpContext context, SPWeb contentWeb)
		{
			this.ResetFlags();
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.m_context = context;
			this.m_parsedQueryString = this.m_context.Request.QueryString;
			this.m_contextWeb = contentWeb;
			this.Initialize();
		}

		// Token: 0x0601EEED RID: 126701 RVA: 0x00AA9B91 File Offset: 0x00AA7D91
		private void ResetFlags()
		{
			this.m_isValidated = false;
			this.m_context = null;
			this.m_parsedQueryString = null;
			this.m_contextWeb = null;
			this.m_gResourceId = Guid.Empty;
			this.m_type = SPSkySyncRedirHandler.RedirType.Uninitialized;
		}

		// Token: 0x0601EEEE RID: 126702 RVA: 0x00AA9BC1 File Offset: 0x00AA7DC1
		void IDisposable.Dispose()
		{
			this.ResetFlags();
		}

		// Token: 0x0601EEEF RID: 126703 RVA: 0x00AA9BCC File Offset: 0x00AA7DCC
		private void Initialize()
		{
			if (this.m_parsedQueryString == null)
			{
				ULS.SendTraceTag(9203982U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize :  m_parsedQueryString is null.");
				throw new InvalidOperationException();
			}
			string text = this.m_parsedQueryString["ResourceId"];
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					this.m_gResourceId = Guid.Parse(text);
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(9203983U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Unable to find a valid guid in ResourceId parameter. Exception: {0}", new object[] { ex });
				}
			}
			string text2 = this.m_parsedQueryString["Type"];
			if (!string.IsNullOrEmpty(text2))
			{
				try
				{
					this.m_type = (SPSkySyncRedirHandler.RedirType)int.Parse(text2, CultureInfo.InvariantCulture);
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(9203984U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Unable to find a valid integer in Type parameter. Exception: {0}", new object[] { ex2 });
				}
			}
			if (this.m_type == SPSkySyncRedirHandler.RedirType.Uninitialized)
			{
				ULS.SendTraceTag(9203985U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Type not specified by redirect.");
				throw new InvalidOperationException();
			}
			if (this.m_type <= SPSkySyncRedirHandler.RedirType.Uninitialized || this.m_type >= SPSkySyncRedirHandler.RedirType.Max)
			{
				ULS.SendTraceTag(17637890U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Type = {0} out of range.", new object[] { this.m_type });
				throw new InvalidOperationException();
			}
			if (this.m_type == SPSkySyncRedirHandler.RedirType.ShareUrl)
			{
				this.InitSharingUrl();
				return;
			}
			if (this.m_type == SPSkySyncRedirHandler.RedirType.ViewOnlineUrlTemplate)
			{
				this.InitViewOnlineUrl();
				return;
			}
			if (this.m_type == SPSkySyncRedirHandler.RedirType.ShareUrlV2)
			{
				this.InitShareUrlV2();
			}
		}

		// Token: 0x0601EEF0 RID: 126704 RVA: 0x00AA9D58 File Offset: 0x00AA7F58
		private void InitCommon(out SPFile file, out SPFolder folder)
		{
			if (this.m_gResourceId == Guid.Empty)
			{
				ULS.SendTraceTag(9203986U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitCommon : ResourceId not specified by redirect.");
				throw new InvalidOperationException();
			}
			if (this.m_contextWeb == null)
			{
				ULS.SendTraceTag(9203987U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitCommon : No context web.");
				throw new InvalidOperationException();
			}
			SPResourcePath serverRelativePathFromUniqueId = this.m_contextWeb.GetServerRelativePathFromUniqueId(this.m_gResourceId);
			if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
			{
				ULS.SendTraceTag(17637891U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitCommon : ResourceId {0} cannot be located in the site collection {1}.", new object[]
				{
					this.m_gResourceId,
					this.m_contextWeb.Site.ID
				});
				throw new FileNotFoundException();
			}
			object fileOrFolderObject = this.m_contextWeb.GetFileOrFolderObject(serverRelativePathFromUniqueId);
			file = fileOrFolderObject as SPFile;
			folder = fileOrFolderObject as SPFolder;
			if (file == null && folder == null)
			{
				ULS.SendTraceTag(17637892U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitCommon : ResourceId {0} in the site collection {1} is neither a file nor a folder.", new object[]
				{
					this.m_gResourceId,
					this.m_contextWeb.Site.ID
				});
				throw new FileNotFoundException();
			}
		}

		// Token: 0x0601EEF1 RID: 126705 RVA: 0x00AA9E8C File Offset: 0x00AA808C
		[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603" })]
		private void InitSharingUrl()
		{
			SPFile spfile = null;
			SPFolder spfolder = null;
			this.InitCommon(out spfile, out spfolder);
			SPListItem splistItem = null;
			if (spfile != null)
			{
				splistItem = spfile.Item;
			}
			else if (spfolder != null)
			{
				splistItem = spfolder.Item;
			}
			if (splistItem == null)
			{
				ULS.SendTraceTag(9203988U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitSharingUrl : No list item.");
				if (spfolder != null)
				{
					throw new DirectoryNotFoundException();
				}
				throw new FileNotFoundException();
			}
			else
			{
				if (splistItem.ParentList.DefaultView == null)
				{
					ULS.SendTraceTag(9203989U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitSharingUrl : No default view.");
					throw new InvalidOperationException();
				}
				string text = string.Concat(new string[]
				{
					this.m_contextWeb.Url,
					"/",
					SPHttpUtility.UrlPathEncode(splistItem.ParentList.DefaultView.Url, false),
					"?sharingDialogForListItemId=",
					SyncUtils.ToString(splistItem.ID, "D")
				});
				this.m_uriRedirect = new Uri(text);
				this.m_isValidated = true;
				return;
			}
		}

		// Token: 0x0601EEF2 RID: 126706 RVA: 0x00AA9F84 File Offset: 0x00AA8184
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		private void InitViewOnlineUrl()
		{
			SPFile spfile = null;
			SPFolder spfolder = null;
			this.InitCommon(out spfile, out spfolder);
			string text;
			if (spfile != null)
			{
				if (spfile.ServerRedirectedUrl != null)
				{
					text = spfile.ServerRedirectedUrl;
				}
				else
				{
					text = SPUtility.LightBoxRedirectFromFile(spfile);
					if (string.IsNullOrEmpty(text))
					{
						text = SPHttpUtility.UrlPathEncode(this.m_contextWeb.Site.MakeFullUrl(spfile.ParentFolder.ServerRelativeUrl), false);
					}
				}
			}
			else if (spfolder != null)
			{
				text = SPHttpUtility.UrlPathEncode(this.m_contextWeb.Site.MakeFullUrl(spfolder.ServerRelativeUrl), false);
			}
			else
			{
				ULS.SendTraceTag(17637893U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitViewOnlineUrl : Unable to determine ResourceId target.  Navigate to root of web.");
				text = this.m_contextWeb.Url;
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17637894U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitViewOnlineUrl : Redirect URL is null or empty.");
				throw new InvalidOperationException();
			}
			this.m_uriRedirect = new Uri(text);
			this.m_isValidated = true;
		}

		// Token: 0x0601EEF3 RID: 126707 RVA: 0x00AAA064 File Offset: 0x00AA8264
		private void InitShareUrlV2()
		{
			SPFile spfile = null;
			SPFolder spfolder = null;
			this.InitCommon(out spfile, out spfolder);
			SPListItem splistItem = null;
			if (spfile != null)
			{
				splistItem = spfile.Item;
			}
			else if (spfolder != null)
			{
				splistItem = spfolder.Item;
			}
			if (splistItem != null)
			{
				this.m_uriRedirect = new Uri(SPUtility.GetShareUiUrl(splistItem, "NGSC", false));
				this.m_isValidated = true;
				return;
			}
			ULS.SendTraceTag(22062850U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitShareUrlV2 : No list item.");
			if (spfolder != null)
			{
				throw new DirectoryNotFoundException();
			}
			throw new FileNotFoundException();
		}

		// Token: 0x040198C4 RID: 104644
		private const string ResourceIdParam = "ResourceId";

		// Token: 0x040198C5 RID: 104645
		private const string TypeParam = "Type";

		// Token: 0x040198C6 RID: 104646
		private bool m_isValidated;

		// Token: 0x040198C7 RID: 104647
		private HttpContext m_context;

		// Token: 0x040198C8 RID: 104648
		private NameValueCollection m_parsedQueryString;

		// Token: 0x040198C9 RID: 104649
		private SPWeb m_contextWeb;

		// Token: 0x040198CA RID: 104650
		private Guid m_gResourceId;

		// Token: 0x040198CB RID: 104651
		private SPSkySyncRedirHandler.RedirType m_type;

		// Token: 0x040198CC RID: 104652
		private Uri m_uriRedirect;

		// Token: 0x0200339E RID: 13214
		internal enum RedirType
		{
			// Token: 0x040198CE RID: 104654
			Uninitialized,
			// Token: 0x040198CF RID: 104655
			ShareUrl,
			// Token: 0x040198D0 RID: 104656
			ViewOnlineUrlTemplate,
			// Token: 0x040198D1 RID: 104657
			ShareUrlV2,
			// Token: 0x040198D2 RID: 104658
			Max
		}
	}
}
