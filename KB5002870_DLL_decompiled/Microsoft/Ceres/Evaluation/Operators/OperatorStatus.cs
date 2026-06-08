using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public class OperatorStatus : PlugInStatus
{
	private readonly IList<OperatorStatusMessage> statusMessages = new List<OperatorStatusMessage>(1);

	private readonly OperatorBase owner;

	public new IList<OperatorStatusMessage> StatusMessages
	{
		get
		{
			IList<OperatorStatusMessage> result = new List<OperatorStatusMessage>(statusMessages);
			EnumerableHelper.ForEach<PlugInStatusMessage>((IEnumerable<PlugInStatusMessage>)base.StatusMessages, (Action<PlugInStatusMessage>)delegate(PlugInStatusMessage m)
			{
				result.Add(new OperatorStatusMessage(owner, m));
			});
			return result;
		}
	}

	internal OperatorStatus(OperatorBase owner)
		: base(owner)
	{
		this.owner = owner;
	}

	public void AddWarning(string message, string involvedProperty, OperatorBase involvedInput)
	{
		statusMessages.Add(OperatorStatusMessage.Warning(owner, message, involvedProperty, involvedInput));
	}

	public void AddError(string message, string involvedProperty, OperatorBase involvedInput)
	{
		statusMessages.Add(OperatorStatusMessage.Error(owner, message, involvedProperty, involvedInput));
		base.Status = ValidationStatus.Error;
	}

	internal override void Clear()
	{
		base.Clear();
		foreach (Edge output in owner.Outputs)
		{
			output.RecordSetType = null;
		}
		statusMessages.Clear();
	}

	public void SetSingleOutput(IRecordSetTypeDescriptor type)
	{
		SetOutput(0, type);
	}

	public void SetAllOutputs(IRecordSetTypeDescriptor type)
	{
		foreach (Edge output in owner.Outputs)
		{
			SetOutput(output, type);
		}
	}

	public void SetOutput(int outEdgeIndex, IRecordSetTypeDescriptor type)
	{
		IList<Edge> outputs = owner.Outputs;
		if (outputs.Count > outEdgeIndex)
		{
			outputs[outEdgeIndex].RecordSetType = type;
		}
	}

	public void SetOutput(Edge edge, IRecordSetTypeDescriptor type)
	{
		edge.RecordSetType = type;
	}
}
