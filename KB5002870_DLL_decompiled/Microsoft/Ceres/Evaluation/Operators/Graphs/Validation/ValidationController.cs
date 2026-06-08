using System.Collections.Generic;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Container;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

public class ValidationController : IValidationController
{
	private sealed class ValidationControllerMutex
	{
	}

	private IList<IGraphValidator> validators = new List<IGraphValidator>();

	private readonly LocalOperatorValidator localValidator = new LocalOperatorValidator();

	private readonly ValidationControllerMutex mutex = new ValidationControllerMutex();

	public ValidationController()
	{
		validators.Add(new CycleDetectingValidator());
		validators.Add(localValidator);
	}

	public void AddValidator(IGraphValidator validator)
	{
		lock (mutex)
		{
			List<IGraphValidator> list = new List<IGraphValidator>(validators);
			if (!list.Contains(validator))
			{
				list.Add(validator);
			}
			validators = list;
		}
	}

	public bool RemoveValidator(IGraphValidator validator)
	{
		lock (mutex)
		{
			List<IGraphValidator> list = new List<IGraphValidator>(validators);
			bool flag = list.Remove(validator);
			if (flag)
			{
				validators = list;
			}
			return flag;
		}
	}

	public GraphStatusMessages ValidateGraph(OperatorGraph graph)
	{
		GraphStatus graphStatus = new GraphStatus();
		IList<IGraphValidator> list = Interlocked.CompareExchange(ref validators, validators, validators);
		foreach (IGraphValidator item in list)
		{
			try
			{
				item.ValidateGraph(graphStatus, graph);
				if (graphStatus.Status == ValidationStatus.Error && item.IsFailFast)
				{
					break;
				}
			}
			catch (StaleServiceReferenceException)
			{
				RemoveValidator(item);
			}
		}
		if (graphStatus.Status != ValidationStatus.Error)
		{
			graph.ValidationData.GraphWideValidationStatus = ValidationStatus.Ok;
			graphStatus.Status = ValidationStatus.Ok;
		}
		else
		{
			graph.ValidationData.GraphWideValidationStatus = graphStatus.Status;
		}
		return new GraphStatusMessages(graph, graphStatus.Status, graphStatus.OperatorStatusMessages, graphStatus.GlobalStatusMessages);
	}

	public GraphStatusMessages LocalValidateAndType(OperatorGraph graph)
	{
		GraphStatus graphStatus = new GraphStatus();
		localValidator.ValidateGraph(graphStatus, graph);
		return new GraphStatusMessages(graph, graphStatus.Status, graphStatus.OperatorStatusMessages, graphStatus.GlobalStatusMessages);
	}
}
