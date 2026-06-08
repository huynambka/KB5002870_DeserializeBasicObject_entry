namespace Microsoft.SharePoint;

internal struct SPUserResourceValue
{
	public string Value;

	public bool Changed;

	public bool Dirty;

	public SPUserResourceValue(string value, bool changed, bool dirty)
	{
		Value = value;
		Changed = changed;
		Dirty = dirty;
	}
}
