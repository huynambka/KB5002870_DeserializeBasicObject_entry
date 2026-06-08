using System;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.UserProfiles;

internal static class SPArgumentHelper
{
	internal static void LogAndThrowOnNull(uint id, ULSCat category, string name, object value)
	{
	}

	internal static void LogAndThrowOnEmpty(uint id, ULSCat category, string name, string value)
	{
	}

	internal static void LogAndThrowOnWhiteSpace(uint id, ULSCat category, string name, string value)
	{
	}

	internal static void LogAndThrowOnRelative(uint id, ULSCat category, string name, Uri value)
	{
	}

	internal static void LogAndThrowOnNullOrEmpty<T>(uint id, ULSCat category, string name, T[] value)
	{
	}

	internal static void LogAndThrowOnInvalid(uint id, ULSCat category, string name, HttpContext value)
	{
	}

	internal static void LogAndThrowOnDefault<T>(uint id, ULSCat category, string name, T value) where T : struct
	{
	}

	internal static void LogAndThrowOnDefaultValue<TEnum>(uint id, ULSCat category, string name, TEnum value)
	{
	}

	internal static void LogAndAlwaysThrow(uint id, ULSCat category, string message, string name, object value)
	{
	}

	internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, short value)
	{
	}

	internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, int value)
	{
	}

	internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, long value)
	{
	}
}
