using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/addItems")]
internal sealed class AddItemsRequest
{
	private ulong m_jobId;

	private short m_groupId;

	private ICollection<string> m_inputUrls;

	private ICollection<string> m_outputUrls;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addItems")]
	public ulong JobId
	{
		get
		{
			return m_jobId;
		}
		set
		{
			m_jobId = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addItems")]
	public short GroupId
	{
		get
		{
			return m_groupId;
		}
		set
		{
			m_groupId = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addItems")]
	public ICollection<string> InputUrls
	{
		get
		{
			return m_inputUrls;
		}
		set
		{
			m_inputUrls = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addItems")]
	public ICollection<string> OutputUrls
	{
		get
		{
			return m_outputUrls;
		}
		set
		{
			m_outputUrls = value;
		}
	}
}
