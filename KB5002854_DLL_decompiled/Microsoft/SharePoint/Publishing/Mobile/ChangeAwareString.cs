namespace Microsoft.SharePoint.Publishing.Mobile;

internal class ChangeAwareString : ChangeAwareObject
{
	public ChangeAwareString(object o)
		: base(o)
	{
	}

	protected override object ValidateObject(object o)
	{
		if (o == null)
		{
			o = string.Empty;
		}
		return o;
	}
}
