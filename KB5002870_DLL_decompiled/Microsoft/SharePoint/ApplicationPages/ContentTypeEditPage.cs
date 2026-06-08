using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentTypeEditPage : ContentTypePageBase
{
	protected TextBox tbxName;

	protected TextBox tbxDesc;

	protected Label lblParent;

	protected InputFormSection GroupSection;

	protected Control NewGroupFieldMissingWarning;

	protected Button btnOK;

	protected RadioButton RadExistingGroup;

	protected RadioButton RadNewGroup;

	protected HtmlSelect SelectExistingGroupName;

	protected TextBox TxtNewGroupName;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		NewGroupFieldMissingWarning.Visible = false;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			btnOK.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
			TrackVersion();
			if (base.CurrentList != null)
			{
				((Control)(object)GroupSection).Visible = false;
			}
			else
			{
				ContentTypePageUtil.FetchContentTypeGroups((ICollection)((UnsecuredLayoutsPageBase)this).Web.AvailableContentTypes, SelectExistingGroupName, base.ContentType.Group, null);
			}
			if (base.ContentType.Parent != null)
			{
				lblParent.Text = SPHttpUtility.HtmlEncode(base.ContentType.Parent.Name);
			}
			tbxName.Text = base.ContentType.Name;
			tbxDesc.Text = base.ContentType.Description;
		}
	}

	protected void OnSubmit(object o, EventArgs e)
	{
		UpdateContentType();
	}

	private void RedirectToPreviousPage()
	{
		SPUtility.Redirect("ManageContentType.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, base.UrlFragment);
	}

	private void UpdateContentType()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).Page.Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (!base.HasSameVersion)
		{
			ContentTypePageUtil.RedirectOnSaveConflict();
		}
		bool flag = false;
		if (base.CurrentList == null)
		{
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
			if (text != base.ContentType.Group)
			{
				base.ContentType.Group = text;
				flag = true;
			}
		}
		string text2 = tbxName.Text.Trim();
		if (text2.Length > 0 && text2 != base.ContentType.Name)
		{
			base.ContentType.Name = text2;
			flag = true;
		}
		string text3 = tbxDesc.Text;
		if (text3 != base.ContentType.Description)
		{
			base.ContentType.Description = text3;
			flag = true;
		}
		if (flag)
		{
			base.ContentType.Update();
		}
		RedirectToPreviousPage();
	}

	protected void ValidateContentTypeName(object source, ServerValidateEventArgs args)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		if (base.CurrentList != null)
		{
			args.IsValid = true;
			return;
		}
		string text = tbxName.Text.Trim();
		if (text == base.ContentType.Name)
		{
			args.IsValid = true;
			return;
		}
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
