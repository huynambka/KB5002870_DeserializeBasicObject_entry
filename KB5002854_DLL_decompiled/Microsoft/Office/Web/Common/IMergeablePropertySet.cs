namespace Microsoft.Office.Web.Common;

public interface IMergeablePropertySet
{
	uint[] ListProperties();

	void CopyProperties(IMergeablePropertySet copyFrom);

	object GetMergeableProperty(uint id);

	bool HasProperty(uint propertyDefinition);

	int CountOfProperties();

	void SetMergeableProperty(uint propertyDefinition, object value);

	void RemoveProperty(uint propertyDefinition);
}
