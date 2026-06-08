using System.Collections.Generic;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class RequestDependencyGraph : Graph<RequestDependencyGraph.RequestNode, RequestDependencyGraph>
{
	public class RequestNode : GraphNode<RequestNode, RequestDependencyGraph>
	{
		private readonly List<RequestNode> _dependencies = new List<RequestNode>();

		public override IList<RequestNode> ChildList => _dependencies;

		public Request Request { get; private set; }

		public RequestNode(Request request)
		{
			Request = request;
		}

		public void AddChild(RequestNode node)
		{
			OnDerivedBeforeAddChild(node);
			_dependencies.Add(node);
			OnDerivedAfterAddChild(node);
		}

		public override void DisconnectChild(RequestNode node)
		{
			if (_dependencies.Contains(node))
			{
				OnDerivedBeforeRemoveChild(node);
				_dependencies.Remove(node);
				OnDerivedAfterRemoveChild(node);
			}
		}
	}

	private readonly IEnumerable<RequestNode> _roots;

	public override IEnumerable<RequestNode> Roots => _roots;

	public RequestDependencyGraph(IEnumerable<Request> requests)
	{
		Dictionary<Request, RequestNode> dictionary = new Dictionary<Request, RequestNode>();
		foreach (Request request in requests)
		{
			if (!dictionary.TryGetValue(request, out var value))
			{
				value = new RequestNode(request);
				dictionary.Add(request, value);
			}
			foreach (RequestDependency dependency in request.Dependencies)
			{
				if (!dictionary.TryGetValue(dependency.DependentOn, out var value2))
				{
					value2 = new RequestNode(dependency.DependentOn);
					dictionary.Add(dependency.DependentOn, value2);
				}
				if (!value2.Children.Contains(value))
				{
					value2.AddChild(value);
				}
			}
		}
		_roots = Graph<RequestNode, RequestDependencyGraph>.FindRoots(dictionary.Values, detectCycles: true, findCircularCycles: true, out var cyclesDetected);
		if (cyclesDetected)
		{
			throw new ErrorExceptionTag(18994135u, ErrorValue.RequestDependencyCycle);
		}
	}
}
