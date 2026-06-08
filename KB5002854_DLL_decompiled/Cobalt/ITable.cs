using System.Collections.Generic;

namespace Cobalt;

public interface ITable
{
	string[] Columns { get; }

	IEnumerable<object[]> Rows { get; }
}
