using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Tabular;

[Serializable]
public class TomValidationException : TomException
{
	public ValidationError Error { get; internal set; }

	internal TomValidationException(ValidationError error)
		: base(error.Message)
	{
		Error = error;
	}

	internal TomValidationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Error = (ValidationError)info.GetValue("Error", typeof(ValidationError));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("Error", Error, typeof(ValidationError));
		((Exception)(object)this).GetObjectData(info, context);
	}
}
