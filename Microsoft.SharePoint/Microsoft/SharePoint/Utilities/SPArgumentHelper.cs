using System;
using System.Runtime.CompilerServices;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FA1 RID: 8097
	internal static class SPArgumentHelper
	{
		// Token: 0x06013F80 RID: 81792 RVA: 0x007BA800 File Offset: 0x007B8A00
		internal static void LogAndThrowOnNull(uint id, ULSCat category, string name, object value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The argument is null. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentNullException(name);
			}
		}

		// Token: 0x06013F81 RID: 81793 RVA: 0x007BA854 File Offset: 0x007B8A54
		internal static void LogAndThrowOnEmpty(uint id, ULSCat category, string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The string argument is null or empty. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), name);
			}
		}

		// Token: 0x06013F82 RID: 81794 RVA: 0x007BA8BC File Offset: 0x007B8ABC
		internal static void LogAndThrowOnWhiteSpace(uint id, ULSCat category, string name, string value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The string argument is null or whitespace. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), name);
			}
		}

		// Token: 0x06013F83 RID: 81795 RVA: 0x007BA924 File Offset: 0x007B8B24
		internal static void LogAndThrowOnRelative(uint id, ULSCat category, string name, Uri value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (null == value)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The argument is null. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentNullException(name);
			}
			if (!value.IsAbsoluteUri)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The URI argument is relative. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentException(null, name);
			}
		}

		// Token: 0x06013F84 RID: 81796 RVA: 0x007BA9A8 File Offset: 0x007B8BA8
		internal static void LogAndThrowOnNullOrEmpty<T>(uint id, ULSCat category, string name, T[] value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The array argument is null. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentNullException(name);
			}
			if (value.Length == 0)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The array argument is empty. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentOutOfRangeException(name);
			}
		}

		// Token: 0x06013F85 RID: 81797 RVA: 0x007BAA20 File Offset: 0x007B8C20
		internal static void LogAndThrowOnInvalid(uint id, ULSCat category, string name, HttpContext value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The HttpContext is null. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentNullException(name);
			}
			if (value.Request == null)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The HttpContext has no Request. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentException(null, name);
			}
			if (value.Response == null)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The HttpContext has no Response. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentException(null, name);
			}
		}

		// Token: 0x06013F86 RID: 81798 RVA: 0x007BAAC8 File Offset: 0x007B8CC8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void LogAndThrowOnDefault<T>(uint id, ULSCat category, string name, T value) where T : struct
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			T t = default(T);
			if (t.Equals(value))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "Given argument has the default value. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentNullException(name);
			}
		}

		// Token: 0x06013F87 RID: 81799 RVA: 0x007BAB38 File Offset: 0x007B8D38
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
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The enum argument is the default. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentOutOfRangeException(name);
			}
		}

		// Token: 0x06013F88 RID: 81800 RVA: 0x007BABD0 File Offset: 0x007B8DD0
		internal static void LogAndAlwaysThrow(uint id, ULSCat category, string message, string name, object value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The argument 'value' of type 'object' is null. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(message))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "Message is null or empty");
				throw new ArgumentNullException("message");
			}
			ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "Message:'{0}', Argument:'{1}', Value:'{2}'.", new object[] { message, name, value });
			throw new ArgumentException(message, name);
		}

		// Token: 0x06013F89 RID: 81801 RVA: 0x007BAC74 File Offset: 0x007B8E74
		internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, short value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value < 0)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The value is netagive. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentOutOfRangeException(name);
			}
		}

		// Token: 0x06013F8A RID: 81802 RVA: 0x007BACC8 File Offset: 0x007B8EC8
		internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, int value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value < 0)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The value is netagive. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentOutOfRangeException(name);
			}
		}

		// Token: 0x06013F8B RID: 81803 RVA: 0x007BAD1C File Offset: 0x007B8F1C
		internal static void LogAndThrowOnNegative(uint id, ULSCat category, string name, long value)
		{
			if (string.IsNullOrEmpty(name))
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The name is null or empty.");
				throw new ArgumentNullException("name");
			}
			if (value < 0L)
			{
				ULS.SendTraceTag(id, category, ULSTraceLevel.Unexpected, "The value is netagive. ArgumentName: '{0}'.", new object[] { name });
				throw new ArgumentOutOfRangeException(name);
			}
		}
	}
}
