using System.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

[DebuggerDisplay("FieldDisplayName={FieldDisplayName}, IsFieldLookup={IsFieldLookup}")]
internal class DataFormFieldInfo
{
	private string _fieldDisplayName;

	private bool? _isFieldLookup;

	internal string FieldDisplayName => _fieldDisplayName;

	internal bool? IsFieldLookup => _isFieldLookup;

	internal DataFormFieldInfo(string fieldDisplayName, bool isFieldLookup)
	{
		_fieldDisplayName = fieldDisplayName;
		_isFieldLookup = isFieldLookup;
	}

	internal DataFormFieldInfo(string fieldDisplayName)
	{
		_fieldDisplayName = fieldDisplayName;
		_isFieldLookup = null;
	}
}
