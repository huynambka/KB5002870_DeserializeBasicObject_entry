using System;

namespace Microsoft.Office.Server.Search.Connector;

public interface IItemInfo : IInfo
{
	string Description { get; }

	DateTime? LastModifiedTime { get; }

	bool InheritSecurity { get; }

	bool UseChangeLog { get; }

	bool IsContainer { get; }
}
