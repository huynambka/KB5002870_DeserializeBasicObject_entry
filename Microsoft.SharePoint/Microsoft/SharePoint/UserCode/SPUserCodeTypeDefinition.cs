using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F51 RID: 8017
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodeTypeDefinition : SPAutoSerializingObject, IEquatable<SPUserCodeTypeDefinition>
	{
		// Token: 0x06013D3C RID: 81212 RVA: 0x007AFA18 File Offset: 0x007ADC18
		public SPUserCodeTypeDefinition()
		{
		}

		// Token: 0x06013D3D RID: 81213 RVA: 0x007AFA20 File Offset: 0x007ADC20
		public bool Equals(SPUserCodeTypeDefinition typeDefinition)
		{
			return !object.ReferenceEquals(typeDefinition, null) && (string.Compare(typeDefinition.ModuleFileName, this.m_moduleFileName, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(typeDefinition.TypeNamespace, this.m_typeNamespace, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(typeDefinition.TypeName, this.m_typeName, StringComparison.OrdinalIgnoreCase) == 0);
		}

		// Token: 0x06013D3E RID: 81214 RVA: 0x007AFA77 File Offset: 0x007ADC77
		public static bool operator ==(SPUserCodeTypeDefinition typeDefinition1, SPUserCodeTypeDefinition typeDefinition2)
		{
			return (object.ReferenceEquals(typeDefinition1, null) && object.ReferenceEquals(typeDefinition2, null)) || (!object.ReferenceEquals(typeDefinition1, null) && typeDefinition1.Equals(typeDefinition2));
		}

		// Token: 0x06013D3F RID: 81215 RVA: 0x007AFA9F File Offset: 0x007ADC9F
		public static bool operator !=(SPUserCodeTypeDefinition typeDefinition1, SPUserCodeTypeDefinition typeDefinition2)
		{
			return !(typeDefinition1 == typeDefinition2);
		}

		// Token: 0x06013D40 RID: 81216 RVA: 0x007AFAAC File Offset: 0x007ADCAC
		public override bool Equals(object typeDefintionObject)
		{
			SPUserCodeTypeDefinition spuserCodeTypeDefinition = typeDefintionObject as SPUserCodeTypeDefinition;
			return !object.ReferenceEquals(spuserCodeTypeDefinition, null) && this.Equals(spuserCodeTypeDefinition);
		}

		// Token: 0x06013D41 RID: 81217 RVA: 0x007AFAD2 File Offset: 0x007ADCD2
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06013D42 RID: 81218 RVA: 0x007AFAE0 File Offset: 0x007ADCE0
		private static void Validate(string moduleFileName, string typeNamespace, string typeName, bool shouldIgnore)
		{
			char[] array = new char[] { '|', '*' };
			int num = moduleFileName.IndexOfAny(array);
			if (-1 != num)
			{
				throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					moduleFileName,
					moduleFileName[num]
				}));
			}
			num = typeNamespace.IndexOfAny(array);
			if (-1 != num)
			{
				throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					typeNamespace,
					typeNamespace[num]
				}));
			}
			num = typeName.IndexOfAny(new char[] { '|' });
			if (-1 != num)
			{
				throw new ArgumentException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					typeName,
					typeName[num]
				}));
			}
			if (!moduleFileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SPResource.GetString("SPUserCodeTypeDefinitionModuleFilenNameMustEndWithDll", new object[0]));
			}
			if (shouldIgnore)
			{
				if (SPUserCodeTypeDefinition.TypeNameIsWildCard(typeName))
				{
					throw new ArgumentException(SPResource.GetString("SPUserCodeTypeDefinitionCannotIgnoreWildcard", new object[0]));
				}
				SPUserCodeTypeDefinition.LoadType(moduleFileName, typeNamespace, typeName);
			}
		}

		// Token: 0x06013D43 RID: 81219 RVA: 0x007AFC0C File Offset: 0x007ADE0C
		public SPUserCodeTypeDefinition(string moduleFileName, string typeNamespace, string typeName, bool isSafe)
		{
			this.Initialize(moduleFileName, typeNamespace, typeName, isSafe, false);
		}

		// Token: 0x06013D44 RID: 81220 RVA: 0x007AFC20 File Offset: 0x007ADE20
		public SPUserCodeTypeDefinition(string moduleFileName, string typeNamespace, string typeName, bool isSafe, bool shouldIgnore)
		{
			this.Initialize(moduleFileName, typeNamespace, typeName, isSafe, shouldIgnore);
		}

		// Token: 0x17005F9F RID: 24479
		// (get) Token: 0x06013D45 RID: 81221 RVA: 0x007AFC35 File Offset: 0x007ADE35
		public string TypeNamespace
		{
			get
			{
				return this.m_typeNamespace;
			}
		}

		// Token: 0x17005FA0 RID: 24480
		// (get) Token: 0x06013D46 RID: 81222 RVA: 0x007AFC3D File Offset: 0x007ADE3D
		public string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x17005FA1 RID: 24481
		// (get) Token: 0x06013D47 RID: 81223 RVA: 0x007AFC45 File Offset: 0x007ADE45
		public string ModuleFileName
		{
			get
			{
				return this.m_moduleFileName;
			}
		}

		// Token: 0x17005FA2 RID: 24482
		// (get) Token: 0x06013D48 RID: 81224 RVA: 0x007AFC4D File Offset: 0x007ADE4D
		public bool IsSafe
		{
			get
			{
				return this.m_isSafe;
			}
		}

		// Token: 0x17005FA3 RID: 24483
		// (get) Token: 0x06013D49 RID: 81225 RVA: 0x007AFC55 File Offset: 0x007ADE55
		public bool ShouldIgnore
		{
			get
			{
				return this.m_shouldIgnore;
			}
		}

		// Token: 0x17005FA4 RID: 24484
		// (get) Token: 0x06013D4A RID: 81226 RVA: 0x007AFC5D File Offset: 0x007ADE5D
		internal bool IsWildCard
		{
			get
			{
				return SPUserCodeTypeDefinition.TypeNameIsWildCard(this.m_typeName);
			}
		}

		// Token: 0x17005FA5 RID: 24485
		// (get) Token: 0x06013D4B RID: 81227 RVA: 0x007AFC6C File Offset: 0x007ADE6C
		private static Dictionary<string, string> SupportedIgnoredModules
		{
			get
			{
				if (SPUserCodeTypeDefinition.s_supportedIgnoredModules == null)
				{
					Interlocked.CompareExchange<Dictionary<string, string>>(ref SPUserCodeTypeDefinition.s_supportedIgnoredModules, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
					{
						{ "mscorlib.dll", null },
						{ "Microsoft.SharePoint.dll", "Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" }
					}, null);
				}
				return SPUserCodeTypeDefinition.s_supportedIgnoredModules;
			}
		}

		// Token: 0x06013D4C RID: 81228 RVA: 0x007AFCBC File Offset: 0x007ADEBC
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Module=\"{0}\" Namespace=\"{1}\" TypeName=\"{2}\" Safe=\"{3}\" Ignore=\"{4}\"", new object[] { this.m_moduleFileName, this.m_typeNamespace, this.m_typeName, this.m_isSafe, this.m_shouldIgnore });
		}

		// Token: 0x06013D4D RID: 81229 RVA: 0x007AFD18 File Offset: 0x007ADF18
		internal string ConvertToString()
		{
			if (string.IsNullOrEmpty(this.m_moduleFileName) || string.IsNullOrEmpty(this.m_typeNamespace) || string.IsNullOrEmpty(this.m_typeName))
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}", new object[] { this.m_moduleFileName, this.m_typeNamespace, this.m_typeName, this.m_isSafe, this.m_shouldIgnore });
		}

		// Token: 0x06013D4E RID: 81230 RVA: 0x007AFD9C File Offset: 0x007ADF9C
		internal static string[] ConvertToArray(List<SPUserCodeTypeDefinition> typeDefinitions)
		{
			string[] array = null;
			if (typeDefinitions == null || typeDefinitions.Count == 0)
			{
				ULS.SendTraceTag(4813186U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "No SPUserCodeTypeDefinition(s) to serialize.");
				return null;
			}
			array = new string[typeDefinitions.Count];
			int num = 0;
			foreach (SPUserCodeTypeDefinition spuserCodeTypeDefinition in typeDefinitions)
			{
				string text = spuserCodeTypeDefinition.ConvertToString();
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(4813187U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Converted SPUserCodeTypeDefinition {0} to serialized format, but a field could not be serialized. The type definition will be ignored.", new object[] { spuserCodeTypeDefinition.ToString() });
				}
				else
				{
					array[num] = text;
					ULS.SendTraceTag(4813188U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Converted SPUserCodeTypeDefinition {0} to serialized format: {1}.", new object[]
					{
						spuserCodeTypeDefinition.ToString(),
						text
					});
					num++;
				}
			}
			return array;
		}

		// Token: 0x06013D4F RID: 81231 RVA: 0x007AFE90 File Offset: 0x007AE090
		internal static List<SPUserCodeTypeDefinition> ConvertFromArray(string[] serializedFormat)
		{
			if (serializedFormat == null || serializedFormat.Length == 0)
			{
				ULS.SendTraceTag(17118740U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "No serialized formatted SPUserCodeTypeDefinition(s) to convert.");
				return null;
			}
			char[] array = new char[] { '|' };
			List<SPUserCodeTypeDefinition> list = new List<SPUserCodeTypeDefinition>();
			foreach (string text in serializedFormat)
			{
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(17118741U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Unable to convert serialized format {0} to a new SPUserCodeTypeDefinition object because the serialized item is empty or null.");
				}
				else
				{
					string[] array2 = text.Split(array, 5, StringSplitOptions.RemoveEmptyEntries);
					if (array2 != null && 5 == array2.Length)
					{
						bool flag = false;
						if (string.Compare("True", array2[3], StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag = true;
						}
						bool flag2 = false;
						if (string.Compare("True", array2[4], StringComparison.OrdinalIgnoreCase) == 0)
						{
							flag2 = true;
						}
						SPUserCodeTypeDefinition spuserCodeTypeDefinition = new SPUserCodeTypeDefinition(array2[0], array2[1], array2[2], flag, flag2);
						ULS.SendTraceTag(17118742U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Converted serialized format {0} to a new SPUserCodeTypeDefinition {1}.", new object[]
						{
							text,
							spuserCodeTypeDefinition.ToString()
						});
						list.Add(spuserCodeTypeDefinition);
					}
					else
					{
						ULS.SendTraceTag(17118743U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Unable to convert serialized format {0} to a new SPUserCodeTypeDefinition object.", new object[] { text });
					}
				}
			}
			return list;
		}

		// Token: 0x06013D50 RID: 81232 RVA: 0x007AFFD4 File Offset: 0x007AE1D4
		internal static string GenerateTypeDefinitionKey(SPUserCodeTypeDefinition typeDefinitionToGetKeyFrom)
		{
			if (null == typeDefinitionToGetKeyFrom)
			{
				throw new ArgumentNullException("typeDefinitionToGetKeyFrom");
			}
			return string.Concat(new string[] { typeDefinitionToGetKeyFrom.ModuleFileName, ".", typeDefinitionToGetKeyFrom.TypeNamespace, ".", typeDefinitionToGetKeyFrom.TypeName });
		}

		// Token: 0x06013D51 RID: 81233 RVA: 0x007B0030 File Offset: 0x007AE230
		internal static string GenerateTypeDefinitionKey(Type typeToGetKeyFrom)
		{
			if (null == typeToGetKeyFrom)
			{
				throw new ArgumentNullException("typeToGetKeyFrom");
			}
			return string.Concat(new string[]
			{
				typeToGetKeyFrom.Module.Name,
				".",
				typeToGetKeyFrom.Namespace,
				".",
				typeToGetKeyFrom.Name
			});
		}

		// Token: 0x06013D52 RID: 81234 RVA: 0x007B0090 File Offset: 0x007AE290
		internal static Type LoadType(string module, string typeNamespace, string typeName)
		{
			if (string.IsNullOrEmpty(module))
			{
				throw new ArgumentNullException("module");
			}
			if (string.IsNullOrEmpty(typeNamespace))
			{
				throw new ArgumentNullException("typeNamespace");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			string text = null;
			if (!SPUserCodeTypeDefinition.IsSupportedIgnoredModule(module, out text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				Dictionary<string, string> supportedIgnoredModules = SPUserCodeTypeDefinition.SupportedIgnoredModules;
				foreach (KeyValuePair<string, string> keyValuePair in supportedIgnoredModules)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[] { keyValuePair.Key });
				}
				throw new ArgumentException(SPResource.GetString("SPUserCodeTypeDefinitionCannotIgnoreAssemblyNotSupported", new object[] { stringBuilder }));
			}
			string text2 = typeNamespace + "." + typeName;
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text2 + "," + text;
			}
			return Type.GetType(text2, true, true);
		}

		// Token: 0x06013D53 RID: 81235 RVA: 0x007B01A4 File Offset: 0x007AE3A4
		private void Initialize(string moduleFileName, string typeNamespace, string typeName, bool isSafe, bool shouldIgnore)
		{
			if (string.IsNullOrEmpty(moduleFileName))
			{
				throw new ArgumentNullException("moduleFileName");
			}
			if (string.IsNullOrEmpty(typeNamespace))
			{
				throw new ArgumentNullException("typeNamespace");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			string text = moduleFileName.Trim();
			string text2 = typeNamespace.Trim();
			string text3 = typeName.Trim();
			SPUserCodeTypeDefinition.Validate(text, text2, text3, shouldIgnore);
			this.m_moduleFileName = text;
			this.m_typeNamespace = text2;
			this.m_typeName = text3;
			this.m_isSafe = isSafe;
			this.m_shouldIgnore = shouldIgnore;
		}

		// Token: 0x06013D54 RID: 81236 RVA: 0x007B022E File Offset: 0x007AE42E
		private static bool TypeNameIsWildCard(string typeName)
		{
			return !string.IsNullOrWhiteSpace(typeName) && typeName.Equals("*", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06013D55 RID: 81237 RVA: 0x007B0248 File Offset: 0x007AE448
		private static bool IsSupportedIgnoredModule(string moduleName, out string fullyQualifiedAssemblyName)
		{
			fullyQualifiedAssemblyName = null;
			if (string.IsNullOrEmpty(moduleName))
			{
				throw new ArgumentNullException("moduleName");
			}
			Dictionary<string, string> supportedIgnoredModules = SPUserCodeTypeDefinition.SupportedIgnoredModules;
			foreach (KeyValuePair<string, string> keyValuePair in supportedIgnoredModules)
			{
				if (moduleName.Equals(keyValuePair.Key, StringComparison.OrdinalIgnoreCase))
				{
					fullyQualifiedAssemblyName = keyValuePair.Value;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400CF81 RID: 53121
		private const string SharePointAssemblyFullyQualifiedName = "Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x0400CF82 RID: 53122
		[Persisted]
		private string m_moduleFileName;

		// Token: 0x0400CF83 RID: 53123
		[Persisted]
		private string m_typeName;

		// Token: 0x0400CF84 RID: 53124
		[Persisted]
		private string m_typeNamespace;

		// Token: 0x0400CF85 RID: 53125
		[Persisted]
		private bool m_isSafe;

		// Token: 0x0400CF86 RID: 53126
		[Persisted]
		private bool m_shouldIgnore;

		// Token: 0x0400CF87 RID: 53127
		private static Dictionary<string, string> s_supportedIgnoredModules;
	}
}
