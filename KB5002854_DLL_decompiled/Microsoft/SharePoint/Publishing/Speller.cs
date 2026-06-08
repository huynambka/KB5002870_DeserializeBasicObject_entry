namespace Microsoft.SharePoint.Publishing;

internal class Speller
{
	internal string dllName;

	internal string lexName;

	internal bool isV3;

	public Speller(string dllName, string lexName, bool isV3)
	{
		this.dllName = dllName;
		this.lexName = lexName;
		this.isV3 = isV3;
	}
}
