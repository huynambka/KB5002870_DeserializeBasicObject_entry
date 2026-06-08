using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.Evaluation.DataModel;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public class DocParsingEvaluationException : EvaluationException
{
	public long InternalErrorCode { get; private set; }

	public DocParsingEvaluationException()
	{
		InternalErrorCode = 0L;
	}

	public DocParsingEvaluationException(string message, Exception baseException)
		: base(message, baseException)
	{
		InternalErrorCode = 0L;
		ParsingException ex = (ParsingException)(object)((baseException is ParsingException) ? baseException : null);
		if (ex != null)
		{
			InternalErrorCode = ex.InternalErrorCode;
		}
	}

	public DocParsingEvaluationException(string message)
		: base(message)
	{
		InternalErrorCode = 0L;
	}

	public DocParsingEvaluationException(Exception baseException)
		: base(baseException)
	{
		InternalErrorCode = 0L;
		ParsingException ex = (ParsingException)(object)((baseException is ParsingException) ? baseException : null);
		if (ex != null)
		{
			InternalErrorCode = ex.InternalErrorCode;
		}
	}

	protected DocParsingEvaluationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		InternalErrorCode = info.GetInt64("InternalErrorCode");
	}
}
