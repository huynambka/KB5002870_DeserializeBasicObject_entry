using System.Linq;

namespace Cobalt;

public static class FssHttpDependencies
{
	public static void AddDependency(Request request, Request dependsOnRequest, RequestBatch requestBatch, FssHttpDependencyType type)
	{
		switch (type)
		{
		case FssHttpDependencyType.OnSuccess:
			request.AddDependency(new RequestDependency(dependsOnRequest, null));
			break;
		case FssHttpDependencyType.OnNotSupported:
			request.AddDependency(new RequestDependency(dependsOnRequest, new Error(ErrorValue.RequestNotSupported)));
			break;
		case FssHttpDependencyType.OnFail:
			request.AddDependency(new RequestDependency(dependsOnRequest, null, triggerOnErrorIsFound: false));
			break;
		case FssHttpDependencyType.OnSuccessOrNotSupported:
			request.DependencyType = RequestDependencyType.Or;
			request.AddDependency(new RequestDependency(dependsOnRequest, new Error(ErrorValue.RequestNotSupported)));
			request.AddDependency(new RequestDependency(dependsOnRequest, null));
			if (dependsOnRequest.Dependencies == null)
			{
				break;
			}
			{
				foreach (RequestDependency dependency in dependsOnRequest.Dependencies)
				{
					if (dependency.ResultTrigger != null && dependency.ResultTrigger.ErrorValue == ErrorValue.RequestNotSupported)
					{
						NoOpRequest noOpRequest = new NoOpRequest();
						requestBatch.AddRequest(noOpRequest);
						noOpRequest.AddDependency(new RequestDependency(dependsOnRequest, new Error(ErrorValue.RequestDependencyNotSatisfied)));
						noOpRequest.AddDependency(new RequestDependency(dependency.DependentOn, null));
						request.AddDependency(new RequestDependency(noOpRequest, new Error(ErrorValue.RequestDependencyNotSatisfied), triggerOnErrorIsFound: false));
					}
				}
				break;
			}
		case FssHttpDependencyType.OnExecute:
		{
			bool flag = false;
			if (dependsOnRequest.Dependencies.Any((RequestDependency superDependency) => superDependency.ResultTrigger == null || (superDependency.ResultTrigger.ErrorValue == ErrorValue.RequestDependencyNotSatisfied && !superDependency.TriggerOnErrorIsFound)))
			{
				flag = true;
				request.AddDependency(new RequestDependency(dependsOnRequest, new Error(ErrorValue.RequestDependencyNotSatisfied), triggerOnErrorIsFound: false));
			}
			if (!flag)
			{
				request.DependencyType = RequestDependencyType.Or;
				request.AddDependency(new RequestDependency(dependsOnRequest, null));
				request.AddDependency(new RequestDependency(dependsOnRequest, null, triggerOnErrorIsFound: false));
			}
			break;
		}
		}
	}
}
