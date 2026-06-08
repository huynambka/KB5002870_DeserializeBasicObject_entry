namespace Cobalt.OneNotePropertiesX;

public static class PropertyId
{
	public static uint Define(PropertySpaceId propertySpaceId, uint propertyIndex, PropertyStorageType propertyStorageType)
	{
		return checked(propertyIndex | ((uint)propertySpaceId << 10) | ((uint)propertyStorageType << 26));
	}
}
