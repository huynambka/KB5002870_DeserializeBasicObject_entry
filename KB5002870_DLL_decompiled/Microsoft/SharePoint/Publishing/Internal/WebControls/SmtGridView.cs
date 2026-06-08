using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SmtGridView : SPGridView
{
	private int thumbcols;

	public int ThumbnailColumns
	{
		get
		{
			return thumbcols;
		}
		set
		{
			thumbcols = value;
		}
	}

	private int NumberOfCellsWithDataInLastRow
	{
		get
		{
			int num = 0;
			checked
			{
				if (((GridView)(object)this).Rows.Count > 0)
				{
					GridViewRow gridViewRow = ((GridView)(object)this).Rows[((GridView)(object)this).Rows.Count - 1];
					foreach (TableCell cell in gridViewRow.Cells)
					{
						if (cell.Controls[0] is SmtPictureLibraryCell smtPictureLibraryCell && !string.IsNullOrEmpty(smtPictureLibraryCell.ThumbnailUrl))
						{
							num++;
						}
					}
				}
				return num;
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((GridView)(object)this).AutoGenerateColumns = false;
		((SPGridView)this).OnInit(e);
	}

	protected override void OnDataBinding(EventArgs arguments)
	{
	}

	protected override void OnDataBound(EventArgs args)
	{
		((SPGridView)this).DataBoundHasBeenRaised = true;
		((SPGridView)this).OnDataBound(args);
		checked
		{
			if (ThumbnailColumns != 0)
			{
				if (((GridView)(object)this).Rows.Count > 0)
				{
					base.m_LowestDataItemIndex = ((GridView)(object)this).PageIndex * ((GridView)(object)this).PageSize * ThumbnailColumns;
					base.m_HighestDataItemIndex = base.m_LowestDataItemIndex + (((GridView)(object)this).Rows.Count - 1) * ThumbnailColumns + NumberOfCellsWithDataInLastRow - 1;
				}
				else
				{
					base.m_LowestDataItemIndex = -1;
					base.m_LowestDataItemIndex = -1;
				}
			}
		}
	}
}
