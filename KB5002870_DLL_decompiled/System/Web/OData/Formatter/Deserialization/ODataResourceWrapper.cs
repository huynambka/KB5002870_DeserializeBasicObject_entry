using System.Collections.Generic;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public sealed class ODataResourceWrapper : ODataItemBase
{
	public ODataResource Resource
	{
		get
		{
			ODataItem item = base.Item;
			return (ODataResource)(object)((item is ODataResource) ? item : null);
		}
	}

	public IList<ODataNestedResourceInfoWrapper> NestedResourceInfos { get; private set; }

	public ODataResourceWrapper(ODataResource item)
		: base((ODataItem)(object)item)
	{
		NestedResourceInfos = new List<ODataNestedResourceInfoWrapper>();
	}
}
