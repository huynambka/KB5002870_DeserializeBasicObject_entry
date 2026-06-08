using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Description("Property Grid control for ASP.NET")]
[Designer(typeof(PropertyGridDesigner))]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[ToolboxBitmap(typeof(PropertyGrid), "PropertyGrid.bmp")]
[ToolboxData("<{0}:PropertyGrid runat=server></{0}:PropertyGrid>")]
public sealed class PropertyGrid : Control, INamingContainer, ICallbackEventHandler
{
	public delegate bool PropertyGridCallbackEventHandler(object sender, PropertyGridCallbackEventArgs e);

	internal class PropertyGridDesigner : ControlDesigner
	{
		public override string GetDesignTimeHtml()
		{
			PropertyGrid propertyGrid = base.Component as PropertyGrid;
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			try
			{
				propertyGrid.OnInit(EventArgs.Empty);
				propertyGrid.OnLoad(EventArgs.Empty);
				propertyGrid.SelectedObject = propertyGrid;
				propertyGrid.OnPreRender(EventArgs.Empty);
				HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
				propertyGrid.Render(writer);
			}
			catch (Exception ex)
			{
				stringWriter.Write(ex.ToString());
			}
			return stringWriter.ToString();
		}
	}

	private abstract class GridControl : Control
	{
		private PropertyGrid parentgrid;

		public PropertyGrid ParentGrid
		{
			get
			{
				if (parentgrid == null)
				{
					Control parent = Parent;
					PropertyGrid propertyGrid = parent as PropertyGrid;
					while (propertyGrid == null && parent != null)
					{
						parent = parent.Parent;
						propertyGrid = parent as PropertyGrid;
					}
					parentgrid = propertyGrid;
				}
				return parentgrid;
			}
		}
	}

	private class PropertyGridHeader : GridControl
	{
		protected override void Render(HtmlTextWriter writer)
		{
			ID = "active";
			writer.Write("\r\n<div class=\"PGH PGH_{1}\">" + ((!base.ParentGrid.LiveModeEnabled) ? "" : "\r\n  <img class=\"PGH_L\" style=\"margin-left:2px\" src=\"{2}\" onclick=\"{1}.LiveMode(this)\" title=\"Live mode\" alt=\"LIVE\"/>\r\n  <img class=\"PGH_L\" src=\"{3}\" onclick=\"{1}.GetValues(this)\" title=\"Refresh\" alt=\"REFRESH\"/>") + "   \r\n  <img class=\"PGH_R\" src=\"{4}\" onclick=\"{1}.ToggleHelp(this)\" title=\"Toggle help\" alt=\"HELP\"/>  \r\n</div>", ClientID, Parent.ClientID, GetImagePath("off.gif"), GetImagePath("refresh.gif"), base.ParentGrid.ShowHelp ? GetImagePath("help.gif") : GetImagePath("helpoff.gif"));
			writer.Write("<div class=\"PGS PGS_{0}\" id=\"{0}_scr\">", base.ParentGrid.ClientID);
		}
	}

	private class PropertyGridFooter : GridControl
	{
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			ID = "foot";
		}

		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("</div>");
			writer.Write("<div class=\"PGF PGF_{2}\"{1}><span id=\"{0}\"></span></div>", ClientID, base.ParentGrid.ShowHelp ? "" : "style='display:none'", base.ParentGrid.ClientID);
			writer.Write("\r\n<div class=\"PGF2 PGF2_{1}\">\r\n<span style=\"float:right;margin-right:1px\"><img id=\"{1}_active\" src=\"{2}\" style=\"display:none\" title=\"Busy...\" alt=\"BUSY\"/>{0}</span>\r\n<span style=\"float:left;margin-left:2px\"></span>\r\n</div>", base.ParentGrid.ReadOnly ? ("<img src=\"" + GetImagePath("lock.gif") + "\" title=\"Values cannot be modified\" alt=\"LOCK\"/>") : "", Parent.ClientID, GetImagePath("active.gif"));
		}
	}

	private class PropertyGridCategory : GridControl
	{
		private string catname;

		public string CategoryName
		{
			get
			{
				return catname;
			}
			set
			{
				catname = value;
			}
		}

		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("\r\n<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" width=\"100%\">\r\n    <tr><td>\r\n        <div class=\"PGC PGC_{2}\">\r\n        <div class=\"PGC_OPEN PGC_OPEN_{2}\" ></div>\r\n            <div class=\"PGC_HEAD PGC_HEAD_{2}\"><span>{0}</span></div>\r\n        </div>\r\n    </td></tr>\r\n    <tr><td>\r\n        <div id=\"{1}\" class=\"PGC_WRAP\">\r\n            <table cellspacing=\"0\" cellpadding=\"0\" border=\"0\" width=\"100%\">\r\n", CategoryName, ClientID, base.ParentGrid.ClientID);
			RenderChildren(writer);
			writer.Write("\r\n            </table>\r\n        </div>\r\n    </td></tr>\r\n</table>");
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			ID = "cat" + checked(base.ParentGrid.catcounter++);
		}
	}

	private class PropertyGridItem : GridControl
	{
		private readonly PropertyDescriptor propdesc;

		internal string controlid;

		internal ArrayList subitems = new ArrayList();

		protected bool HasSubItems => subitems.Count > 0;

		protected bool IsParentItem => !IsSubItem;

		protected virtual bool IsSubItem => false;

		protected virtual bool IsMultiselectItem
		{
			get
			{
				if (propdesc.PropertyType.IsEnum)
				{
					return propdesc.Attributes[typeof(FlagsAttribute)] != null;
				}
				return false;
			}
		}

		protected virtual bool IsPickerItem => propdesc.PropertyType == typeof(Color);

		public string Name => propdesc.Name;

		public PropertyDescriptor Descriptor => propdesc;

		public string PropertyValue
		{
			get
			{
				if (propdesc.Converter.CanConvertTo(typeof(string)))
				{
					string text = SPHttpUtility.HtmlEncode(propdesc.Converter.ConvertToString(propdesc.GetValue(SelectedObject)));
					if (text != propdesc.PropertyType.FullName)
					{
						return text;
					}
					return string.Empty;
				}
				return SPHttpUtility.HtmlEncode(propdesc.GetValue(SelectedObject).ToString());
			}
			set
			{
				object obj = SelectedObject;
				if (string.IsNullOrEmpty(value) && propdesc.PropertyType.IsPrimitive && propdesc.PropertyType != typeof(string))
				{
					propdesc.ResetValue(obj);
				}
				else
				{
					DummyTypeDescriptorContext context = new DummyTypeDescriptorContext(obj, propdesc);
					object value2 = propdesc.Converter.ConvertFromString(context, value);
					if (obj is Font originalFont)
					{
						obj = CreateFont(originalFont, propdesc, value2);
					}
					else
					{
						propdesc.SetValue(obj, value2);
					}
				}
				if (IsSubItem)
				{
					PropertyGridItem parentItem = ((PropertyGridSubItem)this).ParentItem;
					parentItem.Descriptor.SetValue(parentItem.SelectedObject, obj);
				}
				else
				{
					base.ParentGrid.CreateGrid();
				}
			}
		}

		public virtual object SelectedObject => base.ParentGrid.SelectedObject;

		public PropertyGridItem(PropertyDescriptor propdesc)
		{
			this.propdesc = propdesc;
		}

		protected virtual bool GetValueExcluded(string propertyName, string value)
		{
			return base.ParentGrid.ExcludedValues.Contains(string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { propertyName, value }));
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (IsParentItem && HasSubItems)
			{
				ID = "sub" + checked(base.ParentGrid.subcounter++);
			}
		}

		private void RenderEditor(HtmlTextWriter writer)
		{
			//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dc: Expected O, but got Unknown
			checked
			{
				if ((!propdesc.IsReadOnly && !base.ParentGrid.ReadOnly) || (propdesc.ComponentType == typeof(Font) && propdesc.Name != "GdiCharSet" && propdesc.Name != "GdiVerticalFont"))
				{
					TypeConverter converter = propdesc.Converter;
					DummyTypeDescriptorContext context = new DummyTypeDescriptorContext(SelectedObject, propdesc);
					if (converter.GetStandardValuesSupported(context) && (!propdesc.PropertyType.IsPrimitive || propdesc.PropertyType == typeof(bool)))
					{
						string propertyValue = PropertyValue;
						writer.Write("<a onclick=\"{4}{2}.BeginEdit(this);{3} return false;\" href=\"#\" title=\"{5}\"><span id=\"{0}\">{1}</span></a>", controlid, propertyValue, base.ParentGrid.ClientID, IsPickerItem ? (base.ParentGrid.ClientID + ".OpenPicker(this); ") : "", IsMultiselectItem ? "this.parentNode.style.overflow = 'visible';" : "", SPUtility.GetLocalizedString("$Resources:mosschart, propertiesAdvanced_aspx_ClickToEdit_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
						if (propdesc.PropertyType == typeof(Color))
						{
							writer.Write("<input type=\"text\" style=\"display:none\" onclick=\"{0}.OpenPicker(this)\" onkeydown=\"{0}.ClosePicker(this); return {0}.HandleKey(this,event)\"/>", base.ParentGrid.ClientID);
							writer.Write("<br style=\"display:none\" />");
							writer.Write("<div class=\"PGI_PK_VALUE_div PGI_PK_VALUE_div_{0}\" style=\"display:none\" >", base.ParentGrid.ClientID);
							writer.Write("<table>");
							Color[] predefinedColorsOrder = ColorImageGenerator.PredefinedColorsOrder;
							foreach (Color color in predefinedColorsOrder)
							{
								string name = color.Name;
								if (!GetValueExcluded(Name, name))
								{
									writer.Write("<tr onclick=\"{0}.ClosePicker(this.parentNode.parentNode.parentNode, '{1}');\">", base.ParentGrid.ClientID, name);
									writer.Write("<td width=\"22px\" style=\"background-color:{0}\"></td>", name);
									writer.Write("<td>{0}</td>", name);
									writer.Write("</tr>");
								}
							}
							writer.Write("</table></div>");
							return;
						}
						if (IsMultiselectItem)
						{
							TypeConverter.StandardValuesCollection standardValues = converter.GetStandardValues(context);
							StringCollection stringCollection = new StringCollection();
							stringCollection.AddRange(propertyValue.Replace(" ", "").Split(','));
							writer.Write("<select multiple=\"multiple\" style=\"display:none;height:{1}px\" ondblclick=\"{0}.FinishEdit(this); {2}\" onkeydown=\"return {0}.HandleKey(this,event)\" onblur=\"{0}.FinishEdit(this); {2}\">", base.ParentGrid.ClientID, Math.Min(standardValues.Count, 10) * GetFontHeight(base.ParentGrid.fontfamily, base.ParentGrid.fontsize) + 5, "this.parentNode.style.overflow = 'hidden';");
							foreach (object item in standardValues)
							{
								string text = converter.ConvertToString(item);
								if (!GetValueExcluded(Name, text))
								{
									if (stringCollection.Contains(text))
									{
										writer.Write("<option selected=\"selected\">{0}</option>", text);
									}
									else
									{
										writer.Write("<option>{0}</option>", text);
									}
								}
							}
							writer.Write("</select>");
							return;
						}
						writer.Write("<select style=\"display:none\" onblur=\"{0}.CancelEdit(this)\" onchange=\"{0}.EndEdit(this); return {0}.HandleKey(this,event);\">", base.ParentGrid.ClientID);
						foreach (object standardValue in converter.GetStandardValues(context))
						{
							string text2 = converter.ConvertToString(standardValue);
							if (!GetValueExcluded(Name, text2))
							{
								if (text2 == propertyValue)
								{
									writer.Write("<option selected=\"selected\">{0}</option>", text2);
								}
								else
								{
									writer.Write("<option>{0}</option>", text2);
								}
							}
						}
						writer.Write("</select>");
					}
					else if (string.Compare(propdesc.Name, "FormatLocaleOverride", StringComparison.OrdinalIgnoreCase) == 0)
					{
						writer.Write("<a onclick=\"{2}.BeginEdit(this);return false\" href=\"#\" title=\"{3}\"><span id=\"{0}\">{1}</span></a>", controlid, PropertyValue, base.ParentGrid.ClientID, SPUtility.GetLocalizedString("$Resources:mosschart, propertiesAdvanced_aspx_ClickToEdit_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
						writer.Write("<select style=\"display:none\" onblur=\"{0}.CancelEdit(this)\" onchange=\"{0}.EndEdit(this); return {0}.HandleKey(this,event);\">", base.ParentGrid.ClientID);
						SPRegionalSettings regionalSettings = SPContext.Current.Web.RegionalSettings;
						SPLocaleCollection locales = regionalSettings.Locales;
						writer.Write("<option value=\"0\" {0}>{1}</option>", (string.Compare(PropertyValue, "Default", StringComparison.OrdinalIgnoreCase) == 0) ? "selected='selected'" : "", "Default");
						foreach (SPLocale item2 in (SPBaseCollection)locales)
						{
							SPLocale val = item2;
							if (string.Compare(PropertyValue, val.DisplayName, StringComparison.OrdinalIgnoreCase) == 0)
							{
								writer.Write("<option selected=\"selected\">{0}</option>", val.DisplayName);
							}
							else
							{
								writer.Write("<option>{0}</option>", val.DisplayName);
							}
						}
						writer.Write("</select>");
					}
					else if (converter.CanConvertFrom(typeof(string)))
					{
						writer.Write("<a onclick=\"{2}.BeginEdit(this);return false\" href=\"#\" title=\"{3}\"><span id=\"{0}\">{1}</span></a>", controlid, PropertyValue, base.ParentGrid.ClientID, SPUtility.GetLocalizedString("$Resources:mosschart, propertiesAdvanced_aspx_ClickToEdit_Text;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
						writer.Write("<input onkeydown=\"return {0}.HandleKey(this,event)\" onblur=\"{0}.CancelEdit(this)\" style=\"display:none\" type=\"text\" onchange=\"{0}.EndEdit(this)\" />", base.ParentGrid.ClientID);
					}
					else
					{
						writer.Write("<span title=\"{1}\"><span id=\"{0}\" style=\"color:gray\">{1}</span></span>", controlid, PropertyValue);
					}
				}
				else
				{
					writer.Write("<span title=\"{1}\"><span id=\"{0}\" style=\"color:gray\">{1}</span></span>", controlid, PropertyValue);
				}
			}
		}

		protected override void Render(HtmlTextWriter writer)
		{
			string text = "PGI_VALUE";
			if (IsPickerItem)
			{
				text = "PGI_PK_VALUE";
			}
			else if (IsMultiselectItem)
			{
				text = "PGI_MS_VALUE";
			}
			writer.Write("\r\n<tr><td>\r\n<div class=\"PGI PGI_{3}\">\r\n<div class=\"PGI_{1} PGI_{1}_{3}\"></div>\r\n<div onclick=\"{3}.ShowHelp(this);return false\" class=\"PGI_NAME{2} PGI_NAME{2}_{3}\" title=\"{5}\"><span>{0}</span></div><div class=\"{4} {4}_{3}\">", propdesc.DisplayName, (!HasSubItems) ? "NONE" : "CLOSED", IsSubItem ? "_SUB" : string.Empty, base.ParentGrid.ClientID, text, SPUtility.GetLocalizedString("$Resources:mosschart,propertiesAdvanced_aspx_ClickForHelp_Text;", "mosschart", checked((uint)CultureInfo.CurrentUICulture.LCID)));
			RenderEditor(writer);
			writer.Write("</div></div></td></tr>");
			if (IsParentItem)
			{
				RenderChildren(writer);
			}
		}

		public void ResetValue()
		{
			propdesc.ResetValue(SelectedObject);
			if (IsSubItem)
			{
				PropertyGridItem parentItem = ((PropertyGridSubItem)this).ParentItem;
				parentItem.Descriptor.SetValue(parentItem.SelectedObject, SelectedObject);
			}
		}

		protected static Font CreateFont(Font originalFont, PropertyDescriptor property, object value)
		{
			string familyName = originalFont.Name;
			bool flag = originalFont.Bold;
			float emSize = originalFont.Size;
			bool flag2 = originalFont.Italic;
			bool flag3 = originalFont.Strikeout;
			bool flag4 = originalFont.Underline;
			GraphicsUnit unit = originalFont.Unit;
			switch (property.Name)
			{
			case "Name":
				familyName = value.ToString();
				break;
			case "Size":
				emSize = float.Parse(value.ToString(), CultureInfo.InvariantCulture);
				break;
			case "Bold":
				flag = bool.Parse(value.ToString());
				break;
			case "Italic":
				flag2 = bool.Parse(value.ToString());
				break;
			case "Strikeout":
				flag3 = bool.Parse(value.ToString());
				break;
			case "Underline":
				flag4 = bool.Parse(value.ToString());
				break;
			case "Unit":
				unit = (GraphicsUnit)Enum.Parse(typeof(GraphicsUnit), value.ToString());
				break;
			}
			FontStyle fontStyle = FontStyle.Regular;
			if (flag)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (flag2)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (flag3)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if (flag4)
			{
				fontStyle |= FontStyle.Underline;
			}
			originalFont.Dispose();
			return new Font(familyName, emSize, fontStyle, unit);
		}
	}

	private class PropertyGridSubItem : PropertyGridItem
	{
		private PropertyGridItem parentitem;

		public override object SelectedObject => parentitem.Descriptor.GetValue(base.SelectedObject);

		public PropertyGridItem ParentItem => parentitem;

		protected override bool IsSubItem => true;

		public PropertyGridSubItem(PropertyDescriptor pd, PropertyGridItem parentitem)
			: base(pd)
		{
			this.parentitem = parentitem;
		}

		protected override bool GetValueExcluded(string propertyName, string value)
		{
			return base.ParentGrid.ExcludedValues.Contains(string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", new object[3] { ParentItem.Name, propertyName, value }));
		}
	}

	private class SubItems : Control
	{
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<div id=\"{0}\" style=\"display:none\">", Parent.ClientID);
			RenderChildren(writer);
			writer.Write("</div>");
		}
	}

	private class DummyTypeDescriptorContext : ITypeDescriptorContext, IServiceProvider
	{
		private object instance;

		private PropertyDescriptor propertyDescriptor;

		public IContainer Container => null;

		public object Instance => instance;

		public PropertyDescriptor PropertyDescriptor => propertyDescriptor;

		public DummyTypeDescriptorContext(object instance, PropertyDescriptor propertyDescriptor)
		{
			this.instance = instance;
			this.propertyDescriptor = propertyDescriptor;
		}

		public void OnComponentChanged()
		{
		}

		public bool OnComponentChanging()
		{
			return true;
		}

		public object GetService(Type serviceType)
		{
			return null;
		}
	}

	private string _callbackArg;

	private string fontfamily = "Verdana";

	private FontUnit fontsize = new FontUnit("8pt", CultureInfo.InvariantCulture);

	private Color bgcolor = Color.Gainsboro;

	private Color headercolor = Color.DimGray;

	private Color color = Color.Black;

	private Color itembgcolor = Color.White;

	private Color selcolor = Color.LightSteelBlue;

	private int width = 300;

	private int scrollableheight = 300;

	private int scrollbarwidth = 18;

	private bool isreadonly;

	private bool showhelp;

	private bool scrollable;

	private bool livemodeenabled = true;

	private int interval = 3000;

	private StringCollection excludedValues = new StringCollection();

	private StringCollection excludedProperties = new StringCollection();

	private StringCollection excludedCategories = new StringCollection();

	private StringCollection dynamicProperties = new StringCollection();

	private object selobj;

	private ArrayList proplist = new ArrayList();

	private Hashtable properties = new Hashtable();

	private ArrayList catlist = new ArrayList();

	private int catcounter;

	private int subcounter;

	private int itemcounter;

	[Browsable(false)]
	public override bool EnableViewState
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.EnableViewState;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.EnableViewState = false;
		}
	}

	[Category("Behavior")]
	[DefaultValue(3000)]
	public int UpdateInterval
	{
		get
		{
			return interval;
		}
		set
		{
			interval = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(false)]
	[Description("Gets or sets the value indicating whether the PropertyGrid shows help for the selected item on the footer.")]
	public bool ShowHelp
	{
		get
		{
			return showhelp;
		}
		set
		{
			showhelp = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(false)]
	[Description("Gets or sets the value indicating whether this PropertyGrid provides a scrollable region for the property items.")]
	public bool IsScrollable
	{
		get
		{
			return scrollable;
		}
		set
		{
			scrollable = value;
		}
	}

	[Category("Behavior")]
	[DefaultValue(false)]
	[Description("Gets or sets the value indicating whether this PropertyGrid is read only.")]
	public bool ReadOnly
	{
		get
		{
			return isreadonly;
		}
		set
		{
			isreadonly = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(300)]
	[Description("Gets or sets the width of the PropertyGrid.")]
	public int Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(300)]
	[Description("Gets the height of the scrollable region. IsScrollable property must be true to use this feature.")]
	public int ScrollableHeight
	{
		get
		{
			return scrollableheight;
		}
		set
		{
			scrollableheight = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(typeof(Color), "Gainsboro")]
	[Description("Gets or sets the background color.")]
	[TypeConverter(typeof(WebColorConverter))]
	public Color BackgroundColor
	{
		get
		{
			return bgcolor;
		}
		set
		{
			bgcolor = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(typeof(Color), "DimGray")]
	[Description("Gets or sets the header foreground color.")]
	[TypeConverter(typeof(WebColorConverter))]
	public Color HeaderForeColor
	{
		get
		{
			return headercolor;
		}
		set
		{
			headercolor = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(typeof(Color), "Black")]
	[Description("Gets or sets the color of the font.")]
	[TypeConverter(typeof(WebColorConverter))]
	public Color ForeColor
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(typeof(Color), "White")]
	[Description("Gets or sets the background color of the grid items.")]
	[TypeConverter(typeof(WebColorConverter))]
	public Color ItemBackgroundColor
	{
		get
		{
			return itembgcolor;
		}
		set
		{
			itembgcolor = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(typeof(Color), "LightSteelBlue")]
	[Description("Gets or sets the selection color.")]
	[TypeConverter(typeof(WebColorConverter))]
	public Color SelectionColor
	{
		get
		{
			return selcolor;
		}
		set
		{
			selcolor = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue("Verdana")]
	[Description("Gets or sets the font family of the control.")]
	[TypeConverter(typeof(FontConverter.FontNameConverter))]
	public string FontFamily
	{
		get
		{
			return fontfamily;
		}
		set
		{
			fontfamily = value;
		}
	}

	[Category("Appearance")]
	[DefaultValue(typeof(FontUnit), "8pt")]
	[Description("Gets or sets the font size of the control.")]
	public FontUnit FontSize
	{
		get
		{
			return fontsize;
		}
		set
		{
			fontsize = value;
		}
	}

	[Category("Data")]
	[Description("Gets or sets the collection of values to exclude from the list of available values. Examples: BackColor.Transparent, Font.Name.Wingdings (for sub properties).")]
	[TypeConverter(typeof(TypeConverter.StandardValuesCollection))]
	public StringCollection ExcludedValues
	{
		get
		{
			return excludedValues;
		}
		set
		{
			excludedValues = ((value != null) ? value : new StringCollection());
		}
	}

	[Category("Data")]
	[Description("Gets or sets the collection of properties to exclude. To hide properties of subclasses, use 'Subclass.Property' format.")]
	[TypeConverter(typeof(TypeConverter.StandardValuesCollection))]
	public StringCollection ExcludedProperties
	{
		get
		{
			return excludedProperties;
		}
		set
		{
			excludedProperties = ((value != null) ? value : new StringCollection());
		}
	}

	[Category("Data")]
	[Description("Gets or sets the collection of categories to exclude with their properties.")]
	public StringCollection ExcludedCategories
	{
		get
		{
			return excludedCategories;
		}
		set
		{
			excludedCategories = ((value != null) ? value : new StringCollection());
		}
	}

	[Category("Data")]
	[Description("Gets or sets the collection of dynamic properties that make the PropertyGrid reload and repopulate after changing.")]
	public StringCollection DynamicProperties
	{
		get
		{
			return dynamicProperties;
		}
		set
		{
			dynamicProperties = ((value != null) ? value : new StringCollection());
		}
	}

	[Category("Behavior")]
	[DefaultValue(true)]
	[Description("Gets or sets the value indicating whether the Live mode is enabled.")]
	public bool LiveModeEnabled
	{
		get
		{
			return livemodeenabled;
		}
		set
		{
			livemodeenabled = value;
		}
	}

	[Browsable(false)]
	public object SelectedObject
	{
		get
		{
			return selobj;
		}
		set
		{
			if (selobj != value)
			{
				selobj = value;
				CreateGrid();
			}
		}
	}

	public event PropertyGridCallbackEventHandler ValueSet;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Visible || (base.Site != null && base.Site.DesignMode))
		{
			bool flag = false;
			writer.Write(arg1: ((base.Site != null && base.Site.DesignMode) || Page.Request.Browser.Browser == "IE") ? "" : " style='padding-right:2px'", format: "<div id=\"{0}\"{1} class=\"PG PG_{0}\">", arg0: ClientID);
			RenderChildren(writer);
			writer.Write("</div>");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!Page.IsCallback && Visible)
		{
			if (base.Site != null && base.Site.DesignMode)
			{
				if (!Page.ClientScript.IsClientScriptBlockRegistered("PropertyGrid_Design"))
				{
					Page.ClientScript.RegisterClientScriptBlock(typeof(Page), "PropertyGrid_Design", "<LINK src=\"" + GetCssPath() + "\" type=\"text/css\"></LINK>");
				}
			}
			else
			{
				if (!Page.ClientScript.IsClientScriptBlockRegistered("PropertyGrid_script"))
				{
					Page.ClientScript.RegisterClientScriptBlock(typeof(Page), "PropertyGrid_script", "<script src=\"" + GetScriptPath() + "\" type=\"text/javascript\"></script>");
				}
				if (!Page.ClientScript.IsStartupScriptRegistered(ClientID + "_load"))
				{
					Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID + "_load", string.Format(CultureInfo.InvariantCulture, "\r\n<script type=\"text/javascript\">\r\n{0}.UpdateDescription();\r\nPropertyGridCallback = \r\n{{\r\n    Send: function (id, method, args, callBack, state)\r\n    {{\r\n        {1}\r\n    }}\r\n}};\r\n</script>", new object[2]
					{
						ClientID,
						Page.ClientScript.GetCallbackEventReference(this, "method + ':' + args", "callBack", "", "state", useAsync: true)
					}));
				}
				if (!Page.ClientScript.IsClientScriptBlockRegistered(ClientID + "_stylesheet"))
				{
					Page.ClientScript.RegisterClientScriptBlock(typeof(Page), ClientID + "_stylesheet", "<link href=\"" + GetCssPath() + "\" type=\"text/css\" rel=\"stylesheet\" />");
				}
				if (!Page.ClientScript.IsClientScriptBlockRegistered(ClientID + "_init"))
				{
					ArrayList arrayList = new ArrayList();
					foreach (PropertyGridItem item in proplist)
					{
						arrayList.Add("'" + item.controlid.Replace(ClientID + "_", string.Empty) + "'");
					}
					string text = string.Join(",", arrayList.ToArray(typeof(string)) as string[]);
					ArrayList arrayList2 = new ArrayList();
					foreach (PropertyGridCategory item2 in catlist)
					{
						arrayList2.Add("'" + item2.ClientID.Replace(ClientID + "_cat", string.Empty) + "'");
					}
					string text2 = string.Join(",", arrayList2.ToArray(typeof(string)) as string[]);
					int num = checked(GetFontHeight(fontfamily, fontsize) + 5);
					Page.ClientScript.RegisterClientScriptBlock(typeof(Page), ClientID + "_init", string.Format(CultureInfo.InvariantCulture, "\r\n<script type=\"text/javascript\">\r\nvar {0} = new PropertyGrid('{0}','{1}',[{4}],'{2}','{3}',[{5}],'{6}','{7}','{8}','{9}','{10}','{11}',{12},'{13}','{14}','{15}',{16},'{17}','{18}','{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}');\r\n{0}.ApplyStyles(document.styleSheets[document.styleSheets.length - 1]);\r\n</script>", ClientID, Page.Form.ClientID, CSSColor(selcolor), CSSColor(itembgcolor), text, text2, width, scrollableheight, scrollable, scrollbarwidth, CSSColor(bgcolor), CSSColor(headercolor), num, CSSColor(color), fontfamily, fontsize, interval, GetImagePath("collapse.gif"), GetImagePath("collapse2.gif"), GetImagePath("expand.gif"), GetImagePath("expand2.gif"), GetImagePath("help.gif"), GetImagePath("helpoff.gif"), GetImagePath("off.gif"), GetImagePath("on.gif"), GetImagePath("refresh.gif"), GetImagePath("unfresh.gif")));
				}
			}
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		_callbackArg = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string ICallbackEventHandler.GetCallbackResult()
	{
		return RaiseCallbackEvent(_callbackArg);
	}

	private string RaiseCallbackEvent(string eventArgument)
	{
		string[] array = eventArgument.Split(new char[1] { ':' }, 2);
		string text = array[0];
		string text2 = ((array.Length > 1) ? array[1] : string.Empty);
		string[] array2 = text2.Split(new char[1] { ',' }, 2);
		string[] values = null;
		string error = null;
		bool flag = true;
		switch (text)
		{
		case "GetValues":
			try
			{
				values = GetValues();
			}
			catch (Exception ex3)
			{
				error = ex3.Message;
			}
			break;
		case "SetValueForClientSide":
			if (array2.Length != 2)
			{
				break;
			}
			try
			{
				if (this.ValueSet != null)
				{
					flag = this.ValueSet(this, new PropertyGridCallbackEventArgs(array2[0], array2[1], GetValue(array2[0])));
				}
				if (flag)
				{
					values = SetValueForClientSide(array2[0], array2[1]);
				}
			}
			catch (Exception ex2)
			{
				error = ex2.Message;
			}
			break;
		case "GetDescription":
			try
			{
				values = GetDescription(text2);
			}
			catch (Exception ex)
			{
				error = ex.Message;
			}
			break;
		}
		return GetResultString(values, error);
	}

	private static string GetResultString(string[] values, string error)
	{
		try
		{
			return GetValuesAndError(values, error);
		}
		catch (Exception ex)
		{
			return GetValuesAndError(null, ex.Message);
		}
	}

	private static string GetValuesAndError(string[] values, string error)
	{
		return string.Format(CultureInfo.InvariantCulture, "{{\"value\":{0},\"error\":{1}}}", new object[2]
		{
			JavaScriptUtil.WrapStringArray(values),
			JavaScriptUtil.WrapString(error)
		});
	}

	public void SetValue(string id, string value)
	{
		if (!ReadOnly)
		{
			PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
			propertyGridItem.PropertyValue = value;
		}
	}

	private string[] SetValueForClientSide(string id, string val)
	{
		if (!ReadOnly)
		{
			PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
			propertyGridItem.PropertyValue = val;
			if (DynamicProperties.Contains(propertyGridItem.Name))
			{
				return new string[0];
			}
		}
		return GetValues();
	}

	public string ResetValue(string id)
	{
		PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
		if (!ReadOnly)
		{
			propertyGridItem.ResetValue();
		}
		return propertyGridItem.PropertyValue;
	}

	public PropertyDescriptor GetDescriptor(string id)
	{
		PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
		return propertyGridItem.Descriptor;
	}

	public string GetValue(string id)
	{
		PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
		return propertyGridItem.PropertyValue;
	}

	public Type GetPropertyType(string id)
	{
		return ((PropertyGridItem)properties[ClientID + "_" + id]).Descriptor.PropertyType;
	}

	public string GetPropertyName(string id)
	{
		string text = "";
		PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
		while (propertyGridItem is PropertyGridSubItem)
		{
			text = "." + propertyGridItem.Name + text;
			propertyGridItem = ((PropertyGridSubItem)propertyGridItem).ParentItem;
		}
		return propertyGridItem.Name + text;
	}

	private string[] GetValues()
	{
		string[] array = new string[proplist.Count];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = (proplist[i] as PropertyGridItem).PropertyValue;
		}
		return array;
	}

	private string[] GetDescription(string id)
	{
		PropertyGridItem propertyGridItem = properties[ClientID + "_" + id] as PropertyGridItem;
		PropertyDescriptor descriptor = propertyGridItem.Descriptor;
		return new string[2]
		{
			descriptor.DisplayName + " : " + descriptor.PropertyType.Name,
			descriptor.Description
		};
	}

	private static string GetImagePath(string imageFileName)
	{
		return Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Images/PropertyGrid/" + imageFileName;
	}

	private static string GetScriptPath()
	{
		return Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/PropertyGrid.js";
	}

	private static string GetCssPath()
	{
		return Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/PropertyGrid.css";
	}

	private static string CSSColor(Color c)
	{
		return string.Format(CultureInfo.InvariantCulture, "#{0:X2}{1:X2}{2:X2}", new object[3] { c.R, c.G, c.B });
	}

	private static int GetFontHeight(string family, FontUnit fontsize)
	{
		GraphicsUnit unit = GraphicsUnit.Point;
		float emSize = 8f;
		switch (fontsize.Unit.Type)
		{
		case UnitType.Cm:
			unit = GraphicsUnit.Millimeter;
			emSize = (float)fontsize.Unit.Value * 10f;
			break;
		case UnitType.Inch:
			unit = GraphicsUnit.Inch;
			emSize = (float)fontsize.Unit.Value;
			break;
		case UnitType.Mm:
			unit = GraphicsUnit.Millimeter;
			emSize = (float)fontsize.Unit.Value;
			break;
		case UnitType.Pica:
			unit = GraphicsUnit.Point;
			emSize = (float)fontsize.Unit.Value * 12f;
			break;
		case UnitType.Pixel:
			unit = GraphicsUnit.Pixel;
			emSize = (float)fontsize.Unit.Value;
			break;
		case UnitType.Point:
			unit = GraphicsUnit.Point;
			emSize = (float)fontsize.Unit.Value;
			break;
		}
		checked
		{
			using Font font = new Font(family, emSize, unit);
			int height = font.Height;
			return height + unchecked(height % 2);
		}
	}

	private void CreateGrid()
	{
		if (selobj == null)
		{
			return;
		}
		Controls.Clear();
		properties.Clear();
		proplist.Clear();
		itemcounter = (catcounter = (subcounter = 0));
		Controls.Add(new PropertyGridHeader());
		Hashtable hashtable = new Hashtable();
		checked
		{
			foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(selobj))
			{
				if (!property.IsBrowsable || ExcludedProperties.Contains(property.Name) || ExcludedCategories.Contains(property.Category) || property.PropertyType.GetInterface(typeof(ICollection).Name) != null)
				{
					continue;
				}
				string category = property.Category;
				Hashtable hashtable2 = hashtable[category] as Hashtable;
				if (hashtable2 == null)
				{
					hashtable2 = (Hashtable)(hashtable[category] = new Hashtable());
				}
				try
				{
					PropertyGridItem propertyGridItem = new PropertyGridItem(property);
					propertyGridItem.controlid = ClientID + "_" + itemcounter++;
					properties[propertyGridItem.controlid] = propertyGridItem;
					object obj = selobj;
					object value = null;
					try
					{
						value = property.GetValue(obj);
					}
					catch
					{
					}
					if (property.Converter.GetPropertiesSupported())
					{
						DummyTypeDescriptorContext context = new DummyTypeDescriptorContext(obj, property);
						foreach (PropertyDescriptor property2 in property.Converter.GetProperties(context, value))
						{
							if (property2.IsBrowsable && !ExcludedProperties.Contains(property.Name + "." + property2.Name))
							{
								PropertyGridItem propertyGridItem2 = new PropertyGridSubItem(property2, propertyGridItem);
								propertyGridItem2.controlid = ClientID + "_" + itemcounter++;
								propertyGridItem.subitems.Add(propertyGridItem2);
								properties[propertyGridItem2.controlid] = propertyGridItem2;
							}
						}
					}
					hashtable2.Add(property.Name, propertyGridItem);
				}
				catch (Exception obj3)
				{
					Page.Response.Write(obj3);
				}
			}
			catlist.Clear();
			ArrayList arrayList = new ArrayList(hashtable.Keys);
			arrayList.Sort();
			HtmlContainerControl htmlContainerControl = new HtmlGenericControl("div");
			htmlContainerControl.ID = "cats";
			Controls.Add(htmlContainerControl);
			foreach (string item in arrayList)
			{
				PropertyGridCategory propertyGridCategory = new PropertyGridCategory();
				propertyGridCategory.CategoryName = item;
				catlist.Add(propertyGridCategory);
				htmlContainerControl.Controls.Add(propertyGridCategory);
				Hashtable hashtable4 = hashtable[item] as Hashtable;
				ArrayList arrayList2 = new ArrayList(hashtable4.Keys);
				arrayList2.Sort();
				foreach (string item2 in arrayList2)
				{
					PropertyGridItem propertyGridItem3 = hashtable4[item2] as PropertyGridItem;
					proplist.Add(propertyGridItem3);
					propertyGridCategory.Controls.Add(propertyGridItem3);
					if (propertyGridItem3.subitems.Count <= 0)
					{
						continue;
					}
					SubItems subItems = new SubItems();
					propertyGridItem3.Controls.Add(subItems);
					foreach (PropertyGridItem subitem in propertyGridItem3.subitems)
					{
						subItems.Controls.Add(subitem);
						proplist.Add(subitem);
					}
				}
			}
			Controls.Add(new PropertyGridFooter());
		}
	}
}
