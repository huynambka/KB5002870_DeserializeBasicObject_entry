using System.Runtime.Serialization;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[DataContract(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
internal sealed class GetGroupsGroup
{
	private short m_id;

	private string m_inputRoot;

	private string m_outputRoot;

	[DataMember]
	public short Id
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

	[DataMember(EmitDefaultValue = false)]
	public string InputRoot
	{
		get
		{
			return m_inputRoot;
		}
		set
		{
			m_inputRoot = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public string OutputRoot
	{
		get
		{
			return m_outputRoot;
		}
		set
		{
			m_outputRoot = value;
		}
	}
}
