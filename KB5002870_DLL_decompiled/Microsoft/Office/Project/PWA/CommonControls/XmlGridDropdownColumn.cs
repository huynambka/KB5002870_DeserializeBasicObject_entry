using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridDropdownColumn : XmlGridColumn
{
	public XmlGridDropdownKey Key { get; set; }

	protected override bool SupportsContextMenu => false;

	public override string GetRawText(XmlGridRow row)
	{
		if (row == null)
		{
			throw new ArgumentException();
		}
		if (row.IsGroupHeader && base.Grid.GridStructure.GroupDisplayColumn != base.ID)
		{
			return string.Empty;
		}
		string rawText = base.GetRawText(row);
		if (Key != null)
		{
			return ((rawText != string.Empty) ? Key[rawText] : Key[0]).text;
		}
		return string.Empty;
	}

	public override void WriteDefaultValueXml(XmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException();
		}
		writer.WriteStartElement("Default");
		writer.WriteAttributeString("Type", "Dropdown");
		writer.WriteAttributeString("Key", Key.KeyName);
		writer.WriteAttributeString("SelIndex", Key[_defaultvalue.ToString()].index.ToString(CultureInfo.InvariantCulture));
		writer.WriteAttributeString("Editable", _editable.ToString());
		writer.WriteAttributeString("Changeable", _changeable.ToString());
		writer.WriteCData(Key[_defaultvalue.ToString()].text);
		writer.WriteEndElement();
	}

	public XmlGridDropdownColumn(string id, string title, string datasrc, bool editable, XmlGridDropdownKey key, bool isFiller, PJContext pjContext)
		: base("Dropdown", id, title, datasrc, editable, isFiller, pjContext)
	{
		Key = key;
		if (key != null && key.Count > 0)
		{
			_defaultvalue = Key[0].value;
		}
	}

	public XmlGridDropdownColumn(string id, string title, string datasrc, bool editable, XmlGridDropdownKey key, PJContext pjContext)
		: this(id, title, datasrc, editable, key, isFiller: false, pjContext)
	{
	}

	protected XmlGridDropdownColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Key = info.GetValue("DropdownKey", typeof(XmlGridDropdownKey)) as XmlGridDropdownKey;
		if (Key != null && Key.Count > 0)
		{
			_defaultvalue = Key[0].value;
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		if (Key != null && Key.DataSource != null)
		{
			Key.DataBind();
		}
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow xmlGridRow = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (FireBeforeInitCellEvent(xmlGridRow, boundControl, dataValue))
		{
			return;
		}
		if ((!xmlGridRow.ReadOnly || dataValue.ToString() != string.Empty) && Key != null)
		{
			XmlGridDropdownOption xmlGridDropdownOption = ((dataValue.ToString() != string.Empty) ? Key[dataValue.ToString()] : Key[0]);
			if (_iscelleditable(this, xmlGridRow))
			{
				boundControl.Attributes.Add("Key", Key.KeyName);
				boundControl.Attributes.Add("Index", xmlGridDropdownOption.index.ToString(CultureInfo.InvariantCulture));
				boundControl.Attributes.Add("Value", xmlGridDropdownOption.value.ToString());
			}
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlAnchor.InnerText = xmlGridDropdownOption.text;
			htmlAnchor.Attributes.Add("tabIndex", "0");
			htmlAnchor.EnableViewState = false;
			htmlAnchor.Style.Add("width", "100%");
			htmlAnchor.Style.Add(HtmlTextWriterStyle.Height, "100%");
			htmlAnchor.Title = ParseTemplate((DataGridItem)boundControl.NamingContainer, base.Tooltip);
			boundControl.Controls.Add(htmlAnchor);
		}
		else
		{
			base.CreateChildControl(boundControl, dataValue);
		}
		FireAfterInitCellEvent(xmlGridRow, boundControl, dataValue);
	}

	public override object ValidateInput(string value)
	{
		if (value == string.Empty)
		{
			if (base.ValidationRules.AllowNull)
			{
				return DBNull.Value;
			}
			throw new InvalidGridInputValue(value, base.ValidationRules.ErrMsgNullString);
		}
		return value;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("DropdownKey", Key);
	}
}
