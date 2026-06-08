namespace Microsoft.SharePoint.Publishing.Internal;

internal class CacheReference
{
	private ICachedObjectFactory factory;

	private string id;

	private NodeTypes type;

	public CacheReference(ICachedObject obj, ICachedObjectFactory factory)
	{
		this.factory = factory;
		SetReference(obj);
	}

	public CacheReference(string objId, NodeTypes objType, ICachedObjectFactory factory)
	{
		this.factory = factory;
		id = objId;
		type = objType;
	}

	public ICachedObject GetReference(SPWeb contextWeb)
	{
		return factory.CreateObjectFromID(id, type, contextWeb);
	}

	public void SetReference(ICachedObject value)
	{
		id = value.ID;
		type = value.Type;
	}
}
