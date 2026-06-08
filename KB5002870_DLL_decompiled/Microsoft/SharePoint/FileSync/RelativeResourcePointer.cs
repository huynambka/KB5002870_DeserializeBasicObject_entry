using System;

namespace Microsoft.SharePoint.FileSync;

internal class RelativeResourcePointer : ISyncResourcePointer
{
	public string ParentResourceID { get; set; }

	public string RelationshipName { get; set; }

	public RelativeResourcePointer(string resourceId, string relationshipName)
	{
		ParentResourceID = resourceId;
		RelationshipName = relationshipName;
	}

	public RelativeResourcePointer(Guid resourceId, string relationshipName)
	{
		ParentResourceID = resourceId.ToString("n");
		RelationshipName = relationshipName;
	}

	public SPListItem GetItemFromList(SPList list, ISyncView view)
	{
		throw new SyncNotSupportedException();
	}

	public bool IsResourcePtrRootFolder(SPList list)
	{
		throw new SyncNotSupportedException();
	}

	public override string ToString()
	{
		return ParentResourceID + "/" + RelationshipName;
	}
}
