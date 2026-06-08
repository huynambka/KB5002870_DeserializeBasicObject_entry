using System;

namespace Microsoft.Office.Server.Search.Connector;

public interface IField
{
	string Name { get; }

	object Value { get; }

	int? LCID { get; }

	Guid? PropertySet { get; }
}
