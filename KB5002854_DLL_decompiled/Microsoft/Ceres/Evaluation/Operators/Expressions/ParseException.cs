using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions;

[Serializable]
public sealed class ParseException : Exception
{
	private int position;

	public int Position => position;

	public ParseException(string message, int position)
		: base(message)
	{
		this.position = position;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("position", position);
	}

	private ParseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		position = (int)info.GetValue("position", typeof(int));
	}

	public ParseException()
	{
		position = -1;
	}

	public ParseException(string message)
		: this(message, -1)
	{
	}

	public ParseException(string message, Exception exception)
		: base(message, exception)
	{
		position = -1;
	}

	public override string ToString()
	{
		return $"{Message} (at index {position})";
	}
}
