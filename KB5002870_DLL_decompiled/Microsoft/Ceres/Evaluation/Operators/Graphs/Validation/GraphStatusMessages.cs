using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs.Validation;

[Serializable]
public class GraphStatusMessages
{
	private static readonly List<OperatorStatusMessage> noOperatorMessages = new List<OperatorStatusMessage>(0);

	private static readonly List<GlobalGraphStatusMessage> noGlobalMessages = new List<GlobalGraphStatusMessage>(0);

	public IEnumerable<OperatorStatusMessage> OperatorMessages { get; private set; }

	public IEnumerable<GlobalGraphStatusMessage> GlobalMessages { get; private set; }

	public OperatorGraph Graph { get; private set; }

	public ValidationStatus Status { get; private set; }

	public bool HasOperatorMessages => OperatorMessages.Any();

	public bool HasGlobalMessages => GlobalMessages.Any();

	public GraphStatusMessages(OperatorGraph graph, ValidationStatus status, IEnumerable<OperatorStatusMessage> operatorMessages, IEnumerable<GlobalGraphStatusMessage> globalMessages)
	{
		Graph = graph;
		Status = status;
		OperatorMessages = operatorMessages ?? noOperatorMessages;
		GlobalMessages = globalMessages ?? noGlobalMessages;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Status: ").Append(Status);
		if (HasOperatorMessages || HasGlobalMessages)
		{
			stringBuilder.AppendLine(", Messages: ");
			stringBuilder.Append(FormatMessages());
		}
		return stringBuilder.ToString();
	}

	private string FormatMessages()
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (OperatorStatusMessage operatorMessage in OperatorMessages)
		{
			if (!flag)
			{
				stringBuilder.Append("\r\n");
			}
			flag = false;
			stringBuilder.Append('[').Append(operatorMessage.Reporter).Append("] ")
				.Append(operatorMessage.ToString());
		}
		foreach (GlobalGraphStatusMessage globalMessage in GlobalMessages)
		{
			if (!flag)
			{
				stringBuilder.Append("\r\n");
			}
			flag = false;
			stringBuilder.Append('[').Append(globalMessage.Reporter).Append("] ")
				.Append(globalMessage.ToString());
		}
		return stringBuilder.ToString();
	}
}
