using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BusinessDataFieldEditor : UserControl, IFieldEditor
{
	internal const string c_strSecondaryFieldsSelectionState = "SecondaryFieldsSelectionState";

	internal const string c_strSelectedEntity = "SelectedEntity";

	private Guid c_PremiumSpsFeatureId = new Guid("0806D127-06E6-447A-980E-2E90B03101B8");

	protected Label ErrorLabel;

	protected Label EntityTypeLabel;

	protected EntityPicker EntityPicker;

	protected DropDownList PrimaryFieldList;

	protected InputFormControl SecondaryFieldsSection;

	protected CheckBox ActionMenuCheck;

	protected CheckBox ProfileCheck;

	protected CheckBoxList SecondaryFieldsList;

	public bool DisplayAsNewSection => false;

	public void InitializeWithField(SPField field)
	{
		if (field != null && !(field is BusinessDataField))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7291));
		}
		BusinessDataField businessDataField = null;
		try
		{
			if (!Page.IsPostBack)
			{
				businessDataField = (BusinessDataField)(object)field;
				if (businessDataField != null)
				{
					ActionMenuCheck.Checked = businessDataField.HasActions;
					ProfileCheck.Checked = !string.IsNullOrEmpty(businessDataField.Profile);
					((WebControl)(object)EntityPicker).Enabled = false;
				}
				else
				{
					ActionMenuCheck.Checked = true;
					ProfileCheck.Checked = true;
				}
				PopulateEntityBox(businessDataField);
				PopulateFieldLists(businessDataField);
			}
			else if (field == null)
			{
				string text = null;
				if (EntityPicker != null && !EntityPicker.PickedValue.IsEmpty)
				{
					text = EntityPicker.PickedValue.Second.Id + ":" + EntityPicker.PickedValue.First.Id;
				}
				if (text != (string)ViewState["SelectedEntity"])
				{
					EntityTypeChanged(null, null);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989242u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown while initializing the BusinessDataFieldEditor " + ex.ToString());
			string systemName = ((businessDataField != null) ? businessDataField.SystemInstanceName : string.Empty);
			string entityName = ((businessDataField != null) ? businessDataField.EntityName : string.Empty);
			ErrorLabel.Text = BdcClientUtil.ConstructErrorMessage(ex, systemName, entityName, execution: false);
			DisableControls();
		}
	}

	public void OnSaveChange(SPField field, bool bNewField)
	{
		if (!(field is BusinessDataField))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7291));
		}
		if (EntityPicker.PickedValue.IsEmpty)
		{
			return;
		}
		BusinessDataField businessDataField = (BusinessDataField)(object)field;
		if (businessDataField == null)
		{
			throw new ArgumentNullException("field");
		}
		LobSystemInstance first = EntityPicker.PickedValue.First;
		Entity second = EntityPicker.PickedValue.Second;
		string name = second.Name;
		string str = (businessDataField.SystemInstanceName = first.Name);
		businessDataField.EntityName = name;
		businessDataField.BdcFieldName = PrimaryFieldList.SelectedItem.Value;
		if (ProfileCheck.Checked)
		{
			businessDataField.Profile = string.Format(CultureInfo.InvariantCulture, "/" + SPUtility.ContextLayoutsFolder + "/ProfileRedirect.aspx?{0}={1}&{2}={3}&{4}=", "Application", HttpUtility.UrlEncode(str), "EntityName", HttpUtility.UrlEncode(name), "ItemId");
		}
		businessDataField.HasActions = ActionMenuCheck.Checked;
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < SecondaryFieldsList.Items.Count; i = checked(i + 1))
		{
			if (SecondaryFieldsList.Items[i].Selected)
			{
				arrayList.Add(SecondaryFieldsList.Items[i].Value);
			}
		}
		businessDataField.SetSecondaryFieldsNames((string[])arrayList.ToArray(typeof(string)));
	}

	protected override void OnLoad(EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb.Features[c_PremiumSpsFeatureId] == null)
		{
			EnsureChildControls();
			DisableControls();
			ErrorLabel.Text = StringResourceManager.GetString((LocStringId)6280);
		}
		((EntityEditor)EntityPicker).MultiSelect = false;
		((EntityEditor)EntityPicker).AutoPostBack = true;
		EntityPicker.AddBdcAccessorMatchValidator(BdcAccessor.BdcAccessorMatchValidators.ValidateEntitySecurity);
		EntityPicker.AddBdcAccessorMatchValidator(BdcAccessor.BdcAccessorMatchValidators.ValidateFindSpecificExistence);
		if (ViewState["SelectedEntity"] != null)
		{
			string[] array = ((string)ViewState["SelectedEntity"]).Split(':');
			uint metadataObjectId = Convert.ToUInt32(array[0], CultureInfo.CurrentCulture);
			uint metadataObjectId2 = Convert.ToUInt32(array[1], CultureInfo.CurrentCulture);
			try
			{
				Pair<LobSystemInstance, Entity> pickedValue = new Pair<LobSystemInstance, Entity>(LobSystemInstance.GetById(metadataObjectId2), Entity.GetById(metadataObjectId));
				EntityPicker.PickedValue = pickedValue;
			}
			catch (MetadataObjectNotFoundException)
			{
				ViewState["SelectedEntity"] = null;
			}
		}
		ActionMenuCheck.Text = StringResourceManager.GetString((LocStringId)6283);
		ProfileCheck.Text = StringResourceManager.GetString((LocStringId)6284);
		base.OnLoad(e);
	}

	private void DisableControls()
	{
		((WebControl)(object)EntityPicker).Enabled = false;
		PrimaryFieldList.Enabled = false;
		ActionMenuCheck.Enabled = false;
		ProfileCheck.Enabled = false;
		SecondaryFieldsList.Enabled = false;
	}

	private void SaveFieldsSelection()
	{
		string text = (string)ViewState["SelectedEntity"];
		if (SecondaryFieldsList.Items.Count > 0 && !string.IsNullOrEmpty(text))
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < SecondaryFieldsList.Items.Count; i = checked(i + 1))
			{
				if (SecondaryFieldsList.Items[i].Selected)
				{
					arrayList.Add(SecondaryFieldsList.Items[i].Value);
				}
			}
			ViewState["SecondaryFieldsSelectionState" + text] = arrayList;
		}
		if (!EntityPicker.PickedValue.IsEmpty)
		{
			ViewState["SelectedEntity"] = EntityPicker.PickedValue.Second.Id + ":" + EntityPicker.PickedValue.First.Id;
		}
		else
		{
			ViewState["SelectedEntity"] = null;
		}
	}

	private string[] LoadFieldsSelection(BusinessDataField bizDataField)
	{
		string[] result = new string[0];
		string key = "SecondaryFieldsSelectionState" + EntityPicker.PickedValue.Second.Name + ":" + EntityPicker.PickedValue.First.Name;
		if (ViewState[key] != null)
		{
			ArrayList arrayList = (ArrayList)ViewState[key];
			result = (string[])arrayList.ToArray(typeof(string));
		}
		if (bizDataField != null && !Page.IsPostBack)
		{
			result = bizDataField.GetSecondaryFieldsNames();
		}
		return result;
	}

	private void PopulateFieldLists(BusinessDataField bizDataField)
	{
		EnsureChildControls();
		SaveFieldsSelection();
		PrimaryFieldList.Items.Clear();
		SecondaryFieldsList.Items.Clear();
		if (EntityPicker.PickedValue.IsEmpty)
		{
			PrimaryFieldList.Enabled = false;
			ActionMenuCheck.Enabled = false;
			ProfileCheck.Enabled = false;
			((Control)(object)SecondaryFieldsSection).Visible = false;
			return;
		}
		PrimaryFieldList.Enabled = true;
		ActionMenuCheck.Enabled = true;
		ProfileCheck.Enabled = true;
		((Control)(object)SecondaryFieldsSection).Visible = true;
		EntityPicker.PickedValue.First.GetLobSystem();
		Entity second = EntityPicker.PickedValue.Second;
		Microsoft.Office.Server.ApplicationRegistry.MetadataModel.View specificFinderView = second.GetSpecificFinderView();
		string text = null;
		NamedPropertyDictionary properties = second.GetProperties();
		if (properties.ContainsKey("Title"))
		{
			text = (string)properties["Title"];
		}
		string text2 = null;
		if (bizDataField != null)
		{
			text2 = bizDataField.BdcFieldName;
		}
		string[] array = LoadFieldsSelection(bizDataField);
		SortedList sortedList = new SortedList();
		foreach (Field field in specificFinderView.Fields)
		{
			sortedList.Add(GetFieldDisplayName(field), field.Name);
		}
		checked
		{
			foreach (DictionaryEntry item in sortedList)
			{
				string text3 = (string)item.Value;
				string text4 = (string)item.Key;
				PrimaryFieldList.Items.Add(new ListItem(text4, text3));
				if (text3 == text2)
				{
					PrimaryFieldList.SelectedIndex = PrimaryFieldList.Items.Count - 1;
				}
				if (bizDataField == null && text == text3)
				{
					PrimaryFieldList.SelectedIndex = PrimaryFieldList.Items.Count - 1;
				}
				ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(text4), text3);
				listItem.Selected = false;
				string[] array2 = array;
				foreach (string text5 in array2)
				{
					if (text5 == text3)
					{
						listItem.Selected = true;
						break;
					}
				}
				SecondaryFieldsList.Items.Add(listItem);
			}
		}
	}

	private string GetFieldDisplayName(Field field)
	{
		if (field.ContainsLocalizedDisplayName)
		{
			return field.LocalizedDisplayName;
		}
		return field.DefaultDisplayName;
	}

	private void PopulateEntityBox(BusinessDataField bizDataField)
	{
		string text = null;
		string text2 = null;
		if (bizDataField == null)
		{
			return;
		}
		text = bizDataField.EntityName;
		text2 = bizDataField.SystemInstanceName;
		try
		{
			LobSystemInstance lobSystemInstanceByName = ApplicationRegistry.GetLobSystemInstanceByName(text2);
			NamedEntityDictionary entities = lobSystemInstanceByName.GetEntities();
			Entity value = null;
			entities.TryGetValue(text, out value);
			if (value != null && lobSystemInstanceByName != null)
			{
				Pair<LobSystemInstance, Entity> pickedValue = new Pair<LobSystemInstance, Entity>(lobSystemInstanceByName, value);
				EntityPicker.PickedValue = pickedValue;
			}
		}
		catch (MetadataObjectNotFoundException)
		{
		}
	}

	protected void EntityTypeChanged(object sender, EventArgs e)
	{
		try
		{
			PopulateFieldLists(null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(925989424u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception thrown while switching entities in BusinessDataFieldEditor " + ex.ToString());
			ErrorLabel.Text = SPHttpUtility.NoEncode(BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, execution: false));
			DisableControls();
		}
		Page.SetFocus(PrimaryFieldList);
	}
}
