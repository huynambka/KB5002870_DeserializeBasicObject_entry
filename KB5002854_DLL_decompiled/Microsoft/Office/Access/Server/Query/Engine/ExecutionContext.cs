using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Data;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class ExecutionContext
{
	private IDataAccessLayer m_dal;

	private IDictionary<string, object> m_queryParameters;

	private int m_maxRowsPerSource;

	internal IDataAccessLayer DataAccessLayer => m_dal;

	internal IDictionary<string, object> QueryParameters => m_queryParameters;

	internal int MaxRowsPerSource => m_maxRowsPerSource;

	internal SPUser WebCurrentUser
	{
		get
		{
			if (m_dal is DataAccessLayer dataAccessLayer)
			{
				return dataAccessLayer.WebCurrentUser;
			}
			return null;
		}
	}

	internal ExecutionContext(IDataAccessLayer dal, IDictionary<string, object> queryParameters, int maxRowsPerSource)
	{
		if (dal == null)
		{
			throw new ArgumentNullException("dal");
		}
		m_dal = dal;
		m_queryParameters = queryParameters;
		m_maxRowsPerSource = maxRowsPerSource;
	}
}
