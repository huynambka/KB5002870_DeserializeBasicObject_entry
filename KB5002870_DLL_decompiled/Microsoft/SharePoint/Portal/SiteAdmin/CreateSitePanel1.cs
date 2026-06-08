using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CreateSitePanel1 : UserControl, IFormDelegateControlSource
{
	private const string siteDirectoryUrlKey = "sitedirectory";

	private const string multiChoice = "MultiChoice";

	private const string choice = "Choice";

	private const string lookup = "Lookup";

	private const string strTextBox = "TextBox";

	private const string cvc_DropdownId = "CaptureViewControls_DropDown_";

	private const string cvc_ReqFieldId = "CaptureViewControlReqField_";

	private const string cvc_CheckBoxId = "CaptureViewControls_CheckBox_";

	private const string cvc_CheckBoxReqFieldId = "CaptureViewControlCheckBoxReqField";

	private const string cvc_DropdownLookupId = "CaptureViewControls_DropDown_Lookup";

	private const string cvc_CheckBoxBoolId = "CaptureViewControls_CheckBox_Boolean";

	private const string cvc_TextBoxId = "CaptureViewControls_TextBox_";

	private const string attr_Title = "Title";

	private const string attr_Description = "Description";

	private const string attr_Url = "URL";

	protected InputFormSection SiteCategoryInputFormSection;

	protected InputFormCheckBox SiteDirEnforceNewListing;

	protected InputFormRequiredFieldValidator CaptureViewControlReqField;

	protected InputFormCheckBoxListValidator CaptureViewControlCheckBoxReqField;

	protected InputFormCustomValidator cv;

	protected PlaceHolder CaptureViewControls;

	private bool bShouldRender;

	private string m_strSiteDirPath = "";

	private SPWeb currentWeb;

	private SPWeb rootWeb;

	private SPList list;

	private SPView view;

	private SPViewFieldCollection viewFields;

	private StringCollection fieldNames;

	private SPFieldCollection fields;

	private bool bEnforceListing;

	private StringCollection controlsID = new StringCollection();

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		currentWeb = SPControl.GetContextWeb(Context);
		if (currentWeb == null)
		{
			return;
		}
		if (!currentWeb.IsRootWeb)
		{
			rootWeb = currentWeb.Site.RootWeb;
		}
		else
		{
			rootWeb = currentWeb;
		}
		if (rootWeb != null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "sitedirectory");
			if (!string.IsNullOrEmpty(value))
			{
				m_strSiteDirPath = SPHttpUtility.UrlKeyValueDecode(value);
			}
			else
			{
				m_strSiteDirPath = SiteDirectoryUtil.GetLocalSiteDirectoryLocation(rootWeb);
			}
			if (!string.IsNullOrEmpty(m_strSiteDirPath))
			{
				bShouldRender = true;
				((Control)(object)SiteCategoryInputFormSection).Visible = true;
			}
		}
	}

	protected override void CreateChildControls()
	{
		//IL_1067: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected I4, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Expected O, but got Unknown
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Expected O, but got Unknown
		//IL_0b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b53: Expected O, but got Unknown
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Invalid comparison between Unknown and I4
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Expected O, but got Unknown
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Expected O, but got Unknown
		//IL_0f6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f79: Expected O, but got Unknown
		//IL_0d8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Expected O, but got Unknown
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Expected O, but got Unknown
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Expected O, but got Unknown
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a3: Expected O, but got Unknown
		base.CreateChildControls();
		try
		{
			if (!bShouldRender || string.IsNullOrEmpty(m_strSiteDirPath))
			{
				return;
			}
			if (rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()))
			{
				bEnforceListing = Convert.ToBoolean(rootWeb.AllProperties[LocalSiteDirectoryConstants.EnforceNewListingForSites.ToString()], CultureInfo.InvariantCulture);
				if (!bEnforceListing)
				{
					((Control)(object)SiteDirEnforceNewListing).Visible = true;
				}
				else
				{
					((Control)(object)SiteDirEnforceNewListing).Visible = false;
				}
			}
			string text = "";
			bool flag = false;
			if (rootWeb.AllProperties.ContainsKey(LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()))
			{
				text = rootWeb.AllProperties[LocalSiteDirectoryConstants.SiteDirectoryEntryRequirements.ToString()] as string;
			}
			SPSite contextSite = SPControl.GetContextSite(Context);
			SPWeb val = contextSite.OpenWeb(m_strSiteDirPath);
			if (val == null)
			{
				return;
			}
			list = SiteDirectoryUtil.GetSiteDirectoryList(val);
			if (list == null)
			{
				ULS.SendTraceTag(959934833u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "CreateSitePanel: Site directory list was not found in the web: " + val.Url);
				return;
			}
			view = list.Views[SiteDirectoryUtil.GetCaptureViewDisplayName(val.Language)];
			viewFields = view.ViewFields;
			fieldNames = viewFields.ToStringCollection();
			fields = list.Fields;
			Table table = new Table();
			table.Attributes.Add("width", "100%");
			CaptureViewControls.Controls.Add(table);
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7221));
			bool flag2 = false;
			if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString()))
			{
				TableRow tableRow = new TableRow();
				tableRow.Attributes.Add("Colspan", "2");
				TableCell tableCell = new TableCell();
				tableCell.Attributes.Add("class", "ms-authoringcontrols");
				tableCell.Attributes.Add("width", "100%");
				tableCell.Controls.Add(label);
				tableRow.Controls.Add(tableCell);
				table.Controls.Add(tableRow);
			}
			if (text.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString()))
			{
				flag2 = true;
			}
			StringEnumerator enumerator = fieldNames.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					SPField fieldByInternalName = fields.GetFieldByInternalName(current);
					SPFieldType type = fieldByInternalName.Type;
					Label label2;
					TableRow tableRow;
					TableCell tableCell;
					switch (type - 6)
					{
					case 0:
					{
						DropDownList dropDownList = new DropDownList();
						dropDownList.ID = HttpEncodingUtility.HtmlAttributeEncode("CaptureViewControls_DropDown_" + current);
						label2 = new Label();
						SPFieldChoice val3 = (SPFieldChoice)fieldByInternalName;
						StringCollection choices = ((SPFieldMultiChoice)val3).Choices;
						label2.Text = SPHttpUtility.HtmlEncode(((SPField)val3).Title) + ":";
						StringEnumerator enumerator2 = choices.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								string current2 = enumerator2.Current;
								ListItem item = new ListItem(current2, current2);
								dropDownList.Items.Add(item);
							}
						}
						finally
						{
							if (enumerator2 is IDisposable disposable)
							{
								disposable.Dispose();
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString()))
							{
								CaptureViewControlReqField = null;
								controlsID.Add(dropDownList.ID + "|Choice");
							}
							else if (text.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString()))
							{
								dropDownList.Items[0].Selected = true;
								CaptureViewControlReqField = new InputFormRequiredFieldValidator();
								((Control)(object)CaptureViewControlReqField).ID = "CaptureViewControlReqField_" + dropDownList.ID;
								((BaseValidator)(object)CaptureViewControlReqField).ErrorMessage = StringResourceManager.GetString((LocStringId)6580);
								((BaseValidator)(object)CaptureViewControlReqField).ControlToValidate = dropDownList.ID;
							}
						}
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						if (flag2)
						{
							Label label4 = new Label();
							label4.Text = SPHttpUtility.HtmlEncode("* ");
							label4.Attributes.Add("style", "color:red;");
							tableCell.Controls.Add(label4);
						}
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add(label2);
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						tableCell.Controls.Add(dropDownList);
						if (CaptureViewControlReqField != null)
						{
							tableCell.Controls.Add((Control)(object)CaptureViewControlReqField);
						}
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						label2.AssociatedControlID = dropDownList.ID;
						continue;
					}
					case 1:
					{
						DropDownList dropDownList2 = new DropDownList();
						dropDownList2.ID = HttpEncodingUtility.HtmlAttributeEncode("CaptureViewControls_DropDown_Lookup" + current);
						label2 = new Label();
						label2.Text = SPHttpUtility.HtmlEncode(fieldByInternalName.Title) + ":";
						SPFieldLookup spFieldLookup = (SPFieldLookup)fieldByInternalName;
						string[] szChoices = null;
						string[] szItemIds = null;
						GetLookupFields(out szChoices, out szItemIds, spFieldLookup);
						if (!fieldByInternalName.Required)
						{
							dropDownList2.Items.Add(new ListItem(string.Empty, string.Empty));
						}
						for (int i = 0; i < szChoices.Length; i = checked(i + 1))
						{
							string text2 = szChoices[i];
							string value = szItemIds[i];
							ListItem item2 = new ListItem(text2, value);
							dropDownList2.Items.Add(item2);
						}
						if (!string.IsNullOrEmpty(text))
						{
							if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString()))
							{
								if (!flag && !fieldByInternalName.Required)
								{
									dropDownList2.Items.RemoveAt(0);
								}
								CaptureViewControlReqField = null;
								controlsID.Add(dropDownList2.ID + "|Lookup");
							}
							else if (text.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString()))
							{
								if (!fieldByInternalName.Required)
								{
									dropDownList2.Items.RemoveAt(0);
								}
								dropDownList2.Items[0].Selected = true;
								CaptureViewControlReqField = new InputFormRequiredFieldValidator();
								((Control)(object)CaptureViewControlReqField).ID = "CaptureViewControlReqField_" + dropDownList2.ID;
								((BaseValidator)(object)CaptureViewControlReqField).ErrorMessage = StringResourceManager.GetString((LocStringId)6580);
								((BaseValidator)(object)CaptureViewControlReqField).ControlToValidate = dropDownList2.ID;
							}
						}
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						if (flag2)
						{
							Label label5 = new Label();
							label5.Text = SPHttpUtility.HtmlEncode("* ");
							label5.Attributes.Add("style", "color:red;");
							tableCell.Controls.Add(label5);
						}
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add(label2);
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add(dropDownList2);
						if (CaptureViewControlReqField != null)
						{
							tableCell.Controls.Add((Control)(object)CaptureViewControlReqField);
						}
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						label2.AssociatedControlID = dropDownList2.ID;
						continue;
					}
					case 2:
					{
						InputFormCheckBox val2 = new InputFormCheckBox();
						((WebControl)(object)val2).Attributes.Add("class", "ms-authoringcontrols");
						((Control)(object)val2).ID = HttpEncodingUtility.HtmlAttributeEncode("CaptureViewControls_CheckBox_Boolean" + current);
						label2 = new Label();
						label2.Text = SPHttpUtility.HtmlEncode(fieldByInternalName.Title) + ":";
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						if (flag2)
						{
							Label label3 = new Label();
							label3.Text = SPHttpUtility.HtmlEncode("* ");
							label3.Attributes.Add("style", "color:red;");
							tableCell.Controls.Add(label3);
						}
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add(label2);
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add((Control)(object)val2);
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						label2.AssociatedControlID = ((Control)(object)val2).ID;
						continue;
					}
					}
					if ((int)type == 15)
					{
						InputFormCheckBoxList val4 = new InputFormCheckBoxList();
						((WebControl)(object)val4).Attributes.Add("class", "ms-authoringcontrols");
						((Control)(object)val4).ID = HttpEncodingUtility.HtmlAttributeEncode("CaptureViewControls_CheckBox_" + current);
						label2 = new Label();
						SPFieldMultiChoice val5 = (SPFieldMultiChoice)fieldByInternalName;
						StringCollection choices2 = val5.Choices;
						ViewState["CaptureViewControls_CheckBox_" + current] = choices2;
						label2.Text = SPHttpUtility.HtmlEncode(((SPField)val5).Title) + ":";
						StringEnumerator enumerator3 = choices2.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								string current3 = enumerator3.Current;
								ListItem item3 = new ListItem(SPHttpUtility.HtmlEncode(current3), current3);
								((ListControl)(object)val4).Items.Add(item3);
							}
						}
						finally
						{
							if (enumerator3 is IDisposable disposable2)
							{
								disposable2.Dispose();
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString()))
							{
								CaptureViewControlCheckBoxReqField = null;
								controlsID.Add(((Control)(object)val4).ID + "|MultiChoice");
							}
							else if (text.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString()))
							{
								((ListControl)(object)val4).Items[0].Selected = true;
								CaptureViewControlCheckBoxReqField = new InputFormCheckBoxListValidator();
								((Control)(object)CaptureViewControlCheckBoxReqField).ID = "CaptureViewControlCheckBoxReqField" + ((Control)(object)val4).ID;
								((BaseValidator)(object)CaptureViewControlCheckBoxReqField).ErrorMessage = StringResourceManager.GetString((LocStringId)6580);
								((BaseValidator)(object)CaptureViewControlCheckBoxReqField).ControlToValidate = ((Control)(object)val4).ID;
								((BaseValidator)(object)CaptureViewControlCheckBoxReqField).EnableClientScript = true;
							}
						}
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						if (flag2)
						{
							Label label6 = new Label();
							label6.Text = SPHttpUtility.HtmlEncode("* ");
							label6.Attributes.Add("style", "color:red;");
							tableCell.Controls.Add(label6);
						}
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add(label2);
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						tableRow = new TableRow();
						tableRow.Attributes.Add("Colspan", "2");
						tableCell = new TableCell();
						tableCell.Attributes.Add("class", "ms-authoringcontrols");
						tableCell.Attributes.Add("width", "100%");
						tableCell.Controls.Add((Control)(object)val4);
						if (CaptureViewControlCheckBoxReqField != null)
						{
							tableCell.Controls.Add((Control)(object)CaptureViewControlCheckBoxReqField);
						}
						tableRow.Controls.Add(tableCell);
						table.Controls.Add(tableRow);
						continue;
					}
					label2 = new Label();
					label2.Text = SPHttpUtility.HtmlEncode(fieldByInternalName.Title) + ":";
					TextBox textBox = new TextBox();
					textBox.ID = HttpEncodingUtility.HtmlAttributeEncode("CaptureViewControls_TextBox_" + current);
					if (!string.IsNullOrEmpty(text))
					{
						if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString()))
						{
							if (!flag)
							{
								flag = true;
							}
							CaptureViewControlReqField = null;
							controlsID.Add(textBox.ID + "|TextBox");
						}
						else if (text.Equals(SiteDirectoryEntryRequirements.AllSiteDirectoryCatMandatory.ToString()))
						{
							CaptureViewControlReqField = new InputFormRequiredFieldValidator();
							((Control)(object)CaptureViewControlReqField).ID = "CaptureViewControlReqField_" + textBox.ID;
							((BaseValidator)(object)CaptureViewControlReqField).ErrorMessage = StringResourceManager.GetString((LocStringId)6580);
							((BaseValidator)(object)CaptureViewControlReqField).ControlToValidate = textBox.ID;
						}
					}
					tableRow = new TableRow();
					tableRow.Attributes.Add("Colspan", "2");
					tableCell = new TableCell();
					if (flag2)
					{
						Label label7 = new Label();
						label7.Text = SPHttpUtility.HtmlEncode("* ");
						label7.Attributes.Add("style", "color:red;");
						tableCell.Controls.Add(label7);
					}
					tableCell.Attributes.Add("class", "ms-authoringcontrols");
					tableCell.Attributes.Add("width", "100%");
					tableCell.Controls.Add(label2);
					tableRow.Controls.Add(tableCell);
					table.Controls.Add(tableRow);
					tableRow = new TableRow();
					tableRow.Attributes.Add("Colspan", "2");
					tableCell = new TableCell();
					tableCell.Attributes.Add("class", "ms-authoringcontrols");
					tableCell.Attributes.Add("width", "100%");
					tableCell.Controls.Add(textBox);
					if (CaptureViewControlReqField != null)
					{
						tableCell.Controls.Add((Control)(object)CaptureViewControlReqField);
					}
					tableRow.Controls.Add(tableCell);
					table.Controls.Add(tableRow);
					label2.AssociatedControlID = textBox.ID;
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable3)
				{
					disposable3.Dispose();
				}
			}
			if (text.Equals(SiteDirectoryEntryRequirements.OneSiteDirectoryCatMandatory.ToString()))
			{
				cv = new InputFormCustomValidator();
				((BaseValidator)(object)cv).ErrorMessage = StringResourceManager.GetString((LocStringId)7220);
				((BaseValidator)(object)cv).ValidationGroup = "CaptureViewControlsValidator";
				((Control)(object)cv).ID = "CaptureViewControls_CustomValidator";
				((CustomValidator)(object)cv).ServerValidate += cv_ServerValidate;
				TableRow tableRow = new TableRow();
				tableRow.Attributes.Add("Colspan", "2");
				TableCell tableCell = new TableCell();
				tableCell.Attributes.Add("class", "ms-authoringcontrols");
				tableCell.Attributes.Add("width", "100%");
				tableCell.Controls.Add((Control)(object)cv);
				tableRow.Controls.Add(tableCell);
				table.Controls.Add(tableRow);
			}
			if (Page.IsPostBack)
			{
				Page.Validate("CaptureViewControlsValidator");
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((Control)(object)SiteCategoryInputFormSection).Visible = false;
			ULS.SendTraceTag(926508597u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "CreateSitePanel1: An exception occured creating child controls. Setting CreateSitePanel1 to not render. Exception: " + ((Exception)(object)ex2).StackTrace);
		}
		catch (ArgumentException ex3)
		{
			((Control)(object)SiteCategoryInputFormSection).Visible = false;
			ULS.SendTraceTag(926508598u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "CreateSitePanel1: An exception occured creating child controls. Setting CreateSitePanel1 to not render. Exception: " + ex3.StackTrace);
		}
		catch (Exception ex4)
		{
			((Control)(object)SiteCategoryInputFormSection).Visible = false;
			ULS.SendTraceTag(926508599u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.Medium, "CreateSitePanel1: An exception occured creating child controls. Setting CreateSitePanel1 to not render. Exception: " + ex4.StackTrace);
		}
	}

	private void cv_ServerValidate(object source, ServerValidateEventArgs args)
	{
		bool isValid = false;
		for (int i = 0; i < controlsID.Count; i = checked(i + 1))
		{
			string value = controlsID[i].Split('|')[0];
			switch (controlsID[i].Split('|')[1])
			{
			case "Choice":
			case "Lookup":
			case "TextBox":
				foreach (string key in Page.Request.Form.Keys)
				{
					if (key.Contains(value) && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(Page.Request, key, (SPRequestParameterSource)1)))
					{
						isValid = true;
						break;
					}
				}
				break;
			case "MultiChoice":
				foreach (string key2 in Page.Request.Form.Keys)
				{
					if (key2.Contains(value) && SPRequestParameterUtility.GetValue<string>(Page.Request, key2, (SPRequestParameterSource)1).Equals("on", StringComparison.OrdinalIgnoreCase))
					{
						isValid = true;
						break;
					}
				}
				break;
			}
		}
		args.IsValid = isValid;
	}

	private void AddItemToList(SPWeb web)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected I4, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected O, but got Unknown
		if (web == null || list == null || view == null || viewFields == null || fieldNames == null || fields == null || (!bEnforceListing && !((CheckBox)(object)SiteDirEnforceNewListing).Checked))
		{
			return;
		}
		SPListItem val = list.AddItem();
		((SPItem)val)["Title"] = web.Title;
		((SPItem)val)["Description"] = web.Description;
		string url = web.Url;
		((SPItem)val)["URL"] = url;
		StringEnumerator enumerator = fieldNames.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				SPField fieldByInternalName = fields.GetFieldByInternalName(current);
				string text = "";
				SPFieldType type = fieldByInternalName.Type;
				switch (type - 6)
				{
				case 0:
					text = "CaptureViewControls_DropDown_" + current;
					if (FindControlOnPage(text) is DropDownList dropDownList2)
					{
						((SPItem)val)[current] = dropDownList2.SelectedValue;
					}
					continue;
				case 1:
					text = "CaptureViewControls_DropDown_Lookup" + current;
					if (FindControlOnPage(text) is DropDownList dropDownList)
					{
						((SPItem)val)[current] = dropDownList.SelectedValue;
					}
					continue;
				case 2:
				{
					text = "CaptureViewControls_CheckBox_Boolean" + current;
					Control control = FindControlOnPage(text);
					InputFormCheckBox val2 = (InputFormCheckBox)(object)((control is InputFormCheckBox) ? control : null);
					if (val2 != null)
					{
						if (((CheckBox)(object)val2).Checked)
						{
							((SPItem)val)[current] = "true";
						}
						else
						{
							((SPItem)val)[current] = "false";
						}
					}
					continue;
				}
				}
				if ((int)type == 15)
				{
					text = "CaptureViewControls_CheckBox_" + current;
					string empty = string.Empty;
					SPFieldMultiChoiceValue val3 = new SPFieldMultiChoiceValue();
					Control control2 = FindControlOnPage(text);
					InputFormCheckBoxList val4 = (InputFormCheckBoxList)(object)((control2 is InputFormCheckBoxList) ? control2 : null);
					if (val4 == null)
					{
						continue;
					}
					int count = ((ListControl)(object)val4).Items.Count;
					for (int i = 0; i < count; i = checked(i + 1))
					{
						if (((ListControl)(object)val4).Items[i].Selected)
						{
							empty = ((ListControl)(object)val4).Items[i].Value;
							if (!string.IsNullOrEmpty(empty))
							{
								val3.Add(empty);
							}
						}
					}
					if (val3.Count > 0)
					{
						((SPItem)val)[current] = val3;
					}
				}
				else
				{
					text = "CaptureViewControls_TextBox_" + current;
					if (FindControlOnPage(text) is TextBox textBox)
					{
						((SPItem)val)[current] = textBox.Text;
					}
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		((SPItem)val).Update();
	}

	private void GetLookupFields(out string[] szChoices, out string[] szItemIds, SPFieldLookup spFieldLookup)
	{
		string lookupList = spFieldLookup.LookupList;
		string lookupField = spFieldLookup.LookupField;
		Guid guid = Guid.Empty;
		try
		{
			guid = new Guid(lookupList);
		}
		catch
		{
			szChoices = new string[0];
		}
		SPWeb val = SPContext.Current.Web;
		if (spFieldLookup.LookupWebId != val.ID)
		{
			try
			{
				val = SPContext.Current.Web.Site.OpenWeb(spFieldLookup.LookupWebId);
			}
			catch (Exception)
			{
				val = SPContext.Current.Web;
			}
		}
		SPList val2 = val.Lists[guid];
		SPListItemCollection items = val2.Items;
		int count = ((SPBaseCollection)items).Count;
		szChoices = new string[count];
		szItemIds = new string[count];
		for (int i = 0; i < count; i = checked(i + 1))
		{
			SPListItem val3 = items[i];
			object obj2 = ((SPItem)val3)[lookupField];
			szChoices[i] = ((obj2 != null) ? obj2.ToString() : "");
			szItemIds[i] = ((SPItem)val3).ID.ToString(CultureInfo.InvariantCulture);
		}
	}

	private Control FindControlOnPage(string controlId)
	{
		return FindControl("SiteCategoryInputFormSection")?.FindControl("CaptureViewControls")?.FindControl(controlId);
	}

	public void OnFormInit(object objOfInterest)
	{
	}

	public void OnFormSave(object objOfInterest)
	{
		try
		{
			SPWeb web = (SPWeb)((objOfInterest is SPWeb) ? objOfInterest : null);
			AddItemToList(web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959852666u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "CreateSitePanel1: An exception occured in OnFormSave(). Exception: " + ex.ToString());
		}
	}
}
