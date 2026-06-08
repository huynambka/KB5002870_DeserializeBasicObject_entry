namespace Microsoft.Office.Web.Common.WebService;

public abstract class ARenameResponse : IWireSerializable, IIdentifiableClass
{
	public abstract int GetClassId();

	public abstract void Serialize(IWireSerializer serializer);

	public string Serialize()
	{
		return WireSerializer.Serialize(this);
	}
}
