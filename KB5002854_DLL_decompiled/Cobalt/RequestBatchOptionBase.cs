using System;

namespace Cobalt;

public abstract class RequestBatchOptionBase<TInputObject, TOutputObject> : RequestBatchOption where TInputObject : InputData, new() where TOutputObject : OutputData, new()
{
	public sealed override InputData InputObject
	{
		get
		{
			return Input;
		}
		set
		{
			Input = (TInputObject)value;
		}
	}

	public sealed override OutputData OutputObject
	{
		get
		{
			return Output;
		}
		set
		{
			Output = (TOutputObject)value;
		}
	}

	public sealed override Type TypeOfInputObject => typeof(TInputObject);

	public sealed override Type TypeOfOutputObject => typeof(TOutputObject);

	public TInputObject Input { get; set; }

	public TOutputObject Output { get; set; }

	protected RequestBatchOptionBase()
	{
		Input = new TInputObject();
		Output = new TOutputObject();
	}

	protected RequestBatchOptionBase(RequestBatchOptionBase<TInputObject, TOutputObject> source)
	{
		TInputObject input = source.Input;
		Input = (TInputObject)input.Clone();
		TOutputObject output = source.Output;
		Output = (TOutputObject)output.Clone();
	}

	public sealed override void EnsureInputObject()
	{
		if (InputObject == null)
		{
			InputObject = new TInputObject();
		}
	}

	public sealed override void EnsureOutputObject()
	{
		if (OutputObject == null)
		{
			OutputObject = new TOutputObject();
		}
	}
}
