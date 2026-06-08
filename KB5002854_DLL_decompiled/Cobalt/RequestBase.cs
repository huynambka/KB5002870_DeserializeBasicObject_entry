using System;

namespace Cobalt;

public abstract class RequestBase<TInputObject, TOutputObject> : Request where TInputObject : InputData, new() where TOutputObject : OutputData, new()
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
public abstract class RequestBase<T, TInputObject, TOutputObject> : Request where T : RequestBase<T, TInputObject, TOutputObject> where TInputObject : InputData, new() where TOutputObject : OutputData, new()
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
