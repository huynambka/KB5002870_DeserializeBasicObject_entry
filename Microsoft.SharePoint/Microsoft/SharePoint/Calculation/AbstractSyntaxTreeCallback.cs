using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026DB RID: 9947
	internal class AbstractSyntaxTreeCallback : IAbstractSyntaxTreeDataCallback, IDisposable
	{
		// Token: 0x06017F51 RID: 98129 RVA: 0x0090FE9A File Offset: 0x0090E09A
		internal AbstractSyntaxTreeCallback(SPWeb web, IAbstractSyntaxTreeIndexer indexer, IAbstractSyntaxTreeCalculationContext context, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale)
			: this(indexer, context, functions, lcidDataLocale)
		{
			this.m_currentUser = web.CurrentUser;
			this.m_currentUserInited = true;
		}

		// Token: 0x06017F52 RID: 98130 RVA: 0x0090FEBC File Offset: 0x0090E0BC
		internal AbstractSyntaxTreeCallback(IAbstractSyntaxTreeIndexer indexer, IAbstractSyntaxTreeCalculationContext context, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale)
		{
			this.m_indexer = indexer;
			this.m_context = context;
			if (this.m_context != null)
			{
				this.m_rethrowPropertyFunctionValueException = this.m_context.RethrowPropertyFunctionValueException;
			}
			if (functions != null)
			{
				AbstractSyntaxTreeExternalFunction[] array = this.HardcodedFunctions();
				AbstractSyntaxTreeExternalFunction[] array2 = new AbstractSyntaxTreeExternalFunction[functions.Length + array.Length];
				array.CopyTo(array2, 0);
				functions.CopyTo(array2, array.Length);
				this.m_functions = array2;
			}
			else
			{
				this.m_functions = this.HardcodedFunctions();
			}
			this.m_nativeFunctionsLists = IntPtr.Zero;
			this.m_calculationError = ASTError.asteOK;
		}

		// Token: 0x06017F53 RID: 98131 RVA: 0x0090FF50 File Offset: 0x0090E150
		~AbstractSyntaxTreeCallback()
		{
			this.Dispose(false);
		}

		// Token: 0x170073CC RID: 29644
		// (get) Token: 0x06017F54 RID: 98132 RVA: 0x0090FF80 File Offset: 0x0090E180
		internal SPUser CurrentUser
		{
			get
			{
				if (!this.m_currentUserInited && this.m_currentUser == null)
				{
					this.m_currentUserInited = true;
					if (this.m_context.CurrentUser != null)
					{
						this.m_currentUser = this.m_context.CurrentUser;
					}
					else
					{
						this.m_currentUser = SPContext.Current.Web.CurrentUser;
					}
					if (this.m_currentUser == null)
					{
						ULS.SendTraceTag(128967U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.CurrentUser m_currentUser is null - ok if anonymous access is used.");
					}
					else
					{
						ULS.SendTraceTag(128968U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.CurrentUser ID {0}.", new object[] { this.m_currentUser.ID });
					}
				}
				return this.m_currentUser;
			}
		}

		// Token: 0x170073CD RID: 29645
		// (get) Token: 0x06017F55 RID: 98133 RVA: 0x00910036 File Offset: 0x0090E236
		internal AbstractSyntaxTreeExternalFunction[] Functions
		{
			get
			{
				return this.m_functions;
			}
		}

		// Token: 0x170073CE RID: 29646
		// (get) Token: 0x06017F56 RID: 98134 RVA: 0x0091003E File Offset: 0x0090E23E
		internal IAbstractSyntaxTreeCalculationContext Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x170073CF RID: 29647
		// (get) Token: 0x06017F57 RID: 98135 RVA: 0x00910046 File Offset: 0x0090E246
		internal IAbstractSyntaxTreeIndexer Indexer
		{
			get
			{
				return this.m_indexer;
			}
		}

		// Token: 0x170073D0 RID: 29648
		// (get) Token: 0x06017F58 RID: 98136 RVA: 0x0091004E File Offset: 0x0090E24E
		internal AbstractSyntaxTreeNode RootNode
		{
			get
			{
				return this.m_astMarshaled;
			}
		}

		// Token: 0x170073D1 RID: 29649
		// (get) Token: 0x06017F59 RID: 98137 RVA: 0x00910056 File Offset: 0x0090E256
		internal string LocalizedExpression
		{
			get
			{
				return this.m_localizedExpression;
			}
		}

		// Token: 0x170073D2 RID: 29650
		// (get) Token: 0x06017F5A RID: 98138 RVA: 0x0091005E File Offset: 0x0090E25E
		internal Exception ExceptionDuringMarshaling
		{
			get
			{
				return this.m_exceptionMarshaled;
			}
		}

		// Token: 0x170073D3 RID: 29651
		// (get) Token: 0x06017F5B RID: 98139 RVA: 0x00910066 File Offset: 0x0090E266
		internal int Error
		{
			get
			{
				return this.m_error;
			}
		}

		// Token: 0x170073D4 RID: 29652
		// (get) Token: 0x06017F5C RID: 98140 RVA: 0x0091006E File Offset: 0x0090E26E
		internal ASTError CalculationEngineError
		{
			get
			{
				return this.m_calculationError;
			}
		}

		// Token: 0x170073D5 RID: 29653
		// (get) Token: 0x06017F5D RID: 98141 RVA: 0x00910076 File Offset: 0x0090E276
		internal int FailedPosition
		{
			get
			{
				return this.m_indexFailedPosition;
			}
		}

		// Token: 0x170073D6 RID: 29654
		// (get) Token: 0x06017F5E RID: 98142 RVA: 0x0091007E File Offset: 0x0090E27E
		internal CalcAstErrorCodes FailReason
		{
			get
			{
				return this.m_failReason;
			}
		}

		// Token: 0x170073D7 RID: 29655
		// (get) Token: 0x06017F5F RID: 98143 RVA: 0x00910086 File Offset: 0x0090E286
		internal object EvaluationResult
		{
			get
			{
				return this.m_evaluationResult;
			}
		}

		// Token: 0x170073D8 RID: 29656
		// (get) Token: 0x06017F60 RID: 98144 RVA: 0x0091008E File Offset: 0x0090E28E
		internal object[] EvaluationResults
		{
			get
			{
				return this.m_evaluationResults;
			}
		}

		// Token: 0x170073D9 RID: 29657
		// (get) Token: 0x06017F61 RID: 98145 RVA: 0x00910096 File Offset: 0x0090E296
		internal Hashtable FunctionArguments
		{
			get
			{
				return this.m_functionArguments;
			}
		}

		// Token: 0x170073DA RID: 29658
		// (get) Token: 0x06017F62 RID: 98146 RVA: 0x0091009E File Offset: 0x0090E29E
		internal Exception EvaluationException
		{
			get
			{
				return this.m_evaluationException;
			}
		}

		// Token: 0x170073DB RID: 29659
		// (get) Token: 0x06017F63 RID: 98147 RVA: 0x009100A6 File Offset: 0x0090E2A6
		internal Exception PropertyValueException
		{
			get
			{
				return this.m_propertyValueException;
			}
		}

		// Token: 0x170073DC RID: 29660
		// (get) Token: 0x06017F64 RID: 98148 RVA: 0x009100AE File Offset: 0x0090E2AE
		internal bool RethrowPropertyFunctionValueException
		{
			get
			{
				return this.m_rethrowPropertyFunctionValueException;
			}
		}

		// Token: 0x06017F65 RID: 98149 RVA: 0x009100B8 File Offset: 0x0090E2B8
		public unsafe static IntPtr CreateNativeStructureForFunctions(AbstractSyntaxTreeExternalFunction[] functions)
		{
			IntPtr intPtr = Marshal.AllocCoTaskMem(functions.Length * Marshal.SizeOf(typeof(AstFunctionList)));
			byte* ptr = (byte*)(void*)intPtr;
			int i = 0;
			try
			{
				while (i < functions.Length)
				{
					AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction = functions[i];
					ULS.SendTraceTag(128969U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions for {0} (index {1}), arguments {2}, optional: {3}.", new object[] { abstractSyntaxTreeExternalFunction.Name, i, abstractSyntaxTreeExternalFunction.RequiredArgumentCount, abstractSyntaxTreeExternalFunction.OptionalArgumentCount });
					IntPtr intPtr2 = (IntPtr)((void*)ptr);
					AstFunctionList* ptr2 = (AstFunctionList*)(void*)intPtr2;
					if (abstractSyntaxTreeExternalFunction == null || abstractSyntaxTreeExternalFunction.Name == null)
					{
						ULS.SendTraceTag(128970U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions there is not function defined at position {0}.", new object[] { i });
						throw new ArgumentNullException("functions[index]");
					}
					ptr2->wzName = Marshal.StringToHGlobalUni(abstractSyntaxTreeExternalFunction.Name);
					ptr2->cArguments = abstractSyntaxTreeExternalFunction.RequiredArgumentCount;
					ptr2->cOptionalArguments = abstractSyntaxTreeExternalFunction.OptionalArgumentCount;
					ptr2->nReturnType = (int)abstractSyntaxTreeExternalFunction.ReturnTypeInformation;
					ptr2->nPadding = 0;
					ptr += Marshal.SizeOf(typeof(AstFunctionList));
					i++;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(128971U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions exception during AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions: {0}.", new object[] { ex.Message });
				Marshal.FreeCoTaskMem(intPtr);
				throw;
			}
			return intPtr;
		}

		// Token: 0x06017F66 RID: 98150 RVA: 0x0091024C File Offset: 0x0090E44C
		public void SetLocalizedExpression(string localizedExpression)
		{
			this.m_localizedExpression = localizedExpression;
		}

		// Token: 0x06017F67 RID: 98151 RVA: 0x00910258 File Offset: 0x0090E458
		public void SetAbstractSyntaxTreeNodes(IntPtr ptrRootNode)
		{
			try
			{
				AbstractSyntaxTreeNode abstractSyntaxTreeNode = this.MarshalNode(ptrRootNode);
				this.m_astMarshaled = abstractSyntaxTreeNode;
			}
			catch (Exception ex)
			{
				this.m_exceptionMarshaled = ex;
			}
		}

		// Token: 0x06017F68 RID: 98152 RVA: 0x00910290 File Offset: 0x0090E490
		public unsafe void SetAbstractSyntaxTreeNodesFromArray(int length, IntPtr ptrData, int rootNodeIndex)
		{
			try
			{
				int num = Marshal.SizeOf(typeof(void*)) * rootNodeIndex;
				byte* ptr = (byte*)(void*)ptrData;
				IntPtr intPtr = Marshal.ReadIntPtr((IntPtr)((void*)(ptr + num)));
				AbstractSyntaxTreeNode abstractSyntaxTreeNode = this.MarshalNode(intPtr);
				this.m_astMarshaled = abstractSyntaxTreeNode;
			}
			catch (Exception ex)
			{
				this.m_exceptionMarshaled = ex;
			}
		}

		// Token: 0x06017F69 RID: 98153 RVA: 0x009102F4 File Offset: 0x0090E4F4
		public void SetEvaluationResult(ref object variant)
		{
			this.m_evaluationResult = variant;
		}

		// Token: 0x06017F6A RID: 98154 RVA: 0x00910300 File Offset: 0x0090E500
		public void SetEvaluationResults(int resultsCount, IntPtr nativeVariants)
		{
			if (resultsCount == 0)
			{
				return;
			}
			object[] array = new object[resultsCount];
			array = Marshal.GetObjectsForNativeVariants(nativeVariants, resultsCount);
			this.m_evaluationResults = array;
		}

		// Token: 0x06017F6B RID: 98155 RVA: 0x0091032C File Offset: 0x0090E52C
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
						this.m_evaluationResults[i] = null;
					}
					else
					{
						AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(calcAstErrorCodes, -1);
						this.m_evaluationResults[i] = abstractSyntaxTreeInternalError;
					}
				}
				byte* ptr = (byte*)(void*)intPtr;
				intPtr = (IntPtr)((void*)(ptr + num));
			}
		}

		// Token: 0x06017F6C RID: 98156 RVA: 0x009103A0 File Offset: 0x0090E5A0
		public void SetNativeError(int errorResult, int failPositionIndex, int failReasonNumber)
		{
			bool flag = false;
			this.m_error = errorResult;
			if (errorResult <= -520077296)
			{
				if (errorResult != -520077311 && errorResult != -520077296)
				{
					goto IL_0048;
				}
			}
			else if (errorResult != -520077280 && errorResult != -520077264 && errorResult != -520077248)
			{
				goto IL_0048;
			}
			flag = true;
			this.m_calculationError = (ASTError)errorResult;
			goto IL_0053;
			IL_0048:
			this.m_calculationError = ASTError.asteFailed;
			IL_0053:
			this.m_indexFailedPosition = failPositionIndex;
			this.m_failReason = (CalcAstErrorCodes)failReasonNumber;
			if (this.m_failReason == CalcAstErrorCodes.Unknown && flag)
			{
				ASTError calculationError = this.m_calculationError;
				if (calculationError <= ASTError.asteTreeCreateFailed)
				{
					if (calculationError == ASTError.asteParseFailed)
					{
						this.m_failReason = CalcAstErrorCodes.ParseFailedUnknownError;
						return;
					}
					if (calculationError == ASTError.asteTreeCreateFailed)
					{
						this.m_failReason = CalcAstErrorCodes.TreeCreateError;
						return;
					}
				}
				else
				{
					if (calculationError == ASTError.asteEvaluationFailed)
					{
						this.m_failReason = CalcAstErrorCodes.EvaluateError;
						return;
					}
					if (calculationError == ASTError.astePropertyEvalFailed)
					{
						this.m_failReason = CalcAstErrorCodes.EvaluatePropertyError;
						return;
					}
					if (calculationError == ASTError.asteFunctionEvalFailed)
					{
						this.m_failReason = CalcAstErrorCodes.EvaluateFunctionError;
						return;
					}
				}
				this.m_failReason = CalcAstErrorCodes.Other;
			}
		}

		// Token: 0x06017F6D RID: 98157 RVA: 0x00910490 File Offset: 0x0090E690
		public void GetUserFunctions(out int functionsCount, out IntPtr functionsList)
		{
			if (this.Functions == null)
			{
				functionsCount = 0;
				functionsList = IntPtr.Zero;
				return;
			}
			if (this.m_nativeFunctionsLists == IntPtr.Zero)
			{
				this.m_nativeFunctionsLists = AbstractSyntaxTreeCallback.CreateNativeStructureForFunctions(this.Functions);
			}
			functionsList = this.m_nativeFunctionsLists;
			functionsCount = this.Functions.Length;
		}

		// Token: 0x06017F6E RID: 98158 RVA: 0x009104ED File Offset: 0x0090E6ED
		public void ReleaseNativeMemory()
		{
			this.ReleaseNativeFunctionsList();
		}

		// Token: 0x06017F6F RID: 98159 RVA: 0x009104F8 File Offset: 0x0090E6F8
		public void GetNameValue(string variableName, out object value, out object errorValue)
		{
			try
			{
				if (this.m_context == null)
				{
					ULS.SendTraceTag(128972U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.GetNameValue The operation failed. Context for property value ({0}) not specified.", new object[] { variableName });
					throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.GetPropertyValueContextNotSpecified, variableName);
				}
				ULS.SendTraceTag(128973U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeCallback.GetNameValue for {0}.", new object[] { variableName });
				if (!this.m_context.RequestIndividualProperties)
				{
					string text = AbstractSyntaxTreeCallback.RemoveSquareBrackets(variableName);
					ULS.SendTraceTag(128974U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeCallback.GetNameValue calling context to get value for property {0}.", new object[] { text });
					object propertyValue = this.m_context.GetPropertyValue(text);
					value = propertyValue;
				}
				else
				{
					ArrayList arrayList = new ArrayList(5);
					bool flag;
					bool flag2;
					AbstractSyntaxTreeNode.ProcessName(variableName, null, arrayList, true, out flag, out flag2);
					int i = 0;
					IAbstractSyntaxTreeCalculationContext abstractSyntaxTreeCalculationContext = this.m_context;
					object obj = null;
					while (i < arrayList.Count)
					{
						if (abstractSyntaxTreeCalculationContext == null)
						{
							ULS.SendTraceTag(128975U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.GetNameValue The operation failed. Context for property value ({0}) not specified.", new object[] { variableName });
							throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.GetPropertyValueContextNotSpecified, variableName);
						}
						char c = '.';
						if (i > 0)
						{
							c = (char)arrayList[i - 1];
						}
						bool flag3 = c == '!';
						string text2 = (string)arrayList[i];
						IAbstractSyntaxTreeCalculationContext abstractSyntaxTreeCalculationContext2;
						obj = AbstractSyntaxTreeCallback.GetPropertyFromContext(text2, flag3, abstractSyntaxTreeCalculationContext, out abstractSyntaxTreeCalculationContext2);
						abstractSyntaxTreeCalculationContext = abstractSyntaxTreeCalculationContext2;
						i += 2;
					}
					value = obj;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(128976U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeCallback.GetNameValue exception: {0}.", new object[] { ex.Message });
				this.m_propertyValueException = ex;
				this.m_failReason = CalcAstErrorCodes.EvaluatePropertyError;
				throw;
			}
			if (value == null)
			{
				value = DBNull.Value;
				errorValue = null;
			}
			else
			{
				AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = value as AbstractSyntaxTreeInternalError;
				if (abstractSyntaxTreeInternalError != null)
				{
					errorValue = abstractSyntaxTreeInternalError.ErrorCode;
					value = null;
				}
				else
				{
					errorValue = null;
				}
			}
			ULS.SendTraceTag(128977U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeCallback.GetNameValue: Property ({0}) has value ({1}) of type ({2}) or error ({3}).", new object[]
			{
				variableName,
				(value == null) ? "null" : value,
				(value == null) ? "null" : value,
				(errorValue == null) ? "no error" : errorValue
			});
		}

		// Token: 0x06017F70 RID: 98160 RVA: 0x00910750 File Offset: 0x0090E950
		public void GetFunctionValue(string functionName, int argumentsCount, IntPtr nativeArguments, out object result, out object errorResult)
		{
			try
			{
				ULS.SendTraceTag(128978U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetFunctionValue for {0} with {1} arguments.", new object[] { functionName, argumentsCount });
				CalcAstErrorCodes calcAstErrorCodes;
				AbstractSyntaxTreeExternalFunction customFunction = this.GetCustomFunction(functionName, argumentsCount, out calcAstErrorCodes);
				if (customFunction == null)
				{
					ULS.SendTraceTag(128979U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.GetFunctionValue The operation failed. Missing function for {0} with {1} arguments.", new object[] { functionName, argumentsCount });
					throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.CustomFunctionNotFound, functionName);
				}
				object[] arguments = AbstractSyntaxTreeCallback.GetArguments(argumentsCount, nativeArguments);
				CalcAstEvaluateType calcAstEvaluateType;
				object obj;
				customFunction.GetValue(arguments, out calcAstEvaluateType, out obj);
				if (calcAstEvaluateType == CalcAstEvaluateType.CalcAstError)
				{
					errorResult = obj;
					result = null;
				}
				else
				{
					errorResult = null;
					result = obj;
					if (result == null)
					{
						result = DBNull.Value;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(128980U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeCallback.GetFunctionValue exception: {0}.", new object[] { ex.Message });
				this.m_evaluationException = ex;
				this.m_failReason = CalcAstErrorCodes.EvaluateFunctionError;
				throw;
			}
			ULS.SendTraceTag(128981U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetFunctionValue: Function ({0}) has value ({1}) of type ({2}).", new object[]
			{
				functionName,
				(result == null) ? "null" : result.ToString(),
				(result == null) ? "null" : result.GetType().ToString()
			});
		}

		// Token: 0x06017F71 RID: 98161 RVA: 0x009108B8 File Offset: 0x0090EAB8
		public void SetFunctionArguments(string functionName, int argumentsCount, string[] strFunctionArguments)
		{
			if (this.m_functionArguments == null)
			{
				this.m_functionArguments = new Hashtable();
			}
			this.m_functionArguments.Add(functionName, strFunctionArguments);
		}

		// Token: 0x06017F72 RID: 98162 RVA: 0x009108DA File Offset: 0x0090EADA
		public void SetFunctionArguments(string functionName, int argumentsCount, ref string strFunctionArguments)
		{
		}

		// Token: 0x06017F73 RID: 98163 RVA: 0x009108DC File Offset: 0x0090EADC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06017F74 RID: 98164 RVA: 0x009108EC File Offset: 0x0090EAEC
		internal static string RemoveSquareBrackets(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return input;
			}
			StringBuilder stringBuilder = new StringBuilder(input.Length);
			int num = 0;
			for (;;)
			{
				int num2 = input.IndexOf('[', num);
				if (num2 < 0)
				{
					break;
				}
				stringBuilder.Append(input.Substring(num, num2 - num));
				num = num2;
				num2 = input.IndexOf(']', num);
				if (num2 < 0)
				{
					goto Block_3;
				}
				stringBuilder.Append(input.Substring(num + 1, num2 - num - 1));
				num = num2 + 1;
				if (num >= input.Length)
				{
					goto IL_0089;
				}
			}
			stringBuilder.Append(input.Substring(num));
			goto IL_0089;
			Block_3:
			stringBuilder.Append(input.Substring(num));
			IL_0089:
			return stringBuilder.ToString();
		}

		// Token: 0x06017F75 RID: 98165 RVA: 0x00910988 File Offset: 0x0090EB88
		internal static string CurrentWebUser(int option)
		{
			return AbstractSyntaxTreeCallback.CurrentWebUserInternal(option, SPContext.Current.Web.CurrentUser);
		}

		// Token: 0x06017F76 RID: 98166 RVA: 0x0091099F File Offset: 0x0090EB9F
		internal static string CurrentWebUserGroups(int option)
		{
			return AbstractSyntaxTreeCallback.CurrentWebUserGroupsInternal(option, SPContext.Current.Web.CurrentUser);
		}

		// Token: 0x06017F77 RID: 98167 RVA: 0x009109B6 File Offset: 0x0090EBB6
		internal static bool IsCurrentWebUserInGroup(int groupId)
		{
			return AbstractSyntaxTreeCallback.IsCurrentWebUserInGroupInternal(groupId, SPContext.Current.Web.CurrentUser);
		}

		// Token: 0x06017F78 RID: 98168 RVA: 0x009109CD File Offset: 0x0090EBCD
		internal static bool IsCurrentWebUserInGroup(string groupName)
		{
			return AbstractSyntaxTreeCallback.IsCurrentWebUserInGroupInternal(groupName, SPContext.Current.Web.CurrentUser);
		}

		// Token: 0x06017F79 RID: 98169 RVA: 0x009109E4 File Offset: 0x0090EBE4
		internal void ClearedCachedValues()
		{
			this.m_evaluationResult = null;
			this.m_evaluationResults = null;
			this.m_astMarshaled = null;
			this.m_localizedExpression = null;
			this.m_exceptionMarshaled = null;
			this.m_error = 0;
			this.m_indexFailedPosition = -1;
			this.m_failReason = CalcAstErrorCodes.Ok;
		}

		// Token: 0x06017F7A RID: 98170 RVA: 0x00910A1E File Offset: 0x0090EC1E
		internal void Dispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				this.ReleaseNativeFunctionsList();
				this.m_disposed = true;
			}
		}

		// Token: 0x06017F7B RID: 98171 RVA: 0x00910A38 File Offset: 0x0090EC38
		private static object GetPropertyFromContext(string propertyName, bool collection, IAbstractSyntaxTreeCalculationContext currentContext, out IAbstractSyntaxTreeCalculationContext newContext)
		{
			string text = AbstractSyntaxTreeCallback.RemoveSquareBrackets(propertyName);
			object obj;
			if (collection)
			{
				ULS.SendTraceTag(128983U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetPropertyFromContext calling context to get collection item for property {0}.", new object[] { text });
				obj = currentContext.GetCollectionItem(text);
			}
			else
			{
				ULS.SendTraceTag(128984U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.GetPropertyFromContext calling context to get value for property {0}.", new object[] { text });
				obj = currentContext.GetPropertyValue(text);
			}
			newContext = obj as IAbstractSyntaxTreeCalculationContext;
			return obj;
		}

		// Token: 0x06017F7C RID: 98172 RVA: 0x00910AB0 File Offset: 0x0090ECB0
		private static object[] GetArguments(int argumentsCount, IntPtr nativeArguments)
		{
			if (argumentsCount == 0)
			{
				return null;
			}
			object[] array = new object[argumentsCount];
			int i = 0;
			object[] objectsForNativeVariants = Marshal.GetObjectsForNativeVariants(nativeArguments, argumentsCount);
			while (i < argumentsCount)
			{
				array[i] = objectsForNativeVariants[argumentsCount - i - 1];
				i++;
			}
			return array;
		}

		// Token: 0x06017F7D RID: 98173 RVA: 0x00910AEC File Offset: 0x0090ECEC
		private static string CurrentWebUserInternal(int option, SPUser user)
		{
			string text = string.Empty;
			switch (option)
			{
			case 0:
				text = user.ID.ToString(CultureInfo.InvariantCulture);
				break;
			case 1:
				text = user.Name;
				break;
			case 2:
				text = user.LoginName;
				break;
			case 3:
				text = user.Email;
				break;
			}
			return text;
		}

		// Token: 0x06017F7E RID: 98174 RVA: 0x00910B4C File Offset: 0x0090ED4C
		private static string CurrentWebUserGroupsInternal(int option, SPUser user)
		{
			SPGroupCollection groups = user.Groups;
			StringBuilder stringBuilder = new StringBuilder(64);
			bool flag = true;
			string text = string.Empty;
			foreach (object obj in groups)
			{
				SPGroup spgroup = (SPGroup)obj;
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
					text = spgroup.ID.ToString(CultureInfo.InvariantCulture);
					break;
				case 1:
					text = spgroup.Name;
					break;
				}
				stringBuilder.Append(text);
			}
			if (flag)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06017F7F RID: 98175 RVA: 0x00910C14 File Offset: 0x0090EE14
		private static bool IsCurrentWebUserInGroupInternal(int groupId, SPUser user)
		{
			SPGroupCollection groups = user.Groups;
			foreach (object obj in groups)
			{
				SPGroup spgroup = (SPGroup)obj;
				if (groupId == spgroup.ID)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06017F80 RID: 98176 RVA: 0x00910C7C File Offset: 0x0090EE7C
		private static bool IsCurrentWebUserInGroupInternal(string groupName, SPUser user)
		{
			SPGroupCollection groups = user.Groups;
			foreach (object obj in groups)
			{
				SPGroup spgroup = (SPGroup)obj;
				if (string.Equals(groupName, spgroup.Name, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06017F81 RID: 98177 RVA: 0x00910CEC File Offset: 0x0090EEEC
		private static int IntFromNumberValue(object value)
		{
			if (value.GetType() == typeof(int))
			{
				return (int)value;
			}
			return Convert.ToInt32(Math.Truncate((double)value));
		}

		// Token: 0x06017F82 RID: 98178 RVA: 0x00910D1C File Offset: 0x0090EF1C
		private static void ConvertDateTimeFunctionToValue(AbstractSyntaxTreeNode newManagedNode)
		{
			bool flag = true;
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in newManagedNode.Children)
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
					int num = AbstractSyntaxTreeCallback.IntFromNumberValue(newManagedNode.Children[0].Value);
					int num2 = AbstractSyntaxTreeCallback.IntFromNumberValue(newManagedNode.Children[1].Value);
					int num3 = AbstractSyntaxTreeCallback.IntFromNumberValue(newManagedNode.Children[2].Value);
					int num4 = AbstractSyntaxTreeCallback.IntFromNumberValue(newManagedNode.Children[3].Value);
					int num5 = AbstractSyntaxTreeCallback.IntFromNumberValue(newManagedNode.Children[4].Value);
					int num6 = AbstractSyntaxTreeCallback.IntFromNumberValue(newManagedNode.Children[5].Value);
					DateTime dateTime = new DateTime(num, num2, num3, num4, num5, num6);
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

		// Token: 0x06017F83 RID: 98179 RVA: 0x00910E8C File Offset: 0x0090F08C
		private AbstractSyntaxTreeNode MarshalNode(IntPtr nativeNodePtr)
		{
			return this.MarshalNode(nativeNodePtr, 0);
		}

		// Token: 0x06017F84 RID: 98180 RVA: 0x00910E98 File Offset: 0x0090F098
		private void VerifyCustomFunction(AbstractSyntaxTreeNode customFunctionNode)
		{
			string text = (string)customFunctionNode.Value;
			int num = ((customFunctionNode.Children == null) ? 0 : customFunctionNode.Children.Length);
			CalcAstErrorCodes calcAstErrorCodes;
			if (this.GetCustomFunction(text, num, out calcAstErrorCodes) == null)
			{
				this.m_indexFailedPosition = -2;
				this.m_failReason = calcAstErrorCodes;
				ULS.SendTraceTag(128986U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeCallback.VerifyCustomFunction Did not found custom function {0}, with {1} arguments.", new object[] { text, num });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.CustomFunctionNotFound, text);
			}
		}

		// Token: 0x06017F85 RID: 98181 RVA: 0x00910F1C File Offset: 0x0090F11C
		private AbstractSyntaxTreeExternalFunction GetCustomFunction(string functionName, int argumentsCount, out CalcAstErrorCodes errorCode)
		{
			AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction = null;
			errorCode = CalcAstErrorCodes.Ok;
			if (this.Functions != null)
			{
				foreach (AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction2 in this.Functions)
				{
					if (functionName.Equals(abstractSyntaxTreeExternalFunction2.Name, StringComparison.OrdinalIgnoreCase))
					{
						AbstractSyntaxTreeExternalFunction abstractSyntaxTreeExternalFunction3;
						if (abstractSyntaxTreeExternalFunction2.RequiredArgumentCount > argumentsCount)
						{
							errorCode = CalcAstErrorCodes.ParseCustomFunctionNotEnoughArguments;
							abstractSyntaxTreeExternalFunction3 = null;
						}
						else
						{
							if (abstractSyntaxTreeExternalFunction2.OptionalArgumentCount == -1 || abstractSyntaxTreeExternalFunction2.RequiredArgumentCount + abstractSyntaxTreeExternalFunction2.OptionalArgumentCount >= argumentsCount)
							{
								abstractSyntaxTreeExternalFunction = abstractSyntaxTreeExternalFunction2;
								break;
							}
							errorCode = CalcAstErrorCodes.ParseCustomFunctionTooManyArguments;
							abstractSyntaxTreeExternalFunction3 = null;
						}
						return abstractSyntaxTreeExternalFunction3;
					}
				}
			}
			if (abstractSyntaxTreeExternalFunction == null)
			{
				errorCode = CalcAstErrorCodes.ParseInvalidCustomFunctionName;
			}
			return abstractSyntaxTreeExternalFunction;
		}

		// Token: 0x06017F86 RID: 98182 RVA: 0x00910FA4 File Offset: 0x0090F1A4
		private unsafe AbstractSyntaxTreeNode MarshalNode(IntPtr nativeNodePtr, int subnodesCount)
		{
			bool flag = false;
			AstInteropNode astInteropNode = (AstInteropNode)Marshal.PtrToStructure(nativeNodePtr, typeof(AstInteropNode));
			AbstractSyntaxTreeNode abstractSyntaxTreeNode = new AbstractSyntaxTreeNode(astInteropNode, this.Indexer, subnodesCount);
			IntPtr intPtr = astInteropNode.rgNodes;
			if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
			{
				string text = (string)abstractSyntaxTreeNode.Value;
				if (text == "CALL")
				{
					AstValueTypeInformation valueTypeInformation = abstractSyntaxTreeNode.ValueTypeInformation;
					AstFunctionTypeInformation functionTypeInformation = abstractSyntaxTreeNode.FunctionTypeInformation;
					flag = true;
					IntPtr intPtr2 = Marshal.ReadIntPtr(intPtr);
					byte* ptr = (byte*)(void*)intPtr + Marshal.SizeOf(typeof(void*));
					intPtr = (IntPtr)((void*)ptr);
					abstractSyntaxTreeNode = this.MarshalNode(intPtr2, astInteropNode.cNodes - 1);
					abstractSyntaxTreeNode.Operation = AbstractSyntaxTreeNode.AstOperation.Function;
					abstractSyntaxTreeNode.ValueTypeInformation = valueTypeInformation;
					abstractSyntaxTreeNode.FunctionTypeInformation = functionTypeInformation;
				}
			}
			if (astInteropNode.cNodes != 0)
			{
				int i = 0;
				int num = 0;
				if (flag)
				{
					num = 1;
					i++;
				}
				while (i < astInteropNode.cNodes)
				{
					IntPtr intPtr3 = Marshal.ReadIntPtr(intPtr);
					byte* ptr2 = (byte*)(void*)intPtr + Marshal.SizeOf(typeof(void*));
					intPtr = (IntPtr)((void*)ptr2);
					AbstractSyntaxTreeNode abstractSyntaxTreeNode2 = this.MarshalNode(intPtr3);
					abstractSyntaxTreeNode.OnlyInsertChild(i - num, abstractSyntaxTreeNode2);
					i++;
				}
			}
			if (flag)
			{
				this.VerifyCustomFunction(abstractSyntaxTreeNode);
			}
			if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
			{
				string text2 = (string)abstractSyntaxTreeNode.Value;
				if (text2 == "DATETIME")
				{
					AbstractSyntaxTreeCallback.ConvertDateTimeFunctionToValue(abstractSyntaxTreeNode);
				}
			}
			else if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.UnaryMinus && abstractSyntaxTreeNode.Children.Length == 1 && abstractSyntaxTreeNode.Children[0].Operation == AbstractSyntaxTreeNode.AstOperation.Value)
			{
				AbstractSyntaxTreeNode abstractSyntaxTreeNode3 = abstractSyntaxTreeNode.Children[0];
				if (abstractSyntaxTreeNode3.Value is int)
				{
					abstractSyntaxTreeNode.ReplaceWithValue(-(int)abstractSyntaxTreeNode3.Value);
				}
				else if (abstractSyntaxTreeNode3.Value is double)
				{
					abstractSyntaxTreeNode.ReplaceWithValue(-(double)abstractSyntaxTreeNode3.Value);
				}
			}
			return abstractSyntaxTreeNode;
		}

		// Token: 0x06017F87 RID: 98183 RVA: 0x00911190 File Offset: 0x0090F390
		private unsafe void ReleaseNativeFunctionsList()
		{
			if (this.m_nativeFunctionsLists != IntPtr.Zero)
			{
				int i = 0;
				byte* ptr = (byte*)(void*)this.m_nativeFunctionsLists;
				while (i < this.Functions.Length)
				{
					AstFunctionList* ptr2 = (AstFunctionList*)ptr;
					if (ptr2 != null)
					{
						IntPtr wzName = ptr2->wzName;
						Marshal.FreeHGlobal(ptr2->wzName);
					}
					ptr += Marshal.SizeOf(typeof(AstFunctionList));
					i++;
				}
				Marshal.FreeCoTaskMem(this.m_nativeFunctionsLists);
				this.m_nativeFunctionsLists = IntPtr.Zero;
			}
		}

		// Token: 0x06017F88 RID: 98184 RVA: 0x00911360 File Offset: 0x0090F560
		private AbstractSyntaxTreeExternalFunction[] HardcodedFunctions()
		{
			return new AbstractSyntaxTreeExternalFunction[]
			{
				new AbstractSyntaxTreeExternalFunction
				{
					Name = "CurrentWebUser",
					RequiredArgumentCount = 1,
					OptionalArgumentCount = 0,
					ReturnTypeInformation = (AstNodeTypeInformation.Number | AstNodeTypeInformation.String),
					Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
					{
						if (this.CurrentUser == null)
						{
							ULS.SendTraceTag(128987U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.HardcodedFunctions has no current SPUser.");
							type = CalcAstEvaluateType.CalcAstError;
							result = null;
							return false;
						}
						int num = 0;
						if (arguments != null && arguments.Length != 0)
						{
							num = AbstractSyntaxTreeCallback.IntFromNumberValue(arguments[0]);
						}
						if (num < 0 || num > 3)
						{
							type = CalcAstEvaluateType.CalcAstError;
							result = null;
							return false;
						}
						result = AbstractSyntaxTreeCallback.CurrentWebUserInternal(num, this.CurrentUser);
						type = CalcAstEvaluateType.String;
						return true;
					}
				},
				new AbstractSyntaxTreeExternalFunction
				{
					Name = "CurrentWebUserGroups",
					RequiredArgumentCount = 1,
					OptionalArgumentCount = 0,
					ReturnTypeInformation = AstNodeTypeInformation.String,
					Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
					{
						if (this.CurrentUser == null)
						{
							ULS.SendTraceTag(128988U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.HardcodedFunctions has no current SPUser.");
							type = CalcAstEvaluateType.CalcAstError;
							result = null;
							return false;
						}
						int num2 = 0;
						if (arguments != null && arguments.Length != 0)
						{
							num2 = AbstractSyntaxTreeCallback.IntFromNumberValue(arguments[0]);
						}
						if (num2 < 0 || num2 > 1)
						{
							type = CalcAstEvaluateType.CalcAstError;
							result = null;
							return false;
						}
						type = CalcAstEvaluateType.String;
						result = AbstractSyntaxTreeCallback.CurrentWebUserGroupsInternal(num2, this.CurrentUser);
						return true;
					}
				},
				new AbstractSyntaxTreeExternalFunction
				{
					Name = "IsCurrentWebUserInGroup",
					RequiredArgumentCount = 1,
					OptionalArgumentCount = 0,
					ReturnTypeInformation = AstNodeTypeInformation.Boolean,
					Callback = delegate(object[] arguments, out CalcAstEvaluateType type, out object result)
					{
						if (this.CurrentUser == null)
						{
							ULS.SendTraceTag(128989U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeCallback.HardcodedFunctions has no current SPUser.");
							type = CalcAstEvaluateType.CalcAstError;
							result = null;
							return false;
						}
						string text = arguments[0] as string;
						if (text == null)
						{
							int num3 = AbstractSyntaxTreeCallback.IntFromNumberValue(arguments[0]);
							result = AbstractSyntaxTreeCallback.IsCurrentWebUserInGroupInternal(num3, this.CurrentUser);
						}
						else
						{
							result = AbstractSyntaxTreeCallback.IsCurrentWebUserInGroupInternal(text, this.CurrentUser);
						}
						type = CalcAstEvaluateType.Boolean;
						return true;
					}
				}
			};
		}

		// Token: 0x0400F395 RID: 62357
		public const int NoParsingError = -1;

		// Token: 0x0400F396 RID: 62358
		public const int UnknownParsingIndex = -2;

		// Token: 0x0400F397 RID: 62359
		private const int HardcodedFunctionCount = 3;

		// Token: 0x0400F398 RID: 62360
		private SPUser m_currentUser;

		// Token: 0x0400F399 RID: 62361
		private bool m_currentUserInited;

		// Token: 0x0400F39A RID: 62362
		private IAbstractSyntaxTreeCalculationContext m_context;

		// Token: 0x0400F39B RID: 62363
		private AbstractSyntaxTreeExternalFunction[] m_functions;

		// Token: 0x0400F39C RID: 62364
		private IAbstractSyntaxTreeIndexer m_indexer;

		// Token: 0x0400F39D RID: 62365
		private AbstractSyntaxTreeNode m_astMarshaled;

		// Token: 0x0400F39E RID: 62366
		private string m_localizedExpression;

		// Token: 0x0400F39F RID: 62367
		private Exception m_exceptionMarshaled;

		// Token: 0x0400F3A0 RID: 62368
		private int m_error;

		// Token: 0x0400F3A1 RID: 62369
		private ASTError m_calculationError;

		// Token: 0x0400F3A2 RID: 62370
		private int m_indexFailedPosition = -1;

		// Token: 0x0400F3A3 RID: 62371
		private CalcAstErrorCodes m_failReason;

		// Token: 0x0400F3A4 RID: 62372
		private Exception m_evaluationException;

		// Token: 0x0400F3A5 RID: 62373
		private Exception m_propertyValueException;

		// Token: 0x0400F3A6 RID: 62374
		private bool m_rethrowPropertyFunctionValueException;

		// Token: 0x0400F3A7 RID: 62375
		private object m_evaluationResult;

		// Token: 0x0400F3A8 RID: 62376
		private object[] m_evaluationResults;

		// Token: 0x0400F3A9 RID: 62377
		private Hashtable m_functionArguments;

		// Token: 0x0400F3AA RID: 62378
		private IntPtr m_nativeFunctionsLists;

		// Token: 0x0400F3AB RID: 62379
		private bool m_disposed;
	}
}
