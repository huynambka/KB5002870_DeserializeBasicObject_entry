using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDataSourceMigratorException : Exception
{
	private static string DoNotAddIISRestartInfoKey = "SPDataSourceMigratorExceptionDoNotAddIISRestartInfo";

	public bool DoNotAddIISRestartInfo
	{
		get
		{
			if (Data[DoNotAddIISRestartInfoKey] != null && Data[DoNotAddIISRestartInfoKey] is bool)
			{
				return (bool)Data[DoNotAddIISRestartInfoKey];
			}
			return false;
		}
	}

	public SPDataSourceMigratorException()
	{
	}

	private SPDataSourceMigratorException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	public SPDataSourceMigratorException(string message)
		: base(message)
	{
	}

	public SPDataSourceMigratorException(string message, Exception ex)
		: base(message, ex)
	{
	}

	internal static void ThrowEx(string message)
	{
		throw new SPDataSourceMigratorException(message);
	}

	internal static void ThrowEx(string message, bool longMessage)
	{
		SPDataSourceMigratorException ex = new SPDataSourceMigratorException(message);
		if (longMessage)
		{
			ex.Data[DoNotAddIISRestartInfoKey] = true;
		}
		throw ex;
	}

	internal static void ThrowEx(string message, Exception ex)
	{
		throw new SPDataSourceMigratorException(message, ex);
	}

	internal static void ThrowNULLArgEx(string argument)
	{
		throw new SPDataSourceMigratorException(SPResource.GetString("NULLArgument0", argument));
	}

	internal static void ThrowNULLArgEx(string argument, string function)
	{
		throw new SPDataSourceMigratorException(SPResource.GetString("NULLArgument0to1", argument, function));
	}

	internal static void ThrowExIfNullArg(object arg, string argName, string functionName)
	{
		if (arg == null)
		{
			ThrowNULLArgEx(argName, functionName);
		}
	}
}
