namespace Microsoft.SharePoint.WebPartPages;

internal class SPAggregateFieldRenderWorker : SPFieldRenderWorker
{
	private string _fieldName;

	private string _realFieldName;

	private int _groupLevel = -1;

	private int _dotIndex = -1;

	private string _groupName1;

	internal bool _grouping;

	public string GroupName1
	{
		set
		{
			_groupName1 = value;
		}
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (_fieldName == null || _groupLevel == -1)
		{
			_groupLevel = 0;
			_fieldName = fieldInfo.fieldName;
			if (fieldInfo.virtualField == VirtualFieldType.Group2)
			{
				_groupLevel = 2;
				int length = _fieldName.LastIndexOf(DataFormWebPart.FieldNameSeparator);
				_fieldName = _fieldName.Substring(0, length);
			}
			else if (fieldInfo.virtualField == VirtualFieldType.Group)
			{
				_groupLevel = 1;
				int length2 = _fieldName.LastIndexOf(DataFormWebPart.FieldNameSeparator);
				_fieldName = _fieldName.Substring(0, length2);
			}
			_dotIndex = _fieldName.IndexOf(DataFormWebPart.FieldNameSeparator);
			if (_dotIndex > 0 && _dotIndex < _fieldName.Length - 1)
			{
				_realFieldName = (string.IsNullOrEmpty(fieldInfo.realFieldName) ? _fieldName.Substring(0, _dotIndex) : fieldInfo.realFieldName);
			}
		}
		if (!string.IsNullOrEmpty(_realFieldName))
		{
			return navigator.GetAggregateValue(GetField(fieldInfo, navigator), fieldInfo.fieldIndex, _realFieldName, _groupName1, _fieldName.Substring(_dotIndex + 1), _groupLevel, _grouping);
		}
		return string.Empty;
	}
}
