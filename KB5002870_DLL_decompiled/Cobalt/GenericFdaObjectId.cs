namespace Cobalt;

public class GenericFdaObjectId
{
	public static bool IsNoneLeafOrIntermediateObjectId(ObjectId objectId)
	{
		return (objectId.Value.Integer & 0x80000000u) != 0;
	}

	public static ObjectId AllocateNonLeafOrIntermediateObjectId()
	{
		ExtendedGuid extendedGuid = ExtendedGuid.New();
		return ObjectId.FromExtendedGuid(new ExtendedGuid(extendedGuid.Guid, extendedGuid.Integer | 0x80000000u));
	}

	public static ObjectId AllocateLeafOrIntermediateObjectId()
	{
		return ObjectId.New();
	}
}
