using System;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Links;

[Serializable]
internal class LinkNode : ProjNode, ICloneable
{
	private Guid m_predecessorTaskGuid;

	private Guid m_successorTaskGuid;

	private short m_linkType;

	private short m_linkLagFormat;

	private int m_linkLag;

	public Guid predecessorTaskGuid
	{
		get
		{
			return m_predecessorTaskGuid;
		}
		set
		{
			if (value != m_predecessorTaskGuid)
			{
				SetDirty(2, fset: true);
				m_predecessorTaskGuid = value;
			}
		}
	}

	public Guid successorTaskGuid
	{
		get
		{
			return m_successorTaskGuid;
		}
		set
		{
			if (value != m_successorTaskGuid)
			{
				SetDirty(3, fset: true);
				m_successorTaskGuid = value;
			}
		}
	}

	public short linkType
	{
		get
		{
			return m_linkType;
		}
		set
		{
			if (value != m_linkType)
			{
				SetDirty(4, fset: true);
				m_linkType = value;
			}
		}
	}

	public short linkLagFormat
	{
		get
		{
			return m_linkLagFormat;
		}
		set
		{
			if (value != m_linkLagFormat)
			{
				SetDirty(6, fset: true);
				m_linkLagFormat = value;
			}
		}
	}

	public int linkLag
	{
		get
		{
			return m_linkLag;
		}
		set
		{
			if (value != m_linkLag)
			{
				SetDirty(5, fset: true);
				m_linkLag = value;
			}
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public LinkNode Clone()
	{
		LinkNode linkNode = new LinkNode(PSUtility.NewSequentialUid(), m_predecessorTaskGuid, m_successorTaskGuid);
		linkNode.linkType = m_linkType;
		linkNode.linkLagFormat = m_linkLagFormat;
		linkNode.linkLag = m_linkLag;
		return linkNode;
	}

	public LinkNode(Guid guid, Guid predecessorTaskGuid, Guid successorTaskGuid)
		: base(6, guid, 7)
	{
		m_predecessorTaskGuid = predecessorTaskGuid;
		m_successorTaskGuid = successorTaskGuid;
		m_linkType = 1;
		m_linkLagFormat = 7;
	}

	public LinkNode(ILinkData data)
		: base(6, data.linkGuid, 7)
	{
		m_predecessorTaskGuid = data.predecessorTaskGuid;
		m_successorTaskGuid = data.successorTaskGuid;
		m_linkType = data.linkType;
		m_linkLagFormat = data.linkLagFormat;
		m_linkLag = data.linkLag;
		SetDirtyAll(fset: false);
	}

	public void GetLinkData(ILinkData data)
	{
		data.linkGuid = base.guid;
		data.predecessorTaskGuid = m_predecessorTaskGuid;
		data.successorTaskGuid = m_successorTaskGuid;
		data.linkType = m_linkType;
		data.linkLagFormat = m_linkLagFormat;
		data.linkLag = m_linkLag;
	}

	public ILinkData GetLinkData()
	{
		ILinkData linkData = new LinkData();
		GetLinkData(linkData);
		return linkData;
	}
}
