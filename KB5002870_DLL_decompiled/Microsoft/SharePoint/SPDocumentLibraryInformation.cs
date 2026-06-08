using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "FB3DDD20-725D-4C42-8C72-34C5EFC2A0B4", Name = "DocumentLibraryInformation", ValueObject = true)]
internal sealed class SPDocumentLibraryInformation
{
	private string m_title;

	private string m_absoluteUrl;

	private string m_serverRelativeUrl;

	private string m_internalName;

	private DateTime m_modified;

	private string m_modifiedFriendlyDisplay;

	[ClientCallableProperty]
	public string Title => m_title;

	[ClientCallableProperty]
	public string AbsoluteUrl => m_absoluteUrl;

	[ClientCallableProperty]
	[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "908a6938-65c3-4370-bed2-5f90bb628660")]
	public string ServerRelativeUrl => m_serverRelativeUrl;

	public string InternalName => m_internalName;

	[ClientCallableProperty]
	public DateTime Modified => m_modified;

	[ClientCallableProperty]
	public string ModifiedFriendlyDisplay => m_modifiedFriendlyDisplay;

	internal SPDocumentLibraryInformation(string title, string absoluteUrl, string serverRelativeUrl, string internalName, DateTime modified, string modifiedFriendlyDisplay)
	{
		m_title = title;
		m_absoluteUrl = absoluteUrl;
		m_serverRelativeUrl = serverRelativeUrl;
		m_internalName = internalName;
		m_modified = modified;
		m_modifiedFriendlyDisplay = modifiedFriendlyDisplay;
	}
}
