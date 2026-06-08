using System;

namespace Microsoft.SharePoint;

internal sealed class SPUserSolutionDelayLoadInformation
{
	private string m_name;

	private string m_solutionHash;

	private Guid? m_appInstanceId;

	private SPUserSolutionStatus m_status;

	private bool m_hasAssemblies;

	private SPUserSolutionFlags m_solutionFlags;

	internal string Name => m_name;

	internal string SolutionHash => m_solutionHash;

	internal Guid? AppInstanceId => m_appInstanceId;

	internal SPUserSolutionStatus Status => m_status;

	internal bool HasAssemblies => m_hasAssemblies;

	internal SPUserSolutionFlags SolutionFlags => m_solutionFlags;

	internal SPUserSolutionDelayLoadInformation(string name, string solutionHash, Guid? appInstanceId, SPUserSolutionStatus status, bool hasAssemblies, SPUserSolutionFlags solutionFlags)
	{
		m_name = name;
		m_solutionHash = solutionHash;
		m_appInstanceId = appInstanceId;
		m_status = status;
		m_hasAssemblies = hasAssemblies;
		m_solutionFlags = solutionFlags;
	}
}
