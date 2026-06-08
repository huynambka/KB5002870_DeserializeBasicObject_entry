using System.Collections.Generic;
using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public sealed class ODataResourceSetWrapper : ODataItemBase
{
	public ODataResourceSet ResourceSet
	{
		get
		{
			ODataItem item = base.Item;
			return (ODataResourceSet)(object)((item is ODataResourceSet) ? item : null);
		}
	}

	public IList<ODataResourceWrapper> Resources { get; private set; }

	public ODataResourceSetWrapper(ODataResourceSet item)
		: base((ODataItem)(object)item)
	{
		Resources = new List<ODataResourceWrapper>();
	}
}
