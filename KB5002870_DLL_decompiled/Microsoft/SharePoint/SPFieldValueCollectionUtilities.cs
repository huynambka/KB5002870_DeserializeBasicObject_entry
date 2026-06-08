using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPFieldValueCollectionUtilities
{
	private const string SerializedItemCountKey = "itemcount";

	private const string ShimInnerObj = "__InnerObj";

	private const string ShimProxySuffex = "_SubsetProxy";

	internal static void SerializationConstructor<T>(List<T> list, SerializationInfo info) where T : SPFieldLookupValue, new()
	{
		long @int = info.GetInt64("itemcount");
		for (long num = 0L; num < @int; num++)
		{
			string name = num.ToString(CultureInfo.InvariantCulture);
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessPartialTrustAppDomain || SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcess)
			{
				throw new NotImplementedException();
			}
			T item;
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
			{
				object value = info.GetValue(name, typeof(object));
				Type type = value.GetType();
				PropertyInfo property = type.GetProperty("__InnerObj", BindingFlags.Instance | BindingFlags.NonPublic);
				item = property.GetValue(value, null) as T;
			}
			else
			{
				item = info.GetValue(name, typeof(T)) as T;
			}
			list.Add(item);
		}
	}

	internal static void SerializationGetObjectData<T>(List<T> list, SerializationInfo info) where T : SPFieldLookupValue
	{
		int count = list.Count;
		info.AddValue("itemcount", count);
		for (int i = 0; i < count; i++)
		{
			string name = i.ToString(CultureInfo.InvariantCulture);
			T value = list[i];
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessPartialTrustAppDomain || SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcess)
			{
				throw new NotImplementedException();
			}
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
			{
				ObjectHandle objectHandle = Activator.CreateInstance("Microsoft.SharePoint.SubsetProxy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", value.GetType().FullName + "_SubsetProxy");
				object obj = objectHandle.Unwrap();
				Type type = obj.GetType();
				PropertyInfo property = type.GetProperty("__InnerObj", BindingFlags.Instance | BindingFlags.NonPublic);
				property.SetValue(obj, value, null);
				info.AddValue(name, obj);
			}
			else
			{
				info.AddValue(name, value);
			}
		}
	}
}
