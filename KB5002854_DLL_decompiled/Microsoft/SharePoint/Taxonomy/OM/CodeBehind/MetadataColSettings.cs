using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class MetadataColSettings : LayoutsPageBase
{
	protected Button okButton;

	protected InputFormCheckBox CheckBoxEnterpriseKeywords;

	protected CheckBox CheckBoxPromoteMetadata;

	protected InputFormSection KeywordsSection;

	protected InputFormSection MDPushSection;

	private MetadataListFieldSettings listFieldSettings;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	private SPList ContextList
	{
		get
		{
			SPList val = null;
			if (val == null)
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "List");
				val = SPContext.Current.Web.Lists[value];
			}
			if (val == null)
			{
				throw new ArgumentNullException("context list");
			}
			return val;
		}
	}

	protected MetadataColSettings()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		listFieldSettings = new MetadataListFieldSettings(ContextList);
		if ((int)ContextList.BaseType != 1 || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeprecateTagsAndNotesExport)))
		{
			((Control)(object)MDPushSection).Visible = false;
		}
		if (!((Page)this).IsPostBack)
		{
			((CheckBox)(object)CheckBoxEnterpriseKeywords).Checked = listFieldSettings.EnableKeywordsField;
			CheckBoxPromoteMetadata.Checked = listFieldSettings.EnableMetadataPromotion;
			if (((CheckBox)(object)CheckBoxEnterpriseKeywords).Checked)
			{
				((WebControl)(object)CheckBoxEnterpriseKeywords).Enabled = false;
			}
			else if (listFieldSettings.ListHasKeywordsField && !listFieldSettings.KeywordsFieldExistsInContentTypes(bAdd: false))
			{
				CheckBoxEnterpriseKeywords.LabelText = (string)((TemplateControl)this).GetGlobalResourceObject("taxonomy", "metadatacolsettings_kewords_cbdesc2");
				KeywordsSection.Description = (string)((TemplateControl)this).GetGlobalResourceObject("taxonomy", "metadatacolsettings_kewords_desc2");
			}
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("TSMTDataCorruption"));
		}
		listFieldSettings.EnableKeywordsField = ((CheckBox)(object)CheckBoxEnterpriseKeywords).Checked;
		listFieldSettings.EnableMetadataPromotion = CheckBoxPromoteMetadata.Checked;
		listFieldSettings.Update();
		SPUtility.Redirect("listedit.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, "List=" + SPHttpUtility.UrlKeyValueEncode(ContextList.ID.ToString()));
	}
}
