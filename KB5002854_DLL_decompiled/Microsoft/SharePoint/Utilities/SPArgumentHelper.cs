using System;
using System.Runtime.CompilerServices;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPArgumentHelper
{
	internal static void LogAndThrowOnNull(uint id, ULSCat category, string name, object value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The argument is null. ArgumentName: '{0}'.", name);
			throw new ArgumentNullException(name);
		}
	}

	internal static void LogAndThrowOnEmpty(uint id, ULSCat category, string name, string value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The string argument is null or empty. ArgumentName: '{0}'.", name);
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), name);
		}
	}

	internal static void LogAndThrowOnWhiteSpace(uint id, ULSCat category, string name, string value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The string argument is null or whitespace. ArgumentName: '{0}'.", name);
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), name);
		}
	}

	internal static void LogAndThrowOnRelative(uint id, ULSCat category, string name, Uri value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (null == value)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The argument is null. ArgumentName: '{0}'.", name);
			throw new ArgumentNullException(name);
		}
		if (!value.IsAbsoluteUri)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The URI argument is relative. ArgumentName: '{0}'.", name);
			throw new ArgumentException(null, name);
		}
	}

	internal static void LogAndThrowOnNullOrEmpty<T>(uint id, ULSCat category, string name, T[] value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The array argument is null. ArgumentName: '{0}'.", name);
			throw new ArgumentNullException(name);
		}
		if (value.Length == 0)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The array argument is empty. ArgumentName: '{0}'.", name);
			throw new ArgumentOutOfRangeException(name);
		}
	}

	internal static void LogAndThrowOnInvalid(uint id, ULSCat category, string name, HttpContext value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The HttpContext is null. ArgumentName: '{0}'.", name);
			throw new ArgumentNullException(name);
		}
		if (value.Request == null)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The HttpContext has no Request. ArgumentName: '{0}'.", name);
			throw new ArgumentException(null, name);
		}
		if (value.Response == null)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The HttpContext has no Response. ArgumentName: '{0}'.", name);
			throw new ArgumentException(null, name);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void LogAndThrowOnDefault<T>(uint id, ULSCat category, string name, T value) where T : struct
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (default(T).Equals(value))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "Given argument has the default value. ArgumentName: '{0}'.", name);
			throw new ArgumentNullException(name);
		}
	}

	internal static void LogAndThrowOnDefaultValue<TEnum>(uint id, ULSCat category, string name, TEnum value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (!typeof(TEnum).IsEnum)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The TEnum is not an enum.");
			throw new ArgumentException(null, "category");
		}
		if (value.Equals(default(TEnum)))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The enum argument is the default. ArgumentName: '{0}'.", name);
			throw new ArgumentOutOfRangeException(name);
		}
	}

	internal static void LogAndAlwaysThrow(uint id, ULSCat category, string message, string name, object value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The argument 'value' of type 'object' is null. ArgumentName: '{0}'.", name);
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "Message is null or empty");
			throw new ArgumentNullException("message");
		}
		ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "Message:'{0}', Argument:'{1}', Value:'{2}'.", message, name, value);
		throw new ArgumentException(message, name);
	}

	internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, short value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value < 0)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The value is netagive. ArgumentName: '{0}'.", name);
			throw new ArgumentOutOfRangeException(name);
		}
	}

	internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, int value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value < 0)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The value is netagive. ArgumentName: '{0}'.", name);
			throw new ArgumentOutOfRangeException(name);
		}
	}

	internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, long value)
	{
		if (string.IsNullOrEmpty(name))
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
			throw new ArgumentNullException("name");
		}
		if (value < 0)
		{
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The value is netagive. ArgumentName: '{0}'.", name);
			throw new ArgumentOutOfRangeException(name);
		}
	}
}
