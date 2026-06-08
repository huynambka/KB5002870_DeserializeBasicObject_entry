namespace Microsoft.Vroom.Models.Keys;

internal class SpecialKey : ISpecialKey, IKey
{
	public string SpecialValue { get; set; }

	public SpecialKey(string specialValue)
	{
		SpecialValue = specialValue;
	}
}
