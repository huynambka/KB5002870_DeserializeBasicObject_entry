using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server.Calculation;

internal class AbstractSyntaxTreeInternalError : IXmlSerializable
{
	internal const string ErrorDIV0String = "#DIV/0!";

	internal const string ErrorVALUEString = "#VALUE!";

	internal const string ErrorREFtring = "#REF!";

	internal const string ErrorNAMEString = "#NAME?";

	internal const string ErrorNUMString = "#NUM!";

	internal const string ErrorNAString = "#N/A";

	internal const string ErrorNULLString = "#NULL!";

	private const string SerializeElementName = "AstError";

	private const string SerializeAttributeErrorCode = "ErrorCode";

	private const string SerializeAttributePosition = "Position";

	private const string ErrorGenericString = "#ERROR";

	private ErrorType m_error;

	private CalcAstErrorCodes m_errorCode;

	private int m_position;

	internal ErrorType Error
	{
		get
		{
			return m_error;
		}
		private set
		{
			m_error = value;
		}
	}

	internal CalcAstErrorCodes ErrorCode
	{
		get
		{
			return m_errorCode;
		}
		private set
		{
			m_errorCode = value;
		}
	}

	internal int Position
	{
		get
		{
			return m_position;
		}
		private set
		{
			m_position = value;
		}
	}

	public AbstractSyntaxTreeInternalError()
	{
	}

	internal AbstractSyntaxTreeInternalError(CalcAstErrorCodes errorCode, int position)
	{
		m_errorCode = errorCode;
		m_error = GetErrorTypeFromErrorCode(errorCode);
		m_position = position;
	}

	internal AbstractSyntaxTreeInternalError(ErrorType error)
	{
		Error = error;
		ErrorCode = CalcAstErrorCodes.Ok;
		Position = -1;
	}

	public override string ToString()
	{
		return ErrorCode switch
		{
			CalcAstErrorCodes.EvaluateDiv0 => "#DIV/0!", 
			CalcAstErrorCodes.EvaluateValue => "#VALUE!", 
			CalcAstErrorCodes.EvaluateRef => "#REF!", 
			CalcAstErrorCodes.EvaluateName => "#NAME?", 
			CalcAstErrorCodes.EvaluateNum => "#NUM!", 
			CalcAstErrorCodes.EvaluateNA => "#N/A", 
			CalcAstErrorCodes.EvaluateNull => "#NULL!", 
			_ => "#" + ErrorCode, 
		};
	}

	void IXmlSerializable.WriteXml(XmlWriter writer)
	{
		int errorCode = (int)ErrorCode;
		writer.WriteStartElement("AstError");
		writer.WriteAttributeString("ErrorCode", errorCode.ToString(CultureInfo.InvariantCulture));
		writer.WriteAttributeString("Position", Position.ToString(CultureInfo.InvariantCulture));
		writer.WriteEndElement();
	}

	void IXmlSerializable.ReadXml(XmlReader reader)
	{
		reader.Read();
		if (reader.IsStartElement("AstError"))
		{
			int errorCode = int.Parse(reader.GetAttribute("ErrorCode"), CultureInfo.InvariantCulture);
			int position = int.Parse(reader.GetAttribute("Position"), CultureInfo.InvariantCulture);
			ErrorCode = (CalcAstErrorCodes)errorCode;
			Position = position;
			Error = GetErrorTypeFromErrorCode(ErrorCode);
		}
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	internal bool IsEvaluationResult()
	{
		if (ErrorCode >= CalcAstErrorCodes.EvaluateDiv0)
		{
			return ErrorCode <= CalcAstErrorCodes.EvaluateCircular;
		}
		return false;
	}

	internal string GetClientEvaluationErrors()
	{
		string text = null;
		switch (ErrorCode)
		{
		case CalcAstErrorCodes.EvaluateDiv0:
		case CalcAstErrorCodes.EvaluateValue:
		case CalcAstErrorCodes.EvaluateRef:
		case CalcAstErrorCodes.EvaluateName:
		case CalcAstErrorCodes.EvaluateNum:
		case CalcAstErrorCodes.EvaluateNA:
		case CalcAstErrorCodes.EvaluateCircular:
			return "#ERROR";
		case CalcAstErrorCodes.EvaluateNull:
			return string.Empty;
		default:
			throw new InvalidOperationException("Value is not a evaluation result.");
		}
	}

	internal string GetEvaluationResult()
	{
		string text = null;
		return ErrorCode switch
		{
			CalcAstErrorCodes.EvaluateDiv0 => "DIV0", 
			CalcAstErrorCodes.EvaluateValue => "VALUE", 
			CalcAstErrorCodes.EvaluateRef => "REF", 
			CalcAstErrorCodes.EvaluateName => "NAME", 
			CalcAstErrorCodes.EvaluateNum => "NUM", 
			CalcAstErrorCodes.EvaluateNA => "NA", 
			CalcAstErrorCodes.EvaluateNull => "NULL", 
			CalcAstErrorCodes.EvaluateCircular => "CIRCULAR", 
			_ => throw new InvalidOperationException("Value is not a evaluation result."), 
		};
	}

	private ErrorType GetErrorTypeFromErrorCode(CalcAstErrorCodes errorCode)
	{
		ErrorType result = ErrorType.Unexpected;
		if (errorCode < CalcAstErrorCodes.TreeCreateError)
		{
			result = ErrorType.ParseError;
		}
		else if (errorCode == CalcAstErrorCodes.TreeCreateError)
		{
			result = ErrorType.TreeCreateError;
		}
		else if (errorCode < CalcAstErrorCodes.EvaluateLastError)
		{
			m_error = ErrorType.EvaluationError;
		}
		return result;
	}
}
