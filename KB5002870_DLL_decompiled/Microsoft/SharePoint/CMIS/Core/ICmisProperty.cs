namespace Microsoft.SharePoint.CMIS.Core;

public interface ICmisProperty : ICmisPropertyReadable
{
	SPListItem TargetListItem { get; set; }

	void Update();

	void Update(bool isCreatingObject);
}
