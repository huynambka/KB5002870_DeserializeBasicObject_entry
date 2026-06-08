using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems")]
internal sealed class GetItemsResponse
{
	private ICollection<GetItemsItem> m_items;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems/response")]
	public ICollection<GetItemsItem> Items
	{
		get
		{
			return m_items;
		}
		set
		{
			m_items = value;
		}
	}
}
