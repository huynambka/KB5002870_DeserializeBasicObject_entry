using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.WebServices;

[DataContract]
[KnownType(typeof(ChameleonParameters))]
public sealed class ChameleonRequest
{
	[DataMember]
	public string Method;

	[DataMember]
	public HashSet<string> Claims;

	[DataMember]
	public ChameleonParameters Parameters = new ChameleonParameters();
}
