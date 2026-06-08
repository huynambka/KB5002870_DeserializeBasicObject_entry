using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class XmlGridLinkColumn : XmlGridColumn
{
	protected const string SELF_TARGET = "_self";

	protected string _defaulturl;

	protected string _url;

	protected string _headerurl;

	protected string _target = "_self";

	public string Url
	{
		get
		{
			return _url;
		}
		set
		{
			_url = value;
		}
	}

	public string HeaderUrl
	{
		get
		{
			return _headerurl;
		}
		set
		{
			_headerurl = value;
		}
	}

	public string Target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
		}
	}

	protected override bool SupportsContextMenu => true;

	public string DefaultURL
	{
		get
		{
			return _defaulturl;
		}
		set
		{
			_defaulturl = HttpUtility.HtmlEncode(value);
		}
	}

	public override void WriteDefaultValueXml(XmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException();
		}
		writer.WriteStartElement("Default");
		writer.WriteAttributeString("Type", "Link");
		writer.WriteAttributeString("Url", _defaulturl);
		writer.WriteAttributeString("Editable", _editable.ToString());
		writer.WriteAttributeString("Changeable", _changeable.ToString());
		writer.WriteCData(_defaultvalue.ToString());
		writer.WriteEndElement();
	}

	public XmlGridLinkColumn(string id, string title, string datasrc, bool editable, bool isFiller, PJContext pjContext)
		: base("Link", id, title, datasrc, editable, isFiller, pjContext)
	{
		_clientvalidation = 9;
		_defaultvalue = string.Empty;
		_defaulturl = string.Empty;
	}

	public XmlGridLinkColumn(string id, string title, string datasrc, bool editable, PJContext pjContext)
		: this(id, title, datasrc, editable, isFiller: false, pjContext)
	{
	}

	protected XmlGridLinkColumn(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_defaulturl = info.GetString("DefaultURL");
		_url = info.GetString("URL");
		_headerurl = info.GetString("HeaderURL");
		_target = info.GetString("Target");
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

	protected override void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow xmlGridRow = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		if (FireBeforeInitCellEvent(xmlGridRow, boundControl, dataValue))
		{
			return;
		}
		base.CreateChildControl(boundControl, dataValue);
		if (boundControl.Controls[0] is HtmlAnchor htmlAnchor)
		{
			DataGridItem item = (DataGridItem)boundControl.NamingContainer;
			if (xmlGridRow.IsGroupHeader)
			{
				if (_headerurl != null)
				{
					htmlAnchor.HRef = ParseTemplate(item, SPHttpUtility.HtmlEncode(_headerurl));
				}
				else
				{
					htmlAnchor.HRef = SPHttpUtility.HtmlEncode(dataValue.ToString());
				}
			}
			else
			{
				if (_url != null)
				{
					htmlAnchor.HRef = ParseTemplate(item, SPHttpUtility.HtmlEncode(_url));
				}
				else if (dataValue.ToString() != string.Empty)
				{
					htmlAnchor.HRef = SPHttpUtility.HtmlEncode(dataValue.ToString());
				}
				if (_target != "_self")
				{
					htmlAnchor.Target = _target;
				}
			}
		}
		FireAfterInitCellEvent(xmlGridRow, boundControl, dataValue);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("DefaultURL", _defaulturl);
		info.AddValue("URL", _url);
		info.AddValue("HeaderURL", _headerurl);
		info.AddValue("Target", _target);
	}
}
