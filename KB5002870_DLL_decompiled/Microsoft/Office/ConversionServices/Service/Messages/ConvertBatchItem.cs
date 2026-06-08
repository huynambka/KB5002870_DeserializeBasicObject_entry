using System.Runtime.Serialization;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/convertBatch")]
internal sealed class ConvertBatchItem
{
	private ulong m_jobId;

	private short m_groupId;

	private int m_itemId;

	private string m_inputFile;

	private string m_outputFile;

	[DataMember]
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

	[DataMember]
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

	[DataMember]
	public int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			m_itemId = value;
		}
	}

	[DataMember]
	public string InputFile
	{
		get
		{
			return m_inputFile;
		}
		set
		{
			m_inputFile = value;
		}
	}

	[DataMember]
	public string OutputFile
	{
		get
		{
			return m_outputFile;
		}
		set
		{
			m_outputFile = value;
		}
	}

	internal string InputWebUrl => null;

	internal string OutputWebUrl => null;
}
