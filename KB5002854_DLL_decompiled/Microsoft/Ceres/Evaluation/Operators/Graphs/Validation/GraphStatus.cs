using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[Serializable]
public class GraphStatus
{
	private readonly IList<GlobalGraphStatusMessage> globalStatusMessages = new List<GlobalGraphStatusMessage>();

	private readonly IList<OperatorStatusMessage> operatorStatusMessages = new List<OperatorStatusMessage>();

	[NonSerialized]
	private IGraphValidator currentValidator;

	public IGraphValidator CurrentValidator
	{
		get
		{
			return currentValidator;
		}
		set
		{
			currentValidator = value;
		}
	}

	public ValidationStatus Status { get; set; }

	public IEnumerable<GlobalGraphStatusMessage> GlobalStatusMessages => globalStatusMessages;

	public IEnumerable<OperatorStatusMessage> OperatorStatusMessages => operatorStatusMessages;

	public bool HasGlobalStatusMessages()
	{
		return globalStatusMessages.Count != 0;
	}

	public bool HasOperatorStatusMessages()
	{
		return operatorStatusMessages.Count != 0;
	}

	public void AddWarning(string message, IEnumerable<OperatorBase> involvedOperators)
	{
		globalStatusMessages.Add(GlobalGraphStatusMessage.Warning(CurrentValidator, message, involvedOperators));
	}

	public void AddError(string message, IEnumerable<OperatorBase> involvedOperators)
	{
		Status = ValidationStatus.Error;
		globalStatusMessages.Add(GlobalGraphStatusMessage.Error(CurrentValidator, message, involvedOperators));
	}

	internal void AddOperatorMessages(IEnumerable<OperatorStatusMessage> messages)
	{
		Status = (messages.Any((OperatorStatusMessage osm) => osm.Severity == Severity.Error) ? ValidationStatus.Error : Status);
		foreach (OperatorStatusMessage message in messages)
		{
			operatorStatusMessages.Add(message);
		}
	}

	internal void Clear()
	{
		globalStatusMessages.Clear();
		operatorStatusMessages.Clear();
	}
}
