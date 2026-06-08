using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FolderCollectionAddParameters", ServerTypeId = "{80315927-dc9d-47d8-a95d-b776a33373be}", ValueObject = true)]
[SubsetCallableType]
public class SPFolderCreationInformation
{
	private bool m_overwrite;

	[ClientCallable]
	public bool Overwrite
	{
		get
		{
			return m_overwrite;
		}
		set
		{
			m_overwrite = value;
		}
	}

	[ClientCallable]
	public bool EnsureUniqueFileName { get; set; }
}
