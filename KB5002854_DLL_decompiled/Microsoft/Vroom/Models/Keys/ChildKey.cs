namespace Microsoft.Vroom.Models.Keys;

internal class ChildKey : IChildKey, IKey
{
	public string ChildValue { get; set; }

	public ChildKey(string childValue)
	{
		ChildValue = childValue;
	}
}
