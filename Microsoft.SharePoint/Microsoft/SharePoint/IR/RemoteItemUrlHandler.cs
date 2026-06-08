using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BDC RID: 7132
	internal class RemoteItemUrlHandler : BaseHandler
	{
		// Token: 0x06011B61 RID: 72545 RVA: 0x006D9014 File Offset: 0x006D7214
		internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
		{
			aIRReference.RemoteItemLinkingUrl = context.SourceItem.LinkingUrl;
			aIRReference.RemoteItemListUrl = context.SourceItem.ParentList.DefaultViewUrl;
			aIRReference.RemoteItemParentListViewUrl = this.GetParentListViewUrl(context);
			aIRReference.RemoteItemServerRedirectedEmbedUrl = context.SourceItem.ServerRedirectedEmbedUrl;
			aIRReference.RemoteItemServerRedirectedPreviewUrl = context.SourceItem.ServerRedirectedPreviewUrl;
			aIRReference.RemoteItemServerRedirectedUrl = context.SourceItem.ServerRedirectedUrl;
			aIRReference.RemoteItemServerRelativeUrl = this.GetTargetItemServerRelativeUrl(context);
			aIRReference.RemoteItemSiteUrl = context.SourceItemParentSite.Url;
			aIRReference.RemoteItemWebUrl = context.SourceItemParentWeb.Url;
		}

		// Token: 0x06011B62 RID: 72546 RVA: 0x006D90B8 File Offset: 0x006D72B8
		private string GetTargetItemServerRelativeUrl(SharedWithContext context)
		{
			if (context.SourceItem.File != null)
			{
				return context.SourceItem.File.ServerRelativeUrl;
			}
			if (context.SourceItem.Folder != null)
			{
				return context.SourceItem.Folder.ServerRelativeUrl;
			}
			ULS.SendTraceTag(23130781U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "The target item '{0}' on web '{1}' of site '{2}' is neither a file or a folder.", new object[]
			{
				context.SourceItem.UniqueId,
				context.SourceItemParentWeb.ID,
				context.SourceItemParentSite.ID
			});
			return null;
		}

		// Token: 0x06011B63 RID: 72547 RVA: 0x006D915C File Offset: 0x006D735C
		private string GetParentListViewUrl(SharedWithContext context)
		{
			string defaultViewUrl = context.SourceItem.ParentList.DefaultViewUrl;
			if (!string.IsNullOrEmpty(defaultViewUrl))
			{
				return context.SourceItemParentSite.MakeFullUrl(defaultViewUrl);
			}
			return null;
		}
	}
}
