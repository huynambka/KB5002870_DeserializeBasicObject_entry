using System;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtPictureLibraryTemplate : ITemplate
{
	void ITemplate.InstantiateIn(Control container)
	{
		DataControlFieldCell dataControlFieldCell = (DataControlFieldCell)container;
		SmtPictureLibraryCell smtPictureLibraryCell = new SmtPictureLibraryCell(dataControlFieldCell.ContainingField.HeaderText);
		smtPictureLibraryCell.DataBinding += PictCell_BindData;
		container.Controls.Add(smtPictureLibraryCell);
	}

	private void PictCell_BindData(object sender, EventArgs e)
	{
		SmtPictureLibraryCell smtPictureLibraryCell = (SmtPictureLibraryCell)sender;
		GridViewRow gridViewRow = (GridViewRow)smtPictureLibraryCell.NamingContainer;
		ICustomTypeDescriptor customTypeDescriptor = (ICustomTypeDescriptor)gridViewRow.DataItem;
		int num = 0;
		while (customTypeDescriptor != null && num < customTypeDescriptor.GetProperties().Count)
		{
			PropertyDescriptor propertyDescriptor = customTypeDescriptor.GetProperties()[num];
			if (propertyDescriptor.DisplayName.Equals(smtPictureLibraryCell.ColumnName) || propertyDescriptor.Name.Equals(smtPictureLibraryCell.ColumnName))
			{
				string text = propertyDescriptor.GetValue(gridViewRow.DataItem) as string;
				if (!string.IsNullOrEmpty(text))
				{
					smtPictureLibraryCell.RawData = text;
					smtPictureLibraryCell.ParentObjectList = findParentObjectList(gridViewRow);
				}
				break;
			}
			num = checked(num + 1);
		}
	}

	private static SMObjectList findParentObjectList(Control childControl)
	{
		Control parent = childControl.Parent;
		while (parent != null && !(parent is HtmlForm))
		{
			if (parent is SMObjectList result)
			{
				return result;
			}
			parent = parent.Parent;
		}
		return null;
	}
}
