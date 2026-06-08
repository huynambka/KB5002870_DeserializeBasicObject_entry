using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AngleSharp.Dom;
using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Html;

namespace AngleSharp.Extensions;

[DebuggerStepThrough]
internal static class StyleExtensions
{
	public static CssStyleDeclaration ComputeDeclarations(this StyleCollection rules, IElement element, string pseudoSelector = null)
	{
		CssStyleDeclaration cssStyleDeclaration = new CssStyleDeclaration();
		PseudoElement pseudoElement = PseudoElement.Create(element, pseudoSelector);
		if (pseudoElement != null)
		{
			element = pseudoElement;
		}
		cssStyleDeclaration.SetDeclarations(rules.ComputeCascadedStyle(element).Declarations);
		if (element is IHtmlElement htmlElement)
		{
			IEnumerable<CssProperty> declarations = htmlElement.Style.OfType<CssProperty>();
			cssStyleDeclaration.SetDeclarations(declarations);
		}
		foreach (IElement item in element.GetAncestors().OfType<IElement>())
		{
			CssStyleDeclaration cssStyleDeclaration2 = rules.ComputeCascadedStyle(item);
			cssStyleDeclaration.UpdateDeclarations(cssStyleDeclaration2.Declarations);
		}
		return cssStyleDeclaration;
	}

	public static IEnumerable<string> GetAllStyleSheetSets(this IStyleSheetList sheets)
	{
		List<string> existing = new List<string>();
		foreach (IStyleSheet sheet in sheets)
		{
			string title = sheet.Title;
			if (!string.IsNullOrEmpty(title) && !existing.Contains(title))
			{
				existing.Add(title);
				yield return title;
			}
		}
	}

	public static IEnumerable<string> GetEnabledStyleSheetSets(this IStyleSheetList sheets)
	{
		List<string> list = new List<string>();
		foreach (IStyleSheet sheet in sheets)
		{
			string title = sheet.Title;
			if (!string.IsNullOrEmpty(title) && !list.Contains(title) && sheet.IsDisabled)
			{
				list.Add(title);
			}
		}
		return sheets.GetAllStyleSheetSets().Except(list);
	}

	public static void EnableStyleSheetSet(this IStyleSheetList sheets, string name)
	{
		foreach (IStyleSheet sheet in sheets)
		{
			string title = sheet.Title;
			if (!string.IsNullOrEmpty(title))
			{
				sheet.IsDisabled = title != name;
			}
		}
	}

	public static IStyleSheetList CreateStyleSheets(this INode parent)
	{
		return new StyleSheetList(parent.GetStyleSheets());
	}

	public static IStringList CreateStyleSheetSets(this INode parent)
	{
		return new StringList(from m in parent.GetStyleSheets()
			select m.Title into m
			where m != null
			select m);
	}

	public static IEnumerable<IStyleSheet> GetStyleSheets(this INode parent)
	{
		foreach (INode child in parent.ChildNodes)
		{
			if (child.NodeType != NodeType.Element)
			{
				continue;
			}
			if (child is ILinkStyle { Sheet: var sheet })
			{
				if (sheet != null && !sheet.IsDisabled)
				{
					yield return sheet;
				}
				continue;
			}
			foreach (IStyleSheet styleSheet in child.GetStyleSheets())
			{
				yield return styleSheet;
			}
		}
	}

	public static string LocateNamespace(this IStyleSheetList sheets, string prefix)
	{
		foreach (IStyleSheet sheet in sheets)
		{
			CssStyleSheet cssStyleSheet = sheet as CssStyleSheet;
			if (sheet.IsDisabled || cssStyleSheet == null)
			{
				continue;
			}
			foreach (CssNamespaceRule item in cssStyleSheet.Rules.OfType<CssNamespaceRule>())
			{
				if (item.Prefix.Is(prefix))
				{
					return item.NamespaceUri;
				}
			}
		}
		return null;
	}
}
