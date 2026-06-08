using System.Diagnostics;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

[DebuggerDisplay("{FormattedFieldName}")]
internal class FieldDataElement
{
	private ConversionType? _convType;

	private string _propTypeId;

	public string FieldName { get; set; }

	public string TableName { get; set; }

	public bool SendData { get; set; }

	public bool SendLocalized { get; set; }

	public bool IsCustomField { get; set; }

	public Filter.PropertyTypeEnum CustomFieldPropertyType { get; set; }

	public EditMode EditMode { get; set; }

	public int TextConvFormat { get; set; }

	public RollupType? RollupType { get; set; }

	public ConversionType? ConversionType
	{
		get
		{
			return _convType;
		}
		set
		{
			_convType = value;
			if (_convType.HasValue)
			{
				_propTypeId = null;
			}
		}
	}

	public bool SelectData { get; set; }

	public string PropertyTypeId
	{
		get
		{
			return _propTypeId;
		}
		set
		{
			_propTypeId = value;
			if (_propTypeId != null)
			{
				_convType = null;
			}
		}
	}

	public string FormattedFieldName => Filter.FieldBase.FormatFieldName(TableName, FieldName);

	public FieldDataElement(string tableName, string fieldName, bool sendLocalized, ConversionType? convType, bool sendData)
	{
		EditMode = (EditMode)4;
		TextConvFormat = -1;
		FieldName = fieldName;
		TableName = tableName;
		SendLocalized = sendLocalized;
		ConversionType = convType;
		SendData = sendData;
		SelectData = true;
	}

	public FieldDataElement(string tableName, string fieldName, bool sendLocalized, ConversionType? convType)
		: this(tableName, fieldName, sendLocalized, convType, sendData: true)
	{
	}

	public FieldDataElement(string tableName, string fieldName)
		: this(tableName, fieldName, sendLocalized: false, null, sendData: true)
	{
	}

	public FieldDataElement(Filter.FieldBase field)
		: this(field.TableName, field.FieldName, sendLocalized: false, null, sendData: true)
	{
	}

	public override bool Equals(object obj)
	{
		FieldDataElement fieldDataElement = obj as FieldDataElement;
		if (obj != null)
		{
			if (fieldDataElement == null || !(fieldDataElement.FieldName == FieldName) || !(fieldDataElement.TableName == TableName))
			{
				return obj.Equals(Filter.FieldBase.FormatFieldName(TableName, FieldName));
			}
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return FormattedFieldName.GetHashCode();
	}
}
