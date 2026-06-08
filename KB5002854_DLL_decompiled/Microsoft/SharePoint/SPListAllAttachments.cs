using System;
using System.Collections;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal class SPListAllAttachments
{
	internal const string FetchAllAttachmentsID = "-1";

	internal const string AttDeliminator = ";#";

	private Hashtable m_arrAttachmentsData;

	private string m_fullUrlPrefixWithNoItemid;

	public SPListAllAttachments(string strUrlPrefix, uint uiRowCount, object[,] arrAttachments, bool includeVersion)
	{
		m_fullUrlPrefixWithNoItemid = ExtractUrlPrefixWithNoItemid(strUrlPrefix);
		m_arrAttachmentsData = new Hashtable();
		for (uint num = 0u; num < uiRowCount; num++)
		{
			int num2 = (int)arrAttachments[0u, num];
			string value = ((!includeVersion) ? AppendAttachmentData(num2, (string)arrAttachments[1u, num], null, null) : AppendAttachmentData(num2, (string)arrAttachments[1u, num], arrAttachments[2u, num], arrAttachments[3u, num]));
			m_arrAttachmentsData[num2] = value;
		}
	}

	public string GetAttachmentsData(int iItemid)
	{
		if (iItemid >= 0)
		{
			return (string)m_arrAttachmentsData[iItemid];
		}
		return null;
	}

	private string ExtractUrlPrefixWithNoItemid(string strUrlPrefix)
	{
		if (strUrlPrefix != null && strUrlPrefix.EndsWith("-1"))
		{
			int startIndex = strUrlPrefix.LastIndexOf("-1");
			return strUrlPrefix.Remove(startIndex, "-1".Length);
		}
		return null;
	}

	private string AppendAttachmentData(int iItemid, string strAttachment, object versionInfo1, object versionInfo2)
	{
		StringBuilder stringBuilder = null;
		if (iItemid >= 0)
		{
			stringBuilder = new StringBuilder();
			if (m_arrAttachmentsData[iItemid] == null)
			{
				stringBuilder.Append(";#");
			}
			else
			{
				stringBuilder.Append(m_arrAttachmentsData[iItemid]);
			}
			stringBuilder.Append(m_fullUrlPrefixWithNoItemid);
			stringBuilder.Append(Convert.ToString(iItemid, CultureInfo.InvariantCulture));
			stringBuilder.Append("/");
			stringBuilder.Append(strAttachment);
			if (versionInfo1 != null && versionInfo2 != null)
			{
				Guid docId = new Guid((byte[])versionInfo1);
				int docVersion = (int)versionInfo2;
				stringBuilder.Append(";#");
				string text = SPFile.BuildETag(docId, docVersion, (ETagFlags)0);
				stringBuilder.Append(text.Trim('"'));
			}
			stringBuilder.Append(";#");
		}
		if (stringBuilder == null || stringBuilder.Length == 0)
		{
			return null;
		}
		return stringBuilder.ToString();
	}
}
