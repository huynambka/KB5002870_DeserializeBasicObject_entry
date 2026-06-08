using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FC7 RID: 12231
	internal class WebPartToolPartLayout : WebPartToolPart.WebPartToolPartCategory
	{
		// Token: 0x0601D9A7 RID: 121255 RVA: 0x00A33A40 File Offset: 0x00A31C40
		public WebPartToolPartLayout(WebPartToolPart webPartToolPart, WebPart targetWebPart, string id)
			: base(webPartToolPart, targetWebPart, id)
		{
			SPWebPartManager spwebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
			this.layoutLockedInPersonalization = spwebPartManager != null && spwebPartManager.GetPermissions(targetWebPart) == Permissions.PersonalProperties && !SPWebPartManager.GetAllowLayoutChange(targetWebPart);
		}

		// Token: 0x0601D9A8 RID: 121256 RVA: 0x00A33A88 File Offset: 0x00A31C88
		private void AddLayoutHandlers(object sender, EventArgs e)
		{
			if (!this._targetWebPart.AllowZoneChange || SPWebPartManager.IsDownLevelRender(this.Context) || base.InCustomToolPane)
			{
				return;
			}
			PropertySheetRow propertySheetRow = sender as PropertySheetRow;
			propertySheetRow.Editor.Attributes["layoutID"] = propertySheetRow.Property.Name;
		}

		// Token: 0x0601D9A9 RID: 121257 RVA: 0x00A33AE0 File Offset: 0x00A31CE0
		protected override bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
		{
			SPWebPartManager spwebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
			if (prop != WebPartToolPart.Properties.ZoneID)
			{
				switch (prop)
				{
				case WebPartToolPart.Properties.Zone:
					break;
				case WebPartToolPart.Properties.Hidden:
					if (this.layoutLockedInPersonalization || !this._targetWebPart.AllowHide)
					{
						return true;
					}
					goto IL_007B;
				default:
					if (prop != WebPartToolPart.Properties.ZoneIndex)
					{
						goto IL_007B;
					}
					if (this.layoutLockedInPersonalization)
					{
						return true;
					}
					goto IL_007B;
				}
			}
			if (!this._targetWebPart.AllowZoneChange && spwebPartManager != null && spwebPartManager.GetPermissions(this._targetWebPart) == Permissions.PersonalProperties)
			{
				return true;
			}
			if (this.layoutLockedInPersonalization)
			{
				return true;
			}
			IL_007B:
			return base.ShouldHideRow(prop, propName);
		}

		// Token: 0x0601D9AA RID: 121258 RVA: 0x00A33B70 File Offset: 0x00A31D70
		private void AddZoneIDRow(SPWebPartManager manager, WebPartToolPart.Properties prop, string propertyName)
		{
			if (this._targetWebPart == null)
			{
				return;
			}
			ExtendedPropertyInfo extendedPropertyInfo;
			if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out extendedPropertyInfo))
			{
				List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
				WebPartZoneCollection webPartZoneCollection = null;
				if (manager != null)
				{
					webPartZoneCollection = manager.Zones;
				}
				if (webPartZoneCollection != null)
				{
					foreach (object obj in webPartZoneCollection)
					{
						WebPartZone webPartZone = (WebPartZone)obj;
						bool flag = WebPartToolPartLayout.ShouldZoneBeInDropDownList(manager, this._targetWebPart, webPartZone);
						if (flag)
						{
							string text = webPartZone.DisplayTitle;
							if (Utility.GetBrowserTier(HttpContext.Current) != 1)
							{
								text = Utility.FakeHTMLEllipsis(webPartZone.DisplayTitle, 30);
							}
							SPEditorPartChoicePropertyItem speditorPartChoicePropertyItem = new SPEditorPartChoicePropertyItem(text, SPHttpUtility.HtmlEncode(webPartZone.ID));
							list.Add(speditorPartChoicePropertyItem);
						}
					}
				}
				SPEditorPartChoiceProperty speditorPartChoiceProperty = new SPEditorPartChoiceProperty(propertyName, WebPartPageResource.GetString("FriendlyZoneID"), extendedPropertyInfo.RequiresDesignerPermission, list.ToArray());
				speditorPartChoiceProperty.Description = WebPartPageResource.GetString("ZoneID");
				this.zoneIDRow = new EnumPropertyRow(speditorPartChoiceProperty);
				this.zoneIDRow.PreRender += this.AddLayoutHandlers;
				base.AddRow(speditorPartChoiceProperty, extendedPropertyInfo, this.zoneIDRow, prop);
			}
		}

		// Token: 0x0601D9AB RID: 121259 RVA: 0x00A33CB4 File Offset: 0x00A31EB4
		internal static bool ShouldZoneBeInDropDownList(SPWebPartManager manager, WebPart targetPart, WebPartZone zone)
		{
			bool flag = true;
			WebPartZone webPartZone = zone as WebPartZone;
			if (webPartZone != null)
			{
				Permissions permissions = ((manager == null) ? Permissions.None : manager.GetPermissions(targetPart));
				if (!webPartZone.AllowLayoutChange || (permissions == Permissions.AllProperties && !webPartZone.AllowCustomization) || (permissions == Permissions.PersonalProperties && !webPartZone.AllowPersonalization))
				{
					flag = false;
				}
			}
			if (zone == targetPart.Zone)
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601D9AC RID: 121260 RVA: 0x00A33D08 File Offset: 0x00A31F08
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			SPWebPartManager spwebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
			WebPartToolPart.Properties properties;
			string text;
			if (base.InCustomToolPane && this._targetWebPart is WebPart && spwebPartManager != null && spwebPartManager.GetZoneID(this._targetWebPart) != null)
			{
				properties = WebPartToolPart.Properties.IsClosed;
				text = "IsClosed";
				this.isClosedRow = base.CreateAddRow(properties, text, WebPartPageResource.GetString("FriendlyIsClosed"), WebPartPageResource.GetString("IsClosed"));
			}
			properties = WebPartToolPart.Properties.Hidden;
			text = "Hidden";
			this.isHiddenRow = base.CreateAddRow(properties, text, WebPartPageResource.GetString("FriendlyHidden"), WebPartPageResource.GetString("Hidden"));
			properties = WebPartToolPart.Properties.DirectionAspNet;
			text = "Direction";
			ExtendedPropertyInfo extendedPropertyInfo;
			if (!base.BasicallyHidden(properties, text) && base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(text, out extendedPropertyInfo))
			{
				List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
				string text2 = ContentDirection.NotSet.ToString();
				string text3 = ContentDirection.LeftToRight.ToString();
				string text4 = ContentDirection.RightToLeft.ToString();
				list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("DirectionAutoDetect"), text2));
				list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("DirectionLeftToRight"), text3));
				list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("DirectionRightToLeft"), text4));
				SPEditorPartChoiceProperty speditorPartChoiceProperty = new SPEditorPartChoiceProperty(text, WebPartPageResource.GetString("FriendlyDir"), extendedPropertyInfo.RequiresDesignerPermission, list.ToArray());
				speditorPartChoiceProperty.Description = WebPartPageResource.GetString("Dir");
				this.directionRow = new EnumPropertyRow(speditorPartChoiceProperty);
				base.AddRow(speditorPartChoiceProperty, extendedPropertyInfo, this.directionRow, properties);
			}
			properties = WebPartToolPart.Properties.Zone;
			text = "Zone";
			if (!base.BasicallyHidden(properties, text) && !base.InCustomToolPane && spwebPartManager != null)
			{
				this.AddZoneIDRow(spwebPartManager, properties, text);
			}
			properties = WebPartToolPart.Properties.ZoneIndex;
			text = "ZoneIndex";
			if (!base.InCustomToolPane && spwebPartManager != null && spwebPartManager.GetZoneID(this._targetWebPart) != null)
			{
				this.zoneIndexRow = base.CreateAddRow(properties, text, WebPartPageResource.GetString("FriendlyZoneIndex"), WebPartPageResource.GetString("ZoneIndex"));
				if (this.zoneIndexRow != null)
				{
					this.zoneIndexRow.PreRender += this.AddLayoutHandlers;
				}
			}
			base.SyncUI();
			base.ChildControlsCreated = true;
		}

		// Token: 0x04018C50 RID: 101456
		private PropertySheetRow directionRow;

		// Token: 0x04018C51 RID: 101457
		private PropertySheetRow zoneIDRow;

		// Token: 0x04018C52 RID: 101458
		private PropertySheetRow zoneIndexRow;

		// Token: 0x04018C53 RID: 101459
		private PropertySheetRow isClosedRow;

		// Token: 0x04018C54 RID: 101460
		private PropertySheetRow isHiddenRow;

		// Token: 0x04018C55 RID: 101461
		private bool layoutLockedInPersonalization;
	}
}
