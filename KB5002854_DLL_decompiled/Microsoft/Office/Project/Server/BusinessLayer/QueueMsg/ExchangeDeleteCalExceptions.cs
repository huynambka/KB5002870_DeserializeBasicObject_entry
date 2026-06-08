using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ExchangeDeleteCalExceptions
{
	private List<Guid> resList;

	public List<Guid> ResourcesList => resList;

	internal ExchangeDeleteCalExceptions(List<Guid> resourceList)
	{
		resList = resourceList;
	}
}
