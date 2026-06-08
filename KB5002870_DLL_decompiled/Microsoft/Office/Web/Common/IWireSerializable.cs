namespace Microsoft.Office.Web.Common;

public interface IWireSerializable
{
	void Serialize(IWireSerializer serializer);
}
