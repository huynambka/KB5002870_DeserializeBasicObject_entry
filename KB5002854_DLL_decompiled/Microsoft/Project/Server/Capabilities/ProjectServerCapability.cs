using System;

namespace Microsoft.Project.Server.Capabilities;

internal class ProjectServerCapability
{
	internal string Name { get; private set; }

	internal Guid Id { get; private set; }

	internal ProjectServerCapability(string name, Guid id)
	{
		Name = name;
		Id = id;
	}
}
