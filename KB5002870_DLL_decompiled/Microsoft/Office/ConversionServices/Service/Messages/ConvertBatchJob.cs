using System;
using System.Runtime.Serialization;
using Microsoft.Office.Word.Server.Conversions;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch")]
internal sealed class ConvertBatchJob
{
	private byte[] m_userToken;

	private ConversionJobSettings m_settings;

	internal Guid? PartitionId => default(Guid);

	[DataMember]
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

	[DataMember]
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
}
