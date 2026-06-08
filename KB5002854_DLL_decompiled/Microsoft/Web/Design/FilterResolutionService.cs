using System;
using System.Globalization;
using System.Web.UI;

namespace Microsoft.Web.Design;

internal sealed class FilterResolutionService : IFilterResolutionService, IDisposable
{
	private DocumentDesigner _documentDesigner;

	private bool _disposed;

	public FilterResolutionService(DocumentDesigner documentDesigner)
	{
		_documentDesigner = documentDesigner;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_documentDesigner = null;
		}
		_disposed = true;
	}

	bool IFilterResolutionService.EvaluateFilter(string filterName)
	{
		if (filterName == null || filterName.Length == 0 || string.Equals(filterName, "default", StringComparison.InvariantCultureIgnoreCase))
		{
			return true;
		}
		return false;
	}

	int IFilterResolutionService.CompareFilters(string filter1, string filter2)
	{
		return CompareFilters(filter1, filter2);
	}

	private int CompareFilters(string filter1, string filter2)
	{
		if (filter1 != null && filter2 != null && string.Compare(filter1, filter2, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			return 0;
		}
		if (filter1 == null && filter2 != null)
		{
			return 1;
		}
		if (filter1 != null && filter2 == null)
		{
			return -1;
		}
		return 0;
	}

	void IDisposable.Dispose()
	{
		Dispose();
	}
}
