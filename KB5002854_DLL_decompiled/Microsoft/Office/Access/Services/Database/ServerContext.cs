using System;
using System.Net;

namespace Microsoft.Office.Access.Services.Database;

public class ServerContext
{
	public Guid ServerReferenceId { get; set; }

	public NetworkCredential MasterCredential { get; set; }

	public ServerContext(Guid serverReferenceId)
		: this(serverReferenceId, null)
	{
	}

	public ServerContext(Guid serverReferenceId, NetworkCredential masterCredential)
	{
		if (serverReferenceId == Guid.Empty)
		{
			throw new ArgumentException("serverReferenceId can't be empty guid");
		}
		ServerReferenceId = serverReferenceId;
		MasterCredential = masterCredential;
	}

	private ServerContext()
	{
	}
}
