namespace Microsoft.OData.Edm;

public class EdmEnumMemberValue : IEdmEnumMemberValue, IEdmElement
{
	private readonly long value;

	public long Value => value;

	public EdmEnumMemberValue(long value)
	{
		this.value = value;
	}
}
