using System;

namespace Microsoft.Office.Access.Services.Data;

internal interface IField
{
	string Name { get; }

	Type Type { get; }

	uint LCID { get; }
}
