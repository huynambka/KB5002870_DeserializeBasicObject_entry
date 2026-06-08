using System;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal static class CalculationEngine
{
	public static void ResolveFormulas(Document document)
	{
		ResolveFormulasInStyles(document.Styles);
		ResolveFormulasInMasters(document.Masters);
		ResolveFormulasInCells(document);
		for (int i = 0; i < document.Pages.Count; i = checked(i + 1))
		{
			Page page = document.Pages[i];
			if (!page.IsBackground)
			{
				ResolveFormulasInPages(page);
			}
		}
	}

	public static void ResolveFormulas(Page page)
	{
		Document ownerDocument = page.OwnerDocument;
		if (ownerDocument.HasFlags(ValueTreeFlags.Frozen))
		{
			ResolveFormulasInMasters(ownerDocument.Masters);
			ResolveFormulasInPages(page);
			return;
		}
		ResolveFormulasInStyles(ownerDocument.Styles);
		ResolveFormulasInMasters(ownerDocument.Masters);
		ResolveFormulasInCells(ownerDocument);
		ResolveFormulasInPages(page);
	}

	private static void ResolveFormulasInMasters(MasterContainer masters)
	{
		checked
		{
			for (int i = 0; i < masters.Count; i++)
			{
				Master master = masters[i];
				if (!master.HasFlags(ValueTreeFlags.Frozen))
				{
					ResolveFormulasInCells(master);
				}
				for (int j = 0; j < master.Shapes.Count; j++)
				{
					Shape shape = master.Shapes[j];
					if (shape.HasFlags(ValueTreeFlags.Frozen))
					{
						break;
					}
					ResolveFormulasInCells(shape);
					ResolveFormulasInShapes(shape);
				}
			}
		}
	}

	private static void ResolveFormulasInStyles(StyleContainer styles)
	{
		for (int i = 0; i < styles.Count; i = checked(i + 1))
		{
			Style style = styles[i];
			ResolveFormulasInStyle(style);
		}
	}

	private static void ResolveFormulasInStyle(Style style)
	{
		if (style != null && !style.HasFlags(ValueTreeFlags.Frozen))
		{
			ResolveFormulasInStyle(style.LineStyle);
			ResolveFormulasInStyle(style.FillStyle);
			ResolveFormulasInStyle(style.TextStyle);
			ResolveFormulasInCells(style);
		}
	}

	private static void ResolveFormulasInPages(Page page)
	{
		while (page != null)
		{
			if (!page.HasFlags(ValueTreeFlags.Frozen))
			{
				ResolveFormulasInCells(page);
			}
			if (page.Shapes.Count > 0 && !page.Shapes[0].HasFlags(ValueTreeFlags.Frozen))
			{
				for (int i = 0; i < page.Shapes.Count; i = checked(i + 1))
				{
					ResolveFormulasInCells(page.Shapes[i]);
					ResolveFormulasInShapes(page.Shapes[i]);
				}
			}
			page = page.BackgroundPage;
		}
	}

	private static void ResolveFormulasInShapes(Shape shape)
	{
		if (shape.Shapes != null)
		{
			for (int i = 0; i < shape.Shapes.Count; i = checked(i + 1))
			{
				ResolveFormulasInCells(shape.Shapes[i]);
				ResolveFormulasInShapes(shape.Shapes[i]);
			}
		}
	}

	private static void ResolveFormulasInCells(VObject vobject)
	{
		if (vobject.HasFlags(ValueTreeFlags.Frozen))
		{
			throw new ArgumentException(null, "vobject");
		}
		Action<Entry, VirtualEntry> action = delegate(Entry entry, VirtualEntry virtualEntry)
		{
			FormulaBase formula = entry.Formula;
			if (formula != null && !Entry.IsEmptyFormula(formula))
			{
				string value = ((TString)(object)formula.FirstToken).Value;
				FormulaBase formula2 = Formula.Parse(value, new EntryContext(vobject));
				virtualEntry.Formula = formula2;
			}
		};
		vobject.IterateLeafEntries(action);
		vobject.SetFlags(ValueTreeFlags.Frozen);
	}
}
