using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("062099E8-2C5E-4bf4-829A-7885A60D6245")]
internal sealed class AccessServicesDatabaseServerGroup : SPPersistedObject
{
	internal const string DefaultGroupName = "DEFAULT";

	[Persisted]
	private string m_groupName;

	private AccessServicesDatabaseServerCollection m_databaseServerCollection;

	public string GroupName
	{
		get
		{
			return m_groupName;
		}
		set
		{
			if (((SPPersistedObject)this).Parent == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("Cannot set name without parent");
			}
			((SPPersistedObject)this).Name = GetObjectName(((SPPersistedObject)this).Parent.Id, value);
			m_groupName = value;
		}
	}

	public AccessServicesDatabaseServerCollection DatabaseServers
	{
		get
		{
			if (m_databaseServerCollection == null)
			{
				m_databaseServerCollection = new AccessServicesDatabaseServerCollection(this);
			}
			return m_databaseServerCollection;
		}
	}

	public AccessServicesDatabaseServerGroup()
	{
	}

	internal AccessServicesDatabaseServerGroup(AccessServicesWebServiceApplication parent, string groupName)
		: base(GetObjectName(((SPPersistedObject)parent).Id, groupName), (SPPersistedObject)(object)parent)
	{
		m_groupName = groupName;
	}

	internal static string GetObjectName(Guid parentId, string name)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0:N} - {1:N}", new object[2] { parentId, name });
	}

	public void Delete(AccessServicesWebServiceApplication application)
	{
		foreach (AccessServicesDatabaseServer item in (SPPersistedObjectCollection<AccessServicesDatabaseServer>)(object)DatabaseServers)
		{
			item.Delete(application);
		}
		((SPPersistedObject)this).Delete();
	}
}
