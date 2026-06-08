using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication;

internal sealed class SPApplicationDelegationTable
{
	private SPServiceContext m_ServiceContext;

	private IApplicationDelegationTable m_DelegationTable;

	private object m_DelegationTableLock = new object();

	private IApplicationDelegationTable DelegationTable
	{
		get
		{
			if (m_DelegationTable == null)
			{
				lock (m_DelegationTableLock)
				{
					if (m_DelegationTable == null)
					{
						m_DelegationTable = new SPAzureAccessControlDelegationTable(m_ServiceContext);
					}
				}
			}
			return m_DelegationTable;
		}
	}

	internal SPApplicationDelegationTable(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		m_ServiceContext = serviceContext;
	}

	internal SPApplicationDelegation CreateOrUpdateDelegation(SPApplicationDelegationCreationParameters creationParameters)
	{
		if (creationParameters == null)
		{
			throw new ArgumentNullException("creationParameters");
		}
		return DelegationTable.CreateOrUpdateDelegation(creationParameters);
	}

	internal IEnumerable<SPApplicationDelegation> LookupDelegations(SPApplicationDelegationLookupKey lookupKey)
	{
		if (lookupKey == null)
		{
			throw new ArgumentNullException("lookupKey");
		}
		return DelegationTable.LookupDelegations(lookupKey);
	}

	internal void DeleteDelegation(SPApplicationDelegationLookupKey lookupKey)
	{
		if (lookupKey == null)
		{
			throw new ArgumentNullException("lookupKey");
		}
		DelegationTable.DeleteDelegation(lookupKey);
	}
}
