using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using Microsoft.Office.Access.Server.Calculation.Interface;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Calculation;

internal class AbstractSyntaxTreeNode
{
	[Flags]
	internal enum AstIteratorFlags
	{
		None = 0,
		IsCamlCompatible = 1,
		big02 = 2,
		bit03 = 4,
		IsVisitedCaml = 8,
		bit04 = 0x10,
		bit05 = 0x20,
		bit06 = 0x40,
		bit07 = 0x80,
		bit08 = 0x100,
		bit09 = 0x200,
		bit10 = 0x400,
		bit11 = 0x800,
		bit12 = 0x1000,
		bit13 = 0x2000,
		bit14 = 0x4000,
		bit15 = 0x8000
	}

	[Flags]
	internal enum AstCamlFunction
	{
		None = 0,
		And = 1,
		Or = 2,
		LT = 4,
		LE = 8,
		EQ = 0x10,
		NE = 0x20,
		GE = 0x40,
		GT = 0x80,
		IsNull = 0x100,
		IsNotNull = 0x200,
		bit11 = 0x400,
		Like = 0x800,
		bit12 = 0x1000,
		bit13 = 0x2000,
		bit14 = 0x4000,
		bit15 = 0x8000,
		In = 0x10000,
		Not = 0x20000
	}

	internal enum AstOperation
	{
		Nil = 0,
		UnaryMinus = 1,
		Add = 2,
		Sub = 3,
		Mul = 4,
		Div = 5,
		Power = 7,
		LT = 8,
		LE = 9,
		EQ = 16,
		GE = 17,
		GT = 18,
		NE = 19,
		Concat = 20,
		Percent = 21,
		Variable = 48,
		Function = 64,
		Property = 65,
		Value = 80,
		Error = 81
	}

	[Flags]
	private enum AstChangeFlags
	{
		None = 0,
		VariableNamesDirty = 1,
		AddChild = 2,
		RemoveChild = 4,
		ChangedNode = 8
	}

	internal const int LanguageNeutralLocale = 1033;

	internal const char CamlLikeSeparator = '*';

	internal const int SqlInRequiredArgumentCount = 2;

	internal const int SqlInOptionalArgumentCount = 63;

	internal static char[] InvalidCamlLikeChars = new char[5] { '?', '#', '[', ']', '!' };

	private ulong m_id;

	private AbstractSyntaxTreeNode m_parent;

	private AstOperation m_operation;

	private object m_value;

	private AstValueTypeInformation m_valueTypeInformation;

	private AstFunctionTypeInformation m_functionTypeInformation;

	private string m_originalName;

	private int m_childIndex = -1;

	private AbstractSyntaxTreeNode[] m_subNodes;

	private AstIteratorFlags m_iteratorFlags;

	private Hashtable m_variableNames;

	private Hashtable m_originalNames;

	internal ulong Id => m_id;

	internal AbstractSyntaxTreeNode Parent => m_parent;

	internal AstOperation Operation
	{
		get
		{
			return m_operation;
		}
		set
		{
			m_operation = value;
		}
	}

	internal AstValueTypeInformation ValueTypeInformation
	{
		get
		{
			return m_valueTypeInformation;
		}
		set
		{
			m_valueTypeInformation = value;
		}
	}

	internal AstFunctionTypeInformation FunctionTypeInformation
	{
		get
		{
			return m_functionTypeInformation;
		}
		set
		{
			m_functionTypeInformation = value;
		}
	}

	internal Type NodeSystemType
	{
		get
		{
			int num = 0;
			AstValueTypeInformation valueTypeInformation = ValueTypeInformation;
			Type typeFromHandle = typeof(object);
			if ((valueTypeInformation & AstValueTypeInformation.MultipleTypes) != AstValueTypeInformation.Undefined)
			{
				return typeof(object);
			}
			if ((valueTypeInformation & AstValueTypeInformation.TypeMask) == 0)
			{
				return typeof(object);
			}
			if ((valueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined)
			{
				typeFromHandle = typeof(double);
				num++;
			}
			if ((valueTypeInformation & AstValueTypeInformation.String) != AstValueTypeInformation.Undefined)
			{
				typeFromHandle = typeof(string);
				num++;
			}
			if ((valueTypeInformation & AstValueTypeInformation.Boolean) != AstValueTypeInformation.Undefined)
			{
				typeFromHandle = typeof(bool);
				num++;
			}
			if ((valueTypeInformation & AstValueTypeInformation.Error) != AstValueTypeInformation.Undefined)
			{
				typeFromHandle = typeof(Exception);
				num++;
			}
			if ((valueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined)
			{
				typeFromHandle = typeof(DateTime);
				num++;
			}
			if (num != 1)
			{
				typeFromHandle = typeof(object);
			}
			return typeFromHandle;
		}
	}

	internal AbstractSyntaxTreeNode[] Children => m_subNodes;

	internal object Value => m_value;

	internal int ChildIndex
	{
		get
		{
			return m_childIndex;
		}
		private set
		{
			m_childIndex = value;
		}
	}

	internal AstIteratorFlags IteratorFlags
	{
		get
		{
			return m_iteratorFlags;
		}
		set
		{
			m_iteratorFlags = value;
		}
	}

	internal Hashtable VariableNames
	{
		get
		{
			if (m_variableNames == null)
			{
				m_variableNames = ComputeVariableNames(originalNames: false);
			}
			return m_variableNames;
		}
	}

	internal Hashtable OriginalNames
	{
		get
		{
			if (m_originalNames == null)
			{
				m_originalNames = ComputeVariableNames(originalNames: true);
			}
			return m_originalNames;
		}
	}

	internal AbstractSyntaxTreeNode this[int i] => m_subNodes[i];

	internal AbstractSyntaxTreeNode(AbstractSyntaxTreeNode abstractSyntaxTreeNode, IAbstractSyntaxTreeIndexer indexer, bool copySubNodes)
	{
		SetId(indexer);
		m_operation = abstractSyntaxTreeNode.Operation;
		m_value = abstractSyntaxTreeNode.Value;
		m_valueTypeInformation = abstractSyntaxTreeNode.ValueTypeInformation;
		m_functionTypeInformation = abstractSyntaxTreeNode.FunctionTypeInformation;
		if (copySubNodes && abstractSyntaxTreeNode.m_subNodes != null && abstractSyntaxTreeNode.m_subNodes.Length != 0)
		{
			m_subNodes = new AbstractSyntaxTreeNode[abstractSyntaxTreeNode.m_subNodes.Length];
			for (int i = 0; i < abstractSyntaxTreeNode.m_subNodes.Length; i++)
			{
				OnlyInsertChild(i, new AbstractSyntaxTreeNode(abstractSyntaxTreeNode[i], indexer, copySubNodes));
			}
		}
	}

	internal AbstractSyntaxTreeNode(AstInteropNode interopNode, IAbstractSyntaxTreeIndexer indexer, int subnodesCount)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		SetId(indexer);
		m_operation = (AstOperation)interopNode.lcot;
		if (interopNode.pcvarValue != IntPtr.Zero)
		{
			m_value = Marshal.GetObjectForNativeVariant(interopNode.pcvarValue);
		}
		if (interopNode.wzName != IntPtr.Zero)
		{
			m_value = Marshal.PtrToStringUni(interopNode.wzName);
			if (Value is string text)
			{
				if (m_operation == AstOperation.Function)
				{
					SetFunctionName(text);
				}
				else
				{
					SetName(text);
				}
			}
		}
		m_valueTypeInformation = (AstValueTypeInformation)(interopNode.iType & 0x801F);
		m_functionTypeInformation = (AstFunctionTypeInformation)(interopNode.iType & 0x700);
		if (interopNode.cNodes != 0)
		{
			m_subNodes = new AbstractSyntaxTreeNode[interopNode.cNodes];
		}
		else
		{
			m_subNodes = new AbstractSyntaxTreeNode[subnodesCount];
		}
	}

	internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, AstOperation operation)
	{
		SetId(indexer);
		m_operation = operation;
		m_subNodes = new AbstractSyntaxTreeNode[0];
	}

	internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, object value)
	{
		SetId(indexer);
		m_operation = AstOperation.Value;
		m_value = value;
		m_subNodes = new AbstractSyntaxTreeNode[0];
		m_valueTypeInformation = GetAstTypeForSystemType(value?.GetType());
	}

	internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, object value, AstFunctionTypeInformation functionType)
	{
		SetId(indexer);
		m_operation = AstOperation.Function;
		m_value = value;
		m_functionTypeInformation = functionType;
		m_subNodes = new AbstractSyntaxTreeNode[0];
	}

	internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, AstOperation operation, object value)
	{
		SetId(indexer);
		m_operation = operation;
		m_value = value;
		m_subNodes = new AbstractSyntaxTreeNode[0];
	}

	internal static bool IsCamlLikePattern(object pattern)
	{
		string text = pattern as string;
		if (string.IsNullOrEmpty(text) || text.IndexOfAny(InvalidCamlLikeChars) != -1)
		{
			return false;
		}
		int num = text.IndexOf('*');
		int num2 = text.LastIndexOf('*');
		if ((num == 0 && num2 != text.Length - 1) || (num > 0 && num != text.Length - 1))
		{
			return false;
		}
		string[] array = text.Split('*');
		if (array == null || array.Length > 3)
		{
			return false;
		}
		string empty = string.Empty;
		empty = ((array.Length != 3) ? array[0].Trim() : array[1].Trim());
		return !string.IsNullOrEmpty(empty);
	}

	internal static void ProcessName(string name, StringBuilder stringStorage, ArrayList propertyElements, bool stripBrackets, out bool isProperty, out bool hasBrackets)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = true;
		hasBrackets = false;
		isProperty = false;
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(129024u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property cannot be set to an empty string.");
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameEmpty, "The operation failed.  The name property cannot be set to an empty string.");
		}
		for (int i = 0; i < name.Length; i++)
		{
			char c = name[i];
			if (c != '.' && c != '!')
			{
				num3 = i;
			}
			switch (c)
			{
			case '[':
				if (num != 0)
				{
					ULS.SendTraceTag(129025u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name ({0}) property cannot contain nested brackets at position {1}.", name, i);
					throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameNestedBrackets, "The operation failed.  The name property cannot contain nested brackets.");
				}
				if (!hasBrackets)
				{
					hasBrackets = true;
				}
				if (stripBrackets)
				{
					num2++;
				}
				num++;
				break;
			case ']':
				if (num != 1)
				{
					ULS.SendTraceTag(129026u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property ({0}) is missing an open bracket or \"[\".", name);
					throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameMissingOpeningBracket, "The operation failed.  The name property (" + name + ") is missing an open bracket or \"[\".");
				}
				if (name[i - 1] == '[')
				{
					ULS.SendTraceTag(129027u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property ({0}) can not contain empty brackets \"[]\".", name);
					throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameEmptyBracket, "The operation failed.  The name property (" + name + ") can not contain empty brackets \"[]\".");
				}
				if (stripBrackets)
				{
					num3--;
				}
				num--;
				break;
			default:
				stringStorage?.Append(c);
				break;
			}
			if (c == '.' || c == '!')
			{
				isProperty = true;
				if (flag)
				{
					ULS.SendTraceTag(129028u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed. The name property ({0}) cannot begin with a \".\" or \"!\".", name);
					throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameStartWithPropertySeparator, "The operation failed. The name property (" + name + ") cannot begin with a \".\" or \"!\".");
				}
				flag = true;
				if (propertyElements != null)
				{
					string value = name.Substring(num2, num3 - num2 + 1);
					propertyElements.Add(value);
					propertyElements.Add(c);
				}
				num2 = i + 1;
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(129029u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property ({0}) cannot end with a \".\" or \"!\".", name);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNamePropertySeparatorAtTheEnd, "The operation failed.  The name property (" + name + ") cannot end with a \".\" or \"!\".");
		}
		if (propertyElements != null)
		{
			string value2 = name.Substring(num2, num3 - num2 + 1);
			propertyElements.Add(value2);
		}
	}

	internal static DateTime DateTimeFromDouble(double doubleDateTime)
	{
		return DateTime.FromOADate(doubleDateTime);
	}

	internal static bool LocalizeExpression(AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, string expression, out object result)
	{
		if (lcidDataLocale == 1033)
		{
			result = expression;
			return true;
		}
		AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(null, null, functions, lcidDataLocale);
		AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
		try
		{
			try
			{
				ULS.SendTraceTag(129030u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Parsing expression: {0}.", expression);
				if (!LocalizeExpression(expression, lcidDataLocale, abstractSyntaxTreeCallback))
				{
					abstractSyntaxTreeInternalError = ((abstractSyntaxTreeCallback.FailReason == CalcAstErrorCodes.Ok) ? new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2) : new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition));
					ULS.SendTraceTag(129032u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Error (error code {0}, at position {1}) during expression ({2}) parsing.", abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expression);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(129033u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.LocalizeExpression: Exception during expression ({0}) parsing, exception: {1}.", expression, ex);
				if (abstractSyntaxTreeCallback.FailReason != CalcAstErrorCodes.Ok)
				{
					abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition);
					ULS.SendTraceTag(129034u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Exception during expression ({0}) parsing, reporting error instead (reason {1}, at position {2}) .", expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
				}
				if (abstractSyntaxTreeInternalError == null)
				{
					throw;
				}
			}
			if (abstractSyntaxTreeCallback.ExceptionDuringMarshaling != null)
			{
				ULS.SendTraceTag(129035u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.LocalizeExpression: Marshaling exception during expression ({0}) parsing, exception: {1}.", expression, abstractSyntaxTreeCallback.ExceptionDuringMarshaling);
				if (abstractSyntaxTreeCallback.FailReason == CalcAstErrorCodes.Ok || abstractSyntaxTreeCallback.FailedPosition != -2)
				{
					throw abstractSyntaxTreeCallback.ExceptionDuringMarshaling;
				}
				abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, -1);
			}
			if (abstractSyntaxTreeInternalError != null)
			{
				result = abstractSyntaxTreeInternalError;
				ULS.SendTraceTag(129036u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.LocalizeExpression: Failed to localize expression: {0} with error (error code {1}, at position {2}).", expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
				return false;
			}
			ULS.SendTraceTag(129037u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Succeeded localize expression: {0}.", expression);
			result = abstractSyntaxTreeCallback.LocalizedExpression;
			return true;
		}
		finally
		{
			abstractSyntaxTreeCallback.Dispose();
		}
	}

	internal static bool CreateTree(AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, string expression, IAbstractSyntaxTreeIndexer indexer, out object result)
	{
		AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(indexer, null, functions, lcidDataLocale);
		AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
		try
		{
			try
			{
				ULS.SendTraceTag(129038u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Parsing expression: {0}.", expression);
				if (!GetAbstractSyntaxTree(expression, lcidDataLocale, abstractSyntaxTreeCallback))
				{
					abstractSyntaxTreeInternalError = ((abstractSyntaxTreeCallback.FailReason == CalcAstErrorCodes.Ok) ? new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2) : new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition));
					ULS.SendTraceTag(129040u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Error (error code {0}, at position {1}) during expression ({2}) parsing.", abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expression);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(129041u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.CreateTree: Exception during expression ({0}) parsing, exception: {1}.", expression, ex);
				if (abstractSyntaxTreeCallback.FailReason != CalcAstErrorCodes.Ok)
				{
					abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition);
					ULS.SendTraceTag(129042u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Exception during expression ({0}) parsing, reporting error instead (reason {1}, at position {2}) .", expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
				}
				if (abstractSyntaxTreeInternalError == null)
				{
					throw;
				}
			}
			if (abstractSyntaxTreeCallback.ExceptionDuringMarshaling != null)
			{
				ULS.SendTraceTag(129043u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.CreateTree: Marshaling exception during expression ({0}) parsing, exception: {1}.", expression, abstractSyntaxTreeCallback.ExceptionDuringMarshaling);
				if (abstractSyntaxTreeCallback.FailReason == CalcAstErrorCodes.Ok || abstractSyntaxTreeCallback.FailedPosition != -2)
				{
					throw abstractSyntaxTreeCallback.ExceptionDuringMarshaling;
				}
				abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, -1);
			}
			if (abstractSyntaxTreeInternalError != null)
			{
				result = abstractSyntaxTreeInternalError;
				ULS.SendTraceTag(129044u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.CreateTree: Failed to evaluate expression: {0} with error (error code {1}, at position {2}).", expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
				return false;
			}
			ULS.SendTraceTag(129045u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Succeeded parsing expression: {0}.", expression);
			result = abstractSyntaxTreeCallback.RootNode;
			return true;
		}
		finally
		{
			abstractSyntaxTreeCallback.Dispose();
		}
	}

	internal static bool EvaluateExpression(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, int lcidCollationLocale, string expression, out CalcAstEvaluateType type, out object result)
	{
		using AbstractSyntaxTreeCallback callBack = new AbstractSyntaxTreeCallback(null, rootContext, functions, lcidDataLocale);
		return EvaluateExpression(callBack, lcidDataLocale, lcidCollationLocale, expression, out type, out result);
	}

	internal static bool EvaluateExpression(SPWeb web, IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, int lcidCollationLocale, string expression, out CalcAstEvaluateType type, out object result)
	{
		using AbstractSyntaxTreeCallback callBack = new AbstractSyntaxTreeCallback(web, null, rootContext, functions, lcidDataLocale);
		return EvaluateExpression(callBack, lcidDataLocale, lcidCollationLocale, expression, out type, out result);
	}

	internal static bool EvaluateExpressions(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, int lcidCollationLocale, int cachedExpressionsCount, string[] names, string[] expressions, string[] valueNames, object[] values, out CalcAstEvaluateType[] types, out object[] results)
	{
		using AbstractSyntaxTreeCallback callBack = new AbstractSyntaxTreeCallback(null, rootContext, functions, lcidDataLocale);
		return EvaluateExpressions(null, callBack, lcidDataLocale, lcidCollationLocale, cachedExpressionsCount, names, expressions, valueNames, values, out types, out results);
	}

	internal static bool EvaluateExpressions(ExpressionEvaluator evaluator, AbstractSyntaxTreeCallback callBack, int lcidDataLocale, int lcidCollationLocale, int cachedExpressionsCount, string[] names, string[] expressions, string[] valueNames, object[] values, out CalcAstEvaluateType[] types, out object[] results)
	{
		AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
		try
		{
			try
			{
				ULS.SendTraceTag(129046u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpressions: Evaluating expression: {0}.", expressions);
				if (!EvaluateExpressions(evaluator, cachedExpressionsCount, names, expressions, valueNames, values, lcidDataLocale, lcidCollationLocale, callBack))
				{
					abstractSyntaxTreeInternalError = ((callBack.FailReason == CalcAstErrorCodes.Ok) ? new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2) : new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition));
					ULS.SendTraceTag(129048u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "Error (error code {0}, at position {1}) during expression ({2}) evaluation.", abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expressions);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(129049u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "Exception during expression ({0}) evaluation, exception: {1}.", expressions, ex);
				if (callBack.FailReason != CalcAstErrorCodes.Ok)
				{
					abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition);
					ULS.SendTraceTag(129050u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "Exception during expression ({0}) evaluation, reporting error instead (reason {1}, at position {2}) .", expressions, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
				}
				if (abstractSyntaxTreeInternalError == null)
				{
					throw;
				}
			}
			if (callBack.ExceptionDuringMarshaling != null)
			{
				ULS.SendTraceTag(129051u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "Marshaling exception during expression ({0}) evaluation, exception: {1}.", expressions, callBack.ExceptionDuringMarshaling);
				if (callBack.ExceptionDuringMarshaling is AccessServerMessageIdException)
				{
					throw callBack.ExceptionDuringMarshaling;
				}
				ULS.SendTraceTag(129052u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "Exception during marshaling: {0}.", callBack.ExceptionDuringMarshaling);
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.OtherException, callBack.ExceptionDuringMarshaling);
			}
			if (abstractSyntaxTreeInternalError != null)
			{
				types = new CalcAstEvaluateType[1];
				results = new object[1];
				if (abstractSyntaxTreeInternalError.ErrorCode == CalcAstErrorCodes.EvaluateNull)
				{
					types[0] = CalcAstEvaluateType.Null;
					results[0] = null;
					return true;
				}
				types[0] = CalcAstEvaluateType.CalcAstError;
				results[0] = abstractSyntaxTreeInternalError;
				ULS.SendTraceTag(129053u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "Failed to evaluate expression: {0} with error (error code {1}, at position {2}).", expressions, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
				return abstractSyntaxTreeInternalError.IsEvaluationResult();
			}
			results = callBack.EvaluationResults;
			if (results == null)
			{
				types = new CalcAstEvaluateType[0];
				results = new object[0];
				ULS.SendTraceTag(129054u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "Failed to evaluate expression: {0}. There is no error and no result.", expressions);
				types[0] = CalcAstEvaluateType.CalcAstError;
				results[0] = ErrorType.Unexpected;
				return false;
			}
			int i = 0;
			types = new CalcAstEvaluateType[results.Length];
			for (; i < results.Length; i++)
			{
				types[i] = GetResultType(results[i], (expressions == null) ? null : expressions[i]);
				ULS.SendTraceTag(129056u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpressions: Succeeded evaluating expression: {0}.", (expressions == null) ? "cached" : expressions[i]);
			}
			return true;
		}
		finally
		{
			callBack.Dispose();
		}
	}

	internal static bool TranslateExpressionToScript(string expression, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, out string script, out string[] argumentNames)
	{
		using AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(null, null, functions, lcidDataLocale);
		bool result = TranslateExpressionToScript(expression, lcidDataLocale, abstractSyntaxTreeCallback, out script);
		argumentNames = (string[])abstractSyntaxTreeCallback.EvaluationResult;
		return result;
	}

	internal static bool LocalizeExpression(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
	{
		return CalculationEngine.Default.LocalizeExpression(expression, lcidDataLocale, callBack);
	}

	internal static bool GetAbstractSyntaxTree(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
	{
		return CalculationEngine.Default.GetAbstractSyntaxTree(expression, lcidDataLocale, callBack);
	}

	internal static bool EvaluateExpression(string expression, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
	{
		return CalculationEngine.Default.EvaluateExpression(expression, lcidDataLocale, lcidCollationLocale, callBack);
	}

	internal static bool TranslateExpressionToScript(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack, out string script)
	{
		return CalculationEngine.Default.TranslateExpressionToScript(expression, lcidDataLocale, callBack, out script);
	}

	internal static bool EvaluateExpressions(ExpressionEvaluator evaluator, int cachedExpressionsCount, string[] names, string[] expressions, string[] valueNames, object[] values, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
	{
		string[] array = null;
		string[] array2 = null;
		if (names != null)
		{
			array = new string[names.Length];
			for (int i = 0; i < names.Length; i++)
			{
				array[i] = XmlConvert.EncodeLocalName(names[i]);
			}
		}
		if (valueNames != null)
		{
			array2 = new string[valueNames.Length];
			for (int j = 0; j < valueNames.Length; j++)
			{
				array2[j] = XmlConvert.EncodeLocalName(valueNames[j]);
			}
		}
		return CalculationEngine.Default.EvaluateExpressions(evaluator, cachedExpressionsCount, array, names, expressions, valueNames, array2, values, lcidDataLocale, lcidCollationLocale, callBack);
	}

	internal bool Evaluate(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidLocaleData, int lcidLocaleCollation, out CalcAstEvaluateType type, out object result)
	{
		AbstractSyntaxTreeToExpression abstractSyntaxTreeToExpression = new AbstractSyntaxTreeToExpression();
		string expression = abstractSyntaxTreeToExpression.GetExpression(this);
		return EvaluateExpression(rootContext, functions, lcidLocaleData, lcidLocaleCollation, expression, out type, out result);
	}

	internal AstCamlFunction GetCamlFunction()
	{
		AstCamlFunction result = AstCamlFunction.None;
		switch (Operation)
		{
		case AstOperation.LT:
			result = AstCamlFunction.LT;
			break;
		case AstOperation.LE:
			result = AstCamlFunction.LE;
			break;
		case AstOperation.EQ:
			result = AstCamlFunction.EQ;
			break;
		case AstOperation.NE:
			result = AstCamlFunction.NE;
			break;
		case AstOperation.GE:
			result = AstCamlFunction.GE;
			break;
		case AstOperation.GT:
			result = AstCamlFunction.GT;
			break;
		case AstOperation.Function:
		{
			string text = (string)Value;
			if (text.Equals("AND", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.And;
			}
			else if (text.Equals("AND.DB", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.And;
			}
			else if (text.Equals("OR", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.Or;
			}
			else if (text.Equals("OR.DB", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.Or;
			}
			else if (text.Equals("ISNULL", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.IsNull;
			}
			else if (text.Equals("SQL.LIKE", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.Like;
			}
			else if (text.Equals("SQL.IN", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.In;
			}
			else if (text.Equals("NOT", StringComparison.OrdinalIgnoreCase))
			{
				result = AstCamlFunction.Not;
			}
			break;
		}
		default:
			result = AstCamlFunction.None;
			break;
		}
		return result;
	}

	internal bool IsCamlNode()
	{
		if (IsSetIteratorFlag(AstIteratorFlags.IsVisitedCaml))
		{
			return IsSetIteratorFlag(AstIteratorFlags.IsCamlCompatible);
		}
		if (IsCamlLeafNode())
		{
			if (ValueTypeInformation == AstValueTypeInformation.Undefined || ValueTypeInformation == AstValueTypeInformation.Error)
			{
				SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
				return false;
			}
			SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
			return true;
		}
		AstCamlFunction camlFunction = GetCamlFunction();
		switch (camlFunction)
		{
		case AstCamlFunction.None:
			SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
			return false;
		case AstCamlFunction.IsNull:
			if (Children != null && Children.Length == 1 && Children[0].IsCamlVariableOrPropertyNode() && Children[0].ValueTypeInformation != AstValueTypeInformation.Undefined)
			{
				SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
				return true;
			}
			SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
			return false;
		case AstCamlFunction.Not:
			if (Children != null && Children.Length == 1 && Children[0].IsCamlNotChildNode() && Children[0].IsCamlNode())
			{
				SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
				return true;
			}
			SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
			return false;
		case AstCamlFunction.Like:
			if (Children != null && Children.Length == 2 && Children[0].IsCamlVariableOrPropertyNode() && Children[0].ValueTypeInformation == AstValueTypeInformation.String && Children[1].Operation == AstOperation.Value && IsCamlLikePattern(Children[1].Value))
			{
				SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
				return true;
			}
			SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
			return false;
		case AstCamlFunction.In:
		{
			if (Children == null || Children.Length < 2 || Children.Length > 65 || !Children[0].IsCamlVariableOrPropertyNode() || Children[0].ValueTypeInformation == AstValueTypeInformation.Undefined)
			{
				SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
				return false;
			}
			AstValueTypeInformation valueTypeInformation = Children[0].ValueTypeInformation;
			for (int j = 1; j < Children.Length; j++)
			{
				if (Children[j].Operation != AstOperation.Value || Children[j].ValueTypeInformation != valueTypeInformation)
				{
					SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
					return false;
				}
			}
			SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
			return true;
		}
		default:
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			AbstractSyntaxTreeNode[] children = Children;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in children)
			{
				if (!abstractSyntaxTreeNode.IsCamlNode())
				{
					SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				if (abstractSyntaxTreeNode.Operation == AstOperation.Value)
				{
					num3++;
				}
				else if (abstractSyntaxTreeNode.IsCamlVariableOrPropertyNode())
				{
					if (abstractSyntaxTreeNode.ValueTypeInformation != AstValueTypeInformation.Boolean)
					{
						num2++;
					}
					num++;
				}
				else
				{
					num4++;
				}
			}
			if (IsCamlComparisonOperatorNode())
			{
				if (num != 1 || num3 != 1 || num4 != 0 || !IsCamlComparison())
				{
					SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
				return true;
			}
			if (camlFunction == AstCamlFunction.And || camlFunction == AstCamlFunction.Or)
			{
				if (num2 != 0 || num3 != 0)
				{
					SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				SetIteratorFlags(AstIteratorFlags.IsCamlCompatible | AstIteratorFlags.IsVisitedCaml);
				return true;
			}
			SetIteratorFlags(AstIteratorFlags.IsVisitedCaml);
			return false;
		}
		}
	}

	internal void UpdateTreeTypeInformation()
	{
		UpdateTreeTypeInformation(forceUpdateParent: true);
	}

	internal void SetVariableSystemTypeInformation(string variableName, Type systemType)
	{
		AstValueTypeInformation astTypeForSystemType = GetAstTypeForSystemType(systemType);
		SetVariableTypeInformation(variableName, astTypeForSystemType);
	}

	internal void SetVariableTypeInformation(string variableName, AstValueTypeInformation valueTypeInformation)
	{
		if (VariableNames.ContainsKey(variableName))
		{
			AbstractSyntaxTreeNode[] array = (AbstractSyntaxTreeNode[])VariableNames[variableName];
			AbstractSyntaxTreeNode[] array2 = array;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in array2)
			{
				abstractSyntaxTreeNode.ValueTypeInformation = valueTypeInformation;
				abstractSyntaxTreeNode.UpdateTreeTypeInformation();
			}
		}
		else
		{
			ULS.SendTraceTag(129057u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.SetVariableTypeInformation: Trying to set value to variable ({0}) that is not referenced by this tree.", variableName);
		}
	}

	internal void OnlyInsertChild(int index, AbstractSyntaxTreeNode child)
	{
		m_subNodes[index] = child;
		child.m_parent = this;
		child.ChildIndex = index;
	}

	internal void ReplaceWithName(string name)
	{
		SetName(name);
		m_subNodes = new AbstractSyntaxTreeNode[0];
		if (m_variableNames != null)
		{
			MarkChanged(AstChangeFlags.VariableNamesDirty);
		}
	}

	internal void ReplaceWithValue(object newValue)
	{
		AstValueTypeInformation astTypeForSystemType = GetAstTypeForSystemType(newValue?.GetType());
		m_operation = AstOperation.Value;
		m_value = newValue;
		m_subNodes = new AbstractSyntaxTreeNode[0];
		if (astTypeForSystemType != ValueTypeInformation)
		{
			m_valueTypeInformation = astTypeForSystemType;
			UpdateTreeTypeInformation();
		}
		if (m_variableNames != null)
		{
			MarkChanged(AstChangeFlags.VariableNamesDirty);
		}
	}

	internal void ReplaceWithNode(AbstractSyntaxTreeNode replace)
	{
		bool flag = false;
		m_operation = replace.m_operation;
		m_subNodes = replace.m_subNodes;
		replace.m_subNodes = new AbstractSyntaxTreeNode[0];
		m_value = replace.m_value;
		if (m_valueTypeInformation != replace.m_valueTypeInformation)
		{
			flag = true;
			m_valueTypeInformation = replace.m_valueTypeInformation;
		}
		replace.m_value = null;
		if (m_subNodes != null)
		{
			AbstractSyntaxTreeNode[] subNodes = m_subNodes;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in subNodes)
			{
				abstractSyntaxTreeNode.m_parent = this;
			}
		}
		if (flag)
		{
			UpdateTreeTypeInformation();
		}
		MarkChanged(AstChangeFlags.VariableNamesDirty);
	}

	internal void InsertChild(int index, AbstractSyntaxTreeNode child, IAbstractSyntaxTreeIndexer indexer)
	{
		if (index < -1)
		{
			ULS.SendTraceTag(129058u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.InsertChild: The index ({0}) provided  is not valid.", index);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InsertChildWrongIndex, index.ToString(CultureInfo.InvariantCulture));
		}
		if (index == -1)
		{
			index = ((m_subNodes != null) ? m_subNodes.Length : 0);
		}
		if (m_subNodes == null)
		{
			m_subNodes = new AbstractSyntaxTreeNode[index + 1];
		}
		else
		{
			AbstractSyntaxTreeNode[] array = new AbstractSyntaxTreeNode[m_subNodes.Length + 1];
			int i;
			for (i = 0; i < index; i++)
			{
				array[i] = m_subNodes[i];
			}
			for (; i < m_subNodes.Length; i++)
			{
				array[i + 1] = m_subNodes[i];
				array[i + 1].ChildIndex = i + 1;
			}
			m_subNodes = array;
		}
		OnlyInsertChild(index, child);
		child.Reindex(indexer);
		MarkChanged(AstChangeFlags.AddChild);
	}

	internal void RemoveChild(int index)
	{
		AbstractSyntaxTreeNode abstractSyntaxTreeNode = m_subNodes[index];
		abstractSyntaxTreeNode.ChildIndex = -1;
		abstractSyntaxTreeNode.m_parent = null;
		if (m_subNodes.Length == 1)
		{
			m_subNodes = new AbstractSyntaxTreeNode[0];
		}
		else
		{
			AbstractSyntaxTreeNode[] array = new AbstractSyntaxTreeNode[m_subNodes.Length - 1];
			int i;
			for (i = 0; i < index; i++)
			{
				array[i] = m_subNodes[i];
			}
			for (i++; i < m_subNodes.Length; i++)
			{
				array[i - 1] = m_subNodes[i];
				array[i - 1].ChildIndex = i - 1;
			}
			m_subNodes = array;
		}
		MarkChanged((AstChangeFlags)(4 | ((abstractSyntaxTreeNode.m_variableNames != null) ? 1 : 0)));
	}

	internal void RemoveFromParent()
	{
		if (Parent != null)
		{
			Parent.RemoveChild(ChildIndex);
		}
	}

	internal AbstractSyntaxTreeNode Clone(IAbstractSyntaxTreeIndexer indexer)
	{
		return new AbstractSyntaxTreeNode(this, indexer, copySubNodes: true);
	}

	internal bool HasOperation(string operationName)
	{
		return GetNodeWithOperation(operationName) != null;
	}

	internal AbstractSyntaxTreeNode GetNodeWithOperation(string operationName)
	{
		if (Operation == AstOperation.Function)
		{
			string text = (string)Value;
			if (text.Equals(operationName, StringComparison.OrdinalIgnoreCase))
			{
				return this;
			}
		}
		if (m_subNodes == null)
		{
			return null;
		}
		AbstractSyntaxTreeNode[] subNodes = m_subNodes;
		foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in subNodes)
		{
			AbstractSyntaxTreeNode nodeWithOperation = abstractSyntaxTreeNode.GetNodeWithOperation(operationName);
			if (nodeWithOperation != null)
			{
				return nodeWithOperation;
			}
		}
		return null;
	}

	internal void SetIteratorFlags(AstIteratorFlags newFlag)
	{
		m_iteratorFlags |= newFlag;
	}

	internal void ClearIteratorFlags(AstIteratorFlags newFlag)
	{
		m_iteratorFlags &= ~newFlag;
	}

	internal bool IsSetIteratorFlag(AstIteratorFlags flag)
	{
		return (flag & IteratorFlags) != 0;
	}

	private static CalcAstEvaluateType GetResultType(object result, string expression)
	{
		if (result == null)
		{
			return CalcAstEvaluateType.Null;
		}
		Type type = result.GetType();
		if (typeof(double) == type)
		{
			return CalcAstEvaluateType.Double;
		}
		if (typeof(string) == type)
		{
			return CalcAstEvaluateType.String;
		}
		if (typeof(bool) == type)
		{
			return CalcAstEvaluateType.Boolean;
		}
		if (typeof(int) == type)
		{
			return CalcAstEvaluateType.Integer;
		}
		if (typeof(DateTime) == type)
		{
			return CalcAstEvaluateType.DateTime;
		}
		if (typeof(AbstractSyntaxTreeInternalError) == type)
		{
			return CalcAstEvaluateType.CalcAstError;
		}
		ULS.SendTraceTag(129059u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.EvaluateExpression: Unknown type ({0}), coercing evaluated expression: {1} to double. There is no error and no result.", type, (expression == null) ? "cached" : expression);
		return CalcAstEvaluateType.Double;
	}

	private static AstValueTypeInformation GetAstTypeForSystemType(Type systemType)
	{
		AstValueTypeInformation astValueTypeInformation = AstValueTypeInformation.Undefined;
		if (systemType == null)
		{
			return AstValueTypeInformation.Error;
		}
		if (systemType == typeof(double))
		{
			return AstValueTypeInformation.Number;
		}
		if (systemType == typeof(int))
		{
			return AstValueTypeInformation.Number;
		}
		if (systemType == typeof(string))
		{
			return AstValueTypeInformation.String;
		}
		if (systemType == typeof(bool))
		{
			return AstValueTypeInformation.Boolean;
		}
		if (systemType == typeof(Exception) || systemType == typeof(AbstractSyntaxTreeInternalError))
		{
			return AstValueTypeInformation.Error;
		}
		if (systemType == typeof(DateTime))
		{
			return AstValueTypeInformation.Date;
		}
		if (systemType == typeof(object))
		{
			return AstValueTypeInformation.Undefined;
		}
		throw new ArgumentException("Unsupported object type", "systemType");
	}

	private static void MergeVariableNames(Hashtable hashtable, Hashtable addTable)
	{
		foreach (DictionaryEntry item in addTable)
		{
			if (hashtable.ContainsKey(item.Key))
			{
				AbstractSyntaxTreeNode[] array = (AbstractSyntaxTreeNode[])hashtable[item.Key];
				AbstractSyntaxTreeNode[] array2 = (AbstractSyntaxTreeNode[])item.Value;
				AbstractSyntaxTreeNode[] array3 = new AbstractSyntaxTreeNode[array.Length + array2.Length];
				array.CopyTo(array3, 0);
				array2.CopyTo(array3, array.Length);
				hashtable[item.Key] = array3;
			}
			else
			{
				hashtable.Add(item.Key, item.Value);
			}
		}
	}

	private static bool EvaluateExpression(AbstractSyntaxTreeCallback callBack, int lcidDataLocale, int lcidCollationLocale, string expression, out CalcAstEvaluateType type, out object result)
	{
		AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
		try
		{
			ULS.SendTraceTag(129090u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpression: Evaluating expression: {0}.", expression);
			if (!EvaluateExpression(expression, lcidDataLocale, lcidCollationLocale, callBack))
			{
				abstractSyntaxTreeInternalError = ((callBack.FailReason == CalcAstErrorCodes.Ok) ? new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2) : new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition));
				ULS.SendTraceTag(129092u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Error (error code {0}, at position {1}) during expression ({2}) evaluation.", abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expression);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(129093u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during expression ({0}) evaluation, exception: {1}.", expression, ex);
			if (callBack.FailReason != CalcAstErrorCodes.Ok)
			{
				abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition);
				ULS.SendTraceTag(129094u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during expression ({0}) evaluation, reporting error instead (reason {1}, at position {2}) .", expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
			}
			if (abstractSyntaxTreeInternalError == null)
			{
				throw;
			}
		}
		if (callBack.ExceptionDuringMarshaling != null)
		{
			ULS.SendTraceTag(129095u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.EvaluateExpression: Marshaling exception during expression ({0}) evaluation, exception: {1}.", expression, callBack.ExceptionDuringMarshaling);
			if (callBack.ExceptionDuringMarshaling is AccessServerMessageIdException)
			{
				throw callBack.ExceptionDuringMarshaling;
			}
			ULS.SendTraceTag(129096u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during marshaling: {0}.", callBack.ExceptionDuringMarshaling);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.OtherException, callBack.ExceptionDuringMarshaling);
		}
		if (callBack.PropertyValueException != null && callBack.RethrowPropertyFunctionValueException)
		{
			ULS.SendTraceTag(129097u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during property evaluation: {0}.", callBack.PropertyValueException);
			throw callBack.PropertyValueException;
		}
		if (callBack.EvaluationException != null && callBack.RethrowPropertyFunctionValueException)
		{
			ULS.SendTraceTag(129098u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during function evaluation: {0}.", callBack.EvaluationException);
			throw callBack.EvaluationException;
		}
		if (abstractSyntaxTreeInternalError != null)
		{
			if (abstractSyntaxTreeInternalError.ErrorCode == CalcAstErrorCodes.EvaluateNull)
			{
				type = CalcAstEvaluateType.Null;
				result = null;
				return true;
			}
			type = CalcAstEvaluateType.CalcAstError;
			result = abstractSyntaxTreeInternalError;
			ULS.SendTraceTag(129099u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.EvaluateExpression: Failed to evaluate expression: {0} with error (error code {1}, at position {2}).", expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position);
			return abstractSyntaxTreeInternalError.IsEvaluationResult();
		}
		result = callBack.EvaluationResult;
		if (result == null)
		{
			ULS.SendTraceTag(129100u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.EvaluateExpression: Failed to evaluate expression: {0}. There is no error and no result.", expression);
			type = CalcAstEvaluateType.CalcAstError;
			result = ErrorType.Unexpected;
			return false;
		}
		type = GetResultType(result, expression);
		ULS.SendTraceTag(129102u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpression: Succeeded evaluating expression: {0}.", expression);
		return true;
	}

	private void UpdateTreeTypeInformation(bool forceUpdateParent)
	{
		if (ValueTypeInformation == AstValueTypeInformation.Undefined)
		{
			return;
		}
		AstValueTypeInformation valueTypeInformation = ValueTypeInformation;
		switch (Operation)
		{
		case AstOperation.UnaryMinus:
			ValueTypeInformation = AstValueTypeInformation.Number;
			break;
		case AstOperation.Add:
		case AstOperation.Sub:
		case AstOperation.Mul:
			ValueTypeInformation = AstValueTypeInformation.Number;
			if (Children.Length <= 1)
			{
				break;
			}
			if (Children[0].ValueTypeInformation == AstValueTypeInformation.Error || Children[1].ValueTypeInformation == AstValueTypeInformation.Error)
			{
				ValueTypeInformation = AstValueTypeInformation.Error;
			}
			else if ((Children[0].ValueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined && (Children[1].ValueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined)
			{
				ValueTypeInformation = AstValueTypeInformation.Date;
			}
			else if ((Children[0].ValueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined && (Children[1].ValueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined)
			{
				ValueTypeInformation = AstValueTypeInformation.Date;
			}
			if ((Children[0].ValueTypeInformation | (AstValueTypeInformation)17) != (AstValueTypeInformation)17 || (Children[1].ValueTypeInformation | (AstValueTypeInformation)17) != (AstValueTypeInformation)17)
			{
				ValueTypeInformation |= AstValueTypeInformation.Error;
				if (ValueTypeInformation != AstValueTypeInformation.Error)
				{
					ValueTypeInformation |= AstValueTypeInformation.MultipleTypes;
				}
			}
			break;
		case AstOperation.Div:
			ValueTypeInformation = AstValueTypeInformation.Number;
			if (Children.Length > 1)
			{
				if (Children[0].ValueTypeInformation == AstValueTypeInformation.Error || Children[1].ValueTypeInformation == AstValueTypeInformation.Error)
				{
					ValueTypeInformation = AstValueTypeInformation.Error;
				}
				else if ((Children[0].ValueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined && (Children[1].ValueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined)
				{
					ValueTypeInformation = AstValueTypeInformation.Date;
				}
			}
			break;
		case AstOperation.Power:
			ValueTypeInformation = AstValueTypeInformation.Number;
			if (Children.Length > 1 && (Children[0].ValueTypeInformation == AstValueTypeInformation.Error || Children[1].ValueTypeInformation == AstValueTypeInformation.Error))
			{
				ValueTypeInformation = AstValueTypeInformation.Error;
			}
			break;
		case AstOperation.LT:
		case AstOperation.LE:
		case AstOperation.EQ:
		case AstOperation.GE:
		case AstOperation.GT:
		case AstOperation.NE:
			ValueTypeInformation = AstValueTypeInformation.Boolean;
			if (Children.Length > 1 && (Children[0].ValueTypeInformation == AstValueTypeInformation.Error || Children[1].ValueTypeInformation == AstValueTypeInformation.Error))
			{
				ValueTypeInformation = AstValueTypeInformation.Error;
			}
			break;
		case AstOperation.Concat:
			ValueTypeInformation = AstValueTypeInformation.String;
			break;
		case AstOperation.Percent:
			ValueTypeInformation = AstValueTypeInformation.Number;
			break;
		case AstOperation.Function:
			UpdateFunctionTypeInformation();
			break;
		case AstOperation.Error:
			ValueTypeInformation = AstValueTypeInformation.Error;
			break;
		}
		if (Parent != null && (forceUpdateParent || valueTypeInformation != ValueTypeInformation))
		{
			Parent.UpdateTreeTypeInformation(forceUpdateParent: false);
		}
	}

	private bool IsCamlComparison()
	{
		if (Children.Length != 2)
		{
			return false;
		}
		AstValueTypeInformation valueTypeInformation = Children[0].ValueTypeInformation;
		AstValueTypeInformation valueTypeInformation2 = Children[1].ValueTypeInformation;
		switch (valueTypeInformation)
		{
		case AstValueTypeInformation.String:
		case AstValueTypeInformation.Boolean:
			if (valueTypeInformation == valueTypeInformation2)
			{
				return true;
			}
			return false;
		case AstValueTypeInformation.Number:
		case AstValueTypeInformation.Date:
			if (valueTypeInformation2 == AstValueTypeInformation.Number || valueTypeInformation2 == AstValueTypeInformation.Date)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	private bool IsCamlLeafNode()
	{
		if (Operation != AstOperation.Value)
		{
			return IsCamlVariableOrPropertyNode();
		}
		return true;
	}

	private bool IsCamlVariableOrPropertyNode()
	{
		if (Operation != AstOperation.Variable)
		{
			return Operation == AstOperation.Property;
		}
		return true;
	}

	private bool IsCamlComparisonOperatorNode()
	{
		if (Operation != AstOperation.EQ && Operation != AstOperation.LT && Operation != AstOperation.GT && Operation != AstOperation.GE && Operation != AstOperation.LE)
		{
			return Operation == AstOperation.NE;
		}
		return true;
	}

	private bool IsCamlNotChildNode()
	{
		if (IsCamlVariableOrPropertyNode() && ValueTypeInformation == AstValueTypeInformation.Boolean)
		{
			return true;
		}
		if (GetCamlFunction() == AstCamlFunction.IsNull)
		{
			return true;
		}
		return IsCamlComparisonOperatorNode();
	}

	private void UpdateFunctionTypeInformation()
	{
		string text = Value as string;
		if (!string.IsNullOrEmpty(text) && text.Equals("IF", StringComparison.OrdinalIgnoreCase) && Children.Length > 2)
		{
			ValueTypeInformation = Children[1].ValueTypeInformation | Children[2].ValueTypeInformation;
			if (Children[1].ValueTypeInformation != Children[2].ValueTypeInformation)
			{
				ValueTypeInformation |= AstValueTypeInformation.MultipleTypes;
			}
		}
	}

	private void MarkChanged(AstChangeFlags changeFlags)
	{
		if (Parent != null)
		{
			Parent.MarkChanged(changeFlags);
		}
		if ((changeFlags & AstChangeFlags.VariableNamesDirty) != AstChangeFlags.None)
		{
			m_variableNames = null;
		}
		if ((changeFlags & AstChangeFlags.AddChild) != AstChangeFlags.None)
		{
			m_variableNames = null;
			IteratorFlags = AstIteratorFlags.None;
		}
		if ((changeFlags & AstChangeFlags.RemoveChild) != AstChangeFlags.None)
		{
			m_variableNames = null;
			IteratorFlags = AstIteratorFlags.None;
		}
	}

	private void SetId(IAbstractSyntaxTreeIndexer indexer)
	{
		if (indexer != null)
		{
			m_id = indexer.Next();
		}
	}

	private void Reindex(IAbstractSyntaxTreeIndexer indexer)
	{
		if (indexer == null)
		{
			return;
		}
		SetId(indexer);
		if (m_subNodes != null)
		{
			AbstractSyntaxTreeNode[] subNodes = m_subNodes;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in subNodes)
			{
				abstractSyntaxTreeNode.Reindex(indexer);
			}
		}
	}

	private Hashtable ComputeVariableNames(bool originalNames)
	{
		Hashtable hashtable = new Hashtable();
		switch (Operation)
		{
		case AstOperation.Variable:
		case AstOperation.Property:
			hashtable.Add(value: new AbstractSyntaxTreeNode[1] { this }, key: originalNames ? m_originalName : Value);
			break;
		case AstOperation.Function:
			if (m_subNodes != null)
			{
				AbstractSyntaxTreeNode[] subNodes2 = m_subNodes;
				foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode2 in subNodes2)
				{
					MergeVariableNames(hashtable, originalNames ? abstractSyntaxTreeNode2.OriginalNames : abstractSyntaxTreeNode2.VariableNames);
				}
			}
			break;
		default:
			if (m_subNodes != null)
			{
				AbstractSyntaxTreeNode[] subNodes = m_subNodes;
				foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in subNodes)
				{
					MergeVariableNames(hashtable, originalNames ? abstractSyntaxTreeNode.OriginalNames : abstractSyntaxTreeNode.VariableNames);
				}
			}
			break;
		}
		return hashtable;
	}

	private void SetFunctionName(string name)
	{
		m_value = name;
	}

	private void SetName(string name)
	{
		string text = null;
		StringBuilder stringBuilder = new StringBuilder(name.Length);
		bool isProperty = false;
		bool hasBrackets = false;
		ProcessName(name, stringBuilder, null, stripBrackets: true, out isProperty, out hasBrackets);
		text = ((!hasBrackets) ? name : stringBuilder.ToString());
		m_operation = (isProperty ? AstOperation.Property : AstOperation.Variable);
		m_value = text;
		m_originalName = name;
	}
}
