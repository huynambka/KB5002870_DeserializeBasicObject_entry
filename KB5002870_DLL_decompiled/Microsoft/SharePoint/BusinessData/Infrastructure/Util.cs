using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal static class Util
{
	internal static string FixupWildcardedString(string clientString, string wildcard, string escapeFormat)
	{
		StringBuilder stringBuilder = new StringBuilder(clientString.Length);
		for (int i = 0; i < clientString.Length; i++)
		{
			if (clientString[i] == '\\')
			{
				if (i + 1 >= clientString.Length)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WildcardFilter_InvalidTermination"), new object[1] { clientString }), "clientString");
				}
				if (clientString[i + 1] == '\\')
				{
					stringBuilder.Append('\\');
					i++;
					continue;
				}
				if (clientString[i + 1] != '*')
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WildcardFilter_InvalidSyntax"), new object[1] { clientString }), "clientString");
				}
				if (wildcard.Equals("*"))
				{
					stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, escapeFormat, new object[1] { wildcard }));
				}
				else
				{
					stringBuilder.Append('*');
				}
				i++;
			}
			else if (!wildcard.Equals("*") && i + wildcard.Length - 1 < clientString.Length && clientString.Substring(i, wildcard.Length).Equals(wildcard))
			{
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, escapeFormat, new object[1] { wildcard }));
				i += wildcard.Length - 1;
			}
			else if (clientString[i] == '*')
			{
				stringBuilder.Append(wildcard);
			}
			else
			{
				stringBuilder.Append(clientString[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string ReverseFixupWildcardedString(string clientString, string wildcard, string escapeFormat)
	{
		if (clientString == null)
		{
			return null;
		}
		string oldValue = string.Format(CultureInfo.CurrentCulture, escapeFormat, new object[1] { wildcard });
		if (wildcard == "*")
		{
			if (escapeFormat == "\\{0}")
			{
				return clientString;
			}
			return clientString.Replace(oldValue, "\\*");
		}
		return clientString.Replace(oldValue, "\0").Replace(wildcard, "\u0001").Replace("\\", "\\\\")
			.Replace("*", "\\*")
			.Replace("\u0001", "*")
			.Replace("\0", wildcard);
	}

	internal static string EscapeWildcards(string unescaped)
	{
		return unescaped.Replace("\\", "\\\\").Replace("*", "\\*");
	}

	internal static Version BuildVersion(int major, int minor, int build, int revision)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(major.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append(".");
		stringBuilder.Append(minor.ToString(CultureInfo.InvariantCulture));
		if (build >= 0)
		{
			stringBuilder.Append(".");
			stringBuilder.Append(build.ToString(CultureInfo.InvariantCulture));
			if (revision >= 0)
			{
				stringBuilder.Append(".");
				stringBuilder.Append(revision.ToString(CultureInfo.InvariantCulture));
			}
		}
		return new Version(stringBuilder.ToString());
	}

	internal static bool AreTypesIncompatible(ITypeDescriptor td, object tdValue, ITypeReflector reflector)
	{
		Type dotNetType = reflector.GetDotNetType(td);
		if (tdValue == null || dotNetType.IsAssignableFrom(tdValue.GetType()))
		{
			if (tdValue == null && dotNetType.IsValueType)
			{
				if (dotNetType.IsGenericType)
				{
					return !dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
				}
				return true;
			}
			return false;
		}
		return true;
	}

	internal static bool IsMutable(Type t)
	{
		if (t == typeof(byte))
		{
			return false;
		}
		if (t == typeof(sbyte))
		{
			return false;
		}
		if (t == typeof(short))
		{
			return false;
		}
		if (t == typeof(ushort))
		{
			return false;
		}
		if (t == typeof(int))
		{
			return false;
		}
		if (t == typeof(uint))
		{
			return false;
		}
		if (t == typeof(long))
		{
			return false;
		}
		if (t == typeof(ulong))
		{
			return false;
		}
		if (t == typeof(float))
		{
			return false;
		}
		if (t == typeof(double))
		{
			return false;
		}
		if (t == typeof(string))
		{
			return false;
		}
		if (t == typeof(char))
		{
			return false;
		}
		if (t == typeof(bool))
		{
			return false;
		}
		if (t == typeof(DateTime))
		{
			return false;
		}
		if (t == typeof(TimeSpan))
		{
			return false;
		}
		if (t == typeof(Guid))
		{
			return false;
		}
		if (t == typeof(decimal))
		{
			return false;
		}
		if (t.IsEnum)
		{
			return false;
		}
		return true;
	}

	public static MemberInfo ProbeType(Type type, ITypeDescriptor typeDescriptor, BindingFlags bindingFlags)
	{
		ITypeDescriptorInternal typeDescriptorInternal = typeDescriptor as ITypeDescriptorInternal;
		if (typeDescriptorInternal != null && typeDescriptorInternal.ReflectionMemberInfo != null)
		{
			return typeDescriptorInternal.ReflectionMemberInfo;
		}
		MemberInfo memberInfo = Util.ProbeType(type, typeDescriptor.LobName, bindingFlags);
		if (typeDescriptorInternal != null)
		{
			return typeDescriptorInternal.ReflectionMemberInfo = memberInfo;
		}
		return memberInfo;
	}

	public static bool IsPrimitive(Type type)
	{
		if (type.FullName.StartsWith("System.", StringComparison.Ordinal) && (type == typeof(byte) || type == typeof(sbyte) || type == typeof(short) || type == typeof(ushort) || type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(float) || type == typeof(double) || type == typeof(string) || type == typeof(char) || type == typeof(bool) || type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(TimeSpan) || type == typeof(Guid) || type == typeof(decimal)))
		{
			return true;
		}
		return false;
	}
}
