using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItemCreationInformationUsingPath", ServerTypeId = "{b3776c4e-509d-4bed-983f-cddc43118e30}", ValueObject = true, IsBeta = true)]
internal class SPListItemCreationInformationUsingPath
{
	private SPResourcePath m_folderPath;

	private SPFileSystemObjectType m_underlyingObjectType;

	private SPResourcePath m_leafName;

	[ClientCallableConstraint(FixedId = "FolderPathCustom", Type = ClientCallableConstraintType.Custom, Value = "The value MUST be either null or the decoded url value is empty string or a server-relative URL or an absolute URL.")]
	[ClientCallableConstraint(FixedId = "FolderPathWithinList", Type = ClientCallableConstraintType.Custom, Value = "If the value is not null or the decoded url value not being empty string, the decoded url value MUST point to a location within the list.")]
	[ClientCallable]
	public SPResourcePath FolderPath
	{
		get
		{
			return m_folderPath;
		}
		set
		{
			m_folderPath = value;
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

	[ClientCallableConstraint(FixedId = "ResourcePathMaxLength", Type = ClientCallableConstraintType.Custom, Value = "MaxLength of decoded url in the path is 128 characters")]
	[ClientCallableConstraint(FixedId = "illegalchars", Type = ClientCallableConstraintType.Custom, Value = "It MUST NOT contain the following characters: \\x00-\\x1FF, \\x22, \\x23, \\x25, \\x26, \\x2A, \\x3A, \\x3C, x3E, \\x3F, \\x5C and \\x7B-\\x9F.")]
	[ClientCallable]
	public SPResourcePath LeafName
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
