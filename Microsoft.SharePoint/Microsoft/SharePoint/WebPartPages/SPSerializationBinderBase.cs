using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003011 RID: 12305
	internal abstract class SPSerializationBinderBase : SerializationBinder
	{
		// Token: 0x0601DCA9 RID: 122025 RVA: 0x00A4B59A File Offset: 0x00A4979A
		internal SPSerializationBinderBase()
		{
			this.m_controlCompatMode = SafeModeSettings.SafeModeDefaults.ControlCompatMode;
		}

		// Token: 0x17009928 RID: 39208
		// (get) Token: 0x0601DCAA RID: 122026 RVA: 0x00A4B5B2 File Offset: 0x00A497B2
		internal bool ControlCompatMode
		{
			get
			{
				return this.m_controlCompatMode;
			}
		}

		// Token: 0x0601DCAB RID: 122027
		protected abstract void IsAllowedType(Type type);

		// Token: 0x0601DCAC RID: 122028 RVA: 0x00A4B5BC File Offset: 0x00A497BC
		public override Type BindToType(string assemblyName, string typeName)
		{
			Type type;
			if (!string.IsNullOrEmpty(assemblyName))
			{
				Assembly assembly = Assembly.Load(assemblyName);
				type = assembly.GetType(typeName, true);
			}
			else
			{
				type = Type.GetType(typeName, true);
			}
			this.CheckIfAllowedType(type);
			return type;
		}

		// Token: 0x0601DCAD RID: 122029 RVA: 0x00A4B5F5 File Offset: 0x00A497F5
		public override void BindToName(Type serializedType, out string assembly, out string typeName)
		{
			assembly = null;
			typeName = null;
			this.CheckIfAllowedType(serializedType);
		}

		// Token: 0x0601DCAE RID: 122030 RVA: 0x00A4B604 File Offset: 0x00A49804
		private void CheckIfAllowedType(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (!type.IsEnum && !this.IsTokenHandledType(type))
			{
				this.IsAllowedType(type);
			}
		}

		// Token: 0x0601DCAF RID: 122031 RVA: 0x00A4B634 File Offset: 0x00A49834
		private bool IsTokenHandledType(Type type)
		{
			Dictionary<string, string> tokenHandledTypeDictionary = SPSerializationBinderBase.GetTokenHandledTypeDictionary();
			if (tokenHandledTypeDictionary != null)
			{
				string text = SPSerializationBinderBase.MakeTypeInfoCacheKey(type);
				string text2;
				if (tokenHandledTypeDictionary.TryGetValue(text, out text2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601DCB0 RID: 122032 RVA: 0x00A4B65F File Offset: 0x00A4985F
		private static Dictionary<string, string> GetTokenHandledTypeDictionary()
		{
			if (SPSerializationBinderBase.s_tokenHandledDictionary == null)
			{
				SPSerializationBinderBase.s_tokenHandledDictionary = SPSerializationBinderBase.BuildTokenHandledTypeDictionary();
			}
			return SPSerializationBinderBase.s_tokenHandledDictionary;
		}

		// Token: 0x0601DCB1 RID: 122033 RVA: 0x00A4B678 File Offset: 0x00A49878
		private static Dictionary<string, string> BuildTokenHandledTypeDictionary()
		{
			Type[] array = new Type[]
			{
				typeof(object),
				typeof(short),
				typeof(int),
				typeof(string),
				typeof(bool),
				typeof(byte),
				typeof(char),
				typeof(DateTime),
				typeof(double),
				typeof(float),
				typeof(Color),
				typeof(Pair),
				typeof(Triplet),
				typeof(Array),
				typeof(ArrayList),
				typeof(Hashtable),
				typeof(HybridDictionary),
				typeof(Unit),
				typeof(IndexedString),
				typeof(Type),
				typeof(Nullable),
				typeof(Nullable<>),
				typeof(Guid)
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>(array.Length);
			foreach (Type type in array)
			{
				dictionary.Add(SPSerializationBinderBase.MakeTypeInfoCacheKey(type), null);
			}
			new ReflectionPermission(PermissionState.Unrestricted).Assert();
			try
			{
				Assembly assembly = typeof(string).Assembly;
				SPSerializationBinderBase.AddInternalAssemblyTypeToTokens(dictionary, assembly, "System.RuntimeType");
				SPSerializationBinderBase.AddInternalAssemblyTypeToTokens(dictionary, assembly, "System.UnitySerializationHolder");
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return dictionary;
		}

		// Token: 0x0601DCB2 RID: 122034 RVA: 0x00A4B860 File Offset: 0x00A49A60
		private static string MakeTypeInfoCacheKey(Type type)
		{
			return string.Concat(new object[]
			{
				type.Assembly.FullName,
				'|',
				type.Namespace,
				'|',
				type.Name
			});
		}

		// Token: 0x0601DCB3 RID: 122035 RVA: 0x00A4B8B0 File Offset: 0x00A49AB0
		private static void AddInternalAssemblyTypeToTokens(Dictionary<string, string> tokenDictionary, Assembly assembly, string typeFullName)
		{
			Type type = assembly.GetType(typeFullName, false);
			if (null == type)
			{
				ULS.SendTraceTag(3981592U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Failed to GetType to Add to serialization token dictionary for type. {0}", new object[] { typeFullName });
				return;
			}
			tokenDictionary.Add(SPSerializationBinderBase.MakeTypeInfoCacheKey(type), null);
		}

		// Token: 0x04018F42 RID: 102210
		private bool m_controlCompatMode;

		// Token: 0x04018F43 RID: 102211
		private static Dictionary<string, string> s_tokenHandledDictionary;
	}
}
