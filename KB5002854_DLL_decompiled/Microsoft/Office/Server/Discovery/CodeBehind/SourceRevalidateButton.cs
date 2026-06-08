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
public class SourceRevalidateButton : FormComponent
{
	private Button revalidateButton;

	private Source source;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (SPContext.Current.FormContext != null && (int)SPContext.Current.FormContext.FormMode == 1 && SPContext.Current.ListItem != null)
		{
			source = new Source(SPContext.Current.ListItem);
			try
			{
				if (source.RevalidateSource(update: false, out var isEqual) && !isEqual)
				{
					revalidateButton = new Button();
					revalidateButton.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRevalidateSource;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					revalidateButton.ToolTip = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRevalidateSourceToolTip;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					revalidateButton.Enabled = ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)4);
					revalidateButton.Click += revalidateButton_Click;
					((Control)(object)this).Controls.Add(revalidateButton);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2375692u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Unable to revalidate source.  Exception: {0}{2}StackTrace: {1}", ex.Message, ex.StackTrace, Environment.NewLine);
			}
		}
		((TemplateBasedControl)this).OnLoad(e);
	}

	private void revalidateButton_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (source.RevalidateSource(update: true, out var isEqual) && !isEqual)
		{
			source.Update();
		}
		((Control)(object)this).Controls.Remove(revalidateButton);
	}
}
