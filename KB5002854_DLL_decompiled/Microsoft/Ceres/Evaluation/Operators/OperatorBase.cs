using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Compound;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;

namespace Microsoft.Ceres.Evaluation.Operators;

[Serializable]
public abstract class OperatorBase : NamedPlugIn
{
	private static string componentName = typeof(OperatorBase).FullName;

	internal static readonly ReadOnlyCollection<string> NoLabels = new ReadOnlyCollection<string>(new List<string>());

	private readonly IList<Edge> outputEdges = new List<Edge>(0);

	private readonly ReadOnlyCollection<Edge> readonlyOutputEdges;

	private readonly IList<Edge> inputEdges = new List<Edge>(0);

	private readonly ReadOnlyCollection<Edge> readonlyInputEdges;

	protected IQueueListener queueListener;

	private string queueuListenerCopySource;

	private readonly OperatorStatus operatorStatus;

	private string labelNamespace;

	private string label;

	private string fullLabel;

	public int InputCount => inputEdges.Count;

	public int TimeoutSeconds { get; protected set; }

	public ReadOnlyCollection<Edge> Inputs => readonlyInputEdges;

	public ReadOnlyCollection<Edge> InputsCopy => new List<Edge>(inputEdges).AsReadOnly();

	public Edge SingleInput
	{
		get
		{
			if (!HasSingleInput())
			{
				throw new InvalidOperationException(string.Concat("The single input was requested, but ", this, " has ", InputCount, " inputs."));
			}
			return inputEdges[0];
		}
	}

	public OperatorBase SinglePredecessor
	{
		get
		{
			if (InputCount == 1)
			{
				return inputEdges[0].Source;
			}
			throw new InvalidOperationException(string.Concat("The single predecessor was requested, but ", this, " has ", InputCount, " predecessors."));
		}
	}

	public int OutputCount => outputEdges.Count;

	public ReadOnlyCollection<Edge> Outputs => readonlyOutputEdges;

	public ReadOnlyCollection<Edge> OutputsCopy => new List<Edge>(outputEdges).AsReadOnly();

	public Edge SingleOutput
	{
		get
		{
			if (!HasSingleOutput())
			{
				throw new InvalidOperationException(string.Concat("The single output was requested, but ", this, " has ", OutputCount, " outputs."));
			}
			return outputEdges[0];
		}
	}

	public OperatorBase SingleSuccessor
	{
		get
		{
			if (OutputCount == 1)
			{
				return outputEdges[0].Target;
			}
			throw new InvalidOperationException(string.Concat("The single successor was requested, but ", this, " has ", OutputCount, " successors."));
		}
	}

	public OperatorGraph Owner { get; internal set; }

	[NoTestForDefaults]
	[Property(Name = "label")]
	public string Label
	{
		get
		{
			return label;
		}
		set
		{
			label = value;
			fullLabel = null;
		}
	}

	[NoTestForDefaults]
	public string LabelNamespace
	{
		get
		{
			return labelNamespace;
		}
		set
		{
			labelNamespace = value;
			fullLabel = null;
		}
	}

	[NoTestForDefaults]
	public string FullLabel => fullLabel ?? (fullLabel = (string.IsNullOrEmpty(LabelNamespace) ? Label : (LabelNamespace + "/" + Label)));

	[NoTestForDefaults]
	[Property(Name = "errorTarget")]
	public string ErrorTarget { get; set; }

	[NoTestForDefaults]
	[Property(Name = "additionalSuccessors")]
	public IList<string> AdditionalSuccessors { get; set; }

	public string SubgraphString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			AppendOperatorString(stringBuilder);
			if (InputCount > 0)
			{
				stringBuilder.Append(";");
				foreach (Edge input in Inputs)
				{
					stringBuilder.Append(input.Source.SubgraphString);
					stringBuilder.Append(",");
				}
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}
	}

	public virtual IQueueListener Listener
	{
		get
		{
			return null;
		}
		protected set
		{
		}
	}

	protected OperatorBase()
	{
		operatorStatus = new OperatorStatus(this);
		SetStatusObject(operatorStatus);
		readonlyOutputEdges = new ReadOnlyCollection<Edge>(outputEdges);
		readonlyInputEdges = new ReadOnlyCollection<Edge>(inputEdges);
		queueListener = null;
	}

	public bool HasSingleInput()
	{
		return InputCount == 1;
	}

	public OperatorBase GetPredecessor(int index)
	{
		if (index > -1 && index < InputCount)
		{
			return inputEdges[index].Source;
		}
		throw new ArgumentException(string.Concat("Illegal predecessor #: ", index, ", ", this, " has ", InputCount, " inputs"));
	}

	internal void AddInput(Edge edge)
	{
		if (edge == null)
		{
			throw new ArgumentNullException("edge", "Null edge was added");
		}
		if (edge.Target != this)
		{
			throw new ArgumentException("Cannot add input edge which does not have this operator as its target", "edge");
		}
		inputEdges.Add(edge);
	}

	internal void ReplaceInput(Edge edge, Edge with)
	{
		if (edge == null)
		{
			throw new ArgumentNullException("edge", "Null edge was added");
		}
		if (edge.Target != this)
		{
			throw new ArgumentException("Cannot add input edge which does not have this operator as its target", "edge");
		}
		inputEdges[inputEdges.IndexOf(edge)] = with;
	}

	internal void RemoveInput(Edge input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input", "Cannote remove a null input");
		}
		if (input.Target != this)
		{
			throw new ArgumentException("Supplied edge to remove as an input was not an input of the operator", "input");
		}
		inputEdges.Remove(input);
	}

	internal void RemoveAllInputs()
	{
		inputEdges.Clear();
	}

	public bool HasSingleOutput()
	{
		return OutputCount == 1;
	}

	internal void AddOutput(Edge outputEdge)
	{
		if (outputEdge == null)
		{
			throw new ArgumentNullException("outputEdge", "Null output edge was added");
		}
		if (outputEdge.Source != this)
		{
			throw new ArgumentException("Cannot add output edge of which this operator is not the source", "outputEdge");
		}
		outputEdges.Add(outputEdge);
	}

	internal void ReplaceOutput(Edge edge, Edge with)
	{
		if (edge == null)
		{
			throw new ArgumentNullException("edge", "Null output edge was added");
		}
		if (edge.Source != this)
		{
			throw new ArgumentException("Cannot add output edge of which this operator is not the source", "edge");
		}
		outputEdges[outputEdges.IndexOf(edge)] = with;
	}

	internal void RemoveOutput(Edge output)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output", "Cannote remove a null output");
		}
		if (output.Source != this)
		{
			throw new ArgumentException("Supplied edge to remove as an output was not an output of the operator", "output");
		}
		outputEdges.Remove(output);
	}

	internal void RemoveAllOutputs()
	{
		outputEdges.Clear();
	}

	protected abstract string ToArgumentString();

	public new OperatorBase Duplicate()
	{
		OperatorBase operatorBase = MakeDuplicate();
		operatorBase.labelNamespace = labelNamespace;
		operatorBase.fullLabel = fullLabel;
		operatorBase.TimeoutSeconds = TimeoutSeconds;
		if (queueListener != null)
		{
			operatorBase.queueuListenerCopySource = queueListener.Source;
		}
		OnDuplicate(operatorBase);
		return operatorBase;
	}

	protected abstract OperatorBase MakeDuplicate();

	public virtual EvaluationMode GetOutputMode(int outputPosition)
	{
		if (InputCount != 0)
		{
			if (outputPosition != 0)
			{
				return EvaluationMode.Push;
			}
			return EvaluationMode.Neutral;
		}
		return EvaluationMode.Pull;
	}

	public virtual EvaluationMode GetInputMode(int inputPosition)
	{
		if (OutputCount != 0)
		{
			if (inputPosition != 0)
			{
				return EvaluationMode.Pull;
			}
			return Outputs[0].Mode;
		}
		return EvaluationMode.Push;
	}

	public new IEnumerable<OperatorStatusMessage> GetStatusMessages()
	{
		return operatorStatus.StatusMessages;
	}

	public virtual InputOutputRelation GetInputOutputRelation(int inputPosition, int outputPosition)
	{
		OperatorAttribute operatorAttribute = OperatorUtils.GetOperatorAttribute(GetType());
		return operatorAttribute.InputOutputRelation;
	}

	internal void ClearValidationStatusCascading(HashSet<OperatorBase> alreadyVisited)
	{
		if (alreadyVisited.Contains(this))
		{
			return;
		}
		ClearStatusObject();
		alreadyVisited.Add(this);
		foreach (OperatorBase item in Inputs.Select((Edge i) => i.Source))
		{
			item.ClearValidationStatusCascading(alreadyVisited);
		}
	}

	internal void ValidateIfNotValidatedCascading()
	{
		if (GetStatus() != ValidationStatus.NotValidated)
		{
			return;
		}
		foreach (OperatorBase item in Inputs.Select((Edge i) => i.Source))
		{
			item.ValidateIfNotValidatedCascading();
		}
		ValidateOperator(operatorStatus);
	}

	internal void ValidateOperator(OperatorStatus status)
	{
		//IL_00b0: Expected O, but got Unknown
		//IL_0175: Expected O, but got Unknown
		Edge edge = null;
		if (!string.IsNullOrEmpty(ErrorTarget))
		{
			if (InputCount > 1)
			{
				status.AddError("Error targets are not permitted on operators that have multiple inputs.");
			}
			edge = outputEdges.Where((Edge edge2) => ErrorTarget.Equals(edge2.Target.Label)).FirstOrDefault();
			if (edge == null)
			{
				status.AddError(string.Format(CultureInfo.InvariantCulture, "The error target {0} cannot be located as an immediate successor of the operator.", new object[1] { ErrorTarget }));
			}
			else
			{
				RemoveOutput(edge);
			}
		}
		ValidateInputAndOutput(operatorStatus);
		if (status.Status == ValidationStatus.NotValidated)
		{
			status.Status = ValidationStatus.Ok;
		}
		try
		{
			ValidateAndType(operatorStatus, inputEdges);
		}
		catch (InvalidFieldNameException ex)
		{
			InvalidFieldNameException ex2 = ex;
			operatorStatus.AddError(((Exception)(object)ex2).Message);
		}
		catch (Exception ex3)
		{
			operatorStatus.AddError("There was an error validating the operator. See the log for the complete stack trace.");
			ULS.SendTraceTag(2241434u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)10, string.Concat(componentName, " : Validation of operator ", this, " cause an error. ", ex3));
		}
		finally
		{
			if (edge != null)
			{
				if (this is ICompoundOperator)
				{
					edge.RecordSetType = RecordSetTypeDescriptors.CompoundOperatorErrorEdgeDescriptor;
				}
				else
				{
					IRecordSetTypeDescriptor val = null;
					if (InputCount == 1)
					{
						val = SingleInput.RecordSetType;
					}
					if (val == null || val.RecordType == null)
					{
						val = RecordSetTypeDescriptors.Create();
					}
					try
					{
						edge.RecordSetType = RecordSetTypeDescriptors.CreateErrorEdgeDescriptor(val);
					}
					catch (SchemaException ex4)
					{
						SchemaException ex5 = ex4;
						status.AddError(((Exception)(object)ex5).Message, null, this);
					}
				}
				AddOutput(edge);
			}
		}
	}

	protected sealed override void Validate(PlugInStatus status)
	{
		throw new NotSupportedException("Operators may only be validated as parts of operator graphs. Using a validation controller.");
	}

	protected abstract void ValidateInputAndOutput(OperatorStatus status);

	protected abstract void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges);

	public void QueueListenerEvent()
	{
		if (queueListener != null)
		{
			queueListener.NewItemOnQueue();
		}
		else
		{
			if (queueuListenerCopySource == null)
			{
				return;
			}
			OperatorBase operatorBase = null;
			if (queueuListenerCopySource.StartsWith("##subgraph##"))
			{
				string subgraphString = queueuListenerCopySource.Substring("##subgraph##".Length);
				operatorBase = Owner.Operators.FirstOrDefault((OperatorBase x) => x.SubgraphString.Equals(subgraphString));
			}
			else
			{
				operatorBase = Owner.GetOperator(queueuListenerCopySource);
			}
			if (operatorBase != null)
			{
				queueListener = operatorBase.Listener;
				queueListener.NewItemOnQueue();
			}
		}
	}

	public virtual bool AddQueueListener(IQueueListener listener)
	{
		return false;
	}

	private void AppendOperatorString(StringBuilder builder)
	{
		if (!string.IsNullOrEmpty(base.Namespace))
		{
			builder.Append(base.Namespace);
			builder.Append('.');
		}
		builder.Append(base.Name);
		builder.Append("(");
		string text = ToArgumentString();
		if (text != null && text.Trim().Length > 0)
		{
			builder.Append(text);
		}
	}

	public sealed override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendOperatorString(stringBuilder);
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
