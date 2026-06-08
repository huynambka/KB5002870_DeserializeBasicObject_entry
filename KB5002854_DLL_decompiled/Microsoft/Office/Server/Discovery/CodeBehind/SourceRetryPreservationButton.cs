using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SourceRetryPreservationButton : FormComponent
{
	private Button button;

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		if ((int)SPContext.Current.FormContext.FormMode == 1 && SPContext.Current.ListItem != null)
		{
			Source source = new Source(SPContext.Current.ListItem);
			button = new Button();
			button.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRetryPreservation;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			button.Enabled = (int)source.PreservationStatusTyped == 7 && ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)4);
			button.Click += button_Click;
			((Control)(object)this).Controls.Add(button);
		}
		((TemplateBasedControl)this).OnLoad(e);
	}

	private void button_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4);
		if (SPContext.Current.ListItem != null)
		{
			ULS.SendTraceTag(7647638u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Retrying Failed Sources: Button Clicked");
			Source source = new Source(SPContext.Current.ListItem);
			source.RetryFailedRequests();
		}
		else
		{
			ULS.SendTraceTag(7647639u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "Not Retrying Failed Sources as List Item is NULL");
		}
	}
}
