using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Access.Server.Template;

internal sealed class Table
{
	private string m_name;

	private int m_templateId;

	private DataTable m_sampleData;

	private Guid m_listId;

	private LinkedList<UpdateListCaml> m_updateListCommands;

	private string m_clientProperties;

	private string m_dataMacroAxl;

	private bool m_hasChildTables;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	internal int TemplateId
	{
		get
		{
			return m_templateId;
		}
		set
		{
			m_templateId = value;
		}
	}

	internal DataTable SampleData
	{
		get
		{
			return m_sampleData;
		}
		set
		{
			m_sampleData = value;
		}
	}

	internal int SampleDataRowCount
	{
		get
		{
			if (m_sampleData == null)
			{
				return 0;
			}
			return m_sampleData.Rows.Count;
		}
	}

	internal Guid ListId
	{
		get
		{
			return m_listId;
		}
		set
		{
			m_listId = value;
		}
	}

	internal LinkedList<UpdateListCaml> UpdateListCommands
	{
		get
		{
			if (m_updateListCommands == null)
			{
				m_updateListCommands = new LinkedList<UpdateListCaml>();
			}
			return m_updateListCommands;
		}
	}

	internal string ClientProperties
	{
		get
		{
			return m_clientProperties;
		}
		set
		{
			m_clientProperties = value;
		}
	}

	internal string DataMacroAxl
	{
		get
		{
			return m_dataMacroAxl;
		}
		set
		{
			m_dataMacroAxl = value;
		}
	}

	internal bool HasChildTables
	{
		get
		{
			return m_hasChildTables;
		}
		set
		{
			m_hasChildTables = value;
		}
	}

	internal void AddUpdateListCommand(UpdateListCaml caml)
	{
		UpdateListCommands.AddLast(caml);
	}
}
