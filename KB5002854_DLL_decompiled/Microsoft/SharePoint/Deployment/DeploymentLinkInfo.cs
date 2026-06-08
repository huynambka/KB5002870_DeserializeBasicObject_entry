using System;

namespace Microsoft.SharePoint.Deployment;

internal class DeploymentLinkInfo
{
	private Guid m_fileId;

	private Guid m_webId;

	private string m_fileUrl;

	private Guid m_targetFileId;

	private string m_targetFileUrl;

	private bool m_isFixed;

	internal Guid FileId
	{
		get
		{
			return m_fileId;
		}
		set
		{
			m_fileId = value;
		}
	}

	internal Guid WebId
	{
		get
		{
			return m_webId;
		}
		set
		{
			m_webId = value;
		}
	}

	internal string FileUrl
	{
		get
		{
			return m_fileUrl;
		}
		set
		{
			m_fileUrl = value;
		}
	}

	internal Guid TargetFileId
	{
		get
		{
			return m_targetFileId;
		}
		set
		{
			m_targetFileId = value;
		}
	}

	internal string TargetFileUrl
	{
		get
		{
			return m_targetFileUrl;
		}
		set
		{
			m_targetFileUrl = value;
		}
	}

	internal bool IsFixed
	{
		get
		{
			return m_isFixed;
		}
		set
		{
			m_isFixed = value;
		}
	}

	internal DeploymentLinkInfo(Guid fileId, Guid webId, string fileUrl, Guid targetFileId, string targetFileUrl)
	{
		FileId = fileId;
		WebId = webId;
		FileUrl = fileUrl;
		TargetFileId = targetFileId;
		TargetFileUrl = targetFileUrl;
	}
}
