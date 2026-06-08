using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal interface IFieldValueDictionaryInternal : IFieldValueDictionary
{
	void SetBypassingReadOnly(string fieldDotNotation, object value);

	void SetIgnoringReadOnly(IField field, object value);

	void InstantiateAndSet(string fieldDotNotation, object value);
}
