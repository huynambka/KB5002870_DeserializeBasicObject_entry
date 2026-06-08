using System;
using System.Data;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class BatchedDataEditScope : IDisposable
{
	private Action _beginEdit;

	private Action _endEdit;

	internal static BatchedDataEditScope CreateEditScope(DataRow row)
	{
		return new BatchedDataEditScope(row.BeginEdit, row.EndEdit);
	}

	internal static BatchedDataEditScope CreateEditScope(DataTable dataTable)
	{
		return new BatchedDataEditScope(dataTable.BeginLoadData, dataTable.EndLoadData);
	}

	internal static BatchedDataEditScope CreateEditScope(IBatchableEdit batchableEdit)
	{
		return new BatchedDataEditScope(batchableEdit.BeginEdit, batchableEdit.EndEdit);
	}

	void IDisposable.Dispose()
	{
		_endEdit();
	}

	private BatchedDataEditScope(Action beginEdit, Action endEdit)
	{
		_beginEdit = beginEdit;
		_endEdit = endEdit;
		_beginEdit();
	}
}
