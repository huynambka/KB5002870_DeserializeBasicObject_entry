using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPVersionRange
{
	internal const string m_attrBeginVersion = "BeginVersion";

	internal const string m_attrEndVersion = "EndVersion";

	private Version m_beginVersion;

	private Version m_endVersion;

	internal Version BeginVersion => m_beginVersion;

	internal Version EndVersion => m_endVersion;

	internal SPVersionRange(XmlNode xnVersionRange)
	{
		string text = SPUtility.XmlGetAttrVal(xnVersionRange, "BeginVersion");
		if (!string.IsNullOrEmpty(text))
		{
			m_beginVersion = SPUtility.CanonicalizeVersion(text);
		}
		text = SPUtility.XmlGetAttrVal(xnVersionRange, "EndVersion");
		if (!string.IsNullOrEmpty(text))
		{
			m_endVersion = SPUtility.CanonicalizeVersion(text);
		}
		if (null != m_beginVersion && null != m_endVersion && m_beginVersion >= m_endVersion)
		{
			throw new ArgumentException(SPResource.GetString("InvalidVersionRange", m_beginVersion.ToString(4), m_endVersion.ToString(4)));
		}
	}

	internal static bool InRange(SPVersionRange range, Version version)
	{
		if (range != null && null != version && ((!(null == range.BeginVersion) && !(range.BeginVersion <= version)) || (!(null == range.EndVersion) && !(range.EndVersion > version))))
		{
			return false;
		}
		return true;
	}
}
