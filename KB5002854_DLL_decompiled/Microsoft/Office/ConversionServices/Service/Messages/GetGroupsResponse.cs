using System;
using System.Collections.Generic;
using System.ServiceModel;
using Microsoft.Office.Word.Server.Conversions;

namespace Microsoft.Office.ConversionServices.Service.Messages;

[MessageContract(WrapperNamespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
internal sealed class GetGroupsResponse
{
	private ICollection<GetGroupsGroup> m_groups;

	private DateTime m_createTime;

	private DateTime? m_cancelTime;

	private bool m_notSubmitted;

	private ConversionJobSettings m_settings;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
	public DateTime CreateTime
	{
		get
		{
			return m_createTime;
		}
		set
		{
			m_createTime = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
	public DateTime? CancelTime
	{
		get
		{
			return m_cancelTime;
		}
		set
		{
			m_cancelTime = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
	public bool NotSubmitted
	{
		get
		{
			return m_notSubmitted;
		}
		set
		{
			m_notSubmitted = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
	public ICollection<GetGroupsGroup> Groups
	{
		get
		{
			return m_groups;
		}
		set
		{
			m_groups = value;
		}
	}

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/office/server/word/2009/08/getGroups/response")]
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
