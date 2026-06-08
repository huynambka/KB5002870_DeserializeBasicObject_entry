using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class NotSupportedRequestVersionException : ClientServiceException
{
	private Version m_requestVersion;

	private IEnumerable<Version> m_supportedVersions;

	public override string Message
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (Version supportedVersion in m_supportedVersions)
			{
				if (num != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(supportedVersion.ToString());
				num++;
			}
			return Resources.GetString("ClientRequestNotSupportedRequestSchema", m_requestVersion.ToString(), stringBuilder.ToString());
		}
	}

	public IEnumerable<Version> SupportedRequestVersions => m_supportedVersions;

	public NotSupportedRequestVersionException(Version requestVersion)
		: this(requestVersion, null)
	{
	}

	public NotSupportedRequestVersionException(Version requestVersion, IEnumerable<Version> supportedVersions)
	{
		m_requestVersion = requestVersion;
		m_supportedVersions = supportedVersions;
		if (m_supportedVersions == null)
		{
			m_supportedVersions = ClientMethodsProcessor.s_supportedRequestVersions;
		}
	}

	protected NotSupportedRequestVersionException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
