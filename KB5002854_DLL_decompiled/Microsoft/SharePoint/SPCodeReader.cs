using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint;

internal class SPCodeReader
{
	private static HybridDictionary s_dict = new HybridDictionary();

	private static IFormatProvider s_ifp = null;

	private static HybridDictionary s_dictCustAttribs = new HybridDictionary();

	private static HybridDictionary s_dictMethods = new HybridDictionary();

	private static HybridDictionary s_dictProps = new HybridDictionary();

	private static MemberFilter s_mf = HasCustomAttribute;

	private static MemberFilter s_mfChildProp = IsChildProperty;

	internal static IFormatProvider FormatProvider
	{
		get
		{
			if (s_ifp == null)
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				s_ifp = stringWriter.FormatProvider;
			}
			return s_ifp;
		}
	}

	internal SPCodeReader()
	{
	}

	internal static bool IsIndexProperty(MemberInfo m)
	{
		Type declaringType = m.DeclaringType;
		PropertyInfo propertyInfo = FindIndexProperty(declaringType);
		if (propertyInfo == null)
		{
			return false;
		}
		MemberInfo setMethod = propertyInfo.GetSetMethod();
		return setMethod == m;
	}

	internal static PropertyInfo FindIndexProperty(Type typ)
	{
		return FindProperty(typ, s_mf, typeof(IndexAttribute));
	}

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

	private static PropertyInfo FindProperty(Type typ, MemberFilter mf, object arg)
	{
		PropertyInfo propertyInfo = null;
		HybridDictionary hybridDictionary = null;
		if (s_dictProps.Contains(typ))
		{
			hybridDictionary = s_dictProps[typ] as HybridDictionary;
			if (hybridDictionary.Contains(arg))
			{
				return hybridDictionary[arg] as PropertyInfo;
			}
		}
		else
		{
			hybridDictionary = new HybridDictionary();
			s_dictProps[typ] = hybridDictionary;
		}
		return (PropertyInfo)(hybridDictionary[arg] = FindPropertyReal(typ, mf, arg));
	}

	private static bool HasCustomAttribute(MemberInfo m, object o)
	{
		bool flag = false;
		HybridDictionary hybridDictionary = null;
		if (s_dictCustAttribs.Contains(m))
		{
			hybridDictionary = s_dictCustAttribs[m] as HybridDictionary;
			if (hybridDictionary.Contains(o))
			{
				return (bool)hybridDictionary[o];
			}
		}
		else
		{
			hybridDictionary = new HybridDictionary();
			s_dictCustAttribs[m] = hybridDictionary;
		}
		object[] customAttributes = m.GetCustomAttributes(o as Type, inherit: false);
		flag = customAttributes.Length > 0;
		hybridDictionary[o] = flag;
		return flag;
	}

	private static bool HasNoParameters(MemberInfo m, object o)
	{
		MethodBase methodBase = m as MethodBase;
		if (methodBase != null)
		{
			return methodBase.GetParameters().Length == 0;
		}
		return false;
	}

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

	private static MethodInfo FindMethod(Type typ, MemberFilter mf, object arg)
	{
		MethodInfo methodInfo = null;
		if (mf == s_mf)
		{
			HybridDictionary hybridDictionary = null;
			if (s_dictMethods.Contains(typ))
			{
				hybridDictionary = s_dictMethods[typ] as HybridDictionary;
				if (hybridDictionary.Contains(arg))
				{
					return hybridDictionary[arg] as MethodInfo;
				}
			}
			else
			{
				hybridDictionary = new HybridDictionary();
				s_dictMethods[typ] = hybridDictionary;
			}
			methodInfo = (MethodInfo)(hybridDictionary[arg] = FindMethodReal(typ, mf, arg));
		}
		else
		{
			methodInfo = FindMethodReal(typ, mf, arg);
		}
		return methodInfo;
	}

	internal static string StringFromMethod(MethodBase mthd)
	{
		MemberInfo[] member = mthd.ReflectedType.GetMember(mthd.Name);
		int i;
		for (i = 0; i < member.Length && !(member[i] == mthd as MethodInfo); i++)
		{
		}
		if (i == 0)
		{
			return mthd.ReflectedType.AssemblyQualifiedName + "." + mthd.Name;
		}
		return mthd.ReflectedType.AssemblyQualifiedName + "." + mthd.Name + "," + i.ToString(FormatProvider);
	}

	internal static MethodBase MethodFromString(string str)
	{
		if (s_dict.Contains(str))
		{
			return s_dict[str] as MethodBase;
		}
		int num = str.LastIndexOf('.');
		int num2 = str.LastIndexOf(',');
		string typeName = str.Substring(0, num);
		string empty = string.Empty;
		int num3 = 0;
		if (num2 < num)
		{
			empty = str.Substring(num + 1);
		}
		else
		{
			empty = str.Substring(num + 1, num2 - num - 1);
			num3 = int.Parse(str.Substring(num2 + 1), FormatProvider);
		}
		Type type = Type.GetType(typeName, throwOnError: true);
		MemberInfo memberInfo = type.GetMember(empty)[num3];
		s_dict[str] = memberInfo;
		return memberInfo as MethodBase;
	}

	internal static Type GetType(string strType)
	{
		if (s_dict.Contains(strType))
		{
			return s_dict[strType] as Type;
		}
		Type type = Type.GetType(strType, throwOnError: true);
		s_dict[strType] = type;
		return type;
	}

	internal static object PropertyFromString(MethodBase mb, string str)
	{
		if (str == null)
		{
			return null;
		}
		ParameterInfo[] parameters = mb.GetParameters();
		Type parameterType = parameters[0].ParameterType;
		return ValueFromString(parameterType, str);
	}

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
			return Convert.ToInt32(str, FormatProvider);
		}
		if (typ == typeof(double))
		{
			return Convert.ToDouble(str, FormatProvider);
		}
		if (typ == typeof(DateTime))
		{
			return Convert.ToDateTime(str, FormatProvider);
		}
		if (typ == typeof(bool))
		{
			return Convert.ToBoolean(str, FormatProvider);
		}
		if (typ == typeof(IEnumerable) || typ == typeof(string[]))
		{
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
			{
				foreach (string item in list)
				{
					array[num] = item;
					num++;
				}
				return array;
			}
		}
		throw new ArgumentException();
	}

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
		PropertyInfo propertyInfo = null;
		while (type2 != type)
		{
			Type type3 = ParentType(type2);
			propertyInfo = ChildProperty(type3, type2);
			stack.Push(propertyInfo);
			type2 = type3;
		}
		object obj = parent;
		int num = rgPath.Count - 1;
		while (stack.Count > 0 && num >= 0)
		{
			num--;
			propertyInfo = stack.Pop() as PropertyInfo;
			if (propertyInfo.ReflectedType.GetInterface("ICollection") == null)
			{
				obj = propertyInfo.GetValue(obj, null);
				continue;
			}
			object obj2 = rgPath[num];
			object[] index = new object[1] { obj2 };
			obj = propertyInfo.GetValue(obj, index);
		}
		return obj;
	}

	private static Type ParentType(Type typ)
	{
		object[] customAttributes = typ.GetCustomAttributes(typeof(ParentAttribute), inherit: false);
		if (customAttributes.Length > 0)
		{
			ParentAttribute parentAttribute = customAttributes[0] as ParentAttribute;
			return parentAttribute.ParentClass;
		}
		return null;
	}

	private static PropertyInfo ChildProperty(Type typParent, Type typ)
	{
		return FindProperty(typParent, s_mfChildProp, typ);
	}

	private static bool IsChildProperty(MemberInfo m, object o)
	{
		bool result = false;
		object[] customAttributes = m.GetCustomAttributes(typeof(ChildAttribute), inherit: false);
		if (customAttributes.Length > 0)
		{
			ChildAttribute childAttribute = customAttributes[0] as ChildAttribute;
			result = childAttribute.ChildClass == o;
		}
		return result;
	}

	internal static object CreateBlank(Type typ)
	{
		ConstructorInfo constructorInfo = FindConstructor(typ, HasNoParameters, null);
		return constructorInfo.Invoke(null);
	}

	internal static void LoadChild(object child, XmlReader rdr)
	{
		MethodInfo methodInfo = FindMethod(child.GetType(), s_mf, typeof(LoadXmlAttribute));
		if (methodInfo != null)
		{
			object[] parameters = new object[1] { rdr };
			methodInfo.Invoke(child, parameters);
		}
		else if (child.GetType() == typeof(XmlDocument))
		{
			XmlDocument xmlDocument = child as XmlDocument;
			xmlDocument.Load(rdr);
		}
	}

	internal static string SaveChild(object child)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, FormatProvider));
		SaveObject(child, xmlTextWriter);
		xmlTextWriter.Flush();
		xmlTextWriter.Close();
		return stringBuilder.ToString();
	}

	internal static void SaveObject(object child, XmlWriter wtr)
	{
		MethodInfo methodInfo = FindMethod(child.GetType(), s_mf, typeof(SaveXmlAttribute));
		if (methodInfo != null)
		{
			object[] parameters = new object[1] { wtr };
			methodInfo.Invoke(child, parameters);
		}
		else if (child.GetType() == typeof(XmlDocument))
		{
			XmlDocument xmlDocument = child as XmlDocument;
			xmlDocument.WriteTo(wtr);
		}
		else if (child is string)
		{
			wtr.WriteString(child.ToString());
		}
		else if (child is IEnumerable)
		{
			wtr.WriteStartElement("Enums");
			IEnumerable enumerable = child as IEnumerable;
			foreach (object item in enumerable)
			{
				wtr.WriteStartElement("Enum");
				SaveObject(item, wtr);
				wtr.WriteEndElement();
			}
			wtr.WriteEndElement();
		}
		else
		{
			wtr.WriteString(child.ToString());
		}
	}

	internal static object GetContainer(object obj)
	{
		PropertyInfo propertyInfo = FindProperty(obj.GetType(), s_mf, typeof(ContainerAttribute));
		if (!(propertyInfo == null))
		{
			return propertyInfo.GetValue(obj, null);
		}
		return null;
	}

	internal static object GetId(object obj)
	{
		PropertyInfo propertyInfo = FindProperty(obj.GetType(), s_mf, typeof(IndexAttribute));
		if (!(propertyInfo == null))
		{
			return propertyInfo.GetValue(obj, null);
		}
		return null;
	}

	internal static ArrayList PathToRoot(object obj)
	{
		ArrayList arrayList = new ArrayList();
		do
		{
			object obj2 = GetId(obj);
			if (obj2 == null)
			{
				obj2 = obj.GetType().Name;
			}
			obj = GetContainer(obj);
			arrayList.Add(obj2);
		}
		while (obj != null);
		if (arrayList.Count <= 0)
		{
			return null;
		}
		return arrayList;
	}
}
