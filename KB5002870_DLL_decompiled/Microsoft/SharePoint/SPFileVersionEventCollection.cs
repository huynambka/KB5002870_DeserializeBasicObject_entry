using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileVersionEventCollection", ServerTypeId = "{098C4937-812C-449A-9D93-F4BB34E22323}", CollectionChildItemType = typeof(SPFileVersionEvent), SampleUrl = "{apiroot}/web/lists({listid})/VersionEvents")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
internal class SPFileVersionEventCollection : SPBaseCollection
{
	private SPFile m_file;

	private List<SPFileVersionEvent> m_eventObjects;

	private SPFileVersionEventDataAccessor m_dataAccessor;

	public override int Count
	{
		get
		{
			EnsureFileVersionEvents();
			return m_eventObjects.Count;
		}
	}

	internal override bool IsDirty => m_eventObjects == null;

	public SPFileVersionEvent this[int index]
	{
		get
		{
			EnsureFileVersionEvents();
			if (index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return m_eventObjects[index];
		}
	}

	private SPFileVersionEventDataAccessor VersionEventDataAccessor
	{
		get
		{
			if (m_dataAccessor == null)
			{
				m_dataAccessor = new SPFileVersionEventDataAccessor(m_file);
			}
			return m_dataAccessor;
		}
	}

	public SPFileVersionEventCollection(SPFile file)
	{
		m_file = file;
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	internal void Add(SPFileVersionEventType eventType)
	{
		if (m_file.Web.CurrentUser == null)
		{
			ULS.SendTraceWithCallStackTag(5904481u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to add {0} version event for {1} in {2}. Cannot determine current user.", eventType, m_file, m_file.Web);
		}
		else
		{
			VersionEventDataAccessor.AddVersionEvent(new SPFileVersionEvent(-1, m_file, -1, eventType, m_file.Web.CurrentUser.ID, DateTime.UtcNow));
			Dirty();
		}
	}

	internal void Add(SPFileVersionEventType eventType, int versionId, int userId, DateTime time)
	{
		VersionEventDataAccessor.AddVersionEvent(new SPFileVersionEvent(-1, m_file, versionId, eventType, userId, time));
		Dirty();
	}

	private void Dirty()
	{
		m_eventObjects = null;
	}

	internal override void Undirty()
	{
		EnsureFileVersionEvents();
	}

	private void EnsureFileVersionEvents()
	{
		m_eventObjects = VersionEventDataAccessor.GetVersionEvents();
	}
}
