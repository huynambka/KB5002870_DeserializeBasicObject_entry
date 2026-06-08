using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.WebServices;

[DataContract]
[KnownType(typeof(ChameleonParameter))]
public sealed class ChameleonResponse
{
	[DataMember]
	public ChameleonParameters Parameters = new ChameleonParameters();

	[DataMember]
	public IChameleonParameter ReturnObject;
}
