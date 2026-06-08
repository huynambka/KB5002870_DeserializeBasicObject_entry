using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint
{
	// Token: 0x020012F8 RID: 4856
	internal class SPCodeReader
	{
		// Token: 0x0600BFFC RID: 49148 RVA: 0x004DA1DD File Offset: 0x004D83DD
		internal SPCodeReader()
		{
		}

		// Token: 0x0600BFFD RID: 49149 RVA: 0x004DA1E8 File Offset: 0x004D83E8
		internal static bool IsIndexProperty(MemberInfo m)
		{
			Type declaringType = m.DeclaringType;
			PropertyInfo propertyInfo = SPCodeReader.FindIndexProperty(declaringType);
			if (propertyInfo == null)
			{
				return false;
			}
			MemberInfo setMethod = propertyInfo.GetSetMethod();
			return setMethod == m;
		}

		// Token: 0x0600BFFE RID: 49150 RVA: 0x004DA21C File Offset: 0x004D841C
		internal static PropertyInfo FindIndexProperty(Type typ)
		{
			return SPCodeReader.FindProperty(typ, SPCodeReader.s_mf, typeof(IndexAttribute));
		}

		// Token: 0x0600BFFF RID: 49151 RVA: 0x004DA234 File Offset: 0x004D8434
		private static PropertyInfo FindPropertyReal(Type typ, MemberFilter mf, object arg)
		{
			MemberInfo[] array;
			try
			{
				array = typ.FindMembers(MemberTypes.Property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty, mf, arg);
			}
			catch
			{
				return null;
			}
			if (array == null || array.Length <= 0)
			{
				return null;
			}
			return array[0] as PropertyInfo;
		}

		// Token: 0x0600C000 RID: 49152 RVA: 0x004DA280 File Offset: 0x004D8480
		private static PropertyInfo FindProperty(Type typ, MemberFilter mf, object arg)
		{
			HybridDictionary hybridDictionary;
			if (SPCodeReader.s_dictProps.Contains(typ))
			{
				hybridDictionary = SPCodeReader.s_dictProps[typ] as HybridDictionary;
				if (hybridDictionary.Contains(arg))
				{
					return hybridDictionary[arg] as PropertyInfo;
				}
			}
			else
			{
				hybridDictionary = new HybridDictionary();
				SPCodeReader.s_dictProps[typ] = hybridDictionary;
			}
			PropertyInfo propertyInfo = SPCodeReader.FindPropertyReal(typ, mf, arg);
			hybridDictionary[arg] = propertyInfo;
			return propertyInfo;
		}

		// Token: 0x0600C001 RID: 49153 RVA: 0x004DA2EC File Offset: 0x004D84EC
		private static bool HasCustomAttribute(MemberInfo m, object o)
		{
			HybridDictionary hybridDictionary;
			if (SPCodeReader.s_dictCustAttribs.Contains(m))
			{
				hybridDictionary = SPCodeReader.s_dictCustAttribs[m] as HybridDictionary;
				if (hybridDictionary.Contains(o))
				{
					return (bool)hybridDictionary[o];
				}
			}
			else
			{
				hybridDictionary = new HybridDictionary();
				SPCodeReader.s_dictCustAttribs[m] = hybridDictionary;
			}
			object[] customAttributes = m.GetCustomAttributes(o as Type, false);
			bool flag = customAttributes.Length > 0;
			hybridDictionary[o] = flag;
			return flag;
		}

		// Token: 0x0600C002 RID: 49154 RVA: 0x004DA368 File Offset: 0x004D8568
		private static bool HasNoParameters(MemberInfo m, object o)
		{
			MethodBase methodBase = m as MethodBase;
			return methodBase != null && methodBase.GetParameters().Length == 0;
		}

		// Token: 0x0600C003 RID: 49155 RVA: 0x004DA394 File Offset: 0x004D8594
		private static ConstructorInfo FindConstructor(Type typ, MemberFilter mf, object arg)
		{
			MemberInfo[] array;
			try
			{
				array = typ.FindMembers(MemberTypes.Constructor, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, mf, arg);
			}
			catch
			{
				return null;
			}
			if (array == null || array.Length <= 0)
			{
				return null;
			}
			return array[0] as ConstructorInfo;
		}

		// Token: 0x0600C004 RID: 49156 RVA: 0x004DA3DC File Offset: 0x004D85DC
		private static MethodInfo FindMethodReal(Type typ, MemberFilter mf, object arg)
		{
			MemberInfo[] array;
			try
			{
				array = typ.FindMembers(MemberTypes.Method, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, mf, arg);
			}
			catch
			{
				return null;
			}
			if (array == null || array.Length <= 0)
			{
				return null;
			}
			return array[0] as MethodInfo;
		}

		// Token: 0x0600C005 RID: 49157 RVA: 0x004DA424 File Offset: 0x004D8624
		private static MethodInfo FindMethod(Type typ, MemberFilter mf, object arg)
		{
			MethodInfo methodInfo;
			if (mf == SPCodeReader.s_mf)
			{
				HybridDictionary hybridDictionary;
				if (SPCodeReader.s_dictMethods.Contains(typ))
				{
					hybridDictionary = SPCodeReader.s_dictMethods[typ] as HybridDictionary;
					if (hybridDictionary.Contains(arg))
					{
						return hybridDictionary[arg] as MethodInfo;
					}
				}
				else
				{
					hybridDictionary = new HybridDictionary();
					SPCodeReader.s_dictMethods[typ] = hybridDictionary;
				}
				methodInfo = SPCodeReader.FindMethodReal(typ, mf, arg);
				hybridDictionary[arg] = methodInfo;
			}
			else
			{
				methodInfo = SPCodeReader.FindMethodReal(typ, mf, arg);
			}
			return methodInfo;
		}

		// Token: 0x0600C006 RID: 49158 RVA: 0x004DA4A8 File Offset: 0x004D86A8
		internal static string StringFromMethod(MethodBase mthd)
		{
			MemberInfo[] member = mthd.ReflectedType.GetMember(mthd.Name);
			int num = 0;
			while (num < member.Length && !(member[num] == mthd as MethodInfo))
			{
				num++;
			}
			string text;
			if (num == 0)
			{
				text = mthd.ReflectedType.AssemblyQualifiedName + "." + mthd.Name;
			}
			else
			{
				text = string.Concat(new string[]
				{
					mthd.ReflectedType.AssemblyQualifiedName,
					".",
					mthd.Name,
					",",
					num.ToString(SPCodeReader.FormatProvider)
				});
			}
			return text;
		}

		// Token: 0x0600C007 RID: 49159 RVA: 0x004DA54C File Offset: 0x004D874C
		internal static MethodBase MethodFromString(string str)
		{
			if (SPCodeReader.s_dict.Contains(str))
			{
				return SPCodeReader.s_dict[str] as MethodBase;
			}
			int num = str.LastIndexOf('.');
			int num2 = str.LastIndexOf(',');
			string text = str.Substring(0, num);
			string text2 = string.Empty;
			int num3 = 0;
			if (num2 < num)
			{
				text2 = str.Substring(num + 1);
			}
			else
			{
				text2 = str.Substring(num + 1, num2 - num - 1);
				num3 = int.Parse(str.Substring(num2 + 1), SPCodeReader.FormatProvider);
			}
			Type type = Type.GetType(text, true);
			MemberInfo memberInfo = type.GetMember(text2)[num3];
			SPCodeReader.s_dict[str] = memberInfo;
			return memberInfo as MethodBase;
		}

		// Token: 0x0600C008 RID: 49160 RVA: 0x004DA5FC File Offset: 0x004D87FC
		internal static Type GetType(string strType)
		{
			if (SPCodeReader.s_dict.Contains(strType))
			{
				return SPCodeReader.s_dict[strType] as Type;
			}
			Type type = Type.GetType(strType, true);
			SPCodeReader.s_dict[strType] = type;
			return type;
		}

		// Token: 0x0600C009 RID: 49161 RVA: 0x004DA63C File Offset: 0x004D883C
		internal static object PropertyFromString(MethodBase mb, string str)
		{
			if (str == null)
			{
				return null;
			}
			ParameterInfo[] parameters = mb.GetParameters();
			Type parameterType = parameters[0].ParameterType;
			return SPCodeReader.ValueFromString(parameterType, str);
		}

		// Token: 0x0600C00A RID: 49162 RVA: 0x004DA668 File Offset: 0x004D8868
		internal static object ValueFromString(Type typ, string str)
		{
			if (typ == typeof(string))
			{
				return str;
			}
			if (typ == typeof(Guid))
			{
				return new Guid(str);
			}
			if (typ.IsEnum)
			{
				return Enum.Parse(typ, str);
			}
			if (typ == typeof(int))
			{
				return Convert.ToInt32(str, SPCodeReader.FormatProvider);
			}
			if (typ == typeof(double))
			{
				return Convert.ToDouble(str, SPCodeReader.FormatProvider);
			}
			if (typ == typeof(DateTime))
			{
				return Convert.ToDateTime(str, SPCodeReader.FormatProvider);
			}
			if (typ == typeof(bool))
			{
				return Convert.ToBoolean(str, SPCodeReader.FormatProvider);
			}
			if (!(typ == typeof(IEnumerable)) && !(typ == typeof(string[])))
			{
				throw new ArgumentException();
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(str));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			List<string> list = new List<string>();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Text)
				{
					list.Add(xmlTextReader.Value);
				}
			}
			if (typ == typeof(IEnumerable))
			{
				return list;
			}
			string[] array = new string[list.Count];
			int num = 0;
			foreach (string text in list)
			{
				array[num] = text;
				num++;
			}
			return array;
		}

		// Token: 0x0600C00B RID: 49163 RVA: 0x004DA810 File Offset: 0x004D8A10
		internal static object GetObject(object parent, Type childType, ArrayList rgPath)
		{
			if (rgPath == null)
			{
				return null;
			}
			Type type = parent.GetType();
			if (type == childType)
			{
				return parent;
			}
			Type type2 = childType;
			Stack stack = new Stack();
			while (type2 != type)
			{
				Type type3 = SPCodeReader.ParentType(type2);
				PropertyInfo propertyInfo = SPCodeReader.ChildProperty(type3, type2);
				stack.Push(propertyInfo);
				type2 = type3;
			}
			object obj = parent;
			int num = rgPath.Count - 1;
			while (stack.Count > 0 && num >= 0)
			{
				num--;
				PropertyInfo propertyInfo = stack.Pop() as PropertyInfo;
				if (propertyInfo.ReflectedType.GetInterface("ICollection") == null)
				{
					obj = propertyInfo.GetValue(obj, null);
				}
				else
				{
					object obj2 = rgPath[num];
					object[] array = new object[] { obj2 };
					obj = propertyInfo.GetValue(obj, array);
				}
			}
			return obj;
		}

		// Token: 0x0600C00C RID: 49164 RVA: 0x004DA8E4 File Offset: 0x004D8AE4
		private static Type ParentType(Type typ)
		{
			object[] customAttributes = typ.GetCustomAttributes(typeof(ParentAttribute), false);
			if (customAttributes.Length > 0)
			{
				ParentAttribute parentAttribute = customAttributes[0] as ParentAttribute;
				return parentAttribute.ParentClass;
			}
			return null;
		}

		// Token: 0x0600C00D RID: 49165 RVA: 0x004DA91A File Offset: 0x004D8B1A
		private static PropertyInfo ChildProperty(Type typParent, Type typ)
		{
			return SPCodeReader.FindProperty(typParent, SPCodeReader.s_mfChildProp, typ);
		}

		// Token: 0x0600C00E RID: 49166 RVA: 0x004DA928 File Offset: 0x004D8B28
		private static bool IsChildProperty(MemberInfo m, object o)
		{
			bool flag = false;
			object[] customAttributes = m.GetCustomAttributes(typeof(ChildAttribute), false);
			if (customAttributes.Length > 0)
			{
				ChildAttribute childAttribute = customAttributes[0] as ChildAttribute;
				flag = childAttribute.ChildClass == o;
			}
			return flag;
		}

		// Token: 0x0600C00F RID: 49167 RVA: 0x004DA964 File Offset: 0x004D8B64
		internal static object CreateBlank(Type typ)
		{
			ConstructorInfo constructorInfo = SPCodeReader.FindConstructor(typ, new MemberFilter(SPCodeReader.HasNoParameters), null);
			return constructorInfo.Invoke(null);
		}

		// Token: 0x0600C010 RID: 49168 RVA: 0x004DA98C File Offset: 0x004D8B8C
		internal static void LoadChild(object child, XmlReader rdr)
		{
			MethodInfo methodInfo = SPCodeReader.FindMethod(child.GetType(), SPCodeReader.s_mf, typeof(LoadXmlAttribute));
			if (methodInfo != null)
			{
				object[] array = new object[] { rdr };
				methodInfo.Invoke(child, array);
				return;
			}
			if (child.GetType() == typeof(XmlDocument))
			{
				XmlDocument xmlDocument = child as XmlDocument;
				xmlDocument.Load(rdr);
			}
		}

		// Token: 0x0600C011 RID: 49169 RVA: 0x004DA9FC File Offset: 0x004D8BFC
		internal static string SaveChild(object child)
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, SPCodeReader.FormatProvider));
			SPCodeReader.SaveObject(child, xmlTextWriter);
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600C012 RID: 49170 RVA: 0x004DAA3C File Offset: 0x004D8C3C
		internal static void SaveObject(object child, XmlWriter wtr)
		{
			MethodInfo methodInfo = SPCodeReader.FindMethod(child.GetType(), SPCodeReader.s_mf, typeof(SaveXmlAttribute));
			if (methodInfo != null)
			{
				object[] array = new object[] { wtr };
				methodInfo.Invoke(child, array);
				return;
			}
			if (child.GetType() == typeof(XmlDocument))
			{
				XmlDocument xmlDocument = child as XmlDocument;
				xmlDocument.WriteTo(wtr);
				return;
			}
			if (child is string)
			{
				wtr.WriteString(child.ToString());
				return;
			}
			if (child is IEnumerable)
			{
				wtr.WriteStartElement("Enums");
				IEnumerable enumerable = child as IEnumerable;
				foreach (object obj in enumerable)
				{
					wtr.WriteStartElement("Enum");
					SPCodeReader.SaveObject(obj, wtr);
					wtr.WriteEndElement();
				}
				wtr.WriteEndElement();
				return;
			}
			wtr.WriteString(child.ToString());
		}

		// Token: 0x0600C013 RID: 49171 RVA: 0x004DAB4C File Offset: 0x004D8D4C
		internal static object GetContainer(object obj)
		{
			PropertyInfo propertyInfo = SPCodeReader.FindProperty(obj.GetType(), SPCodeReader.s_mf, typeof(ContainerAttribute));
			if (!(propertyInfo == null))
			{
				return propertyInfo.GetValue(obj, null);
			}
			return null;
		}

		// Token: 0x0600C014 RID: 49172 RVA: 0x004DAB88 File Offset: 0x004D8D88
		internal static object GetId(object obj)
		{
			PropertyInfo propertyInfo = SPCodeReader.FindProperty(obj.GetType(), SPCodeReader.s_mf, typeof(IndexAttribute));
			if (!(propertyInfo == null))
			{
				return propertyInfo.GetValue(obj, null);
			}
			return null;
		}

		// Token: 0x0600C015 RID: 49173 RVA: 0x004DABC4 File Offset: 0x004D8DC4
		internal static ArrayList PathToRoot(object obj)
		{
			ArrayList arrayList = new ArrayList();
			do
			{
				object obj2 = SPCodeReader.GetId(obj);
				if (obj2 == null)
				{
					obj2 = obj.GetType().Name;
				}
				obj = SPCodeReader.GetContainer(obj);
				arrayList.Add(obj2);
			}
			while (obj != null);
			if (arrayList.Count <= 0)
			{
				return null;
			}
			return arrayList;
		}

		// Token: 0x170039AB RID: 14763
		// (get) Token: 0x0600C016 RID: 49174 RVA: 0x004DAC0C File Offset: 0x004D8E0C
		internal static IFormatProvider FormatProvider
		{
			get
			{
				if (SPCodeReader.s_ifp == null)
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					SPCodeReader.s_ifp = stringWriter.FormatProvider;
				}
				return SPCodeReader.s_ifp;
			}
		}

		// Token: 0x0400712A RID: 28970
		private static HybridDictionary s_dict = new HybridDictionary();

		// Token: 0x0400712B RID: 28971
		private static IFormatProvider s_ifp = null;

		// Token: 0x0400712C RID: 28972
		private static HybridDictionary s_dictCustAttribs = new HybridDictionary();

		// Token: 0x0400712D RID: 28973
		private static HybridDictionary s_dictMethods = new HybridDictionary();

		// Token: 0x0400712E RID: 28974
		private static HybridDictionary s_dictProps = new HybridDictionary();

		// Token: 0x0400712F RID: 28975
		private static MemberFilter s_mf = new MemberFilter(SPCodeReader.HasCustomAttribute);

		// Token: 0x04007130 RID: 28976
		private static MemberFilter s_mfChildProp = new MemberFilter(SPCodeReader.IsChildProperty);
	}
}
