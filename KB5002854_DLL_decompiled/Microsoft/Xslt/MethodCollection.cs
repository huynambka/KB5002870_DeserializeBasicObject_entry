using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint;

namespace Microsoft.Xslt;

[Serializable]
internal class MethodCollection : ISerializable, IDeserializationCallback
{
	private class MethodDescription
	{
		private const int SOProtectionSize = 5;

		private string name;

		private int returnTypeToken;

		private int[] paramTypeTokens;

		private int[] localTypeTokens;

		private BitArray localPinFlags;

		private bool initLocals;

		private int maxStackSize;

		private byte[] ilCode;

		private byte[] ehTable;

		private int[] fixup;

		public string Name => name;

		public int ILSize => ilCode.Length;

		public MethodDescription(MethodInfo methInfo, MethodCollection methodColl)
		{
			if (methInfo == null)
			{
				throw new ArgumentNullException();
			}
			if (!methInfo.IsStatic)
			{
				throw new InvalidOperationException(SPResource.GetString("ExpectStaticMethod"));
			}
			if (methInfo.IsGenericMethod)
			{
				throw new NotSupportedException(SPResource.GetString("ExpectNonGenericMethod"));
			}
			if (methInfo.CallingConvention == CallingConventions.VarArgs)
			{
				throw new NotSupportedException(SPResource.GetString("CallConventionNotSupported"));
			}
			MethodBody methodBody = methInfo.GetMethodBody();
			if (methodBody == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ExpectMethodBody"));
			}
			name = methInfo.Name;
			returnTypeToken = methodColl.GetTokenFor(methInfo.ReturnType);
			paramTypeTokens = GetParameterTypes(methInfo, methodColl);
			localTypeTokens = GetLocalVariables(methodBody, methodColl, out localPinFlags);
			initLocals = methodBody.InitLocals;
			maxStackSize = methodBody.MaxStackSize;
			ilCode = methodBody.GetILAsByteArray();
			ehTable = GetExceptions(methodBody, methodColl, out var ehFixup);
			fixup = GetFixupTable(ilCode, ehFixup, new TokenResolver(methInfo), methodColl);
		}

		private static int[] GetParameterTypes(MethodInfo methInfo, MethodCollection methodColl)
		{
			ParameterInfo[] parameters = methInfo.GetParameters();
			int[] array = new int[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = methodColl.GetTokenFor(parameters[i].ParameterType);
			}
			return array;
		}

		private static int[] GetLocalVariables(MethodBody body, MethodCollection methodColl, out BitArray pinFlags)
		{
			int[] array = new int[body.LocalVariables.Count];
			bool[] array2 = new bool[body.LocalVariables.Count];
			int num = 0;
			foreach (LocalVariableInfo localVariable in body.LocalVariables)
			{
				array[num] = methodColl.GetTokenFor(localVariable.LocalType);
				array2[num] = localVariable.IsPinned;
				num++;
			}
			pinFlags = new BitArray(array2);
			return array;
		}

		private static int[] GetFixupTable(byte[] ilCode, List<int> ehFixup, ITokenResolver resolver, MethodCollection methodColl)
		{
			List<int> list = new List<int>();
			foreach (ILInstruction item in new ILReader(ilCode, resolver))
			{
				MemberInfo memberInfo = null;
				string value = null;
				switch (item.OpCode.OperandType)
				{
				case OperandType.InlineField:
					memberInfo = ((InlineFieldInstruction)item).Field;
					break;
				case OperandType.InlineMethod:
					memberInfo = ((InlineMethodInstruction)item).Method;
					break;
				case OperandType.InlineSig:
					throw new NotImplementedException(SPResource.GetString("CallInstructionNotSupported"));
				case OperandType.InlineString:
					value = ((InlineStringInstruction)item).StringLiteral;
					break;
				case OperandType.InlineTok:
					memberInfo = ((InlineTokInstruction)item).Member;
					break;
				case OperandType.InlineType:
					memberInfo = ((InlineTypeInstruction)item).Type;
					break;
				default:
					continue;
				}
				list.Add(item.Offset + item.OpCode.Size);
				list.Add((memberInfo != null) ? methodColl.GetTokenFor(memberInfo) : methodColl.GetTokenFor(value));
				OverwriteToken(ilCode, item.Offset + item.OpCode.Size, 0);
			}
			if (ehFixup != null)
			{
				list.Add(0);
				list.Add(0);
				list.AddRange(ehFixup);
			}
			return list.ToArray();
		}

		private static void WriteInt32(byte[] array, int offset, int value)
		{
			array[offset++] = (byte)value;
			array[offset++] = (byte)(value >> 8);
			array[offset++] = (byte)(value >> 16);
			array[offset] = (byte)(value >> 24);
		}

		private static byte[] GetExceptions(MethodBody body, MethodCollection methodColl, out List<int> ehFixup)
		{
			IList<ExceptionHandlingClause> exceptionHandlingClauses = body.ExceptionHandlingClauses;
			int count = exceptionHandlingClauses.Count;
			if (count == 0)
			{
				ehFixup = null;
				return null;
			}
			int num = (methodColl.ProtectAgainstSO ? 5 : 0);
			int num2;
			bool flag;
			byte[] array;
			checked
			{
				num2 = 4 + 12 * count;
				flag = num2 < 256;
				foreach (ExceptionHandlingClause item in exceptionHandlingClauses)
				{
					if (item.TryOffset + num >= 256 || item.HandlerOffset + num >= 256 || item.TryLength >= 65536 || item.HandlerLength >= 65536)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					num2 = 4 + 24 * count;
					if (num2 >> 24 != 0)
					{
						throw new OverflowException("Too many exception clauses.");
					}
				}
				array = new byte[num2];
				ehFixup = new List<int>();
			}
			array[0] = (byte)(flag ? 1u : 65u);
			WriteInt32(array, 1, num2);
			int num3 = 4;
			foreach (ExceptionHandlingClause item2 in exceptionHandlingClauses)
			{
				WriteInt32(array, num3, (int)item2.Flags);
				num3 += (flag ? 2 : 4);
				WriteInt32(array, num3, checked(item2.TryOffset + num));
				num3 += (flag ? 2 : 4);
				WriteInt32(array, num3, item2.TryLength);
				num3 += (flag ? 1 : 4);
				WriteInt32(array, num3, checked(item2.HandlerOffset + num));
				num3 += (flag ? 2 : 4);
				WriteInt32(array, num3, item2.HandlerLength);
				num3 += (flag ? 1 : 4);
				switch (item2.Flags)
				{
				case ExceptionHandlingClauseOptions.Clause:
					ehFixup.Add(num3);
					ehFixup.Add(methodColl.GetTokenFor(item2.CatchType));
					break;
				case ExceptionHandlingClauseOptions.Filter:
					WriteInt32(array, num3, checked(item2.FilterOffset + num));
					break;
				case ExceptionHandlingClauseOptions.Fault:
					throw new NotSupportedException("DynamicMethod does not support fault clauses.");
				}
				num3 += 4;
			}
			return array;
		}

		public DynamicMethod DeclareDynamicMethod(MethodCollection methodColl)
		{
			Type returnType = (Type)methodColl.ResolveToken(returnTypeToken);
			Type[] array = new Type[paramTypeTokens.Length];
			int num = 0;
			int[] array2 = paramTypeTokens;
			foreach (int token in array2)
			{
				array[num++] = (Type)methodColl.ResolveToken(token);
			}
			return new DynamicMethod(name, returnType, array, typeof(MethodDescription), skipVisibility: true);
		}

		public void DefineDynamicMethod(DynamicMethod dm, MethodCollection methodColl)
		{
			DynamicILInfo dynamicILInfo = dm.GetDynamicILInfo();
			SetLocalSignature(dynamicILInfo, localTypeTokens, localPinFlags, methodColl);
			dm.InitLocals = initLocals;
			SetCode(dynamicILInfo, fixup, ilCode, ehTable, maxStackSize, methodColl);
		}

		private static void SetLocalSignature(DynamicILInfo ilInfo, int[] localTypeTokens, BitArray localVarPinFlags, MethodCollection methodColl)
		{
			SignatureHelper localVarSigHelper = SignatureHelper.GetLocalVarSigHelper();
			int num = 0;
			foreach (int token in localTypeTokens)
			{
				localVarSigHelper.AddArgument((Type)methodColl.ResolveToken(token), localVarPinFlags[num++]);
			}
			ilInfo.SetLocalSignature(localVarSigHelper.GetSignature());
		}

		private static void SetCode(DynamicILInfo ilInfo, int[] fixup, byte[] ilCode, byte[] ehTable, int maxStackSize, MethodCollection methodColl)
		{
			int num = (methodColl.ProtectAgainstSO ? 5 : 0);
			byte[] array = new byte[checked(num + ilCode.Length)];
			Array.Copy(ilCode, 0, array, num, ilCode.Length);
			ilCode = array;
			if (ehTable != null)
			{
				byte[] array2 = new byte[ehTable.Length];
				Array.Copy(ehTable, 0, array2, 0, ehTable.Length);
				ehTable = array2;
			}
			if (methodColl.ProtectAgainstSO)
			{
				ilCode[0] = 40;
				OverwriteToken(ilCode, 1, ilInfo.GetTokenFor(typeof(NativeMethod).GetMethod("CheckForSufficientStack").MethodHandle));
			}
			int i;
			for (i = 0; i < fixup.Length; i += 2)
			{
				int num2 = fixup[i];
				if (num2 == 0)
				{
					i += 2;
					break;
				}
				object obj = methodColl.ResolveToken(fixup[i + 1]);
				MemberInfo memberInfo = obj as MemberInfo;
				int tokenFor;
				if (memberInfo != null)
				{
					if (memberInfo.MemberType == MemberTypes.TypeInfo || memberInfo.MemberType == MemberTypes.NestedType)
					{
						Type type = memberInfo as Type;
						tokenFor = ilInfo.GetTokenFor(type.TypeHandle);
					}
					else if (memberInfo.MemberType == MemberTypes.Method || memberInfo.MemberType == MemberTypes.Constructor)
					{
						DynamicMethod dynamicMethod = memberInfo as DynamicMethod;
						if (dynamicMethod != null)
						{
							tokenFor = ilInfo.GetTokenFor(dynamicMethod);
						}
						else
						{
							MethodBase methodBase = memberInfo as MethodBase;
							tokenFor = ilInfo.GetTokenFor(methodBase.MethodHandle, methodBase.DeclaringType.TypeHandle);
						}
					}
					else
					{
						if (memberInfo.MemberType != MemberTypes.Field)
						{
							throw new Exception("ResolveToken returned unexpected object type.");
						}
						FieldInfo fieldInfo = memberInfo as FieldInfo;
						tokenFor = ilInfo.GetTokenFor(fieldInfo.FieldHandle);
					}
				}
				else
				{
					if (!(obj is string literal))
					{
						throw new Exception("ResolveToken returned unexpected object type.");
					}
					tokenFor = ilInfo.GetTokenFor(literal);
				}
				OverwriteToken(ilCode, num + num2, tokenFor);
			}
			for (; i < fixup.Length; i += 2)
			{
				int offset = fixup[i];
				object obj2 = methodColl.ResolveToken(fixup[i + 1]);
				int tokenFor2 = ilInfo.GetTokenFor(((Type)obj2).TypeHandle);
				OverwriteToken(ehTable, offset, tokenFor2);
			}
			ilInfo.SetCode(ilCode, maxStackSize);
			ilInfo.SetExceptions(ehTable);
		}

		private static void OverwriteToken(byte[] ilCode, int offset, int token)
		{
			ilCode[offset++] = (byte)token;
			ilCode[offset++] = (byte)(token >> 8);
			ilCode[offset++] = (byte)(token >> 16);
			ilCode[offset] = (byte)(token >> 24);
		}

		public static bool AreIdentical(MethodDescription methA, MethodCollection methAColl, MethodDescription methB, MethodCollection methBColl, out List<int> callees)
		{
			List<int> list = null;
			callees = null;
			if (methA.ilCode.Length != methB.ilCode.Length || methA.fixup.Length != methB.fixup.Length || methA.name != methB.name || methA.paramTypeTokens.Length != methB.paramTypeTokens.Length || methA.localTypeTokens.Length != methB.localTypeTokens.Length || methA.initLocals != methB.initLocals || methA.maxStackSize != methB.maxStackSize)
			{
				return false;
			}
			int num = ((methA.ehTable != null) ? methA.ehTable.Length : 0);
			int num2 = ((methB.ehTable != null) ? methB.ehTable.Length : 0);
			if (num != num2)
			{
				return false;
			}
			for (int i = 0; i < methA.ilCode.Length; i++)
			{
				if (methA.ilCode[i] != methB.ilCode[i])
				{
					return false;
				}
			}
			for (int j = 0; j < num; j++)
			{
				if (methA.ehTable[j] != methB.ehTable[j])
				{
					return false;
				}
			}
			for (int k = 0; k < methA.fixup.Length; k += 2)
			{
				int num3 = methA.fixup[k];
				int num4 = methB.fixup[k];
				if (num3 != num4)
				{
					return false;
				}
				int num5 = methA.fixup[k + 1];
				int num6 = methB.fixup[k + 1];
				TokenType type = Token.GetType(num5);
				if (type != Token.GetType(num6))
				{
					return false;
				}
				switch (type)
				{
				case TokenType.MethodDef:
					if (num5 != num6)
					{
						return false;
					}
					if (list == null)
					{
						list = new List<int>();
					}
					list.Add(Token.GetNumber(num5));
					break;
				case TokenType.MemberRef:
					if (!methAColl.ResolveToken(num5).Equals(methBColl.ResolveToken(num6)))
					{
						return false;
					}
					break;
				case TokenType.String:
					if (methAColl.ResolveToken(num5) != methBColl.ResolveToken(num6))
					{
						return false;
					}
					break;
				default:
					throw new Exception("Unexpected token type.");
				}
			}
			if (!methAColl.ResolveToken(methA.returnTypeToken).Equals(methBColl.ResolveToken(methB.returnTypeToken)))
			{
				return false;
			}
			for (int l = 0; l < methA.paramTypeTokens.Length; l++)
			{
				if (!methAColl.ResolveToken(methA.paramTypeTokens[l]).Equals(methBColl.ResolveToken(methB.paramTypeTokens[l])))
				{
					return false;
				}
			}
			for (int m = 0; m < methA.localTypeTokens.Length; m++)
			{
				if (!methAColl.ResolveToken(methA.localTypeTokens[m]).Equals(methBColl.ResolveToken(methB.localTypeTokens[m])) || methA.localPinFlags[m] != methB.localPinFlags[m])
				{
					return false;
				}
			}
			callees = list;
			return true;
		}

		public MethodDescription(SerializationReader reader)
		{
			name = reader.ReadString();
			returnTypeToken = reader.ReadTypeToken();
			paramTypeTokens = reader.ReadTypeTokenArray();
			localTypeTokens = reader.ReadTypeTokenArray();
			localPinFlags = new BitArray(reader.ReadByteArray());
			initLocals = reader.ReadBoolean();
			maxStackSize = reader.ReadInt32Encoded();
			ilCode = reader.ReadByteArray();
			ehTable = reader.ReadByteArray();
			fixup = reader.ReadFixupArray();
		}

		public void GetObjectData(SerializationWriter writer)
		{
			writer.Write(name);
			writer.WriteTypeToken(returnTypeToken);
			writer.WriteTypeTokenArray(paramTypeTokens);
			writer.WriteTypeTokenArray(localTypeTokens);
			byte[] array = new byte[(localPinFlags.Length - 1 >> 3) + 1];
			localPinFlags.CopyTo(array, 0);
			writer.WriteByteArray(array);
			writer.Write(initLocals);
			writer.WriteInt32Encoded(maxStackSize);
			writer.WriteByteArray(ilCode);
			writer.WriteByteArray(ehTable);
			writer.WriteFixupArray(fixup);
		}
	}

	protected const int FormatSignature = 19521;

	private const string StartViewString = "<xsl:template match=\"View[";

	private const string StartRowString = "<xsl:template match=\"Row[";

	private const string TemplateType = "List/@TemplateType='";

	private const string TemplateType2 = "../../@TemplateType='";

	private const string BaseViewIDString = "@BaseViewID='";

	private const string BaseViewIDString2 = "../../@BaseViewID='";

	private const string BaseViewStyleString = "ViewStyle/@ID='";

	private const string BaseViewStyleString2 = "../../@ViewStyleID='";

	public static TraceLevel TraceLevel = TraceLevel.Off;

	public readonly bool ProtectAgainstSO = true;

	private static readonly bool ForceDynamizationOfBaseMethods = true;

	private List<MethodInfo> staticMethods;

	private DynamicMethod[] stackGuardedEntryPoints;

	private int entryPointCnt;

	private Guid guid;

	private MethodCollection baseMethodColl;

	private Dictionary<MethodInfo, int> methTokens;

	private int tokenCnt;

	private Queue<int> queue;

	private string[] methNames;

	private List<Assembly> assemblies;

	private string _baseViewID;

	private string _templateType;

	private string _viewStyleID;

	private List<MethodDescription> methDescriptions;

	private DeltaStatus[] deltaStatus;

	private Dictionary<MemberInfo, int> memberInfoToToken;

	private MemberInfo[] tokenToMemberInfo;

	private Dictionary<string, int> stringToToken;

	private string[] tokenToString;

	private DynamicMethod[] dynamicMethods;

	public Guid Guid => guid;

	public MethodCollection(MethodInfo[] entryPoints)
		: this(entryPoints, Guid.Empty, null)
	{
	}

	public MethodCollection(MethodInfo[] entryPoints, Guid guid)
		: this(entryPoints, guid, null)
	{
	}

	public MethodCollection(MethodInfo[] entryPoints, MethodCollection baseMethodColl)
		: this(entryPoints, Guid.Empty, baseMethodColl)
	{
	}

	public MethodCollection(MethodInfo[] entryPoints, Guid guid, MethodCollection baseMethodColl)
		: this(entryPoints, Guid.Empty, baseMethodColl, null, null, null)
	{
	}

	public MethodCollection(MethodInfo[] entryPoints, Guid guid, MethodCollection baseMethodColl, string baseViewID, string templateType, string viewStyleID)
	{
		_baseViewID = baseViewID;
		_templateType = templateType;
		_viewStyleID = viewStyleID;
		staticMethods = new List<MethodInfo>(entryPoints);
		this.guid = guid;
		entryPointCnt = entryPoints.Length;
		if (baseMethodColl != null)
		{
			if (baseMethodColl.guid == Guid.Empty)
			{
				throw new ArgumentException("Base method collection must have a non-empty Guid.", "baseMethodColl");
			}
			if (baseMethodColl.baseMethodColl != null)
			{
				throw new ArgumentException("Cannot use a delta-collection as a base method collection.", "baseMethodColl");
			}
			this.baseMethodColl = baseMethodColl;
			CalculateDelta(baseMethodColl, this);
		}
	}

	private bool BaseViewStyleMismatch(string expression, bool bView)
	{
		string text = (bView ? "../../@ViewStyleID='" : "ViewStyle/@ID='");
		if (!string.IsNullOrEmpty(expression) && expression.StartsWith(text) && expression.EndsWith("'", StringComparison.Ordinal))
		{
			string text2 = expression.Substring(text.Length, expression.Length - 1 - text.Length);
			if (text2 != _viewStyleID && text2.Length < 3)
			{
				return true;
			}
		}
		return false;
	}

	private bool BaseViewIDMismatch(string expression, bool bView)
	{
		string text = (bView ? "../../@BaseViewID='" : "@BaseViewID='");
		if (!string.IsNullOrEmpty(expression) && expression.StartsWith(text) && expression.EndsWith("'", StringComparison.Ordinal))
		{
			string text2 = expression.Substring(text.Length, expression.Length - 1 - text.Length);
			if (text2 != _baseViewID && text2.Length == 1)
			{
				return true;
			}
		}
		return false;
	}

	private bool ListTemplateMismatch(string expression, bool bView)
	{
		string text = (bView ? "../../@TemplateType='" : "List/@TemplateType='");
		if (!string.IsNullOrEmpty(expression) && expression.StartsWith(text) && expression.EndsWith("'", StringComparison.Ordinal))
		{
			string text2 = expression.Substring(text.Length, expression.Length - 1 - text.Length);
			if (text2 != _templateType && text2.Length == 3)
			{
				return true;
			}
		}
		return false;
	}

	private bool InCurrentView(string methodName)
	{
		if (_baseViewID == null || _templateType == null || _viewStyleID == null)
		{
			return true;
		}
		int num;
		if (methodName.StartsWith("<xsl:template match=\"View[", StringComparison.Ordinal) && (num = methodName.IndexOf(']')) > 0)
		{
			string text = methodName.Substring("<xsl:template match=\"View[".Length, num - "<xsl:template match=\"View[".Length);
			string[] array = text.Split(' ');
			if (array.Length == 1)
			{
				if (BaseViewIDMismatch(array[0], bView: false) || BaseViewStyleMismatch(array[0], bView: false))
				{
					return false;
				}
			}
			else if (array.Length == 3)
			{
				if (array[1] == "and")
				{
					if (BaseViewIDMismatch(array[0], bView: false) || ListTemplateMismatch(array[2], bView: false))
					{
						return false;
					}
				}
				else if (array[1] == "or" && BaseViewStyleMismatch(array[0], bView: false) && BaseViewStyleMismatch(array[2], bView: false))
				{
					return false;
				}
			}
			else if (array.Length == 7 && array[1] == "or" && array[3] == "or" && array[5] == "or" && BaseViewStyleMismatch(array[0], bView: false) && BaseViewStyleMismatch(array[2], bView: false) && BaseViewStyleMismatch(array[4], bView: false) && BaseViewStyleMismatch(array[6], bView: false))
			{
				return false;
			}
		}
		else if (methodName.StartsWith("<xsl:template match=\"Row[", StringComparison.Ordinal) && (num = methodName.IndexOf(']')) > 0)
		{
			string text2 = methodName.Substring("<xsl:template match=\"Row[".Length, num - "<xsl:template match=\"Row[".Length);
			string[] array2 = text2.Split(' ');
			if (array2.Length == 1)
			{
				if (BaseViewIDMismatch(array2[0], bView: true) || BaseViewStyleMismatch(array2[0], bView: true))
				{
					return false;
				}
			}
			else if (array2.Length == 3)
			{
				if (array2[1] == "and")
				{
					if (BaseViewIDMismatch(array2[0], bView: true) || ListTemplateMismatch(array2[2], bView: true))
					{
						return false;
					}
				}
				else if (array2[1] == "or" && BaseViewStyleMismatch(array2[0], bView: true) && BaseViewStyleMismatch(array2[2], bView: true))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static void CalculateDelta(MethodCollection baseColl, MethodCollection modifiedColl)
	{
		baseColl.CreateMethodDescriptions();
		modifiedColl.CreateMethodDescriptions();
		Dictionary<string, MethodDescription> dictionary = new Dictionary<string, MethodDescription>(baseColl.methDescriptions.Count);
		foreach (MethodDescription methDescription in baseColl.methDescriptions)
		{
			dictionary.Add(methDescription.Name, methDescription);
		}
		int num = 0;
		CallGraph callGraph = new CallGraph(modifiedColl.methDescriptions.Count);
		foreach (MethodDescription methDescription2 in modifiedColl.methDescriptions)
		{
			if (methDescription2 == null)
			{
				num++;
				continue;
			}
			int v = modifiedColl.methTokens[modifiedColl.staticMethods[num]];
			if (dictionary.TryGetValue(methDescription2.Name, out var value))
			{
				List<int> callees;
				bool identicalBody = MethodDescription.AreIdentical(value, baseColl, methDescription2, modifiedColl, out callees);
				callGraph.AddDependencies(v, identicalBody, callees);
			}
			else
			{
				callGraph.AddDependencies(v, identicalBody: false, null);
			}
			num++;
		}
		DeltaStatus[] array = callGraph.GetDeltaStatus();
		int[] array2 = new int[3];
		int[] array3 = new int[3];
		int num2 = 0;
		for (num = 0; num < modifiedColl.methDescriptions.Count; num++)
		{
			MethodDescription methodDescription = modifiedColl.methDescriptions[num];
			MethodInfo methodInfo = modifiedColl.staticMethods[num];
			if (methodInfo == null)
			{
				array[num] = DeltaStatus.IdenticalBody;
				continue;
			}
			DeltaStatus deltaStatus = array[num];
			if (TraceLevel >= TraceLevel.Verbose)
			{
				Console.WriteLine("{0,-17} : {1,4} : {2}", deltaStatus, methodDescription.ILSize, methodDescription.Name);
			}
			if (deltaStatus != DeltaStatus.DifferentBody)
			{
				modifiedColl.methDescriptions[num] = null;
			}
			else if (!modifiedColl.InCurrentView(methodDescription.Name))
			{
				array[num] = DeltaStatus.IdenticalSubgraph;
				deltaStatus = DeltaStatus.IdenticalSubgraph;
				modifiedColl.methDescriptions[num] = null;
			}
			array2[(int)deltaStatus]++;
			array3[(int)deltaStatus] += methodDescription.ILSize;
			num2 += methodDescription.ILSize;
		}
		modifiedColl.deltaStatus = array;
		if (TraceLevel >= TraceLevel.Info)
		{
			Console.WriteLine();
			for (DeltaStatus deltaStatus2 = DeltaStatus.IdenticalSubgraph; deltaStatus2 >= DeltaStatus.DifferentBody; deltaStatus2--)
			{
				Console.WriteLine("% of {0,-17} methods: {1,3}/{2} = {3,5:0.0%}", deltaStatus2, array2[(int)deltaStatus2], modifiedColl.methDescriptions.Count, (double)array2[(int)deltaStatus2] / (double)modifiedColl.methDescriptions.Count);
			}
			Console.WriteLine();
			for (DeltaStatus deltaStatus3 = DeltaStatus.IdenticalSubgraph; deltaStatus3 >= DeltaStatus.DifferentBody; deltaStatus3--)
			{
				Console.WriteLine("% of {0,-17} IL size: {1,6}/{2} = {3,5:0.0%}", deltaStatus3, array3[(int)deltaStatus3], num2, (double)array3[(int)deltaStatus3] / (double)num2);
			}
			Console.WriteLine();
		}
	}

	private static void EnsureCapacity<T>(List<T> list, int capacity)
	{
		int num = capacity - list.Count;
		while (num-- > 0)
		{
			list.Add(default(T));
		}
	}

	private void CreateMethodDescriptions()
	{
		if (methDescriptions != null)
		{
			return;
		}
		staticMethods.RemoveRange(entryPointCnt, staticMethods.Count - entryPointCnt);
		methDescriptions = new List<MethodDescription>(entryPointCnt);
		methTokens = new Dictionary<MethodInfo, int>(entryPointCnt);
		tokenCnt = 0;
		foreach (MethodInfo staticMethod in staticMethods)
		{
			methTokens.Add(staticMethod, tokenCnt++);
		}
		if (baseMethodColl != null)
		{
			string[] array = baseMethodColl.methNames;
			for (int i = 0; i < entryPointCnt; i++)
			{
				if (staticMethods[i].Name != array[i])
				{
					throw new Exception("Base has a different method name.");
				}
			}
			tokenCnt = array.Length;
			queue = new Queue<int>();
			for (int j = 0; j < entryPointCnt; j++)
			{
				queue.Enqueue(j);
			}
			while (queue.Count != 0)
			{
				int num = queue.Dequeue();
				EnsureCapacity(methDescriptions, num + 1);
				methDescriptions[num] = new MethodDescription(staticMethods[num], this);
			}
			if (deltaStatus != null)
			{
				for (int k = 0; k < methDescriptions.Count; k++)
				{
					MethodInfo methodInfo = staticMethods[k];
					if (!(methodInfo == null))
					{
						int num2 = methTokens[methodInfo];
						if (deltaStatus[num2] != DeltaStatus.DifferentBody)
						{
							methDescriptions[k] = null;
						}
					}
				}
			}
		}
		else
		{
			for (int l = 0; l < staticMethods.Count; l++)
			{
				methDescriptions.Add(new MethodDescription(staticMethods[l], this));
			}
		}
		if (guid != Guid.Empty)
		{
			methNames = new string[tokenCnt];
			foreach (KeyValuePair<MethodInfo, int> methToken in methTokens)
			{
				methNames[methToken.Value] = methToken.Key.Name;
			}
		}
		if (memberInfoToToken != null)
		{
			int baseMemberRefCount = GetBaseMemberRefCount();
			MemberInfo[] array2 = new MemberInfo[memberInfoToToken.Count];
			foreach (KeyValuePair<MemberInfo, int> item in memberInfoToToken)
			{
				array2[item.Value - baseMemberRefCount] = item.Key;
			}
			tokenToMemberInfo = array2;
		}
		if (stringToToken == null)
		{
			return;
		}
		int baseStringCount = GetBaseStringCount();
		string[] array3 = new string[stringToToken.Count];
		foreach (KeyValuePair<string, int> item2 in stringToToken)
		{
			array3[item2.Value - baseStringCount] = item2.Key;
		}
		tokenToString = array3;
	}

	private int GetBaseStringCount()
	{
		if (baseMethodColl != null)
		{
			return baseMethodColl.GetStringCount();
		}
		return 0;
	}

	private int GetStringCount()
	{
		int baseStringCount = GetBaseStringCount();
		int num = ((stringToToken != null) ? stringToToken.Count : 0);
		return baseStringCount + num;
	}

	private int GetTokenFor(string value)
	{
		int value2;
		if (baseMethodColl != null)
		{
			Dictionary<string, int> dictionary = baseMethodColl.stringToToken;
			if (dictionary != null && dictionary.TryGetValue(value, out value2))
			{
				return Token.CreateToken(TokenType.String, value2);
			}
		}
		int baseStringCount = GetBaseStringCount();
		if (stringToToken == null)
		{
			stringToToken = new Dictionary<string, int>();
		}
		if (!stringToToken.TryGetValue(value, out value2))
		{
			value2 = checked(baseStringCount + stringToToken.Count);
			stringToToken.Add(value, value2);
		}
		return Token.CreateToken(TokenType.String, value2);
	}

	private string ResolveString(int tokenNum)
	{
		int baseStringCount = GetBaseStringCount();
		if (tokenNum < baseStringCount)
		{
			return baseMethodColl.ResolveString(tokenNum);
		}
		return tokenToString[tokenNum - baseStringCount];
	}

	private int GetBaseMemberRefCount()
	{
		if (baseMethodColl != null)
		{
			return baseMethodColl.GetMemberRefCount();
		}
		return 0;
	}

	private int GetMemberRefCount()
	{
		int baseMemberRefCount = GetBaseMemberRefCount();
		int num = ((memberInfoToToken != null) ? memberInfoToToken.Count : 0);
		return baseMemberRefCount + num;
	}

	private int GetMemberRefToken(MemberInfo memberInfo)
	{
		int value;
		if (baseMethodColl != null)
		{
			Dictionary<MemberInfo, int> dictionary = baseMethodColl.memberInfoToToken;
			if (dictionary != null && dictionary.TryGetValue(memberInfo, out value))
			{
				return Token.CreateToken(TokenType.MemberRef, value);
			}
		}
		int baseMemberRefCount = GetBaseMemberRefCount();
		if (memberInfoToToken == null)
		{
			memberInfoToToken = new Dictionary<MemberInfo, int>();
		}
		if (!memberInfoToToken.TryGetValue(memberInfo, out value))
		{
			value = checked(baseMemberRefCount + memberInfoToToken.Count);
			memberInfoToToken.Add(memberInfo, value);
		}
		return Token.CreateToken(TokenType.MemberRef, value);
	}

	private MemberInfo ResolveMemberRef(int tokenNum)
	{
		int baseMemberRefCount = GetBaseMemberRefCount();
		if (tokenNum < baseMemberRefCount)
		{
			return baseMethodColl.ResolveMemberRef(tokenNum);
		}
		return tokenToMemberInfo[tokenNum - baseMemberRefCount];
	}

	private int GetMethodDefToken(MethodInfo methInfo)
	{
		if (!methTokens.TryGetValue(methInfo, out var value))
		{
			if (baseMethodColl != null)
			{
				string[] array = baseMethodColl.methNames;
				int num = -1;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == methInfo.Name)
					{
						num = i;
						break;
					}
				}
				value = ((num == -1) ? tokenCnt++ : num);
				methTokens.Add(methInfo, value);
				EnsureCapacity(staticMethods, value + 1);
				staticMethods[value] = methInfo;
				queue.Enqueue(value);
				return Token.CreateToken(TokenType.MethodDef, value);
			}
			value = tokenCnt++;
			methTokens.Add(methInfo, value);
			staticMethods.Add(methInfo);
		}
		return Token.CreateToken(TokenType.MethodDef, value);
	}

	private MethodInfo ResolveMethodDef(int tokenNum)
	{
		MethodInfo methodInfo = dynamicMethods[tokenNum];
		if (methodInfo == null)
		{
			if (ForceDynamizationOfBaseMethods || ProtectAgainstSO)
			{
				if (baseMethodColl.dynamicMethods == null)
				{
					baseMethodColl.CreateDynamicMethods();
				}
				if (tokenNum >= baseMethodColl.dynamicMethods.Length)
				{
					tokenNum = 0;
				}
				methodInfo = baseMethodColl.dynamicMethods[tokenNum];
			}
			else
			{
				methodInfo = baseMethodColl.GetMethodInfoInternal(tokenNum);
			}
		}
		return methodInfo;
	}

	protected bool MustBeSerialized(MemberInfo memberInfo)
	{
		if (assemblies == null)
		{
			List<Assembly> list = new List<Assembly>(1);
			for (int i = 0; i < entryPointCnt; i++)
			{
				Assembly assembly = staticMethods[i].Module.Assembly;
				if (!list.Contains(assembly))
				{
					list.Add(assembly);
				}
			}
			assemblies = list;
		}
		return assemblies.Contains(memberInfo.Module.Assembly);
	}

	private int GetTokenFor(MemberInfo memberInfo)
	{
		if (!MustBeSerialized(memberInfo))
		{
			return GetMemberRefToken(memberInfo);
		}
		MethodInfo methodInfo = memberInfo as MethodInfo;
		if (methodInfo == null)
		{
			throw new NotSupportedException("Only MethodInfo can be serialized.");
		}
		return GetMethodDefToken(methodInfo);
	}

	private object ResolveToken(int token)
	{
		int number = Token.GetNumber(token);
		return Token.GetType(token) switch
		{
			TokenType.MethodDef => ResolveMethodDef(number), 
			TokenType.MemberRef => ResolveMemberRef(number), 
			TokenType.String => ResolveString(number), 
			_ => throw new Exception("Unexpected token type."), 
		};
	}

	private void CreateDynamicMethods()
	{
		if (baseMethodColl != null)
		{
			baseMethodColl.CreateMethodDescriptions();
		}
		dynamicMethods = new DynamicMethod[methDescriptions.Count];
		int num = 0;
		foreach (MethodDescription methDescription in methDescriptions)
		{
			if (methDescription != null)
			{
				dynamicMethods[num] = methDescription.DeclareDynamicMethod(this);
			}
			else if (deltaStatus[num] == DeltaStatus.IdenticalBody)
			{
				dynamicMethods[num] = baseMethodColl.methDescriptions[num].DeclareDynamicMethod(baseMethodColl);
			}
			num++;
		}
		num = 0;
		foreach (MethodDescription methDescription2 in methDescriptions)
		{
			if (methDescription2 != null)
			{
				methDescription2.DefineDynamicMethod(dynamicMethods[num], this);
			}
			else if (deltaStatus[num] == DeltaStatus.IdenticalBody)
			{
				baseMethodColl.methDescriptions[num].DefineDynamicMethod(dynamicMethods[num], this);
			}
			num++;
		}
	}

	public Delegate CreateDelegate(Type type, int methodNumber)
	{
		if ((uint)methodNumber >= entryPointCnt)
		{
			throw new ArgumentOutOfRangeException("methodNumber");
		}
		MethodInfo methodInfo = GetMethodInfo(methodNumber);
		DynamicMethod dynamicMethod = methodInfo as DynamicMethod;
		if (!(dynamicMethod != null))
		{
			return Delegate.CreateDelegate(type, methodInfo);
		}
		return dynamicMethod.CreateDelegate(type);
	}

	public MethodInfo GetMethodInfo(int methodNumber)
	{
		if ((uint)methodNumber >= entryPointCnt)
		{
			throw new ArgumentOutOfRangeException("methodNumber");
		}
		if (!ProtectAgainstSO)
		{
			return GetMethodInfoInternal(methodNumber);
		}
		DynamicMethod[] array = stackGuardedEntryPoints ?? (stackGuardedEntryPoints = new DynamicMethod[entryPointCnt]);
		return array[methodNumber] ?? (array[methodNumber] = CreateStackGuardedWrapper(GetMethodInfoInternal(methodNumber)));
	}

	private MethodInfo GetMethodInfoInternal(int methodNumber)
	{
		if (staticMethods != null)
		{
			return staticMethods[methodNumber];
		}
		if (dynamicMethods == null)
		{
			CreateDynamicMethods();
		}
		return ResolveMethodDef(methodNumber);
	}

	private static DynamicMethod CreateStackGuardedWrapper(MethodInfo methInfo)
	{
		ParameterInfo[] parameters = methInfo.GetParameters();
		Type[] array = new Type[parameters.Length];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = parameters[i].ParameterType;
		}
		DynamicMethod dynamicMethod = new DynamicMethod(methInfo.Name + "_StackGuarded", methInfo.ReturnType, array, typeof(MethodDescription), skipVisibility: true);
		ILGenerator iLGenerator = dynamicMethod.GetILGenerator(16);
		iLGenerator.Emit(OpCodes.Call, typeof(NativeMethod).GetMethod("SetStackBarrier"));
		iLGenerator.Emit(OpCodes.Jmp, methInfo);
		return dynamicMethod;
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
		if (tokenToMemberInfo != null)
		{
			memberInfoToToken = new Dictionary<MemberInfo, int>(tokenToMemberInfo.Length);
			int baseMemberRefCount = GetBaseMemberRefCount();
			MemberInfo[] array = tokenToMemberInfo;
			foreach (MemberInfo key in array)
			{
				memberInfoToToken[key] = baseMemberRefCount++;
			}
		}
	}

	internal MethodCollection(SerializationInfo info, StreamingContext context, SerializationReader reader)
	{
		tokenToMemberInfo = (MemberInfo[])info.GetValue("M", typeof(MemberInfo[]));
		bool flag = reader == null;
		if (flag)
		{
			reader = new SerializationReader(info, 19521);
		}
		entryPointCnt = reader.ReadInt32Encoded();
		this.guid = reader.ReadGuid();
		Guid guid = reader.ReadGuid();
		if (guid != Guid.Empty)
		{
			if (!(context.Context is IMethodCollectionResolver methodCollectionResolver))
			{
				throw new Exception("StreamingContext object must implement IMethodCollectionResolver interface.");
			}
			baseMethodColl = methodCollectionResolver.ResolveGuid(guid);
			if (baseMethodColl == null)
			{
				throw new Exception("Cannot resolve the base Guid.");
			}
		}
		methNames = reader.ReadStringArray();
		tokenToString = reader.ReadStringArray();
		deltaStatus = reader.ReadDeltaStatusArray();
		methDescriptions = new List<MethodDescription>(reader.ReadInt32Encoded());
		for (int i = 0; i < methDescriptions.Capacity; i++)
		{
			bool flag2 = deltaStatus == null || deltaStatus[i] == DeltaStatus.DifferentBody;
			methDescriptions.Add(flag2 ? new MethodDescription(reader) : null);
		}
		if (flag && !reader.EndOfStream())
		{
			throw new FormatException("Unread data left in the stream.");
		}
		if (tokenToString != null)
		{
			stringToToken = new Dictionary<string, int>(tokenToString.Length);
			int baseStringCount = GetBaseStringCount();
			string[] array = tokenToString;
			foreach (string key in array)
			{
				stringToToken[key] = baseStringCount++;
			}
		}
	}

	private MethodCollection(SerializationInfo info, StreamingContext context)
		: this(info, context, null)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
	internal void GetObjectData(SerializationInfo info, StreamingContext context, SerializationWriter writer)
	{
		CreateMethodDescriptions();
		info.AddValue("M", tokenToMemberInfo, typeof(MemberInfo[]));
		writer.WriteInt32Encoded(entryPointCnt);
		writer.WriteGuid(guid);
		writer.WriteGuid((baseMethodColl != null) ? baseMethodColl.guid : Guid.Empty);
		writer.WriteStringArray(methNames);
		writer.WriteStringArray(tokenToString);
		writer.WriteDeltaStatusArray(deltaStatus);
		writer.WriteInt32Encoded(methDescriptions.Count);
		foreach (MethodDescription methDescription in methDescriptions)
		{
			methDescription?.GetObjectData(writer);
		}
	}

	[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializationWriter serializationWriter = new SerializationWriter(19521);
		GetObjectData(info, context, serializationWriter);
		serializationWriter.Flush(info);
	}
}
