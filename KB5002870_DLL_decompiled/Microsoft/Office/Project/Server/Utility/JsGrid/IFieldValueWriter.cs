using System;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal interface IFieldValueWriter
{
	void WriteFieldValue(Guid recordKey, string fieldKey, object value, bool isListValue);
}
