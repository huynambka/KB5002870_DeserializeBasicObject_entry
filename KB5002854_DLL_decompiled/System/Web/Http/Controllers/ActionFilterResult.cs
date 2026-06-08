using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace System.Web.Http.Controllers;

internal class ActionFilterResult : IHttpActionResult
{
	private struct ActionInvoker
	{
		private readonly HttpActionContext _context;

		private readonly CancellationToken _cancellationToken;

		private readonly ServicesContainer _controllerServices;

		public ActionInvoker(HttpActionContext context, CancellationToken cancellationToken, ServicesContainer controllerServices)
		{
			_context = context;
			_cancellationToken = cancellationToken;
			_controllerServices = controllerServices;
		}

		public Task<HttpResponseMessage> InvokeActionAsync()
		{
			return _controllerServices.GetActionInvoker().InvokeActionAsync(_context, _cancellationToken);
		}
	}

	private readonly HttpActionBinding _binding;

	private readonly HttpActionContext _context;

	private readonly ServicesContainer _services;

	private readonly IActionFilter[] _filters;

	public ActionFilterResult(HttpActionBinding binding, HttpActionContext context, ServicesContainer services, IActionFilter[] filters)
	{
		_binding = binding;
		_context = context;
		_services = services;
		_filters = filters;
	}

	public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		await _binding.ExecuteBindingAsync(_context, cancellationToken);
		ActionInvoker actionInvoker = new ActionInvoker(_context, cancellationToken, _services);
		if (_filters.Length == 0)
		{
			return await actionInvoker.InvokeActionAsync();
		}
		return await InvokeActionWithActionFilters(innerAction: (ActionInvoker innerInvoker) => innerInvoker.InvokeActionAsync(), actionContext: _context, cancellationToken: cancellationToken, filters: _filters, state: actionInvoker)();
	}

	public static Func<Task<HttpResponseMessage>> InvokeActionWithActionFilters(HttpActionContext actionContext, CancellationToken cancellationToken, IActionFilter[] filters, Func<Task<HttpResponseMessage>> innerAction)
	{
		Func<Task<HttpResponseMessage>> func = innerAction;
		for (int num = filters.Length - 1; num >= 0; num--)
		{
			IActionFilter arg = filters[num];
			Func<Func<Task<HttpResponseMessage>>, IActionFilter, Func<Task<HttpResponseMessage>>> func2 = (Func<Task<HttpResponseMessage>> continuation, IActionFilter innerFilter) => () => innerFilter.ExecuteActionFilterAsync(actionContext, cancellationToken, continuation);
			func = func2(func, arg);
		}
		return func;
	}

	private static Func<Task<HttpResponseMessage>> InvokeActionWithActionFilters<T>(HttpActionContext actionContext, CancellationToken cancellationToken, IActionFilter[] filters, Func<T, Task<HttpResponseMessage>> innerAction, T state)
	{
		return InvokeActionWithActionFilters(actionContext, cancellationToken, filters, () => innerAction(state));
	}
}
