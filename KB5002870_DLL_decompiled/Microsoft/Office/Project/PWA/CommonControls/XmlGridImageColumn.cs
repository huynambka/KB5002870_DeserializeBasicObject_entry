using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridImageColumn : XmlGridColumn
{
	protected override bool SupportsContextMenu => false;

	public XmlGridImageColumn(string id, string title, string datasrc, bool isfiller, PJContext pjContext)
		: base("Image", id, title, datasrc, editable: false, isfiller, pjContext)
	{
	}

	public XmlGridImageColumn(string id, string title, string datasrc, PJContext pjContext)
		: this(id, title, datasrc, isfiller: false, pjContext)
	{
	}

	protected XmlGridImageColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow row = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (!FireBeforeInitCellEvent(row, boundControl, dataValue))
		{
			if (dataValue.ToString() != string.Empty)
			{
				HtmlImage htmlImage = new HtmlImage();
				htmlImage.Src = dataValue.ToString();
				htmlImage.Attributes.Add("tabIndex", "0");
				htmlImage.Alt = ParseTemplate((DataGridItem)boundControl.NamingContainer, base.Tooltip);
				boundControl.Attributes.Add("align", "middle");
				boundControl.Controls.Add(htmlImage);
			}
			else
			{
				base.CreateChildControl(boundControl, dataValue);
			}
			FireAfterInitCellEvent(row, boundControl, dataValue);
		}
	}
}
