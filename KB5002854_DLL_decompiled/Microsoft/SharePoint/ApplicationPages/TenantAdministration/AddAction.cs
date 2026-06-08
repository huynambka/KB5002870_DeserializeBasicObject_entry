using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.ServiceModel;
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

public class AddAction : BDCBasePage
{
	protected InputFormTextBox name;

	protected RadioButton launchYes;

	protected RadioButton launchNo;

	protected InputFormTextBox url;

	protected InputFormTextBox iconurltext;

	protected Table parameterTable;

	protected RadioButton rbNoIcon;

	protected RadioButton rbImage;

	protected Button BtnSave;

	protected Button BtnAddParameter;

	protected RadioButton rbStandardImage;

	protected Image iconstandardimage;

	protected DropDownList standardImages;

	private ArrayList selectedValues;

	protected CheckBox CheckBoxDefaultAction;

	private List<DisplayParameter> displayParameters;

	private Entity entity;

	private ArrayList fields;

	private bool isEditable;

	protected int ParameterRowNumber => parameterTable.Rows.Count;

	protected static int MaximumParameterNumber => 20;

	protected override void OnInit(EventArgs e)
	{
		//IL_006e: Expected O, but got Unknown
		try
		{
			if (string.IsNullOrEmpty(base.EntityName))
			{
				throw new InvalidOperationException();
			}
			if (string.IsNullOrEmpty(base.EntityNamespace))
			{
				throw new InvalidOperationException();
			}
			base.OnInit(e);
			entity = base.AdminCatalog.GetEntity(base.EntityNamespace, base.EntityName);
			isEditable = ((AccessControlledMetadataObject)entity).GetAccessControlList().AccessCheck((BdcRights)2);
			InitializeParameterList();
		}
		catch (MetadataObjectNotFoundException ex)
		{
			MetadataObjectNotFoundException e2 = ex;
			BDCBasePage.LogException((Exception)(object)e2, "AddAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_EntityNotFound", new object[0]));
		}
		catch (FormatException e3)
		{
			BDCBasePage.LogException(e3, "AddAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_EntityIDInvalid", new object[0]));
		}
		catch (OverflowException e4)
		{
			BDCBasePage.LogException(e4, "AddAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_EntityIDInvalid", new object[0]));
		}
		catch (CommunicationException e5)
		{
			BDCBasePage.LogException(e5, "AddAction.OnInit");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
		catch (Exception ex2)
		{
			if (!(ex2 is ThreadAbortException))
			{
				BDCBasePage.LogException(ex2, "AddAction.OnInit");
				RedirectToErrorPage(ex2.Message);
			}
		}
	}

	internal void InitializeParameterList()
	{
		InitializeParameterList(entity, out displayParameters);
		displayParameters.Sort(new DisplayParameterComparer());
		fields = new ArrayList();
		foreach (DisplayParameter displayParameter in displayParameters)
		{
			fields.Add(displayParameter.ParameterDisplayName);
		}
	}

	internal static Dictionary<byte, TypeDescriptor> InitializeParameterList(Entity entity, out List<DisplayParameter> displayParameters)
	{
		displayParameters = new List<DisplayParameter>();
		Dictionary<byte, TypeDescriptor> dictionary = new Dictionary<byte, TypeDescriptor>();
		if (entity.HasSpecificFinder())
		{
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			List<TypeDescriptor> list = new List<TypeDescriptor>();
			List<TypeDescriptor> list2 = new List<TypeDescriptor>();
			foreach (TypeDescriptor field in entity.GetDefaultSpecificFinderView().Fields)
			{
				if (field.ContainsIdentifier)
				{
					bool flag = false;
					IList<TypeDescriptor> typeDescriptorsWithIdentifiers = field.GetTypeDescriptorsWithIdentifiers();
					foreach (TypeDescriptor item in typeDescriptorsWithIdentifiers)
					{
						if (((MetadataObject)item.IdentifierReference.EntityReference.GetEntity()).Id == ((MetadataObject)entity).Id)
						{
							list.Add(item);
							if (((MetadataObject)item).Id == ((MetadataObject)field).Id)
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						list2.Add(field);
					}
				}
				else
				{
					list2.Add(field);
				}
			}
			foreach (TypeDescriptor item2 in list2)
			{
				if (!dictionary2.ContainsKey(((MetadataObject)item2).Name))
				{
					dictionary2.Add(((MetadataObject)item2).Name, 0);
				}
				displayParameters.Add(new DisplayParameter(item2, useIdOrdinal: false));
				dictionary2[((MetadataObject)item2).Name]++;
			}
			foreach (TypeDescriptor item3 in list)
			{
				if (!dictionary2.ContainsKey(((MetadataObject)item3).Name))
				{
					dictionary2.Add(((MetadataObject)item3).Name, 0);
				}
				if (dictionary2[((MetadataObject)item3).Name] == 0)
				{
					dictionary.Add(item3.IdentifierReference.GetIdentifier().OrdinalNumber, item3);
					displayParameters.Add(new DisplayParameter(item3, useIdOrdinal: false));
				}
				else
				{
					displayParameters.Add(new DisplayParameter(item3, useIdOrdinal: true));
				}
				dictionary2[((MetadataObject)item3).Name]++;
			}
		}
		if (entity.Identifiers != null)
		{
			foreach (Identifier identifier in entity.Identifiers)
			{
				displayParameters.Add(new DisplayParameter(identifier));
			}
		}
		return dictionary;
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
			PopulateParameters(0);
		}
		else
		{
			selectedValues = new ArrayList();
			((Control)(object)this).ViewState["selectedValues"] = selectedValues;
			rbNoIcon.Checked = true;
			iconstandardimage.AlternateText = standardImages.Items[0].Text;
			((Control)(object)this).Page.SetFocus((Control)(object)name);
			base.AlternatePageToRedirectOnCancel = GetViewEntityPageUrl();
		}
		((TextBox)(object)url).MaxLength = 2080;
		((TextBox)(object)iconurltext).MaxLength = 2080;
		((WebControl)(object)iconurltext).Enabled = rbImage.Checked;
		iconstandardimage.Enabled = rbStandardImage.Checked;
		standardImages.Enabled = rbStandardImage.Checked;
		rbStandardImage.Attributes.Add("onclick", "StandardImageSelected()");
		rbNoIcon.Attributes.Add("onclick", "NoImageSelected()");
		rbImage.Attributes.Add("onclick", "CustomImageSelected()");
		standardImages.Attributes.Add("onchange", "NewStandardImageSelected()");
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
		if (entity == null)
		{
			return;
		}
		foreach (string field in fields)
		{
			fieldsList.Items.Add(new ListItem(field, field));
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
		button.Enabled = isEditable;
		button.Click += RemoveParameter_Click;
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
		ReorderFieldList(num + 1);
	}

	private void ReorderFieldList(int fromIndex)
	{
		for (int i = fromIndex; i <= parameterTable.Rows.Count - 1; i++)
		{
			parameterTable.Rows[i].Cells[1].Controls[0].ID = "fieldsList" + (i - 1).ToString(CultureInfo.InvariantCulture);
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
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
				string text = "";
				if (rbStandardImage.Checked)
				{
					text = standardImages.SelectedValue;
				}
				else if (rbImage.Checked)
				{
					text = ((TextBox)(object)iconurltext).Text.Trim();
				}
				Action val = entity.Actions.Create(((TextBox)(object)name).Text, true, (byte)1, launchYes.Checked, ((TextBox)(object)url).Text.Trim(), text);
				for (byte b2 = 0; b2 < selectedValues.Count; b2++)
				{
					DisplayParameter displayParameter = displayParameters[(int)selectedValues[b2]];
					if (displayParameter.IdOrdinal >= 0)
					{
						val.ActionParameters.Create((byte)displayParameter.IdOrdinal, true, b2);
					}
					else
					{
						val.ActionParameters.Create(displayParameter.ParameterName, true, b2);
					}
				}
				if (CheckBoxDefaultAction.Checked)
				{
					entity.DefaultAction = val;
				}
				string viewEntityPageUrl = GetViewEntityPageUrl();
				SPUtility.Redirect(base.SiteUrl + viewEntityPageUrl, (SPRedirectFlags)17, HttpContext.Current);
			}
			else
			{
				RedirectToErrorPage(SPResource.GetString("BDC_PageDigestInvalid", new object[0]), showRefreshLink: true);
			}
		}
		catch (CommunicationException e2)
		{
			BDCBasePage.LogException(e2, "AddAction.BtnSave_Click");
			RedirectToErrorPage(SPResource.GetString("BDC_ServiceInternalError", new object[0]));
		}
	}

	protected void CustomValidatorImageUrl(object source, ServerValidateEventArgs args)
	{
		if (args == null || entity == null)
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
			if (action.Name == ((TextBox)(object)name).Text)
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
		args.IsValid = true;
		BitArray bitArray = new BitArray(fields.Count);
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
		if (args == null || entity == null)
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
				array[b] = (string)fields[(int)selectedValues[b]];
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
