using System;

namespace Microsoft.SharePoint.Deployment;

internal class SolutionFileData
{
	private string m_contentFileMapping;

	private string m_solutionFilePath;

	private SPUserSolutionFileFlags m_flags;

	private DateTime m_lastModifiedTime;

	private Guid? m_featureId;

	internal string ContentFileMapping => m_contentFileMapping;

	internal string SolutionFilePath => m_solutionFilePath;

	internal SPUserSolutionFileFlags Flags => m_flags;

	internal DateTime LastModifiedTime => m_lastModifiedTime;

	internal Guid? FeatureId => m_featureId;

	internal SolutionFileData(string contentFileMapping, string solutionFilePath, SPUserSolutionFileFlags flags, DateTime lastModifiedTime, Guid? featureId)
	{
		m_contentFileMapping = contentFileMapping;
		m_solutionFilePath = solutionFilePath;
		m_flags = flags;
		m_lastModifiedTime = lastModifiedTime;
		m_featureId = featureId;
	}
}
