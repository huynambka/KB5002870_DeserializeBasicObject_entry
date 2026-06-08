using System;
using System.Collections;
using System.Data;

namespace Microsoft.SharePoint.Deployment;

internal class ExportObject : DeploymentObject
{
	private const int constDefaultChildrenCollectionSize = 10;

	private int m_ordinal;

	private DataSet m_dataSet;

	private int m_dataSetRow;

	private SPExportObject m_exportObjectInfo;

	private ArrayList m_dependencies;

	private IEnumerator m_dependenciesEnumerator;

	private bool m_dependenciesExported;

	private object m_children;

	private int m_currentChildIndex = -1;

	private DeploymentObject m_parentNode;

	private bool m_objectDataRetrieved;

	private long m_changeLogId;

	private DateTime m_eventTime;

	private bool m_ignoreForExport;

	public int Ordinal
	{
		get
		{
			return m_ordinal;
		}
		set
		{
			m_ordinal = value;
		}
	}

	public DataSet DataSet
	{
		get
		{
			return m_dataSet;
		}
		set
		{
			m_dataSet = value;
		}
	}

	public int DataSetRow
	{
		get
		{
			return m_dataSetRow;
		}
		set
		{
			m_dataSetRow = value;
		}
	}

	public SPExportObject ObjectInfo
	{
		get
		{
			return m_exportObjectInfo;
		}
		set
		{
			m_exportObjectInfo = value;
		}
	}

	public ArrayList Dependencies
	{
		get
		{
			return m_dependencies;
		}
		set
		{
			m_dependencies = value;
			m_dependenciesEnumerator = null;
		}
	}

	public IEnumerator DependenciesEnumerator
	{
		get
		{
			if (m_dependenciesEnumerator == null)
			{
				m_dependenciesEnumerator = m_dependencies.GetEnumerator();
			}
			return m_dependenciesEnumerator;
		}
	}

	public object Children
	{
		get
		{
			return m_children;
		}
		set
		{
			m_children = value;
		}
	}

	public int CurrentChildIndex
	{
		get
		{
			return m_currentChildIndex;
		}
		set
		{
			m_currentChildIndex = value;
		}
	}

	public bool DependenciesExported
	{
		get
		{
			return m_dependenciesExported;
		}
		set
		{
			m_dependenciesExported = value;
		}
	}

	public bool ObjectDataRetrieved
	{
		get
		{
			return m_objectDataRetrieved;
		}
		set
		{
			m_objectDataRetrieved = value;
		}
	}

	public DeploymentObject ParentNode => m_parentNode;

	public DateTime EventTime
	{
		get
		{
			return m_eventTime;
		}
		set
		{
			m_eventTime = value;
		}
	}

	public long ChangeLogId
	{
		get
		{
			return m_changeLogId;
		}
		set
		{
			m_changeLogId = value;
		}
	}

	public bool IgnoreForExport
	{
		get
		{
			return m_ignoreForExport;
		}
		set
		{
			m_ignoreForExport = value;
		}
	}

	public ExportObject()
	{
	}

	public ExportObject(SPExportObject exportObjectInfo, DeploymentObject parentNode)
	{
		m_exportObjectInfo = exportObjectInfo;
		base.ObjectType = (SPObjectType)exportObjectInfo.Type;
		m_parentNode = parentNode;
		m_dependencies = new ArrayList();
	}
}
