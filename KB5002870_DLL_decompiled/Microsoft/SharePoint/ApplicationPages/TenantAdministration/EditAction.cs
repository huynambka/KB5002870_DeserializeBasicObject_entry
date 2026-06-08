using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class EditAction : BDCBasePage
{
	protected InputFormTextBox name;

	protected RadioButton launchYes;

	protected RadioButton launchNo;

	protected InputFormTextBox url;

	protected InputFormTextBox iconurltext;

	protected Table parameterTable;

	protected RadioButton rbNoIcon;

	protected RadioButton rbImage;

	protected RadioButton rbStandardImage;

	protected Button BtnAddParameter;

	protected Button BtnSave;

	protected Image iconstandardimage;

	protected DropDownList standardImages;

	protected CheckBox CheckBoxDefaultAction;

	protected Label LabelErrorMessage;

	private ArrayList selectedValues;

	private Action action;

	private ArrayList fields;

	private List<DisplayParameter> displayParameters;

	private bool isEditable;

	private Entity entity;

	protected int ParameterRowNumber => parameterTable.Rows.Count;

	protected static int MaximumParameterNumber => 20;

	protected uint ActionId
	{
		get
		{
			uint? value = SPRequestParameterUtility.GetValue<uint?>(((Control)(object)this).Page.Request, "ActionId");
			if (!value.HasValue)
			{
				throw new ArgumentException(SPResource.GetString("BDC_NullActionId", new object[0]));
			}
			return value.Value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0080: Expected O, but got Unknown
		try
		{
			base.OnInit(e);
			if (base.AdminCatalog == null)
			{
				throw new ArgumentException(SPResource.GetString("BDC_AdminCatalogIsNull", new object[0]));
			}
			action = Action.GetById(Convert.ToUInt32(ActionId, NumberFormatInfo.CurrentInfo), base.AdminCatalog);
			isEditable = ((AccessControlledMetadataObject)action).GetAccessControlList().AccessCheck((BdcRights)2);
			entity = action.Entity;
			InitializeParameterList();
		}
		catch (MetadataObjectNotFoundException ex)
		{
			MetadataObjectNotFoundException e2 = ex;
			BDCBasePage.LogException((Exception)(object)e2, "EditAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_ActionNotFound", new object[0]));
		}
		catch (FormatException e3)
		{
			BDCBasePage.LogException(e3, "EditAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_ActionIDInvalid", new object[0]));
		}
		catch (OverflowException e4)
		{
			BDCBasePage.LogException(e4, "EditAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_ActionIDInvalid", new object[0]));
		}
		catch (Exception ex2)
		{
			if (!(ex2 is ThreadAbortException))
			{
				BDCBasePage.LogException(ex2, "EditAction.OnInit");
				RedirectToErrorPage(ex2.Message);
			}
		}
	}

	private void InitializeParameterList()
	{
		Dictionary<byte, TypeDescriptor> dictionary = AddAction.InitializeParameterList(entity, out displayParameters);
		foreach (ActionParameter actionParameter in action.ActionParameters)
		{
			Property val = null;
			foreach (Property property in ((MetadataObject)actionParameter).Properties)
			{
				if (property.Name.Equals("IdOrdinal"))
				{
					val = property;
					break;
				}
			}
			if (val != null && val.Value != null && val.Value is byte && dictionary.ContainsKey((byte)val.Value))
			{
				TypeDescriptor td = dictionary[(byte)val.Value];
				displayParameters.Add(new DisplayParameter(td, useIdOrdinal: true));
			}
		}
		displayParameters.Sort(new DisplayParameterComparer());
		fields = new ArrayList();
		foreach (DisplayParameter displayParameter in displayParameters)
		{
			fields.Add(displayParameter);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.DefaultControlName = BtnSave.UniqueID;
		base.OnLoad(e);
		BtnSave.Enabled = isEditable;
		BtnAddParameter.Enabled = isEditable && fields.Count > 0;
		if (((Control)(object)this).Page.IsPostBack)
		{
			selectedValues = (ArrayList)((Control)(object)this).ViewState["selectedValues"];
		}
		else
		{
			selectedValues = new ArrayList();
			((Control)(object)this).ViewState["selectedValues"] = selectedValues;
			((TextBox)(object)name).Text = action.Name;
			launchYes.Checked = action.IsOpenedInNewWindow;
			launchNo.Checked = !action.IsOpenedInNewWindow;
			((TextBox)(object)url).Text = action.Url;
			if (string.IsNullOrEmpty(action.ImageUrl))
			{
				rbNoIcon.Checked = true;
			}
			else
			{
				foreach (ListItem item in standardImages.Items)
				{
					if (item.Value == action.ImageUrl)
					{
						rbStandardImage.Checked = true;
						standardImages.SelectedValue = item.Value;
						iconstandardimage.ImageUrl = item.Value;
						iconstandardimage.AlternateText = item.Text;
						break;
					}
				}
				if (!rbStandardImage.Checked)
				{
					rbImage.Checked = true;
					((TextBox)(object)iconurltext).Text = action.ImageUrl;
				}
			}
			foreach (ActionParameter actionParameter in action.ActionParameters)
			{
				selectedValues.Add(BDCAdminHelper.GetFieldIndex(fields, actionParameter.Name));
			}
			if (entity.ContainsDefaultAction() && action.Name.Equals(entity.DefaultAction.Name, StringComparison.Ordinal))
			{
				CheckBoxDefaultAction.Checked = true;
			}
			base.AlternatePageToRedirectOnCancel = GetViewEntityPageUrl();
			((Control)(object)this).Page.SetFocus((Control)(object)name);
		}
		PopulateParameters(0);
		((TextBox)(object)url).MaxLength = 2080;
		((TextBox)(object)iconurltext).MaxLength = 2080;
		((WebControl)(object)iconurltext).Enabled = rbImage.Checked;
		iconstandardimage.Enabled = rbStandardImage.Checked;
		standardImages.Enabled = rbStandardImage.Checked;
		rbStandardImage.Attributes.Add("onclick", "StandardImageSelected()");
		rbNoIcon.Attributes.Add("onclick", "NoImageSelected()");
		rbImage.Attributes.Add("onclick", "CustomImageSelected()");
		standardImages.Attributes.Add("onchange", "NewStandardImageSelected()");
		for (int i = 0; i < selectedValues.Count; i++)
		{
			if ((int)selectedValues[i] < 0)
			{
				BtnSave.Enabled = false;
				LabelErrorMessage.Text = SPHttpUtility.NoEncode(SPResource.GetString("BDC_UnsupportedActionParameter", new object[0]));
				break;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		for (int i = 0; i < selectedValues.Count; i++)
		{
			parameterTable.Rows[i + 1].Cells[0].Text = SPHttpUtility.NoEncode(i.ToString(NumberFormatInfo.CurrentInfo));
			((DropDownList)parameterTable.Rows[i + 1].Cells[1].Controls[0]).SelectedIndex = (int)selectedValues[i];
		}
	}

	protected void PopulateFields(ListControl fieldsList)
	{
		if (fieldsList == null)
		{
			throw new ArgumentNullException("fieldsList");
		}
		if (action == null)
		{
			return;
		}
		foreach (DisplayParameter field in fields)
		{
			fieldsList.Items.Add(new ListItem(field.ParameterDisplayName, field.ParameterName));
		}
	}

	protected void PopulateParameters(int fromIndex)
	{
		for (int i = fromIndex; i < selectedValues.Count; i++)
		{
			AddParameter(i);
		}
	}

	private void AddParameter(int index)
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.SelectedIndexChanged += OnFieldChanged;
		dropDownList.ID = "fieldsList" + index;
		PopulateFields(dropDownList);
		Button button = new Button();
		button.CausesValidation = false;
		button.ID = "removeButton" + index;
		button.Text = SPResource.GetString("BDC_AddAction_Remove", new object[0]);
		button.Click += RemoveParameter_Click;
		button.Enabled = isEditable;
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Text = SPHttpUtility.NoEncode(index.ToString(NumberFormatInfo.CurrentInfo));
		TableCell tableCell2 = new TableCell();
		tableCell2.Controls.Add(dropDownList);
		TableCell tableCell3 = new TableCell();
		tableCell3.Controls.Add(button);
		tableRow.Cells.Add(tableCell);
		tableRow.Cells.Add(tableCell2);
		tableRow.Cells.Add(tableCell3);
		parameterTable.Rows.Add(tableRow);
	}

	private void OnFieldChanged(object sender, EventArgs e)
	{
		DropDownList dropDownList = (DropDownList)sender;
		TableRow row = (TableRow)dropDownList.Parent.Parent;
		int rowIndex = parameterTable.Rows.GetRowIndex(row);
		selectedValues[rowIndex - 1] = dropDownList.SelectedIndex;
	}

	protected void AddParameter_Click(object sender, EventArgs e)
	{
		AddParameter(parameterTable.Rows.Count - 1);
		selectedValues.Add(0);
	}

	protected void RemoveParameter_Click(object sender, EventArgs e)
	{
		Button button = (Button)sender;
		TableRow row = (TableRow)button.Parent.Parent;
		int num = parameterTable.Rows.GetRowIndex(row) - 1;
		selectedValues.RemoveAt(num);
		parameterTable.Rows.RemoveAt(num + 1);
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (BDCBasePage.ValidateFormDigest())
		{
			if (!((Control)(object)this).Page.IsValid)
			{
				return;
			}
			BitArray bitArray = new BitArray(fields.Count);
			for (byte b = 0; b < selectedValues.Count; b++)
			{
				if (bitArray[(int)selectedValues[b]])
				{
					throw new DuplicateMetadataObjectException();
				}
				bitArray[(int)selectedValues[b]] = true;
			}
			action.Name = ((TextBox)(object)name).Text;
			action.IsOpenedInNewWindow = launchYes.Checked;
			action.Url = ((TextBox)(object)url).Text.Trim();
			if (rbStandardImage.Checked)
			{
				action.ImageUrl = standardImages.SelectedValue;
			}
			else if (rbImage.Checked)
			{
				action.ImageUrl = ((TextBox)(object)iconurltext).Text.Trim();
			}
			else
			{
				action.ImageUrl = "";
			}
			((MetadataObject)action).Update();
			foreach (ActionParameter actionParameter in action.ActionParameters)
			{
				((MetadataObject)actionParameter).Delete();
			}
			for (byte b2 = 0; b2 < selectedValues.Count; b2++)
			{
				DisplayParameter displayParameter = displayParameters[(int)selectedValues[b2]];
				if (displayParameter.IdOrdinal >= 0)
				{
					action.ActionParameters.Create((byte)displayParameter.IdOrdinal, true, b2);
				}
				else
				{
					action.ActionParameters.Create(displayParameter.ParameterName, true, b2);
				}
			}
			((MetadataObject)action).Update();
			if (CheckBoxDefaultAction.Checked)
			{
				entity.DefaultAction = action;
			}
			else if (entity.ContainsDefaultAction() && action.Name.Equals(entity.DefaultAction.Name, StringComparison.Ordinal))
			{
				BDCAdminHelper.FindAndRemoveProperty("DefaultAction", (MetadataObject)(object)entity);
			}
			string viewEntityPageUrl = GetViewEntityPageUrl();
			SPUtility.Redirect(base.SiteUrl + viewEntityPageUrl, (SPRedirectFlags)17, HttpContext.Current);
		}
		else
		{
			RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
		}
	}

	protected void CustomValidatorImageUrl(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		InputFormCustomValidator val = (InputFormCustomValidator)((source is InputFormCustomValidator) ? source : null);
		if (val == null)
		{
			args.IsValid = false;
			return;
		}
		args.IsValid = true;
		try
		{
			if (rbImage.Checked && string.IsNullOrEmpty(args.Value))
			{
				args.IsValid = false;
			}
			else if (rbImage.Checked)
			{
				BDCAdminHelper.ValidateUrl(args.Value);
			}
		}
		catch (FormatException)
		{
			args.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = SPResource.GetString("BDC_AddAction_ImageURLFormatInvalid", new object[0]);
		}
	}

	protected void CustomValidatorActionName(object source, ServerValidateEventArgs args)
	{
		if (args == null || entity == null)
		{
			return;
		}
		args.IsValid = true;
		foreach (Action action in entity.Actions)
		{
			if (action.Name == ((TextBox)(object)name).Text && ((MetadataObject)action).Id != ((MetadataObject)this.action).Id)
			{
				args.IsValid = false;
				break;
			}
		}
	}

	protected void CustomValidatorParameters(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		BitArray bitArray = new BitArray(fields.Count);
		args.IsValid = true;
		for (byte b = 0; b < selectedValues.Count; b++)
		{
			if (bitArray[(int)selectedValues[b]])
			{
				args.IsValid = false;
				break;
			}
			bitArray[(int)selectedValues[b]] = true;
		}
	}

	protected void CustomValidatorActionUrl(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			return;
		}
		InputFormCustomValidator val = (InputFormCustomValidator)((source is InputFormCustomValidator) ? source : null);
		if (val == null)
		{
			args.IsValid = false;
			return;
		}
		args.IsValid = true;
		try
		{
			string value = args.Value;
			if (string.IsNullOrEmpty(value))
			{
				args.IsValid = false;
				return;
			}
			BdcClientUtil.GetMappedUrl(value);
			string[] array = new string[selectedValues.Count];
			for (byte b = 0; b < selectedValues.Count; b++)
			{
				array[b] = ((DisplayParameter)fields[(int)selectedValues[b]]).ParameterName;
			}
			string.Format(CultureInfo.InvariantCulture, value, array);
			args.IsValid = true;
		}
		catch (FormatException)
		{
			args.IsValid = false;
			((BaseValidator)(object)val).ErrorMessage = SPResource.GetString("BDC_AddAction_URLFormatInvalid", new object[0]);
		}
	}

	private string GetViewEntityPageUrl()
	{
		string empty = string.Empty;
		string text = SPHttpUtility.UrlKeyValueEncode(base.EntityName);
		string text2 = SPHttpUtility.UrlKeyValueEncode(base.EntityNamespace);
		if (!string.IsNullOrEmpty(base.ModelName))
		{
			return string.Format(CultureInfo.InvariantCulture, "TA_ViewBDCEntity.aspx?Name={0}&Namespace={1}&ModelName={2}", new object[3]
			{
				text,
				text2,
				SPHttpUtility.UrlKeyValueEncode(base.ModelName)
			});
		}
		if (!string.IsNullOrEmpty(base.LobName))
		{
			return string.Format(CultureInfo.InvariantCulture, "TA_ViewBDCEntity.aspx?Name={0}&Namespace={1}&LobName={2}", new object[3]
			{
				text,
				text2,
				SPHttpUtility.UrlKeyValueEncode(base.LobName)
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "TA_ViewBDCEntity.aspx?Name={0}&Namespace={1}", new object[2] { text, text2 });
	}
}
