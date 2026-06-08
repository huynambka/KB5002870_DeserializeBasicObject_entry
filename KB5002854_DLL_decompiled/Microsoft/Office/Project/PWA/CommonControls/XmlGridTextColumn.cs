using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridTextColumn : XmlGridColumn
{
	protected override bool SupportsContextMenu => true;

	public XmlGridTextColumn(string id, string title, string datasrc, bool editable, PJContext pjContext)
		: this(id, title, datasrc, editable, isFiller: false, pjContext)
	{
	}

	public XmlGridTextColumn(string id, string title, string datasrc, bool editable, bool isFiller, PJContext pjContext)
		: base("Text", id, title, datasrc, editable, isFiller, pjContext)
	{
		_clientvalidation = 9;
	}

	protected XmlGridTextColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow row = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (!FireBeforeInitCellEvent(row, boundControl, dataValue))
		{
			base.CreateChildControl(boundControl, dataValue);
			FireAfterInitCellEvent(row, boundControl, dataValue);
		}
	}

	public override object ValidateInput(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		if (value.Trim() == string.Empty)
		{
			if (base.ValidationRules.AllowNull)
			{
				return DBNull.Value;
			}
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgNullString);
		}
		if (base.ValidationRules.ValidationRegEx != null && !base.ValidationRules.ValidationRegEx.IsMatch(value))
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgRegEx);
		}
		return value;
	}
}
