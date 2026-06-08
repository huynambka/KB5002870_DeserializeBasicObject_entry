using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FC5 RID: 12229
	internal class WebPartToolPartAdvanced : WebPartToolPart.WebPartToolPartCategory
	{
		// Token: 0x0601D99E RID: 121246 RVA: 0x00A33004 File Offset: 0x00A31204
		public WebPartToolPartAdvanced(WebPartToolPart webPartToolPart, WebPart targetWebPart, string id)
			: base(webPartToolPart, targetWebPart, id)
		{
		}

		// Token: 0x0601D99F RID: 121247 RVA: 0x00A33010 File Offset: 0x00A31210
		protected override bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
		{
			return (prop == WebPartToolPart.Properties.IsIncluded && !base.InCustomToolPane) || base.ShouldHideRow(prop, propName);
		}

		// Token: 0x0601D9A0 RID: 121248 RVA: 0x00A33038 File Offset: 0x00A31238
		private void AddHardcodedButtonAndRow(WebPartToolPart.Properties prop, string propertyName)
		{
			NonSubmitButton nonSubmitButton = new NonSubmitButton();
			nonSubmitButton.CssClass = "UserButton";
			nonSubmitButton.Text = SPWebPartManager.RuntimeFilterStrings[2].ToString();
			ExtendedPropertyInfo extendedPropertyInfo;
			if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out extendedPropertyInfo))
			{
				SPEditorPartStringProperty speditorPartStringProperty = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, SPWebPartManager.RuntimeFilterStrings[0].ToString(), null);
				if (speditorPartStringProperty != null)
				{
					speditorPartStringProperty.Description = SPWebPartManager.RuntimeFilterStrings[1].ToString();
					string text = SPHttpUtility.HtmlEncode(SPWebPartManager.RuntimeFilterStrings[3].ToString());
					this.isIncludedFilterRow_builder = new ManualBuilderOnlyPropertyRow(speditorPartStringProperty, nonSubmitButton, text);
					base.AddRow(speditorPartStringProperty, extendedPropertyInfo, this.isIncludedFilterRow_builder, prop);
				}
			}
		}

		// Token: 0x0601D9A1 RID: 121249 RVA: 0x00A330F4 File Offset: 0x00A312F4
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			SPWebPartManager spwebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
			if (!base.InCustomToolPane || (spwebPartManager != null && spwebPartManager.GetZoneID(this._targetWebPart) != null))
			{
				this.allowMinimizeRow = base.CreateAddRow(WebPartToolPart.Properties.AllowMinimize, "AllowMinimize", WebPartPageResource.GetString("FriendlyAllowMinimize"), WebPartPageResource.GetString("AllowMinimize"));
				this.allowCloseRow = base.CreateAddRow(WebPartToolPart.Properties.AllowClose, "AllowClose", WebPartPageResource.GetString("FriendlyAllowClose"), WebPartPageResource.GetString("AllowClose"));
				this.allowHideRow = base.CreateAddRow(WebPartToolPart.Properties.AllowHide, "AllowHide", WebPartPageResource.GetString("FriendlyAllowHide"), WebPartPageResource.GetString("AllowHide"));
				this.allowZoneChangeRow = base.CreateAddRow(WebPartToolPart.Properties.AllowZoneChange, "AllowZoneChange", WebPartPageResource.GetString("FriendlyAllowZoneChange"), WebPartPageResource.GetString("AllowZoneChange"));
				this.allowConnectRow = base.CreateAddRow(WebPartToolPart.Properties.AllowConnect, "AllowConnect", WebPartPageResource.GetString("FriendlyAllowConnect"), WebPartPageResource.GetString("AllowConnect"));
				this.allowEditRow = base.CreateAddRow(WebPartToolPart.Properties.AllowEdit, "AllowEdit", WebPartPageResource.GetString("FriendlyAllowEdit"), WebPartPageResource.GetString("AllowEdit"));
			}
			if (!base.BasicallyHidden(WebPartToolPart.Properties.ExportMode, "ExportMode"))
			{
				List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
				if (SPWebPartManager.GetEffectiveWebPartType(this._targetWebPart.GetType(), SerializationTarget.Export) == EffectiveWebPartType.AspNet)
				{
					list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("ExportMode_None"), WebPartExportMode.None.ToString()));
				}
				list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("ExportMode_NonSensitiveData"), WebPartExportMode.NonSensitiveData.ToString()));
				list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("ExportMode_All"), WebPartExportMode.All.ToString()));
				ExtendedPropertyInfo extendedPropertyInfo;
				if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("ExportMode", out extendedPropertyInfo))
				{
					SPEditorPartChoiceProperty speditorPartChoiceProperty = (SPEditorPartChoiceProperty)PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, WebPartPageResource.GetString("FriendlyExportMode"), list.ToArray());
					if (speditorPartChoiceProperty != null)
					{
						speditorPartChoiceProperty.Description = WebPartPageResource.GetString("ExportMode");
						this.exportModeRow = new EnumPropertyRow(speditorPartChoiceProperty);
						base.AddRow(speditorPartChoiceProperty, extendedPropertyInfo, this.exportModeRow, WebPartToolPart.Properties.ExportMode);
					}
				}
			}
			this.titleUrlRow = base.CreateAddUrlLinkRow(WebPartToolPart.Properties.TitleUrl, "TitleUrl", WebPartPageResource.GetString("FriendlyTitleUrl"), WebPartPageResource.GetString("TitleUrl"));
			this.descriptionRow = base.CreateAddRow(WebPartToolPart.Properties.Description, "Description", WebPartPageResource.GetString("FriendlyDescription"), WebPartPageResource.GetString("Description"));
			this.helpUrlRow = base.CreateAddUrlLinkRow(WebPartToolPart.Properties.HelpUrl, "HelpUrl", WebPartPageResource.GetString("FriendlyHelpUrl"), WebPartPageResource.GetString("HelpLink"));
			if (!base.BasicallyHidden(WebPartToolPart.Properties.HelpMode, "HelpMode"))
			{
				List<SPEditorPartChoicePropertyItem> list2 = new List<SPEditorPartChoicePropertyItem>();
				list2.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("Modal"), WebPartHelpMode.Modal.ToString()));
				list2.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("Modeless"), WebPartHelpMode.Modeless.ToString()));
				list2.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("Navigate"), WebPartHelpMode.Navigate.ToString()));
				ExtendedPropertyInfo extendedPropertyInfo;
				if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("HelpMode", out extendedPropertyInfo))
				{
					SPEditorPartChoiceProperty speditorPartChoiceProperty2 = (SPEditorPartChoiceProperty)PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, WebPartPageResource.GetString("FriendlyHelpMode"), list2.ToArray());
					if (speditorPartChoiceProperty2 != null)
					{
						speditorPartChoiceProperty2.Description = WebPartPageResource.GetString("HelpMode");
						this.helpModeRow = new EnumPropertyRow(speditorPartChoiceProperty2);
						base.AddRow(speditorPartChoiceProperty2, extendedPropertyInfo, this.helpModeRow, WebPartToolPart.Properties.HelpMode);
					}
				}
			}
			this.catalogIconImageUrlRow = base.CreateAddUrlLinkRow(WebPartToolPart.Properties.CatalogIconImageUrl, "CatalogIconImageUrl", WebPartPageResource.GetString("FriendlyCatalogIconImageUrl"), WebPartPageResource.GetString("CatalogIconImageUrl"));
			this.titleIconImageUrlRow = base.CreateAddUrlLinkRow(WebPartToolPart.Properties.TitleIconImageUrl, "TitleIconImageUrl", WebPartPageResource.GetString("FriendlyTitleIconImageUrl"), WebPartPageResource.GetString("TitleIconImageUrl"));
			this.importErrorMessageRow = base.CreateAddRow(WebPartToolPart.Properties.ImportErrorMessage, "ImportErrorMessage", WebPartPageResource.GetString("FriendlyImportErrorMessage"), WebPartPageResource.GetString("ImportErrorMessage"));
			WebPartToolPart.Properties properties = WebPartToolPart.Properties.AuthorizationFilter;
			string text = "AuthorizationFilter";
			if (!base.BasicallyHidden(properties, text) && SPWebPartManager.RuntimeFilter != null && (base.InCustomToolPane || SPWebPartManager.RuntimeFilter.IsFilterActive()))
			{
				if (SPWebPartManager.RuntimeFilter is IRuntimeFilter2)
				{
					IToolPaneControl toolPaneControl = ((IRuntimeFilter2)SPWebPartManager.RuntimeFilter).GetToolPaneControl();
					if (toolPaneControl == null || !(toolPaneControl is WebControl))
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("IToolPaneControlNotAWebControl"));
					}
					ExtendedPropertyInfo extendedPropertyInfo;
					if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(text, out extendedPropertyInfo))
					{
						SPEditorPartStringProperty speditorPartStringProperty = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, SPWebPartManager.RuntimeFilterStrings[0].ToString(), null);
						if (speditorPartStringProperty != null)
						{
							this.isIncludedFilterRow_iToolPaneControl = new ManualIToolPaneControlPropertyRow(speditorPartStringProperty, (WebControl)toolPaneControl);
							base.AddRow(speditorPartStringProperty, extendedPropertyInfo, this.isIncludedFilterRow_iToolPaneControl, properties);
						}
					}
				}
				else if (SPWebPartManager.IsIE50UpRender(this.Context))
				{
					this.AddHardcodedButtonAndRow(properties, text);
				}
			}
			base.SyncUI();
			base.ChildControlsCreated = true;
		}

		// Token: 0x04018C3B RID: 101435
		private PropertySheetRow allowMinimizeRow;

		// Token: 0x04018C3C RID: 101436
		private PropertySheetRow allowCloseRow;

		// Token: 0x04018C3D RID: 101437
		private PropertySheetRow allowZoneChangeRow;

		// Token: 0x04018C3E RID: 101438
		private PropertySheetRow allowConnectRow;

		// Token: 0x04018C3F RID: 101439
		private PropertySheetRow allowEditRow;

		// Token: 0x04018C40 RID: 101440
		private PropertySheetRow allowHideRow;

		// Token: 0x04018C41 RID: 101441
		private PropertySheetRow titleUrlRow;

		// Token: 0x04018C42 RID: 101442
		private PropertySheetRow descriptionRow;

		// Token: 0x04018C43 RID: 101443
		private PropertySheetRow exportModeRow;

		// Token: 0x04018C44 RID: 101444
		private PropertySheetRow helpUrlRow;

		// Token: 0x04018C45 RID: 101445
		private PropertySheetRow helpModeRow;

		// Token: 0x04018C46 RID: 101446
		private PropertySheetRow catalogIconImageUrlRow;

		// Token: 0x04018C47 RID: 101447
		private PropertySheetRow titleIconImageUrlRow;

		// Token: 0x04018C48 RID: 101448
		private PropertySheetRow importErrorMessageRow;

		// Token: 0x04018C49 RID: 101449
		private ManualBuilderOnlyPropertyRow isIncludedFilterRow_builder;

		// Token: 0x04018C4A RID: 101450
		private ManualIToolPaneControlPropertyRow isIncludedFilterRow_iToolPaneControl;
	}
}
