using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridDateColumn : XmlGridColumn
{
	private static int _count;

	private DateFormatType _datetype;

	private ConversionType _convtype;

	protected override bool SupportsContextMenu => false;

	public DateFormatType DateType
	{
		get
		{
			return _datetype;
		}
		set
		{
			_datetype = value;
		}
	}

	public XmlGridDateColumn(string id, string title, string datasrc, bool editable, DateFormatType datetype, ConversionType convtype, PJContext pjContext)
		: this(id, title, datasrc, editable, datetype, convtype, isFiller: false, pjContext)
	{
	}

	public XmlGridDateColumn(string id, string title, string datasrc, bool editable, DateFormatType datetype, ConversionType convtype, bool isFiller, PJContext pjContext)
		: base("Date", id, title, datasrc, editable, isFiller, pjContext)
	{
		_clientvalidation = 9;
		_datetype = datetype;
		_convtype = convtype;
	}

	public XmlGridDateColumn(string id, string title, string datasrc, bool editable, PJContext pjContext)
		: this(id, title, datasrc, editable, DateFormatType.ShortDate, ConversionType.Date, pjContext)
	{
	}

	public XmlGridDateColumn(string id, string title, string datasrc, bool editable, DateFormatType datetype, PJContext pjContext)
		: this(id, title, datasrc, editable, datetype, ConversionType.Date, pjContext)
	{
	}

	protected XmlGridDateColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_datetype = (DateFormatType)info.GetValue("DateType", typeof(DateFormatType));
		_convtype = (ConversionType)info.GetValue("ConvType", typeof(ConversionType));
	}

	public override void Initialize()
	{
		_TextConv.Date.DefaultFormat = _datetype;
		if (base.Owner.FindControl("XmlGridDummyDatePicker") == null)
		{
			bool found;
			DatePickerLink datePickerLink = new DatePickerLink("null", "", WebControlPJContextHelper.GetPJContextForWebControl(base.Owner, out found));
			datePickerLink.ID = "XmlGridDummyDatePicker";
			datePickerLink.Style.Add(HtmlTextWriterStyle.Display, "none");
			base.Owner.Controls.Add(datePickerLink);
		}
	}

	protected override object FormatDataValue(object value)
	{
		if (value is string)
		{
			return value.ToString();
		}
		if (!(value is DateTime) || (DateTime)value == DateTime.MinValue)
		{
			return string.Empty;
		}
		return _TextConv.Date.ToString(value);
	}

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow row = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (FireBeforeInitCellEvent(row, boundControl, dataValue))
		{
			return;
		}
		base.CreateChildControl(boundControl, dataValue);
		if (_iscelleditable(this, row))
		{
			HtmlAnchor htmlAnchor = boundControl.Controls[0] as HtmlAnchor;
			if (htmlAnchor != null)
			{
				_count++;
				htmlAnchor.Attributes.Add("id", "Anchor" + _count.ToString(CultureInfo.InvariantCulture));
				htmlAnchor.Style.Remove("width");
				htmlAnchor.Style.Remove(HtmlTextWriterStyle.Height);
				htmlAnchor.Style.Add("padding-" + base.LanguageDirection.right, "15px");
				htmlAnchor.Style.Add(HtmlTextWriterStyle.Display, "inline-block");
			}
			string text = htmlAnchor.Attributes["ID"];
			bool found;
			DatePickerLink datePickerLink = new DatePickerLink(WebControlPJContextHelper.GetPJContextForWebControl(base.Owner, out found));
			datePickerLink.TargetElement = text;
			datePickerLink.ID = "DatePicker_" + text;
			datePickerLink.Style.Add(HtmlTextWriterStyle.Visibility, "hidden");
			datePickerLink.OffsetTop = 1;
			boundControl.Controls.Add(datePickerLink);
		}
		FireAfterInitCellEvent(row, boundControl, dataValue);
	}

	public override object ValidateInput(string value)
	{
		if (value == null)
		{
			throw new ArgumentException();
		}
		if (value == string.Empty)
		{
			if (!base.ValidationRules.AllowNull)
			{
				throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgNullString);
			}
			return DBNull.Value;
		}
		if (!_TextConv.TryParse(_convtype, value, out var result))
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgFormat);
		}
		DateTime dateTime = (DateTime)result;
		if (dateTime.CompareTo(base.ValidationRules.MinDate) < 0)
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgMinDate);
		}
		if (dateTime.CompareTo(base.ValidationRules.MaxDate) > 0)
		{
			throw new InvalidGridInputValue(value.Trim(), base.ValidationRules.ErrMsgMaxDate);
		}
		return dateTime;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("DateType", _datetype);
		info.AddValue("ConvType", _convtype);
	}
}
