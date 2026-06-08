using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FC1 RID: 12225
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartToolPart : ToolPart, IPropertySheetPropertiesFilter
	{
		// Token: 0x0601D97E RID: 121214 RVA: 0x00A32608 File Offset: 0x00A30808
		public WebPartToolPart()
		{
			this._helper = new PropertyToolPartHelper(this);
			base.PreRender += this.WebPartToolPartPreRender;
			this.ChromeType = PartChromeType.None;
			this._hiddenItems = new HashSet();
		}

		// Token: 0x1700983C RID: 38972
		// (get) Token: 0x0601D97F RID: 121215 RVA: 0x00A32640 File Offset: 0x00A30840
		private WebPart TargetWebPart
		{
			get
			{
				if (this._targetWebPart == null)
				{
					if (base.ParentToolPane == null || base.ParentToolPane.SelectedAspWebPart == null)
					{
						throw new InvalidOperationException();
					}
					this._targetWebPart = base.ParentToolPane.SelectedAspWebPart;
				}
				return this._targetWebPart;
			}
		}

		// Token: 0x1700983D RID: 38973
		// (get) Token: 0x0601D980 RID: 121216 RVA: 0x00A3267C File Offset: 0x00A3087C
		internal Dictionary<string, ExtendedPropertyInfo> PersonalizablePropertyInfo
		{
			get
			{
				return this.m_personalizablePropertyInfo;
			}
		}

		// Token: 0x0601D981 RID: 121217 RVA: 0x00A32684 File Offset: 0x00A30884
		internal static Hashtable BuildEquivalentProperties()
		{
			return new Hashtable
			{
				{
					WebPartToolPart.Properties.FrameState,
					WebPartToolPart.Properties.ChromeState
				},
				{
					WebPartToolPart.Properties.FrameType,
					WebPartToolPart.Properties.ChromeType
				},
				{
					WebPartToolPart.Properties.Direction,
					WebPartToolPart.Properties.DirectionAspNet
				},
				{
					WebPartToolPart.Properties.ZoneID,
					WebPartToolPart.Properties.Zone
				},
				{
					WebPartToolPart.Properties.PartOrder,
					WebPartToolPart.Properties.ZoneIndex
				},
				{
					WebPartToolPart.Properties.DetailLink,
					WebPartToolPart.Properties.TitleUrl
				},
				{
					WebPartToolPart.Properties.PartImageSmall,
					WebPartToolPart.Properties.TitleIconImageUrl
				},
				{
					WebPartToolPart.Properties.PartImageLarge,
					WebPartToolPart.Properties.CatalogIconImageUrl
				},
				{
					WebPartToolPart.Properties.IsIncluded,
					WebPartToolPart.Properties.IsClosed
				},
				{
					WebPartToolPart.Properties.AllowRemove,
					WebPartToolPart.Properties.AllowClose
				},
				{
					WebPartToolPart.Properties.IsIncludedFilter,
					WebPartToolPart.Properties.AuthorizationFilter
				},
				{
					WebPartToolPart.Properties.ExportControlledProperties,
					WebPartToolPart.Properties.ExportMode
				},
				{
					WebPartToolPart.Properties.MissingAssembly,
					WebPartToolPart.Properties.ImportErrorMessage
				},
				{
					WebPartToolPart.Properties.HelpLink,
					WebPartToolPart.Properties.HelpUrl
				},
				{
					WebPartToolPart.Properties.IsVisible,
					WebPartToolPart.Properties.Hidden
				}
			};
		}

		// Token: 0x0601D982 RID: 121218 RVA: 0x00A327C0 File Offset: 0x00A309C0
		public void Hide(WebPartToolPart.Properties property)
		{
			this._hiddenItems.Add(property);
			if (WebPartToolPart.EquivalentAspNetProperties.Contains(property))
			{
				WebPartToolPart.Properties properties = (WebPartToolPart.Properties)WebPartToolPart.EquivalentAspNetProperties[property];
				if (!this._hiddenItems.Contains(properties))
				{
					this._hiddenItems.Add(properties);
				}
			}
		}

		// Token: 0x0601D983 RID: 121219 RVA: 0x00A3282C File Offset: 0x00A30A2C
		public void Expand(WebPartToolPart.Categories category)
		{
			this._helper.Expand((int)category);
		}

		// Token: 0x0601D984 RID: 121220 RVA: 0x00A3283A File Offset: 0x00A30A3A
		public bool ShouldAddProperty(PropertyInfo pi)
		{
			return pi != null && PropertySheetProperty.DirectlyAccessibleProps.ContainsKey(pi.Name);
		}

		// Token: 0x0601D985 RID: 121221 RVA: 0x00A32857 File Offset: 0x00A30A57
		public bool ShouldMakeExtraChecks()
		{
			return false;
		}

		// Token: 0x0601D986 RID: 121222 RVA: 0x00A3285A File Offset: 0x00A30A5A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void ApplyChanges()
		{
			this._helper.ApplyChanges();
		}

		// Token: 0x0601D987 RID: 121223 RVA: 0x00A32868 File Offset: 0x00A30A68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SyncChanges()
		{
			this._helper.SyncChanges();
			if (this._layoutCategory != null && this._advancedCategory != null && this._appearanceCategory != null)
			{
				this._layoutCategory.SyncUI();
				this._advancedCategory.SyncUI();
				this._appearanceCategory.SyncUI();
			}
		}

		// Token: 0x0601D988 RID: 121224 RVA: 0x00A328B9 File Offset: 0x00A30AB9
		internal void OnPostAddRow(WebPart targetWebPart, SPEditorPartProperty partProperty, ExtendedPropertyInfo propInfo, PropertySheetRow propertySheetRow)
		{
			partProperty.SyncChanges += this.OnSyncChanges;
			partProperty.ApplyChanges += this.OnApply;
			propertySheetRow.SetBuilderData(targetWebPart, propInfo);
		}

		// Token: 0x0601D989 RID: 121225 RVA: 0x00A328E8 File Offset: 0x00A30AE8
		private void OnSyncChanges(SPEditorPartProperty partProperty, SPEditorPartPropertySyncChangesEventArgs syncData)
		{
			ExtendedPropertyInfo extendedPropertyInfo = (ExtendedPropertyInfo)PropertySheetProperty.DirectlyAccessibleProps[partProperty.Name];
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			if (extendedPropertyInfo != null && spwebPartManager != null)
			{
				object propertyValue = PropertySheetProperty.GetPropertyValue(partProperty, spwebPartManager, this.TargetWebPart, extendedPropertyInfo);
				syncData.Value = propertyValue;
				syncData.Enabled = this.IsDirectlyAccessiblePropertyEnabled(spwebPartManager, extendedPropertyInfo);
			}
		}

		// Token: 0x0601D98A RID: 121226 RVA: 0x00A32944 File Offset: 0x00A30B44
		private bool OnApply(SPEditorPartProperty partProperty, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
		{
			ExtendedPropertyInfo extendedPropertyInfo = (ExtendedPropertyInfo)PropertySheetProperty.DirectlyAccessibleProps[partProperty.Name];
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			if (extendedPropertyInfo != null && spwebPartManager != null && this.IsDirectlyAccessiblePropertyEnabled(spwebPartManager, extendedPropertyInfo))
			{
				object value = eventArgs.Value;
				PropertySheetProperty.SetPropertyValue(partProperty, spwebPartManager, this.TargetWebPart, extendedPropertyInfo, value);
			}
			return true;
		}

		// Token: 0x0601D98B RID: 121227 RVA: 0x00A3299C File Offset: 0x00A30B9C
		private bool IsDirectlyAccessiblePropertyEnabled(SPWebPartManager manager, ExtendedPropertyInfo propInfo)
		{
			bool flag = true;
			string name;
			switch (name = propInfo.Name)
			{
			case "ChromeState":
			{
				bool flag2 = !this._targetWebPart.AllowMinimize && manager != null && manager.GetPermissions(this._targetWebPart) == Permissions.AllProperties;
				flag = !flag2;
				break;
			}
			case "AllowEdit":
			{
				bool flag3 = manager.GetPermissions(this._targetWebPart) == Permissions.AllProperties && !SPWebPartManager.GetAllowEditingInPersonalView(this._targetWebPart);
				flag = !flag3;
				break;
			}
			case "AllowHide":
			case "AllowZoneChange":
			case "Hidden":
			case "Height":
			case "IsClosed":
			case "Width":
			case "Zone":
			case "ZoneIndex":
			case "AllowClose":
			{
				bool flag4 = manager.GetPermissions(this._targetWebPart) == Permissions.AllProperties && !SPWebPartManager.GetAllowLayoutChange(this._targetWebPart);
				flag = !flag4;
				string name3;
				if (flag)
				{
					string name2;
					if ((name2 = propInfo.Name) != null)
					{
						if (!(name2 == "AllowClose"))
						{
							if (name2 == "Zone")
							{
								flag = this._targetWebPart.AllowZoneChange || manager.GetPermissions(this._targetWebPart) != Permissions.AllProperties;
							}
						}
						else
						{
							flag = manager.GetZoneID(this._targetWebPart) != "wpz";
						}
					}
				}
				else if ((name3 = propInfo.Name) != null && (name3 == "Width" || name3 == "Height"))
				{
					flag = manager.GetZoneID(this._targetWebPart) == "wpz";
				}
				break;
			}
			}
			return flag;
		}

		// Token: 0x0601D98C RID: 121228 RVA: 0x00A32BD0 File Offset: 0x00A30DD0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this._helper.CreateChildControls();
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			this.m_personalizablePropertyInfo = PropertySheetProperty.GetProperties(this.TargetWebPart, spwebPartManager != null && spwebPartManager.PersonalizationMode, this);
			this._appearanceCategory = new WebPartToolPartAppearance(this, this.TargetWebPart, base.Qualifier + "_AppearanceCategory");
			this._helper.AddTable(this._appearanceCategory);
			this._appearanceCategory.HiddenItems = this._hiddenItems;
			bool flag = this._helper.ShouldExpand(0);
			if (!this._appearanceCategory.Empty)
			{
				this.Controls.Add(new TPPanel(WebPartPageResource.GetString("Appearance"), this._appearanceCategory, flag));
			}
			this._layoutCategory = new WebPartToolPartLayout(this, this.TargetWebPart, base.Qualifier + "_LayoutCategory");
			this._helper.AddTable(this._layoutCategory);
			this._layoutCategory.HiddenItems = this._hiddenItems;
			bool flag2 = this._helper.ShouldExpand(1);
			if (!this._layoutCategory.Empty)
			{
				this.Controls.Add(new TPPanel(WebPartPageResource.GetString("Layout"), this._layoutCategory, flag2));
			}
			this._advancedCategory = new WebPartToolPartAdvanced(this, this.TargetWebPart, base.Qualifier + "_AdvancedCategory");
			this._helper.AddTable(this._advancedCategory);
			this._advancedCategory.HiddenItems = this._hiddenItems;
			bool flag3 = this._helper.ShouldExpand(2);
			if (!this._advancedCategory.Empty)
			{
				this.Controls.Add(new TPPanel(WebPartPageResource.GetString("Advanced"), this._advancedCategory, flag3));
			}
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601D98D RID: 121229 RVA: 0x00A32D98 File Offset: 0x00A30F98
		private void WebPartToolPartPreRender(object sender, EventArgs eventArgs)
		{
			SPWebPartManager spwebPartManager = base.WebPartManager as SPWebPartManager;
			bool flag;
			bool flag2;
			if (spwebPartManager != null)
			{
				flag = spwebPartManager.CustomizationMode;
				flag2 = spwebPartManager.PersonalizationMode;
			}
			else
			{
				flag = false;
				flag2 = false;
			}
			this._helper.PreRender(flag, flag2);
		}

		// Token: 0x04018C00 RID: 101376
		internal static Hashtable EquivalentAspNetProperties = WebPartToolPart.BuildEquivalentProperties();

		// Token: 0x04018C01 RID: 101377
		private WebPart _targetWebPart;

		// Token: 0x04018C02 RID: 101378
		private HashSet _hiddenItems;

		// Token: 0x04018C03 RID: 101379
		private PropertyToolPartHelper _helper;

		// Token: 0x04018C04 RID: 101380
		private WebPartToolPart.WebPartToolPartCategory _layoutCategory;

		// Token: 0x04018C05 RID: 101381
		private WebPartToolPart.WebPartToolPartCategory _advancedCategory;

		// Token: 0x04018C06 RID: 101382
		private WebPartToolPart.WebPartToolPartCategory _appearanceCategory;

		// Token: 0x04018C07 RID: 101383
		private Dictionary<string, ExtendedPropertyInfo> m_personalizablePropertyInfo;

		// Token: 0x02002FC2 RID: 12226
		internal abstract class WebPartToolPartCategory : PropertyGridTable
		{
			// Token: 0x1700983E RID: 38974
			// (get) Token: 0x0601D98F RID: 121231 RVA: 0x00A32DE1 File Offset: 0x00A30FE1
			protected bool InCustomToolPane
			{
				get
				{
					if (!this._inCustomToolPaneChecked)
					{
						this._inCustomToolPane = Utility.CheckForCustomToolpane(this.WebPartToolPart.WebPartManager.Page);
						this._inCustomToolPaneChecked = true;
					}
					return this._inCustomToolPane;
				}
			}

			// Token: 0x1700983F RID: 38975
			// (get) Token: 0x0601D990 RID: 121232 RVA: 0x00A32E13 File Offset: 0x00A31013
			protected WebPartToolPart WebPartToolPart
			{
				get
				{
					return this.m_WebPartToolPart;
				}
			}

			// Token: 0x17009840 RID: 38976
			// (get) Token: 0x0601D991 RID: 121233 RVA: 0x00A32E1B File Offset: 0x00A3101B
			// (set) Token: 0x0601D992 RID: 121234 RVA: 0x00A32E23 File Offset: 0x00A31023
			public HashSet HiddenItems
			{
				get
				{
					return this._hiddenItems;
				}
				set
				{
					this._hiddenItems = value;
				}
			}

			// Token: 0x0601D993 RID: 121235 RVA: 0x00A32E2C File Offset: 0x00A3102C
			protected bool BasicallyHidden(WebPartToolPart.Properties prop, string propName)
			{
				return this.HiddenItems.Contains(prop) || !this.WebPartToolPart.PersonalizablePropertyInfo.ContainsKey(propName);
			}

			// Token: 0x0601D994 RID: 121236 RVA: 0x00A32E57 File Offset: 0x00A31057
			protected virtual bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
			{
				return this.BasicallyHidden(prop, propName);
			}

			// Token: 0x0601D995 RID: 121237 RVA: 0x00A32E64 File Offset: 0x00A31064
			protected PropertySheetRow CreateAddRow(WebPartToolPart.Properties prop, string propName, string labelText, string tooltipText)
			{
				PropertySheetRow propertySheetRow = null;
				ExtendedPropertyInfo extendedPropertyInfo;
				if (this.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propName, out extendedPropertyInfo))
				{
					SPEditorPartProperty speditorPartProperty = PropertySheetProperty.CreatePropertySheetProperty(this._targetWebPart, extendedPropertyInfo, false, labelText, null);
					if (speditorPartProperty != null)
					{
						speditorPartProperty.Description = tooltipText;
						if (!this.BasicallyHidden(prop, propName))
						{
							propertySheetRow = this.AddRow(speditorPartProperty, extendedPropertyInfo, prop);
						}
					}
				}
				return propertySheetRow;
			}

			// Token: 0x0601D996 RID: 121238 RVA: 0x00A32EB8 File Offset: 0x00A310B8
			protected PropertySheetRow CreateAddUrlLinkRow(WebPartToolPart.Properties prop, string propName, string labelText, string tooltipText)
			{
				PropertySheetRow propertySheetRow = this.CreateAddRow(prop, propName, labelText, tooltipText);
				if (propertySheetRow != null)
				{
					propertySheetRow.SetUrlLink = true;
				}
				return propertySheetRow;
			}

			// Token: 0x0601D997 RID: 121239 RVA: 0x00A32EE0 File Offset: 0x00A310E0
			protected PropertySheetRow AddRow(SPEditorPartProperty partProperty, ExtendedPropertyInfo propInfo, WebPartToolPart.Properties prop)
			{
				PropertySheetRow propertySheetRow = base.AddRow(partProperty);
				this._rowToPropEnumHash[propertySheetRow] = prop;
				this.WebPartToolPart.OnPostAddRow(this._targetWebPart, partProperty, propInfo, propertySheetRow);
				return propertySheetRow;
			}

			// Token: 0x0601D998 RID: 121240 RVA: 0x00A32F1C File Offset: 0x00A3111C
			internal void AddRow(SPEditorPartProperty partProperty, ExtendedPropertyInfo propInfo, PropertySheetRow row, WebPartToolPart.Properties prop)
			{
				base.AddRow(row);
				this._rowToPropEnumHash[row] = prop;
				this.WebPartToolPart.OnPostAddRow(this._targetWebPart, partProperty, propInfo, row);
			}

			// Token: 0x0601D999 RID: 121241 RVA: 0x00A32F4C File Offset: 0x00A3114C
			internal new PropertySheetRow AddRow(SPEditorPartProperty partProperty)
			{
				return null;
			}

			// Token: 0x0601D99A RID: 121242 RVA: 0x00A32F4F File Offset: 0x00A3114F
			internal new void AddRow(PropertySheetRow row)
			{
			}

			// Token: 0x0601D99B RID: 121243 RVA: 0x00A32F51 File Offset: 0x00A31151
			public WebPartToolPartCategory(WebPartToolPart webPartToolPart, WebPart targetWebPart, string id)
				: base(targetWebPart, id)
			{
				this.m_WebPartToolPart = webPartToolPart;
			}

			// Token: 0x0601D99C RID: 121244 RVA: 0x00A32F6D File Offset: 0x00A3116D
			public void SyncUI()
			{
				this.ShowHideRows();
			}

			// Token: 0x0601D99D RID: 121245 RVA: 0x00A32F78 File Offset: 0x00A31178
			protected void ShowHideRows()
			{
				foreach (object obj in base.Rows)
				{
					TableRow tableRow = (TableRow)obj;
					if (tableRow is PropertySheetRow)
					{
						PropertySheetRow propertySheetRow = (PropertySheetRow)tableRow;
						propertySheetRow.Visible = !this.ShouldHideRow((WebPartToolPart.Properties)this._rowToPropEnumHash[tableRow], propertySheetRow.Property.Name);
					}
				}
			}

			// Token: 0x04018C08 RID: 101384
			private bool _inCustomToolPaneChecked;

			// Token: 0x04018C09 RID: 101385
			private bool _inCustomToolPane;

			// Token: 0x04018C0A RID: 101386
			private HashSet _hiddenItems;

			// Token: 0x04018C0B RID: 101387
			private Hashtable _rowToPropEnumHash = new Hashtable();

			// Token: 0x04018C0C RID: 101388
			private WebPartToolPart m_WebPartToolPart;
		}

		// Token: 0x02002FC3 RID: 12227
		public enum Properties
		{
			// Token: 0x04018C0E RID: 101390
			FrameState,
			// Token: 0x04018C0F RID: 101391
			Height,
			// Token: 0x04018C10 RID: 101392
			Width,
			// Token: 0x04018C11 RID: 101393
			FrameType,
			// Token: 0x04018C12 RID: 101394
			Direction,
			// Token: 0x04018C13 RID: 101395
			ZoneID,
			// Token: 0x04018C14 RID: 101396
			PartOrder,
			// Token: 0x04018C15 RID: 101397
			IsVisible,
			// Token: 0x04018C16 RID: 101398
			AllowMinimize,
			// Token: 0x04018C17 RID: 101399
			AllowRemove,
			// Token: 0x04018C18 RID: 101400
			AllowZoneChange,
			// Token: 0x04018C19 RID: 101401
			DetailLink,
			// Token: 0x04018C1A RID: 101402
			Description,
			// Token: 0x04018C1B RID: 101403
			HelpLink,
			// Token: 0x04018C1C RID: 101404
			PartImageLarge,
			// Token: 0x04018C1D RID: 101405
			PartImageSmall,
			// Token: 0x04018C1E RID: 101406
			MissingAssembly,
			// Token: 0x04018C1F RID: 101407
			Title,
			// Token: 0x04018C20 RID: 101408
			IsIncluded,
			// Token: 0x04018C21 RID: 101409
			IsIncludedFilter,
			// Token: 0x04018C22 RID: 101410
			ExportControlledProperties,
			// Token: 0x04018C23 RID: 101411
			ID,
			// Token: 0x04018C24 RID: 101412
			AllowConnect,
			// Token: 0x04018C25 RID: 101413
			AllowEdit,
			// Token: 0x04018C26 RID: 101414
			AllowHide,
			// Token: 0x04018C27 RID: 101415
			HelpMode,
			// Token: 0x04018C28 RID: 101416
			DirectionAspNet,
			// Token: 0x04018C29 RID: 101417
			Zone,
			// Token: 0x04018C2A RID: 101418
			Hidden,
			// Token: 0x04018C2B RID: 101419
			IsClosed,
			// Token: 0x04018C2C RID: 101420
			AllowClose,
			// Token: 0x04018C2D RID: 101421
			ChromeType,
			// Token: 0x04018C2E RID: 101422
			ChromeState,
			// Token: 0x04018C2F RID: 101423
			ZoneIndex,
			// Token: 0x04018C30 RID: 101424
			ExportMode,
			// Token: 0x04018C31 RID: 101425
			TitleUrl,
			// Token: 0x04018C32 RID: 101426
			HelpUrl,
			// Token: 0x04018C33 RID: 101427
			CatalogIconImageUrl,
			// Token: 0x04018C34 RID: 101428
			TitleIconImageUrl,
			// Token: 0x04018C35 RID: 101429
			ImportErrorMessage,
			// Token: 0x04018C36 RID: 101430
			AuthorizationFilter
		}

		// Token: 0x02002FC4 RID: 12228
		public enum Categories
		{
			// Token: 0x04018C38 RID: 101432
			Appearance,
			// Token: 0x04018C39 RID: 101433
			Layout,
			// Token: 0x04018C3A RID: 101434
			Advanced
		}
	}
}
