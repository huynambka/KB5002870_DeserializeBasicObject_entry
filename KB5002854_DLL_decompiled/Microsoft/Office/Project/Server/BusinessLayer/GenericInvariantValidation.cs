using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class GenericInvariantValidation : ValidationMarker
{
	public GenericInvariantValidation(ValidationStore store, ValidationItemType itemsTypes)
		: base(store, itemsTypes)
	{
	}

	public override bool Matches(ValidationStore store, ValidationItemType itemsType)
	{
		return (Store & store) == store && (ItemType & itemsType) != 0;
	}
}
