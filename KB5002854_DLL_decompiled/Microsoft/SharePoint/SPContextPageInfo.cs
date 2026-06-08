using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPContextPageInfo
{
	private int m_itemId;

	private Guid m_docId = Guid.Empty;

	public SPBasePermissions? BasePermissions { get; internal set; }

	public Guid ListId { get; internal set; }

	public int ItemId
	{
		get
		{
			return m_itemId;
		}
		internal set
		{
			m_itemId = value;
		}
	}

	internal Guid DocId
	{
		get
		{
			return m_docId;
		}
		set
		{
			m_docId = value;
		}
	}

	public bool IsWebWelcomePage { get; internal set; }

	public bool GhostedPage { get; internal set; }

	internal long ListFlags { get; set; }

	internal Guid DocScopeId { get; set; }
}
