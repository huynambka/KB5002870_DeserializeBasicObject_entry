using System;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.Design.MobileControls;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

internal sealed class TemplateEditingUI
{
	internal sealed class TemplateRegion : TemplatedEditableDesignerRegion
	{
		private TemplateDefinition _template;

		private TemplateEditingUI _templateEditingUI;

		private int _templateGroupIndex;

		public override string Content
		{
			get
			{
				return _templateEditingUI.GetEditableDesignerRegionContent(this);
			}
			set
			{
				_templateEditingUI.SetEditableDesignerRegionContent(this, value);
			}
		}

		internal string ContainerName => _templateEditingUI.GetContainerName(_templateGroupIndex, _template);

		internal TemplateRegion(TemplateEditingUI templateEditingUI, int templateGroupIndex, ControlDesigner designer, TemplateDefinition template)
			: base(template)
		{
			_templateGroupIndex = templateGroupIndex;
			Description = string.Format(CultureInfo.InvariantCulture, SR.GetString(SR.Ids.DefaultTemplateDescription, CultureInfo.CurrentUICulture), new object[1] { template.Name });
			Description = SR.GetString(SR.Ids.DefaultTemplateWatermark, CultureInfo.CurrentUICulture);
			_templateEditingUI = templateEditingUI;
			_template = template;
			base.Properties[typeof(Control)] = _template.Properties[typeof(Control)];
		}
	}

	internal const string TemplateAttributeName = "_MWD_CurrentTemplate";

	private const string TemplateFrameHeaderContent = "<table cellspacing=0 cellpadding=0 style=\"{0};border:1px solid #A0A0A0\" {1}>\r\n              <tr>\r\n                <td style=\"vertical-align:middle;padding:2px 4px;height:17px;font-family:{2};font-style:{3};font-weight:{4};font-size:{5};text-decoration:{6};background-color:buttonface;color:#102040;background-image:url({7});background-repeat:repeat-x;border-bottom:1px solid #A0A0A0;\" nowrap=\"nowrap\">\r\n                  <span id=\"idControl\">{8}</span> - {9}\r\n                </td>\r\n              </tr>\r\n              <tr>\r\n                <td style=\"padding:0px 5px\" {10}>";

	private const string TemplateFrameFooterContent = "</td>\r\n              </tr>\r\n              </table>";

	private const string TemplateFrameTemplateContent = "<table cellspacing=0 cellpadding=0 style=\"margin:5px 0px; border:1px solid #A0A0A0;width:100%;height:100%\">\r\n                <tr>\r\n                  <td style=\"padding:2px 4px;height:17px;font-family:{0};font-style:{1};font-weight:{2};font-size:{3};text-decoration:{4};background-color:buttonface;color:#102040;background-image:url({5});background-repeat:repeat-x;border-bottom:1px solid #A0A0A0;\">\r\n                    {6}\r\n                  </td>\r\n                </tr>\r\n                <tr style=\"{7}\" {8}>\r\n                  <td {9}=\"{10}\" style=\"padding:4px;height:{11}px;vertical-align:top;{12}\" {13}>\r\n                  </td>\r\n                </tr>\r\n              </table>";

	private const int TemplateContentInitialHeight = 50;

	private static readonly string TemplateInfoToolTip = string.Empty;

	private static readonly string TemplateInfoIcon = string.Empty;

	private ElementDesigner _elementDesigner;

	private int _templateGroupIndex;

	private int _templateIndex;

	private Font _dialogFont;

	private Unit _width;

	private string _templateBackgroundIcon;

	internal ControlDesigner Designer => _elementDesigner.Designer as ControlDesigner;

	internal bool HasTemplates => Designer.TemplateGroups.Count > 0;

	internal Font SmartTasksFont => ((IWebSmartTasksProvider)_elementDesigner).GetPanelFont();

	internal IResourceUrlGenerator ResourceUrlGenerator => ((IWebSmartTasksProvider)_elementDesigner).GetServiceProvider().GetService(typeof(IResourceUrlGenerator)) as IResourceUrlGenerator;

	internal int TemplateGroupIndex => _templateGroupIndex;

	internal int TemplateIndex => _templateIndex;

	internal bool InTemplateMode => _templateGroupIndex != -1;

	internal string[] TemplateGroupNames
	{
		get
		{
			TemplateGroupCollection templateGroups = Designer.TemplateGroups;
			if (templateGroups != null)
			{
				int count = templateGroups.Count;
				string[] array = new string[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = templateGroups[i].GroupName;
				}
				return array;
			}
			return new string[0];
		}
	}

	internal TemplateEditingUI(ElementDesigner elementDesigner, Font dialogFont)
	{
		_elementDesigner = elementDesigner;
		_templateGroupIndex = -1;
		_templateIndex = -1;
		_dialogFont = dialogFont;
		_width = _elementDesigner.DefaultWidthForTemplateView;
		if (_width.Type == UnitType.Pixel && _width.Value < 250.0)
		{
			_width = new Unit(250);
		}
		_templateBackgroundIcon = ResourceUrlGenerator.GetResourceUrl(typeof(TemplateEditingUI), "TemplateHeaderBackground.gif");
	}

	private string CreateFrameContent()
	{
		Control control = Designer.Component as Control;
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = "width:" + _width.ToString(CultureInfo.InvariantCulture) + ";";
		string text2 = string.Empty;
		if (control is WebControl { CssClass: not null } webControl && webControl.CssClass.Length != 0)
		{
			text2 = "class=" + webControl.CssClass;
		}
		string text3 = "Verdana";
		string text4 = "normal";
		string text5 = "normal";
		string text6 = "11px";
		string text7 = "none";
		if (_dialogFont != null)
		{
			text3 = _dialogFont.FontFamily.Name;
			text6 = _dialogFont.SizeInPoints.ToString(CultureInfo.InvariantCulture) + "pt";
			if ((_dialogFont.Style & FontStyle.Bold) != FontStyle.Regular)
			{
				text5 = "bold";
			}
			if ((_dialogFont.Style & FontStyle.Italic) != FontStyle.Regular)
			{
				text4 = "italic";
			}
			if ((_dialogFont.Style & FontStyle.Strikeout) != FontStyle.Regular)
			{
				text7 = "line-through";
			}
			if ((_dialogFont.Style & FontStyle.Underline) != FontStyle.Regular)
			{
				text7 = "underline";
			}
		}
		string text8 = string.Empty;
		if (Designer is IMobileDesigner)
		{
			Type type = Designer.GetType();
			try
			{
				object obj = type.InvokeMember("CurrentChoice", BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, Designer, null, CultureInfo.InvariantCulture);
				if (obj is DeviceSpecificChoice)
				{
					string xmlns = ((DeviceSpecificChoice)obj).Xmlns;
					if (xmlns != null && xmlns.Length > 0)
					{
						text8 = "xmlns = \"" + xmlns + "\"";
					}
				}
			}
			catch (Exception)
			{
			}
		}
		TemplateGroup templateGroup = Designer.TemplateGroups[_templateGroupIndex];
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<table cellspacing=0 cellpadding=0 style=\"{0};border:1px solid #A0A0A0\" {1}>\r\n              <tr>\r\n                <td style=\"vertical-align:middle;padding:2px 4px;height:17px;font-family:{2};font-style:{3};font-weight:{4};font-size:{5};text-decoration:{6};background-color:buttonface;color:#102040;background-image:url({7});background-repeat:repeat-x;border-bottom:1px solid #A0A0A0;\" nowrap=\"nowrap\">\r\n                  <span id=\"idControl\">{8}</span> - {9}\r\n                </td>\r\n              </tr>\r\n              <tr>\r\n                <td style=\"padding:0px 5px\" {10}>", text, text2, text3, text4, text5, text6, text7, _templateBackgroundIcon, control.ID, templateGroup.GroupName.Replace("&", string.Empty), text8));
		string text9 = string.Empty;
		if (templateGroup.GroupStyle != null)
		{
			text9 = StyleToCss(templateGroup.GroupStyle);
		}
		string text10 = string.Empty;
		if (templateGroup.GroupStyle != null && templateGroup.GroupStyle.CssClass != null && templateGroup.GroupStyle.CssClass.Length != 0)
		{
			text10 = "class=" + templateGroup.GroupStyle.CssClass;
		}
		for (int i = 0; i < templateGroup.Templates.Length; i++)
		{
			if (_templateIndex != -1 && _templateIndex != i)
			{
				continue;
			}
			TemplateDefinition templateDefinition = templateGroup.Templates[i];
			if (templateDefinition != null)
			{
				string text11 = string.Empty;
				if (templateDefinition.Style != null && templateDefinition.Style.CssClass != null && templateDefinition.Style.CssClass.Length != 0)
				{
					text11 = "class=" + templateDefinition.Style.CssClass;
				}
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<table cellspacing=0 cellpadding=0 style=\"margin:5px 0px; border:1px solid #A0A0A0;width:100%;height:100%\">\r\n                <tr>\r\n                  <td style=\"padding:2px 4px;height:17px;font-family:{0};font-style:{1};font-weight:{2};font-size:{3};text-decoration:{4};background-color:buttonface;color:#102040;background-image:url({5});background-repeat:repeat-x;border-bottom:1px solid #A0A0A0;\">\r\n                    {6}\r\n                  </td>\r\n                </tr>\r\n                <tr style=\"{7}\" {8}>\r\n                  <td {9}=\"{10}\" style=\"padding:4px;height:{11}px;vertical-align:top;{12}\" {13}>\r\n                  </td>\r\n                </tr>\r\n              </table>", text3, text4, text5, text6, text7, _templateBackgroundIcon, SPHttpUtility.HtmlEncode(templateDefinition.Name), text9, text10, DesignerRegion.DesignerRegionAttributeName, Convert.ToString(i, CultureInfo.InvariantCulture), 50, StyleToCss(templateDefinition.Style), text11));
			}
		}
		stringBuilder.Append("</td>\r\n              </tr>\r\n              </table>");
		return stringBuilder.ToString();
	}

	private void CreateRegions(DesignerRegionCollection regions)
	{
		TemplateGroupCollection templateGroups = Designer.TemplateGroups;
		if (templateGroups != null && templateGroups.Count != 0)
		{
			TemplateGroup templateGroup = templateGroups[_templateGroupIndex];
			for (int i = 0; i < templateGroup.Templates.Length; i++)
			{
				regions.Add(new TemplateRegion(this, _templateGroupIndex, Designer, templateGroup.Templates[i]));
			}
		}
	}

	internal ViewRendering GetViewRendering()
	{
		DesignerRegionCollection regions = new DesignerRegionCollection();
		CreateRegions(regions);
		string content = CreateFrameContent();
		return new ViewRendering(content, regions);
	}

	private string GetEditableDesignerRegionContent(EditableDesignerRegion region)
	{
		TemplateDefinition templateDefinition = ((TemplateRegion)region).TemplateDefinition;
		return templateDefinition.Content;
	}

	internal bool HasSubTemplates(int templateGroupIndex)
	{
		TemplateGroupCollection templateGroups = Designer.TemplateGroups;
		if (templateGroups.Count > 0 && templateGroups[templateGroupIndex].Templates.Length > 0)
		{
			return true;
		}
		return false;
	}

	private string StyleToCss(System.Web.UI.WebControls.Style style)
	{
		if (style == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		Color foreColor = style.ForeColor;
		if (!foreColor.IsEmpty)
		{
			stringBuilder.Append("color:");
			stringBuilder.Append(ColorTranslator.ToHtml(foreColor));
			stringBuilder.Append(";");
		}
		foreColor = style.BackColor;
		if (!foreColor.IsEmpty)
		{
			stringBuilder.Append("background-color:");
			stringBuilder.Append(ColorTranslator.ToHtml(foreColor));
			stringBuilder.Append(";");
		}
		System.Web.UI.WebControls.FontInfo font = style.Font;
		string name = font.Name;
		if (name.Length != 0)
		{
			stringBuilder.Append("font-family:'");
			stringBuilder.Append(name);
			stringBuilder.Append("';");
		}
		if (font.Bold)
		{
			stringBuilder.Append("font-weight:bold;");
		}
		if (font.Italic)
		{
			stringBuilder.Append("font-style:italic;");
		}
		name = string.Empty;
		if (font.Underline)
		{
			name += "underline";
		}
		if (font.Strikeout)
		{
			name += " line-through";
		}
		if (font.Overline)
		{
			name += " overline";
		}
		if (name.Length != 0)
		{
			stringBuilder.Append("text-decoration:");
			stringBuilder.Append(name);
			stringBuilder.Append(';');
		}
		FontUnit size = font.Size;
		if (!size.IsEmpty)
		{
			stringBuilder.Append("font-size:");
			stringBuilder.Append(size.ToString(CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	internal void SwitchTemplate(string templateAttributeValue)
	{
		int num = -1;
		int num2 = -1;
		if (templateAttributeValue != null)
		{
			int num3 = templateAttributeValue.IndexOf(',');
			num = Convert.ToInt32(templateAttributeValue.Substring(0, num3), CultureInfo.InvariantCulture);
			num2 = Convert.ToInt32(templateAttributeValue.Substring(num3 + 1), CultureInfo.InvariantCulture);
			SwitchTemplate(num, num2, selectMe: false);
		}
	}

	internal void SwitchTemplate(int templateGroupIndex, int templateIndex, bool selectMe)
	{
		if (templateGroupIndex == _templateGroupIndex && templateIndex == _templateIndex)
		{
			return;
		}
		try
		{
			_elementDesigner.BlockViewUpdates = true;
			TemplateGroupCollection templateGroups = Designer.TemplateGroups;
			if (templateGroupIndex >= 0)
			{
				if (templateGroups != null && templateGroupIndex < templateGroups.Count && templateIndex < templateGroups[templateGroupIndex].Templates.Length)
				{
					_templateGroupIndex = templateGroupIndex;
					_templateIndex = templateIndex;
					_elementDesigner.FireTemplateModeChangedHandler(templateGroups[_templateGroupIndex]);
				}
			}
			else
			{
				_templateGroupIndex = -1;
				_templateIndex = -1;
				_elementDesigner.FireTemplateModeChangedHandler(null);
			}
			_elementDesigner.Element.OnSetDesignTimeAttribute("_MWD_CurrentTemplate", string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { _templateGroupIndex, _templateIndex }));
		}
		finally
		{
			_elementDesigner.BlockViewUpdates = false;
			_elementDesigner.UpdateView();
		}
		if (selectMe)
		{
			_elementDesigner.Element.SelectMe();
		}
	}

	private void SetEditableDesignerRegionContent(EditableDesignerRegion region, string content)
	{
		TemplateDefinition templateDefinition = ((TemplateRegion)region).TemplateDefinition;
		templateDefinition.Content = content;
		((IControlDesignerTag)_elementDesigner).SetDirty(dirty: true);
	}

	internal static string AlphaDigit(string input)
	{
		string result = "";
		if (input != null)
		{
			StringBuilder stringBuilder = new StringBuilder(input.Length);
			foreach (char c in input)
			{
				if (char.IsLetterOrDigit(c))
				{
					stringBuilder.Append(c);
				}
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	internal string GetContainerName(int templateGroupIndex, TemplateDefinition template)
	{
		TemplateGroupCollection templateGroups = Designer.TemplateGroups;
		StringBuilder stringBuilder = new StringBuilder();
		if (templateGroups.Count > 1)
		{
			stringBuilder.Append(AlphaDigit(templateGroups[templateGroupIndex].GroupName));
			stringBuilder.Append('.');
		}
		stringBuilder.Append(template.Name);
		return stringBuilder.ToString();
	}
}
