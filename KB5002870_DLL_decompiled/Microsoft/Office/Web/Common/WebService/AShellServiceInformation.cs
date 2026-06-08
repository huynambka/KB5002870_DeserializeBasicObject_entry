namespace Microsoft.Office.Web.Common.WebService;

public abstract class AShellServiceInformation : IWireSerializable
{
	public abstract void Serialize(IWireSerializer serializer);

	public string Serialize()
	{
		return WireSerializer.Serialize(this);
	}
}
