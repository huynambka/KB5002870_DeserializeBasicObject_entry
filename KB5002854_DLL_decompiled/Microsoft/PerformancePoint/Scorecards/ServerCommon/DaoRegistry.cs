using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[CLSCompliant(false)]
public static class DaoRegistry
{
	private static readonly Dictionary<string, ConstructorInfo> daoConstructors = new Dictionary<string, ConstructorInfo>();

	private static bool registered = false;

	public static void RegisterFCODaos()
	{
		lock (daoConstructors)
		{
			if (registered)
			{
				return;
			}
			registered = true;
			try
			{
				Hashtable hashtable = (Hashtable)ConfigurationManager.GetSection("Bpm/FCODaoProviders");
				if (hashtable == null)
				{
					return;
				}
				foreach (string key in hashtable.Keys)
				{
					string text = hashtable[key] as string;
					Type type = null;
					try
					{
						type = Type.GetType(text, throwOnError: true);
					}
					catch (Exception ex)
					{
						Logger.Error(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_UnableToLoadFCODao"), new object[1] { text }), ex, (ErrorCode)10201);
						type = null;
					}
					if (type != null)
					{
						if (type.IsClass && type.GetInterface(typeof(IFirstClassObjectDao).Name) != null)
						{
							RegisterFCODao(type);
							continue;
						}
						if (type.IsClass && type.GetInterface(typeof(ISPItemDao).Name) != null)
						{
							RegisterSPDao(type);
							continue;
						}
						Logger.Error(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_UnableToLoadFCODao"), new object[1] { text }), (ErrorCode)10201);
					}
				}
			}
			catch (Exception ex2)
			{
				string message = ClientResources.GetString("ErrorCode_UnableToReadFCODaoConfig");
				Logger.Error(message, ex2, (ErrorCode)10200);
			}
		}
	}

	public static void RegisterFCODao(Type type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		IFirstClassObjectDao val = (IFirstClassObjectDao)constructor.Invoke(null);
		string id = val.GetId();
		daoConstructors[id] = constructor;
	}

	public static void RegisterSPDao(Type type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		ISPItemDao val = (ISPItemDao)constructor.Invoke(null);
		string id = val.GetId();
		daoConstructors[id] = constructor;
	}

	public static IFirstClassObjectDao GetFCODao(string fcoObjectTypeId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		RegisterFCODaos();
		IFirstClassObjectDao result = null;
		if (daoConstructors.TryGetValue(fcoObjectTypeId, out var value))
		{
			result = (IFirstClassObjectDao)value.Invoke(new object[0]);
		}
		return result;
	}

	public static ISPItemDao GetSPDao(string spObjectTypeId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		RegisterFCODaos();
		ISPItemDao result = null;
		if (daoConstructors.TryGetValue(spObjectTypeId, out var value))
		{
			result = (ISPItemDao)value.Invoke(new object[0]);
		}
		else
		{
			Logger.Error(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_UnableToLoadFCODao"), new object[1] { spObjectTypeId }), (ErrorCode)10201);
		}
		return result;
	}
}
