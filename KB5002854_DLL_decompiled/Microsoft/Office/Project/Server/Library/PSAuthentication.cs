using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.Library;

[DataContractFormat]
public class PSAuthentication : IPSAuthentication
{
	[DataMember]
	public Guid UserUid { get; set; }

	[DataMember]
	public string UserAccount { get; set; }

	[DataMember]
	public Guid DelegateUid { get; set; }

	[DataMember]
	public string DelegateName { get; set; }

	[DataMember]
	public IEnumerable<Guid> GlobalPermissions { get; set; }
}
