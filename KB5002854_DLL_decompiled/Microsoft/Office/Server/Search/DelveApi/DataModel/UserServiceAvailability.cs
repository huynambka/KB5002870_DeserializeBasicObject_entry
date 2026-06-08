using System.Net;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

internal class UserServiceAvailability : IVersionable<UserServiceAvailability>
{
	public int Status { get; set; }

	public string Description { get; set; }

	public UserServiceAvailability(ServiceAvailability availability)
	{
		Status = (int)availability;
		Description = availability.ToString();
	}

	public UserServiceAvailability ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
