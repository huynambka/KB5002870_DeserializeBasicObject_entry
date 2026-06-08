using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getItems/response")]
internal sealed class GetItemsItem
{
	private int m_id;

	private string m_inputFile;

	private string m_outputFile;

	private DateTime? m_startTime;

	private DateTime? m_stopTime;

	private int? m_errorCode;

	[DataMember]
	public int Id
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

	[DataMember(EmitDefaultValue = false)]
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

	[DataMember(EmitDefaultValue = false)]
	public DateTime? StartTime
	{
		get
		{
			return m_startTime;
		}
		set
		{
			m_startTime = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public DateTime? StopTime
	{
		get
		{
			return m_stopTime;
		}
		set
		{
			m_stopTime = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public int? ErrorCode
	{
		get
		{
			return m_errorCode;
		}
		set
		{
			m_errorCode = value;
		}
	}
}
