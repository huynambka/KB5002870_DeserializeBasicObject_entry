using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Calculation;

[Serializable]
internal class AbstractSyntaxTreeException : Exception
{
	internal enum MessageId
	{
		None,
		CustomFunctionNotFound,
		InvalidPropertyNameEmpty,
		InvalidPropertyNameNestedBrackets,
		InvalidPropertyNameMissingOpeningBracket,
		InvalidPropertyNameEmptyBracket,
		InvalidPropertyNameStartWithPropertySeparator,
		InvalidPropertyNamePropertySeparatorWithinBrackets,
		InvalidPropertyNamePropertySeparatorAtTheEnd,
		InsertChildWrongIndex,
		ExpressionGeneratorUnsupportedOperation,
		ExpressionGeneratorUnaryOperationWrongArgumentsCount,
		ExpressionGeneratorUnsupportedUnaryOperation,
		ExpressionGeneratorBinaryOperationWrongArgumentsCount,
		ExpressionGeneratorUnsupportedBinaryOperation,
		ExpressionGeneratorUnknownErrorValue,
		GetPropertyValueContextNotSpecified,
		OtherException
	}

	private MessageId m_id;

	internal MessageId ExceptionId => m_id;

	internal AbstractSyntaxTreeException(MessageId exceptionId)
	{
		m_id = exceptionId;
	}

	internal AbstractSyntaxTreeException(MessageId exceptionId, string message)
		: base(message)
	{
		m_id = exceptionId;
	}

	internal AbstractSyntaxTreeException(MessageId exceptionId, Exception ex)
		: base(ex.Message, ex)
	{
		m_id = exceptionId;
	}

	protected AbstractSyntaxTreeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
