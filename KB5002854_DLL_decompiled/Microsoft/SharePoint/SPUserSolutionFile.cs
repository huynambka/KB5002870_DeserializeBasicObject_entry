using System;
using System.Data.SqlClient;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPUserSolutionFile
{
	private Guid m_solutionId;

	private Guid? m_solutionWebId;

	private SPSolutionLevel m_solutionLevel;

	private string m_solutionFilePath;

	private SPUserSolutionFileFlags m_flags;

	private DateTime m_lastModifiedTime;

	private Guid? m_featureId;

	private byte[] m_content;

	private string m_fileFullPath;

	internal Guid SolutionId => m_solutionId;

	internal Guid? SolutionWebId => m_solutionWebId;

	internal SPSolutionLevel SolutionLevel => m_solutionLevel;

	internal string SolutionFilePath => m_solutionFilePath;

	internal SPUserSolutionFileFlags Flags => m_flags;

	internal DateTime LastModifiedTime => m_lastModifiedTime;

	internal Guid? FeatureId => m_featureId;

	internal SPUserSolutionFile(Guid solutionId, Guid? solutionWebId, SPSolutionLevel solutionLevel, string solutionFilePath, SPUserSolutionFileFlags flags, DateTime lastModifiedTime, Guid? featureId)
	{
		m_solutionId = solutionId;
		m_solutionWebId = solutionWebId;
		m_solutionLevel = solutionLevel;
		m_solutionFilePath = solutionFilePath;
		m_flags = flags;
		m_lastModifiedTime = lastModifiedTime;
		m_featureId = featureId;
	}

	internal void SetContent(byte[] content)
	{
		m_content = content;
	}

	internal void SetContent(string fileFullPath)
	{
		m_fileFullPath = fileFullPath;
	}

	internal static SPUserSolutionFile GetSolutionFileFromDataReader(SqlDataReader dr)
	{
		Guid guid = dr.GetGuid(0);
		Guid? solutionWebId = (dr.IsDBNull(1) ? ((Guid?)null) : new Guid?(dr.GetGuid(1)));
		SPSolutionLevel @int = (SPSolutionLevel)dr.GetInt32(2);
		string solutionFilePath = dr.GetString(3);
		SPUserSolutionFileFlags int2 = (SPUserSolutionFileFlags)dr.GetInt32(4);
		DateTime dateTime = dr.GetDateTime(5);
		byte[] array = null;
		if (!dr.IsDBNull(7))
		{
			long bytes = dr.GetBytes(7, 0L, null, 0, 0);
			if (0 <= bytes)
			{
				array = new byte[bytes];
				bytes = dr.GetBytes(7, 0L, array, 0, (int)bytes);
			}
		}
		Guid? featureId = (dr.IsDBNull(8) ? ((Guid?)null) : new Guid?(dr.GetGuid(8)));
		SPUserSolutionFile sPUserSolutionFile = new SPUserSolutionFile(guid, solutionWebId, @int, solutionFilePath, int2, dateTime, featureId);
		sPUserSolutionFile.SetContent(array);
		return sPUserSolutionFile;
	}

	internal Stream LoadFileContent()
	{
		if (m_content != null)
		{
			return new MemoryStream(m_content);
		}
		if (m_fileFullPath != null)
		{
			return File.OpenRead(m_fileFullPath);
		}
		ULS.SendTraceTag(2369669u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "No content set for solution file {0} in solution {1}.", SolutionFilePath, SolutionId);
		throw new FileNotFoundException(SolutionFilePath);
	}
}
