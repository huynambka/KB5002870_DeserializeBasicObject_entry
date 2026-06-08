using System;
using System.ServiceModel;
using Microsoft.Office.Word.Server.Conversions;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob")]
internal sealed class AddSyncStreamJobRequest
{
	private bool m_moreBytesToReceive;

	private ulong m_jobId;

	private Guid? m_partitionId;

	private ConversionJobSettings m_settings;

	private byte[] m_inputStreamInBytes;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob")]
	public bool MoreBytesToReceive
	{
		get
		{
			return m_moreBytesToReceive;
		}
		set
		{
			m_moreBytesToReceive = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob")]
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

	internal string FileOpenFormat => null;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addSyncStreamJob")]
	public byte[] InputStreamInBytes
	{
		get
		{
			return m_inputStreamInBytes;
		}
		set
		{
			m_inputStreamInBytes = value;
		}
	}
}
