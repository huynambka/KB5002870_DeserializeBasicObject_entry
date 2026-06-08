using System;
using System.Collections;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Collections;

namespace Microsoft.SharePoint.Portal;

internal sealed class ServiceAddressCollection : CachedCollectionBase
{
	private long m_CommittedVersion;

	private ArrayList List => (ArrayList)base.InnerList;

	internal ServiceAddressCollection()
		: base(ArrayList.Synchronized(new ArrayList()))
	{
	}

	internal void Refresh(IEnumerable serviceCollection)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (serviceCollection == null)
		{
			throw new ArgumentNullException("serviceCollection");
		}
		long num = 0L;
		List.Clear();
		foreach (SPServiceInstance item in serviceCollection)
		{
			SPServiceInstance val = item;
			SPServer server = val.Server;
			if ((int)((SPPersistedObject)val).Status == 0 && (SPPersistedObject)null != (SPPersistedObject)(object)server && server.Address != null && (int)((SPPersistedObject)server).Status == 0)
			{
				List.Add(server.Address);
				if (((SPPersistedObject)val).Version > num)
				{
					num = ((SPPersistedObject)val).Version;
				}
				if (((SPPersistedObject)server).Version > num)
				{
					num = ((SPPersistedObject)server).Version;
				}
			}
		}
		if (base.Count != base.InnerList.Count || num > m_CommittedVersion)
		{
			Commit();
			m_CommittedVersion = num;
		}
		List.Clear();
	}
}
