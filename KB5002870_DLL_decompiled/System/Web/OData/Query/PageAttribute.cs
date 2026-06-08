namespace System.Web.OData.Query;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public sealed class PageAttribute : Attribute
{
	private int _maxTop = -1;

	public int MaxTop
	{
		get
		{
			return _maxTop;
		}
		set
		{
			_maxTop = value;
		}
	}

	public int PageSize { get; set; }
}
