using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.CBSLayer;

internal class RestoreErrorCollection
{
	private bool m_errorRestoringCalculatedMembers;

	private bool m_errorRestoringPermissions;

	private List<ObjectErrorPair> m_errorListRestoringCalculatedMembers;

	private List<ObjectErrorPair> m_errorListRestoringPermissions;

	internal RestoreErrorCollection()
	{
		m_errorRestoringCalculatedMembers = false;
		m_errorRestoringPermissions = false;
		m_errorListRestoringCalculatedMembers = new List<ObjectErrorPair>();
		m_errorListRestoringPermissions = new List<ObjectErrorPair>();
	}

	internal void AddCalculatedMembersError(string calculatedMemberName, Exception ex)
	{
		m_errorRestoringCalculatedMembers = true;
		m_errorListRestoringCalculatedMembers.Add(new ObjectErrorPair(calculatedMemberName, ex));
	}

	internal void AddRestoringPermissionsError(string roleName, Exception ex)
	{
		m_errorRestoringPermissions = true;
		m_errorListRestoringPermissions.Add(new ObjectErrorPair(roleName, ex));
	}

	internal bool HasErrors()
	{
		if (!m_errorRestoringCalculatedMembers)
		{
			return m_errorRestoringPermissions;
		}
		return true;
	}

	internal bool HasErrorsRestoringCalculatedMembers()
	{
		return m_errorRestoringCalculatedMembers;
	}

	internal bool HasErrorsRestoringPermissions()
	{
		return m_errorRestoringPermissions;
	}

	internal List<ObjectErrorPair> GetErrorListRestoringCalculatedMembers()
	{
		return m_errorListRestoringCalculatedMembers;
	}

	internal List<ObjectErrorPair> GetErrorListRestoringPermissions()
	{
		return m_errorListRestoringPermissions;
	}
}
