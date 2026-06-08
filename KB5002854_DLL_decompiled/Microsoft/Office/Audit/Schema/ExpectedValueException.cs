namespace Microsoft.Office.Audit.Schema;

public class ExpectedValueException : SchemaViolationException
{
	public string DeclaringTypeName { get; private set; }

	public string PropertyName { get; private set; }

	public ExpectedValueException(string declaringTypeName, string propertyName)
	{
		DeclaringTypeName = declaringTypeName;
		PropertyName = propertyName;
	}
}
