using System.Transactions;

namespace Microsoft.SharePoint.Workflow;

internal sealed class SPPendingWork
{
	private object[] _args;

	private SPWorkflowExternalDataExchangeService.BatchOperation _method;

	private PostProcess _postSuccess;

	private SPWorkflowPendingWorkOptions _options;

	public SPWorkflowExternalDataExchangeService.BatchOperation Method => _method;

	public object[] Args => _args;

	public SPWorkflowPendingWorkOptions Options => _options;

	internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, PostProcess postSuccess, params object[] args)
		: this(method, postSuccess, SPWorkflowPendingWorkOptions.None, args)
	{
	}

	internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, PostProcess postSuccess, SPWorkflowPendingWorkOptions options, params object[] args)
	{
		_method = method;
		_postSuccess = postSuccess;
		_args = args;
		_options = options;
	}

	internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, params object[] args)
		: this(method, null, SPWorkflowPendingWorkOptions.None, args)
	{
	}

	internal SPPendingWork(SPWorkflowExternalDataExchangeService.BatchOperation method, SPWorkflowPendingWorkOptions options, params object[] args)
		: this(method, null, options, args)
	{
	}

	public void PerformWorkNow(Transaction txn)
	{
		if (_method != null)
		{
			_method(txn, _args);
		}
	}

	public void Cleanup(bool succeeded)
	{
		if (succeeded && _postSuccess != null)
		{
			_postSuccess(_args);
		}
	}
}
