using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup")]
internal sealed class AddGroupRequest
{
	private ulong m_jobId;

	private short m_groupId;

	private string m_inputRoot;

	private string m_outputRoot;

	private ICollection<string> m_items;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup")]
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

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/addGroup")]
	public ICollection<string> Items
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

	internal ICollection<string> OutputItems => null;
}
