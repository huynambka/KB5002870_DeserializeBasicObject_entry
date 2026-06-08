using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint
{
	// Token: 0x02001425 RID: 5157
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class SPFieldValueCollectionUtilities
	{
		// Token: 0x0600CF0C RID: 53004 RVA: 0x0052A3F0 File Offset: 0x005285F0
		internal static void SerializationConstructor<T>(List<T> list, SerializationInfo info) where T : SPFieldLookupValue, new()
		{
			long @int = info.GetInt64("itemcount");
			for (long num = 0L; num < @int; num += 1L)
			{
				string text = num.ToString(CultureInfo.InvariantCulture);
				if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessPartialTrustAppDomain || SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcess)
				{
					throw new NotImplementedException();
				}
				T t;
				if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
				{
					object value = info.GetValue(text, typeof(object));
					Type type = value.GetType();
					PropertyInfo property = type.GetProperty("__InnerObj", BindingFlags.Instance | BindingFlags.NonPublic);
					t = property.GetValue(value, null) as T;
				}
				else
				{
					t = info.GetValue(text, typeof(T)) as T;
				}
				list.Add(t);
			}
		}

		// Token: 0x0600CF0D RID: 53005 RVA: 0x0052A4C0 File Offset: 0x005286C0
		internal static void SerializationGetObjectData<T>(List<T> list, SerializationInfo info) where T : SPFieldLookupValue
		{
			int count = list.Count;
			info.AddValue("itemcount", count);
			for (int i = 0; i < count; i++)
			{
				string text = i.ToString(CultureInfo.InvariantCulture);
				T t = list[i];
				if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessPartialTrustAppDomain || SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcess)
				{
					throw new NotImplementedException();
				}
				if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
				{
					ObjectHandle objectHandle = Activator.CreateInstance("Microsoft.SharePoint.SubsetProxy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", t.GetType().FullName + "_SubsetProxy");
					object obj = objectHandle.Unwrap();
					Type type = obj.GetType();
					PropertyInfo property = type.GetProperty("__InnerObj", BindingFlags.Instance | BindingFlags.NonPublic);
					property.SetValue(obj, t, null);
					info.AddValue(text, obj);
				}
				else
				{
					info.AddValue(text, t);
				}
			}
		}

		// Token: 0x0400844E RID: 33870
		private const string SerializedItemCountKey = "itemcount";

		// Token: 0x0400844F RID: 33871
		private const string ShimInnerObj = "__InnerObj";

		// Token: 0x04008450 RID: 33872
		private const string ShimProxySuffex = "_SubsetProxy";
	}
}
