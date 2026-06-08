using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPUserIdentityHelper
{
	private SPUserCollection m_userCollection;

	private Dictionary<string, int> m_emailIdToUserIdMap = new Dictionary<string, int>(100, StringComparer.OrdinalIgnoreCase);

	internal SPUserIdentityHelper(SPUserCollection userCollection)
	{
		if (userCollection == null)
		{
			new ArgumentException("UserCollecion is empty");
		}
		m_userCollection = userCollection;
	}

	internal int GetUserByEmailID(string emailId)
	{
		int value = -1;
		if (string.IsNullOrWhiteSpace(emailId))
		{
			return value;
		}
		emailId = emailId.Trim();
		if (!m_emailIdToUserIdMap.TryGetValue(emailId, out value))
		{
			value = -1;
			try
			{
				SPUser byEmail = m_userCollection.GetByEmail(emailId);
				value = byEmail.ID;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36233539u, (ULSCat)0, (ULSTraceLevel)15, "GetUserByEmailID: UserNotFound {0}, Exc:{1}", new object[2]
				{
					emailId,
					ex.ToString()
				});
			}
			m_emailIdToUserIdMap[emailId] = value;
		}
		return value;
	}
}
