using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPCopyDestination
{
	private SPCopyDestinationCollection m_locColl;

	private string m_url;

	private int m_modifiedById;

	private int m_createdById;

	private Guid m_id;

	private SPCopyDestinationType m_type;

	private string m_comment;

	public string Url
	{
		get
		{
			return m_url;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			SPCopy.EnsureValidUrl(value);
			SPCopy.SplitCopyDestUrl(m_url, out var _, out var _);
			m_url = value;
			OnModification();
		}
	}

	public string LeafName
	{
		get
		{
			string dirName = null;
			string leafName = null;
			SPCopy.SplitCopyDestUrl(m_url, out dirName, out leafName);
			return leafName;
		}
	}

	public string FolderUrl
	{
		get
		{
			SPCopy.SplitCopyDestUrl(m_url, out var dirName, out var _);
			return dirName;
		}
	}

	public SPCopyDestinationType Type
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
			OnModification();
		}
	}

	public int ModifiedBy => m_modifiedById;

	public int CreatedBy => m_createdById;

	public Guid Id => m_id;

	public string Comment
	{
		get
		{
			return m_comment;
		}
		set
		{
			m_comment = value;
			OnModification();
		}
	}

	public SPCopyDestinationCollection Collection => m_locColl;

	private SPCopyDestination()
	{
	}

	internal SPCopyDestination(SPCopyDestinationCollection coll, string url, Guid id, SPCopyDestinationType t, string com, int cb, int mb)
	{
		if (url == null || url.Length == 0)
		{
			throw new ArgumentException();
		}
		SPCopy.EnsureValidUrl(url);
		m_url = url;
		m_id = id;
		m_comment = com;
		m_type = t;
		m_locColl = coll;
		m_modifiedById = mb;
		m_createdById = cb;
	}

	private void OnModification()
	{
		SPWeb web = m_locColl.ParentListItem.ParentList.Lists.Web;
		m_modifiedById = web.CurrentUser.ID;
		m_locColl.MakeDirty();
	}
}
