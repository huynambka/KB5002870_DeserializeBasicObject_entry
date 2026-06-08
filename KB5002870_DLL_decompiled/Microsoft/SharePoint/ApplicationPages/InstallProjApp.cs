using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class InstallProjApp : WebAdminPageBase
{
	private static Guid ProjectAppId = new Guid("E2F2BB18-891D-4812-97DF-C265AFDBA297");

	protected Label lblErrorMessage;

	protected Button btnInstall;

	protected Button btnCancel;

	protected Panel pnlContent;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)(object)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)(object)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		InitPage();
	}

	private void InitPage()
	{
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) || !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			btnInstall.Visible = false;
			pnlContent.Visible = false;
			btnCancel.Visible = true;
			btnCancel.Text = SPResource.GetString("installapp_buttondismisstext", new object[0]);
			lblErrorMessage.Visible = true;
			lblErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("projectapp_nopermission", new object[0]));
			btnCancel.Focus();
			return;
		}
		btnCancel.Visible = true;
		btnCancel.Text = SPResource.GetString("installapp_buttoncanceltext", new object[0]);
		lblErrorMessage.Visible = false;
		if (SPContext.Current.Web.Features[ProjectAppId] != null)
		{
			pnlContent.Visible = false;
			lblErrorMessage.Visible = true;
			lblErrorMessage.Text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("ProjectAppUnInstallTitle", new object[0]), new object[2]
			{
				"<a href=\"javascript:\" onclick=\"window.frameElement.navigateParent('" + HttpUtility.JavaScriptStringEncode(((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(SPContext.Current.Web) + "/addanapp.aspx")).Replace("'", "'") + "');window.frameElement.cancelPopUp();\">",
				"</a>"
			});
			btnInstall.Visible = false;
			btnCancel.Focus();
		}
		else
		{
			btnInstall.Focus();
		}
	}

	protected void BtnInstallApp_Click(object sender, EventArgs e)
	{
		if (ActivateFeature())
		{
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				SPWeb web = SPContext.Current.Web;
				((Control)(object)this).Context.Response.Write("\r\n                        <script type='text/javascript'>\r\n                            window.frameElement.navigateParent('" + HttpUtility.JavaScriptStringEncode(SPUtility.ConcatUrls(web.Url, (string)web.RootFolder.Properties["vti_welcomepage"])) + "');\r\n                            window.frameElement.cancelPopUp();\r\n                        </script>");
				((Control)(object)this).Context.Response.Flush();
				((Control)(object)this).Context.Response.End();
			}
			else
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Source");
				SPUtility.Redirect(value, (SPRedirectFlags)16, ((Control)(object)this).Context);
			}
		}
		else
		{
			btnInstall.Visible = false;
			btnCancel.Visible = true;
			btnCancel.Text = SPResource.GetString("installapp_buttondismisstext", new object[0]);
			lblErrorMessage.Visible = true;
			lblErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("installapp_fail", new object[0]));
		}
	}

	private bool ActivateFeature()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		SPFeatureDefinitionScope val = SPFeatureDefinition.DetermineFeatureDefinitionScopeToActivateFeature(ProjectAppId, SPContext.Current.Site, SPContext.Current.Web);
		SPFeatureCollection features = SPContext.Current.Web.Features;
		SPFeature val2 = SPContext.Current.Site.Features[ProjectAppId];
		if (val2 == null || val2.FeatureDefinitionScope != val)
		{
			SPSite val3 = ((SPContext.Current != null) ? SPContext.Current.Site : null);
			SPFeatureDefinition definition = SPFeatureDefinition.GetDefinition(ProjectAppId, val, val3, (SPWeb)null);
			bool flag = true;
			List<SPRequiredFeature> list = new List<SPRequiredFeature>();
			List<SPFeatureDefinition> list2 = features.CheckFeatureDependencies(definition, false, false, false, false, false, ref list);
			if (list.Count > 0)
			{
				flag = false;
			}
			else
			{
				foreach (SPFeatureDefinition item in list2)
				{
					if (!item.Hidden || item.Scope != definition.Scope)
					{
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			features.Add(definition.Id, false, val);
		}
		return true;
	}
}
