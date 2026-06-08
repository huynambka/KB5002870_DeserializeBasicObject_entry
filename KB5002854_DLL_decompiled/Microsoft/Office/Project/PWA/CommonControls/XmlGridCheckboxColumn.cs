using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridCheckboxColumn : XmlGridColumn
{
	protected bool _enableGroupCheckbox;

	protected HtmlGenericControl _curGroupCheckbox;

	protected bool _curGroupCheckboxState;

	protected override bool SupportsContextMenu => false;

	public bool EnableGroupCheckbox
	{
		get
		{
			return _enableGroupCheckbox;
		}
		set
		{
			_enableGroupCheckbox = value;
		}
	}

	public XmlGridCheckboxColumn(string id, string title, string datasrc, bool editable, PJContext pjContext)
		: this(id, title, datasrc, editable, isFiller: false, pjContext)
	{
	}

	public XmlGridCheckboxColumn(string id, string title, string datasrc, bool editable, bool isFiller, PJContext pjContext)
		: base("Checkbox", id, title, datasrc, editable, isFiller, pjContext)
	{
		_enableGroupCheckbox = false;
		_curGroupCheckbox = null;
		_curGroupCheckboxState = true;
	}

	protected XmlGridCheckboxColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_enableGroupCheckbox = info.GetBoolean("EnableGroupCheckbox");
	}

	protected override object FormatDataValue(object value)
	{
		if (value is bool)
		{
			return (bool)value;
		}
		if (_TextConv.TryParse(ConversionType.Number, value.ToString(), out var result))
		{
			return (double)result != 0.0;
		}
		return value.ToString();
	}

	protected HtmlGenericControl CreateCheckbox(bool value)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("INPUT");
		htmlGenericControl.Attributes.Add("type", "checkbox");
		htmlGenericControl.EnableViewState = false;
		if (value)
		{
			htmlGenericControl.Attributes.Add("checked", "true");
		}
		return htmlGenericControl;
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow xmlGridRow = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (FireBeforeInitCellEvent(xmlGridRow, boundControl, dataValue))
		{
			return;
		}
		if (!xmlGridRow.IsGroupHeader && dataValue is bool flag)
		{
			if (_curGroupCheckbox != null && _curGroupCheckboxState && !flag)
			{
				_curGroupCheckbox.Attributes.Remove("checked");
				_curGroupCheckboxState = false;
			}
			HtmlGenericControl htmlGenericControl = CreateCheckbox(flag);
			htmlGenericControl.Disabled = !_iscelleditable(this, xmlGridRow);
			if (base.Tooltip != null)
			{
				htmlGenericControl.Attributes.Add("Title", ParseTemplate((DataGridItem)boundControl.NamingContainer, base.Tooltip));
			}
			else
			{
				htmlGenericControl.Attributes.Add("Title", PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDCOLUMN_CHECKBOX_ALT"));
			}
			boundControl.Controls.Add(htmlGenericControl);
			if (xmlGridRow.GroupOffset > 0)
			{
				Unit groupIndentMargin = xmlGridRow.GridData.GridStructure.GroupIndentMargin;
				string value = ((double)(int)xmlGridRow.GroupOffset * groupIndentMargin.Value).ToString(CultureInfo.InvariantCulture) + XmlGridColumn.UNIT_LABELS[(int)groupIndentMargin.Type];
				boundControl.Style.Add("padding-" + base.LanguageDirection.left, value);
			}
		}
		else if (xmlGridRow.IsGroupHeader && _enableGroupCheckbox)
		{
			_curGroupCheckbox = CreateCheckbox(_curGroupCheckboxState = true);
			_curGroupCheckbox.Attributes.Add("Title", PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDCOLUMN_GROUPINGCHECKBOX_ALT"));
			_curGroupCheckbox.Attributes.Add("Group", xmlGridRow.GroupOffset.ToString(CultureInfo.InvariantCulture));
			boundControl.Controls.Add(_curGroupCheckbox);
		}
		else if (dataValue is string)
		{
			base.CreateChildControl(boundControl, dataValue);
		}
		FireAfterInitCellEvent(xmlGridRow, boundControl, dataValue);
	}

	public override object ValidateInput(string value)
	{
		if (value == null)
		{
			throw new ArgumentException();
		}
		if (value == "1" || value.ToLower(CultureInfo.InvariantCulture) == "true")
		{
			return true;
		}
		return false;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentException();
		}
		base.GetObjectData(info, context);
		info.AddValue("EnableGroupCheckbox", _enableGroupCheckbox);
	}
}
