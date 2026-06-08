using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E3 RID: 9955
	internal class AbstractSyntaxTreeInternalError : IXmlSerializable
	{
		// Token: 0x06017FA3 RID: 98211 RVA: 0x0091150F File Offset: 0x0090F70F
		public AbstractSyntaxTreeInternalError()
		{
		}

		// Token: 0x06017FA4 RID: 98212 RVA: 0x00911517 File Offset: 0x0090F717
		internal AbstractSyntaxTreeInternalError(CalcAstErrorCodes errorCode, int position)
		{
			this.m_errorCode = errorCode;
			this.m_error = this.GetErrorTypeFromErrorCode(errorCode);
			this.m_position = position;
		}

		// Token: 0x06017FA5 RID: 98213 RVA: 0x0091153A File Offset: 0x0090F73A
		internal AbstractSyntaxTreeInternalError(ErrorType error)
		{
			this.Error = error;
			this.ErrorCode = CalcAstErrorCodes.Ok;
			this.Position = -1;
		}

		// Token: 0x170073E3 RID: 29667
		// (get) Token: 0x06017FA6 RID: 98214 RVA: 0x00911557 File Offset: 0x0090F757
		// (set) Token: 0x06017FA7 RID: 98215 RVA: 0x0091155F File Offset: 0x0090F75F
		internal ErrorType Error
		{
			get
			{
				return this.m_error;
			}
			private set
			{
				this.m_error = value;
			}
		}

		// Token: 0x170073E4 RID: 29668
		// (get) Token: 0x06017FA8 RID: 98216 RVA: 0x00911568 File Offset: 0x0090F768
		// (set) Token: 0x06017FA9 RID: 98217 RVA: 0x00911570 File Offset: 0x0090F770
		internal CalcAstErrorCodes ErrorCode
		{
			get
			{
				return this.m_errorCode;
			}
			private set
			{
				this.m_errorCode = value;
			}
		}

		// Token: 0x170073E5 RID: 29669
		// (get) Token: 0x06017FAA RID: 98218 RVA: 0x00911579 File Offset: 0x0090F779
		// (set) Token: 0x06017FAB RID: 98219 RVA: 0x00911581 File Offset: 0x0090F781
		internal int Position
		{
			get
			{
				return this.m_position;
			}
			private set
			{
				this.m_position = value;
			}
		}

		// Token: 0x06017FAC RID: 98220 RVA: 0x0091158C File Offset: 0x0090F78C
		public override string ToString()
		{
			switch (this.ErrorCode)
			{
			case CalcAstErrorCodes.EvaluateDiv0:
				return "#DIV/0!";
			case CalcAstErrorCodes.EvaluateValue:
				return "#VALUE!";
			case CalcAstErrorCodes.EvaluateRef:
				return "#REF!";
			case CalcAstErrorCodes.EvaluateName:
				return "#NAME?";
			case CalcAstErrorCodes.EvaluateNum:
				return "#NUM!";
			case CalcAstErrorCodes.EvaluateNA:
				return "#N/A";
			case CalcAstErrorCodes.EvaluateNull:
				return "#NULL!";
			default:
				return "#" + this.ErrorCode.ToString();
			}
		}

		// Token: 0x06017FAD RID: 98221 RVA: 0x0091160C File Offset: 0x0090F80C
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			int errorCode = (int)this.ErrorCode;
			writer.WriteStartElement("AstError");
			writer.WriteAttributeString("ErrorCode", errorCode.ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("Position", this.Position.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
		}

		// Token: 0x06017FAE RID: 98222 RVA: 0x00911668 File Offset: 0x0090F868
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			reader.Read();
			if (reader.IsStartElement("AstError"))
			{
				int num = int.Parse(reader.GetAttribute("ErrorCode"), CultureInfo.InvariantCulture);
				int num2 = int.Parse(reader.GetAttribute("Position"), CultureInfo.InvariantCulture);
				this.ErrorCode = (CalcAstErrorCodes)num;
				this.Position = num2;
				this.Error = this.GetErrorTypeFromErrorCode(this.ErrorCode);
			}
		}

		// Token: 0x06017FAF RID: 98223 RVA: 0x009116D5 File Offset: 0x0090F8D5
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x06017FB0 RID: 98224 RVA: 0x009116D8 File Offset: 0x0090F8D8
		internal bool IsEvaluationResult()
		{
			return this.ErrorCode >= CalcAstErrorCodes.EvaluateDiv0 && this.ErrorCode <= CalcAstErrorCodes.EvaluateCircular;
		}

		// Token: 0x06017FB1 RID: 98225 RVA: 0x009116F4 File Offset: 0x0090F8F4
		internal string GetClientEvaluationErrors()
		{
			string text;
			switch (this.ErrorCode)
			{
			case CalcAstErrorCodes.EvaluateDiv0:
			case CalcAstErrorCodes.EvaluateValue:
			case CalcAstErrorCodes.EvaluateRef:
			case CalcAstErrorCodes.EvaluateName:
			case CalcAstErrorCodes.EvaluateNum:
			case CalcAstErrorCodes.EvaluateNA:
			case CalcAstErrorCodes.EvaluateCircular:
				text = "#ERROR";
				break;
			case CalcAstErrorCodes.EvaluateNull:
				text = string.Empty;
				break;
			default:
				throw new InvalidOperationException("Value is not a evaluation result.");
			}
			return text;
		}

		// Token: 0x06017FB2 RID: 98226 RVA: 0x00911754 File Offset: 0x0090F954
		internal string GetEvaluationResult()
		{
			string text;
			switch (this.ErrorCode)
			{
			case CalcAstErrorCodes.EvaluateDiv0:
				text = "DIV0";
				break;
			case CalcAstErrorCodes.EvaluateValue:
				text = "VALUE";
				break;
			case CalcAstErrorCodes.EvaluateRef:
				text = "REF";
				break;
			case CalcAstErrorCodes.EvaluateName:
				text = "NAME";
				break;
			case CalcAstErrorCodes.EvaluateNum:
				text = "NUM";
				break;
			case CalcAstErrorCodes.EvaluateNA:
				text = "NA";
				break;
			case CalcAstErrorCodes.EvaluateNull:
				text = "NULL";
				break;
			case CalcAstErrorCodes.EvaluateCircular:
				text = "CIRCULAR";
				break;
			default:
				throw new InvalidOperationException("Value is not a evaluation result.");
			}
			return text;
		}

		// Token: 0x06017FB3 RID: 98227 RVA: 0x009117E4 File Offset: 0x0090F9E4
		private ErrorType GetErrorTypeFromErrorCode(CalcAstErrorCodes errorCode)
		{
			ErrorType errorType = ErrorType.Unexpected;
			if (errorCode < CalcAstErrorCodes.TreeCreateError)
			{
				errorType = ErrorType.ParseError;
			}
			else if (errorCode == CalcAstErrorCodes.TreeCreateError)
			{
				errorType = ErrorType.TreeCreateError;
			}
			else if (errorCode < CalcAstErrorCodes.EvaluateLastError)
			{
				this.m_error = ErrorType.EvaluationError;
			}
			return errorType;
		}

		// Token: 0x0400F3F4 RID: 62452
		internal const string ErrorDIV0String = "#DIV/0!";

		// Token: 0x0400F3F5 RID: 62453
		internal const string ErrorVALUEString = "#VALUE!";

		// Token: 0x0400F3F6 RID: 62454
		internal const string ErrorREFtring = "#REF!";

		// Token: 0x0400F3F7 RID: 62455
		internal const string ErrorNAMEString = "#NAME?";

		// Token: 0x0400F3F8 RID: 62456
		internal const string ErrorNUMString = "#NUM!";

		// Token: 0x0400F3F9 RID: 62457
		internal const string ErrorNAString = "#N/A";

		// Token: 0x0400F3FA RID: 62458
		internal const string ErrorNULLString = "#NULL!";

		// Token: 0x0400F3FB RID: 62459
		private const string SerializeElementName = "AstError";

		// Token: 0x0400F3FC RID: 62460
		private const string SerializeAttributeErrorCode = "ErrorCode";

		// Token: 0x0400F3FD RID: 62461
		private const string SerializeAttributePosition = "Position";

		// Token: 0x0400F3FE RID: 62462
		private const string ErrorGenericString = "#ERROR";

		// Token: 0x0400F3FF RID: 62463
		private ErrorType m_error;

		// Token: 0x0400F400 RID: 62464
		private CalcAstErrorCodes m_errorCode;

		// Token: 0x0400F401 RID: 62465
		private int m_position;
	}
}
