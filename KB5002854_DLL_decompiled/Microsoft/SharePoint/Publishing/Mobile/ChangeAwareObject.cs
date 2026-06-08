namespace Microsoft.SharePoint.Publishing.Mobile;

internal class ChangeAwareObject
{
	protected object obj;

	public bool HasChanged { get; set; }

	public object Value
	{
		get
		{
			return obj;
		}
		set
		{
			object obj = ValidateObject(value);
			if (string.CompareOrdinal(this.obj.ToString(), obj.ToString()) != 0)
			{
				HasChanged = true;
				this.obj = obj;
			}
		}
	}

	public ChangeAwareObject(object o)
	{
		obj = ValidateObject(o);
		HasChanged = false;
	}

	protected virtual object ValidateObject(object o)
	{
		return o;
	}
}
