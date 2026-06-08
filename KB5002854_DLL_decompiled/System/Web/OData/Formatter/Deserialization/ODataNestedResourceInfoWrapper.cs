using System.Collections.Generic;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public sealed class ODataNestedResourceInfoWrapper : ODataItemBase
{
	public ODataNestedResourceInfo NestedResourceInfo
	{
		get
		{
			ODataItem item = base.Item;
			return (ODataNestedResourceInfo)(object)((item is ODataNestedResourceInfo) ? item : null);
		}
	}

	public IList<ODataItemBase> NestedItems { get; private set; }

	public ODataNestedResourceInfoWrapper(ODataNestedResourceInfo item)
		: base((ODataItem)(object)item)
	{
		NestedItems = new List<ODataItemBase>();
	}
}
