using System;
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

internal class BusinessDataActionsToolPart : BusinessDataToolPart
{
	private const string STYLEDROPDOWNID = "style";

	private const int MaxTextBoxLen = 50;

	private const int MaxActionNameLen = 20;

	public static string ToolpartQualifier = "BdcActionToolPart";

	public static string SelectedActionsField = ToolpartQualifier + "SelectedActions";

	public static string SelectedFieldsField = ToolpartQualifier + "SelectedFields";

	protected Button editActionsButton;

	protected CheckBox displayNewActions;

	protected DropDownListLoc styleDropDownlist;

	private Label chooseActionsLabel;

	private IList<string> selectedActions;

	private bool hasParameterizedActions;

	protected override string TitleFormatString => StringResourceManager.GetString((LocStringId)6296);

	public BusinessDataActionsToolPart()
	{
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)6191);
	}

	public override void ApplyChanges()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			base.ApplyChanges();
			if (associatedWebPart.BdcEntity != null)
			{
				SaveStyle();
				SaveActions();
				SaveItem();
				((BusinessDataActionsWebPart)associatedWebPart).HasParameterizedActions = hasParameterizedActions;
			}
		}
		catch (Exception ex)
		{
			BusinessDataToolPart.LogException(ex, "ApplyChanges");
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)6156));
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			base.OnLoad(e);
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedActionsField, (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value))
			{
				StringReader input = new StringReader(value);
				using XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
				{
					XmlResolver = null
				});
				selectedActions = (IList<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader);
			}
			else
			{
				selectedActions = ((BusinessDataActionsWebPart)associatedWebPart).DisplayedActions;
			}
			if (entityPicker != null)
			{
				DisplayPickerOrConnectionMessage();
			}
		}
		catch (Exception ex)
		{
			BusinessDataToolPart.LogException(ex, "OnLoad");
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			DisplayPickerOrConnectionMessage();
			IEntity entity = GetEntity();
			editActionsButton.Enabled = entity != null;
			if (entity != null)
			{
				AddPickerOnClick(editActionsButton, SelectedActionsField, "Action", null);
				if (string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedActionsField, (SPRequestParameterSource)1)) && (selectedActions == null || selectedActions.Count == 0))
				{
					selectedActions = GetAllActionsForEntity(entity);
				}
				XmlSerializer xmlSerializer = new XmlSerializer(selectedActions.GetType());
				StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				xmlSerializer.Serialize(stringWriter, selectedActions);
				SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, SelectedActionsField, stringWriter.ToString());
			}
			base.OnPreRender(e);
		}
		catch (Exception ex)
		{
			BusinessDataToolPart.LogException(ex, "OnPreRender");
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0031: Expected O, but got Unknown
		//IL_003f: Expected O, but got Unknown
		try
		{
			associatedWebPart = (BusinessDataActionsWebPart)(object)((ToolPart)this).ParentToolPane.SelectedWebPart;
			base.CreateChildControls();
			AddItemPicker();
			AddActionsPicker();
			AddStyleOption();
		}
		catch (MetadataObjectNotFoundException ex)
		{
			MetadataObjectNotFoundException ex2 = ex;
			BusinessDataToolPart.LogException((Exception)(object)ex2, "CreateChildControls");
		}
		catch (MetadataException ex3)
		{
			MetadataException ex4 = ex3;
			BusinessDataToolPart.LogException((Exception)(object)ex4, "CreateChildControls");
		}
	}

	protected override string GetItemId()
	{
		BusinessDataActionsWebPart businessDataActionsWebPart = (BusinessDataActionsWebPart)associatedWebPart;
		return businessDataActionsWebPart.ItemID;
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
		displayNewActions.Checked = ((BusinessDataActionsWebPart)associatedWebPart).DisplayNewActions;
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6117), null, true, chooseActionsLabel, editActionsButton, displayNewActions);
		chooseActionsLabel.AssociatedControlID = editActionsButton.ID;
	}

	private void AddStyleOption()
	{
		styleDropDownlist = new DropDownListLoc();
		styleDropDownlist.ID = "style";
		styleDropDownlist.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6206)));
		styleDropDownlist.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6207)));
		styleDropDownlist.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)6208)));
		styleDropDownlist.SelectedIndex = (int)((BusinessDataActionsWebPart)associatedWebPart).DisplayStyle;
		AddToolPaneControl(StringResourceManager.GetString((LocStringId)6205), null, true, styleDropDownlist);
	}

	private void SaveStyle()
	{
		((BusinessDataActionsWebPart)associatedWebPart).DisplayStyle = (StyleType)styleDropDownlist.SelectedIndex;
	}

	private void SaveActions()
	{
		BusinessDataActionsWebPart businessDataActionsWebPart = (BusinessDataActionsWebPart)associatedWebPart;
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, SelectedActionsField, (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value))
		{
			StringReader textReader = new StringReader(value);
			businessDataActionsWebPart.SelectedActions = (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(textReader);
		}
		else
		{
			businessDataActionsWebPart.SelectedActions.Clear();
		}
		businessDataActionsWebPart.DisplayNewActions = displayNewActions.Checked;
		businessDataActionsWebPart.DeselectedActions.Clear();
		INamedActionDictionary actions = ((IDataClass)GetEntity()).GetActions();
		foreach (IAction value2 in ((IReadOnlyDictionary<string, IAction>)(object)actions).Values)
		{
			if (businessDataActionsWebPart.SelectedActions.Contains(((IMetadataStruct)value2).Name))
			{
				if (!hasParameterizedActions && ((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)value2.GetActionParameters()).Count > 0)
				{
					hasParameterizedActions = true;
				}
			}
			else
			{
				businessDataActionsWebPart.DeselectedActions.Add(((IMetadataStruct)value2).Name);
			}
		}
	}

	private void SaveItem()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		BusinessDataActionsWebPart businessDataActionsWebPart = (BusinessDataActionsWebPart)associatedWebPart;
		((EntityEditor)itemPicker).Validate();
		if (((EntityEditor)itemPicker).Entities.Count > 0)
		{
			PickerEntity val = (PickerEntity)((EntityEditor)itemPicker).Entities[0];
			if (val.IsResolved && val.EntityData != null)
			{
				ULS.SendTraceTag(925989480u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "BusinessDataActionsToolPart::SaveItem setting key to " + val.Key);
				businessDataActionsWebPart.ItemID = val.Key;
			}
			else
			{
				businessDataActionsWebPart.ItemID = null;
			}
		}
		else
		{
			businessDataActionsWebPart.ItemID = null;
		}
	}

	protected override void OnEntityChanged(object sender, EventArgs e)
	{
		base.OnEntityChanged(sender, e);
		IEntity entity = GetEntity();
		selectedActions = GetAllActionsForEntity(entity);
		XmlSerializer xmlSerializer = new XmlSerializer(selectedActions.GetType());
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		xmlSerializer.Serialize(stringWriter, selectedActions);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, SelectedActionsField, stringWriter.ToString());
	}

	private static IList<string> GetAllActionsForEntity(IEntity entity)
	{
		IList<string> list = new List<string>();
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
}
