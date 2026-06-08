using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint;

namespace Microsoft.Xslt
{
	// Token: 0x02002E94 RID: 11924
	[Serializable]
	internal class MethodCollection : ISerializable, IDeserializationCallback
	{
		// Token: 0x17009593 RID: 38291
		// (get) Token: 0x0601CD6B RID: 118123 RVA: 0x009D8541 File Offset: 0x009D6741
		public Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x0601CD6C RID: 118124 RVA: 0x009D8549 File Offset: 0x009D6749
		public MethodCollection(MethodInfo[] entryPoints)
			: this(entryPoints, Guid.Empty, null)
		{
		}

		// Token: 0x0601CD6D RID: 118125 RVA: 0x009D8558 File Offset: 0x009D6758
		public MethodCollection(MethodInfo[] entryPoints, Guid guid)
			: this(entryPoints, guid, null)
		{
		}

		// Token: 0x0601CD6E RID: 118126 RVA: 0x009D8563 File Offset: 0x009D6763
		public MethodCollection(MethodInfo[] entryPoints, MethodCollection baseMethodColl)
			: this(entryPoints, Guid.Empty, baseMethodColl)
		{
		}

		// Token: 0x0601CD6F RID: 118127 RVA: 0x009D8572 File Offset: 0x009D6772
		public MethodCollection(MethodInfo[] entryPoints, Guid guid, MethodCollection baseMethodColl)
			: this(entryPoints, Guid.Empty, baseMethodColl, null, null, null)
		{
		}

		// Token: 0x0601CD70 RID: 118128 RVA: 0x009D8584 File Offset: 0x009D6784
		public MethodCollection(MethodInfo[] entryPoints, Guid guid, MethodCollection baseMethodColl, string baseViewID, string templateType, string viewStyleID)
		{
			this.ProtectAgainstSO = true;
			base..ctor();
			this._baseViewID = baseViewID;
			this._templateType = templateType;
			this._viewStyleID = viewStyleID;
			this.staticMethods = new List<MethodInfo>(entryPoints);
			this.guid = guid;
			this.entryPointCnt = entryPoints.Length;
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
				MethodCollection.CalculateDelta(baseMethodColl, this);
			}
		}

		// Token: 0x0601CD71 RID: 118129 RVA: 0x009D8620 File Offset: 0x009D6820
		private bool BaseViewStyleMismatch(string expression, bool bView)
		{
			string text = (bView ? "../../@ViewStyleID='" : "ViewStyle/@ID='");
			if (!string.IsNullOrEmpty(expression) && expression.StartsWith(text) && expression.EndsWith("'", StringComparison.Ordinal))
			{
				string text2 = expression.Substring(text.Length, expression.Length - 1 - text.Length);
				if (text2 != this._viewStyleID && text2.Length < 3)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601CD72 RID: 118130 RVA: 0x009D8694 File Offset: 0x009D6894
		private bool BaseViewIDMismatch(string expression, bool bView)
		{
			string text = (bView ? "../../@BaseViewID='" : "@BaseViewID='");
			if (!string.IsNullOrEmpty(expression) && expression.StartsWith(text) && expression.EndsWith("'", StringComparison.Ordinal))
			{
				string text2 = expression.Substring(text.Length, expression.Length - 1 - text.Length);
				if (text2 != this._baseViewID && text2.Length == 1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601CD73 RID: 118131 RVA: 0x009D8708 File Offset: 0x009D6908
		private bool ListTemplateMismatch(string expression, bool bView)
		{
			string text = (bView ? "../../@TemplateType='" : "List/@TemplateType='");
			if (!string.IsNullOrEmpty(expression) && expression.StartsWith(text) && expression.EndsWith("'", StringComparison.Ordinal))
			{
				string text2 = expression.Substring(text.Length, expression.Length - 1 - text.Length);
				if (text2 != this._templateType && text2.Length == 3)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601CD74 RID: 118132 RVA: 0x009D877C File Offset: 0x009D697C
		private bool InCurrentView(string methodName)
		{
			if (this._baseViewID == null || this._templateType == null || this._viewStyleID == null)
			{
				return true;
			}
			int num;
			if (methodName.StartsWith("<xsl:template match=\"View[", StringComparison.Ordinal) && (num = methodName.IndexOf(']')) > 0)
			{
				string text = methodName.Substring("<xsl:template match=\"View[".Length, num - "<xsl:template match=\"View[".Length);
				string[] array = text.Split(new char[] { ' ' });
				if (array.Length == 1)
				{
					if (this.BaseViewIDMismatch(array[0], false) || this.BaseViewStyleMismatch(array[0], false))
					{
						return false;
					}
				}
				else if (array.Length == 3)
				{
					if (array[1] == "and")
					{
						if (this.BaseViewIDMismatch(array[0], false) || this.ListTemplateMismatch(array[2], false))
						{
							return false;
						}
					}
					else if (array[1] == "or" && this.BaseViewStyleMismatch(array[0], false) && this.BaseViewStyleMismatch(array[2], false))
					{
						return false;
					}
				}
				else if (array.Length == 7 && array[1] == "or" && array[3] == "or" && array[5] == "or" && this.BaseViewStyleMismatch(array[0], false) && this.BaseViewStyleMismatch(array[2], false) && this.BaseViewStyleMismatch(array[4], false) && this.BaseViewStyleMismatch(array[6], false))
				{
					return false;
				}
			}
			else if (methodName.StartsWith("<xsl:template match=\"Row[", StringComparison.Ordinal) && (num = methodName.IndexOf(']')) > 0)
			{
				string text2 = methodName.Substring("<xsl:template match=\"Row[".Length, num - "<xsl:template match=\"Row[".Length);
				string[] array2 = text2.Split(new char[] { ' ' });
				if (array2.Length == 1)
				{
					if (this.BaseViewIDMismatch(array2[0], true) || this.BaseViewStyleMismatch(array2[0], true))
					{
						return false;
					}
				}
				else if (array2.Length == 3)
				{
					if (array2[1] == "and")
					{
						if (this.BaseViewIDMismatch(array2[0], true) || this.ListTemplateMismatch(array2[2], true))
						{
							return false;
						}
					}
					else if (array2[1] == "or" && this.BaseViewStyleMismatch(array2[0], true) && this.BaseViewStyleMismatch(array2[2], true))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x0601CD75 RID: 118133 RVA: 0x009D89D8 File Offset: 0x009D6BD8
		private static void CalculateDelta(MethodCollection baseColl, MethodCollection modifiedColl)
		{
			baseColl.CreateMethodDescriptions();
			modifiedColl.CreateMethodDescriptions();
			Dictionary<string, MethodCollection.MethodDescription> dictionary = new Dictionary<string, MethodCollection.MethodDescription>(baseColl.methDescriptions.Count);
			foreach (MethodCollection.MethodDescription methodDescription in baseColl.methDescriptions)
			{
				dictionary.Add(methodDescription.Name, methodDescription);
			}
			int i = 0;
			CallGraph callGraph = new CallGraph(modifiedColl.methDescriptions.Count);
			foreach (MethodCollection.MethodDescription methodDescription2 in modifiedColl.methDescriptions)
			{
				if (methodDescription2 == null)
				{
					i++;
				}
				else
				{
					int num = modifiedColl.methTokens[modifiedColl.staticMethods[i]];
					MethodCollection.MethodDescription methodDescription3;
					if (dictionary.TryGetValue(methodDescription2.Name, out methodDescription3))
					{
						List<int> list;
						bool flag = MethodCollection.MethodDescription.AreIdentical(methodDescription3, baseColl, methodDescription2, modifiedColl, out list);
						callGraph.AddDependencies(num, flag, list);
					}
					else
					{
						callGraph.AddDependencies(num, false, null);
					}
					i++;
				}
			}
			DeltaStatus[] array = callGraph.GetDeltaStatus();
			int[] array2 = new int[3];
			int[] array3 = new int[3];
			int num2 = 0;
			for (i = 0; i < modifiedColl.methDescriptions.Count; i++)
			{
				MethodCollection.MethodDescription methodDescription4 = modifiedColl.methDescriptions[i];
				MethodInfo methodInfo = modifiedColl.staticMethods[i];
				if (methodInfo == null)
				{
					array[i] = DeltaStatus.IdenticalBody;
				}
				else
				{
					DeltaStatus deltaStatus = array[i];
					if (MethodCollection.TraceLevel >= TraceLevel.Verbose)
					{
						Console.WriteLine("{0,-17} : {1,4} : {2}", deltaStatus, methodDescription4.ILSize, methodDescription4.Name);
					}
					if (deltaStatus != DeltaStatus.DifferentBody)
					{
						modifiedColl.methDescriptions[i] = null;
					}
					else if (!modifiedColl.InCurrentView(methodDescription4.Name))
					{
						array[i] = DeltaStatus.IdenticalSubgraph;
						deltaStatus = DeltaStatus.IdenticalSubgraph;
						modifiedColl.methDescriptions[i] = null;
					}
					array2[(int)deltaStatus]++;
					array3[(int)deltaStatus] += methodDescription4.ILSize;
					num2 += methodDescription4.ILSize;
				}
			}
			modifiedColl.deltaStatus = array;
			if (MethodCollection.TraceLevel >= TraceLevel.Info)
			{
				Console.WriteLine();
				for (DeltaStatus deltaStatus2 = DeltaStatus.IdenticalSubgraph; deltaStatus2 >= DeltaStatus.DifferentBody; deltaStatus2--)
				{
					Console.WriteLine("% of {0,-17} methods: {1,3}/{2} = {3,5:0.0%}", new object[]
					{
						deltaStatus2,
						array2[(int)deltaStatus2],
						modifiedColl.methDescriptions.Count,
						(double)array2[(int)deltaStatus2] / (double)modifiedColl.methDescriptions.Count
					});
				}
				Console.WriteLine();
				for (DeltaStatus deltaStatus3 = DeltaStatus.IdenticalSubgraph; deltaStatus3 >= DeltaStatus.DifferentBody; deltaStatus3--)
				{
					Console.WriteLine("% of {0,-17} IL size: {1,6}/{2} = {3,5:0.0%}", new object[]
					{
						deltaStatus3,
						array3[(int)deltaStatus3],
						num2,
						(double)array3[(int)deltaStatus3] / (double)num2
					});
				}
				Console.WriteLine();
			}
		}

		// Token: 0x0601CD76 RID: 118134 RVA: 0x009D8CF8 File Offset: 0x009D6EF8
		private static void EnsureCapacity<T>(List<T> list, int capacity)
		{
			int num = capacity - list.Count;
			while (num-- > 0)
			{
				list.Add(default(T));
			}
		}

		// Token: 0x0601CD77 RID: 118135 RVA: 0x009D8D28 File Offset: 0x009D6F28
		private void CreateMethodDescriptions()
		{
			if (this.methDescriptions != null)
			{
				return;
			}
			this.staticMethods.RemoveRange(this.entryPointCnt, this.staticMethods.Count - this.entryPointCnt);
			this.methDescriptions = new List<MethodCollection.MethodDescription>(this.entryPointCnt);
			this.methTokens = new Dictionary<MethodInfo, int>(this.entryPointCnt);
			this.tokenCnt = 0;
			foreach (MethodInfo methodInfo in this.staticMethods)
			{
				this.methTokens.Add(methodInfo, this.tokenCnt++);
			}
			if (this.baseMethodColl != null)
			{
				string[] array = this.baseMethodColl.methNames;
				for (int i = 0; i < this.entryPointCnt; i++)
				{
					if (this.staticMethods[i].Name != array[i])
					{
						throw new Exception("Base has a different method name.");
					}
				}
				this.tokenCnt = array.Length;
				this.queue = new Queue<int>();
				for (int j = 0; j < this.entryPointCnt; j++)
				{
					this.queue.Enqueue(j);
				}
				while (this.queue.Count != 0)
				{
					int num = this.queue.Dequeue();
					MethodCollection.EnsureCapacity<MethodCollection.MethodDescription>(this.methDescriptions, num + 1);
					this.methDescriptions[num] = new MethodCollection.MethodDescription(this.staticMethods[num], this);
				}
				if (this.deltaStatus != null)
				{
					for (int k = 0; k < this.methDescriptions.Count; k++)
					{
						MethodInfo methodInfo2 = this.staticMethods[k];
						if (!(methodInfo2 == null))
						{
							int num2 = this.methTokens[methodInfo2];
							DeltaStatus deltaStatus = this.deltaStatus[num2];
							if (deltaStatus != DeltaStatus.DifferentBody)
							{
								this.methDescriptions[k] = null;
							}
						}
					}
				}
			}
			else
			{
				for (int l = 0; l < this.staticMethods.Count; l++)
				{
					this.methDescriptions.Add(new MethodCollection.MethodDescription(this.staticMethods[l], this));
				}
			}
			if (this.guid != Guid.Empty)
			{
				this.methNames = new string[this.tokenCnt];
				foreach (KeyValuePair<MethodInfo, int> keyValuePair in this.methTokens)
				{
					this.methNames[keyValuePair.Value] = keyValuePair.Key.Name;
				}
			}
			if (this.memberInfoToToken != null)
			{
				int baseMemberRefCount = this.GetBaseMemberRefCount();
				MemberInfo[] array2 = new MemberInfo[this.memberInfoToToken.Count];
				foreach (KeyValuePair<MemberInfo, int> keyValuePair2 in this.memberInfoToToken)
				{
					array2[keyValuePair2.Value - baseMemberRefCount] = keyValuePair2.Key;
				}
				this.tokenToMemberInfo = array2;
			}
			if (this.stringToToken != null)
			{
				int baseStringCount = this.GetBaseStringCount();
				string[] array3 = new string[this.stringToToken.Count];
				foreach (KeyValuePair<string, int> keyValuePair3 in this.stringToToken)
				{
					array3[keyValuePair3.Value - baseStringCount] = keyValuePair3.Key;
				}
				this.tokenToString = array3;
			}
		}

		// Token: 0x0601CD78 RID: 118136 RVA: 0x009D90C8 File Offset: 0x009D72C8
		private int GetBaseStringCount()
		{
			if (this.baseMethodColl != null)
			{
				return this.baseMethodColl.GetStringCount();
			}
			return 0;
		}

		// Token: 0x0601CD79 RID: 118137 RVA: 0x009D90E0 File Offset: 0x009D72E0
		private int GetStringCount()
		{
			int baseStringCount = this.GetBaseStringCount();
			int num = ((this.stringToToken == null) ? 0 : this.stringToToken.Count);
			return baseStringCount + num;
		}

		// Token: 0x0601CD7A RID: 118138 RVA: 0x009D9110 File Offset: 0x009D7310
		private int GetTokenFor(string value)
		{
			int num;
			if (this.baseMethodColl != null)
			{
				Dictionary<string, int> dictionary = this.baseMethodColl.stringToToken;
				if (dictionary != null && dictionary.TryGetValue(value, out num))
				{
					return Token.CreateToken(TokenType.String, num);
				}
			}
			int baseStringCount = this.GetBaseStringCount();
			if (this.stringToToken == null)
			{
				this.stringToToken = new Dictionary<string, int>();
			}
			if (!this.stringToToken.TryGetValue(value, out num))
			{
				num = checked(baseStringCount + this.stringToToken.Count);
				this.stringToToken.Add(value, num);
			}
			return Token.CreateToken(TokenType.String, num);
		}

		// Token: 0x0601CD7B RID: 118139 RVA: 0x009D9194 File Offset: 0x009D7394
		private string ResolveString(int tokenNum)
		{
			int baseStringCount = this.GetBaseStringCount();
			if (tokenNum < baseStringCount)
			{
				return this.baseMethodColl.ResolveString(tokenNum);
			}
			return this.tokenToString[tokenNum - baseStringCount];
		}

		// Token: 0x0601CD7C RID: 118140 RVA: 0x009D91C3 File Offset: 0x009D73C3
		private int GetBaseMemberRefCount()
		{
			if (this.baseMethodColl != null)
			{
				return this.baseMethodColl.GetMemberRefCount();
			}
			return 0;
		}

		// Token: 0x0601CD7D RID: 118141 RVA: 0x009D91DC File Offset: 0x009D73DC
		private int GetMemberRefCount()
		{
			int baseMemberRefCount = this.GetBaseMemberRefCount();
			int num = ((this.memberInfoToToken == null) ? 0 : this.memberInfoToToken.Count);
			return baseMemberRefCount + num;
		}

		// Token: 0x0601CD7E RID: 118142 RVA: 0x009D920C File Offset: 0x009D740C
		private int GetMemberRefToken(MemberInfo memberInfo)
		{
			int num;
			if (this.baseMethodColl != null)
			{
				Dictionary<MemberInfo, int> dictionary = this.baseMethodColl.memberInfoToToken;
				if (dictionary != null && dictionary.TryGetValue(memberInfo, out num))
				{
					return Token.CreateToken(TokenType.MemberRef, num);
				}
			}
			int baseMemberRefCount = this.GetBaseMemberRefCount();
			if (this.memberInfoToToken == null)
			{
				this.memberInfoToToken = new Dictionary<MemberInfo, int>();
			}
			if (!this.memberInfoToToken.TryGetValue(memberInfo, out num))
			{
				num = checked(baseMemberRefCount + this.memberInfoToToken.Count);
				this.memberInfoToToken.Add(memberInfo, num);
			}
			return Token.CreateToken(TokenType.MemberRef, num);
		}

		// Token: 0x0601CD7F RID: 118143 RVA: 0x009D9290 File Offset: 0x009D7490
		private MemberInfo ResolveMemberRef(int tokenNum)
		{
			int baseMemberRefCount = this.GetBaseMemberRefCount();
			if (tokenNum < baseMemberRefCount)
			{
				return this.baseMethodColl.ResolveMemberRef(tokenNum);
			}
			return this.tokenToMemberInfo[tokenNum - baseMemberRefCount];
		}

		// Token: 0x0601CD80 RID: 118144 RVA: 0x009D92C0 File Offset: 0x009D74C0
		private int GetMethodDefToken(MethodInfo methInfo)
		{
			int num;
			if (!this.methTokens.TryGetValue(methInfo, out num))
			{
				if (this.baseMethodColl != null)
				{
					string[] array = this.baseMethodColl.methNames;
					int num2 = -1;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] == methInfo.Name)
						{
							num2 = i;
							break;
						}
					}
					if (num2 != -1)
					{
						num = num2;
					}
					else
					{
						num = this.tokenCnt++;
					}
					this.methTokens.Add(methInfo, num);
					MethodCollection.EnsureCapacity<MethodInfo>(this.staticMethods, num + 1);
					this.staticMethods[num] = methInfo;
					this.queue.Enqueue(num);
					return Token.CreateToken(TokenType.MethodDef, num);
				}
				num = this.tokenCnt++;
				this.methTokens.Add(methInfo, num);
				this.staticMethods.Add(methInfo);
			}
			return Token.CreateToken(TokenType.MethodDef, num);
		}

		// Token: 0x0601CD81 RID: 118145 RVA: 0x009D93A8 File Offset: 0x009D75A8
		private MethodInfo ResolveMethodDef(int tokenNum)
		{
			MethodInfo methodInfo = this.dynamicMethods[tokenNum];
			if (methodInfo == null)
			{
				if (MethodCollection.ForceDynamizationOfBaseMethods || this.ProtectAgainstSO)
				{
					if (this.baseMethodColl.dynamicMethods == null)
					{
						this.baseMethodColl.CreateDynamicMethods();
					}
					if (tokenNum >= this.baseMethodColl.dynamicMethods.Length)
					{
						tokenNum = 0;
					}
					methodInfo = this.baseMethodColl.dynamicMethods[tokenNum];
				}
				else
				{
					methodInfo = this.baseMethodColl.GetMethodInfoInternal(tokenNum);
				}
			}
			return methodInfo;
		}

		// Token: 0x0601CD82 RID: 118146 RVA: 0x009D9420 File Offset: 0x009D7620
		protected bool MustBeSerialized(MemberInfo memberInfo)
		{
			if (this.assemblies == null)
			{
				List<Assembly> list = new List<Assembly>(1);
				for (int i = 0; i < this.entryPointCnt; i++)
				{
					Assembly assembly = this.staticMethods[i].Module.Assembly;
					if (!list.Contains(assembly))
					{
						list.Add(assembly);
					}
				}
				this.assemblies = list;
			}
			return this.assemblies.Contains(memberInfo.Module.Assembly);
		}

		// Token: 0x0601CD83 RID: 118147 RVA: 0x009D9494 File Offset: 0x009D7694
		private int GetTokenFor(MemberInfo memberInfo)
		{
			if (!this.MustBeSerialized(memberInfo))
			{
				return this.GetMemberRefToken(memberInfo);
			}
			MethodInfo methodInfo = memberInfo as MethodInfo;
			if (methodInfo == null)
			{
				throw new NotSupportedException("Only MethodInfo can be serialized.");
			}
			return this.GetMethodDefToken(methodInfo);
		}

		// Token: 0x0601CD84 RID: 118148 RVA: 0x009D94D4 File Offset: 0x009D76D4
		private object ResolveToken(int token)
		{
			int number = Token.GetNumber(token);
			TokenType type = Token.GetType(token);
			if (type == TokenType.MethodDef)
			{
				return this.ResolveMethodDef(number);
			}
			if (type == TokenType.MemberRef)
			{
				return this.ResolveMemberRef(number);
			}
			if (type == TokenType.String)
			{
				return this.ResolveString(number);
			}
			throw new Exception("Unexpected token type.");
		}

		// Token: 0x0601CD85 RID: 118149 RVA: 0x009D9520 File Offset: 0x009D7720
		private void CreateDynamicMethods()
		{
			if (this.baseMethodColl != null)
			{
				this.baseMethodColl.CreateMethodDescriptions();
			}
			this.dynamicMethods = new DynamicMethod[this.methDescriptions.Count];
			int num = 0;
			foreach (MethodCollection.MethodDescription methodDescription in this.methDescriptions)
			{
				if (methodDescription != null)
				{
					this.dynamicMethods[num] = methodDescription.DeclareDynamicMethod(this);
				}
				else if (this.deltaStatus[num] == DeltaStatus.IdenticalBody)
				{
					this.dynamicMethods[num] = this.baseMethodColl.methDescriptions[num].DeclareDynamicMethod(this.baseMethodColl);
				}
				num++;
			}
			num = 0;
			foreach (MethodCollection.MethodDescription methodDescription2 in this.methDescriptions)
			{
				if (methodDescription2 != null)
				{
					methodDescription2.DefineDynamicMethod(this.dynamicMethods[num], this);
				}
				else if (this.deltaStatus[num] == DeltaStatus.IdenticalBody)
				{
					this.baseMethodColl.methDescriptions[num].DefineDynamicMethod(this.dynamicMethods[num], this);
				}
				num++;
			}
		}

		// Token: 0x0601CD86 RID: 118150 RVA: 0x009D9660 File Offset: 0x009D7860
		public Delegate CreateDelegate(Type type, int methodNumber)
		{
			if ((ulong)methodNumber >= (ulong)((long)this.entryPointCnt))
			{
				throw new ArgumentOutOfRangeException("methodNumber");
			}
			MethodInfo methodInfo = this.GetMethodInfo(methodNumber);
			DynamicMethod dynamicMethod = methodInfo as DynamicMethod;
			if (!(dynamicMethod != null))
			{
				return Delegate.CreateDelegate(type, methodInfo);
			}
			return dynamicMethod.CreateDelegate(type);
		}

		// Token: 0x0601CD87 RID: 118151 RVA: 0x009D96AC File Offset: 0x009D78AC
		public MethodInfo GetMethodInfo(int methodNumber)
		{
			if ((ulong)methodNumber >= (ulong)((long)this.entryPointCnt))
			{
				throw new ArgumentOutOfRangeException("methodNumber");
			}
			if (!this.ProtectAgainstSO)
			{
				return this.GetMethodInfoInternal(methodNumber);
			}
			DynamicMethod[] array;
			if ((array = this.stackGuardedEntryPoints) == null)
			{
				array = (this.stackGuardedEntryPoints = new DynamicMethod[this.entryPointCnt]);
			}
			DynamicMethod[] array2 = array;
			DynamicMethod dynamicMethod;
			if ((dynamicMethod = array2[methodNumber]) == null)
			{
				dynamicMethod = (array2[methodNumber] = MethodCollection.CreateStackGuardedWrapper(this.GetMethodInfoInternal(methodNumber)));
			}
			return dynamicMethod;
		}

		// Token: 0x0601CD88 RID: 118152 RVA: 0x009D9717 File Offset: 0x009D7917
		private MethodInfo GetMethodInfoInternal(int methodNumber)
		{
			if (this.staticMethods != null)
			{
				return this.staticMethods[methodNumber];
			}
			if (this.dynamicMethods == null)
			{
				this.CreateDynamicMethods();
			}
			return this.ResolveMethodDef(methodNumber);
		}

		// Token: 0x0601CD89 RID: 118153 RVA: 0x009D9744 File Offset: 0x009D7944
		private static DynamicMethod CreateStackGuardedWrapper(MethodInfo methInfo)
		{
			ParameterInfo[] parameters = methInfo.GetParameters();
			Type[] array = new Type[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].ParameterType;
			}
			DynamicMethod dynamicMethod = new DynamicMethod(methInfo.Name + "_StackGuarded", methInfo.ReturnType, array, typeof(MethodCollection.MethodDescription), true);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator(16);
			ilgenerator.Emit(OpCodes.Call, typeof(NativeMethod).GetMethod("SetStackBarrier"));
			ilgenerator.Emit(OpCodes.Jmp, methInfo);
			return dynamicMethod;
		}

		// Token: 0x0601CD8A RID: 118154 RVA: 0x009D97DC File Offset: 0x009D79DC
		void IDeserializationCallback.OnDeserialization(object sender)
		{
			if (this.tokenToMemberInfo != null)
			{
				this.memberInfoToToken = new Dictionary<MemberInfo, int>(this.tokenToMemberInfo.Length);
				int baseMemberRefCount = this.GetBaseMemberRefCount();
				foreach (MemberInfo memberInfo in this.tokenToMemberInfo)
				{
					this.memberInfoToToken[memberInfo] = baseMemberRefCount++;
				}
			}
		}

		// Token: 0x0601CD8B RID: 118155 RVA: 0x009D9838 File Offset: 0x009D7A38
		internal MethodCollection(SerializationInfo info, StreamingContext context, SerializationReader reader)
		{
			this.ProtectAgainstSO = true;
			base..ctor();
			this.tokenToMemberInfo = (MemberInfo[])info.GetValue("M", typeof(MemberInfo[]));
			bool flag = reader == null;
			if (flag)
			{
				reader = new SerializationReader(info, 19521);
			}
			this.entryPointCnt = reader.ReadInt32Encoded();
			this.guid = reader.ReadGuid();
			Guid guid = reader.ReadGuid();
			if (guid != Guid.Empty)
			{
				IMethodCollectionResolver methodCollectionResolver = context.Context as IMethodCollectionResolver;
				if (methodCollectionResolver == null)
				{
					throw new Exception("StreamingContext object must implement IMethodCollectionResolver interface.");
				}
				this.baseMethodColl = methodCollectionResolver.ResolveGuid(guid);
				if (this.baseMethodColl == null)
				{
					throw new Exception("Cannot resolve the base Guid.");
				}
			}
			this.methNames = reader.ReadStringArray();
			this.tokenToString = reader.ReadStringArray();
			this.deltaStatus = reader.ReadDeltaStatusArray();
			this.methDescriptions = new List<MethodCollection.MethodDescription>(reader.ReadInt32Encoded());
			for (int i = 0; i < this.methDescriptions.Capacity; i++)
			{
				bool flag2 = this.deltaStatus == null || this.deltaStatus[i] == DeltaStatus.DifferentBody;
				this.methDescriptions.Add(flag2 ? new MethodCollection.MethodDescription(reader) : null);
			}
			if (flag && !reader.EndOfStream())
			{
				throw new FormatException("Unread data left in the stream.");
			}
			if (this.tokenToString != null)
			{
				this.stringToToken = new Dictionary<string, int>(this.tokenToString.Length);
				int baseStringCount = this.GetBaseStringCount();
				foreach (string text in this.tokenToString)
				{
					this.stringToToken[text] = baseStringCount++;
				}
			}
		}

		// Token: 0x0601CD8C RID: 118156 RVA: 0x009D99D8 File Offset: 0x009D7BD8
		private MethodCollection(SerializationInfo info, StreamingContext context)
			: this(info, context, null)
		{
		}

		// Token: 0x0601CD8D RID: 118157 RVA: 0x009D99E4 File Offset: 0x009D7BE4
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		internal void GetObjectData(SerializationInfo info, StreamingContext context, SerializationWriter writer)
		{
			this.CreateMethodDescriptions();
			info.AddValue("M", this.tokenToMemberInfo, typeof(MemberInfo[]));
			writer.WriteInt32Encoded(this.entryPointCnt);
			writer.WriteGuid(this.guid);
			writer.WriteGuid((this.baseMethodColl != null) ? this.baseMethodColl.guid : Guid.Empty);
			writer.WriteStringArray(this.methNames);
			writer.WriteStringArray(this.tokenToString);
			writer.WriteDeltaStatusArray(this.deltaStatus);
			writer.WriteInt32Encoded(this.methDescriptions.Count);
			foreach (MethodCollection.MethodDescription methodDescription in this.methDescriptions)
			{
				if (methodDescription != null)
				{
					methodDescription.GetObjectData(writer);
				}
			}
		}

		// Token: 0x0601CD8E RID: 118158 RVA: 0x009D9AC8 File Offset: 0x009D7CC8
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			SerializationWriter serializationWriter = new SerializationWriter(19521);
			this.GetObjectData(info, context, serializationWriter);
			serializationWriter.Flush(info);
		}

		// Token: 0x04018044 RID: 98372
		protected const int FormatSignature = 19521;

		// Token: 0x04018045 RID: 98373
		private const string StartViewString = "<xsl:template match=\"View[";

		// Token: 0x04018046 RID: 98374
		private const string StartRowString = "<xsl:template match=\"Row[";

		// Token: 0x04018047 RID: 98375
		private const string TemplateType = "List/@TemplateType='";

		// Token: 0x04018048 RID: 98376
		private const string TemplateType2 = "../../@TemplateType='";

		// Token: 0x04018049 RID: 98377
		private const string BaseViewIDString = "@BaseViewID='";

		// Token: 0x0401804A RID: 98378
		private const string BaseViewIDString2 = "../../@BaseViewID='";

		// Token: 0x0401804B RID: 98379
		private const string BaseViewStyleString = "ViewStyle/@ID='";

		// Token: 0x0401804C RID: 98380
		private const string BaseViewStyleString2 = "../../@ViewStyleID='";

		// Token: 0x0401804D RID: 98381
		public static TraceLevel TraceLevel = TraceLevel.Off;

		// Token: 0x0401804E RID: 98382
		public readonly bool ProtectAgainstSO;

		// Token: 0x0401804F RID: 98383
		private static readonly bool ForceDynamizationOfBaseMethods = true;

		// Token: 0x04018050 RID: 98384
		private List<MethodInfo> staticMethods;

		// Token: 0x04018051 RID: 98385
		private DynamicMethod[] stackGuardedEntryPoints;

		// Token: 0x04018052 RID: 98386
		private int entryPointCnt;

		// Token: 0x04018053 RID: 98387
		private Guid guid;

		// Token: 0x04018054 RID: 98388
		private MethodCollection baseMethodColl;

		// Token: 0x04018055 RID: 98389
		private Dictionary<MethodInfo, int> methTokens;

		// Token: 0x04018056 RID: 98390
		private int tokenCnt;

		// Token: 0x04018057 RID: 98391
		private Queue<int> queue;

		// Token: 0x04018058 RID: 98392
		private string[] methNames;

		// Token: 0x04018059 RID: 98393
		private List<Assembly> assemblies;

		// Token: 0x0401805A RID: 98394
		private string _baseViewID;

		// Token: 0x0401805B RID: 98395
		private string _templateType;

		// Token: 0x0401805C RID: 98396
		private string _viewStyleID;

		// Token: 0x0401805D RID: 98397
		private List<MethodCollection.MethodDescription> methDescriptions;

		// Token: 0x0401805E RID: 98398
		private DeltaStatus[] deltaStatus;

		// Token: 0x0401805F RID: 98399
		private Dictionary<MemberInfo, int> memberInfoToToken;

		// Token: 0x04018060 RID: 98400
		private MemberInfo[] tokenToMemberInfo;

		// Token: 0x04018061 RID: 98401
		private Dictionary<string, int> stringToToken;

		// Token: 0x04018062 RID: 98402
		private string[] tokenToString;

		// Token: 0x04018063 RID: 98403
		private DynamicMethod[] dynamicMethods;

		// Token: 0x02002E95 RID: 11925
		private class MethodDescription
		{
			// Token: 0x17009594 RID: 38292
			// (get) Token: 0x0601CD90 RID: 118160 RVA: 0x009D9AFE File Offset: 0x009D7CFE
			public string Name
			{
				get
				{
					return this.name;
				}
			}

			// Token: 0x17009595 RID: 38293
			// (get) Token: 0x0601CD91 RID: 118161 RVA: 0x009D9B06 File Offset: 0x009D7D06
			public int ILSize
			{
				get
				{
					return this.ilCode.Length;
				}
			}

			// Token: 0x0601CD92 RID: 118162 RVA: 0x009D9B10 File Offset: 0x009D7D10
			public MethodDescription(MethodInfo methInfo, MethodCollection methodColl)
			{
				if (methInfo == null)
				{
					throw new ArgumentNullException();
				}
				if (!methInfo.IsStatic)
				{
					throw new InvalidOperationException(SPResource.GetString("ExpectStaticMethod", new object[0]));
				}
				if (methInfo.IsGenericMethod)
				{
					throw new NotSupportedException(SPResource.GetString("ExpectNonGenericMethod", new object[0]));
				}
				if (methInfo.CallingConvention == CallingConventions.VarArgs)
				{
					throw new NotSupportedException(SPResource.GetString("CallConventionNotSupported", new object[0]));
				}
				MethodBody methodBody = methInfo.GetMethodBody();
				if (methodBody == null)
				{
					throw new InvalidOperationException(SPResource.GetString("ExpectMethodBody", new object[0]));
				}
				this.name = methInfo.Name;
				this.returnTypeToken = methodColl.GetTokenFor(methInfo.ReturnType);
				this.paramTypeTokens = MethodCollection.MethodDescription.GetParameterTypes(methInfo, methodColl);
				this.localTypeTokens = MethodCollection.MethodDescription.GetLocalVariables(methodBody, methodColl, out this.localPinFlags);
				this.initLocals = methodBody.InitLocals;
				this.maxStackSize = methodBody.MaxStackSize;
				this.ilCode = methodBody.GetILAsByteArray();
				List<int> list;
				this.ehTable = MethodCollection.MethodDescription.GetExceptions(methodBody, methodColl, out list);
				this.fixup = MethodCollection.MethodDescription.GetFixupTable(this.ilCode, list, new TokenResolver(methInfo), methodColl);
			}

			// Token: 0x0601CD93 RID: 118163 RVA: 0x009D9C38 File Offset: 0x009D7E38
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

			// Token: 0x0601CD94 RID: 118164 RVA: 0x009D9C78 File Offset: 0x009D7E78
			private static int[] GetLocalVariables(MethodBody body, MethodCollection methodColl, out BitArray pinFlags)
			{
				int[] array = new int[body.LocalVariables.Count];
				bool[] array2 = new bool[body.LocalVariables.Count];
				int num = 0;
				foreach (LocalVariableInfo localVariableInfo in body.LocalVariables)
				{
					array[num] = methodColl.GetTokenFor(localVariableInfo.LocalType);
					array2[num] = localVariableInfo.IsPinned;
					num++;
				}
				pinFlags = new BitArray(array2);
				return array;
			}

			// Token: 0x0601CD95 RID: 118165 RVA: 0x009D9D0C File Offset: 0x009D7F0C
			private static int[] GetFixupTable(byte[] ilCode, List<int> ehFixup, ITokenResolver resolver, MethodCollection methodColl)
			{
				List<int> list = new List<int>();
				foreach (ILInstruction ilinstruction in new ILReader(ilCode, resolver))
				{
					MemberInfo memberInfo = null;
					string text = null;
					OperandType operandType = ilinstruction.OpCode.OperandType;
					if (operandType != OperandType.InlineField)
					{
						if (operandType != OperandType.InlineMethod)
						{
							switch (operandType)
							{
							case OperandType.InlineSig:
								throw new NotImplementedException(SPResource.GetString("CallInstructionNotSupported", new object[0]));
							case OperandType.InlineString:
								text = ((InlineStringInstruction)ilinstruction).StringLiteral;
								break;
							case OperandType.InlineSwitch:
								continue;
							case OperandType.InlineTok:
								memberInfo = ((InlineTokInstruction)ilinstruction).Member;
								break;
							case OperandType.InlineType:
								memberInfo = ((InlineTypeInstruction)ilinstruction).Type;
								break;
							default:
								continue;
							}
						}
						else
						{
							memberInfo = ((InlineMethodInstruction)ilinstruction).Method;
						}
					}
					else
					{
						memberInfo = ((InlineFieldInstruction)ilinstruction).Field;
					}
					list.Add(ilinstruction.Offset + ilinstruction.OpCode.Size);
					list.Add((memberInfo != null) ? methodColl.GetTokenFor(memberInfo) : methodColl.GetTokenFor(text));
					MethodCollection.MethodDescription.OverwriteToken(ilCode, ilinstruction.Offset + ilinstruction.OpCode.Size, 0);
				}
				if (ehFixup != null)
				{
					list.Add(0);
					list.Add(0);
					list.AddRange(ehFixup);
				}
				return list.ToArray();
			}

			// Token: 0x0601CD96 RID: 118166 RVA: 0x009D9E84 File Offset: 0x009D8084
			private static void WriteInt32(byte[] array, int offset, int value)
			{
				array[offset++] = (byte)value;
				array[offset++] = (byte)(value >> 8);
				array[offset++] = (byte)(value >> 16);
				array[offset] = (byte)(value >> 24);
			}

			// Token: 0x0601CD97 RID: 118167 RVA: 0x009D9EB4 File Offset: 0x009D80B4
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
				bool flag;
				byte[] array;
				int num3;
				checked
				{
					int num2 = 4 + 12 * count;
					flag = num2 < 256;
					foreach (ExceptionHandlingClause exceptionHandlingClause in exceptionHandlingClauses)
					{
						if (exceptionHandlingClause.TryOffset + num >= 256 || exceptionHandlingClause.HandlerOffset + num >= 256 || exceptionHandlingClause.TryLength >= 65536 || exceptionHandlingClause.HandlerLength >= 65536)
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
					array[0] = (flag ? 1 : 65);
					MethodCollection.MethodDescription.WriteInt32(array, 1, num2);
					num3 = 4;
				}
				foreach (ExceptionHandlingClause exceptionHandlingClause2 in exceptionHandlingClauses)
				{
					MethodCollection.MethodDescription.WriteInt32(array, num3, (int)exceptionHandlingClause2.Flags);
					num3 += (flag ? 2 : 4);
					MethodCollection.MethodDescription.WriteInt32(array, num3, checked(exceptionHandlingClause2.TryOffset + num));
					num3 += (flag ? 2 : 4);
					MethodCollection.MethodDescription.WriteInt32(array, num3, exceptionHandlingClause2.TryLength);
					num3 += (flag ? 1 : 4);
					MethodCollection.MethodDescription.WriteInt32(array, num3, checked(exceptionHandlingClause2.HandlerOffset + num));
					num3 += (flag ? 2 : 4);
					MethodCollection.MethodDescription.WriteInt32(array, num3, exceptionHandlingClause2.HandlerLength);
					num3 += (flag ? 1 : 4);
					switch (exceptionHandlingClause2.Flags)
					{
					case ExceptionHandlingClauseOptions.Clause:
						ehFixup.Add(num3);
						ehFixup.Add(methodColl.GetTokenFor(exceptionHandlingClause2.CatchType));
						break;
					case ExceptionHandlingClauseOptions.Filter:
						MethodCollection.MethodDescription.WriteInt32(array, num3, checked(exceptionHandlingClause2.FilterOffset + num));
						break;
					case ExceptionHandlingClauseOptions.Fault:
						throw new NotSupportedException("DynamicMethod does not support fault clauses.");
					}
					num3 += 4;
				}
				return array;
			}

			// Token: 0x0601CD98 RID: 118168 RVA: 0x009DA10C File Offset: 0x009D830C
			public DynamicMethod DeclareDynamicMethod(MethodCollection methodColl)
			{
				Type type = (Type)methodColl.ResolveToken(this.returnTypeToken);
				Type[] array = new Type[this.paramTypeTokens.Length];
				int num = 0;
				foreach (int num2 in this.paramTypeTokens)
				{
					array[num++] = (Type)methodColl.ResolveToken(num2);
				}
				return new DynamicMethod(this.name, type, array, typeof(MethodCollection.MethodDescription), true);
			}

			// Token: 0x0601CD99 RID: 118169 RVA: 0x009DA188 File Offset: 0x009D8388
			public void DefineDynamicMethod(DynamicMethod dm, MethodCollection methodColl)
			{
				DynamicILInfo dynamicILInfo = dm.GetDynamicILInfo();
				MethodCollection.MethodDescription.SetLocalSignature(dynamicILInfo, this.localTypeTokens, this.localPinFlags, methodColl);
				dm.InitLocals = this.initLocals;
				MethodCollection.MethodDescription.SetCode(dynamicILInfo, this.fixup, this.ilCode, this.ehTable, this.maxStackSize, methodColl);
			}

			// Token: 0x0601CD9A RID: 118170 RVA: 0x009DA1DC File Offset: 0x009D83DC
			private static void SetLocalSignature(DynamicILInfo ilInfo, int[] localTypeTokens, BitArray localVarPinFlags, MethodCollection methodColl)
			{
				SignatureHelper localVarSigHelper = SignatureHelper.GetLocalVarSigHelper();
				int num = 0;
				foreach (int num2 in localTypeTokens)
				{
					localVarSigHelper.AddArgument((Type)methodColl.ResolveToken(num2), localVarPinFlags[num++]);
				}
				ilInfo.SetLocalSignature(localVarSigHelper.GetSignature());
			}

			// Token: 0x0601CD9B RID: 118171 RVA: 0x009DA234 File Offset: 0x009D8434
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
					MethodCollection.MethodDescription.OverwriteToken(ilCode, 1, ilInfo.GetTokenFor(typeof(NativeMethod).GetMethod("CheckForSufficientStack").MethodHandle));
				}
				for (int i = 0; i < fixup.Length; i += 2)
				{
					int num2 = fixup[i];
					if (num2 == 0)
					{
						i += 2;
						IL_01E5:
						while (i < fixup.Length)
						{
							int num3 = fixup[i];
							object obj = methodColl.ResolveToken(fixup[i + 1]);
							int tokenFor = ilInfo.GetTokenFor(((Type)obj).TypeHandle);
							MethodCollection.MethodDescription.OverwriteToken(ehTable, num3, tokenFor);
							i += 2;
						}
						ilInfo.SetCode(ilCode, maxStackSize);
						ilInfo.SetExceptions(ehTable);
						return;
					}
					object obj2 = methodColl.ResolveToken(fixup[i + 1]);
					MemberInfo memberInfo = obj2 as MemberInfo;
					int num4;
					if (memberInfo != null)
					{
						if (memberInfo.MemberType == MemberTypes.TypeInfo || memberInfo.MemberType == MemberTypes.NestedType)
						{
							Type type = memberInfo as Type;
							num4 = ilInfo.GetTokenFor(type.TypeHandle);
						}
						else if (memberInfo.MemberType == MemberTypes.Method || memberInfo.MemberType == MemberTypes.Constructor)
						{
							DynamicMethod dynamicMethod = memberInfo as DynamicMethod;
							if (dynamicMethod != null)
							{
								num4 = ilInfo.GetTokenFor(dynamicMethod);
							}
							else
							{
								MethodBase methodBase = memberInfo as MethodBase;
								num4 = ilInfo.GetTokenFor(methodBase.MethodHandle, methodBase.DeclaringType.TypeHandle);
							}
						}
						else
						{
							if (memberInfo.MemberType != MemberTypes.Field)
							{
								throw new Exception("ResolveToken returned unexpected object type.");
							}
							FieldInfo fieldInfo = memberInfo as FieldInfo;
							num4 = ilInfo.GetTokenFor(fieldInfo.FieldHandle);
						}
					}
					else
					{
						string text;
						if ((text = obj2 as string) == null)
						{
							throw new Exception("ResolveToken returned unexpected object type.");
						}
						num4 = ilInfo.GetTokenFor(text);
					}
					MethodCollection.MethodDescription.OverwriteToken(ilCode, num + num2, num4);
				}
				goto IL_01E5;
			}

			// Token: 0x0601CD9C RID: 118172 RVA: 0x009DA43C File Offset: 0x009D863C
			private static void OverwriteToken(byte[] ilCode, int offset, int token)
			{
				ilCode[offset++] = (byte)token;
				ilCode[offset++] = (byte)(token >> 8);
				ilCode[offset++] = (byte)(token >> 16);
				ilCode[offset] = (byte)(token >> 24);
			}

			// Token: 0x0601CD9D RID: 118173 RVA: 0x009DA46C File Offset: 0x009D866C
			public static bool AreIdentical(MethodCollection.MethodDescription methA, MethodCollection methAColl, MethodCollection.MethodDescription methB, MethodCollection methBColl, out List<int> callees)
			{
				List<int> list = null;
				callees = null;
				if (methA.ilCode.Length != methB.ilCode.Length || methA.fixup.Length != methB.fixup.Length || methA.name != methB.name || methA.paramTypeTokens.Length != methB.paramTypeTokens.Length || methA.localTypeTokens.Length != methB.localTypeTokens.Length || methA.initLocals != methB.initLocals || methA.maxStackSize != methB.maxStackSize)
				{
					return false;
				}
				int num = ((methA.ehTable == null) ? 0 : methA.ehTable.Length);
				int num2 = ((methB.ehTable == null) ? 0 : methB.ehTable.Length);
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
					if (type == TokenType.MethodDef)
					{
						if (num5 != num6)
						{
							return false;
						}
						if (list == null)
						{
							list = new List<int>();
						}
						list.Add(Token.GetNumber(num5));
					}
					else if (type == TokenType.MemberRef)
					{
						if (!methAColl.ResolveToken(num5).Equals(methBColl.ResolveToken(num6)))
						{
							return false;
						}
					}
					else
					{
						if (type != TokenType.String)
						{
							throw new Exception("Unexpected token type.");
						}
						if (methAColl.ResolveToken(num5) != methBColl.ResolveToken(num6))
						{
							return false;
						}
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

			// Token: 0x0601CD9E RID: 118174 RVA: 0x009DA704 File Offset: 0x009D8904
			public MethodDescription(SerializationReader reader)
			{
				this.name = reader.ReadString();
				this.returnTypeToken = reader.ReadTypeToken();
				this.paramTypeTokens = reader.ReadTypeTokenArray();
				this.localTypeTokens = reader.ReadTypeTokenArray();
				this.localPinFlags = new BitArray(reader.ReadByteArray());
				this.initLocals = reader.ReadBoolean();
				this.maxStackSize = reader.ReadInt32Encoded();
				this.ilCode = reader.ReadByteArray();
				this.ehTable = reader.ReadByteArray();
				this.fixup = reader.ReadFixupArray();
			}

			// Token: 0x0601CD9F RID: 118175 RVA: 0x009DA794 File Offset: 0x009D8994
			public void GetObjectData(SerializationWriter writer)
			{
				writer.Write(this.name);
				writer.WriteTypeToken(this.returnTypeToken);
				writer.WriteTypeTokenArray(this.paramTypeTokens);
				writer.WriteTypeTokenArray(this.localTypeTokens);
				byte[] array = new byte[(this.localPinFlags.Length - 1 >> 3) + 1];
				this.localPinFlags.CopyTo(array, 0);
				writer.WriteByteArray(array);
				writer.Write(this.initLocals);
				writer.WriteInt32Encoded(this.maxStackSize);
				writer.WriteByteArray(this.ilCode);
				writer.WriteByteArray(this.ehTable);
				writer.WriteFixupArray(this.fixup);
			}

			// Token: 0x04018064 RID: 98404
			private const int SOProtectionSize = 5;

			// Token: 0x04018065 RID: 98405
			private string name;

			// Token: 0x04018066 RID: 98406
			private int returnTypeToken;

			// Token: 0x04018067 RID: 98407
			private int[] paramTypeTokens;

			// Token: 0x04018068 RID: 98408
			private int[] localTypeTokens;

			// Token: 0x04018069 RID: 98409
			private BitArray localPinFlags;

			// Token: 0x0401806A RID: 98410
			private bool initLocals;

			// Token: 0x0401806B RID: 98411
			private int maxStackSize;

			// Token: 0x0401806C RID: 98412
			private byte[] ilCode;

			// Token: 0x0401806D RID: 98413
			private byte[] ehTable;

			// Token: 0x0401806E RID: 98414
			private int[] fixup;
		}
	}
}
