using System;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FC6 RID: 12230
	internal class WebPartToolPartAppearance : WebPartToolPart.WebPartToolPartCategory
	{
		// Token: 0x0601D9A2 RID: 121250 RVA: 0x00A335F0 File Offset: 0x00A317F0
		public WebPartToolPartAppearance(WebPartToolPart webPartToolPart, WebPart targetWebPart, string id)
			: base(webPartToolPart, targetWebPart, id)
		{
		}

		// Token: 0x0601D9A3 RID: 121251 RVA: 0x00A335FC File Offset: 0x00A317FC
		protected override bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
		{
			SPWebPartManager spwebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
			switch (prop)
			{
			case WebPartToolPart.Properties.FrameState:
				break;
			case WebPartToolPart.Properties.Height:
			case WebPartToolPart.Properties.Width:
				if (spwebPartManager != null && spwebPartManager.GetPermissions(this._targetWebPart) == Permissions.PersonalProperties && !SPWebPartManager.GetAllowLayoutChange(this._targetWebPart))
				{
					return true;
				}
				goto IL_006E;
			default:
				if (prop != WebPartToolPart.Properties.ChromeState)
				{
					goto IL_006E;
				}
				break;
			}
			if (!this._targetWebPart.AllowMinimize && spwebPartManager != null && spwebPartManager.GetPermissions(this._targetWebPart) == Permissions.PersonalProperties)
			{
				return true;
			}
			IL_006E:
			return base.ShouldHideRow(prop, propName);
		}

		// Token: 0x0601D9A4 RID: 121252 RVA: 0x00A33680 File Offset: 0x00A31880
		private void AddChromeTypeRow(WebPartToolPart.Properties prop, string propertyName)
		{
			List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
			string text = PartChromeType.Default.ToString();
			string text2 = PartChromeType.None.ToString();
			string text3 = PartChromeType.TitleAndBorder.ToString();
			string text4 = PartChromeType.TitleOnly.ToString();
			string text5 = PartChromeType.BorderOnly.ToString();
			SPEditorPartChoicePropertyItem speditorPartChoicePropertyItem = new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeDefault"), text);
			list.Add(speditorPartChoicePropertyItem);
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeNoFrame"), text2));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeTitleAndBorder"), text3));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeTitleOnly"), text4));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeBorderOnly"), text5));
			ExtendedPropertyInfo extendedPropertyInfo;
			if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out extendedPropertyInfo))
			{
				SPEditorPartChoiceProperty speditorPartChoiceProperty = new SPEditorPartChoiceProperty(propertyName, WebPartPageResource.GetString("FriendlyChromeType"), extendedPropertyInfo.RequiresDesignerPermission, list.ToArray());
				speditorPartChoiceProperty.Description = WebPartPageResource.GetString("ChromeType");
				this.chromeTypeRow = new EnumPropertyRow(speditorPartChoiceProperty);
				base.AddRow(speditorPartChoiceProperty, extendedPropertyInfo, this.chromeTypeRow, prop);
			}
		}

		// Token: 0x0601D9A5 RID: 121253 RVA: 0x00A337A8 File Offset: 0x00A319A8
		private void AddChromeStateRow(WebPartToolPart.Properties prop, string propertyName)
		{
			List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeStateMinimized"), PartChromeState.Minimized.ToString()));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeStateNormal"), PartChromeState.Normal.ToString()));
			ExtendedPropertyInfo extendedPropertyInfo;
			if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out extendedPropertyInfo))
			{
				SPEditorPartChoiceProperty speditorPartChoiceProperty = new SPEditorPartChoiceProperty(propertyName, WebPartPageResource.GetString("FriendlyChromeState"), extendedPropertyInfo.RequiresDesignerPermission, list.ToArray());
				speditorPartChoiceProperty.Description = WebPartPageResource.GetString("ChromeState");
				if (speditorPartChoiceProperty != null)
				{
					this.chromeStateRow = new EnumPropertyRow(speditorPartChoiceProperty, true);
					this.chromeStateRow.Attributes["layoutID"] = "ChromeState";
					base.AddRow(speditorPartChoiceProperty, extendedPropertyInfo, this.chromeStateRow, prop);
				}
			}
		}

		// Token: 0x0601D9A6 RID: 121254 RVA: 0x00A33878 File Offset: 0x00A31A78
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.titleRow = base.CreateAddRow(WebPartToolPart.Properties.Title, "Title", WebPartPageResource.GetString("FriendlyTitle"), WebPartPageResource.GetString("Title"));
			ExtendedPropertyInfo extendedPropertyInfo;
			if (!base.BasicallyHidden(WebPartToolPart.Properties.Height, "Height") && base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("Height", out extendedPropertyInfo))
			{
				SPEditorPartStringProperty speditorPartStringProperty = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, WebPartPageResource.GetString("FriendlyHeight"), null);
				speditorPartStringProperty.Description = WebPartPageResource.GetString("Height");
				this.heightRow = new DimensionPropertyRow(speditorPartStringProperty, WebPartPageResource.GetString("FixedHeightPropertyQuery"), WebPartPageResource.GetString("FixedHeightNoCaption"));
				this.heightRow.Attributes["layoutID"] = "Height";
				base.AddRow(speditorPartStringProperty, extendedPropertyInfo, this.heightRow, WebPartToolPart.Properties.Height);
			}
			if (!base.BasicallyHidden(WebPartToolPart.Properties.Width, "Width") && base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("Width", out extendedPropertyInfo))
			{
				SPEditorPartStringProperty speditorPartStringProperty2 = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, WebPartPageResource.GetString("FriendlyWidth"), null);
				speditorPartStringProperty2.Description = WebPartPageResource.GetString("Width");
				this.widthRow = new DimensionPropertyRow(speditorPartStringProperty2, WebPartPageResource.GetString("FixedWidthPropertyQuery"), WebPartPageResource.GetString("FixedWidthNoCaption"));
				this.widthRow.Attributes["layoutID"] = "Width";
				base.AddRow(speditorPartStringProperty2, extendedPropertyInfo, this.widthRow, WebPartToolPart.Properties.Width);
			}
			WebPartToolPart.Properties properties = WebPartToolPart.Properties.ChromeState;
			string text = "ChromeState";
			if (!base.BasicallyHidden(properties, text))
			{
				this.AddChromeStateRow(properties, text);
			}
			properties = WebPartToolPart.Properties.ChromeType;
			text = "ChromeType";
			if (!base.BasicallyHidden(properties, text))
			{
				this.AddChromeTypeRow(properties, text);
			}
			base.SyncUI();
			base.ChildControlsCreated = true;
		}

		// Token: 0x04018C4B RID: 101451
		private PropertySheetRow heightRow;

		// Token: 0x04018C4C RID: 101452
		private PropertySheetRow widthRow;

		// Token: 0x04018C4D RID: 101453
		private PropertySheetRow titleRow;

		// Token: 0x04018C4E RID: 101454
		private PropertySheetRow chromeStateRow;

		// Token: 0x04018C4F RID: 101455
		private PropertySheetRow chromeTypeRow;
	}
}
