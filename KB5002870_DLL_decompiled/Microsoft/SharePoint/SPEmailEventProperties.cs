using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPEmailEventProperties : SPEventPropertiesBase
{
	private SPList m_List;

	private SPEmailMessage m_EmailMessage;

	public SPList List => m_List;

	public SPEmailMessage EmailMessage => m_EmailMessage;

	internal SPEmailEventProperties(SPList list, SPEmailMessage emailMessage)
		: base(marshalOnDemand: false)
	{
		m_List = list;
		m_EmailMessage = emailMessage;
		base.EventType = SPEventReceiverType.EmailReceived;
	}

	internal override void MarshalData()
	{
	}
}
