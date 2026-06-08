using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class CssStyle : ICssComponent
{
	private Border _border;

	private Thickness _margin;

	private Thickness _padding;

	private Dictionary<string, string> _declarations;

	public bool Initialized
	{
		get
		{
			if (!_border.Initialized && !_margin.Initialized && !_padding.Initialized)
			{
				return _declarations.Count > 0;
			}
			return true;
		}
	}

	public bool PaddingImportant { get; set; }

	public bool MarginImportant { get; set; }

	internal Border Border
	{
		get
		{
			return _border;
		}
		set
		{
			_border = value;
		}
	}

	internal Thickness Margin
	{
		get
		{
			return _margin;
		}
		set
		{
			_margin = value;
		}
	}

	internal Thickness Padding
	{
		get
		{
			return _padding;
		}
		set
		{
			_padding = value;
		}
	}

	internal Dictionary<string, string> Declarations => _declarations;

	internal CssStyle()
	{
		_border = new Border();
		_margin = new Thickness();
		_padding = new Thickness();
		_declarations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
	}

	public void Render(TextWriter writer)
	{
		Border.Render(writer);
		Margin.Render("margin", "margin-left", "margin-right", "margin-top", "margin-bottom", writer, MarginImportant);
		Padding.Render("padding", "padding-left", "padding-right", "padding-top", "padding-bottom", writer, PaddingImportant);
		foreach (string key in Declarations.Keys)
		{
			CssRenderUtils.WriteCssEntry(writer, key, Declarations[key]);
		}
	}

	public void Parse(CssScanner scanner)
	{
		while (scanner.Kind != CssScanner.LexKind.Eof && scanner.Kind != CssScanner.LexKind.RCurly)
		{
			CssScanner.LexKind kind = scanner.Kind;
			if (kind == CssScanner.LexKind.Identifier)
			{
				if (!scanner.CanBeFunction)
				{
					ParseDeclaration(scanner);
				}
				else
				{
					scanner.NextLex();
				}
			}
			else
			{
				scanner.NextLex();
			}
		}
	}

	public bool FContainsCustomBackgroundColor()
	{
		string text = StyleToString().ToLowerInvariant();
		if (!text.Contains("background-color"))
		{
			return false;
		}
		if (!text.Contains("background-color:window"))
		{
			return true;
		}
		return false;
	}

	private void ParseDeclaration(CssScanner scanner)
	{
		string text = scanner.StringValue.ToLowerInvariant();
		scanner.NextLex();
		if (scanner.Kind == CssScanner.LexKind.Colon)
		{
			scanner.NextLex();
			switch (text)
			{
			case "border":
				Border.Parse(scanner);
				break;
			case "border-color":
				Border.Color.Parse(scanner);
				break;
			case "border-width":
				Border.Width.Parse(scanner);
				break;
			case "border-style":
				Border.Style.Parse(scanner);
				break;
			case "border-left":
				Border.ParseBorderLeft(scanner);
				break;
			case "border-left-color":
				Border.Color.ParseLeft(scanner);
				break;
			case "border-left-width":
				Border.Width.ParseLeft(scanner);
				break;
			case "border-left-style":
				Border.Style.ParseLeft(scanner);
				break;
			case "border-right":
				Border.ParseBorderRight(scanner);
				break;
			case "border-right-color":
				Border.Color.ParseRight(scanner);
				break;
			case "border-right-width":
				Border.Width.ParseRight(scanner);
				break;
			case "border-right-style":
				Border.Style.ParseRight(scanner);
				break;
			case "border-top":
				Border.ParseBorderTop(scanner);
				break;
			case "border-top-color":
				Border.Color.ParseTop(scanner);
				break;
			case "border-top-width":
				Border.Width.ParseTop(scanner);
				break;
			case "border-top-style":
				Border.Style.ParseTop(scanner);
				break;
			case "border-bottom":
				Border.ParseBorderBottom(scanner);
				break;
			case "border-bottom-color":
				Border.Color.ParseBottom(scanner);
				break;
			case "border-bottom-width":
				Border.Width.ParseBottom(scanner);
				break;
			case "border-bottom-style":
				Border.Style.ParseBottom(scanner);
				break;
			case "margin":
				Margin.Parse(scanner);
				break;
			case "margin-left":
				Margin.ParseLeft(scanner);
				break;
			case "margin-right":
				Margin.ParseRight(scanner);
				break;
			case "margin-top":
				Margin.ParseTop(scanner);
				break;
			case "margin-bottom":
				Margin.ParseBottom(scanner);
				break;
			case "padding":
				Padding.Parse(scanner);
				break;
			case "padding-left":
				Padding.ParseLeft(scanner);
				break;
			case "padding-right":
				Padding.ParseRight(scanner);
				break;
			case "padding-top":
				Padding.ParseTop(scanner);
				break;
			case "padding-bottom":
				Padding.ParseBottom(scanner);
				break;
			case "behavior":
			case "caption":
				SkipToEndOfRuleSet(scanner);
				break;
			default:
				ParseUnknownDeclaration(scanner, text);
				break;
			}
		}
	}

	internal void ParseUnknownDeclaration(CssScanner scanner, string property)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		while (!IsEndOfRuleSet(scanner))
		{
			switch (scanner.Kind)
			{
			case CssScanner.LexKind.Important:
			case CssScanner.LexKind.Hash:
			case CssScanner.LexKind.Percent:
			case CssScanner.LexKind.LParens:
			case CssScanner.LexKind.RParens:
			case CssScanner.LexKind.Star:
			case CssScanner.LexKind.Plus:
			case CssScanner.LexKind.Comma:
			case CssScanner.LexKind.Minus:
			case CssScanner.LexKind.Dot:
			case CssScanner.LexKind.Slash:
			case CssScanner.LexKind.Colon:
			case CssScanner.LexKind.SemiColon:
			case CssScanner.LexKind.Eq:
			case CssScanner.LexKind.Gt:
			case CssScanner.LexKind.At:
			case CssScanner.LexKind.LBracket:
			case CssScanner.LexKind.RBracket:
			case CssScanner.LexKind.LCurly:
			case CssScanner.LexKind.RCurly:
				stringBuilder.Append(((char)scanner.Kind).ToString());
				break;
			case CssScanner.LexKind.MinusMinus:
				stringBuilder.Append("--");
				break;
			case CssScanner.LexKind.LXmlComment:
				stringBuilder.Append("<!--");
				break;
			case CssScanner.LexKind.RXmlComment:
				stringBuilder.Append("-->");
				break;
			case CssScanner.LexKind.Number:
				if (scanner.SkippedWhiteSpace && flag)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(scanner.StringValue);
				break;
			case CssScanner.LexKind.Identifier:
				if (scanner.SkippedWhiteSpace && flag)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(scanner.StringValue);
				break;
			case CssScanner.LexKind.String:
				if (scanner.SkippedWhiteSpace && flag)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append("\"");
				stringBuilder.Append(scanner.StringValue.Replace("\"", "&quot;"));
				stringBuilder.Append("\"");
				break;
			}
			flag = true;
			scanner.NextLex();
		}
		if (Declarations.ContainsKey(property))
		{
			Declarations.Remove(property);
		}
		if (flag)
		{
			Declarations.Add(property, stringBuilder.ToString());
		}
		SkipToEndOfRuleSet(scanner);
	}

	internal static bool IsEndOfRuleSet(CssScanner scanner)
	{
		if (scanner.Kind != CssScanner.LexKind.SemiColon && scanner.Kind != CssScanner.LexKind.RCurly)
		{
			return scanner.Kind == CssScanner.LexKind.Eof;
		}
		return true;
	}

	internal static void SkipToEndOfRuleSet(CssScanner scanner)
	{
		while (!IsEndOfRuleSet(scanner))
		{
			scanner.NextLex();
		}
		if (scanner.Kind == CssScanner.LexKind.SemiColon)
		{
			scanner.NextLex();
		}
	}

	internal static bool IsMultiValueProperty(string property)
	{
		switch (property)
		{
		case "text-decoration":
		case "background-position":
		case "background":
			return true;
		default:
			return false;
		}
	}

	internal CssStyle Clone()
	{
		CssStyle cssStyle = new CssStyle();
		cssStyle.Border = Border.Clone();
		cssStyle.Margin = Margin.Clone();
		cssStyle.Padding = Padding.Clone();
		foreach (KeyValuePair<string, string> declaration in Declarations)
		{
			cssStyle.Declarations.Add(declaration.Key, declaration.Value);
		}
		return cssStyle;
	}

	internal string StyleToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			Render(writer);
		}
		return stringBuilder.ToString();
	}
}
