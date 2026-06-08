using System.Collections;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Dax.ExtensionInterfaces;

namespace Microsoft.AnalysisServices.Dax.Extensions;

public class PCManagedDaxTable : IEnumerable<IReadOnlyRow>
{
	protected unsafe XLIRowIterator* m_rRowIterator;

	public unsafe PCManagedDaxTable(XLIRowIterator* in_rRowIterator)
	{
		m_rRowIterator = in_rRowIterator;
	}

	public unsafe virtual IEnumerator<IReadOnlyRow> GetEnumerator()
	{
		return new PCManagedDaxIterator(m_rRowIterator);
	}

	unsafe IEnumerator IEnumerable.GetEnumerator()
	{
		return new PCManagedDaxIterator(m_rRowIterator);
	}
}
