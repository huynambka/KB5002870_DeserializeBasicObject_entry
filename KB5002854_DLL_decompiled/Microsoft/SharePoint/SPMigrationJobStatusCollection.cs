using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "SPMigrationJobStatusCollection", ServerTypeId = "{B584E7EA-7FC7-4DD7-AAA6-45A098E356A6}", CollectionChildItemType = typeof(SPMigrationJobStatus), SampleUrl = "{apiroot}/migration/GetMigrationJobStatus(({JobId})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPMigrationJobStatusCollection : SPBaseCollection, IEnumerable<SPMigrationJobStatus>, IEnumerable
{
	private readonly Dictionary<Guid, SPMigrationJobStatus> m_dict = new Dictionary<Guid, SPMigrationJobStatus>();

	private List<Guid> m_jobIdArray;

	internal override bool IsDirty => false;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_dict.Values.Count;
		}
	}

	public SPMigrationJobStatus this[Guid id]
	{
		get
		{
			if (!m_dict.ContainsKey(id))
			{
				return new SPMigrationJobStatus();
			}
			SPMigrationJobStatus sPMigrationJobStatus = new SPMigrationJobStatus();
			sPMigrationJobStatus.JobId = id;
			sPMigrationJobStatus.JobState = m_dict[id].JobState;
			return sPMigrationJobStatus;
		}
	}

	public SPMigrationJobStatusCollection()
	{
	}

	internal SPMigrationJobStatusCollection(IEnumerable<SPMigrationJobStatus> states)
	{
		foreach (SPMigrationJobStatus state in states)
		{
			m_dict.Add(state.JobId, state);
		}
	}

	internal override void Undirty()
	{
	}

	internal override object ItemAtIndex(int i)
	{
		if (m_jobIdArray == null)
		{
			m_jobIdArray = m_dict.Keys.ToList();
		}
		return m_dict[m_jobIdArray[i]];
	}

	IEnumerator<SPMigrationJobStatus> IEnumerable<SPMigrationJobStatus>.GetEnumerator()
	{
		if (m_jobIdArray == null)
		{
			m_jobIdArray = m_dict.Keys.ToList();
		}
		return GetTypedEnumerator<SPMigrationJobStatus>();
	}
}
