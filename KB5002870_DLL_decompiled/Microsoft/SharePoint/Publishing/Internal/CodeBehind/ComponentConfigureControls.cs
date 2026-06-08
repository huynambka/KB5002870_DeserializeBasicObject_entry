using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ComponentConfigureControls : ComponentPage
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnError(EventArgs e)
	{
		ConvertMarkupTreeToSnippetAndControls(new string[1] { "2" });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoadComplete(EventArgs e)
	{
		ConvertMarkupTreeToSnippetAndControls(new string[2] { "2", "1" });
		((LayoutsPageBase)this).OnLoadComplete(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		SetupComponentInMaster();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (((Control)(object)this).Page != null && ((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
	}

	private void SetupComponentInMaster()
	{
		string text = DesignUtilities.FetchReqiredParamFromQueryString(((Page)(object)this).Request, "ComponentName", "ComponentConfigureControls");
		string text2 = DesignUtilities.FetchReqiredParamFromQueryString(((Page)(object)this).Request, "Url", "ComponentConfigureControls");
		string fieldName = null;
		base.Component.SiteCollectionForPreview = SPContext.Current.Site;
		base.Component.PreviewPageContext = text2;
		if (string.Compare(text, "PageFields", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "SiteElement", StringComparison.OrdinalIgnoreCase) == 0)
		{
			fieldName = DesignUtilities.FetchReqiredParamFromQueryString(((Page)(object)this).Request, "FieldName", "ComponentConfigureControls");
		}
		ComponentMarkup.PopulateComponentSpecificValues(text, fieldName, text2, base.Component);
	}

	private void ConvertMarkupTreeToSnippetAndControls(string[] changeValues)
	{
		ComponentPropertyGridControl.HandlePostback((Page)(object)this, base.Component, changeValues);
		if (base.Component.SnippetTree != null)
		{
			base.Component.ConvertSnippetTreeToSnippet();
		}
		else if (base.Component.Snippet == null)
		{
			base.Component.ConvertMarkupTreeToSnippet();
		}
		if (!base.Component.ConvertMarkupTreeToControls((TemplateControl)(object)this))
		{
			if (changeValues.Length == 1)
			{
				ULS.SendTraceTag(1106906u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed converting markup to control using existing values.");
				return;
			}
			SetupComponentInMaster();
			ConvertMarkupTreeToSnippetAndControls(new string[1] { "2" });
			ComponentPropertyGridControl.SetOverrideValues(((Page)(object)this).Request, base.Component);
		}
	}
}
