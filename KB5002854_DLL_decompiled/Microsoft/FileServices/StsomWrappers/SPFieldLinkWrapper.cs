using System;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPFieldLinkWrapper : ISPFieldLinkWrapper
{
	private readonly SPFieldLink m_fieldLink;

	public Guid Id => m_fieldLink.Id;

	public string Name => m_fieldLink.Name;

	public SPFieldLinkWrapper(SPFieldLink fieldLink)
	{
		if (fieldLink == null)
		{
			throw new ArgumentNullException("fieldLink");
		}
		m_fieldLink = fieldLink;
	}
}
