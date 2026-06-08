using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IOutlineNumbering
{
	int Count { get; }

	Guid Current(int i);

	Guid Parent(int i);
}
