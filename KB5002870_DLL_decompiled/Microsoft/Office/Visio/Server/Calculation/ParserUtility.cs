using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal static class ParserUtility
{
	private static Dictionary<string, string> DefaultColumnNameTable = CreateDefaultColumnForCellRefSyntax();

	private static Dictionary<string, string> RowOrdinalSyntaxSections = CreateRowOrdinalSyntaxSections();

	private static Dictionary<string, string> MultipleRowsSections = CreateMultipleRowSections();

	internal static bool TryGetTreepath(string section, string cell, out TreePath treepath)
	{
		string value;
		if (section.StartsWith("Geometry", StringComparison.Ordinal))
		{
			SetTreePathForGeometrySection(section, cell, out treepath, out value);
			return true;
		}
		if (TryGetTreePathForRowOrdinalSyntax(section, cell, out treepath))
		{
			return true;
		}
		if (MultipleRowsSections.ContainsKey(section))
		{
			treepath = new TreePath(section, 0, cell);
			return true;
		}
		if (DefaultColumnNameTable.TryGetValue(section, out value))
		{
			treepath = new TreePath(section, cell, value);
			return true;
		}
		treepath = TreePath.Empty;
		return false;
	}

	private static void SetTreePathForGeometrySection(string section, string cell, out TreePath treepath, out string column)
	{
		checked
		{
			if (int.TryParse(section.Substring(8, section.Length - 8), out var result))
			{
				result--;
				if (TryParseRowOrdinalSyntax(cell, out column, out var rowOrdinal))
				{
					treepath = new TreePath(VObject.GeometryProperty.Index + result, rowOrdinal, column);
				}
				else if (Helper.GetSpecialStringId(cell.ToUpperInvariant()) == SpecialStringId.PathUppercase)
				{
					treepath = new TreePath(VObject.GeometryProperty.Index + result);
				}
				else
				{
					treepath = new TreePath(VObject.GeometryProperty.Index + result, 0, cell);
				}
				return;
			}
			throw new FormulaParseException("Unexpected token");
		}
	}

	private static bool TryGetTreePathForRowOrdinalSyntax(string section, string cellName, out TreePath treepath)
	{
		treepath = TreePath.Empty;
		if (RowOrdinalSyntaxSections.ContainsKey(section) && TryParseRowOrdinalSyntax(cellName, out var column, out var rowOrdinal))
		{
			treepath = new TreePath(section, checked(rowOrdinal - 1), column);
			return true;
		}
		return false;
	}

	private static bool TryParseRowOrdinalSyntax(string cellName, out string column, out int rowOrdinal)
	{
		rowOrdinal = -1;
		char c = cellName[0];
		column = c.ToString();
		if (!char.IsLetter(c))
		{
			return false;
		}
		string s = cellName.Substring(1, checked(cellName.Length - 1));
		if (!int.TryParse(s, out rowOrdinal))
		{
			return false;
		}
		return true;
	}

	private static Dictionary<string, string> CreateDefaultColumnForCellRefSyntax()
	{
		DefaultColumnNameTable = new Dictionary<string, string>();
		DefaultColumnNameTable.Add("User", "Value");
		DefaultColumnNameTable.Add("Prop", "Value");
		DefaultColumnNameTable.Add("Actions", "Menu");
		DefaultColumnNameTable.Add("Controls", "X");
		DefaultColumnNameTable.Add("Hyperlink", "Description");
		DefaultColumnNameTable.Add("SmartTags", "X");
		return DefaultColumnNameTable;
	}

	private static Dictionary<string, string> CreateMultipleRowSections()
	{
		MultipleRowsSections = new Dictionary<string, string>();
		MultipleRowsSections.Add("Connections", null);
		MultipleRowsSections.Add("Fields", null);
		MultipleRowsSections.Add("Char", null);
		MultipleRowsSections.Add("Para", null);
		MultipleRowsSections.Add("Tabs", null);
		MultipleRowsSections.Add("LineGradientStops", null);
		MultipleRowsSections.Add("FillGradientStops", null);
		MultipleRowsSections.Add("Layers", null);
		MultipleRowsSections.Add("Reviewer", null);
		return MultipleRowsSections;
	}

	private static Dictionary<string, string> CreateRowOrdinalSyntaxSections()
	{
		RowOrdinalSyntaxSections = new Dictionary<string, string>();
		RowOrdinalSyntaxSections.Add("Connections", null);
		RowOrdinalSyntaxSections.Add("Controls", null);
		RowOrdinalSyntaxSections.Add("Geometry", null);
		RowOrdinalSyntaxSections.Add("SmartTags", null);
		RowOrdinalSyntaxSections.Add("Scratch", null);
		return RowOrdinalSyntaxSections;
	}
}
