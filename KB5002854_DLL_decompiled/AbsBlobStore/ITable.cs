using System.Collections.Generic;

namespace AbsBlobStore;

public interface ITable
{
	string[] Columns { get; }

	IEnumerable<object[]> Rows { get; }
}
