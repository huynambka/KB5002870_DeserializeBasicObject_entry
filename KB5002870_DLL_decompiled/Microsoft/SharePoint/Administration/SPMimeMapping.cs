using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMimeMapping
{
	private SPMimeMappingKey m_key;

	private string m_mimeType;

	public string Extension => m_key.Extension;

	public string ProgId => m_key.ProgId;

	public string MimeType => m_mimeType;

	internal SPMimeMapping(SPMimeMappingKey key, string mimeType)
	{
		m_key = key;
		m_mimeType = mimeType;
	}
}
