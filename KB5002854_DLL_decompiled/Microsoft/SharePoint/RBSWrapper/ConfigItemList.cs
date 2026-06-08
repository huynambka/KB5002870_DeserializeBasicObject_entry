using System;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper;

internal sealed class ConfigItemList : WrappedObject
{
	private static ConstructorInfo m_ci;

	private static MethodInfo m_miSetOwningApplication;

	private static MethodInfo m_miSetBlobStoreName;

	internal string OwningApplication
	{
		set
		{
			object[] parameters = new object[1] { value };
			m_miSetOwningApplication.Invoke(base.InnerObject, parameters);
		}
	}

	internal string BlobStoreName
	{
		set
		{
			object[] parameters = new object[1] { value };
			m_miSetBlobStoreName.Invoke(base.InnerObject, parameters);
		}
	}

	internal static bool LoadMethods()
	{
		Type configItemListType = SqlRemoteBlobsAssembly.ConfigItemListType;
		ConstructorInfo[] constructors = configItemListType.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
		ConstructorInfo[] array = constructors;
		foreach (ConstructorInfo constructorInfo in array)
		{
			if (WrappedObject.MatchNameAndParameters(constructorInfo, ConstructorInfo.ConstructorName))
			{
				m_ci = constructorInfo;
			}
		}
		MethodInfo[] methods = configItemListType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
		MethodInfo[] array2 = methods;
		foreach (MethodInfo methodInfo in array2)
		{
			if (WrappedObject.MatchNameAndParameters(methodInfo, "set_OwningApplication", typeof(string)) && methodInfo.ReturnType == typeof(void))
			{
				m_miSetOwningApplication = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "set_BlobStoreName", typeof(string)) && methodInfo.ReturnType == typeof(void))
			{
				m_miSetBlobStoreName = methodInfo;
			}
		}
		if (m_ci != null && m_miSetOwningApplication != null)
		{
			return m_miSetBlobStoreName != null;
		}
		return false;
	}

	internal ConfigItemList()
		: base(m_ci.Invoke(null))
	{
	}
}
