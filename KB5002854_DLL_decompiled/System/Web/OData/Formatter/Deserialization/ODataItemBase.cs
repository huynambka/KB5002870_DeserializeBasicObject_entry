using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public abstract class ODataItemBase
{
	private ODataItem _item;

	public ODataItem Item => _item;

	protected ODataItemBase(ODataItem item)
	{
		_item = item;
	}
}
