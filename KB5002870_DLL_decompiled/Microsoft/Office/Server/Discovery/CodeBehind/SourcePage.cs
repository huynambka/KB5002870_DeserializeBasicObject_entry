using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class SourcePage : LayoutsPageBase
{
	private const string SourcePickerId = "sourcePicker";

	private const string ContentTypePickerId = "contentTypePicker";

	protected Literal dlgTitleLiteral;

	protected Literal windowTitleLiteral;

	protected Literal mailBoxesTitle;

	protected PlaceHolder ListFormWebPartPlaceHolder;

	private SPWeb m_web;

	private SPList m_list;

	private SourcePageContentTypeControl contentTypePicker;

	private SourcePagePickerControl sourcePicker;

	private SourcePagePickerControl SourcePicker
	{
		get
		{
			if (sourcePicker == null)
			{
				sourcePicker = (SourcePagePickerControl)(object)FindControlRecursive("sourcePicker");
			}
			return sourcePicker;
		}
	}

	private SourcePageContentTypeControl ContentTypePicker
	{
		get
		{
			if (contentTypePicker == null)
			{
				contentTypePicker = (SourcePageContentTypeControl)(object)FindControlRecursive("contentTypePicker");
			}
			return contentTypePicker;
		}
	}

	private bool IsLocation => ContentTypePicker.DropDown.SelectedValue == SourcePicker.LocationPicker.ClientID;

	private Control FindControlRecursive(string id)
	{
		return FindControlHelper(id, ListFormWebPartPlaceHolder);
	}

	private Control FindControlHelper(string id, Control container)
	{
		if (container.ID == id)
		{
			return container;
		}
		foreach (Control control2 in container.Controls)
		{
			Control control = FindControlHelper(id, control2);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)SPContext.Current.FormContext.FormMode == 3)
		{
			dlgTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNewSourcesDialogTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNewSourcesDialogTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		else
		{
			dlgTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryEditSourcesDialogTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			windowTitleLiteral.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryEditSourcesDialogTitle;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Invalid comparison between Unknown and I4
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)SPContext.Current.FormContext.FormMode == 3)
		{
			bool flag = false;
			if (SPContext.Current.SiteFeatures[DlcFeatureIds.TimeBasedHoldConsole] != null)
			{
				flag = true;
				((Control)(object)ContentTypePicker).Visible = false;
			}
			if (!((Page)this).IsPostBack)
			{
				ContentTypePicker.DropDown.Items.Add(new ListItem(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryMailboxContentType_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), SourcePicker.MailBoxPicker.ClientID));
				ContentTypePicker.DropDown.Items.Add(new ListItem(SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryLocationContentType_Title;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), SourcePicker.LocationPicker.ClientID));
				ContentTypePicker.DropDown.Enabled = (int)SPContext.Current.FormContext.FormMode == 3;
				ContentTypePicker.DropDown.Attributes.Add("onchange", "showControl(this, '" + SourcePicker.MailBoxPicker.ClientID + "','" + SourcePicker.LocationPicker.ClientID + "')");
				SourcePicker.MailBoxPicker.Enabled = ContentTypePicker.DropDown.Enabled;
				SourcePicker.LocationPicker.Enabled = ContentTypePicker.DropDown.Enabled;
				if ((int)SPContext.Current.FormContext.FormMode == 3)
				{
					if (flag)
					{
						SourcePicker.LocationPicker.CssClass = "discovery-wide-shown";
						SourcePicker.MailBoxPicker.CssClass = "ms-hide";
						ContentTypePicker.DropDown.SelectedIndex = 1;
					}
					else
					{
						SourcePicker.MailBoxPicker.CssClass = "discovery-wide-shown";
						SourcePicker.LocationPicker.CssClass = "ms-hide";
						if (!string.IsNullOrEmpty(((Page)this).Request.QueryString["ContentTypeId"]))
						{
							SPContentTypeId val = default(SPContentTypeId);
							((SPContentTypeId)(ref val))._002Ector(((Page)this).Request.QueryString["ContentTypeId"]);
							if (((SPContentTypeId)(ref val)).IsChildOf(DlcContentTypeIds.Location))
							{
								SourcePicker.MailBoxPicker.CssClass = "ms-hide";
								SourcePicker.LocationPicker.CssClass = "discovery-wide-shown";
								ContentTypePicker.DropDown.SelectedIndex = 1;
							}
						}
					}
				}
			}
			else if (IsLocation)
			{
				SourcePicker.LocationPicker.CssClass = "discovery-wide-shown";
				SourcePicker.MailBoxPicker.CssClass = "ms-hide";
			}
			else
			{
				SourcePicker.LocationPicker.CssClass = "ms-hide";
				SourcePicker.MailBoxPicker.CssClass = "discovery-wide-shown";
			}
			string text = "EDiscoverySourcePickerControlIncludeOnce";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, getJavascriptBlock());
			}
		}
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	private static string getJavascriptBlock()
	{
		return "function showControl(selectBox, mailboxId, locationId)\r\n                        {\r\n                            var location = document.getElementById(locationId);\r\n                            var mailbox = document.getElementById(mailboxId);\r\n                            if (selectBox.selectedIndex == 0)\r\n                            {\r\n                                mailbox.className = 'discovery-wide-shown';\r\n                                location.className = 'ms-hide';\r\n                            }\r\n                            else\r\n                            {\r\n                                mailbox.className = 'ms-hide';\r\n                                location.className = 'discovery-wide-shown';\r\n                            }\r\n                        }";
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4096);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		m_list = SPContext.Current.List;
		if (m_list == null)
		{
			m_list = m_web.Lists.GetList(new Guid(((Page)this).Request.QueryString.GetValues("List")[0]), true);
		}
		if (!(m_list.TemplateFeatureId == DlcFeatureIds.EDiscoveryCaseResources) && !(m_list.TemplateFeatureId == DlcFeatureIds.TimeBasedHoldConsole))
		{
			throw new SPException("Not from a case");
		}
		AddListFormWebPart();
	}

	private void AddListFormWebPart()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListFormWebPart val = new ListFormWebPart();
		((Control)(object)val).ID = "idDocSetDisplayFormWebPart";
		((IListWebPart)val).ListId = m_list.ID;
		if (((Page)this).Request.QueryString.GetValues("ID") == null)
		{
			((IListWebPart)val).PageType = (PAGETYPE)8;
		}
		else
		{
			((IListWebPart)val).PageType = (PAGETYPE)6;
			val.ListItemId = int.Parse(((Page)this).Request.QueryString.GetValues("ID")[0], CultureInfo.InvariantCulture);
		}
		((Part)(object)val).ChromeType = PartChromeType.None;
		ListFormWebPartPlaceHolder.Controls.Add((Control)(object)val);
	}

	public bool SavePage()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		bool flag = true;
		if ((int)SPContext.Current.FormContext.FormMode == 3)
		{
			if (IsLocation)
			{
				if (!SourcePicker.LocationPicker.IsValid)
				{
					flag = false;
				}
			}
			else if (!SourcePicker.MailBoxPicker.IsValid)
			{
				flag = false;
			}
		}
		if (!((Control)(object)this).Page.IsValid || !flag)
		{
			return false;
		}
		if ((int)SPContext.Current.FormContext.FormMode == 3)
		{
			CreateNewSource();
			CloseFormOnReturn();
		}
		else
		{
			SPListItem itemById = m_list.Items.GetItemById(int.Parse(((Page)this).Request.QueryString.GetValues("ID")[0], CultureInfo.InvariantCulture));
			Source source = new Source(itemById);
			UpdateSourceFields(source);
			source.Update();
			CloseFormOnReturn();
		}
		return true;
	}

	private void CreateNewSource()
	{
		Case obj = new Case(SPContext.Current.Web);
		Source source = null;
		if (IsLocation)
		{
			source = SourcePicker.LocationPicker.CreateLocation(obj);
			UpdateSourceFields(source);
			source.Update();
			return;
		}
		IList<int> list = obj.CreateMailboxesFromSourceValidation(SourcePicker.MailBoxPicker.SourceValidator, createCustodians: false, !DiscoveryHelper.IsFlightedFeatureEnabled(DiscoveryHelper.FlightedFeatures.DisableGroupMembershipExpansion));
		foreach (int item in list)
		{
			if (obj.TryGetSourceById(item, out source))
			{
				string name = source.Name;
				UpdateSourceFields(source);
				if (list.Count > 1)
				{
					source.Name = name;
				}
				source.Update();
			}
		}
	}

	private static void UpdateSourceFields(Source source)
	{
		ArrayList fieldControlCollection = SPContext.Current.FormContext.FieldControlCollection;
		foreach (object item in fieldControlCollection)
		{
			BaseFieldControl val = (BaseFieldControl)((item is BaseFieldControl) ? item : null);
			if (val != null && ((Control)(object)val).Visible && ((FieldMetadata)val).Field != null && val.Value != null)
			{
				source.SetFieldValue(((FieldMetadata)val).Field.InternalName, val.Value);
			}
		}
	}

	private void CloseFormOnReturn()
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
		}
		else
		{
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)17, ((Control)(object)this).Context);
		}
	}
}
