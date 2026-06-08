using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class ValidationMarker : Attribute
{
	protected ValidationStore Store;

	protected ValidationItemType ItemType;

	public ValidationMarker(ValidationStore store, ValidationItemType itemsTypes)
	{
		Store = store;
		ItemType = itemsTypes;
	}

	public abstract bool Matches(ValidationStore store, ValidationItemType itemsType);
}
