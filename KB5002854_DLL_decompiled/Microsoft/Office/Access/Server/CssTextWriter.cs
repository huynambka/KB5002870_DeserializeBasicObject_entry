using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Microsoft.Office.Access.Server;

public class CssTextWriter : IndentedTextWriter
{
	private CssFormatOptions formatFlags;

	private bool startedRuleset;

	private bool firstRuleset = true;

	public CssFormatOptions FormatFlags => formatFlags;

	public CssTextWriter(TextWriter writer)
		: this(writer, CssFormatOptions.None, "    ")
	{
	}

	public CssTextWriter(TextWriter writer, CssFormatOptions formatFlags)
		: this(writer, formatFlags, "    ")
	{
	}

	public CssTextWriter(TextWriter writer, CssFormatOptions formatFlags, string tab)
		: base(writer, tab)
	{
		VerifyArgumentNotNull(writer, "writer");
		this.formatFlags = formatFlags;
	}

	public bool AreFlagsSet(CssFormatOptions flagsToCheck)
	{
		return (formatFlags & flagsToCheck) == flagsToCheck;
	}

	public void WriteBeginRuleset(string selector, params string[] additionalSelectors)
	{
		VerifyStringArgument(selector, "selector");
		List<string> list = new List<string>();
		list.Add(selector);
		if (additionalSelectors != null && additionalSelectors.Length > 0)
		{
			list.AddRange(additionalSelectors);
		}
		WriteBeginRuleset(list.ToArray());
	}

	public void WriteBeginRuleset(string[] selectors)
	{
		VerifyArgumentNotNull(selectors, "selectors");
		if (selectors.Length == 0)
		{
			throw new ArgumentException("There must be at least one selector.", "selectors");
		}
		if (startedRuleset)
		{
			WriteEndRuleset();
		}
		base.Indent = 0;
		if (!firstRuleset && AreFlagsSet(CssFormatOptions.BlankLineBetweenRulesets))
		{
			WriteLine();
		}
		Write(selectors[0]);
		for (int i = 1; i < selectors.Length; i++)
		{
			string value = selectors[i];
			if (!string.IsNullOrEmpty(value))
			{
				Write(",");
				if (AreFlagsSet(CssFormatOptions.SpaceAfterComma))
				{
					Write(" ");
				}
				Write(value);
			}
		}
		if (AreFlagsSet(CssFormatOptions.OpeningBraceOnNewLine))
		{
			WriteLine();
		}
		Write("{");
		if (AreFlagsSet(CssFormatOptions.Indentation))
		{
			base.Indent = 1;
		}
		startedRuleset = true;
		firstRuleset = false;
	}

	public void WriteDeclaration(string property, string value)
	{
		VerifyStringArgument(property, "property");
		VerifyStringArgument(value, "value");
		if (!startedRuleset)
		{
			throw new InvalidOperationException("A ruleset has not been started yet.");
		}
		if (AreFlagsSet(CssFormatOptions.OneDeclarationPerLine))
		{
			WriteLine();
		}
		Write(property);
		Write(":");
		if (AreFlagsSet(CssFormatOptions.SpaceAfterColon))
		{
			Write(" ");
		}
		Write(value);
		Write(";");
	}

	public void WriteThemedColor(string themeName, string tint, string shade)
	{
		VerifyStringArgument(themeName, "themeName");
		if (!startedRuleset)
		{
			throw new InvalidOperationException("A ruleset has not been started yet.");
		}
		if (AreFlagsSet(CssFormatOptions.OneDeclarationPerLine))
		{
			WriteLine();
		}
		StringBuilder stringBuilder = new StringBuilder("");
		if (tint != null || shade != null)
		{
			stringBuilder.Append(" {");
			if (tint != null)
			{
				stringBuilder.Append("lighter:");
				stringBuilder.Append(tint);
				if (shade != null)
				{
					stringBuilder.Append(", ");
				}
			}
			if (shade != null)
			{
				stringBuilder.Append("darker:");
				stringBuilder.Append(shade);
			}
			stringBuilder.Append("}");
		}
		Write("/* [ReplaceColor(\"{0}{1}\")] */", themeName, stringBuilder.ToString());
		WriteLine();
	}

	public void WriteThemedFont(string fontName)
	{
		VerifyStringArgument(fontName, "themeName");
		if (!startedRuleset)
		{
			throw new InvalidOperationException("A ruleset has not been started yet.");
		}
		if (AreFlagsSet(CssFormatOptions.OneDeclarationPerLine))
		{
			WriteLine();
		}
		Write("/* [ReplaceFont(\"{0}\")] */", fontName);
		WriteLine();
	}

	public void WriteEndRuleset()
	{
		if (startedRuleset)
		{
			base.Indent = 0;
			if (AreFlagsSet(CssFormatOptions.ClosingBraceOnNewLine))
			{
				WriteLine();
			}
			Write("}");
			startedRuleset = false;
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (startedRuleset)
			{
				WriteEndRuleset();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private static void VerifyStringArgument(string argument, string argumentName)
	{
		if (argument == null)
		{
			throw new ArgumentNullException(argumentName);
		}
		if (argument.Length == 0)
		{
			throw new ArgumentException("The string is empty.", argumentName);
		}
	}

	private static void VerifyArgumentNotNull(object argument, string argumentName)
	{
		if (argument == null)
		{
			throw new ArgumentNullException(argumentName);
		}
	}
}
