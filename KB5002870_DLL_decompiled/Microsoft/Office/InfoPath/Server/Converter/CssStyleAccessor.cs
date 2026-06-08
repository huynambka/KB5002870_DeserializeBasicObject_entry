using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class CssStyleAccessor
{
	private CssStyleAccessor()
	{
	}

	internal static object GetStyleProperty(AspxControl control, string property, CssStyleSearchOptions options)
	{
		List<object> list = new List<object>();
		GetStyleProperties(control, property, options, list);
		switch (list.Count)
		{
		case 0:
			return null;
		case 1:
			return list[0];
		default:
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			foreach (object item in list)
			{
				if (flag)
				{
					stringBuilder.Append(' ');
				}
				flag = true;
				stringBuilder.Append(item.ToString());
			}
			return stringBuilder.ToString();
		}
		}
	}

	private static void GetStyleProperties(AspxControl control, string property, CssStyleSearchOptions options, List<object> resultValues)
	{
		if ((options & CssStyleSearchOptions.LocalOnly) > CssStyleSearchOptions.Default)
		{
			if (control.CssClasses.OriginalStyleClassReference != null)
			{
				object styleProperty = GetStyleProperty(control.CssClasses.OriginalStyleClassReference.Style, property);
				if (styleProperty != null && ShouldContinueSearchForValues(property, resultValues))
				{
					resultValues.Add(styleProperty);
				}
			}
		}
		else
		{
			object obj = null;
			CssClassType[] cssClassTypes = AspxControlCssClasses.CssClassTypes;
			foreach (CssClassType key in cssClassTypes)
			{
				foreach (RuleSet item in control.CssClasses.ClassReferences[key])
				{
					object styleProperty2 = GetStyleProperty(item.Style, property);
					if (styleProperty2 != null)
					{
						obj = styleProperty2;
						if (CssStyle.IsMultiValueProperty(property))
						{
							resultValues.Add(styleProperty2);
						}
					}
				}
			}
			if (obj != null && !CssStyle.IsMultiValueProperty(property) && resultValues.Count == 0)
			{
				resultValues.Add(obj);
			}
		}
		if ((options & CssStyleSearchOptions.SearchAncestors) == 0)
		{
			return;
		}
		if (control.Parent != null)
		{
			if (ShouldContinueSearchForValues(property, resultValues))
			{
				GetStyleProperties(control.Parent, property, options, resultValues);
			}
		}
		else
		{
			if (!(control is AspxDocument { BodyRuleSets: not null } aspxDocument))
			{
				return;
			}
			foreach (RuleSet bodyRuleSet in aspxDocument.BodyRuleSets)
			{
				object styleProperty3 = GetStyleProperty(bodyRuleSet.Style, property);
				if (styleProperty3 != null && ShouldContinueSearchForValues(property, resultValues))
				{
					resultValues.Add(styleProperty3);
				}
			}
		}
	}

	private static bool ShouldContinueSearchForValues(string property, List<object> resultValues)
	{
		if (!CssStyle.IsMultiValueProperty(property))
		{
			return resultValues.Count == 0;
		}
		return true;
	}

	internal static void RemoveStyleProperty(AspxControl control, string property)
	{
		CssStyle style = control.CssClasses.OriginalStyleClassReference.Style;
		switch (property)
		{
		case "color":
		case "background-color":
		case "position":
		case "overflow":
		case "overflow-y":
		case "white-space":
		case "line-height":
			if (style.Declarations.ContainsKey(property))
			{
				style.Declarations.Remove(property);
			}
			break;
		}
	}

	internal static object GetStyleProperty(CssStyle style, string property)
	{
		switch (property)
		{
		case "color":
		case "width":
		case "height":
		case "min-height":
		case "line-height":
		case "position":
		case "table-layout":
		case "text-align":
		case "white-space":
		case "word-wrap":
		case "float":
		case "overflow-y":
		case "overflow":
		case "layout-grid":
		case "text-autospace":
		case "font-face":
		case "font-family":
		case "font-size":
		case "font-weight":
		case "text-decoration":
		case "font-style":
		case "background-color":
		case "direction":
		{
			if (style.Declarations.TryGetValue(property, out var value))
			{
				return value;
			}
			break;
		}
		case "border-left-width":
			if (style.Border.Initialized && style.Border.Width != null && style.Border.Width.Initialized)
			{
				return style.Border.Width.Left;
			}
			break;
		case "border-right-width":
			if (style.Border.Initialized && style.Border.Width != null && style.Border.Width.Initialized)
			{
				return style.Border.Width.Right;
			}
			break;
		case "border-top-width":
			if (style.Border.Initialized && style.Border.Width != null && style.Border.Width.Initialized)
			{
				return style.Border.Width.Top;
			}
			break;
		case "border-bottom-width":
			if (style.Border.Initialized && style.Border.Width != null && style.Border.Width.Initialized)
			{
				return style.Border.Width.Bottom;
			}
			break;
		case "border-left-color":
			if (style.Border.Initialized && style.Border.Color != null && style.Border.Color.Initialized)
			{
				return style.Border.Color.Left;
			}
			break;
		case "border-right-color":
			if (style.Border.Initialized && style.Border.Color != null && style.Border.Color.Initialized)
			{
				return style.Border.Color.Right;
			}
			break;
		case "border-top-color":
			if (style.Border.Initialized && style.Border.Color != null && style.Border.Color.Initialized)
			{
				return style.Border.Color.Top;
			}
			break;
		case "border-bottom-color":
			if (style.Border.Initialized && style.Border.Color != null && style.Border.Color.Initialized)
			{
				return style.Border.Color.Bottom;
			}
			break;
		case "border-left-style":
			if (style.Border.Initialized && style.Border.Style != null && style.Border.Style.Initialized)
			{
				return style.Border.Style.Left;
			}
			break;
		case "border-right-style":
			if (style.Border.Initialized && style.Border.Style != null && style.Border.Style.Initialized)
			{
				return style.Border.Style.Right;
			}
			break;
		case "border-top-style":
			if (style.Border.Initialized && style.Border.Style != null && style.Border.Style.Initialized)
			{
				return style.Border.Style.Top;
			}
			break;
		case "border-bottom-style":
			if (style.Border.Initialized && style.Border.Style != null && style.Border.Style.Initialized)
			{
				return style.Border.Style.Bottom;
			}
			break;
		case "margin-left":
			if (style.Margin.Initialized)
			{
				return style.Margin.Left;
			}
			break;
		case "margin-right":
			if (style.Margin.Initialized)
			{
				return style.Margin.Right;
			}
			break;
		case "margin-top":
			if (style.Margin.Initialized)
			{
				return style.Margin.Top;
			}
			break;
		case "margin-bottom":
			if (style.Margin.Initialized)
			{
				return style.Margin.Bottom;
			}
			break;
		case "padding-left":
			if (style.Padding.Initialized)
			{
				return style.Padding.Left;
			}
			break;
		case "padding-right":
			if (style.Padding.Initialized)
			{
				return style.Padding.Right;
			}
			break;
		case "padding-top":
			if (style.Padding.Initialized)
			{
				return style.Padding.Top;
			}
			break;
		case "padding-bottom":
			if (style.Padding.Initialized)
			{
				return style.Padding.Bottom;
			}
			break;
		}
		return null;
	}
}
