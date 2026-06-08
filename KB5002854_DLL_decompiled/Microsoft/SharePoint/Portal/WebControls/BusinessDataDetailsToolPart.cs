using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BusinessDataDetailsToolPart : BusinessDataToolPart
{
	protected const string FROMQUERY = "FromQuery";

	protected const string FROMTEXTBOX = "FromTextBox";

	private const string ITEMIDTEXTID = "BdtpItemIDTextBox";

	private const string ViewKey = "CurrentView";

	public static string ToolpartQualifier = "BdcToolPart";

	public static string SelectedActionsField = ToolpartQualifier + "SelectedActions";

	public static string SelectedFieldsField = ToolpartQualifier + "SelectedFields";

	protected DropDownList viewsDropDown;

	protected RadioButtonList itemRadioButtons;

	protected TextBoxLoc itemIDTextBox;

	protected Button editFieldsButton;

	protected Button editActionsButton;

	protected CheckBox displayNewActions;

	protected CheckBox shouldDisplayStreamData;

	private IList<string> selectedActions;

	private IList<string> selectedFields;

	private Label chooseFieldsLabel;

	private Label chooseActionsLabel;

	private string CurrentViewName
	{
		get
		{
			string result = string.Empty;
			if (viewsDropDown.SelectedIndex > 0)
			{
				result = viewsDropDown.SelectedValue;
			}
			return result;
		}
	}

	public BusinessDataDetailsToolPart()
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)6185);
	}

	public override void ApplyChanges()
	{
		//IL_0034: Expected O, but got Unknown
		try
		{
			base.ApplyChanges();
			if (associatedWebPart.BdcEntity != null)
			{
				SaveView();
				SaveFields();
				SaveActions();
				SaveItem();
			}
			AddDataSourceMarkup();
		}
		catch (MetadataException ex)
		{
			MetadataException ex2 = ex;
			ULS.SendExceptionTag(930115381u, ULSCat.msoulscat_SPS_BusinessData, (Exception)(object)ex2);
		}
	}

	protected override void CreateChildControls()
	{
		//IL_003d: Expected O, but got Unknown
		//IL_0057: Expected O, but got Unknown
		try
		{
			associatedWebPart = (BusinessDataDetailsWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
			base.CreateChildControls();
			AddViewDropDown();
			AddItemPicker();
			AddDisplayAnimationOption();
			AddFieldsPicker();
			AddActionsPicker();
		}
		catch (MetadataObjectNotFoundException ex)
		{
			MetadataObjectNotFoundException ex2 = ex;
			ULS.SendTraceTag(947206009u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ((object)ex2).ToString());
		}
		catch (MetadataException ex3)
		{
			MetadataException ex4 = ex3;
			ULS.SendTraceTag(947206010u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ((object)ex4).ToString());
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			base.OnLoad(e);
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedFieldsField, (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value))
			{
				StringReader input = new StringReader(value);
				using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
				{
					XmlResolver = null
				});
				selectedFields = (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader);
			}
			else
			{
				selectedFields = ((BusinessDataDetailsWebPart)associatedWebPart).Fields;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedActionsField, (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value2))
			{
				StringReader input2 = new StringReader(value2);
				using XmlReader xmlReader2 = XmlReader.Create(input2, new XmlReaderSettings
				{
					XmlResolver = null
				});
				selectedActions = (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader2);
			}
			else
			{
				selectedActions = ((BusinessDataDetailsWebPart)associatedWebPart).SelectedActions;
			}
			if (entityPicker != null)
			{
				DisplayPickerOrConnectionMessage();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930115384u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataDetailsToolPart::OnLoad:" + ex.ToString());
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			DisplayPickerOrConnectionMessage();
			PopulateViewDropdown();
			shouldDisplayStreamData.Visible = DoesEntityHaveStreamableFields();
			IEntity entity = GetEntity();
			editActionsButton.Enabled = entity != null;
			editFieldsButton.Enabled = entity != null;
			if (entity != null)
			{
				AddPickerOnClick(editActionsButton, SelectedActionsField, "Action", null);
				string optionalParameters = null;
				if (viewsDropDown.SelectedIndex > 0)
				{
					optionalParameters = "&View=" + viewsDropDown.SelectedValue;
				}
				AddPickerOnClick(editFieldsButton, SelectedFieldsField, "Field", optionalParameters);
				if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedFieldsField, (SPRequestParameterSource)1)) && (selectedFields == null || selectedFields.Count == 0))
				{
					selectedFields = GetDefaultFields();
					if (selectedFields == null)
					{
						selectedFields = new List<string>();
					}
				}
				if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedActionsField, (SPRequestParameterSource)1)) && (selectedActions == null || selectedActions.Count == 0))
				{
					selectedActions = GetAllActionsForEntity(entity);
				}
				XmlSerializer xmlSerializer = new XmlSerializer(selectedActions.GetType());
				StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				xmlSerializer.Serialize(stringWriter, selectedActions);
				SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, SelectedActionsField, stringWriter.ToString());
				xmlSerializer = new XmlSerializer(selectedFields.GetType());
				stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				xmlSerializer.Serialize(stringWriter, selectedFields);
				SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, SelectedFieldsField, stringWriter.ToString());
			}
			base.OnPreRender(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(930115385u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataDetailsToolPart::OnPreRender:" + ex.ToString());
		}
	}

	protected override void OnEntityChanged(object sender, EventArgs e)
	{
		base.OnEntityChanged(sender, e);
		IEntity entity = GetEntity();
		selectedActions = GetAllActionsForEntity(entity);
		ResetFields();
		((Control)(object)this).ViewState["CurrentView"] = null;
		XmlSerializer xmlSerializer = new XmlSerializer(selectedActions.GetType());
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		xmlSerializer.Serialize(stringWriter, selectedActions);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, SelectedActionsField, stringWriter.ToString());
	}

	protected void AddFieldsPicker()
	{
		editFieldsButton = new Button();
		editFieldsButton.CssClass = "UserButton";
		editFieldsButton.Text = StringResourceManager.GetString((LocStringId)6111);
		chooseFieldsLabel = new Label();
		chooseFieldsLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6112));
		shouldDisplayStreamData = new CheckBox();
		shouldDisplayStreamData.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)6115));
		shouldDisplayStreamData.Checked = ((BusinessDataDetailsWebPart)associatedWebPart).ShouldDisplayStreamData;
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6114), null, true, chooseFieldsLabel, editFieldsButton, shouldDisplayStreamData);
		chooseFieldsLabel.AssociatedControlID = editFieldsButton.ID;
	}

	protected void AddActionsPicker()
	{
		editActionsButton = new Button();
		editActionsButton.CssClass = "UserButton";
		editActionsButton.Text = StringResourceManager.GetString((LocStringId)6111);
		chooseActionsLabel = new Label();
		chooseActionsLabel.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6113));
		displayNewActions = new CheckBox();
		displayNewActions.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)6110));
		displayNewActions.Checked = ((BusinessDataDetailsWebPart)associatedWebPart).DisplayNewActions;
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6117), null, true, chooseActionsLabel, editActionsButton, displayNewActions);
		chooseActionsLabel.AssociatedControlID = editActionsButton.ID;
	}

	protected void AddItemOption()
	{
		itemIDTextBox = new TextBoxLoc();
		itemIDTextBox.ID = "BdtpItemIDTextBox";
		itemIDTextBox.Text = ((BusinessDataDetailsWebPart)associatedWebPart).ItemID;
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6181), null, true, itemIDTextBox);
	}

	protected override void AddEntityPickerValidators(EntityPicker entityPicker)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		base.AddEntityPickerValidators(entityPicker);
		base.entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateFindSpecificExistence));
	}

	protected override string GetItemId()
	{
		BusinessDataDetailsWebPart businessDataDetailsWebPart = (BusinessDataDetailsWebPart)associatedWebPart;
		return businessDataDetailsWebPart.ItemID;
	}

	protected override IFieldCollection GetViewFields()
	{
		if (string.IsNullOrEmpty(CurrentViewName))
		{
			return GetEntity().GetDefaultSpecificFinderView().Fields;
		}
		return GetEntity().GetSpecificFinderView(CurrentViewName).Fields;
	}

	protected override void SetDataSourceMarkupProperties(BdcDataSource bdcDataSource)
	{
		base.SetDataSourceMarkupProperties(bdcDataSource);
		bdcDataSource.SpecificFinderName = ((BusinessDataDetailsWebPart)associatedWebPart).SpecificFinderName;
		bdcDataSource.Mode = (BdcDataSourceMode)1;
	}

	internal IList<string> GetDefaultFields()
	{
		//IL_005f: Expected O, but got Unknown
		List<string> list = null;
		IEntity entity = GetEntity();
		if (entity != null)
		{
			list = new List<string>();
			try
			{
				IFieldCollection viewFields = GetViewFields();
				foreach (IField item in (IEnumerable<IField>)viewFields)
				{
					if (BdcUtility.ShouldDisplayFieldByDefault(item, "HideInItemWebPartByDefault"))
					{
						list.Add(item.Name);
					}
				}
			}
			catch (MetadataException ex)
			{
				MetadataException ex2 = ex;
				ULS.SendTraceTag(926508651u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataDetailsToolPart.GetDefaultFields: " + ((object)ex2).ToString());
			}
		}
		return list;
	}

	private void SaveView()
	{
		BusinessDataDetailsWebPart businessDataDetailsWebPart = (BusinessDataDetailsWebPart)associatedWebPart;
		if (!shouldRegenerateView)
		{
			shouldRegenerateView = !BdcUtility.AreStringsEquivalent(businessDataDetailsWebPart.SpecificFinderName, CurrentViewName);
		}
		businessDataDetailsWebPart.SpecificFinderName = CurrentViewName;
	}

	private void SaveFields()
	{
		BusinessDataDetailsWebPart businessDataDetailsWebPart = (BusinessDataDetailsWebPart)associatedWebPart;
		IList<string> fields = businessDataDetailsWebPart.Fields;
		List<string> list = null;
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedFieldsField, (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value))
		{
			StringReader input = new StringReader(value);
			using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			});
			list = (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader);
		}
		if (!shouldRegenerateView)
		{
			if (fields == null)
			{
				if (list != null)
				{
					shouldRegenerateView = true;
				}
			}
			else if (list == null)
			{
				shouldRegenerateView = true;
			}
			if (!shouldRegenerateView && fields != null && list != null)
			{
				if (fields.Count != list.Count)
				{
					shouldRegenerateView = true;
				}
				else
				{
					for (int i = 0; i < fields.Count; i = checked(i + 1))
					{
						if (!string.Equals(fields[i], list[i], StringComparison.Ordinal))
						{
							shouldRegenerateView = true;
							break;
						}
					}
				}
			}
		}
		if (!shouldRegenerateView)
		{
			shouldRegenerateView = businessDataDetailsWebPart.ShouldDisplayStreamData != shouldDisplayStreamData.Checked;
		}
		businessDataDetailsWebPart.Fields = list;
		businessDataDetailsWebPart.DeselectedFields.Clear();
		Hashtable hashtable = new Hashtable();
		IFieldCollection viewFields = GetViewFields();
		foreach (IField item2 in (IEnumerable<IField>)viewFields)
		{
			hashtable[item2.Name] = item2;
		}
		foreach (string field in businessDataDetailsWebPart.Fields)
		{
			hashtable.Remove(field);
		}
		foreach (string key in hashtable.Keys)
		{
			businessDataDetailsWebPart.DeselectedFields.Add(key);
		}
		businessDataDetailsWebPart.ShouldDisplayStreamData = shouldDisplayStreamData.Checked;
		if (businessDataDetailsWebPart.Fields == null && !businessDataDetailsWebPart.ShouldDisplayStreamData)
		{
			((DataFormWebPart)businessDataDetailsWebPart).Xsl = null;
		}
		else if (shouldRegenerateView)
		{
			((DataFormWebPart)businessDataDetailsWebPart).Xsl = BusinessDataWebPartXsl.GetDetailsXsl(((DataFormWebPart)businessDataDetailsWebPart).Xsl, businessDataDetailsWebPart, fields);
		}
	}

	private void SaveActions()
	{
		BusinessDataDetailsWebPart businessDataDetailsWebPart = (BusinessDataDetailsWebPart)associatedWebPart;
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedActionsField, (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value))
		{
			StringReader input = new StringReader(value);
			using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			});
			businessDataDetailsWebPart.SelectedActions = (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader);
		}
		else
		{
			businessDataDetailsWebPart.SelectedActions.Clear();
		}
		businessDataDetailsWebPart.DisplayNewActions = displayNewActions.Checked;
		businessDataDetailsWebPart.DeselectedActions.Clear();
		foreach (IAction value2 in ((IReadOnlyDictionary<string, IAction>)(object)((IDataClass)GetEntity()).GetActions()).Values)
		{
			if (!businessDataDetailsWebPart.SelectedActions.Contains(((IMetadataStruct)value2).Name))
			{
				businessDataDetailsWebPart.DeselectedActions.Add(((IMetadataStruct)value2).Name);
			}
		}
	}

	private void SaveItem()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		try
		{
			BusinessDataDetailsWebPart businessDataDetailsWebPart = (BusinessDataDetailsWebPart)associatedWebPart;
			((EntityEditor)itemPicker).Validate();
			if (((EntityEditor)itemPicker).Entities.Count > 0)
			{
				PickerEntity val = (PickerEntity)((EntityEditor)itemPicker).Entities[0];
				if (val.IsResolved && val.EntityData != null)
				{
					businessDataDetailsWebPart.ItemID = val.Key;
				}
				else
				{
					businessDataDetailsWebPart.ItemID = null;
				}
			}
			else
			{
				businessDataDetailsWebPart.ItemID = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(947206008u, ULSCat.msoulscat_SPS_BusinessData, ex);
		}
	}

	private IList<string> GetAllActionsForEntity(IEntity entity)
	{
		List<string> list = new List<string>();
		if (entity != null)
		{
			INamedActionDictionary actions = ((IDataClass)entity).GetActions();
			foreach (IAction value in ((IReadOnlyDictionary<string, IAction>)(object)actions).Values)
			{
				list.Add(((IMetadataStruct)value).Name);
			}
		}
		return list;
	}

	private void AddViewDropDown()
	{
		viewsDropDown = new DropDownList();
		viewsDropDown.AutoPostBack = true;
		viewsDropDown.SelectedIndexChanged += ViewChanged;
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6187), null, true, viewsDropDown);
	}

	private void PopulateViewDropdown()
	{
		viewsDropDown.Items.Clear();
		IEntity entity = GetEntity();
		if (entity == null)
		{
			return;
		}
		string name = entity.GetDefaultSpecificFinderView().Name;
		string localizedName = BdcUtility.GetLocalizedName((IMetadataObject)(object)((IDataClass)entity).GetMethodInstance(name, (MethodInstanceType)2));
		viewsDropDown.Items.Add(new ListItem(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)6188), new object[1] { localizedName }), name));
		INamedMethodInstanceDictionary methodInstances = ((IDataClass)entity).GetMethodInstances((MethodInstanceType)2);
		viewsDropDown.SelectedIndex = 0;
		foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)methodInstances).Values)
		{
			if (!string.Equals(((IMetadataStruct)value).Name, name, StringComparison.Ordinal))
			{
				string localizedName2 = BdcUtility.GetLocalizedName((IMetadataObject)(object)value);
				viewsDropDown.Items.Add(new ListItem(localizedName2, ((IMetadataStruct)value).Name));
				BusinessDataDetailsWebPart businessDataDetailsWebPart = (BusinessDataDetailsWebPart)associatedWebPart;
				if (string.Equals(businessDataDetailsWebPart.SpecificFinderName, ((IMetadataStruct)value).Name, StringComparison.Ordinal))
				{
					viewsDropDown.SelectedIndex = checked(viewsDropDown.Items.Count - 1);
				}
			}
		}
		if (((Control)(object)this).ViewState["CurrentView"] != null)
		{
			viewsDropDown.SelectedValue = (string)((Control)(object)this).ViewState["CurrentView"];
		}
	}

	private void ViewChanged(object sender, EventArgs e)
	{
		ResetFields();
		((Control)(object)this).ViewState["CurrentView"] = viewsDropDown.SelectedValue;
	}

	private void ResetFields()
	{
		selectedFields = GetDefaultFields();
		if (selectedFields == null)
		{
			selectedFields = new List<string>();
		}
		XmlSerializer xmlSerializer = new XmlSerializer(selectedFields.GetType());
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		xmlSerializer.Serialize(stringWriter, selectedFields);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, SelectedFieldsField, stringWriter.ToString());
	}
}
