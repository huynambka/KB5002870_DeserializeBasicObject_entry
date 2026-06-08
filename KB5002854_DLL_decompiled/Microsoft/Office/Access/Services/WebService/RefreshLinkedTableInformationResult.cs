using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class RefreshLinkedTableInformationResult : ServiceResult
{
	[DataMember]
	public AccessObjectList Objects { get; set; }

	public RefreshLinkedTableInformationResult()
	{
	}

	internal RefreshLinkedTableInformationResult(IList<AccessObject> objects)
	{
		Objects = new AccessObjectList(objects as List<AccessObject>);
	}
}
