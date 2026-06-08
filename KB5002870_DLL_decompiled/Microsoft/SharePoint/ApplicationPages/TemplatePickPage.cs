using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TemplatePickPage : WebAdminPageBase
{
	protected TemplatePicker tpckr;

	protected HyperLink lnkSolutionGallery;

	protected Button BtnSubmit;

	protected HtmlInputHidden HiddenFeatureDependencyErrorBehavior;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			((Control)(object)this).EnsureChildControls();
		}
		SPList catalog = SPContext.Current.Site.GetCatalog((SPListTemplateType)121);
		if (catalog == null)
		{
			lnkSolutionGallery.Visible = false;
		}
		else
		{
			lnkSolutionGallery.NavigateUrl = catalog.RootFolderUrl;
		}
		int compatibilityLevel = SPContext.Current.Site.CompatibilityLevel;
		tpckr.CompatibilityRange = new SPCompatibilityRange(compatibilityLevel, compatibilityLevel);
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		string selectedWebTemplate = tpckr.SelectedWebTemplate;
		if (string.IsNullOrEmpty(selectedWebTemplate) || selectedWebTemplate.Length > 127)
		{
			return;
		}
		SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior = TemplatePickerUtil.GetFeatureDependencyErrorBehavior((LayoutsPageBase)(object)this, HiddenFeatureDependencyErrorBehavior);
		TemplatePickerUtil.ApplyWebTemplateAndRedirect(((UnsecuredLayoutsPageBase)this).Web, selectedWebTemplate, null, bOnTopNav: false, bOnQuickLaunch: false, (Page)(object)this, bDeleteOnError: false, featureDependencyErrorBehavior, out var featureDependencyErrors);
		if ((int)featureDependencyErrorBehavior == 2 && featureDependencyErrors != null)
		{
			if (SPLongOperation.CurrentLongOperation != null)
			{
				ULS.SendTraceTag(3008535u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "There must be no current long operation. Page='templatepick.aspx', Web='{0}', Behavior={1}", new object[2]
				{
					((UnsecuredLayoutsPageBase)this).Web.Url,
					featureDependencyErrorBehavior
				});
			}
			else
			{
				TemplatePickerUtil.ShowFeatureDependencyErrors((Page)(object)this, HiddenFeatureDependencyErrorBehavior, BtnSubmit, featureDependencyErrors);
			}
		}
	}
}
