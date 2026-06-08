namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class Base64Stream : StreamOnEnumerable
{
	public Base64Stream(string base64string)
		: base(Base64Enumerator.Create(base64string, Base64Enumerator.Mode.XsdCompatibleVerifcation, null))
	{
	}
}
