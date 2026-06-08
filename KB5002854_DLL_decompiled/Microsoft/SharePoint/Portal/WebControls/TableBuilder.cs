using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class TableBuilder
{
	public enum NullCells
	{
		AddEmpty,
		AddNbsp,
		Error,
		Ignore,
		UseColspan
	}

	private Table table = new Table();

	private NullCells ncHandling = NullCells.UseColspan;

	private HorizontalAlign? hAlign;

	private VerticalAlign? vAlign;

	public NullCells DefaultNullCellHandling
	{
		get
		{
			return ncHandling;
		}
		set
		{
			ncHandling = value;
		}
	}

	public Table Table => table;

	public HorizontalAlign? HorizontalAlign
	{
		get
		{
			return hAlign;
		}
		set
		{
			hAlign = value;
		}
	}

	public VerticalAlign? VerticalAlign
	{
		get
		{
			return vAlign;
		}
		set
		{
			vAlign = value;
		}
	}

	public TableRow AddRow(params object[] cellContents)
	{
		return AddRow(ncHandling, cellContents);
	}

	public TableRow AddRow(NullCells ncHandling, params object[] cellContents)
	{
		if (cellContents == null)
		{
			throw new ArgumentNullException("cellContents");
		}
		TableRow tableRow = new TableRow();
		int num = 1;
		checked
		{
			foreach (object obj in cellContents)
			{
				TableCell tableCell = obj as TableCell;
				if (tableCell == null)
				{
					if (obj != null)
					{
						tableCell = new TableCell();
						if (!(obj is ICollection collection))
						{
							tableCell.Controls.Add(ObjectToControl(obj));
						}
						else
						{
							foreach (object item in collection)
							{
								tableCell.Controls.Add(ObjectToControl(item));
							}
						}
					}
					else
					{
						switch (ncHandling)
						{
						case NullCells.AddEmpty:
							tableCell = new TableCell();
							break;
						case NullCells.AddNbsp:
							tableCell = new TableCell();
							tableCell.Controls.Add(new LiteralControl("&nbsp;"));
							break;
						case NullCells.UseColspan:
							num++;
							continue;
						default:
							throw new ArgumentException("cellContents contained a null cell.");
						case NullCells.Ignore:
							continue;
						}
					}
				}
				if (num > 1)
				{
					tableRow.Cells[tableRow.Cells.Count - 1].ColumnSpan = num;
					num = 1;
				}
				if (VerticalAlign.HasValue)
				{
					tableCell.VerticalAlign = VerticalAlign.Value;
				}
				if (HorizontalAlign.HasValue)
				{
					tableCell.HorizontalAlign = HorizontalAlign.Value;
				}
				tableRow.Cells.Add(tableCell);
			}
			if (num > 1)
			{
				tableRow.Cells[tableRow.Cells.Count - 1].ColumnSpan = num;
			}
			table.Rows.Add(tableRow);
			return tableRow;
		}
	}

	private static Control ObjectToControl(object obj)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (obj is Control result)
		{
			return result;
		}
		if (obj is string text)
		{
			return new LiteralControl(text);
		}
		return WCUtil.LiteralControl((LocStringId)obj);
	}
}
