using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EnhancedHtmlEditing : SPFeatureReceiver
{
	private const string EnhancedHtmlEditingScript = "<script type='text/javascript' language='JavaScript' src='/_layouts/HtmlEditor.js'></script>";

	public override void FeatureActivated(SPFeatureReceiverProperties receiverProperties)
	{
		ULS.SendTraceTag(913322091u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "EnhancedHtmlEditing FeatureActivated: start");
		SPWebService contentService = SPWebService.ContentService;
		contentService.AlternateContentEditorScript = "<script type='text/javascript' language='JavaScript' src='/_layouts/HtmlEditor.js'></script>";
		ULS.SendTraceTag(913322092u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnhancedHtmlEditing FeatureActivated: start update");
		((SPPersistedObject)SPWebService.ContentService).Update();
		ULS.SendTraceTag(913322093u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "EnhancedHtmlEditing FeatureActivated: end");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(913322094u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EnhancedHtmlEditing FeatureDeactivated: start");
		SPWebService contentService = SPWebService.ContentService;
		if (contentService.AlternateContentEditorScript == "<script type='text/javascript' language='JavaScript' src='/_layouts/HtmlEditor.js'></script>")
		{
			contentService.AlternateContentEditorScript = "";
		}
		ULS.SendTraceTag(913322095u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "EnhancedHtmlEditing FeatureDeactivated: start update");
		((SPPersistedObject)SPWebService.ContentService).Update();
		ULS.SendTraceTag(913322096u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "EnhancedHtmlEditing FeatureDeactivated: end");
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}
}
