using System;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getId/response")]
internal sealed class GetIdResponse
{
	private Guid m_id;

	private int m_assignedItemCount;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getId/response")]
	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getId/response")]
	public int AssignedItemCount
	{
		get
		{
			return m_assignedItemCount;
		}
		set
		{
			m_assignedItemCount = value;
		}
	}
}
