namespace Microsoft.Office.Audit.Schema;

public class InvalidEnumValueException : SchemaViolationException
{
	public string DeclaringTypeName { get; private set; }

	public string PropertyName { get; private set; }

	public object Value { get; private set; }

	public InvalidEnumValueException(string declaringTypeName, string propertyName, object value)
	{
		DeclaringTypeName = declaringTypeName;
		Value = value;
		PropertyName = propertyName;
	}
}
