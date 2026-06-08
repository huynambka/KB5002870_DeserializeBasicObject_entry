using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D59 RID: 11609
	internal class ServerUrlFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C251 RID: 115281 RVA: 0x009965F4 File Offset: 0x009947F4
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			string serverRelativeUrl = base.GetServerRelativeUrl(fieldInfo, navigator);
			string htmlfileType = base.GetHTMLFileType(fieldInfo, navigator);
			string progId = base.GetProgId(fieldInfo, navigator);
			Guid uniqueId = base.GetUniqueId(fieldInfo, navigator);
			string text;
			if (!SPKillSwitch.IsActivated(ServerUrlFieldRenderWorker.useDecodedUrlKillSwitch, "9/30/2016", "use Decoded Url KillSwitch"))
			{
				if (!SPKillSwitch.IsActivated(ServerUrlFieldRenderWorker.onenoteDotComOuterFrameKillSwitch, "5/10/2017", "use Onenote.com outer frame KillSwitch") && htmlfileType == ServerUrlFieldRenderWorker.OneNoteNotebookFileType && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OneNoteDotComOuterFrame))
				{
					text = SPUtility.GetOneNoteDotComOuterFrame(navigator._listItems.List.ParentWeb, uniqueId, true);
				}
				else
				{
					text = SPUtility.MapToServerFileRedirect(navigator._listItems.List.ParentWeb, SPResourcePath.FromDecodedUrl(serverRelativeUrl), htmlfileType, new Guid?(uniqueId), true, -1);
				}
			}
			else
			{
				text = SPUtility.MapToServerFileRedirect(navigator._listItems.List.ParentWeb, serverRelativeUrl, htmlfileType, new Guid?(uniqueId), true, -1);
			}
			if (!SPKillSwitch.IsActivated(ServerUrlFieldRenderWorker.returnNoExecuteUrlKillSwitch, "4/24/2017", "return NoExecute Url killswitch") && string.IsNullOrEmpty(text))
			{
				bool noExecute = base.GetNoExecute(fieldInfo, navigator);
				text = SPUtility.GetServerFileRedirectForHtmlRender(navigator._listItems.List.ParentWeb, serverRelativeUrl, htmlfileType, progId, uniqueId, noExecute);
			}
			return text;
		}

		// Token: 0x04017784 RID: 96132
		private static readonly Guid useDecodedUrlKillSwitch = new Guid("D42B02C3-C95B-480D-BF08-2294CBEAE8A8");

		// Token: 0x04017785 RID: 96133
		private static readonly Guid returnNoExecuteUrlKillSwitch = new Guid("F3805F6D-4981-44BF-A3FA-0F245662A311");

		// Token: 0x04017786 RID: 96134
		private static readonly Guid onenoteDotComOuterFrameKillSwitch = new Guid("BDEECD0F-779D-43D4-8C9B-D1A9E6AAA595");

		// Token: 0x04017787 RID: 96135
		private static readonly string OneNoteNotebookFileType = "OneNote.Notebook";
	}
}
