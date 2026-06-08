using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Server.Calculation.Interface;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Calculation;

internal class AbstractSyntaxTreeCallback : IASDataCallbackCalc, IDisposable
{
	private enum NumberFormat
	{
		Number,
		Percent,
		Currency
	}

	public const int NoParsingError = -1;

	public const int UnknownParsingIndex = -2;

	private const int HardcodedFunctionCount = 7;

	private static readonly string[] DateFormatMap = new string[5] { "GENERAL DATE", "LONG DATE", "SHORT DATE", "LONG TIME", "SHORT TIME" };

	private static readonly short[] CurrencyNegativePatternMap = new short[16]
	{
		0, 0, 0, 0, 4, 4, 4, 4, 15, 14,
		15, 14, 14, 15, 14, 15
	};

	private SPUser m_currentUser;

	private bool m_currentUserInited;

	private IAbstractSyntaxTreeCalculationContext m_context;

	private AbstractSyntaxTreeExternalFunction[] m_functions;

	private IAbstractSyntaxTreeIndexer m_indexer;

	private AbstractSyntaxTreeNode m_astMarshaled;

	private string m_localizedExpression;

	private Exception m_exceptionMarshaled;

	private int m_error;

	private ASTError m_calculationError;

	private int m_indexFailedPosition = -1;

	private CalcAstErrorCodes m_failReason;

	private Exception m_evaluationException;

	private Exception m_propertyValueException;

	private bool m_rethrowPropertyFunctionValueException;

	private object m_evaluationResult;

	private object[] m_evaluationResults;

	private Hashtable m_functionArguments;

	private IntPtr m_nativeFunctionsLists;

	private bool m_disposed;

	private int m_lcidDataLocale;

	internal SPUser CurrentUser
	{
		get
		{
			if (!m_currentUserInited && m_currentUser == null)
			{
				m_currentUserInited = true;
				if (m_context.CurrentUser != null)
				{
					m_currentUser = m_context.CurrentUser;
				}
				else
				{
					m_currentUser = SPContext.Current.Web.CurrentUser;
				}
				if (m_currentUser == null)
				{
					ULS.SendTraceTag(128967u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.CurrentUser m_currentUser is null - ok if anonymous access is used.");
				}
				else
				{
					ULS.SendTraceTag(128968u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.CurrentUser ID {0}.", ((SPMember)m_currentUser).ID);
				}
			}
			return m_currentUser;
		}
	}

	internal AbstractSyntaxTreeExternalFunction[] Functions => m_functions;

	internal IAbstractSyntaxTreeCalculationContext Context => m_context;

	internal IAbstractSyntaxTreeIndexer Indexer => m_indexer;

	internal AbstractSyntaxTreeNode RootNode => m_astMarshaled;

	internal string LocalizedExpression => m_localizedExpression;

	internal Exception ExceptionDuringMarshaling => m_exceptionMarshaled;

	internal int Error => m_error;

	internal ASTError CalculationEngineError => m_calculationError;

	internal int FailedPosition => m_indexFailedPosition;

	internal CalcAstErrorCodes FailReason => m_failReason;

	internal object EvaluationResult => m_evaluationResult;

	internal object[] EvaluationResults => m_evaluationResults;

	internal Hashtable FunctionArguments => m_functionArguments;

	internal Exception EvaluationException => m_evaluationException;

	internal Exception PropertyValueException => m_propertyValueException;

	internal bool RethrowPropertyFunctionValueException => m_rethrowPropertyFunctionValueException;

	internal AbstractSyntaxTreeCallback(SPWeb web, IAbstractSyntaxTreeIndexer indexer, IAbstractSyntaxTreeCalculationContext context, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale)
		: this(indexer, context, functions, lcidDataLocale)
	{
		m_currentUser = web.CurrentUser;
		m_currentUserInited = true;
	}

	internal AbstractSyntaxTreeCallback(IAbstractSyntaxTreeIndexer indexer, IAbstractSyntaxTreeCalculationContext context, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		m_indexer = indexer;
		m_context = context;
		m_lcidDataLocale = lcidDataLocale;
		if (m_context != null)
		{
			m_rethrowPropertyFunctionValueException = m_context.RethrowPropertyFunctionValueException;
		}
		if (functions != null)
		{
			AbstractSyntaxTreeExternalFunction[] array = HardcodedFunctions();
			AbstractSyntaxTreeExternalFunction[] array2 = new AbstractSyntaxTreeExternalFunction[functions.Length + array.Length];
			array.CopyTo(array2, 0);
			functions.CopyTo(array2, array.Length);
			m_functions = array2;
		}
		else
		{
			m_functions = HardcodedFunctions();
		}
		m_nativeFunctionsLists = IntPtr.Zero;
		m_calculationError = (ASTError)0;
	}

	~AbstractSyntaxTreeCallback()
	{
		Dispose(disposing: false);
	}

	public unsafe static IntPtr CreateNativeStructureForFunctions(AbstractSyntaxTreeExternalFunction[] functions)
	{
		IntPtr intPtr = Marshal.AllocCoTaskMem(functions.Length * Marshal.SizeOf(typeof(AstFunctionList)));
		byte* ptr = (byte*)(void*)intPtr;
		int i = 0;
		try
		{
			for (; i < functions.Length; i++)
			{
				AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction = functions[i];
				ULS.SendTraceTag(128969u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions for {0} (index {1}), arguments {2}, optional: {3}.", abstractSyntaxTreeExternalFunction.Name, i, abstractSyntaxTreeExternalFunction.RequiredArgumentCount, abstractSyntaxTreeExternalFunction.OptionalArgumentCount);
				IntPtr intPtr2 = (IntPtr)ptr;
				AstFunctionList* ptr2 = (AstFunctionList*)(void*)intPtr2;
				if (abstractSyntaxTreeExternalFunction != null && abstractSyntaxTreeExternalFunction.Name != null)
				{
					((AstFunctionList)ptr2).wzName = Marshal.StringToHGlobalUni(abstractSyntaxTreeExternalFunction.Name);
					((AstFunctionList)ptr2).cArguments = abstractSyntaxTreeExternalFunction.RequiredArgumentCount;
					((AstFunctionList)ptr2).cOptionalArguments = abstractSyntaxTreeExternalFunction.OptionalArgumentCount;
					((AstFunctionList)ptr2).nReturnType = (int)abstractSyntaxTreeExternalFunction.ReturnTypeInformation;
					((AstFunctionList)ptr2).nPadding = 0;
					ptr += Marshal.SizeOf(typeof(AstFunctionList));
					continue;
				}
				ULS.SendTraceTag(128970u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions there is not function defined at position {0}.", i);
				throw new ArgumentNullException("functions[index]");
			}
			return intPtr;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(128971u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions exception during AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions: {0}.", ex.Message);
			Marshal.FreeCoTaskMem(intPtr);
			throw;
		}
	}

	public void SetLocalizedExpression(string localizedExpression)
	{
		m_localizedExpression = localizedExpression;
	}

	public void SetAbstractSyntaxTreeNodes(IntPtr ptrRootNode)
	{
		try
		{
			AbstractSyntaxTreeNode astMarshaled = MarshalNode(ptrRootNode);
			m_astMarshaled = astMarshaled;
		}
		catch (Exception exceptionMarshaled)
		{
			m_exceptionMarshaled = exceptionMarshaled;
		}
	}

	public unsafe void SetAbstractSyntaxTreeNodesFromArray(int length, IntPtr ptrData, int rootNodeIndex)
	{
		try
		{
			int num = Marshal.SizeOf(typeof(void*)) * rootNodeIndex;
			byte* ptr = (byte*)(void*)ptrData;
			IntPtr nativeNodePtr = Marshal.ReadIntPtr((IntPtr)(ptr + num));
			AbstractSyntaxTreeNode astMarshaled = MarshalNode(nativeNodePtr);
			m_astMarshaled = astMarshaled;
		}
		catch (Exception exceptionMarshaled)
		{
			m_exceptionMarshaled = exceptionMarshaled;
		}
	}

	public void SetEvaluationResult(ref object variant)
	{
		m_evaluationResult = variant;
	}

	public void SetEvaluationResults(int resultsCount, IntPtr nativeVariants)
	{
		if (resultsCount != 0)
		{
			object[] array = new object[resultsCount];
			array = Marshal.GetObjectsForNativeVariants(nativeVariants, resultsCount);
			m_evaluationResults = array;
		}
	}

	public unsafe void SetEvaluationErrors(int errorCount, IntPtr nativeInts)
	{
		if (errorCount == 0)
		{
			return;
		}
		int num = Marshal.SizeOf(typeof(int));
		IntPtr intPtr = nativeInts;
		for (int i = 0; i < errorCount; i++)
		{
			int num2 = Marshal.ReadInt32(intPtr);
			if (num2 != 0)
			{
				CalcAstErrorCodes calcAstErrorCodes = (CalcAstErrorCodes)num2;
				if (calcAstErrorCodes == CalcAstErrorCodes.EvaluateNull)
				{
					m_evaluationResults[i] = null;
				}
				else
				{
					AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(calcAstErrorCodes, -1);
					m_evaluationResults[i] = abstractSyntaxTreeInternalError;
				}
			}
			byte* ptr = (byte*)(void*)intPtr;
			intPtr = (IntPtr)(ptr + num);
		}
	}

	public void SetNativeError(int errorResult, int failPositionIndex, int failReasonNumber)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		bool flag = false;
		m_error = errorResult;
		switch (errorResult)
		{
		case -520077311:
		case -520077296:
		case -520077280:
		case -520077264:
		case -520077248:
			flag = true;
			m_calculationError = (ASTError)errorResult;
			break;
		default:
			m_calculationError = (ASTError)(-2147467259);
			break;
		}
		m_indexFailedPosition = failPositionIndex;
		m_failReason = (CalcAstErrorCodes)failReasonNumber;
		if (m_failReason != CalcAstErrorCodes.Unknown || !flag)
		{
			return;
		}
		ASTError calculationError = m_calculationError;
		if ((int)calculationError <= -520077296)
		{
			if ((int)calculationError == -520077311)
			{
				m_failReason = CalcAstErrorCodes.ParseFailedUnknownError;
				return;
			}
			if ((int)calculationError == -520077296)
			{
				m_failReason = CalcAstErrorCodes.TreeCreateError;
				return;
			}
		}
		else
		{
			if ((int)calculationError == -520077280)
			{
				m_failReason = CalcAstErrorCodes.EvaluateError;
				return;
			}
			if ((int)calculationError == -520077264)
			{
				m_failReason = CalcAstErrorCodes.EvaluatePropertyError;
				return;
			}
			if ((int)calculationError == -520077248)
			{
				m_failReason = CalcAstErrorCodes.EvaluateFunctionError;
				return;
			}
		}
		m_failReason = CalcAstErrorCodes.Other;
	}

	public void GetUserFunctions(out int functionsCount, out IntPtr functionsList)
	{
		if (Functions == null)
		{
			functionsCount = 0;
			functionsList = IntPtr.Zero;
			return;
		}
		if (m_nativeFunctionsLists == IntPtr.Zero)
		{
			m_nativeFunctionsLists = CreateNativeStructureForFunctions(Functions);
		}
		functionsList = m_nativeFunctionsLists;
		functionsCount = Functions.Length;
	}

	public void ReleaseNativeMemory()
	{
		ReleaseNativeFunctionsList();
	}

	public void GetNameValue(string variableName, out object value, out object errorValue)
	{
		try
		{
			if (m_context == null)
			{
				ULS.SendTraceTag(128972u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.GetNameValue The operation failed. Context for property value ({0}) not specified.", variableName);
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.GetPropertyValueContextNotSpecified, variableName);
			}
			ULS.SendTraceTag(128973u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeCallback.GetNameValue for {0}.", variableName);
			if (!m_context.RequestIndividualProperties)
			{
				string text = RemoveSquareBrackets(variableName);
				ULS.SendTraceTag(128974u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeCallback.GetNameValue calling context to get value for property {0}.", text);
				object propertyValue = m_context.GetPropertyValue(text);
				value = propertyValue;
			}
			else
			{
				ArrayList arrayList = new ArrayList(5);
				AbstractSyntaxTreeNode.ProcessName(variableName, null, arrayList, stripBrackets: true, out var _, out var _);
				int i = 0;
				IAbstractSyntaxTreeCalculationContext abstractSyntaxTreeCalculationContext = m_context;
				object obj = null;
				for (; i < arrayList.Count; i += 2)
				{
					if (abstractSyntaxTreeCalculationContext == null)
					{
						ULS.SendTraceTag(128975u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.GetNameValue The operation failed. Context for property value ({0}) not specified.", variableName);
						throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.GetPropertyValueContextNotSpecified, variableName);
					}
					char c = '.';
					if (i > 0)
					{
						c = (char)arrayList[i - 1];
					}
					bool collection = c == '!';
					string propertyName = (string)arrayList[i];
					obj = GetPropertyFromContext(propertyName, collection, abstractSyntaxTreeCalculationContext, out var newContext);
					abstractSyntaxTreeCalculationContext = newContext;
				}
				value = obj;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(128976u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeCallback.GetNameValue exception: {0}.", ex.Message);
			m_propertyValueException = ex;
			m_failReason = CalcAstErrorCodes.EvaluatePropertyError;
			throw;
		}
		if (value == null)
		{
			value = DBNull.Value;
			errorValue = null;
		}
		else if (value is AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError)
		{
			errorValue = abstractSyntaxTreeInternalError.ErrorCode;
			value = null;
		}
		else
		{
			errorValue = null;
		}
		ULS.SendTraceTag(128977u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeCallback.GetNameValue: Property ({0}) has value ({1}) of type ({2}) or error ({3}).", variableName, (value == null) ? "null" : value, (value == null) ? "null" : value, (errorValue == null) ? "no error" : errorValue);
	}

	public void GetFunctionValue(string functionName, int argumentsCount, IntPtr nativeArguments, out object result, out object errorResult)
	{
		try
		{
			ULS.SendTraceTag(128978u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetFunctionValue for {0} with {1} arguments.", functionName, argumentsCount);
			CalcAstErrorCodes errorCode;
			AbstractSyntaxTreeExternalFunction customFunction = GetCustomFunction(functionName, argumentsCount, out errorCode);
			if (customFunction == null)
			{
				ULS.SendTraceTag(128979u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.GetFunctionValue The operation failed. Missing function for {0} with {1} arguments.", functionName, argumentsCount);
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.CustomFunctionNotFound, functionName);
			}
			object[] arguments = GetArguments(argumentsCount, nativeArguments);
			customFunction.GetValue(arguments, out var type, out var result2);
			if (type == CalcAstEvaluateType.CalcAstError)
			{
				errorResult = result2;
				result = null;
			}
			else
			{
				errorResult = null;
				result = result2;
				if (result == null)
				{
					result = DBNull.Value;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(128980u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeCallback.GetFunctionValue exception: {0}.", ex.Message);
			m_evaluationException = ex;
			m_failReason = CalcAstErrorCodes.EvaluateFunctionError;
			throw;
		}
		ULS.SendTraceTag(128981u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetFunctionValue: Function ({0}) has value ({1}) of type ({2}).", functionName, (result == null) ? "null" : result.ToString(), (result == null) ? "null" : result.GetType().ToString());
	}

	public void SetFunctionArguments(string functionName, int argumentsCount, string[] strFunctionArguments)
	{
		if (m_functionArguments == null)
		{
			m_functionArguments = new Hashtable();
		}
		m_functionArguments.Add(functionName, strFunctionArguments);
	}

	public void SetFunctionArguments(string functionName, int argumentsCount, ref string strFunctionArguments)
	{
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal static string RemoveSquareBrackets(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
		StringBuilder stringBuilder = new StringBuilder(input.Length);
		int num = 0;
		do
		{
			int num2 = input.IndexOf('[', num);
			if (num2 < 0)
			{
				stringBuilder.Append(input.Substring(num));
				break;
			}
			stringBuilder.Append(input.Substring(num, num2 - num));
			num = num2;
			num2 = input.IndexOf(']', num);
			if (num2 < 0)
			{
				stringBuilder.Append(input.Substring(num));
				break;
			}
			stringBuilder.Append(input.Substring(num + 1, num2 - num - 1));
			num = num2 + 1;
		}
		while (num < input.Length);
		return stringBuilder.ToString();
	}

	internal static string CurrentWebUser(int option)
	{
		return CurrentWebUserInternal(option, SPContext.Current.Web.CurrentUser);
	}

	internal static string CurrentWebUserGroups(int option)
	{
		return CurrentWebUserGroupsInternal(option, SPContext.Current.Web.CurrentUser);
	}

	internal static bool IsCurrentWebUserInGroup(int groupId)
	{
		return IsCurrentWebUserInGroupInternal(groupId, SPContext.Current.Web.CurrentUser);
	}

	internal static bool IsCurrentWebUserInGroup(string groupName)
	{
		return IsCurrentWebUserInGroupInternal(groupName, SPContext.Current.Web.CurrentUser);
	}

	internal void ClearedCachedValues()
	{
		m_evaluationResult = null;
		m_evaluationResults = null;
		m_astMarshaled = null;
		m_localizedExpression = null;
		m_exceptionMarshaled = null;
		m_error = 0;
		m_indexFailedPosition = -1;
		m_failReason = CalcAstErrorCodes.Ok;
	}

	internal void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			ReleaseNativeFunctionsList();
			m_disposed = true;
		}
	}

	private static object GetPropertyFromContext(string propertyName, bool collection, IAbstractSyntaxTreeCalculationContext currentContext, out IAbstractSyntaxTreeCalculationContext newContext)
	{
		string text = RemoveSquareBrackets(propertyName);
		object obj;
		if (collection)
		{
			ULS.SendTraceTag(128983u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetPropertyFromContext calling context to get collection item for property {0}.", text);
			obj = currentContext.GetCollectionItem(text);
		}
		else
		{
			ULS.SendTraceTag(128984u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetPropertyFromContext calling context to get value for property {0}.", text);
			obj = currentContext.GetPropertyValue(text);
		}
		newContext = obj as IAbstractSyntaxTreeCalculationContext;
		return obj;
	}

	private static object[] GetArguments(int argumentsCount, IntPtr nativeArguments)
	{
		if (argumentsCount == 0)
		{
			return null;
		}
		object[] array = new object[argumentsCount];
		int i = 0;
		object[] objectsForNativeVariants = Marshal.GetObjectsForNativeVariants(nativeArguments, argumentsCount);
		for (; i < argumentsCount; i++)
		{
			array[i] = objectsForNativeVariants[argumentsCount - i - 1];
		}
		return array;
	}

	private static string CurrentWebUserInternal(int option, SPUser user)
	{
		string result = string.Empty;
		switch (option)
		{
		case 0:
			result = ((SPMember)user).ID.ToString(CultureInfo.InvariantCulture);
			break;
		case 1:
			result = ((SPPrincipal)user).Name;
			break;
		case 2:
			result = ((SPPrincipal)user).LoginName;
			break;
		case 3:
			result = user.Email;
			break;
		}
		return result;
	}

	private static string CurrentWebUserGroupsInternal(int option, SPUser user)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SPGroupCollection groups = user.Groups;
		StringBuilder stringBuilder = new StringBuilder(64);
		bool flag = true;
		string value = string.Empty;
		foreach (SPGroup item in (SPBaseCollection)groups)
		{
			SPGroup val = item;
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append("; ");
			}
			switch (option)
			{
			case 0:
				value = ((SPMember)val).ID.ToString(CultureInfo.InvariantCulture);
				break;
			case 1:
				value = ((SPPrincipal)val).Name;
				break;
			}
			stringBuilder.Append(value);
		}
		if (flag)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	private static bool IsCurrentWebUserInGroupInternal(int groupId, SPUser user)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPGroupCollection groups = user.Groups;
		foreach (SPGroup item in (SPBaseCollection)groups)
		{
			SPGroup val = item;
			if (groupId == ((SPMember)val).ID)
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsCurrentWebUserInGroupInternal(string groupName, SPUser user)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPGroupCollection groups = user.Groups;
		foreach (SPGroup item in (SPBaseCollection)groups)
		{
			SPGroup val = item;
			if (string.Equals(groupName, ((SPPrincipal)val).Name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static int IntFromNumberValue(object value)
	{
		if (value.GetType() == typeof(int))
		{
			return (int)value;
		}
		return Convert.ToInt32(Math.Truncate((double)value));
	}

	private static void ConvertDateTimeFunctionToValue(AbstractSyntaxTreeNode newManagedNode)
	{
		bool flag = true;
		AbstractSyntaxTreeNode[] children = newManagedNode.Children;
		foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in children)
		{
			if (abstractSyntaxTreeNode.Operation != AbstractSyntaxTreeNode.AstOperation.Value)
			{
				flag = false;
				break;
			}
			if (abstractSyntaxTreeNode.Value.GetType() == typeof(string))
			{
				flag = false;
				break;
			}
			if (abstractSyntaxTreeNode.Value.GetType() == typeof(DateTime))
			{
				flag = false;
				break;
			}
			if (abstractSyntaxTreeNode.Value.GetType() == typeof(bool))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			try
			{
				int year = IntFromNumberValue(newManagedNode.Children[0].Value);
				int month = IntFromNumberValue(newManagedNode.Children[1].Value);
				int day = IntFromNumberValue(newManagedNode.Children[2].Value);
				int hour = IntFromNumberValue(newManagedNode.Children[3].Value);
				int minute = IntFromNumberValue(newManagedNode.Children[4].Value);
				int second = IntFromNumberValue(newManagedNode.Children[5].Value);
				DateTime dateTime = new DateTime(year, month, day, hour, minute, second);
				newManagedNode.ReplaceWithValue(dateTime);
			}
			catch (ArgumentOutOfRangeException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (InvalidCastException)
			{
			}
		}
	}

	private AbstractSyntaxTreeNode MarshalNode(IntPtr nativeNodePtr)
	{
		return MarshalNode(nativeNodePtr, 0);
	}

	private void VerifyCustomFunction(AbstractSyntaxTreeNode customFunctionNode)
	{
		string text = (string)customFunctionNode.Value;
		int num = ((customFunctionNode.Children != null) ? customFunctionNode.Children.Length : 0);
		CalcAstErrorCodes errorCode;
		AbstractSyntaxTreeExternalFunction customFunction = GetCustomFunction(text, num, out errorCode);
		if (customFunction == null)
		{
			m_indexFailedPosition = -2;
			m_failReason = errorCode;
			ULS.SendTraceTag(128986u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.VerifyCustomFunction Did not found custom function {0}, with {1} arguments.", text, num);
			throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.CustomFunctionNotFound, text);
		}
	}

	private AbstractSyntaxTreeExternalFunction GetCustomFunction(string functionName, int argumentsCount, out CalcAstErrorCodes errorCode)
	{
		AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction = null;
		errorCode = CalcAstErrorCodes.Ok;
		if (Functions != null)
		{
			AbstractSyntaxTreeExternalFunction[] functions = Functions;
			foreach (AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction2 in functions)
			{
				if (functionName.Equals(abstractSyntaxTreeExternalFunction2.Name, StringComparison.OrdinalIgnoreCase))
				{
					if (abstractSyntaxTreeExternalFunction2.RequiredArgumentCount > argumentsCount)
					{
						errorCode = CalcAstErrorCodes.ParseCustomFunctionNotEnoughArguments;
						return null;
					}
					if (abstractSyntaxTreeExternalFunction2.OptionalArgumentCount != -1 && abstractSyntaxTreeExternalFunction2.RequiredArgumentCount + abstractSyntaxTreeExternalFunction2.OptionalArgumentCount < argumentsCount)
					{
						errorCode = CalcAstErrorCodes.ParseCustomFunctionTooManyArguments;
						return null;
					}
					abstractSyntaxTreeExternalFunction = abstractSyntaxTreeExternalFunction2;
					break;
				}
			}
		}
		if (abstractSyntaxTreeExternalFunction == null)
		{
			errorCode = CalcAstErrorCodes.ParseInvalidCustomFunctionName;
		}
		return abstractSyntaxTreeExternalFunction;
	}

	private unsafe AbstractSyntaxTreeNode MarshalNode(IntPtr nativeNodePtr, int subnodesCount)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		AstInteropNode interopNode = (AstInteropNode)Marshal.PtrToStructure(nativeNodePtr, typeof(AstInteropNode));
		AbstractSyntaxTreeNode abstractSyntaxTreeNode = new AbstractSyntaxTreeNode(interopNode, Indexer, subnodesCount);
		IntPtr intPtr = interopNode.rgNodes;
		if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
		{
			string text = (string)abstractSyntaxTreeNode.Value;
			if (text == "CALL")
			{
				AstValueTypeInformation valueTypeInformation = abstractSyntaxTreeNode.ValueTypeInformation;
				AstFunctionTypeInformation functionTypeInformation = abstractSyntaxTreeNode.FunctionTypeInformation;
				flag = true;
				IntPtr nativeNodePtr2 = Marshal.ReadIntPtr(intPtr);
				byte* ptr = (byte*)(void*)intPtr + Marshal.SizeOf(typeof(void*));
				intPtr = (IntPtr)ptr;
				abstractSyntaxTreeNode = MarshalNode(nativeNodePtr2, interopNode.cNodes - 1);
				abstractSyntaxTreeNode.Operation = AbstractSyntaxTreeNode.AstOperation.Function;
				abstractSyntaxTreeNode.ValueTypeInformation = valueTypeInformation;
				abstractSyntaxTreeNode.FunctionTypeInformation = functionTypeInformation;
			}
		}
		if (interopNode.cNodes != 0)
		{
			int i = 0;
			int num = 0;
			if (flag)
			{
				num = 1;
				i++;
			}
			for (; i < interopNode.cNodes; i++)
			{
				IntPtr nativeNodePtr3 = Marshal.ReadIntPtr(intPtr);
				byte* ptr2 = (byte*)(void*)intPtr + Marshal.SizeOf(typeof(void*));
				intPtr = (IntPtr)ptr2;
				AbstractSyntaxTreeNode child = MarshalNode(nativeNodePtr3);
				abstractSyntaxTreeNode.OnlyInsertChild(i - num, child);
			}
		}
		if (flag)
		{
			VerifyCustomFunction(abstractSyntaxTreeNode);
		}
		if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
		{
			string text2 = (string)abstractSyntaxTreeNode.Value;
			if (text2 == "DATETIME")
			{
				ConvertDateTimeFunctionToValue(abstractSyntaxTreeNode);
			}
		}
		else if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.UnaryMinus && abstractSyntaxTreeNode.Children.Length == 1 && abstractSyntaxTreeNode.Children[0].Operation == AbstractSyntaxTreeNode.AstOperation.Value)
		{
			AbstractSyntaxTreeNode abstractSyntaxTreeNode2 = abstractSyntaxTreeNode.Children[0];
			if (abstractSyntaxTreeNode2.Value is int)
			{
				abstractSyntaxTreeNode.ReplaceWithValue(-(int)abstractSyntaxTreeNode2.Value);
			}
			else if (abstractSyntaxTreeNode2.Value is double)
			{
				abstractSyntaxTreeNode.ReplaceWithValue(0.0 - (double)abstractSyntaxTreeNode2.Value);
			}
		}
		return abstractSyntaxTreeNode;
	}

	private unsafe void ReleaseNativeFunctionsList()
	{
		if (!(m_nativeFunctionsLists != IntPtr.Zero))
		{
			return;
		}
		int i = 0;
		byte* ptr = (byte*)(void*)m_nativeFunctionsLists;
		for (; i < Functions.Length; i++)
		{
			AstFunctionList* ptr2 = (AstFunctionList*)ptr;
			if (ptr2 != null)
			{
				_ = ((AstFunctionList)ptr2).wzName;
				Marshal.FreeHGlobal(((AstFunctionList)ptr2).wzName);
			}
			ptr += Marshal.SizeOf(typeof(AstFunctionList));
		}
		Marshal.FreeCoTaskMem(m_nativeFunctionsLists);
		m_nativeFunctionsLists = IntPtr.Zero;
	}

	private AbstractSyntaxTreeExternalFunction[] HardcodedFunctions()
	{
		AbstractSyntaxTreeExternalFunction[] array = new AbstractSyntaxTreeExternalFunction[7];
		AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "CurrentWebUser";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 0;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.Number | AstNodeTypeInformation.String;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			if (CurrentUser == null)
			{
				ULS.SendTraceTag(128987u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.HardcodedFunctions has no current SPUser.");
				type = CalcAstEvaluateType.CalcAstError;
				result = null;
				return false;
			}
			int num = 0;
			if (arguments != null && arguments.Length != 0)
			{
				num = IntFromNumberValue(arguments[0]);
			}
			if (num < 0 || num > 3)
			{
				type = CalcAstEvaluateType.CalcAstError;
				result = null;
				return false;
			}
			result = CurrentWebUserInternal(num, CurrentUser);
			type = CalcAstEvaluateType.String;
			return true;
		};
		array[0] = abstractSyntaxTreeExternalFunction;
		abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "CurrentWebUserGroups";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 0;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.String;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			if (CurrentUser == null)
			{
				ULS.SendTraceTag(128988u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.HardcodedFunctions has no current SPUser.");
				type = CalcAstEvaluateType.CalcAstError;
				result = null;
				return false;
			}
			int num = 0;
			if (arguments != null && arguments.Length != 0)
			{
				num = IntFromNumberValue(arguments[0]);
			}
			if (num < 0 || num > 1)
			{
				type = CalcAstEvaluateType.CalcAstError;
				result = null;
				return false;
			}
			type = CalcAstEvaluateType.String;
			result = CurrentWebUserGroupsInternal(num, CurrentUser);
			return true;
		};
		array[1] = abstractSyntaxTreeExternalFunction;
		abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "IsCurrentWebUserInGroup";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 0;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.Boolean;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			if (CurrentUser == null)
			{
				ULS.SendTraceTag(128989u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.HardcodedFunctions has no current SPUser.");
				type = CalcAstEvaluateType.CalcAstError;
				result = null;
				return false;
			}
			if (!(arguments[0] is string groupName))
			{
				int groupId = IntFromNumberValue(arguments[0]);
				result = IsCurrentWebUserInGroupInternal(groupId, CurrentUser);
			}
			else
			{
				result = IsCurrentWebUserInGroupInternal(groupName, CurrentUser);
			}
			type = CalcAstEvaluateType.Boolean;
			return true;
		};
		array[2] = abstractSyntaxTreeExternalFunction;
		abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "FormatNumber";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 4;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.String;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			return FormatNumber(arguments, NumberFormat.Number, m_lcidDataLocale, out type, out result);
		};
		array[3] = abstractSyntaxTreeExternalFunction;
		abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "FormatCurrency";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 4;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.String;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			return FormatNumber(arguments, NumberFormat.Currency, m_lcidDataLocale, out type, out result);
		};
		array[4] = abstractSyntaxTreeExternalFunction;
		abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "FormatPercent";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 4;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.String;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			return FormatNumber(arguments, NumberFormat.Percent, m_lcidDataLocale, out type, out result);
		};
		array[5] = abstractSyntaxTreeExternalFunction;
		abstractSyntaxTreeExternalFunction = new AbstractSyntaxTreeExternalFunction();
		abstractSyntaxTreeExternalFunction.Name = "FormatDateTime";
		abstractSyntaxTreeExternalFunction.RequiredArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.OptionalArgumentCount = 1;
		abstractSyntaxTreeExternalFunction.ReturnTypeInformation = AstNodeTypeInformation.String;
		abstractSyntaxTreeExternalFunction.Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
		{
			return FormatDateTime(arguments, m_lcidDataLocale, out type, out result);
		};
		array[6] = abstractSyntaxTreeExternalFunction;
		return array;
	}

	private static bool FormatNumber(object[] arguments, NumberFormat operation, int lcidDataLocale, out CalcAstEvaluateType type, out object result)
	{
		type = CalcAstEvaluateType.CalcAstError;
		result = CalcAstErrorCodes.EvaluateValue;
		int num = arguments.Length;
		int num2 = -1;
		bool? value = null;
		bool? value2 = null;
		bool? value3 = null;
		try
		{
			if (num > 1)
			{
				num2 = IntFromNumberValue(arguments[1]);
				if (num2 < -1)
				{
					return false;
				}
				if (num2 > 99)
				{
					num2 = 99;
				}
				if (num > 2)
				{
					if (!TryProcessTriStateArgument(arguments[2], out value))
					{
						return false;
					}
					if (num > 3)
					{
						if (!TryProcessTriStateArgument(arguments[3], out value2))
						{
							return false;
						}
						if (num > 4 && !TryProcessTriStateArgument(arguments[4], out value3))
						{
							return false;
						}
					}
				}
			}
		}
		catch (InvalidCastException)
		{
			return false;
		}
		object obj = arguments[0];
		double num3;
		if (obj is DateTime dateTime)
		{
			num3 = dateTime.ToOADate();
		}
		else
		{
			if (!(obj is int) && !(obj is double))
			{
				return false;
			}
			num3 = (double)obj;
		}
		CultureInfo cultureInfo = new CultureInfo(lcidDataLocale);
		NumberFormatInfo numberFormat = cultureInfo.NumberFormat;
		string text;
		switch (operation)
		{
		case NumberFormat.Number:
			text = "N";
			if (value2 == true)
			{
				numberFormat.NumberNegativePattern = 0;
			}
			else if (value2 == false)
			{
				numberFormat.NumberNegativePattern = 1;
			}
			if (value3 == false)
			{
				numberFormat.NumberGroupSeparator = string.Empty;
			}
			break;
		case NumberFormat.Currency:
			text = "C";
			if (value2 == true)
			{
				numberFormat.CurrencyNegativePattern = CurrencyNegativePatternMap[numberFormat.CurrencyNegativePattern];
			}
			else if (value2 == false)
			{
				numberFormat.CurrencyNegativePattern = 1;
			}
			if (value3 == false)
			{
				numberFormat.CurrencyGroupSeparator = string.Empty;
			}
			break;
		case NumberFormat.Percent:
			text = "P";
			if (value3 == false)
			{
				numberFormat.PercentGroupSeparator = string.Empty;
			}
			break;
		default:
			return false;
		}
		if (num2 >= 0)
		{
			text += num2.ToString(CultureInfo.InvariantCulture);
		}
		string text2 = num3.ToString(text, cultureInfo);
		bool? flag = value;
		if (flag != true && flag.HasValue && ((operation == NumberFormat.Percent && Math.Abs(num3) < 0.01) || (operation != NumberFormat.Percent && Math.Abs(num3) < 1.0)))
		{
			string unescaped = numberFormat.NativeDigits[0];
			string text3;
			switch (operation)
			{
			case NumberFormat.Number:
				text3 = numberFormat.NumberDecimalSeparator;
				break;
			case NumberFormat.Currency:
				text3 = numberFormat.CurrencyDecimalSeparator;
				break;
			case NumberFormat.Percent:
				text3 = numberFormat.PercentDecimalSeparator;
				break;
			default:
				return false;
			}
			Regex regex = new Regex(EscapeLiteralStringForRegEx(unescaped) + "+" + EscapeLiteralStringForRegEx(text3));
			text2 = regex.Replace(text2, text3, 1);
		}
		if (operation == NumberFormat.Percent)
		{
			bool? flag2 = value2;
			if (flag2 == true && flag2.HasValue && num3 < 0.0)
			{
				string negativeSign = numberFormat.NegativeSign;
				text2 = text2.Replace(negativeSign, string.Empty);
				text2 = "(" + text2 + ")";
			}
		}
		result = text2;
		type = CalcAstEvaluateType.String;
		return true;
	}

	private static string EscapeLiteralStringForRegEx(string unescaped)
	{
		StringBuilder stringBuilder = new StringBuilder(unescaped.Length * 6);
		for (int i = 0; i < unescaped.Length; i++)
		{
			stringBuilder.AppendFormat("\\u{0:x4}", (int)unescaped[i]);
		}
		return stringBuilder.ToString();
	}

	private static bool TryProcessTriStateArgument(object argument, out bool? value)
	{
		if (argument is bool)
		{
			value = (bool)argument;
			return true;
		}
		if (argument is int || argument is double)
		{
			switch (IntFromNumberValue(argument))
			{
			case -2:
				value = null;
				return true;
			case -1:
				value = true;
				return true;
			case 0:
				value = false;
				return true;
			}
		}
		else if (argument is Missing)
		{
			value = null;
			return true;
		}
		value = null;
		return false;
	}

	private static bool FormatDateTime(object[] arguments, int lcidDataLocale, out CalcAstEvaluateType type, out object result)
	{
		type = CalcAstEvaluateType.CalcAstError;
		result = CalcAstErrorCodes.EvaluateValue;
		int num = 0;
		if (arguments.Length > 1)
		{
			try
			{
				num = IntFromNumberValue(arguments[1]);
			}
			catch (InvalidCastException)
			{
				return false;
			}
			if (num < 0 || num > 4)
			{
				return false;
			}
		}
		DateTime value = DateTime.MinValue;
		if (arguments[0] is DateTime)
		{
			value = (DateTime)arguments[0];
		}
		else if (arguments[0] is int || arguments[0] is double)
		{
			value = DateTime.FromOADate((double)arguments[0]);
		}
		if (value.CompareTo(AccessServerConstants.WssMinimumDateTime) < 0 || value.CompareTo(AccessServerConstants.WssMaximumDateTime) > 0)
		{
			return false;
		}
		CultureInfo cultureInfo = new CultureInfo(lcidDataLocale);
		result = DataUtilities.FormatDateTime(value, DateFormatMap[num], cultureInfo.DateTimeFormat);
		type = CalcAstEvaluateType.String;
		return true;
	}
}
