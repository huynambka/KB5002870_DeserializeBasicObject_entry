using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartToolPartAdvanced : WebPartToolPart.WebPartToolPartCategory
{
	private PropertySheetRow allowMinimizeRow;

	private PropertySheetRow allowCloseRow;

	private PropertySheetRow allowZoneChangeRow;

	private PropertySheetRow allowConnectRow;

	private PropertySheetRow allowEditRow;

	private PropertySheetRow allowHideRow;

	private PropertySheetRow titleUrlRow;

	private PropertySheetRow descriptionRow;

	private PropertySheetRow exportModeRow;

	private PropertySheetRow helpUrlRow;

	private PropertySheetRow helpModeRow;

	private PropertySheetRow catalogIconImageUrlRow;

	private PropertySheetRow titleIconImageUrlRow;

	private PropertySheetRow importErrorMessageRow;

	private ManualBuilderOnlyPropertyRow isIncludedFilterRow_builder;

	private ManualIToolPaneControlPropertyRow isIncludedFilterRow_iToolPaneControl;

	public WebPartToolPartAdvanced(WebPartToolPart webPartToolPart, System.Web.UI.WebControls.WebParts.WebPart targetWebPart, string id)
		: base(webPartToolPart, targetWebPart, id)
	{
	}

	protected override bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
	{
		if (prop == WebPartToolPart.Properties.IsIncluded && !base.InCustomToolPane)
		{
			return true;
		}
		return base.ShouldHideRow(prop, propName);
	}

	private void AddHardcodedButtonAndRow(WebPartToolPart.Properties prop, string propertyName)
	{
		NonSubmitButton nonSubmitButton = new NonSubmitButton();
		nonSubmitButton.CssClass = "UserButton";
		nonSubmitButton.Text = SPWebPartManager.RuntimeFilterStrings[2].ToString();
		if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out var value))
		{
			SPEditorPartStringProperty sPEditorPartStringProperty = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(_targetWebPart, value, useDefaultUI: false, SPWebPartManager.RuntimeFilterStrings[0].ToString(), null);
			if (sPEditorPartStringProperty != null)
			{
				sPEditorPartStringProperty.Description = SPWebPartManager.RuntimeFilterStrings[1].ToString();
				string builderDialogFeatures = SPHttpUtility.HtmlEncode(SPWebPartManager.RuntimeFilterStrings[3].ToString());
				isIncludedFilterRow_builder = new ManualBuilderOnlyPropertyRow(sPEditorPartStringProperty, nonSubmitButton, builderDialogFeatures);
				AddRow(sPEditorPartStringProperty, value, isIncludedFilterRow_builder, prop);
			}
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		SPWebPartManager sPWebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
		if (!base.InCustomToolPane || (sPWebPartManager != null && sPWebPartManager.GetZoneID(_targetWebPart) != null))
		{
			allowMinimizeRow = CreateAddRow(WebPartToolPart.Properties.AllowMinimize, "AllowMinimize", WebPartPageResource.GetString("FriendlyAllowMinimize"), WebPartPageResource.GetString("AllowMinimize"));
			allowCloseRow = CreateAddRow(WebPartToolPart.Properties.AllowClose, "AllowClose", WebPartPageResource.GetString("FriendlyAllowClose"), WebPartPageResource.GetString("AllowClose"));
			allowHideRow = CreateAddRow(WebPartToolPart.Properties.AllowHide, "AllowHide", WebPartPageResource.GetString("FriendlyAllowHide"), WebPartPageResource.GetString("AllowHide"));
			allowZoneChangeRow = CreateAddRow(WebPartToolPart.Properties.AllowZoneChange, "AllowZoneChange", WebPartPageResource.GetString("FriendlyAllowZoneChange"), WebPartPageResource.GetString("AllowZoneChange"));
			allowConnectRow = CreateAddRow(WebPartToolPart.Properties.AllowConnect, "AllowConnect", WebPartPageResource.GetString("FriendlyAllowConnect"), WebPartPageResource.GetString("AllowConnect"));
			allowEditRow = CreateAddRow(WebPartToolPart.Properties.AllowEdit, "AllowEdit", WebPartPageResource.GetString("FriendlyAllowEdit"), WebPartPageResource.GetString("AllowEdit"));
		}
		ExtendedPropertyInfo value;
		if (!BasicallyHidden(WebPartToolPart.Properties.ExportMode, "ExportMode"))
		{
			List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
			if (SPWebPartManager.GetEffectiveWebPartType(_targetWebPart.GetType(), SerializationTarget.Export) == EffectiveWebPartType.AspNet)
			{
				list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("ExportMode_None"), WebPartExportMode.None.ToString()));
			}
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("ExportMode_NonSensitiveData"), WebPartExportMode.NonSensitiveData.ToString()));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("ExportMode_All"), WebPartExportMode.All.ToString()));
			if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("ExportMode", out value))
			{
				SPEditorPartChoiceProperty sPEditorPartChoiceProperty = (SPEditorPartChoiceProperty)PropertySheetProperty.CreatePropertySheetProperty(_targetWebPart, value, useDefaultUI: false, WebPartPageResource.GetString("FriendlyExportMode"), list.ToArray());
				if (sPEditorPartChoiceProperty != null)
				{
					sPEditorPartChoiceProperty.Description = WebPartPageResource.GetString("ExportMode");
					exportModeRow = new EnumPropertyRow(sPEditorPartChoiceProperty);
					AddRow(sPEditorPartChoiceProperty, value, exportModeRow, WebPartToolPart.Properties.ExportMode);
				}
			}
		}
		titleUrlRow = CreateAddUrlLinkRow(WebPartToolPart.Properties.TitleUrl, "TitleUrl", WebPartPageResource.GetString("FriendlyTitleUrl"), WebPartPageResource.GetString("TitleUrl"));
		descriptionRow = CreateAddRow(WebPartToolPart.Properties.Description, "Description", WebPartPageResource.GetString("FriendlyDescription"), WebPartPageResource.GetString("Description"));
		helpUrlRow = CreateAddUrlLinkRow(WebPartToolPart.Properties.HelpUrl, "HelpUrl", WebPartPageResource.GetString("FriendlyHelpUrl"), WebPartPageResource.GetString("HelpLink"));
		if (!BasicallyHidden(WebPartToolPart.Properties.HelpMode, "HelpMode"))
		{
			List<SPEditorPartChoicePropertyItem> list2 = new List<SPEditorPartChoicePropertyItem>();
			list2.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("Modal"), WebPartHelpMode.Modal.ToString()));
			list2.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("Modeless"), WebPartHelpMode.Modeless.ToString()));
			list2.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("Navigate"), WebPartHelpMode.Navigate.ToString()));
			if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("HelpMode", out value))
			{
				SPEditorPartChoiceProperty sPEditorPartChoiceProperty2 = (SPEditorPartChoiceProperty)PropertySheetProperty.CreatePropertySheetProperty(_targetWebPart, value, useDefaultUI: false, WebPartPageResource.GetString("FriendlyHelpMode"), list2.ToArray());
				if (sPEditorPartChoiceProperty2 != null)
				{
					sPEditorPartChoiceProperty2.Description = WebPartPageResource.GetString("HelpMode");
					helpModeRow = new EnumPropertyRow(sPEditorPartChoiceProperty2);
					AddRow(sPEditorPartChoiceProperty2, value, helpModeRow, WebPartToolPart.Properties.HelpMode);
				}
			}
		}
		catalogIconImageUrlRow = CreateAddUrlLinkRow(WebPartToolPart.Properties.CatalogIconImageUrl, "CatalogIconImageUrl", WebPartPageResource.GetString("FriendlyCatalogIconImageUrl"), WebPartPageResource.GetString("CatalogIconImageUrl"));
		titleIconImageUrlRow = CreateAddUrlLinkRow(WebPartToolPart.Properties.TitleIconImageUrl, "TitleIconImageUrl", WebPartPageResource.GetString("FriendlyTitleIconImageUrl"), WebPartPageResource.GetString("TitleIconImageUrl"));
		importErrorMessageRow = CreateAddRow(WebPartToolPart.Properties.ImportErrorMessage, "ImportErrorMessage", WebPartPageResource.GetString("FriendlyImportErrorMessage"), WebPartPageResource.GetString("ImportErrorMessage"));
		WebPartToolPart.Properties prop = WebPartToolPart.Properties.AuthorizationFilter;
		string text = "AuthorizationFilter";
		if (!BasicallyHidden(prop, text) && SPWebPartManager.RuntimeFilter != null && (base.InCustomToolPane || SPWebPartManager.RuntimeFilter.IsFilterActive()))
		{
			if (SPWebPartManager.RuntimeFilter is IRuntimeFilter2)
			{
				IToolPaneControl toolPaneControl = ((IRuntimeFilter2)SPWebPartManager.RuntimeFilter).GetToolPaneControl();
				if (toolPaneControl == null || !(toolPaneControl is WebControl))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("IToolPaneControlNotAWebControl"));
				}
				if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(text, out value))
				{
					SPEditorPartStringProperty sPEditorPartStringProperty = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(_targetWebPart, value, useDefaultUI: false, SPWebPartManager.RuntimeFilterStrings[0].ToString(), null);
					if (sPEditorPartStringProperty != null)
					{
						isIncludedFilterRow_iToolPaneControl = new ManualIToolPaneControlPropertyRow(sPEditorPartStringProperty, (WebControl)toolPaneControl);
						AddRow(sPEditorPartStringProperty, value, isIncludedFilterRow_iToolPaneControl, prop);
					}
				}
			}
			else if (SPWebPartManager.IsIE50UpRender(Context))
			{
				AddHardcodedButtonAndRow(prop, text);
			}
		}
		SyncUI();
		base.ChildControlsCreated = true;
	}
}
