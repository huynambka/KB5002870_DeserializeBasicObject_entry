using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class NodeConsistencyChangesErrorCollection
{
	private List<NodeConsistencyChangesErrorInfo> _errorList;

	private Action<NodeConsistencyChangesErrorInfo> _newErrorAction;

	public void AddError(NodeConsistencyChangesErrorInfo errorInfo)
	{
		_errorList.Add(errorInfo);
		if (_newErrorAction != null)
		{
			_newErrorAction(errorInfo);
		}
	}

	public bool HasErrors()
	{
		return _errorList.Count > 0;
	}

	public NodeConsistencyChangesErrorCollection()
		: this(null, null)
	{
	}

	public NodeConsistencyChangesErrorCollection(IEnumerable<NodeConsistencyChangesErrorInfo> errorList)
		: this(errorList, null)
	{
	}

	public NodeConsistencyChangesErrorCollection(Action<NodeConsistencyChangesErrorInfo> errorAction)
		: this(null, errorAction)
	{
	}

	public NodeConsistencyChangesErrorCollection(IEnumerable<NodeConsistencyChangesErrorInfo> errorList, Action<NodeConsistencyChangesErrorInfo> errorAction)
	{
		_errorList = ((errorList != null) ? new List<NodeConsistencyChangesErrorInfo>(errorList) : new List<NodeConsistencyChangesErrorInfo>());
		_newErrorAction = errorAction;
	}
}
