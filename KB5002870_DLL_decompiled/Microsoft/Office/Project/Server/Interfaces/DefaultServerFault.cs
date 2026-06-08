using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Interfaces;

[DataContract(Namespace = "http://Microsoft.Office.Project.Interfaces/")]
public class DefaultServerFault : ServerFault
{
	public DefaultServerFault(Exception exception)
		: base(exception)
	{
	}
}
