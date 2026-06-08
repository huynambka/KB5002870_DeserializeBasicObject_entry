using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentTypeCreatePage : WebAdminPageBase
{
	protected Button btnOK;

	protected TextBox tbxName;

	protected TextBox tbxDesc;

	protected GroupedDropDownList Selector;

	protected InputFormSection GroupSection;

	protected Control NewGroupFieldMissingWarning;

	protected RadioButton RadExistingGroup;

	protected RadioButton RadNewGroup;

	protected HtmlSelect SelectExistingGroupName;

	protected TextBox TxtNewGroupName;

	public override string PageToRedirectOnCancel => ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/mngctype.aspx");

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)256;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		NewGroupFieldMissingWarning.Visible = false;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			btnOK.Enabled = !base.IsReadOnly;
			SPContentTypeCollection availableContentTypes = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes;
			foreach (SPContentType item in (SPBaseCollection)availableContentTypes)
			{
				SPContentType val = item;
				if (!ContentTypePageUtil.IsInHiddenGroup(val))
				{
					Selector.AddItem(((object)val.Id/*cast due to .constrained prefix*/).ToString(), val.Name, val.Description, val.Group);
				}
			}
			string defaultGroup = SPResource.GetString(((UnsecuredLayoutsPageBase)this).Web.UICulture, "CustomContentTypesGroup", new object[0]);
			ContentTypePageUtil.FetchContentTypeGroups((ICollection)availableContentTypes, SelectExistingGroupName, defaultGroup, null);
		}
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string text = ((!RadExistingGroup.Checked) ? TxtNewGroupName.Text : SelectExistingGroupName.Value);
		if (text != null)
		{
			text = text.Trim();
		}
		if (text == null || text.Length <= 0)
		{
			NewGroupFieldMissingWarning.Visible = true;
			return;
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		string text2 = tbxName.Text.Trim();
		string text3 = tbxDesc.Text;
		SPContentType val = null;
		if (text2.Length == 0)
		{
			throw new SPException(SPResource.GetString("ContentTypeNameEmpty", new object[0]));
		}
		string value = Selector.Value;
		SPContentTypeId val2 = default(SPContentTypeId);
		((SPContentTypeId)(ref val2))._002Ector(value);
		val = ((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes[val2];
		SPContentType val3 = new SPContentType(val, ((UnsecuredLayoutsPageBase)this).Web.ContentTypes, text2);
		val3.Description = text3;
		val3.Group = text;
		((UnsecuredLayoutsPageBase)this).Web.ContentTypes.Add(val3);
		string text4 = "ManageContentType.aspx?" + SPHttpUtility.UrlKeyValueEncode("ctype", ((object)val3.Id/*cast due to .constrained prefix*/).ToString()) + "&" + SPHttpUtility.UrlKeyValueEncode("Source", ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/mngctype.aspx"));
		SPUtility.Redirect(text4, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void ValidateContentTypeName(object source, ServerValidateEventArgs args)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		string text = tbxName.Text.Trim();
		foreach (SPContentType item in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes)
		{
			SPContentType val = item;
			if (text == val.Name)
			{
				args.IsValid = false;
				return;
			}
		}
		args.IsValid = true;
	}
}
