using System;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper
{
	// Token: 0x02003547 RID: 13639
	internal sealed class ConfigItemList : WrappedObject
	{
		// Token: 0x0601FBF9 RID: 130041 RVA: 0x00AFF5B4 File Offset: 0x00AFD7B4
		internal static bool LoadMethods()
		{
			Type configItemListType = SqlRemoteBlobsAssembly.ConfigItemListType;
			ConstructorInfo[] constructors = configItemListType.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				if (WrappedObject.MatchNameAndParameters(constructorInfo, ConstructorInfo.ConstructorName, new Type[0]))
				{
					ConfigItemList.m_ci = constructorInfo;
				}
			}
			MethodInfo[] methods = configItemListType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (WrappedObject.MatchNameAndParameters(methodInfo, "set_OwningApplication", new Type[] { typeof(string) }) && methodInfo.ReturnType == typeof(void))
				{
					ConfigItemList.m_miSetOwningApplication = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "set_BlobStoreName", new Type[] { typeof(string) }) && methodInfo.ReturnType == typeof(void))
				{
					ConfigItemList.m_miSetBlobStoreName = methodInfo;
				}
			}
			return ConfigItemList.m_ci != null && ConfigItemList.m_miSetOwningApplication != null && ConfigItemList.m_miSetBlobStoreName != null;
		}

		// Token: 0x0601FBFA RID: 130042 RVA: 0x00AFF6E4 File Offset: 0x00AFD8E4
		internal ConfigItemList()
			: base(ConfigItemList.m_ci.Invoke(null))
		{
		}

		// Token: 0x1700A329 RID: 41769
		// (set) Token: 0x0601FBFB RID: 130043 RVA: 0x00AFF6F8 File Offset: 0x00AFD8F8
		internal string OwningApplication
		{
			set
			{
				object[] array = new object[] { value };
				ConfigItemList.m_miSetOwningApplication.Invoke(base.InnerObject, array);
			}
		}

		// Token: 0x1700A32A RID: 41770
		// (set) Token: 0x0601FBFC RID: 130044 RVA: 0x00AFF724 File Offset: 0x00AFD924
		internal string BlobStoreName
		{
			set
			{
				object[] array = new object[] { value };
				ConfigItemList.m_miSetBlobStoreName.Invoke(base.InnerObject, array);
			}
		}

		// Token: 0x04019F17 RID: 106263
		private static ConstructorInfo m_ci;

		// Token: 0x04019F18 RID: 106264
		private static MethodInfo m_miSetOwningApplication;

		// Token: 0x04019F19 RID: 106265
		private static MethodInfo m_miSetBlobStoreName;
	}
}
