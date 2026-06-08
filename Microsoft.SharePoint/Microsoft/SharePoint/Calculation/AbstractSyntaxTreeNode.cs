using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Calculation
{
	// Token: 0x020026E8 RID: 9960
	internal class AbstractSyntaxTreeNode
	{
		// Token: 0x06017FB4 RID: 98228 RVA: 0x00911818 File Offset: 0x0090FA18
		internal AbstractSyntaxTreeNode(AbstractSyntaxTreeNode abstractSyntaxTreeNode, IAbstractSyntaxTreeIndexer indexer, bool copySubNodes)
		{
			this.SetId(indexer);
			this.m_operation = abstractSyntaxTreeNode.Operation;
			this.m_value = abstractSyntaxTreeNode.Value;
			this.m_valueTypeInformation = abstractSyntaxTreeNode.ValueTypeInformation;
			this.m_functionTypeInformation = abstractSyntaxTreeNode.FunctionTypeInformation;
			if (copySubNodes && abstractSyntaxTreeNode.m_subNodes != null && abstractSyntaxTreeNode.m_subNodes.Length != 0)
			{
				this.m_subNodes = new AbstractSyntaxTreeNode[abstractSyntaxTreeNode.m_subNodes.Length];
				for (int i = 0; i < abstractSyntaxTreeNode.m_subNodes.Length; i++)
				{
					this.OnlyInsertChild(i, new AbstractSyntaxTreeNode(abstractSyntaxTreeNode[i], indexer, copySubNodes));
				}
			}
		}

		// Token: 0x06017FB5 RID: 98229 RVA: 0x009118BC File Offset: 0x0090FABC
		internal AbstractSyntaxTreeNode(AstInteropNode interopNode, IAbstractSyntaxTreeIndexer indexer, int subnodesCount)
		{
			this.SetId(indexer);
			this.m_operation = (AbstractSyntaxTreeNode.AstOperation)interopNode.lcot;
			if (interopNode.pcvarValue != IntPtr.Zero)
			{
				this.m_value = Marshal.GetObjectForNativeVariant(interopNode.pcvarValue);
			}
			if (interopNode.wzName != IntPtr.Zero)
			{
				this.m_value = Marshal.PtrToStringUni(interopNode.wzName);
				string text = this.Value as string;
				if (text != null)
				{
					if (this.m_operation == AbstractSyntaxTreeNode.AstOperation.Function)
					{
						this.SetFunctionName(text);
					}
					else
					{
						this.SetName(text);
					}
				}
			}
			this.m_valueTypeInformation = (AstValueTypeInformation)(interopNode.iType & 32799);
			this.m_functionTypeInformation = (AstFunctionTypeInformation)(interopNode.iType & 1792);
			if (interopNode.cNodes != 0)
			{
				this.m_subNodes = new AbstractSyntaxTreeNode[interopNode.cNodes];
				return;
			}
			this.m_subNodes = new AbstractSyntaxTreeNode[subnodesCount];
		}

		// Token: 0x06017FB6 RID: 98230 RVA: 0x009119AB File Offset: 0x0090FBAB
		internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, AbstractSyntaxTreeNode.AstOperation operation)
		{
			this.SetId(indexer);
			this.m_operation = operation;
			this.m_subNodes = new AbstractSyntaxTreeNode[0];
		}

		// Token: 0x06017FB7 RID: 98231 RVA: 0x009119D4 File Offset: 0x0090FBD4
		internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, object value)
		{
			this.SetId(indexer);
			this.m_operation = AbstractSyntaxTreeNode.AstOperation.Value;
			this.m_value = value;
			this.m_subNodes = new AbstractSyntaxTreeNode[0];
			this.m_valueTypeInformation = AbstractSyntaxTreeNode.GetAstTypeForSystemType((value != null) ? value.GetType() : null);
		}

		// Token: 0x06017FB8 RID: 98232 RVA: 0x00911A27 File Offset: 0x0090FC27
		internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, object value, AstFunctionTypeInformation functionType)
		{
			this.SetId(indexer);
			this.m_operation = AbstractSyntaxTreeNode.AstOperation.Function;
			this.m_value = value;
			this.m_functionTypeInformation = functionType;
			this.m_subNodes = new AbstractSyntaxTreeNode[0];
		}

		// Token: 0x06017FB9 RID: 98233 RVA: 0x00911A5F File Offset: 0x0090FC5F
		internal AbstractSyntaxTreeNode(IAbstractSyntaxTreeIndexer indexer, AbstractSyntaxTreeNode.AstOperation operation, object value)
		{
			this.SetId(indexer);
			this.m_operation = operation;
			this.m_value = value;
			this.m_subNodes = new AbstractSyntaxTreeNode[0];
		}

		// Token: 0x170073E6 RID: 29670
		// (get) Token: 0x06017FBA RID: 98234 RVA: 0x00911A8F File Offset: 0x0090FC8F
		internal ulong Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x170073E7 RID: 29671
		// (get) Token: 0x06017FBB RID: 98235 RVA: 0x00911A97 File Offset: 0x0090FC97
		internal AbstractSyntaxTreeNode Parent
		{
			get
			{
				return this.m_parent;
			}
		}

		// Token: 0x170073E8 RID: 29672
		// (get) Token: 0x06017FBC RID: 98236 RVA: 0x00911A9F File Offset: 0x0090FC9F
		// (set) Token: 0x06017FBD RID: 98237 RVA: 0x00911AA7 File Offset: 0x0090FCA7
		internal AbstractSyntaxTreeNode.AstOperation Operation
		{
			get
			{
				return this.m_operation;
			}
			set
			{
				this.m_operation = value;
			}
		}

		// Token: 0x170073E9 RID: 29673
		// (get) Token: 0x06017FBE RID: 98238 RVA: 0x00911AB0 File Offset: 0x0090FCB0
		// (set) Token: 0x06017FBF RID: 98239 RVA: 0x00911AB8 File Offset: 0x0090FCB8
		internal AstValueTypeInformation ValueTypeInformation
		{
			get
			{
				return this.m_valueTypeInformation;
			}
			set
			{
				this.m_valueTypeInformation = value;
			}
		}

		// Token: 0x170073EA RID: 29674
		// (get) Token: 0x06017FC0 RID: 98240 RVA: 0x00911AC1 File Offset: 0x0090FCC1
		// (set) Token: 0x06017FC1 RID: 98241 RVA: 0x00911AC9 File Offset: 0x0090FCC9
		internal AstFunctionTypeInformation FunctionTypeInformation
		{
			get
			{
				return this.m_functionTypeInformation;
			}
			set
			{
				this.m_functionTypeInformation = value;
			}
		}

		// Token: 0x170073EB RID: 29675
		// (get) Token: 0x06017FC2 RID: 98242 RVA: 0x00911AD4 File Offset: 0x0090FCD4
		internal Type NodeSystemType
		{
			get
			{
				int num = 0;
				AstValueTypeInformation valueTypeInformation = this.ValueTypeInformation;
				Type type = typeof(object);
				if ((valueTypeInformation & AstValueTypeInformation.MultipleTypes) != AstValueTypeInformation.Undefined)
				{
					return typeof(object);
				}
				if ((valueTypeInformation & AstValueTypeInformation.TypeMask) == AstValueTypeInformation.Undefined)
				{
					return typeof(object);
				}
				if ((valueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined)
				{
					type = typeof(double);
					num++;
				}
				if ((valueTypeInformation & AstValueTypeInformation.String) != AstValueTypeInformation.Undefined)
				{
					type = typeof(string);
					num++;
				}
				if ((valueTypeInformation & AstValueTypeInformation.Boolean) != AstValueTypeInformation.Undefined)
				{
					type = typeof(bool);
					num++;
				}
				if ((valueTypeInformation & AstValueTypeInformation.Error) != AstValueTypeInformation.Undefined)
				{
					type = typeof(Exception);
					num++;
				}
				if ((valueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined)
				{
					type = typeof(DateTime);
					num++;
				}
				if (num != 1)
				{
					type = typeof(object);
				}
				return type;
			}
		}

		// Token: 0x170073EC RID: 29676
		// (get) Token: 0x06017FC3 RID: 98243 RVA: 0x00911B8F File Offset: 0x0090FD8F
		internal AbstractSyntaxTreeNode[] Children
		{
			get
			{
				return this.m_subNodes;
			}
		}

		// Token: 0x170073ED RID: 29677
		// (get) Token: 0x06017FC4 RID: 98244 RVA: 0x00911B97 File Offset: 0x0090FD97
		internal object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x170073EE RID: 29678
		// (get) Token: 0x06017FC5 RID: 98245 RVA: 0x00911B9F File Offset: 0x0090FD9F
		// (set) Token: 0x06017FC6 RID: 98246 RVA: 0x00911BA7 File Offset: 0x0090FDA7
		internal int ChildIndex
		{
			get
			{
				return this.m_childIndex;
			}
			private set
			{
				this.m_childIndex = value;
			}
		}

		// Token: 0x170073EF RID: 29679
		// (get) Token: 0x06017FC7 RID: 98247 RVA: 0x00911BB0 File Offset: 0x0090FDB0
		// (set) Token: 0x06017FC8 RID: 98248 RVA: 0x00911BB8 File Offset: 0x0090FDB8
		internal AbstractSyntaxTreeNode.AstIteratorFlags IteratorFlags
		{
			get
			{
				return this.m_iteratorFlags;
			}
			set
			{
				this.m_iteratorFlags = value;
			}
		}

		// Token: 0x170073F0 RID: 29680
		// (get) Token: 0x06017FC9 RID: 98249 RVA: 0x00911BC1 File Offset: 0x0090FDC1
		internal Hashtable VariableNames
		{
			get
			{
				if (this.m_variableNames == null)
				{
					this.m_variableNames = this.ComputeVariableNames(false);
				}
				return this.m_variableNames;
			}
		}

		// Token: 0x170073F1 RID: 29681
		// (get) Token: 0x06017FCA RID: 98250 RVA: 0x00911BDE File Offset: 0x0090FDDE
		internal Hashtable OriginalNames
		{
			get
			{
				if (this.m_originalNames == null)
				{
					this.m_originalNames = this.ComputeVariableNames(true);
				}
				return this.m_originalNames;
			}
		}

		// Token: 0x170073F2 RID: 29682
		internal AbstractSyntaxTreeNode this[int i]
		{
			get
			{
				return this.m_subNodes[i];
			}
		}

		// Token: 0x06017FCC RID: 98252 RVA: 0x00911C08 File Offset: 0x0090FE08
		internal static bool IsCamlLikePattern(object pattern)
		{
			string text = pattern as string;
			if (string.IsNullOrEmpty(text) || text.IndexOfAny(AbstractSyntaxTreeNode.InvalidCamlLikeChars) != -1)
			{
				return false;
			}
			int num = text.IndexOf('*');
			int num2 = text.LastIndexOf('*');
			if ((num == 0 && num2 != text.Length - 1) || (num > 0 && num != text.Length - 1))
			{
				return false;
			}
			string[] array = text.Split(new char[] { '*' });
			if (array == null || array.Length > 3)
			{
				return false;
			}
			string text2 = string.Empty;
			if (array.Length == 3)
			{
				text2 = array[1].Trim();
			}
			else
			{
				text2 = array[0].Trim();
			}
			return !string.IsNullOrEmpty(text2);
		}

		// Token: 0x06017FCD RID: 98253 RVA: 0x00911CB4 File Offset: 0x0090FEB4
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
				ULS.SendTraceTag(129024U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property cannot be set to an empty string.");
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameEmpty, "The operation failed.  The name property cannot be set to an empty string.");
			}
			for (int i = 0; i < name.Length; i++)
			{
				char c = name[i];
				if (c != '.' && c != '!')
				{
					num3 = i;
				}
				if (c == '[')
				{
					if (num != 0)
					{
						ULS.SendTraceTag(129025U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name ({0}) property cannot contain nested brackets at position {1}.", new object[] { name, i });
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
				}
				else if (c == ']')
				{
					if (num != 1)
					{
						ULS.SendTraceTag(129026U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property ({0}) is missing an open bracket or \"[\".", new object[] { name });
						throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameMissingOpeningBracket, "The operation failed.  The name property (" + name + ") is missing an open bracket or \"[\".");
					}
					if (name[i - 1] == '[')
					{
						ULS.SendTraceTag(129027U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property ({0}) can not contain empty brackets \"[]\".", new object[] { name });
						throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameEmptyBracket, "The operation failed.  The name property (" + name + ") can not contain empty brackets \"[]\".");
					}
					if (stripBrackets)
					{
						num3--;
					}
					num--;
				}
				else if (stringStorage != null)
				{
					stringStorage.Append(c);
				}
				if (c == '.' || c == '!')
				{
					isProperty = true;
					if (flag)
					{
						ULS.SendTraceTag(129028U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed. The name property ({0}) cannot begin with a \".\" or \"!\".", new object[] { name });
						throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNameStartWithPropertySeparator, "The operation failed. The name property (" + name + ") cannot begin with a \".\" or \"!\".");
					}
					flag = true;
					if (propertyElements != null)
					{
						string text = name.Substring(num2, num3 - num2 + 1);
						propertyElements.Add(text);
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
				ULS.SendTraceTag(129029U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.ProcessName: The operation failed.  The name property ({0}) cannot end with a \".\" or \"!\".", new object[] { name });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InvalidPropertyNamePropertySeparatorAtTheEnd, "The operation failed.  The name property (" + name + ") cannot end with a \".\" or \"!\".");
			}
			if (propertyElements != null)
			{
				string text2 = name.Substring(num2, num3 - num2 + 1);
				propertyElements.Add(text2);
			}
		}

		// Token: 0x06017FCE RID: 98254 RVA: 0x00911F14 File Offset: 0x00910114
		internal static DateTime DateTimeFromDouble(double doubleDateTime)
		{
			return DateTime.FromOADate(doubleDateTime);
		}

		// Token: 0x06017FCF RID: 98255 RVA: 0x00911F1C File Offset: 0x0091011C
		internal static bool LocalizeExpression(AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, string expression, out object result)
		{
			if (lcidDataLocale == 1033)
			{
				result = expression;
				return true;
			}
			AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(null, null, functions, lcidDataLocale);
			AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
			bool flag;
			try
			{
				try
				{
					ULS.SendTraceTag(129030U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Parsing expression: {0}.", new object[] { expression });
					if (!AbstractSyntaxTreeNode.LocalizeExpression(expression, lcidDataLocale, abstractSyntaxTreeCallback))
					{
						if (abstractSyntaxTreeCallback.FailReason != CalcAstErrorCodes.Ok)
						{
							abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition);
						}
						else
						{
							abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2);
						}
						ULS.SendTraceTag(129032U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Error (error code {0}, at position {1}) during expression ({2}) parsing.", new object[] { abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expression });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(129033U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.LocalizeExpression: Exception during expression ({0}) parsing, exception: {1}.", new object[] { expression, ex });
					if (abstractSyntaxTreeCallback.FailReason != CalcAstErrorCodes.Ok)
					{
						abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition);
						ULS.SendTraceTag(129034U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Exception during expression ({0}) parsing, reporting error instead (reason {1}, at position {2}) .", new object[] { expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
					}
					if (abstractSyntaxTreeInternalError == null)
					{
						throw;
					}
				}
				if (abstractSyntaxTreeCallback.ExceptionDuringMarshaling != null)
				{
					ULS.SendTraceTag(129035U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.LocalizeExpression: Marshaling exception during expression ({0}) parsing, exception: {1}.", new object[] { expression, abstractSyntaxTreeCallback.ExceptionDuringMarshaling });
					if (abstractSyntaxTreeCallback.FailReason == CalcAstErrorCodes.Ok || abstractSyntaxTreeCallback.FailedPosition != -2)
					{
						throw abstractSyntaxTreeCallback.ExceptionDuringMarshaling;
					}
					abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, -1);
				}
				if (abstractSyntaxTreeInternalError != null)
				{
					result = abstractSyntaxTreeInternalError;
					ULS.SendTraceTag(129036U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.LocalizeExpression: Failed to localize expression: {0} with error (error code {1}, at position {2}).", new object[] { expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(129037U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.LocalizeExpression: Succeeded localize expression: {0}.", new object[] { expression });
					result = abstractSyntaxTreeCallback.LocalizedExpression;
					flag = true;
				}
			}
			finally
			{
				abstractSyntaxTreeCallback.Dispose();
			}
			return flag;
		}

		// Token: 0x06017FD0 RID: 98256 RVA: 0x0091218C File Offset: 0x0091038C
		internal static bool CreateTree(AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, string expression, IAbstractSyntaxTreeIndexer indexer, out object result)
		{
			AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(indexer, null, functions, lcidDataLocale);
			AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
			bool flag;
			try
			{
				try
				{
					ULS.SendTraceTag(129038U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Parsing expression: {0}.", new object[] { expression });
					if (!AbstractSyntaxTreeNode.GetAbstractSyntaxTree(expression, lcidDataLocale, abstractSyntaxTreeCallback))
					{
						if (abstractSyntaxTreeCallback.FailReason != CalcAstErrorCodes.Ok)
						{
							abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition);
						}
						else
						{
							abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2);
						}
						ULS.SendTraceTag(129040U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Error (error code {0}, at position {1}) during expression ({2}) parsing.", new object[] { abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expression });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(129041U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.CreateTree: Exception during expression ({0}) parsing, exception: {1}.", new object[] { expression, ex });
					if (abstractSyntaxTreeCallback.FailReason != CalcAstErrorCodes.Ok)
					{
						abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, abstractSyntaxTreeCallback.FailedPosition);
						ULS.SendTraceTag(129042U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Exception during expression ({0}) parsing, reporting error instead (reason {1}, at position {2}) .", new object[] { expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
					}
					if (abstractSyntaxTreeInternalError == null)
					{
						throw;
					}
				}
				if (abstractSyntaxTreeCallback.ExceptionDuringMarshaling != null)
				{
					ULS.SendTraceTag(129043U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.CreateTree: Marshaling exception during expression ({0}) parsing, exception: {1}.", new object[] { expression, abstractSyntaxTreeCallback.ExceptionDuringMarshaling });
					if (abstractSyntaxTreeCallback.FailReason == CalcAstErrorCodes.Ok || abstractSyntaxTreeCallback.FailedPosition != -2)
					{
						throw abstractSyntaxTreeCallback.ExceptionDuringMarshaling;
					}
					abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(abstractSyntaxTreeCallback.FailReason, -1);
				}
				if (abstractSyntaxTreeInternalError != null)
				{
					result = abstractSyntaxTreeInternalError;
					ULS.SendTraceTag(129044U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.CreateTree: Failed to evaluate expression: {0} with error (error code {1}, at position {2}).", new object[] { expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
					flag = false;
				}
				else
				{
					ULS.SendTraceTag(129045U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.CreateTree: Succeeded parsing expression: {0}.", new object[] { expression });
					result = abstractSyntaxTreeCallback.RootNode;
					flag = true;
				}
			}
			finally
			{
				abstractSyntaxTreeCallback.Dispose();
			}
			return flag;
		}

		// Token: 0x06017FD1 RID: 98257 RVA: 0x009123F0 File Offset: 0x009105F0
		internal static bool EvaluateExpression(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, int lcidCollationLocale, string expression, out CalcAstEvaluateType type, out object result)
		{
			bool flag;
			using (AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(null, rootContext, functions, lcidDataLocale))
			{
				flag = AbstractSyntaxTreeNode.EvaluateExpression(abstractSyntaxTreeCallback, lcidDataLocale, lcidCollationLocale, expression, out type, out result);
			}
			return flag;
		}

		// Token: 0x06017FD2 RID: 98258 RVA: 0x00912434 File Offset: 0x00910634
		internal static bool EvaluateExpression(SPWeb web, IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, int lcidCollationLocale, string expression, out CalcAstEvaluateType type, out object result)
		{
			bool flag;
			using (AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(web, null, rootContext, functions, lcidDataLocale))
			{
				flag = AbstractSyntaxTreeNode.EvaluateExpression(abstractSyntaxTreeCallback, lcidDataLocale, lcidCollationLocale, expression, out type, out result);
			}
			return flag;
		}

		// Token: 0x06017FD3 RID: 98259 RVA: 0x0091247C File Offset: 0x0091067C
		internal static bool EvaluateExpressions(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, int lcidCollationLocale, int cachedExpressionsCount, string[] names, string[] expressions, string[] valueNames, object[] values, out CalcAstEvaluateType[] types, out object[] results)
		{
			bool flag;
			using (AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(null, rootContext, functions, lcidDataLocale))
			{
				flag = AbstractSyntaxTreeNode.EvaluateExpressions(null, abstractSyntaxTreeCallback, lcidDataLocale, lcidCollationLocale, cachedExpressionsCount, names, expressions, valueNames, values, out types, out results);
			}
			return flag;
		}

		// Token: 0x06017FD4 RID: 98260 RVA: 0x009124C8 File Offset: 0x009106C8
		internal static bool EvaluateExpressions(ExpressionEvaluator evaluator, AbstractSyntaxTreeCallback callBack, int lcidDataLocale, int lcidCollationLocale, int cachedExpressionsCount, string[] names, string[] expressions, string[] valueNames, object[] values, out CalcAstEvaluateType[] types, out object[] results)
		{
			AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
			bool flag;
			try
			{
				try
				{
					ULS.SendTraceTag(129046U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpressions: Evaluating expression: {0}.", expressions);
					if (!AbstractSyntaxTreeNode.EvaluateExpressions(evaluator, cachedExpressionsCount, names, expressions, valueNames, values, lcidDataLocale, lcidCollationLocale, callBack))
					{
						if (callBack.FailReason != CalcAstErrorCodes.Ok)
						{
							abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition);
						}
						else
						{
							abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2);
						}
						ULS.SendTraceTag(129048U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "Error (error code {0}, at position {1}) during expression ({2}) evaluation.", new object[] { abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expressions });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(129049U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "Exception during expression ({0}) evaluation, exception: {1}.", new object[] { expressions, ex });
					if (callBack.FailReason != CalcAstErrorCodes.Ok)
					{
						abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition);
						ULS.SendTraceTag(129050U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "Exception during expression ({0}) evaluation, reporting error instead (reason {1}, at position {2}) .", new object[] { expressions, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
					}
					if (abstractSyntaxTreeInternalError == null)
					{
						throw;
					}
				}
				if (callBack.ExceptionDuringMarshaling != null)
				{
					ULS.SendTraceTag(129051U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "Marshaling exception during expression ({0}) evaluation, exception: {1}.", new object[] { expressions, callBack.ExceptionDuringMarshaling });
					throw callBack.ExceptionDuringMarshaling;
				}
				if (abstractSyntaxTreeInternalError != null)
				{
					types = new CalcAstEvaluateType[1];
					results = new object[1];
					if (abstractSyntaxTreeInternalError.ErrorCode == CalcAstErrorCodes.EvaluateNull)
					{
						types[0] = CalcAstEvaluateType.Null;
						results[0] = null;
						flag = true;
					}
					else
					{
						types[0] = CalcAstEvaluateType.CalcAstError;
						results[0] = abstractSyntaxTreeInternalError;
						ULS.SendTraceTag(129053U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "Failed to evaluate expression: {0} with error (error code {1}, at position {2}).", new object[] { expressions, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
						flag = abstractSyntaxTreeInternalError.IsEvaluationResult();
					}
				}
				else
				{
					results = callBack.EvaluationResults;
					if (results == null)
					{
						types = new CalcAstEvaluateType[0];
						results = new object[0];
						ULS.SendTraceTag(129054U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "Failed to evaluate expression: {0}. There is no error and no result.", expressions);
						types[0] = CalcAstEvaluateType.CalcAstError;
						results[0] = ErrorType.Unexpected;
						flag = false;
					}
					else
					{
						int i = 0;
						types = new CalcAstEvaluateType[results.Length];
						while (i < results.Length)
						{
							types[i] = AbstractSyntaxTreeNode.GetResultType(results[i], (expressions == null) ? null : expressions[i]);
							ULS.SendTraceTag(129056U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpressions: Succeeded evaluating expression: {0}.", new object[] { (expressions == null) ? "cached" : expressions[i] });
							i++;
						}
						flag = true;
					}
				}
			}
			finally
			{
				callBack.Dispose();
			}
			return flag;
		}

		// Token: 0x06017FD5 RID: 98261 RVA: 0x009127DC File Offset: 0x009109DC
		internal static bool TranslateExpressionToScript(string expression, AbstractSyntaxTreeExternalFunction[] functions, int lcidDataLocale, out string script, out string[] argumentNames)
		{
			bool flag2;
			using (AbstractSyntaxTreeCallback abstractSyntaxTreeCallback = new AbstractSyntaxTreeCallback(null, null, functions, lcidDataLocale))
			{
				bool flag = AbstractSyntaxTreeNode.TranslateExpressionToScript(expression, lcidDataLocale, abstractSyntaxTreeCallback, out script);
				argumentNames = (string[])abstractSyntaxTreeCallback.EvaluationResult;
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x06017FD6 RID: 98262 RVA: 0x0091282C File Offset: 0x00910A2C
		internal static bool LocalizeExpression(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06017FD7 RID: 98263 RVA: 0x00912833 File Offset: 0x00910A33
		internal static bool GetAbstractSyntaxTree(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack)
		{
			return CalculationEngine.Default.GetAbstractSyntaxTree(expression, lcidDataLocale, callBack);
		}

		// Token: 0x06017FD8 RID: 98264 RVA: 0x00912842 File Offset: 0x00910A42
		internal static bool EvaluateExpression(string expression, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
		{
			return CalculationEngine.Default.EvaluateExpression(expression, lcidDataLocale, lcidCollationLocale, callBack);
		}

		// Token: 0x06017FD9 RID: 98265 RVA: 0x00912852 File Offset: 0x00910A52
		internal static bool TranslateExpressionToScript(string expression, int lcidDataLocale, AbstractSyntaxTreeCallback callBack, out string script)
		{
			return CalculationEngine.Default.TranslateExpressionToScript(expression, lcidDataLocale, callBack, out script);
		}

		// Token: 0x06017FDA RID: 98266 RVA: 0x00912862 File Offset: 0x00910A62
		internal static bool EvaluateExpressions(ExpressionEvaluator evaluator, int cachedExpressionsCount, string[] names, string[] expressions, string[] valueNames, object[] values, int lcidDataLocale, int lcidCollationLocale, AbstractSyntaxTreeCallback callBack)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06017FDB RID: 98267 RVA: 0x0091286C File Offset: 0x00910A6C
		internal bool Evaluate(IAbstractSyntaxTreeCalculationContext rootContext, AbstractSyntaxTreeExternalFunction[] functions, int lcidLocaleData, int lcidLocaleCollation, out CalcAstEvaluateType type, out object result)
		{
			AbstractSyntaxTreeToExpression abstractSyntaxTreeToExpression = new AbstractSyntaxTreeToExpression();
			string expression = abstractSyntaxTreeToExpression.GetExpression(this);
			return AbstractSyntaxTreeNode.EvaluateExpression(rootContext, functions, lcidLocaleData, lcidLocaleCollation, expression, out type, out result);
		}

		// Token: 0x06017FDC RID: 98268 RVA: 0x00912898 File Offset: 0x00910A98
		internal AbstractSyntaxTreeNode.AstCamlFunction GetCamlFunction()
		{
			AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.None;
			AbstractSyntaxTreeNode.AstOperation operation = this.Operation;
			switch (operation)
			{
			case AbstractSyntaxTreeNode.AstOperation.LT:
				astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.LT;
				break;
			case AbstractSyntaxTreeNode.AstOperation.LE:
				astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.LE;
				break;
			default:
				switch (operation)
				{
				case AbstractSyntaxTreeNode.AstOperation.EQ:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.EQ;
					break;
				case AbstractSyntaxTreeNode.AstOperation.GE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.GE;
					break;
				case AbstractSyntaxTreeNode.AstOperation.GT:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.GT;
					break;
				case AbstractSyntaxTreeNode.AstOperation.NE:
					astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.NE;
					break;
				default:
					if (operation != AbstractSyntaxTreeNode.AstOperation.Function)
					{
						astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.None;
					}
					else
					{
						string text = (string)this.Value;
						if (text.Equals("AND", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.And;
						}
						else if (text.Equals("AND.DB", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.And;
						}
						else if (text.Equals("OR", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.Or;
						}
						else if (text.Equals("OR.DB", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.Or;
						}
						else if (text.Equals("ISNULL", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.IsNull;
						}
						else if (text.Equals("SQL.LIKE", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.Like;
						}
						else if (text.Equals("SQL.IN", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.In;
						}
						else if (text.Equals("NOT", StringComparison.OrdinalIgnoreCase))
						{
							astCamlFunction = AbstractSyntaxTreeNode.AstCamlFunction.Not;
						}
					}
					break;
				}
				break;
			}
			return astCamlFunction;
		}

		// Token: 0x06017FDD RID: 98269 RVA: 0x009129C4 File Offset: 0x00910BC4
		internal bool IsCamlNode()
		{
			if (this.IsSetIteratorFlag(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml))
			{
				return this.IsSetIteratorFlag(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible);
			}
			if (this.IsCamlLeafNode())
			{
				if (this.ValueTypeInformation == AstValueTypeInformation.Undefined || this.ValueTypeInformation == AstValueTypeInformation.Error)
				{
					this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
				return true;
			}
			else
			{
				AbstractSyntaxTreeNode.AstCamlFunction camlFunction = this.GetCamlFunction();
				if (camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.None)
				{
					this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				if (camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.IsNull)
				{
					if (this.Children != null && this.Children.Length == 1 && this.Children[0].IsCamlVariableOrPropertyNode() && this.Children[0].ValueTypeInformation != AstValueTypeInformation.Undefined)
					{
						this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
						return true;
					}
					this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				else if (camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.Not)
				{
					if (this.Children != null && this.Children.Length == 1 && this.Children[0].IsCamlNotChildNode() && this.Children[0].IsCamlNode())
					{
						this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
						return true;
					}
					this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				else if (camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.Like)
				{
					if (this.Children != null && this.Children.Length == 2 && this.Children[0].IsCamlVariableOrPropertyNode() && this.Children[0].ValueTypeInformation == AstValueTypeInformation.String && this.Children[1].Operation == AbstractSyntaxTreeNode.AstOperation.Value && AbstractSyntaxTreeNode.IsCamlLikePattern(this.Children[1].Value))
					{
						this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
						return true;
					}
					this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
					return false;
				}
				else if (camlFunction == AbstractSyntaxTreeNode.AstCamlFunction.In)
				{
					if (this.Children == null || this.Children.Length < 2 || this.Children.Length > 65 || !this.Children[0].IsCamlVariableOrPropertyNode() || this.Children[0].ValueTypeInformation == AstValueTypeInformation.Undefined)
					{
						this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
						return false;
					}
					AstValueTypeInformation valueTypeInformation = this.Children[0].ValueTypeInformation;
					for (int i = 1; i < this.Children.Length; i++)
					{
						if (this.Children[i].Operation != AbstractSyntaxTreeNode.AstOperation.Value || this.Children[i].ValueTypeInformation != valueTypeInformation)
						{
							this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
							return false;
						}
					}
					this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
					return true;
				}
				else
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in this.Children)
					{
						if (!abstractSyntaxTreeNode.IsCamlNode())
						{
							this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
							return false;
						}
						if (abstractSyntaxTreeNode.Operation == AbstractSyntaxTreeNode.AstOperation.Value)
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
					if (this.IsCamlComparisonOperatorNode())
					{
						if (num != 1 || num3 != 1 || num4 != 0 || !this.IsCamlComparison())
						{
							this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
							return false;
						}
						this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
						return true;
					}
					else
					{
						if (camlFunction != AbstractSyntaxTreeNode.AstCamlFunction.And && camlFunction != AbstractSyntaxTreeNode.AstCamlFunction.Or)
						{
							this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
							return false;
						}
						if (num2 != 0 || num3 != 0)
						{
							this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
							return false;
						}
						this.SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags.IsCamlCompatible | AbstractSyntaxTreeNode.AstIteratorFlags.IsVisitedCaml);
						return true;
					}
				}
			}
		}

		// Token: 0x06017FDE RID: 98270 RVA: 0x00912CAC File Offset: 0x00910EAC
		internal void UpdateTreeTypeInformation()
		{
			this.UpdateTreeTypeInformation(true);
		}

		// Token: 0x06017FDF RID: 98271 RVA: 0x00912CB8 File Offset: 0x00910EB8
		internal void SetVariableSystemTypeInformation(string variableName, Type systemType)
		{
			AstValueTypeInformation astTypeForSystemType = AbstractSyntaxTreeNode.GetAstTypeForSystemType(systemType);
			this.SetVariableTypeInformation(variableName, astTypeForSystemType);
		}

		// Token: 0x06017FE0 RID: 98272 RVA: 0x00912CD4 File Offset: 0x00910ED4
		internal void SetVariableTypeInformation(string variableName, AstValueTypeInformation valueTypeInformation)
		{
			if (this.VariableNames.ContainsKey(variableName))
			{
				AbstractSyntaxTreeNode[] array = (AbstractSyntaxTreeNode[])this.VariableNames[variableName];
				foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in array)
				{
					abstractSyntaxTreeNode.ValueTypeInformation = valueTypeInformation;
					abstractSyntaxTreeNode.UpdateTreeTypeInformation();
				}
				return;
			}
			ULS.SendTraceTag(129057U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.SetVariableTypeInformation: Trying to set value to variable ({0}) that is not referenced by this tree.", new object[] { variableName });
		}

		// Token: 0x06017FE1 RID: 98273 RVA: 0x00912D48 File Offset: 0x00910F48
		internal void OnlyInsertChild(int index, AbstractSyntaxTreeNode child)
		{
			this.m_subNodes[index] = child;
			child.m_parent = this;
			child.ChildIndex = index;
		}

		// Token: 0x06017FE2 RID: 98274 RVA: 0x00912D61 File Offset: 0x00910F61
		internal void ReplaceWithName(string name)
		{
			this.SetName(name);
			this.m_subNodes = new AbstractSyntaxTreeNode[0];
			if (this.m_variableNames != null)
			{
				this.MarkChanged(AbstractSyntaxTreeNode.AstChangeFlags.VariableNamesDirty);
			}
		}

		// Token: 0x06017FE3 RID: 98275 RVA: 0x00912D88 File Offset: 0x00910F88
		internal void ReplaceWithValue(object newValue)
		{
			AstValueTypeInformation astTypeForSystemType = AbstractSyntaxTreeNode.GetAstTypeForSystemType((newValue == null) ? null : newValue.GetType());
			this.m_operation = AbstractSyntaxTreeNode.AstOperation.Value;
			this.m_value = newValue;
			this.m_subNodes = new AbstractSyntaxTreeNode[0];
			if (astTypeForSystemType != this.ValueTypeInformation)
			{
				this.m_valueTypeInformation = astTypeForSystemType;
				this.UpdateTreeTypeInformation();
			}
			if (this.m_variableNames != null)
			{
				this.MarkChanged(AbstractSyntaxTreeNode.AstChangeFlags.VariableNamesDirty);
			}
		}

		// Token: 0x06017FE4 RID: 98276 RVA: 0x00912DE8 File Offset: 0x00910FE8
		internal void ReplaceWithNode(AbstractSyntaxTreeNode replace)
		{
			bool flag = false;
			this.m_operation = replace.m_operation;
			this.m_subNodes = replace.m_subNodes;
			replace.m_subNodes = new AbstractSyntaxTreeNode[0];
			this.m_value = replace.m_value;
			if (this.m_valueTypeInformation != replace.m_valueTypeInformation)
			{
				flag = true;
				this.m_valueTypeInformation = replace.m_valueTypeInformation;
			}
			replace.m_value = null;
			if (this.m_subNodes != null)
			{
				foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in this.m_subNodes)
				{
					abstractSyntaxTreeNode.m_parent = this;
				}
			}
			if (flag)
			{
				this.UpdateTreeTypeInformation();
			}
			this.MarkChanged(AbstractSyntaxTreeNode.AstChangeFlags.VariableNamesDirty);
		}

		// Token: 0x06017FE5 RID: 98277 RVA: 0x00912E84 File Offset: 0x00911084
		internal void InsertChild(int index, AbstractSyntaxTreeNode child, IAbstractSyntaxTreeIndexer indexer)
		{
			if (index < -1)
			{
				ULS.SendTraceTag(129058U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.InsertChild: The index ({0}) provided  is not valid.", new object[] { index });
				throw new AbstractSyntaxTreeException(AbstractSyntaxTreeException.MessageId.InsertChildWrongIndex, index.ToString(CultureInfo.InvariantCulture));
			}
			if (index == -1)
			{
				if (this.m_subNodes == null)
				{
					index = 0;
				}
				else
				{
					index = this.m_subNodes.Length;
				}
			}
			if (this.m_subNodes == null)
			{
				this.m_subNodes = new AbstractSyntaxTreeNode[index + 1];
			}
			else
			{
				AbstractSyntaxTreeNode[] array = new AbstractSyntaxTreeNode[this.m_subNodes.Length + 1];
				int i;
				for (i = 0; i < index; i++)
				{
					array[i] = this.m_subNodes[i];
				}
				while (i < this.m_subNodes.Length)
				{
					array[i + 1] = this.m_subNodes[i];
					array[i + 1].ChildIndex = i + 1;
					i++;
				}
				this.m_subNodes = array;
			}
			this.OnlyInsertChild(index, child);
			child.Reindex(indexer);
			this.MarkChanged(AbstractSyntaxTreeNode.AstChangeFlags.AddChild);
		}

		// Token: 0x06017FE6 RID: 98278 RVA: 0x00912F74 File Offset: 0x00911174
		internal void RemoveChild(int index)
		{
			AbstractSyntaxTreeNode abstractSyntaxTreeNode = this.m_subNodes[index];
			abstractSyntaxTreeNode.ChildIndex = -1;
			abstractSyntaxTreeNode.m_parent = null;
			if (this.m_subNodes.Length == 1)
			{
				this.m_subNodes = new AbstractSyntaxTreeNode[0];
			}
			else
			{
				AbstractSyntaxTreeNode[] array = new AbstractSyntaxTreeNode[this.m_subNodes.Length - 1];
				int i;
				for (i = 0; i < index; i++)
				{
					array[i] = this.m_subNodes[i];
				}
				for (i++; i < this.m_subNodes.Length; i++)
				{
					array[i - 1] = this.m_subNodes[i];
					array[i - 1].ChildIndex = i - 1;
				}
				this.m_subNodes = array;
			}
			this.MarkChanged(AbstractSyntaxTreeNode.AstChangeFlags.RemoveChild | ((abstractSyntaxTreeNode.m_variableNames != null) ? AbstractSyntaxTreeNode.AstChangeFlags.VariableNamesDirty : AbstractSyntaxTreeNode.AstChangeFlags.None));
		}

		// Token: 0x06017FE7 RID: 98279 RVA: 0x00913022 File Offset: 0x00911222
		internal void RemoveFromParent()
		{
			if (this.Parent != null)
			{
				this.Parent.RemoveChild(this.ChildIndex);
			}
		}

		// Token: 0x06017FE8 RID: 98280 RVA: 0x0091303D File Offset: 0x0091123D
		internal AbstractSyntaxTreeNode Clone(IAbstractSyntaxTreeIndexer indexer)
		{
			return new AbstractSyntaxTreeNode(this, indexer, true);
		}

		// Token: 0x06017FE9 RID: 98281 RVA: 0x00913047 File Offset: 0x00911247
		internal bool HasOperation(string operationName)
		{
			return this.GetNodeWithOperation(operationName) != null;
		}

		// Token: 0x06017FEA RID: 98282 RVA: 0x00913058 File Offset: 0x00911258
		internal AbstractSyntaxTreeNode GetNodeWithOperation(string operationName)
		{
			if (this.Operation == AbstractSyntaxTreeNode.AstOperation.Function)
			{
				string text = (string)this.Value;
				if (text.Equals(operationName, StringComparison.OrdinalIgnoreCase))
				{
					return this;
				}
			}
			if (this.m_subNodes == null)
			{
				return null;
			}
			foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in this.m_subNodes)
			{
				AbstractSyntaxTreeNode nodeWithOperation = abstractSyntaxTreeNode.GetNodeWithOperation(operationName);
				if (nodeWithOperation != null)
				{
					return nodeWithOperation;
				}
			}
			return null;
		}

		// Token: 0x06017FEB RID: 98283 RVA: 0x009130C4 File Offset: 0x009112C4
		internal void SetIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags newFlag)
		{
			this.m_iteratorFlags |= newFlag;
		}

		// Token: 0x06017FEC RID: 98284 RVA: 0x009130D4 File Offset: 0x009112D4
		internal void ClearIteratorFlags(AbstractSyntaxTreeNode.AstIteratorFlags newFlag)
		{
			this.m_iteratorFlags &= ~newFlag;
		}

		// Token: 0x06017FED RID: 98285 RVA: 0x009130E5 File Offset: 0x009112E5
		internal bool IsSetIteratorFlag(AbstractSyntaxTreeNode.AstIteratorFlags flag)
		{
			return (flag & this.IteratorFlags) != AbstractSyntaxTreeNode.AstIteratorFlags.None;
		}

		// Token: 0x06017FEE RID: 98286 RVA: 0x009130F8 File Offset: 0x009112F8
		private static CalcAstEvaluateType GetResultType(object result, string expression)
		{
			if (result == null)
			{
				return CalcAstEvaluateType.Null;
			}
			Type type = result.GetType();
			CalcAstEvaluateType calcAstEvaluateType;
			if (typeof(double) == type)
			{
				calcAstEvaluateType = CalcAstEvaluateType.Double;
			}
			else if (typeof(string) == type)
			{
				calcAstEvaluateType = CalcAstEvaluateType.String;
			}
			else if (typeof(bool) == type)
			{
				calcAstEvaluateType = CalcAstEvaluateType.Boolean;
			}
			else if (typeof(int) == type)
			{
				calcAstEvaluateType = CalcAstEvaluateType.Integer;
			}
			else if (typeof(DateTime) == type)
			{
				calcAstEvaluateType = CalcAstEvaluateType.DateTime;
			}
			else if (typeof(AbstractSyntaxTreeInternalError) == type)
			{
				calcAstEvaluateType = CalcAstEvaluateType.CalcAstError;
			}
			else
			{
				ULS.SendTraceTag(129059U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.EvaluateExpression: Unknown type ({0}), coercing evaluated expression: {1} to double. There is no error and no result.", new object[]
				{
					type,
					(expression == null) ? "cached" : expression
				});
				calcAstEvaluateType = CalcAstEvaluateType.Double;
			}
			return calcAstEvaluateType;
		}

		// Token: 0x06017FEF RID: 98287 RVA: 0x009131D0 File Offset: 0x009113D0
		private static AstValueTypeInformation GetAstTypeForSystemType(Type systemType)
		{
			AstValueTypeInformation astValueTypeInformation;
			if (systemType == null)
			{
				astValueTypeInformation = AstValueTypeInformation.Error;
			}
			else if (systemType == typeof(double))
			{
				astValueTypeInformation = AstValueTypeInformation.Number;
			}
			else if (systemType == typeof(int))
			{
				astValueTypeInformation = AstValueTypeInformation.Number;
			}
			else if (systemType == typeof(string))
			{
				astValueTypeInformation = AstValueTypeInformation.String;
			}
			else if (systemType == typeof(bool))
			{
				astValueTypeInformation = AstValueTypeInformation.Boolean;
			}
			else if (systemType == typeof(Exception) || systemType == typeof(AbstractSyntaxTreeInternalError))
			{
				astValueTypeInformation = AstValueTypeInformation.Error;
			}
			else if (systemType == typeof(DateTime))
			{
				astValueTypeInformation = AstValueTypeInformation.Date;
			}
			else
			{
				if (!(systemType == typeof(object)))
				{
					throw new ArgumentException("Unsupported object type", "systemType");
				}
				astValueTypeInformation = AstValueTypeInformation.Undefined;
			}
			return astValueTypeInformation;
		}

		// Token: 0x06017FF0 RID: 98288 RVA: 0x009132B4 File Offset: 0x009114B4
		private static void MergeVariableNames(Hashtable hashtable, Hashtable addTable)
		{
			foreach (object obj in addTable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (hashtable.ContainsKey(dictionaryEntry.Key))
				{
					AbstractSyntaxTreeNode[] array = (AbstractSyntaxTreeNode[])hashtable[dictionaryEntry.Key];
					AbstractSyntaxTreeNode[] array2 = (AbstractSyntaxTreeNode[])dictionaryEntry.Value;
					AbstractSyntaxTreeNode[] array3 = new AbstractSyntaxTreeNode[array.Length + array2.Length];
					array.CopyTo(array3, 0);
					array2.CopyTo(array3, array.Length);
					hashtable[dictionaryEntry.Key] = array3;
				}
				else
				{
					hashtable.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
		}

		// Token: 0x06017FF1 RID: 98289 RVA: 0x00913380 File Offset: 0x00911580
		private static bool EvaluateExpression(AbstractSyntaxTreeCallback callBack, int lcidDataLocale, int lcidCollationLocale, string expression, out CalcAstEvaluateType type, out object result)
		{
			AbstractSyntaxTreeInternalError abstractSyntaxTreeInternalError = null;
			try
			{
				ULS.SendTraceTag(129090U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpression: Evaluating expression: {0}.", new object[] { expression });
				if (!AbstractSyntaxTreeNode.EvaluateExpression(expression, lcidDataLocale, lcidCollationLocale, callBack))
				{
					if (callBack.FailReason != CalcAstErrorCodes.Ok)
					{
						abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition);
					}
					else
					{
						abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(CalcAstErrorCodes.Other, -2);
					}
					ULS.SendTraceTag(129092U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Error (error code {0}, at position {1}) during expression ({2}) evaluation.", new object[] { abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position, expression });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(129093U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during expression ({0}) evaluation, exception: {1}.", new object[] { expression, ex });
				if (callBack.FailReason != CalcAstErrorCodes.Ok)
				{
					abstractSyntaxTreeInternalError = new AbstractSyntaxTreeInternalError(callBack.FailReason, callBack.FailedPosition);
					ULS.SendTraceTag(129094U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "AbstractSyntaxTreeNode.EvaluateExpression: Exception during expression ({0}) evaluation, reporting error instead (reason {1}, at position {2}) .", new object[] { expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
				}
				if (abstractSyntaxTreeInternalError == null)
				{
					throw;
				}
			}
			if (callBack.ExceptionDuringMarshaling != null)
			{
				ULS.SendTraceTag(129095U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.EvaluateExpression: Marshaling exception during expression ({0}) evaluation, exception: {1}.", new object[] { expression, callBack.ExceptionDuringMarshaling });
				throw callBack.ExceptionDuringMarshaling;
			}
			if (callBack.PropertyValueException != null && callBack.RethrowPropertyFunctionValueException)
			{
				throw callBack.PropertyValueException;
			}
			if (callBack.EvaluationException != null && callBack.RethrowPropertyFunctionValueException)
			{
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
				ULS.SendTraceTag(129099U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Medium, "AbstractSyntaxTreeNode.EvaluateExpression: Failed to evaluate expression: {0} with error (error code {1}, at position {2}).", new object[] { expression, abstractSyntaxTreeInternalError.ErrorCode, abstractSyntaxTreeInternalError.Position });
				return abstractSyntaxTreeInternalError.IsEvaluationResult();
			}
			else
			{
				result = callBack.EvaluationResult;
				if (result == null)
				{
					ULS.SendTraceTag(129100U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.High, "AbstractSyntaxTreeNode.EvaluateExpression: Failed to evaluate expression: {0}. There is no error and no result.", new object[] { expression });
					type = CalcAstEvaluateType.CalcAstError;
					result = ErrorType.Unexpected;
					return false;
				}
				type = AbstractSyntaxTreeNode.GetResultType(result, expression);
				ULS.SendTraceTag(129102U, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.VerboseEx, "AbstractSyntaxTreeNode.EvaluateExpression: Succeeded evaluating expression: {0}.", new object[] { expression });
				return true;
			}
		}

		// Token: 0x06017FF2 RID: 98290 RVA: 0x0091361C File Offset: 0x0091181C
		private void UpdateTreeTypeInformation(bool forceUpdateParent)
		{
			if (this.ValueTypeInformation == AstValueTypeInformation.Undefined)
			{
				return;
			}
			AstValueTypeInformation valueTypeInformation = this.ValueTypeInformation;
			AbstractSyntaxTreeNode.AstOperation operation = this.Operation;
			if (operation <= AbstractSyntaxTreeNode.AstOperation.Variable)
			{
				switch (operation)
				{
				case AbstractSyntaxTreeNode.AstOperation.Nil:
				case (AbstractSyntaxTreeNode.AstOperation)6:
				case (AbstractSyntaxTreeNode.AstOperation)10:
				case (AbstractSyntaxTreeNode.AstOperation)11:
				case (AbstractSyntaxTreeNode.AstOperation)12:
				case (AbstractSyntaxTreeNode.AstOperation)13:
				case (AbstractSyntaxTreeNode.AstOperation)14:
				case (AbstractSyntaxTreeNode.AstOperation)15:
					break;
				case AbstractSyntaxTreeNode.AstOperation.UnaryMinus:
					this.ValueTypeInformation = AstValueTypeInformation.Number;
					break;
				case AbstractSyntaxTreeNode.AstOperation.Add:
				case AbstractSyntaxTreeNode.AstOperation.Sub:
				case AbstractSyntaxTreeNode.AstOperation.Mul:
					this.ValueTypeInformation = AstValueTypeInformation.Number;
					if (this.Children.Length > 1)
					{
						if (this.Children[0].ValueTypeInformation == AstValueTypeInformation.Error || this.Children[1].ValueTypeInformation == AstValueTypeInformation.Error)
						{
							this.ValueTypeInformation = AstValueTypeInformation.Error;
						}
						else if ((this.Children[0].ValueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined && (this.Children[1].ValueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined)
						{
							this.ValueTypeInformation = AstValueTypeInformation.Date;
						}
						else if ((this.Children[0].ValueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined && (this.Children[1].ValueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined)
						{
							this.ValueTypeInformation = AstValueTypeInformation.Date;
						}
						if ((this.Children[0].ValueTypeInformation | (AstValueTypeInformation)17) != (AstValueTypeInformation)17 || (this.Children[1].ValueTypeInformation | (AstValueTypeInformation)17) != (AstValueTypeInformation)17)
						{
							this.ValueTypeInformation |= AstValueTypeInformation.Error;
							if (this.ValueTypeInformation != AstValueTypeInformation.Error)
							{
								this.ValueTypeInformation |= AstValueTypeInformation.MultipleTypes;
							}
						}
					}
					break;
				case AbstractSyntaxTreeNode.AstOperation.Div:
					this.ValueTypeInformation = AstValueTypeInformation.Number;
					if (this.Children.Length > 1)
					{
						if (this.Children[0].ValueTypeInformation == AstValueTypeInformation.Error || this.Children[1].ValueTypeInformation == AstValueTypeInformation.Error)
						{
							this.ValueTypeInformation = AstValueTypeInformation.Error;
						}
						else if ((this.Children[0].ValueTypeInformation & AstValueTypeInformation.Date) != AstValueTypeInformation.Undefined && (this.Children[1].ValueTypeInformation & AstValueTypeInformation.Number) != AstValueTypeInformation.Undefined)
						{
							this.ValueTypeInformation = AstValueTypeInformation.Date;
						}
					}
					break;
				case AbstractSyntaxTreeNode.AstOperation.Power:
					this.ValueTypeInformation = AstValueTypeInformation.Number;
					if (this.Children.Length > 1 && (this.Children[0].ValueTypeInformation == AstValueTypeInformation.Error || this.Children[1].ValueTypeInformation == AstValueTypeInformation.Error))
					{
						this.ValueTypeInformation = AstValueTypeInformation.Error;
					}
					break;
				case AbstractSyntaxTreeNode.AstOperation.LT:
				case AbstractSyntaxTreeNode.AstOperation.LE:
				case AbstractSyntaxTreeNode.AstOperation.EQ:
				case AbstractSyntaxTreeNode.AstOperation.GE:
				case AbstractSyntaxTreeNode.AstOperation.GT:
				case AbstractSyntaxTreeNode.AstOperation.NE:
					this.ValueTypeInformation = AstValueTypeInformation.Boolean;
					if (this.Children.Length > 1 && (this.Children[0].ValueTypeInformation == AstValueTypeInformation.Error || this.Children[1].ValueTypeInformation == AstValueTypeInformation.Error))
					{
						this.ValueTypeInformation = AstValueTypeInformation.Error;
					}
					break;
				case AbstractSyntaxTreeNode.AstOperation.Concat:
					this.ValueTypeInformation = AstValueTypeInformation.String;
					break;
				case AbstractSyntaxTreeNode.AstOperation.Percent:
					this.ValueTypeInformation = AstValueTypeInformation.Number;
					break;
				default:
					if (operation != AbstractSyntaxTreeNode.AstOperation.Variable)
					{
					}
					break;
				}
			}
			else
			{
				switch (operation)
				{
				case AbstractSyntaxTreeNode.AstOperation.Function:
					this.UpdateFunctionTypeInformation();
					break;
				case AbstractSyntaxTreeNode.AstOperation.Property:
					break;
				default:
					switch (operation)
					{
					case AbstractSyntaxTreeNode.AstOperation.Error:
						this.ValueTypeInformation = AstValueTypeInformation.Error;
						break;
					}
					break;
				}
			}
			if (this.Parent != null && (forceUpdateParent || valueTypeInformation != this.ValueTypeInformation))
			{
				this.Parent.UpdateTreeTypeInformation(false);
			}
		}

		// Token: 0x06017FF3 RID: 98291 RVA: 0x00913908 File Offset: 0x00911B08
		private bool IsCamlComparison()
		{
			if (this.Children.Length != 2)
			{
				return false;
			}
			AstValueTypeInformation valueTypeInformation = this.Children[0].ValueTypeInformation;
			AstValueTypeInformation valueTypeInformation2 = this.Children[1].ValueTypeInformation;
			AstValueTypeInformation astValueTypeInformation = valueTypeInformation;
			switch (astValueTypeInformation)
			{
			case AstValueTypeInformation.Number:
				break;
			case AstValueTypeInformation.String:
			case AstValueTypeInformation.Boolean:
				return valueTypeInformation == valueTypeInformation2;
			case (AstValueTypeInformation)3:
				return false;
			default:
				if (astValueTypeInformation != AstValueTypeInformation.Date)
				{
					return false;
				}
				break;
			}
			return valueTypeInformation2 == AstValueTypeInformation.Number || valueTypeInformation2 == AstValueTypeInformation.Date;
		}

		// Token: 0x06017FF4 RID: 98292 RVA: 0x00913975 File Offset: 0x00911B75
		private bool IsCamlLeafNode()
		{
			return this.Operation == AbstractSyntaxTreeNode.AstOperation.Value || this.IsCamlVariableOrPropertyNode();
		}

		// Token: 0x06017FF5 RID: 98293 RVA: 0x00913989 File Offset: 0x00911B89
		private bool IsCamlVariableOrPropertyNode()
		{
			return this.Operation == AbstractSyntaxTreeNode.AstOperation.Variable || this.Operation == AbstractSyntaxTreeNode.AstOperation.Property;
		}

		// Token: 0x06017FF6 RID: 98294 RVA: 0x009139A1 File Offset: 0x00911BA1
		private bool IsCamlComparisonOperatorNode()
		{
			return this.Operation == AbstractSyntaxTreeNode.AstOperation.EQ || this.Operation == AbstractSyntaxTreeNode.AstOperation.LT || this.Operation == AbstractSyntaxTreeNode.AstOperation.GT || this.Operation == AbstractSyntaxTreeNode.AstOperation.GE || this.Operation == AbstractSyntaxTreeNode.AstOperation.LE || this.Operation == AbstractSyntaxTreeNode.AstOperation.NE;
		}

		// Token: 0x06017FF7 RID: 98295 RVA: 0x009139E0 File Offset: 0x00911BE0
		private bool IsCamlNotChildNode()
		{
			return (this.IsCamlVariableOrPropertyNode() && this.ValueTypeInformation == AstValueTypeInformation.Boolean) || this.GetCamlFunction() == AbstractSyntaxTreeNode.AstCamlFunction.IsNull || this.IsCamlComparisonOperatorNode();
		}

		// Token: 0x06017FF8 RID: 98296 RVA: 0x00913A0C File Offset: 0x00911C0C
		private void UpdateFunctionTypeInformation()
		{
			string text = this.Value as string;
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (text.Equals("IF", StringComparison.OrdinalIgnoreCase) && this.Children.Length > 2)
			{
				this.ValueTypeInformation = this.Children[1].ValueTypeInformation | this.Children[2].ValueTypeInformation;
				if (this.Children[1].ValueTypeInformation != this.Children[2].ValueTypeInformation)
				{
					this.ValueTypeInformation |= AstValueTypeInformation.MultipleTypes;
				}
			}
		}

		// Token: 0x06017FF9 RID: 98297 RVA: 0x00913A98 File Offset: 0x00911C98
		private void MarkChanged(AbstractSyntaxTreeNode.AstChangeFlags changeFlags)
		{
			if (this.Parent != null)
			{
				this.Parent.MarkChanged(changeFlags);
			}
			if ((changeFlags & AbstractSyntaxTreeNode.AstChangeFlags.VariableNamesDirty) != AbstractSyntaxTreeNode.AstChangeFlags.None)
			{
				this.m_variableNames = null;
			}
			if ((changeFlags & AbstractSyntaxTreeNode.AstChangeFlags.AddChild) != AbstractSyntaxTreeNode.AstChangeFlags.None)
			{
				this.m_variableNames = null;
				this.IteratorFlags = AbstractSyntaxTreeNode.AstIteratorFlags.None;
			}
			if ((changeFlags & AbstractSyntaxTreeNode.AstChangeFlags.RemoveChild) != AbstractSyntaxTreeNode.AstChangeFlags.None)
			{
				this.m_variableNames = null;
				this.IteratorFlags = AbstractSyntaxTreeNode.AstIteratorFlags.None;
			}
		}

		// Token: 0x06017FFA RID: 98298 RVA: 0x00913AED File Offset: 0x00911CED
		private void SetId(IAbstractSyntaxTreeIndexer indexer)
		{
			if (indexer != null)
			{
				this.m_id = indexer.Next();
			}
		}

		// Token: 0x06017FFB RID: 98299 RVA: 0x00913B00 File Offset: 0x00911D00
		private void Reindex(IAbstractSyntaxTreeIndexer indexer)
		{
			if (indexer == null)
			{
				return;
			}
			this.SetId(indexer);
			if (this.m_subNodes != null)
			{
				foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in this.m_subNodes)
				{
					abstractSyntaxTreeNode.Reindex(indexer);
				}
			}
		}

		// Token: 0x06017FFC RID: 98300 RVA: 0x00913B40 File Offset: 0x00911D40
		private Hashtable ComputeVariableNames(bool originalNames)
		{
			Hashtable hashtable = new Hashtable();
			AbstractSyntaxTreeNode.AstOperation operation = this.Operation;
			if (operation != AbstractSyntaxTreeNode.AstOperation.Variable)
			{
				switch (operation)
				{
				case AbstractSyntaxTreeNode.AstOperation.Function:
					if (this.m_subNodes != null)
					{
						foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode in this.m_subNodes)
						{
							AbstractSyntaxTreeNode.MergeVariableNames(hashtable, originalNames ? abstractSyntaxTreeNode.OriginalNames : abstractSyntaxTreeNode.VariableNames);
						}
						return hashtable;
					}
					return hashtable;
				case AbstractSyntaxTreeNode.AstOperation.Property:
					break;
				default:
					if (this.m_subNodes != null)
					{
						foreach (AbstractSyntaxTreeNode abstractSyntaxTreeNode2 in this.m_subNodes)
						{
							AbstractSyntaxTreeNode.MergeVariableNames(hashtable, originalNames ? abstractSyntaxTreeNode2.OriginalNames : abstractSyntaxTreeNode2.VariableNames);
						}
						return hashtable;
					}
					return hashtable;
				}
			}
			AbstractSyntaxTreeNode[] array = new AbstractSyntaxTreeNode[] { this };
			hashtable.Add(originalNames ? this.m_originalName : this.Value, array);
			return hashtable;
		}

		// Token: 0x06017FFD RID: 98301 RVA: 0x00913C20 File Offset: 0x00911E20
		private void SetFunctionName(string name)
		{
			this.m_value = name;
		}

		// Token: 0x06017FFE RID: 98302 RVA: 0x00913C2C File Offset: 0x00911E2C
		private void SetName(string name)
		{
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			bool flag = false;
			bool flag2 = false;
			AbstractSyntaxTreeNode.ProcessName(name, stringBuilder, null, true, out flag, out flag2);
			string text;
			if (flag2)
			{
				text = stringBuilder.ToString();
			}
			else
			{
				text = name;
			}
			this.m_operation = (flag ? AbstractSyntaxTreeNode.AstOperation.Property : AbstractSyntaxTreeNode.AstOperation.Variable);
			this.m_value = text;
			this.m_originalName = name;
		}

		// Token: 0x0400F426 RID: 62502
		internal const int LanguageNeutralLocale = 1033;

		// Token: 0x0400F427 RID: 62503
		internal const char CamlLikeSeparator = '*';

		// Token: 0x0400F428 RID: 62504
		internal const int SqlInRequiredArgumentCount = 2;

		// Token: 0x0400F429 RID: 62505
		internal const int SqlInOptionalArgumentCount = 63;

		// Token: 0x0400F42A RID: 62506
		internal static char[] InvalidCamlLikeChars = new char[] { '?', '#', '[', ']', '!' };

		// Token: 0x0400F42B RID: 62507
		private ulong m_id;

		// Token: 0x0400F42C RID: 62508
		private AbstractSyntaxTreeNode m_parent;

		// Token: 0x0400F42D RID: 62509
		private AbstractSyntaxTreeNode.AstOperation m_operation;

		// Token: 0x0400F42E RID: 62510
		private object m_value;

		// Token: 0x0400F42F RID: 62511
		private AstValueTypeInformation m_valueTypeInformation;

		// Token: 0x0400F430 RID: 62512
		private AstFunctionTypeInformation m_functionTypeInformation;

		// Token: 0x0400F431 RID: 62513
		private string m_originalName;

		// Token: 0x0400F432 RID: 62514
		private int m_childIndex = -1;

		// Token: 0x0400F433 RID: 62515
		private AbstractSyntaxTreeNode[] m_subNodes;

		// Token: 0x0400F434 RID: 62516
		private AbstractSyntaxTreeNode.AstIteratorFlags m_iteratorFlags;

		// Token: 0x0400F435 RID: 62517
		private Hashtable m_variableNames;

		// Token: 0x0400F436 RID: 62518
		private Hashtable m_originalNames;

		// Token: 0x020026E9 RID: 9961
		[Flags]
		internal enum AstIteratorFlags
		{
			// Token: 0x0400F438 RID: 62520
			None = 0,
			// Token: 0x0400F439 RID: 62521
			IsCamlCompatible = 1,
			// Token: 0x0400F43A RID: 62522
			big02 = 2,
			// Token: 0x0400F43B RID: 62523
			bit03 = 4,
			// Token: 0x0400F43C RID: 62524
			IsVisitedCaml = 8,
			// Token: 0x0400F43D RID: 62525
			bit04 = 16,
			// Token: 0x0400F43E RID: 62526
			bit05 = 32,
			// Token: 0x0400F43F RID: 62527
			bit06 = 64,
			// Token: 0x0400F440 RID: 62528
			bit07 = 128,
			// Token: 0x0400F441 RID: 62529
			bit08 = 256,
			// Token: 0x0400F442 RID: 62530
			bit09 = 512,
			// Token: 0x0400F443 RID: 62531
			bit10 = 1024,
			// Token: 0x0400F444 RID: 62532
			bit11 = 2048,
			// Token: 0x0400F445 RID: 62533
			bit12 = 4096,
			// Token: 0x0400F446 RID: 62534
			bit13 = 8192,
			// Token: 0x0400F447 RID: 62535
			bit14 = 16384,
			// Token: 0x0400F448 RID: 62536
			bit15 = 32768
		}

		// Token: 0x020026EA RID: 9962
		[Flags]
		internal enum AstCamlFunction
		{
			// Token: 0x0400F44A RID: 62538
			None = 0,
			// Token: 0x0400F44B RID: 62539
			And = 1,
			// Token: 0x0400F44C RID: 62540
			Or = 2,
			// Token: 0x0400F44D RID: 62541
			LT = 4,
			// Token: 0x0400F44E RID: 62542
			LE = 8,
			// Token: 0x0400F44F RID: 62543
			EQ = 16,
			// Token: 0x0400F450 RID: 62544
			NE = 32,
			// Token: 0x0400F451 RID: 62545
			GE = 64,
			// Token: 0x0400F452 RID: 62546
			GT = 128,
			// Token: 0x0400F453 RID: 62547
			IsNull = 256,
			// Token: 0x0400F454 RID: 62548
			IsNotNull = 512,
			// Token: 0x0400F455 RID: 62549
			bit11 = 1024,
			// Token: 0x0400F456 RID: 62550
			Like = 2048,
			// Token: 0x0400F457 RID: 62551
			bit12 = 4096,
			// Token: 0x0400F458 RID: 62552
			bit13 = 8192,
			// Token: 0x0400F459 RID: 62553
			bit14 = 16384,
			// Token: 0x0400F45A RID: 62554
			bit15 = 32768,
			// Token: 0x0400F45B RID: 62555
			In = 65536,
			// Token: 0x0400F45C RID: 62556
			Not = 131072
		}

		// Token: 0x020026EB RID: 9963
		internal enum AstOperation
		{
			// Token: 0x0400F45E RID: 62558
			Nil,
			// Token: 0x0400F45F RID: 62559
			UnaryMinus,
			// Token: 0x0400F460 RID: 62560
			Add,
			// Token: 0x0400F461 RID: 62561
			Sub,
			// Token: 0x0400F462 RID: 62562
			Mul,
			// Token: 0x0400F463 RID: 62563
			Div,
			// Token: 0x0400F464 RID: 62564
			Power = 7,
			// Token: 0x0400F465 RID: 62565
			LT,
			// Token: 0x0400F466 RID: 62566
			LE,
			// Token: 0x0400F467 RID: 62567
			EQ = 16,
			// Token: 0x0400F468 RID: 62568
			GE,
			// Token: 0x0400F469 RID: 62569
			GT,
			// Token: 0x0400F46A RID: 62570
			NE,
			// Token: 0x0400F46B RID: 62571
			Concat,
			// Token: 0x0400F46C RID: 62572
			Percent,
			// Token: 0x0400F46D RID: 62573
			Variable = 48,
			// Token: 0x0400F46E RID: 62574
			Function = 64,
			// Token: 0x0400F46F RID: 62575
			Property,
			// Token: 0x0400F470 RID: 62576
			Value = 80,
			// Token: 0x0400F471 RID: 62577
			Error
		}

		// Token: 0x020026EC RID: 9964
		[Flags]
		private enum AstChangeFlags
		{
			// Token: 0x0400F473 RID: 62579
			None = 0,
			// Token: 0x0400F474 RID: 62580
			VariableNamesDirty = 1,
			// Token: 0x0400F475 RID: 62581
			AddChild = 2,
			// Token: 0x0400F476 RID: 62582
			RemoveChild = 4,
			// Token: 0x0400F477 RID: 62583
			ChangedNode = 8
		}
	}
}
