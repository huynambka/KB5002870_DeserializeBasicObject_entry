using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class ServerUrlFieldRenderWorker : SPFieldRenderWorker
{
	private static readonly Guid useDecodedUrlKillSwitch = new Guid("D42B02C3-C95B-480D-BF08-2294CBEAE8A8");

	private static readonly Guid returnNoExecuteUrlKillSwitch = new Guid("F3805F6D-4981-44BF-A3FA-0F245662A311");

	private static readonly Guid onenoteDotComOuterFrameKillSwitch = new Guid("BDEECD0F-779D-43D4-8C9B-D1A9E6AAA595");

	private static readonly string OneNoteNotebookFileType = "OneNote.Notebook";

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		string serverRelativeUrl = GetServerRelativeUrl(fieldInfo, navigator);
		string hTMLFileType = GetHTMLFileType(fieldInfo, navigator);
		string progId = GetProgId(fieldInfo, navigator);
		Guid uniqueId = GetUniqueId(fieldInfo, navigator);
		string text = (SPKillSwitch.IsActivated(useDecodedUrlKillSwitch, "9/30/2016", "use Decoded Url KillSwitch") ? SPUtility.MapToServerFileRedirect(navigator._listItems.List.ParentWeb, serverRelativeUrl, hTMLFileType, uniqueId, bForHtmlRender: true, -1) : ((SPKillSwitch.IsActivated(onenoteDotComOuterFrameKillSwitch, "5/10/2017", "use Onenote.com outer frame KillSwitch") || !(hTMLFileType == OneNoteNotebookFileType) || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OneNoteDotComOuterFrame)) ? SPUtility.MapToServerFileRedirect(navigator._listItems.List.ParentWeb, SPResourcePath.FromDecodedUrl(serverRelativeUrl), hTMLFileType, uniqueId, bForHtmlRender: true, -1) : SPUtility.GetOneNoteDotComOuterFrame(navigator._listItems.List.ParentWeb, uniqueId, addUrlPrefix: true)));
		if (!SPKillSwitch.IsActivated(returnNoExecuteUrlKillSwitch, "4/24/2017", "return NoExecute Url killswitch") && string.IsNullOrEmpty(text))
		{
			bool noExecute = GetNoExecute(fieldInfo, navigator);
			text = SPUtility.GetServerFileRedirectForHtmlRender(navigator._listItems.List.ParentWeb, serverRelativeUrl, hTMLFileType, progId, uniqueId, noExecute);
		}
		return text;
	}
}
