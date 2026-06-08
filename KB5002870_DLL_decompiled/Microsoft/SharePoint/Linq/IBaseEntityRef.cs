namespace Microsoft.SharePoint.Linq;

internal interface IBaseEntityRef
{
	bool Loaded { get; }

	object GetUntypedEntity();

	void SetUntypedEntity(object entity, bool fireEvents);
}
