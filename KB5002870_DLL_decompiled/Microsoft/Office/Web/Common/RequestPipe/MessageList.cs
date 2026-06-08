using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.RequestPipe;

public static class MessageList
{
	private static List<Type> _registeredTypes;

	private static readonly object _lock;

	static MessageList()
	{
		_lock = new object();
		_registeredTypes = new List<Type>();
		_registeredTypes.Add(typeof(FileItem));
		if (Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.HostEnvironment.EnvironmentInitAdapter is IServiceKnownTypes serviceKnownTypes)
		{
			_registeredTypes.AddRange(serviceKnownTypes.GetKnownTypes());
		}
	}

	public static void RegisterMessages(List<Type> messageTypes)
	{
		lock (_lock)
		{
			_registeredTypes.AddRange(messageTypes);
		}
	}

	public static IEnumerable<Type> GetKnownTypes(ICustomAttributeProvider provider)
	{
		lock (_lock)
		{
			return new List<Type>(_registeredTypes);
		}
	}
}
