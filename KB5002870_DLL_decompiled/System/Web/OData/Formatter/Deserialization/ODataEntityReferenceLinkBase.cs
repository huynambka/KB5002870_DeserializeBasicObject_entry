using Microsoft.OData;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataEntityReferenceLinkBase : ODataItemBase
{
	public ODataEntityReferenceLink EntityReferenceLink
	{
		get
		{
			ODataItem item = base.Item;
			return (ODataEntityReferenceLink)(object)((item is ODataEntityReferenceLink) ? item : null);
		}
	}

	public ODataEntityReferenceLinkBase(ODataEntityReferenceLink item)
		: base((ODataItem)(object)item)
	{
	}
}
