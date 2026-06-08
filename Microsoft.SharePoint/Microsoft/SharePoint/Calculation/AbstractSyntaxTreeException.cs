using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026DC RID: 9948
	[Serializable]
	internal class AbstractSyntaxTreeException : Exception
	{
		// Token: 0x06017F8C RID: 98188 RVA: 0x00911429 File Offset: 0x0090F629
		internal AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId exceptionId)
		{
			this.m_id = exceptionId;
		}

		// Token: 0x06017F8D RID: 98189 RVA: 0x00911438 File Offset: 0x0090F638
		internal AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId exceptionId, string message)
			: base(message)
		{
			this.m_id = exceptionId;
		}

		// Token: 0x06017F8E RID: 98190 RVA: 0x00911448 File Offset: 0x0090F648
		internal AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId exceptionId, Exception ex)
			: base(ex.Message, ex)
		{
			this.m_id = exceptionId;
		}

		// Token: 0x06017F8F RID: 98191 RVA: 0x0091145E File Offset: 0x0090F65E
		protected AbstractSyntaxTreeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170073DD RID: 29661
		// (get) Token: 0x06017F90 RID: 98192 RVA: 0x00911468 File Offset: 0x0090F668
		internal AbstractSyntaxTreeException.MessageId ExceptionId
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x0400F3AC RID: 62380
		private AbstractSyntaxTreeException.MessageId m_id;

		// Token: 0x020026DD RID: 9949
		internal enum MessageId
		{
			// Token: 0x0400F3AE RID: 62382
			None,
			// Token: 0x0400F3AF RID: 62383
			CustomFunctionNotFound,
			// Token: 0x0400F3B0 RID: 62384
			InvalidPropertyNameEmpty,
			// Token: 0x0400F3B1 RID: 62385
			InvalidPropertyNameNestedBrackets,
			// Token: 0x0400F3B2 RID: 62386
			InvalidPropertyNameMissingOpeningBracket,
			// Token: 0x0400F3B3 RID: 62387
			InvalidPropertyNameEmptyBracket,
			// Token: 0x0400F3B4 RID: 62388
			InvalidPropertyNameStartWithPropertySeparator,
			// Token: 0x0400F3B5 RID: 62389
			InvalidPropertyNamePropertySeparatorWithinBrackets,
			// Token: 0x0400F3B6 RID: 62390
			InvalidPropertyNamePropertySeparatorAtTheEnd,
			// Token: 0x0400F3B7 RID: 62391
			InsertChildWrongIndex,
			// Token: 0x0400F3B8 RID: 62392
			ExpressionGeneratorUnsupportedOperation,
			// Token: 0x0400F3B9 RID: 62393
			ExpressionGeneratorUnaryOperationWrongArgumentsCount,
			// Token: 0x0400F3BA RID: 62394
			ExpressionGeneratorUnsupportedUnaryOperation,
			// Token: 0x0400F3BB RID: 62395
			ExpressionGeneratorBinaryOperationWrongArgumentsCount,
			// Token: 0x0400F3BC RID: 62396
			ExpressionGeneratorUnsupportedBinaryOperation,
			// Token: 0x0400F3BD RID: 62397
			ExpressionGeneratorUnknownErrorValue,
			// Token: 0x0400F3BE RID: 62398
			GetPropertyValueContextNotSpecified,
			// Token: 0x0400F3BF RID: 62399
			OtherException
		}
	}
}
