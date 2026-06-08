using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;

namespace Microsoft.SharePoint.IR;

internal class RemoteItemUrlHandler : BaseHandler
{
	internal override void HandleRequestImpl(SharedWithContext context, IRReference aIRReference)
	{
		aIRReference.RemoteItemLinkingUrl = context.SourceItem.LinkingUrl;
		aIRReference.RemoteItemListUrl = context.SourceItem.ParentList.DefaultViewUrl;
		aIRReference.RemoteItemParentListViewUrl = GetParentListViewUrl(context);
		aIRReference.RemoteItemServerRedirectedEmbedUrl = context.SourceItem.ServerRedirectedEmbedUrl;
		aIRReference.RemoteItemServerRedirectedPreviewUrl = context.SourceItem.ServerRedirectedPreviewUrl;
		aIRReference.RemoteItemServerRedirectedUrl = context.SourceItem.ServerRedirectedUrl;
		aIRReference.RemoteItemServerRelativeUrl = GetTargetItemServerRelativeUrl(context);
		aIRReference.RemoteItemSiteUrl = context.SourceItemParentSite.Url;
		aIRReference.RemoteItemWebUrl = context.SourceItemParentWeb.Url;
	}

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
		ULS.SendTraceTag(23130781u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "The target item '{0}' on web '{1}' of site '{2}' is neither a file or a folder.", context.SourceItem.UniqueId, context.SourceItemParentWeb.ID, context.SourceItemParentSite.ID);
		return null;
	}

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
