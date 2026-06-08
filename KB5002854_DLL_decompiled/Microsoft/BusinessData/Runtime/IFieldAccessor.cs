namespace Microsoft.BusinessData.Runtime;

public interface IFieldAccessor
{
	object GetFieldValue(string fieldName);

	void SetFieldValue(string fieldName, object fieldValue);
}
