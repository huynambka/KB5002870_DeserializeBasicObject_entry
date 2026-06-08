using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItemCreationInformation", ServerTypeId = "{54cdbee5-0897-44ac-829f-411557fa11be}", ValueObject = true)]
internal class SPListItemCreationInformation
{
	private string m_folderUrl;

	private SPFileSystemObjectType m_underlyingObjectType;

	private string m_leafName;

	[ClientCallableConstraint(FixedId = "FolderUrlCustom", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either null or the empty string or a server-relative URL or an absolute URL.")]
	[ClientCallableConstraint(FixedId = "FolderUrlWithinList", Type = ClientCallableConstraintType.Custom, Value = "If the value is not null or the empty string, it MUST point to a location within the list.")]
	[ClientCallable]
	public string FolderUrl
	{
		get
		{
			return m_folderUrl;
		}
		set
		{
			m_folderUrl = value;
		}
	}

	[ClientCallableConstraint(FixedId = "filetype", Type = ClientCallableConstraintType.Custom, Value = "It MUST be either FileSystemObjectType.File or FileSystemObjectType.Folder")]
	[ClientCallable]
	public SPFileSystemObjectType UnderlyingObjectType
	{
		get
		{
			return m_underlyingObjectType;
		}
		set
		{
			m_underlyingObjectType = value;
		}
	}

	[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: \\x00-\\x1FF, \\x22, \\x23, \\x25, \\x26, \\x2A, \\x3A, \\x3C, x3E, \\x3F, \\x5C and \\x7B-\\x9F.")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 128)]
	[ClientCallable]
	public string LeafName
	{
		get
		{
			return m_leafName;
		}
		set
		{
			m_leafName = value;
		}
	}
}
