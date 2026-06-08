using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200238F RID: 9103
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPMenuField : DataControlField
	{
		// Token: 0x17006A75 RID: 27253
		// (get) Token: 0x060164B1 RID: 91313 RVA: 0x00889158 File Offset: 0x00887358
		// (set) Token: 0x060164B2 RID: 91314 RVA: 0x00889185 File Offset: 0x00887385
		public string TextFields
		{
			get
			{
				object obj = base.ViewState["TextFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TextFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A76 RID: 27254
		// (get) Token: 0x060164B3 RID: 91315 RVA: 0x008891A0 File Offset: 0x008873A0
		// (set) Token: 0x060164B4 RID: 91316 RVA: 0x008891CD File Offset: 0x008873CD
		public string TextFormat
		{
			get
			{
				object obj = base.ViewState["TextFormat"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TextFormat"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A77 RID: 27255
		// (get) Token: 0x060164B5 RID: 91317 RVA: 0x008891E8 File Offset: 0x008873E8
		// (set) Token: 0x060164B6 RID: 91318 RVA: 0x00889215 File Offset: 0x00887415
		public string TextCssClass
		{
			get
			{
				object obj = base.ViewState["TextCssClass"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TextCssClass"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A78 RID: 27256
		// (get) Token: 0x060164B7 RID: 91319 RVA: 0x00889230 File Offset: 0x00887430
		// (set) Token: 0x060164B8 RID: 91320 RVA: 0x0088925D File Offset: 0x0088745D
		public string ImageUrlFields
		{
			get
			{
				object obj = base.ViewState["ImageUrlFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ImageUrlFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A79 RID: 27257
		// (get) Token: 0x060164B9 RID: 91321 RVA: 0x00889278 File Offset: 0x00887478
		// (set) Token: 0x060164BA RID: 91322 RVA: 0x008892A5 File Offset: 0x008874A5
		public string ImageUrlFormat
		{
			get
			{
				object obj = base.ViewState["ImageUrlFormat"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ImageUrlFormat"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A7A RID: 27258
		// (get) Token: 0x060164BB RID: 91323 RVA: 0x008892C0 File Offset: 0x008874C0
		// (set) Token: 0x060164BC RID: 91324 RVA: 0x008892FD File Offset: 0x008874FD
		public MenuFormat MenuFormat
		{
			get
			{
				object obj = base.ViewState["MenuFormat"];
				if (obj != null)
				{
					return (MenuFormat)Enum.Parse(typeof(MenuFormat), (string)obj);
				}
				return MenuFormat.ArrowOnHover;
			}
			set
			{
				base.ViewState["MenuFormat"] = value.ToString();
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A7B RID: 27259
		// (get) Token: 0x060164BD RID: 91325 RVA: 0x00889320 File Offset: 0x00887520
		// (set) Token: 0x060164BE RID: 91326 RVA: 0x0088934D File Offset: 0x0088754D
		public string ToolTipFields
		{
			get
			{
				object obj = base.ViewState["ToolTipFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ToolTipFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A7C RID: 27260
		// (get) Token: 0x060164BF RID: 91327 RVA: 0x00889368 File Offset: 0x00887568
		// (set) Token: 0x060164C0 RID: 91328 RVA: 0x00889395 File Offset: 0x00887595
		public string ToolTipFormat
		{
			get
			{
				object obj = base.ViewState["ToolTipFormat"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["ToolTipFormat"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A7D RID: 27261
		// (get) Token: 0x060164C1 RID: 91329 RVA: 0x008893B0 File Offset: 0x008875B0
		// (set) Token: 0x060164C2 RID: 91330 RVA: 0x008893DD File Offset: 0x008875DD
		public string NavigateUrlFields
		{
			get
			{
				object obj = base.ViewState["NavigateUrlFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["NavigateUrlFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A7E RID: 27262
		// (get) Token: 0x060164C3 RID: 91331 RVA: 0x008893F8 File Offset: 0x008875F8
		// (set) Token: 0x060164C4 RID: 91332 RVA: 0x00889425 File Offset: 0x00887625
		public string NavigateUrlFormat
		{
			get
			{
				object obj = base.ViewState["NavigateUrlFormat"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["NavigateUrlFormat"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A7F RID: 27263
		// (get) Token: 0x060164C5 RID: 91333 RVA: 0x00889440 File Offset: 0x00887640
		// (set) Token: 0x060164C6 RID: 91334 RVA: 0x00889469 File Offset: 0x00887669
		public bool UseMaximumWidth
		{
			get
			{
				object obj = base.ViewState["UseMaximumWidth"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["UseMaximumWidth"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A80 RID: 27264
		// (get) Token: 0x060164C7 RID: 91335 RVA: 0x00889488 File Offset: 0x00887688
		// (set) Token: 0x060164C8 RID: 91336 RVA: 0x008894B5 File Offset: 0x008876B5
		public string MenuTemplateId
		{
			get
			{
				object obj = base.ViewState["MenuTemplateId"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["MenuTemplateId"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A81 RID: 27265
		// (get) Token: 0x060164C9 RID: 91337 RVA: 0x008894D0 File Offset: 0x008876D0
		// (set) Token: 0x060164CA RID: 91338 RVA: 0x008894FD File Offset: 0x008876FD
		public string MenuTemplateIdField
		{
			get
			{
				object obj = base.ViewState["MenuTemplateIdField"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["MenuTemplateIdField"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A82 RID: 27266
		// (get) Token: 0x060164CB RID: 91339 RVA: 0x00889518 File Offset: 0x00887718
		// (set) Token: 0x060164CC RID: 91340 RVA: 0x00889545 File Offset: 0x00887745
		public string DisabledMenuItemIdsFields
		{
			get
			{
				object obj = base.ViewState["DisabledMenuItemIdsFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["DisabledMenuItemIdsFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A83 RID: 27267
		// (get) Token: 0x060164CD RID: 91341 RVA: 0x00889560 File Offset: 0x00887760
		// (set) Token: 0x060164CE RID: 91342 RVA: 0x0088958D File Offset: 0x0088778D
		public string HiddenMenuItemIdsFields
		{
			get
			{
				object obj = base.ViewState["HiddenMenuItemIdsFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["HiddenMenuItemIdsFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A84 RID: 27268
		// (get) Token: 0x060164CF RID: 91343 RVA: 0x008895A8 File Offset: 0x008877A8
		// (set) Token: 0x060164D0 RID: 91344 RVA: 0x008895D5 File Offset: 0x008877D5
		public string CheckedMenuItemIdsFields
		{
			get
			{
				object obj = base.ViewState["CheckedMenuItemIdsFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["CheckedMenuItemIdsFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x17006A85 RID: 27269
		// (get) Token: 0x060164D1 RID: 91345 RVA: 0x008895F0 File Offset: 0x008877F0
		// (set) Token: 0x060164D2 RID: 91346 RVA: 0x0088961D File Offset: 0x0088781D
		public string TokenNameAndValueFields
		{
			get
			{
				object obj = base.ViewState["TokenNameAndValueFields"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["TokenNameAndValueFields"] = value;
				this.OnFieldChanged();
			}
		}

		// Token: 0x060164D4 RID: 91348 RVA: 0x0088963E File Offset: 0x0088783E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override DataControlField CreateField()
		{
			return new SPMenuField();
		}

		// Token: 0x060164D5 RID: 91349 RVA: 0x00889648 File Offset: 0x00887848
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType == DataControlCellType.DataCell)
			{
				cell.CssClass = "ms-vb-title";
				Menu menu = new Menu();
				menu.UseMaximumWidth = this.UseMaximumWidth;
				menu.MenuFormat = this.MenuFormat;
				if (!string.IsNullOrEmpty(this.MenuTemplateId))
				{
					menu.TemplateId = this.MenuTemplateId;
				}
				if (!string.IsNullOrEmpty(this.TextCssClass))
				{
					menu.TextCssClass = this.TextCssClass;
				}
				if (!string.IsNullOrEmpty(this.ImageUrlFormat) && string.IsNullOrEmpty(this.ImageUrlFields))
				{
					menu.ImageUrl = this.ImageUrlFormat;
				}
				if (!string.IsNullOrEmpty(this.NavigateUrlFormat) && string.IsNullOrEmpty(this.NavigateUrlFields))
				{
					menu.NavigateUrl = this.NavigateUrlFormat;
				}
				if (!string.IsNullOrEmpty(this.TextFormat) && string.IsNullOrEmpty(this.TextFields))
				{
					menu.Text = this.TextFormat;
				}
				if (!string.IsNullOrEmpty(this.ToolTipFormat) && string.IsNullOrEmpty(this.ToolTipFields))
				{
					menu.ToolTip = this.ToolTipFormat;
				}
				cell.Controls.Add(menu);
				if ((rowState & DataControlRowState.Insert) == DataControlRowState.Normal && (!string.IsNullOrEmpty(this.TextFields) || !string.IsNullOrEmpty(this.ImageUrlFields) || !string.IsNullOrEmpty(this.ToolTipFields) || !string.IsNullOrEmpty(this.NavigateUrlFields) || !string.IsNullOrEmpty(this.TokenNameAndValueFields)))
				{
					menu.DataBinding += this.DataBindingEventHandler;
				}
			}
		}

		// Token: 0x060164D6 RID: 91350 RVA: 0x008897C0 File Offset: 0x008879C0
		private void DataBindingEventHandler(object sender, EventArgs e)
		{
			Menu menu = (Menu)sender;
			if (menu.NamingContainer == null)
			{
				throw new InvalidOperationException("No naming container.");
			}
			object dataItem = DataBinder.GetDataItem(menu.NamingContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new InvalidOperationException("Data item not found");
			}
			if (this.textFieldPropertyDescriptors == null && this.imageUrlFieldPropertyDescriptors == null && this.toolTipFieldPropertyDescriptors == null && this.navigateUrlFieldPropertyDescriptors == null && this.tokenNameAndValueFieldPropertyDescriptors == null && this.disabledMenuItemIdsFieldPropertyDescriptors == null && this.hiddenMenuItemIdsFieldPropertyDescriptors == null && this.checkedMenuItemIdsFieldPropertyDescriptors == null && this.menuTemplateIdFieldPropertyDescriptor == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
				this.textFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.TextFields, base.DesignMode);
				this.imageUrlFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.ImageUrlFields, base.DesignMode);
				this.toolTipFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.ToolTipFields, base.DesignMode);
				this.navigateUrlFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.NavigateUrlFields, base.DesignMode);
				this.disabledMenuItemIdsFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.DisabledMenuItemIdsFields, base.DesignMode);
				this.hiddenMenuItemIdsFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.HiddenMenuItemIdsFields, base.DesignMode);
				this.checkedMenuItemIdsFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, this.CheckedMenuItemIdsFields, base.DesignMode);
				this.menuTemplateIdFieldPropertyDescriptor = DataBoundFieldHelpers.GetProperty(properties, this.MenuTemplateIdField, base.DesignMode);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Menu.ParseNameValuePairs(dictionary, this.TokenNameAndValueFields);
				this.tokenNameAndValueFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, dictionary.Values, base.DesignMode);
			}
			string text;
			if (this.menuTemplateIdFieldPropertyDescriptor != null)
			{
				text = DataBoundFieldHelpers.GetPropertyValue(dataItem, this.menuTemplateIdFieldPropertyDescriptor.Name, string.Empty, base.DesignMode, false);
				if (!string.IsNullOrEmpty(text))
				{
					menu.TemplateId = text;
				}
			}
			text = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, this.textFieldPropertyDescriptors, this.TextFormat, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.Text = text;
			}
			text = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, this.imageUrlFieldPropertyDescriptors, this.ImageUrlFormat, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.ImageUrl = text;
			}
			text = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, this.toolTipFieldPropertyDescriptors, this.ToolTipFormat, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.ToolTip = text;
			}
			text = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, this.navigateUrlFieldPropertyDescriptors, this.NavigateUrlFormat, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.NavigateUrl = text;
			}
			text = DataBoundFieldHelpers.GetConcatenatedPropertyValues(dataItem, this.disabledMenuItemIdsFieldPropertyDescriptors, Menu.AttributeListDelimiterAsString, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.DisabledMenuItemIds = text;
			}
			text = DataBoundFieldHelpers.GetConcatenatedPropertyValues(dataItem, this.hiddenMenuItemIdsFieldPropertyDescriptors, Menu.AttributeListDelimiterAsString, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.HiddenMenuItemIds = text;
			}
			text = DataBoundFieldHelpers.GetConcatenatedPropertyValues(dataItem, this.checkedMenuItemIdsFieldPropertyDescriptors, Menu.AttributeListDelimiterAsString, string.Empty, base.DesignMode, false);
			if (!string.IsNullOrEmpty(text))
			{
				menu.CheckedMenuItemIds = text;
			}
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			Menu.ParseNameValuePairs(dictionary2, this.TokenNameAndValueFields);
			menu.TokenNamesAndValues.Clear();
			foreach (KeyValuePair<string, string> keyValuePair in dictionary2)
			{
				PropertyDescriptor propertyDescriptor = this.tokenNameAndValueFieldPropertyDescriptors[keyValuePair.Value];
				menu.TokenNamesAndValues.Add(keyValuePair.Key, DataBoundFieldHelpers.GetPropertyValue(dataItem, propertyDescriptor.Name, string.Empty, base.DesignMode, false));
			}
		}

		// Token: 0x0400E3EC RID: 58348
		private PropertyDescriptor[] textFieldPropertyDescriptors;

		// Token: 0x0400E3ED RID: 58349
		private PropertyDescriptor[] imageUrlFieldPropertyDescriptors;

		// Token: 0x0400E3EE RID: 58350
		private PropertyDescriptor[] toolTipFieldPropertyDescriptors;

		// Token: 0x0400E3EF RID: 58351
		private PropertyDescriptor[] navigateUrlFieldPropertyDescriptors;

		// Token: 0x0400E3F0 RID: 58352
		private PropertyDescriptor[] disabledMenuItemIdsFieldPropertyDescriptors;

		// Token: 0x0400E3F1 RID: 58353
		private PropertyDescriptor[] hiddenMenuItemIdsFieldPropertyDescriptors;

		// Token: 0x0400E3F2 RID: 58354
		private PropertyDescriptor[] checkedMenuItemIdsFieldPropertyDescriptors;

		// Token: 0x0400E3F3 RID: 58355
		private Dictionary<string, PropertyDescriptor> tokenNameAndValueFieldPropertyDescriptors;

		// Token: 0x0400E3F4 RID: 58356
		private PropertyDescriptor menuTemplateIdFieldPropertyDescriptor;
	}
}
