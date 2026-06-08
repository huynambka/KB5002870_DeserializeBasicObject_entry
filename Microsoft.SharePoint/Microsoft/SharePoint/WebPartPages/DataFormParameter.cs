using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DBB RID: 11707
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DataFormParameter : ControlParameter
	{
		// Token: 0x170093B6 RID: 37814
		// (get) Token: 0x0601C656 RID: 116310 RVA: 0x009AE48E File Offset: 0x009AC68E
		// (set) Token: 0x0601C657 RID: 116311 RVA: 0x009AE496 File Offset: 0x009AC696
		public string ParameterKey
		{
			get
			{
				return this._paramKey;
			}
			set
			{
				this._paramKey = value;
			}
		}

		// Token: 0x170093B7 RID: 37815
		// (get) Token: 0x0601C658 RID: 116312 RVA: 0x009AE49F File Offset: 0x009AC69F
		protected virtual ParameterNameValueHashtable ParameterValues
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170093B8 RID: 37816
		// (get) Token: 0x0601C659 RID: 116313 RVA: 0x009AE4A4 File Offset: 0x009AC6A4
		public string ValidatedPropertyName
		{
			get
			{
				char[] array = new char[] { '-', '.' };
				bool flag = DataFormParameter.additionalSupportedSimplePropertyNames != null && DataFormParameter.additionalSupportedSimplePropertyNames.Contains(base.PropertyName);
				if (base.PropertyName.IndexOfAny(array) >= 0 && !DataFormParameter.supportedSimplePropertyNames.Contains(base.PropertyName) && !flag)
				{
					ULS.SendTraceTag(539030426U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found an unsafe PropertyName: {0}", new object[] { base.PropertyName });
					throw new SafeControls.UnsafeControlException(SPResource.GetString("DataFormParameterUnsafePropertyName", new object[] { base.PropertyName }));
				}
				return base.PropertyName;
			}
		}

		// Token: 0x0601C65A RID: 116314 RVA: 0x009AE554 File Offset: 0x009AC754
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object Evaluate(HttpContext context, Control control)
		{
			ParameterNameValueHashtable parameterNameValueHashtable = this.ParameterValues;
			if (parameterNameValueHashtable == null)
			{
				object obj = null;
				if (this.webpart != null)
				{
					if (this.ValidatedPropertyName == "ParameterValues")
					{
						obj = this.webpart.ParameterValues;
					}
					else
					{
						obj = DataBinder.Eval(this.webpart, this.ValidatedPropertyName);
					}
				}
				else if (string.IsNullOrEmpty(base.ControlID) && control != null && control.NamingContainer != null)
				{
					Control control2 = control.NamingContainer;
					while (control2 != null && !(control2 is DataFormWebPart))
					{
						control2 = control2.NamingContainer;
					}
					DataFormWebPart dataFormWebPart = control2 as DataFormWebPart;
					if (dataFormWebPart != null)
					{
						dataFormWebPart.ResolveParameterBindingsToParameterValues(true);
					}
					obj = DataBinder.Eval(control.NamingContainer, this.ValidatedPropertyName);
				}
				else if (!string.IsNullOrEmpty(base.ControlID) && this.ValidatedPropertyName == string.Empty)
				{
					ULS.SendTraceTag(539030427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Tried to evaluate a DataFormParameter with an unsafe PropertyName: {0}", new object[] { base.PropertyName });
					obj = null;
				}
				parameterNameValueHashtable = obj as ParameterNameValueHashtable;
				if (parameterNameValueHashtable == null)
				{
					return obj;
				}
			}
			if (this._paramKey == null || this._paramKey.Length == 0)
			{
				throw new SystemException("ParameterKey is not set");
			}
			if (parameterNameValueHashtable.Collection[this._paramKey] != null)
			{
				return parameterNameValueHashtable.Collection[this._paramKey];
			}
			return string.Empty;
		}

		// Token: 0x040179D7 RID: 96727
		private string _paramKey;

		// Token: 0x040179D8 RID: 96728
		internal DataFormWebPart webpart;

		// Token: 0x040179D9 RID: 96729
		private static readonly HashSet<string> supportedSimplePropertyNames = new HashSet<string>
		{
			"actual-image", "AlternatingRowStyle.BackColor", "AlternatingRowStyle.BorderColor", "AlternatingRowStyle.BorderWidth", "AlternatingRowStyle.CssClass", "AlternatingRowStyle.Font.Bold", "AlternatingRowStyle.Font.Italic", "AlternatingRowStyle.Font.Name", "AlternatingRowStyle.Font.Names", "AlternatingRowStyle.Font.Overline",
			"AlternatingRowStyle.Font.Size", "AlternatingRowStyle.Font.Strikeout", "AlternatingRowStyle.Font.Underline", "AlternatingRowStyle.ForeColor", "AlternatingRowStyle.Height", "AlternatingRowStyle.HorizontalAlign", "AlternatingRowStyle.HorizontalPadding", "AlternatingRowStyle.VerticalPadding", "AlternatingRowStyle.Width", "aria-autocomplete",
			"aria-current", "aria-dropeffect", "aria-expanded", "aria-haspopup", "aria-hidden", "aria-label", "aria-multiline", "aria-role", "container-fluid", "CurrentNodeStyle.BackColor",
			"CurrentNodeStyle.BorderColor", "CurrentNodeStyle.BorderWidth", "CurrentNodeStyle.CssClass", "CurrentNodeStyle.Font.Bold", "CurrentNodeStyle.Font.Italic", "CurrentNodeStyle.Font.Name", "CurrentNodeStyle.Font.Names", "CurrentNodeStyle.Font.Overline", "CurrentNodeStyle.Font.Size", "CurrentNodeStyle.Font.Strikeout",
			"CurrentNodeStyle.Font.Underline", "CurrentNodeStyle.ForeColor", "CurrentNodeStyle.Height", "CurrentNodeStyle.HorizontalAlign", "CurrentNodeStyle.HorizontalPadding", "CurrentNodeStyle.VerticalPadding", "CurrentNodeStyle.Width", "DayHeaderStyle.BackColor", "DayHeaderStyle.BorderColor", "DayHeaderStyle.BorderWidth",
			"DayHeaderStyle.CssClass", "DayHeaderStyle.Font.Bold", "DayHeaderStyle.Font.Italic", "DayHeaderStyle.Font.Name", "DayHeaderStyle.Font.Names", "DayHeaderStyle.Font.Overline", "DayHeaderStyle.Font.Size", "DayHeaderStyle.Font.Strikeout", "DayHeaderStyle.Font.Underline", "DayHeaderStyle.ForeColor",
			"DayHeaderStyle.Height", "DayHeaderStyle.HorizontalAlign", "DayHeaderStyle.HorizontalPadding", "DayHeaderStyle.VerticalPadding", "DayHeaderStyle.Width", "DayStyle.BackColor", "DayStyle.BorderColor", "DayStyle.BorderWidth", "DayStyle.CssClass", "DayStyle.Font.Bold",
			"DayStyle.Font.Italic", "DayStyle.Font.Name", "DayStyle.Font.Names", "DayStyle.Font.Overline", "DayStyle.Font.Size", "DayStyle.Font.Strikeout", "DayStyle.Font.Underline", "DayStyle.ForeColor", "DayStyle.Height", "DayStyle.HorizontalAlign",
			"DayStyle.HorizontalPadding", "DayStyle.VerticalPadding", "DayStyle.Width", "data-accessibility-nocheck", "data-action", "data-active", "data-bind", "data-bvalidator-msg-maxlen", "data-category", "data-contentkey",
			"data-direction", "data-editmode", "data-enhance", "data-event", "data-factor", "data-fav", "data-hanze-form-field", "data-id", "data-if-exists", "data-internal_column_name",
			"data-internal_column_type", "data-label", "data-language-token", "data-layout", "data-localpath", "data-minimize-offset", "data-name", "data-ng-app", "data-ng-bind", "data-ng-change",
			"data-ng-controller", "data-ng-hide", "data-ng-model", "data-ng-pattern", "data-pin-nopin", "data-placement", "data-ride", "data-siteurl", "data-textdirection", "data-txt",
			"data-theme", "data-themekey", "data-toggle", "data-wf-site", "DynamicHoverStyle.BackColor", "DynamicHoverStyle.BorderColor", "DynamicHoverStyle.BorderWidth", "DynamicHoverStyle.CssClass", "DynamicHoverStyle.Font.Bold", "DynamicHoverStyle.Font.Italic",
			"DynamicHoverStyle.Font.Name", "DynamicHoverStyle.Font.Names", "DynamicHoverStyle.Font.Overline", "DynamicHoverStyle.Font.Size", "DynamicHoverStyle.Font.Strikeout", "DynamicHoverStyle.Font.Underline", "DynamicHoverStyle.ForeColor", "DynamicHoverStyle.Height", "DynamicHoverStyle.HorizontalAlign", "DynamicHoverStyle.HorizontalPadding",
			"DynamicHoverStyle.VerticalPadding", "DynamicHoverStyle.Width", "DynamicMenuItemStyle.BackColor", "DynamicMenuItemStyle.BorderColor", "DynamicMenuItemStyle.BorderWidth", "DynamicMenuItemStyle.CssClass", "DynamicMenuItemStyle.Font.Bold", "DynamicMenuItemStyle.Font.Italic", "DynamicMenuItemStyle.Font.Name", "DynamicMenuItemStyle.Font.Names",
			"DynamicMenuItemStyle.Font.Overline", "DynamicMenuItemStyle.Font.Size", "DynamicMenuItemStyle.Font.Strikeout", "DynamicMenuItemStyle.Font.Underline", "DynamicMenuItemStyle.ForeColor", "DynamicMenuItemStyle.Height", "DynamicMenuItemStyle.HorizontalAlign", "DynamicMenuItemStyle.HorizontalPadding", "DynamicMenuItemStyle.VerticalPadding", "DynamicMenuItemStyle.Width",
			"DynamicMenuStyle.BackColor", "DynamicMenuStyle.BorderColor", "DynamicMenuStyle.BorderWidth", "DynamicMenuStyle.CssClass", "DynamicMenuStyle.Font.Bold", "DynamicMenuStyle.Font.Italic", "DynamicMenuStyle.Font.Name", "DynamicMenuStyle.Font.Names", "DynamicMenuStyle.Font.Overline", "DynamicMenuStyle.Font.Size",
			"DynamicMenuStyle.Font.Strikeout", "DynamicMenuStyle.Font.Underline", "DynamicMenuStyle.ForeColor", "DynamicMenuStyle.Height", "DynamicMenuStyle.HorizontalAlign", "DynamicMenuStyle.HorizontalPadding", "DynamicMenuStyle.VerticalPadding", "DynamicMenuStyle.Width", "DynamicSelectedStyle.CssClass", "EmptyDataRowStyle.Font.Size",
			"EmptyZoneTextStyle.BackColor", "__expr-val-dir", "FieldHeaderStyle.BackColor", "FieldHeaderStyle.BorderColor", "FieldHeaderStyle.BorderWidth", "FieldHeaderStyle.CssClass", "FieldHeaderStyle.Font.Bold", "FieldHeaderStyle.Font.Italic", "FieldHeaderStyle.Font.Name", "FieldHeaderStyle.Font.Names",
			"FieldHeaderStyle.Font.Overline", "FieldHeaderStyle.Font.Size", "FieldHeaderStyle.Font.Strikeout", "FieldHeaderStyle.Font.Underline", "FieldHeaderStyle.ForeColor", "FieldHeaderStyle.Height", "FieldHeaderStyle.HorizontalAlign", "FieldHeaderStyle.HorizontalPadding", "FieldHeaderStyle.VerticalPadding", "FieldHeaderStyle.Width",
			"Font.Bold", "Font.Italic", "Font.Name", "Font.Names", "Font.Overline", "Font.Size", "Font.Strikeout", "Font.Underline", "font-weight", "HeaderStyle.BackColor",
			"HeaderStyle.BorderColor", "HeaderStyle.BorderWidth", "HeaderStyle.CssClass", "HeaderStyle.Font.Bold", "HeaderStyle.Font.Italic", "HeaderStyle.Font.Name", "HeaderStyle.Font.Names", "HeaderStyle.Font.Overline", "HeaderStyle.Font.Size", "HeaderStyle.Font.Strikeout",
			"HeaderStyle.Font.Underline", "HeaderStyle.ForeColor", "HeaderStyle.Height", "HeaderStyle.HorizontalAlign", "HeaderStyle.HorizontalPadding", "HeaderStyle.VerticalAlign", "HeaderStyle.VerticalPadding", "HeaderStyle.Width", "HoverNodeStyle.BackColor", "HoverNodeStyle.BorderColor",
			"HoverNodeStyle.BorderWidth", "HoverNodeStyle.CssClass", "HoverNodeStyle.Font.Bold", "HoverNodeStyle.Font.Italic", "HoverNodeStyle.Font.Name", "HoverNodeStyle.Font.Names", "HoverNodeStyle.Font.Overline", "HoverNodeStyle.Font.Size", "HoverNodeStyle.Font.Strikeout", "HoverNodeStyle.Font.Underline",
			"HoverNodeStyle.ForeColor", "HoverNodeStyle.Height", "HoverNodeStyle.HorizontalAlign", "HoverNodeStyle.HorizontalPadding", "HoverNodeStyle.VerticalPadding", "HoverNodeStyle.Width", "HoverNodeStyle-CssClass", "http-", "http-equiv", "http-equibv",
			"HTTP-EQUIV", "https-equiv", "ItemStyle.BackColor", "ItemStyle.BorderColor", "ItemStyle.BorderWidth", "ItemStyle.CssClass", "ItemStyle.Font.Bold", "ItemStyle.Font.Italic", "ItemStyle.Font.Name", "ItemStyle.Font.Names",
			"ItemStyle.Font.Overline", "ItemStyle.Font.Size", "ItemStyle.Font.Strikeout", "ItemStyle.Font.Underline", "ItemStyle.ForeColor", "ItemStyle.Height", "ItemStyle.HorizontalAlign", "ItemStyle.HorizontalPadding", "ItemStyle.VerticalAlign", "ItemStyle.VerticalPadding",
			"ItemStyle.Width", "LeafNodeStyle.BackColor", "LeafNodeStyle.BorderColor", "LeafNodeStyle.BorderWidth", "LeafNodeStyle.CssClass", "LeafNodeStyle.Font.Bold", "LeafNodeStyle.Font.Italic", "LeafNodeStyle.Font.Name", "LeafNodeStyle.Font.Names", "LeafNodeStyle.Font.Overline",
			"LeafNodeStyle.Font.Size", "LeafNodeStyle.Font.Strikeout", "LeafNodeStyle.Font.Underline", "LeafNodeStyle.ForeColor", "LeafNodeStyle.Height", "LeafNodeStyle.HorizontalAlign", "LeafNodeStyle.HorizontalPadding", "LeafNodeStyle.VerticalPadding", "LeafNodeStyle.Width", "ms-design-css-conversion",
			"ms-help", "ng-app", "ng-class", "ng-click", "ng-controller", "ng-if", "ng-init", "ng-model", "ng-show", "NodeStyle.BackColor",
			"NodeStyle.BorderColor", "NodeStyle.BorderWidth", "NodeStyle.CssClass", "NodeStyle.Font.Bold", "NodeStyle.Font.Italic", "NodeStyle.Font.Name", "NodeStyle.Font.Names", "NodeStyle.Font.Overline", "NodeStyle.Font.Size", "NodeStyle.Font.Strikeout",
			"NodeStyle.Font.Underline", "NodeStyle.ForeColor", "NodeStyle.Height", "NodeStyle.HorizontalAlign", "NodeStyle.HorizontalPadding", "NodeStyle.VerticalPadding", "NodeStyle.Width", "OtherMonthDayStyle.BackColor", "OtherMonthDayStyle.BorderColor", "OtherMonthDayStyle.BorderWidth",
			"OtherMonthDayStyle.CssClass", "OtherMonthDayStyle.Font.Bold", "OtherMonthDayStyle.Font.Italic", "OtherMonthDayStyle.Font.Name", "OtherMonthDayStyle.Font.Names", "OtherMonthDayStyle.Font.Overline", "OtherMonthDayStyle.Font.Size", "OtherMonthDayStyle.Font.Strikeout", "OtherMonthDayStyle.Font.Underline", "OtherMonthDayStyle.ForeColor",
			"OtherMonthDayStyle.Height", "OtherMonthDayStyle.HorizontalAlign", "OtherMonthDayStyle.HorizontalPadding", "OtherMonthDayStyle.VerticalPadding", "OtherMonthDayStyle.Width", "PagerSettings.Mode", "ParentNodeStyle.BackColor", "ParentNodeStyle.BorderColor", "ParentNodeStyle.BorderWidth", "ParentNodeStyle.CssClass",
			"ParentNodeStyle.Font.Bold", "ParentNodeStyle.Font.Italic", "ParentNodeStyle.Font.Name", "ParentNodeStyle.Font.Names", "ParentNodeStyle.Font.Overline", "ParentNodeStyle.Font.Size", "ParentNodeStyle.Font.Strikeout", "ParentNodeStyle.Font.Underline", "ParentNodeStyle.ForeColor", "ParentNodeStyle.Height",
			"ParentNodeStyle.HorizontalAlign", "ParentNodeStyle.HorizontalPadding", "ParentNodeStyle.VerticalPadding", "ParentNodeStyle.Width", "PartChromeStyle.BackColor", "PartChromeStyle.BorderColor", "PartChromeStyle.BorderWidth", "PartChromeStyle.CssClass", "PartChromeStyle.Font.Bold", "PartChromeStyle.Font.Italic",
			"PartChromeStyle.Font.Name", "PartChromeStyle.Font.Names", "PartChromeStyle.Font.Overline", "PartChromeStyle.Font.Size", "PartChromeStyle.Font.Strikeout", "PartChromeStyle.Font.Underline", "PartChromeStyle.ForeColor", "PartChromeStyle.Height", "PartChromeStyle.HorizontalAlign", "PartChromeStyle.HorizontalPadding",
			"PartChromeStyle.VerticalPadding", "PartChromeStyle.Width", "PartStyle.CssClass", "PathSeparator-CssClass", "PathSeparatorStyle.BackColor", "PathSeparatorStyle.BorderColor", "PathSeparatorStyle.BorderWidth", "PathSeparatorStyle.CssClass", "PathSeparatorStyle.Font.Bold", "PathSeparatorStyle.Font.Italic",
			"PathSeparatorStyle.Font.Name", "PathSeparatorStyle.Font.Names", "PathSeparatorStyle.Font.Overline", "PathSeparatorStyle.Font.Size", "PathSeparatorStyle.Font.Strikeout", "PathSeparatorStyle.Font.Underline", "PathSeparatorStyle.ForeColor", "PathSeparatorStyle.Height", "PathSeparatorStyle.HorizontalAlign", "PathSeparatorStyle.HorizontalPadding",
			"PathSeparatorStyle.VerticalPadding", "PathSeparatorStyle.Width", "PortalProvider.EncodeOutput", "PortalProvider.IncludeAuthoredLinks", "PortalProvider.IncludeHeadings", "PortalProvider.IncludePages", "PortalProvider.NavigationType", "QuickAdd.ButtonText", "QuickAdd.Enabled", "QuickAdd.GroupNames",
			"QuickAdd.Visible", "QuickAdd.ShowListsAndLibraries", "RootNodeStyle.BackColor", "RootNodeStyle.BorderColor", "RootNodeStyle.BorderWidth", "RootNodeStyle.CssClass", "RootNodeStyle.Font.Bold", "RootNodeStyle.Font.Italic", "RootNodeStyle.Font.Name", "RootNodeStyle.Font.Names",
			"RootNodeStyle.Font.Overline", "RootNodeStyle.Font.Size", "RootNodeStyle.Font.Strikeout", "RootNodeStyle.Font.Underline", "RootNodeStyle.ForeColor", "RootNodeStyle.Height", "RootNodeStyle.HorizontalAlign", "RootNodeStyle.HorizontalPadding", "RootNodeStyle.VerticalPadding", "RootNodeStyle.Width",
			"RowStyle.BackColor", "RowStyle.BorderColor", "RowStyle.BorderWidth", "RowStyle.CssClass", "RowStyle.Font.Bold", "RowStyle.Font.Italic", "RowStyle.Font.Name", "RowStyle.Font.Names", "RowStyle.Font.Overline", "RowStyle.Font.Size",
			"RowStyle.Font.Strikeout", "RowStyle.Font.Underline", "RowStyle.ForeColor", "RowStyle.Height", "RowStyle.HorizontalAlign", "RowStyle.HorizontalPadding", "RowStyle.VerticalPadding", "RowStyle.Width", "RowStyle.Wrap", "SelectedDayStyle.BackColor",
			"SelectedDayStyle.BorderColor", "SelectedDayStyle.BorderWidth", "SelectedDayStyle.CssClass", "SelectedDayStyle.Font.Bold", "SelectedDayStyle.Font.Italic", "SelectedDayStyle.Font.Name", "SelectedDayStyle.Font.Names", "SelectedDayStyle.Font.Overline", "SelectedDayStyle.Font.Size", "SelectedDayStyle.Font.Strikeout",
			"SelectedDayStyle.Font.Underline", "SelectedDayStyle.ForeColor", "SelectedDayStyle.Height", "SelectedDayStyle.HorizontalAlign", "SelectedDayStyle.HorizontalPadding", "SelectedDayStyle.VerticalPadding", "SelectedDayStyle.Width", "SelectedNodeStyle.BackColor", "SelectedNodeStyle.BorderColor", "SelectedNodeStyle.BorderWidth",
			"SelectedNodeStyle.CssClass", "SelectedNodeStyle.Font.Bold", "SelectedNodeStyle.Font.Italic", "SelectedNodeStyle.Font.Name", "SelectedNodeStyle.Font.Names", "SelectedNodeStyle.Font.Overline", "SelectedNodeStyle.Font.Size", "SelectedNodeStyle.Font.Strikeout", "SelectedNodeStyle.Font.Underline", "SelectedNodeStyle.ForeColor",
			"SelectedNodeStyle.Height", "SelectedNodeStyle.HorizontalAlign", "SelectedNodeStyle.HorizontalPadding", "SelectedNodeStyle.VerticalPadding", "SelectedNodeStyle.Width", "SelectedNodeStyle-CssClass", "StaticHoverStyle.BackColor", "StaticHoverStyle.BorderColor", "StaticHoverStyle.BorderWidth", "StaticHoverStyle.CssClass",
			"StaticHoverStyle.Font.Bold", "StaticHoverStyle.Font.Italic", "StaticHoverStyle.Font.Name", "StaticHoverStyle.Font.Names", "StaticHoverStyle.Font.Overline", "StaticHoverStyle.Font.Size", "StaticHoverStyle.Font.Strikeout", "StaticHoverStyle.Font.Underline", "StaticHoverStyle.ForeColor", "StaticHoverStyle.Height",
			"StaticHoverStyle.HorizontalAlign", "StaticHoverStyle.HorizontalPadding", "StaticHoverStyle.VerticalPadding", "StaticHoverStyle.Width", "StaticMenuItemStyle.BackColor", "StaticMenuItemStyle.BorderColor", "StaticMenuItemStyle.BorderWidth", "StaticMenuItemStyle.CssClass", "StaticMenuItemStyle.Font.Bold", "StaticMenuItemStyle.Font.Italic",
			"StaticMenuItemStyle.Font.Name", "StaticMenuItemStyle.Font.Names", "StaticMenuItemStyle.Font.Overline", "StaticMenuItemStyle.Font.Size", "StaticMenuItemStyle.Font.Strikeout", "StaticMenuItemStyle.Font.Underline", "StaticMenuItemStyle.ForeColor", "StaticMenuItemStyle.Height", "StaticMenuItemStyle.HorizontalAlign", "StaticMenuItemStyle.HorizontalPadding",
			"StaticMenuItemStyle.VerticalPadding", "StaticMenuItemStyle.Width", "StaticMenuStyle.CssClass", "StaticSelectedStyle.BackColor", "StaticSelectedStyle.BorderColor", "StaticSelectedStyle.BorderWidth", "StaticSelectedStyle.CssClass", "StaticSelectedStyle.Font.Bold", "StaticSelectedStyle.Font.Italic", "StaticSelectedStyle.Font.Name",
			"StaticSelectedStyle.Font.Names", "StaticSelectedStyle.Font.Overline", "StaticSelectedStyle.Font.Size", "StaticSelectedStyle.Font.Strikeout", "StaticSelectedStyle.Font.Underline", "StaticSelectedStyle.ForeColor", "StaticSelectedStyle.Height", "StaticSelectedStyle.HorizontalAlign", "StaticSelectedStyle.HorizontalPadding", "StaticSelectedStyle.VerticalPadding",
			"StaticSelectedStyle.Width", "TitleStyle.BackColor", "TitleStyle.BorderColor", "TitleStyle.BorderWidth", "TitleStyle.CssClass", "TitleStyle.Font.Bold", "TitleStyle.Font.Italic", "TitleStyle.Font.Name", "TitleStyle.Font.Names", "TitleStyle.Font.Overline",
			"TitleStyle.Font.Size", "TitleStyle.Font.Strikeout", "TitleStyle.Font.Underline", "TitleStyle.ForeColor", "TitleStyle.Height", "TitleStyle.HorizontalAlign", "TitleStyle.HorizontalPadding", "TitleStyle.VerticalPadding", "TitleStyle.Width", "TodayDayStyle.BackColor",
			"TodayDayStyle.BorderColor", "TodayDayStyle.BorderWidth", "TodayDayStyle.CssClass", "TodayDayStyle.Font.Bold", "TodayDayStyle.Font.Italic", "TodayDayStyle.Font.Name", "TodayDayStyle.Font.Names", "TodayDayStyle.Font.Overline", "TodayDayStyle.Font.Size", "TodayDayStyle.Font.Strikeout",
			"TodayDayStyle.Font.Underline", "TodayDayStyle.ForeColor", "TodayDayStyle.Height", "TodayDayStyle.HorizontalAlign", "TodayDayStyle.HorizontalPadding", "TodayDayStyle.VerticalPadding", "TodayDayStyle.Width", "user-scalable", "WeekendDayStyle.BackColor", "WeekendDayStyle.BorderColor",
			"WeekendDayStyle.BorderWidth", "WeekendDayStyle.CssClass", "WeekendDayStyle.Font.Bold", "WeekendDayStyle.Font.Italic", "WeekendDayStyle.Font.Name", "WeekendDayStyle.Font.Names", "WeekendDayStyle.Font.Overline", "WeekendDayStyle.Font.Size", "WeekendDayStyle.Font.Strikeout", "WeekendDayStyle.Font.Underline",
			"WeekendDayStyle.ForeColor", "WeekendDayStyle.Height", "WeekendDayStyle.HorizontalAlign", "WeekendDayStyle.HorizontalPadding", "WeekendDayStyle.VerticalPadding", "WeekendDayStyle.Width", "x-undefined"
		};

		// Token: 0x040179DA RID: 96730
		private static ReadOnlyCollection<string> additionalSupportedSimplePropertyNames = SPFarm.Local.GetGenericAllowedListValues(SPFarm.WebPartSupportedSimplePropertyNamesListName);
	}
}
