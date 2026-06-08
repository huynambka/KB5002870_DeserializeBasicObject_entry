using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetResult : ServiceResult
{
	[DataMember]
	public AccessObjectList Objects { get; set; }

	public GetResult()
	{
	}

	internal GetResult(IList<AccessObject> objects)
	{
		Objects = new AccessObjectList(objects as List<AccessObject>);
	}
}
