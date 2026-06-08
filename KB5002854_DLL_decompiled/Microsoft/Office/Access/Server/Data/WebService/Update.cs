using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Data.WebService;

public class Update
{
	private string m_updateTag;

	private string m_listName;

	private int m_id;

	private FieldValue[] m_fields;

	private List<FieldValue> m_postponedFields;

	private int m_errorCode;

	private string m_errorMessage;

	private UpdateCommand m_command;

	private Dictionary<string, object> m_oldFieldValues;

	private Attachment[] m_attachments;

	private Exception m_exception;

	[XmlAttribute("ec")]
	public int ErrorCode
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

	[XmlAttribute("em")]
	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_errorMessage = value;
		}
	}

	[XmlAttribute("cmd")]
	public UpdateCommand Command
	{
		get
		{
			return m_command;
		}
		set
		{
			m_command = value;
		}
	}

	[XmlAttribute("ut")]
	public string UpdateTag
	{
		get
		{
			return m_updateTag;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_updateTag = value;
		}
	}

	[XmlAttribute("ln")]
	public string ListName
	{
		get
		{
			return m_listName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_listName = value;
		}
	}

	[XmlAttribute("id")]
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

	[XmlElement("f", IsNullable = true)]
	public FieldValue[] Fields
	{
		get
		{
			return m_fields;
		}
		set
		{
			m_fields = value;
		}
	}

	internal List<FieldValue> PostponedFields
	{
		get
		{
			return m_postponedFields;
		}
		set
		{
			m_postponedFields = value;
		}
	}

	internal bool HasPostponedFields
	{
		get
		{
			if (m_postponedFields != null)
			{
				return m_postponedFields.Count > 0;
			}
			return false;
		}
	}

	internal Dictionary<string, object> OldFieldValues
	{
		get
		{
			return m_oldFieldValues;
		}
		set
		{
			m_oldFieldValues = value;
		}
	}

	internal Attachment[] Attachments
	{
		get
		{
			return m_attachments;
		}
		set
		{
			m_attachments = value;
		}
	}

	internal Exception Exception
	{
		get
		{
			return m_exception;
		}
		set
		{
			m_exception = value;
		}
	}
}
