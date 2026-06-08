using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class EditLink : ProfileAdminPage
{
	protected InputFormTextBox txtName;

	protected InputFormTextBox txtURL;

	protected InputFormTextBox txtDescription;

	protected InputFormTextBox txtImageURL;

	protected InputFormDropDownList dropDownTypeList;

	protected InputFormPeopleEditor ownerValue;

	protected InputFormAudienceEditor audienceValue;

	protected InputFormButtonAtBottom btnOk;

	protected InputFormButtonAtBottom btnCancel;

	protected InputFormRequiredFieldValidator Owner_RequiredFieldValidator;

	protected InputFormCustomValidator UrlValidator;

	protected InputFormCustomValidator ImageUrlValidator;

	protected StringValue PageHeader;

	protected StringValue PageTitle;

	protected StringValue PageDescription;

	private linksType linkType;

	private ProfileLinkList profileLinkList;

	private bool fEditMode;

	private int itemId;

	protected override void OnLoad(EventArgs e)
	{
		fEditMode = false;
		itemId = 0;
		int? num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "ID");
		if (num.HasValue)
		{
			itemId = num.Value;
			fEditMode = true;
		}
		num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "LinksType");
		if (num.HasValue)
		{
			linkType = (linksType)num.Value;
		}
		if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
		{
			((PeopleEditor)ownerValue).ForceClaims = true;
		}
		FillPageData();
	}

	private void FillPageData()
	{
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Expected O, but got Unknown
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		Guid currentPartitionId = ProfileAdminPage.CurrentPartitionId;
		switch (linkType)
		{
		case linksType.PersonalSites:
			profileLinkList = new PersonalSitesLinksList(currentApplicationProxy, currentPartitionId);
			dropDownTypeList.Visible = false;
			((Control)(object)ownerValue).Visible = false;
			Owner_RequiredFieldValidator.Enabled = false;
			PageDescription.LocId = (LocStringId)7873;
			if (fEditMode)
			{
				PageTitle.LocId = (LocStringId)7863;
				PageHeader.LocId = (LocStringId)7863;
			}
			else
			{
				PageTitle.LocId = (LocStringId)7862;
				PageHeader.LocId = (LocStringId)7862;
			}
			break;
		case linksType.Personalization:
			profileLinkList = new PersonalizationLinksList(currentApplicationProxy, currentPartitionId);
			dropDownTypeList.Visible = false;
			PageDescription.LocId = (LocStringId)7875;
			if (fEditMode)
			{
				PageTitle.LocId = (LocStringId)7861;
				PageHeader.LocId = (LocStringId)7861;
			}
			else
			{
				PageTitle.LocId = (LocStringId)7860;
				PageHeader.LocId = (LocStringId)7860;
			}
			break;
		case linksType.Published:
			profileLinkList = new PublishedLinksList(currentApplicationProxy, currentPartitionId);
			((Control)(object)ownerValue).Visible = false;
			Owner_RequiredFieldValidator.Enabled = false;
			FillTypesDropDown();
			PageDescription.LocId = (LocStringId)7874;
			if (fEditMode)
			{
				PageTitle.LocId = (LocStringId)7859;
				PageHeader.LocId = (LocStringId)7859;
			}
			else
			{
				PageTitle.LocId = (LocStringId)7858;
				PageHeader.LocId = (LocStringId)7858;
			}
			break;
		}
		if (!((Page)(object)this).IsPostBack && fEditMode)
		{
			DataTable listData = profileLinkList.GetListData();
			foreach (DataRow row in listData.Rows)
			{
				if ((long)row["ItemId"] == itemId)
				{
					txtName.Text = (string)row["Title"];
					txtURL.Text = (string)row["Url"];
					if (row["Description"] != DBNull.Value && txtDescription != null)
					{
						txtDescription.Text = (string)row["Description"];
					}
					if (row["ImageURL"] != DBNull.Value && txtImageURL != null)
					{
						txtImageURL.Text = (string)row["ImageURL"];
					}
					dropDownTypeList.SelectedValue = row["Int1"].ToString();
					audienceValue.Text = (string)row["TargetTo"];
					((EntityEditor)audienceValue).Validate();
					if (linkType == linksType.Personalization)
					{
						PickerEntity val = new PickerEntity();
						val.Key = (string)row["Owner"];
						((EntityEditor)ownerValue).Entities.Add(((EntityEditor)ownerValue).ValidateEntity(val));
					}
				}
			}
		}
		InitializeComponent();
	}

	private void FillTypesDropDown()
	{
		if (!((Page)(object)this).IsPostBack)
		{
			dropDownTypeList.DataSource = profileLinkList.GetTypeChoices();
			dropDownTypeList.DataValueField = "Key";
			dropDownTypeList.DataTextField = "Value";
			dropDownTypeList.DataBind();
		}
	}

	private void InitializeComponent()
	{
		btnOk.Click += BtnOk_Click;
		btnCancel.Click += ButtonCancel_Click;
	}

	protected virtual void ValidateUrl(object sender, ServerValidateEventArgs e)
	{
		string uriString = e.Value.Trim();
		try
		{
			new Uri(uriString);
		}
		catch (UriFormatException ex)
		{
			e.IsValid = false;
			UrlValidator.ErrorMessage = ex.Message;
		}
	}

	protected virtual void ValidateImageUrl(object sender, ServerValidateEventArgs e)
	{
		string uriString = e.Value.Trim();
		try
		{
			new Uri(uriString);
		}
		catch (UriFormatException ex)
		{
			e.IsValid = false;
			ImageUrlValidator.ErrorMessage = ex.Message;
		}
	}

	private void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page.IsValid)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
			}
			bool flag = !SPUtility.IsCompatibilityLevel15Up;
			string text = txtURL.Text;
			string text2 = txtName.Text;
			string description = (flag ? string.Empty : txtDescription.Text);
			string imageUrl = (flag ? string.Empty : txtImageURL.Text);
			string text3 = audienceValue.Text;
			string owner = "";
			long type = 0L;
			switch (linkType)
			{
			case linksType.Personalization:
				owner = ((PickerEntity)((EntityEditor)ownerValue).Entities[0]).Key;
				break;
			case linksType.Published:
				type = long.Parse(dropDownTypeList.SelectedValue);
				break;
			}
			if (fEditMode)
			{
				profileLinkList.UpdateListData(itemId, text, text2, description, imageUrl, owner, text3, type);
			}
			else
			{
				profileLinkList.AddListData(text, text2, description, imageUrl, owner, text3, type);
			}
			int num = (int)linkType;
			string text4 = SPHttpUtility.UrlKeyValueEncode("LinksType", num.ToString());
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
			text4 = text4 + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
			AdminUIGlobal.Redirect((Page)(object)this, "ManageLinks.aspx?" + text4);
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		int num = (int)linkType;
		string text = SPHttpUtility.UrlKeyValueEncode("LinksType", num.ToString());
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		text = text + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		AdminUIGlobal.Redirect((Page)(object)this, "ManageLinks.aspx?" + text);
	}
}
