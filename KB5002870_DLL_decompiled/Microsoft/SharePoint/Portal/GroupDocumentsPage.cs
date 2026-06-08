using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

public class GroupDocumentsPage : UnsecuredLayoutsPageBase
{
	protected override void OnLoad(EventArgs e)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitorBase.WriteStartTag(6436562u, "GroupDocumentsPage - Start", null, default(Guid), (SPLogType)0);
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		string text = SPRequestParameterUtility.TryGetValue<string>(((Control)(object)this).Page.Request, "GroupId");
		if (text != null)
		{
			string absoluteGroupStatusDocumentsUrl = GroupsUtility.GetAbsoluteGroupStatusDocumentsUrl(text);
			SPReliabilityMonitorBase.WriteSuccessTag(8762325u, "GroupDocumentsPage - Success, redirecting to groupstatus page", null, default(Guid), (SPLogType)0);
			SPUtility.Redirect(absoluteGroupStatusDocumentsUrl, (SPRedirectFlags)1, ((Control)(object)this).Context);
			return;
		}
		ULS.SendTraceTag(8762326u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupDocuments in OneDrive - missing group id in query string.");
		SPReliabilityMonitorBase.WriteFailureTag(8762327u, "GroupDocuments in OneDrive - missing group id in query string.", null, default(Guid), (SPLogType)0);
		throw new SPException(SPUtility.GetLocalizedString("$Resources:spscore,UnifiedGroups_ErrorNotGroup;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID)));
	}
}
