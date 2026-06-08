using System;

namespace Cobalt;

public static class SingleValueErrorBaseErrorTypeFactory
{
	public static SingleValueErrorBase CreateInstance(SingleValueErrorBaseErrorType value, uint arg0, string arg1)
	{
		return value switch
		{
			SingleValueErrorBaseErrorType.Win32 => new Win32Error(arg0, arg1), 
			SingleValueErrorBaseErrorType.HResult => new HResultError(arg0, arg1), 
			_ => throw new ArgumentException(), 
		};
	}

	public static SingleValueErrorBaseErrorType GetTypeId(Type type)
	{
		if (type == typeof(Win32Error))
		{
			return SingleValueErrorBaseErrorType.Win32;
		}
		if (type == typeof(HResultError))
		{
			return SingleValueErrorBaseErrorType.HResult;
		}
		throw new ArgumentException();
	}

	public static SingleValueErrorBaseErrorType GetTypeId(SingleValueErrorBase obj)
	{
		if (obj is Win32Error)
		{
			return SingleValueErrorBaseErrorType.Win32;
		}
		if (obj is HResultError)
		{
			return SingleValueErrorBaseErrorType.HResult;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(SingleValueErrorBaseErrorType value)
	{
		return value switch
		{
			SingleValueErrorBaseErrorType.Win32 => typeof(Win32Error), 
			SingleValueErrorBaseErrorType.HResult => typeof(HResultError), 
			_ => throw new ArgumentException(), 
		};
	}
}
