using System;

namespace Microsoft.ProjectServer;

public interface IClientCallable
{
	Guid Id { get; }

	string ObjectId { get; }

	Uri UrlPath { get; }
}
