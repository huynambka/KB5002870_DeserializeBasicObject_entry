using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class BusinessDataToolPart : ToolPart
{
	protected const string SHAREDSTYLE = "SharedStyle";

	protected const string LOCALSTYLE = "LocalStyle";

	protected const string VSPickedEntity = "ViewStateForPickedEntity";

	private const string EntityPickerId = "BdtpEntityPicker";

	private const string ItemPickerId = "BdtpItemPicker";

	private const string STYLERADIOBUTTONID = "BdtpStyleRadioButtons";

	private const string userSectionHeadStart = "<div class=\"UserSectionHead\">";

	private const string sectionEnd = "</div>";

	private const string constBr = "<br/>";

	private const string userSectionBodyStart = "<div class=\"UserSectionBody\">";

	private const string userControlGroupStart = "<div class=\"UserControlGroup\">";

	private const string dottedLineStart = "<div style='width:100%' class='UserDottedLine'>";

	protected IEntityWebPart associatedWebPart;

	protected EntityPicker entityPicker;

	protected RadioButtonList styleRadioButtons;

	protected Table toolPaneTable;

	protected CheckBox displayToolBar;

	protected CheckBox displayAnimation;

	protected LiteralControl connectedLabel;

	protected ItemPicker itemPicker;

	protected bool shouldRegenerateView;

	private string oldTitle;

	private IEntity oldEntity;

	private ILobSystemInstance oldSystemInstance;

	private bool toolpaneJustLoaded;

	protected virtual string TitleFormatString => null;

	protected bool ToolpaneJustLoaded => toolpaneJustLoaded;

	public BusinessDataToolPart()
	{
	}

	public override void ApplyChanges()
	{
		((Control)(object)this).EnsureChildControls();
		ILobSystemInstance selectedLobSystemInstance = GetSelectedLobSystemInstance();
		IEntity selectedEntity = GetSelectedEntity();
		string lobSystemInstanceName = associatedWebPart.LobSystemInstanceName;
		string entityName = associatedWebPart.EntityName;
		string entityNamespace = associatedWebPart.EntityNamespace;
		long entityId = associatedWebPart.EntityId;
		string text = ((selectedLobSystemInstance != null) ? ((IMetadataStruct)selectedLobSystemInstance).Name : null);
		string text2 = ((selectedEntity != null) ? ((IMetadataStruct)selectedEntity).Name : null);
		string text3 = ((selectedEntity != null) ? ((IDataClass)selectedEntity).Namespace : null);
		long num = ((selectedEntity != null) ? ((IMetadataStruct)selectedEntity).Id : 0);
		if (!BdcUtility.AreStringsEquivalent(entityName, text2) || !BdcUtility.AreStringsEquivalent(lobSystemInstanceName, text) || !BdcUtility.AreStringsEquivalent(entityNamespace, text3) || entityId != num)
		{
			shouldRegenerateView = true;
			SetTitle(selectedEntity);
			associatedWebPart.EntityName = text2;
			associatedWebPart.EntityNamespace = text3;
			associatedWebPart.LobSystemInstanceName = text;
			associatedWebPart.EntityId = num;
			RemoveConnections();
		}
		if (displayToolBar != null)
		{
			associatedWebPart.ShouldDisplayToolBar = displayToolBar.Checked;
		}
		if (displayAnimation != null)
		{
			associatedWebPart.ShouldDisplayAnimation = displayAnimation.Checked;
		}
	}

	public override void SyncChanges()
	{
		((ToolPart)this).SyncChanges();
		toolpaneJustLoaded = true;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00cd: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		((Control)this).OnLoad(e);
		toolpaneJustLoaded = !((EditorPart)this).WebPartToEdit.UniqueID.Equals(((Control)(object)this).ViewState["EditedWebpartID"]);
		((Control)(object)this).ViewState["EditedWebpartID"] = ((EditorPart)this).WebPartToEdit.UniqueID;
		associatedWebPart = (IEntityWebPart)((EditorPart)this).WebPartToEdit;
		oldTitle = ((Part)(object)((ToolPart)this).ParentToolPane.SelectedWebPart).Title;
		if (!string.IsNullOrEmpty(associatedWebPart.LobSystemInstanceName) && !string.IsNullOrEmpty(associatedWebPart.EntityName) && !string.IsNullOrEmpty(associatedWebPart.EntityNamespace))
		{
			try
			{
				oldSystemInstance = associatedWebPart.LobSystemInstance;
				oldEntity = associatedWebPart.BdcEntity;
			}
			catch (MetadataObjectNotFoundException ex)
			{
				MetadataObjectNotFoundException ex2 = ex;
				ULS.SendTraceTag(947206201u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ((object)ex2).ToString());
			}
		}
		string text = null;
		if (entityPicker != null && !entityPicker.PickedValue.IsEmpty)
		{
			text = ((IMetadataStruct)entityPicker.PickedValue.First).Id + ":" + ((IMetadataStruct)entityPicker.PickedValue.Second).Id;
		}
		if (text != (string)((Control)(object)this).ViewState["ViewStateForPickedEntity"])
		{
			OnEntityChanged(null, null);
		}
	}

	protected override void LoadViewState(object savedState)
	{
		((WebControl)this).LoadViewState(savedState);
	}

	protected override object SaveViewState()
	{
		return ((WebControl)this).SaveViewState();
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		((EditorPart)this).OnPreRender(e);
		if (!entityPicker.PickedValue.IsEmpty)
		{
			((Control)(object)this).ViewState["ViewStateForPickedEntity"] = ((IMetadataStruct)entityPicker.PickedValue.First).Id + ":" + ((IMetadataStruct)entityPicker.PickedValue.Second).Id;
		}
		else
		{
			((Control)(object)this).ViewState["ViewStateForPickedEntity"] = null;
		}
	}

	protected void AddItemPicker()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		itemPicker = new ItemPicker();
		((Control)(object)itemPicker).ID = "BdtpItemPicker";
		((EntityEditor)itemPicker).MultiSelect = false;
		ConfigureItemPicker();
		connectedLabel = new LiteralControl(StringResourceManager.GetString((LocStringId)6186));
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6181), null, false, connectedLabel, (Control)(object)itemPicker);
	}

	protected bool IsConnected()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		bool result = false;
		SPWebPartManager val = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		foreach (SPWebPartConnection item in (CollectionBase)(object)val.SPWebPartConnections)
		{
			SPWebPartConnection val2 = item;
			if (val2.Consumer.Equals(associatedWebPart))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	protected void DisplayPickerOrConnectionMessage()
	{
		if (IsConnected())
		{
			connectedLabel.Visible = true;
			((Control)(object)itemPicker).Visible = false;
		}
		else
		{
			((Control)(object)itemPicker).Visible = true;
			connectedLabel.Visible = false;
			ConfigureItemPicker();
		}
	}

	protected void AddEntityPicker()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		entityPicker = new EntityPicker();
		((Control)(object)entityPicker).ID = "BdtpEntityPicker";
		((EntityEditor)entityPicker).AutoPostBack = true;
		((EntityEditor)entityPicker).MultiSelect = false;
		((EntityEditor)entityPicker).ValidatorEnabled = true;
		AddEntityPickerValidators(entityPicker);
		if (oldSystemInstance != null && oldEntity != null)
		{
			Pair<ILobSystemInstance, IEntity> pickedValue = default(Pair<ILobSystemInstance, IEntity>);
			pickedValue._002Ector(oldSystemInstance, oldEntity);
			if (!pickedValue.IsNullOrEmpty)
			{
				entityPicker.PickedValue = pickedValue;
			}
		}
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6175), null, false, (Control)(object)entityPicker);
	}

	protected void AddStyle()
	{
		((Control)(object)this).Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6176))));
		((Control)(object)this).Controls.Add(new LiteralControl("<br>"));
		((Control)(object)this).Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6177))));
		styleRadioButtons = new RadioButtonList();
		styleRadioButtons.ID = "BdtpStyleRadioButtons";
		styleRadioButtons.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6178), "SharedStyle"));
		styleRadioButtons.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6179), "LocalStyle"));
		if (string.IsNullOrEmpty(associatedWebPart.StyleSheet))
		{
			styleRadioButtons.SelectedIndex = 0;
		}
		else
		{
			styleRadioButtons.SelectedIndex = 1;
		}
		((Control)(object)this).Controls.Add(styleRadioButtons);
		((Control)(object)this).Controls.Add(new LiteralControl("<br>"));
		((Control)(object)this).Controls.Add(new LiteralControl("<br>"));
	}

	protected override void CreateChildControls()
	{
		toolPaneTable = new Table();
		toolPaneTable.CellSpacing = 0;
		toolPaneTable.Attributes.Add("style", "border-width:0px;width:100%;border-collapse:collapse;");
		((Control)(object)this).Controls.Add(toolPaneTable);
		AddEntityPicker();
		((Control)this).CreateChildControls();
	}

	protected void AddDisplayToolBarOption()
	{
		displayToolBar = new CheckBox();
		displayToolBar.Checked = associatedWebPart.ShouldDisplayToolBar;
		displayToolBar.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)6119));
		AddToolPaneControl(null, null, true, displayToolBar);
	}

	protected void AddDisplayAnimationOption()
	{
		displayAnimation = new CheckBox();
		displayAnimation.Checked = associatedWebPart.ShouldDisplayAnimation;
		displayAnimation.Text = SPHttpUtility.NoEncode(StringResourceManager.GetString((LocStringId)6118));
		AddToolPaneControl(null, null, true, displayAnimation);
	}

	protected void AddToolPaneControl(string label, string description, bool useLineBreaks, params Control[] newControls)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		if (label != null)
		{
			tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
			Label label2 = new Label();
			label2.Text = SPHttpUtility.HtmlEncode(label);
			tableCell.Controls.Add(label2);
			tableCell.Controls.Add(new LiteralControl("</div>"));
		}
		tableCell.Controls.Add(new LiteralControl("<div class=\"UserSectionBody\"><div class=\"UserControlGroup\">"));
		if (description != null)
		{
			tableCell.Controls.Add(new LiteralControl(description + "<br/><br/>"));
		}
		checked
		{
			for (int i = 0; i < newControls.Length; i++)
			{
				tableCell.Controls.Add(newControls[i]);
				if (useLineBreaks && i != newControls.Length - 1)
				{
					tableCell.Controls.Add(new LiteralControl("<br/><br/>"));
				}
			}
			tableCell.Controls.Add(new LiteralControl("</div></div>"));
			tableCell.Controls.Add(new LiteralControl("<div style='width:100%' class='UserDottedLine'></div>"));
			tableRow.Cells.Add(tableCell);
			toolPaneTable.Rows.Add(tableRow);
		}
	}

	protected ILobSystemInstance GetSelectedLobSystemInstance()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ILobSystemInstance result = null;
		Pair<ILobSystemInstance, IEntity> pickedValue = entityPicker.PickedValue;
		if (!pickedValue.IsNullOrEmpty)
		{
			result = pickedValue.First;
		}
		return result;
	}

	protected IEntity GetSelectedEntity()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		IEntity result = null;
		Pair<ILobSystemInstance, IEntity> pickedValue = entityPicker.PickedValue;
		if (!pickedValue.IsNullOrEmpty)
		{
			result = pickedValue.Second;
		}
		return result;
	}

	protected IEntity GetEntity()
	{
		return GetSelectedEntity();
	}

	protected virtual IFieldCollection GetViewFields()
	{
		IFieldCollection result = null;
		IEntity entity = GetEntity();
		if (entity != null)
		{
			result = entity.GetDefaultSpecificFinderView().Fields;
		}
		return result;
	}

	protected void AddDataSourceMarkup()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		BusinessDataWebPart businessDataWebPart = (BusinessDataWebPart)associatedWebPart;
		BdcDataSource val = new BdcDataSource();
		SetDataSourceMarkupProperties(val);
		((DataFormWebPart)businessDataWebPart).DataSourcesString = string.Empty;
		((CollectionBase)(object)((DataFormWebPart)businessDataWebPart).DataSources).Clear();
		((DataFormWebPart)businessDataWebPart).DataSources.Add((IDataSource)val);
	}

	protected virtual void SetDataSourceMarkupProperties(BdcDataSource bdcDataSource)
	{
		BusinessDataWebPart businessDataWebPart = (BusinessDataWebPart)associatedWebPart;
		bdcDataSource.LobSystemInstanceName = businessDataWebPart.LobSystemInstanceName;
		bdcDataSource.EntityName = businessDataWebPart.EntityName;
		bdcDataSource.EntityNamespace = businessDataWebPart.EntityNamespace;
	}

	protected void RemoveConnections()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		SPWebPartManager val = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		foreach (SPWebPartConnection item in (CollectionBase)(object)val.SPWebPartConnections)
		{
			SPWebPartConnection val2 = item;
			if (val2.Provider != null && val2.Provider.Equals(associatedWebPart))
			{
				val.SPDisconnectWebParts(val2);
			}
			if (val2.Consumer != null && val2.Consumer.Equals(associatedWebPart))
			{
				val.SPDisconnectWebParts(val2);
			}
		}
	}

	protected void ConfigureItemPicker()
	{
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		ILobSystemInstance selectedLobSystemInstance = GetSelectedLobSystemInstance();
		if (itemPicker == null)
		{
			return;
		}
		((WebControl)(object)itemPicker).Enabled = selectedLobSystemInstance != null;
		if (selectedLobSystemInstance == null)
		{
			return;
		}
		IEntity entity = GetEntity();
		((WebControl)(object)itemPicker).Enabled = entity != null;
		if (entity == null)
		{
			return;
		}
		IFieldCollection fields = entity.GetDefaultSpecificFinderView().Fields;
		string text = null;
		string text2 = null;
		string[] array = new string[((IReadOnlyCollection<IField>)(object)fields).Count];
		string text3 = null;
		INamedPropertyDictionary properties = ((IMetadataObject)entity).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Title"))
		{
			text3 = (string)((IReadOnlyDictionary<string, object>)(object)properties)["Title"];
		}
		for (int i = 0; i < ((IReadOnlyCollection<IField>)(object)fields).Count; i = checked(i + 1))
		{
			if (((IReadOnlyCollection<IField>)(object)fields)[i].TypeDescriptor.ContainsIdentifier)
			{
				text = ((IReadOnlyCollection<IField>)(object)fields)[i].Name;
			}
			if (((IReadOnlyCollection<IField>)(object)fields)[i].Name == text3)
			{
				text2 = ((IReadOnlyCollection<IField>)(object)fields)[i].Name;
			}
			array[i] = ((IReadOnlyCollection<IField>)(object)fields)[i].Name;
		}
		ItemPickerExtendedData val = new ItemPickerExtendedData();
		val.PrimaryColumnName = ((!string.IsNullOrEmpty(text2)) ? text2 : text);
		val.SystemInstanceName = ((IMetadataStruct)selectedLobSystemInstance).Name;
		val.EntityName = ((IMetadataStruct)entity).Name;
		val.EntityNamespace = ((IDataClass)entity).Namespace;
		val.FillDefaultSecondaryColumns = true;
		itemPicker.ExtendedData = val;
		string itemId = GetItemId();
		IEntity bdcEntity = associatedWebPart.BdcEntity;
		ULS.SendTraceTag(925989497u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataToolPart::ConfigureItemPicker Selected entity count = " + ((EntityEditor)itemPicker).Entities.Count);
		((EntityEditor)itemPicker).Validate();
		if (!ToolpaneJustLoaded || ((EntityEditor)itemPicker).Entities.Count != 0)
		{
			return;
		}
		if (!string.IsNullOrEmpty(itemId) && bdcEntity != null && ((IMetadataStruct)entity).Name == ((IMetadataStruct)bdcEntity).Name && ((IDataClass)entity).Namespace == ((IDataClass)bdcEntity).Namespace)
		{
			IEntityInstance val2 = null;
			try
			{
				val2 = BdcUtility.FindEntity(entity, entity.GetDefaultSpecificFinderView().Name, EntityInstanceIdEncoder.DecodeEntityInstanceId(itemId), associatedWebPart.LobSystemInstance);
			}
			catch (Exception ex)
			{
				LogException(ex, "ConfigureItemPicker");
			}
			if (val2 == null)
			{
				return;
			}
			PickerEntity val3 = new PickerEntity();
			val3.Key = itemId;
			if (text3 != null)
			{
				object obj = null;
				try
				{
					obj = ((IFieldValueDictionary)val2)[text3];
				}
				catch
				{
				}
				if (obj != null)
				{
					val3.DisplayText = obj.ToString();
				}
				else
				{
					val3.DisplayText = itemId;
				}
			}
			else
			{
				val3.DisplayText = itemId;
			}
			bool flag = true;
			try
			{
				string[] array2 = array;
				foreach (string text4 in array2)
				{
					val3.EntityData[text4] = ((IFieldValueDictionary)val2)[text4];
				}
			}
			catch (Exception ex2)
			{
				flag = false;
				LogException(ex2, "ConfigureItemPicker");
			}
			if (flag)
			{
				val3.IsResolved = true;
				ArrayList arrayList = new ArrayList();
				arrayList.Add(val3);
				((EntityEditor)itemPicker).UpdateEntities(arrayList);
			}
		}
		else
		{
			((EntityEditor)itemPicker).UpdateEntities(new ArrayList());
		}
	}

	protected bool DoesEntityHaveStreamableFields()
	{
		bool result = false;
		IEntity entity = GetEntity();
		if (entity != null)
		{
			result = ((IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>)(object)((IDataClass)entity).GetMethodInstances((MethodInstanceType)16)).Count > 0;
		}
		return result;
	}

	protected virtual string GetItemId()
	{
		return null;
	}

	protected static void LogException(Exception ex, string methodName)
	{
		ULS.SendTraceTag(929593713u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataActionsToolPart::" + methodName + ":" + ex.ToString());
	}

	protected virtual void AddEntityPickerValidators(EntityPicker entityPicker)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateEntitySecurity));
	}

	protected virtual void OnEntityChanged(object sender, EventArgs e)
	{
	}

	protected void AddPickerOnClick(Button button, string hiddenFieldName, string mode, string optionalParameters)
	{
		if (button != null)
		{
			button.Attributes["onclick"] = GetShowPickerScript(hiddenFieldName, mode, optionalParameters);
		}
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), hiddenFieldName, GetPickerCallBackScript(hiddenFieldName));
	}

	private void SetTitle(IEntity newEntity)
	{
		if (newEntity != null)
		{
			WebPart selectedWebPart = ((ToolPart)this).ParentToolPane.SelectedWebPart;
			string title = ((Part)(object)selectedWebPart).Title;
			if (title == oldTitle && (oldEntity == null || oldTitle == CreateAutoTitle(oldEntity)))
			{
				((Part)(object)selectedWebPart).Title = CreateAutoTitle(newEntity);
			}
		}
	}

	private string CreateAutoTitle(IEntity entity)
	{
		string result = null;
		if (entity != null)
		{
			string localizedName = BdcUtility.GetLocalizedName((IMetadataObject)(object)entity);
			string titleFormatString = TitleFormatString;
			result = ((!string.IsNullOrEmpty(titleFormatString)) ? string.Format(CultureInfo.CurrentCulture, titleFormatString, new object[1] { localizedName }) : localizedName);
		}
		return result;
	}

	private string GetShowPickerScript(string hiddenFieldName, string mode, string optionalParameters)
	{
		IEntity entity = GetEntity();
		if (entity == null)
		{
			return null;
		}
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentCulture, "{0}?Mode={1}&EntityNamespace={2}&EntityName={3}{4}", ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "GenericPicker.aspx"), mode, SPHttpUtility.UrlPathEncode(((IDataClass)entity).Namespace, false, true), SPHttpUtility.UrlPathEncode(((IMetadataStruct)entity).Name, false, true), string.IsNullOrEmpty(optionalParameters) ? "" : optionalParameters));
		return string.Format(CultureInfo.CurrentCulture, "javascript: commonShowModalDialog('{0}', '', Set{1}, {1}); return false", new object[2] { text, hiddenFieldName });
	}

	private static string GetPickerCallBackScript(string hiddenFieldName)
	{
		return string.Format(CultureInfo.CurrentCulture, "\r\n                function Set{0}(retVal)\r\n                {{\r\n                    if(retVal && retVal!=\"undefined\")\r\n                        document.getElementById('{0}').value = retVal;\r\n                }}\r\n                ", new object[1] { hiddenFieldName });
	}
}
