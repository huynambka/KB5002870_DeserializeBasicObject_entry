using System;
using System.ServiceModel;
using Microsoft.Office.Word.Server.Conversions;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
internal sealed class AddSyncJobRequest
{
	private ulong m_jobId;

	private Guid? m_partitionId;

	private byte[] m_userToken;

	private ConversionJobSettings m_settings;

	private string m_inputUrl;

	private string m_outputUrl;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
	public Guid? PartitionId
	{
		get
		{
			return m_partitionId;
		}
		set
		{
			m_partitionId = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
	public byte[] UserToken
	{
		get
		{
			return m_userToken;
		}
		set
		{
			m_userToken = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
	public ConversionJobSettings Settings
	{
		get
		{
			return m_settings;
		}
		set
		{
			m_settings = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
	public string inputUrl
	{
		get
		{
			return m_inputUrl;
		}
		set
		{
			m_inputUrl = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncJob")]
	public string outputUrl
	{
		get
		{
			return m_outputUrl;
		}
		set
		{
			m_outputUrl = value;
		}
	}
}
