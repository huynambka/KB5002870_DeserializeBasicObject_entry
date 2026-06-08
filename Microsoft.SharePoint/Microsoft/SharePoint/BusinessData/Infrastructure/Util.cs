using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200362E RID: 13870
	internal static class Util
	{
		// Token: 0x06020387 RID: 131975 RVA: 0x00B2A614 File Offset: 0x00B28814
		internal static string FixupWildcardedString(string clientString, string wildcard, string escapeFormat)
		{
			StringBuilder stringBuilder = new StringBuilder(clientString.Length);
			for (int i = 0; i < clientString.Length; i++)
			{
				if (clientString[i] == '\\')
				{
					if (i + 1 >= clientString.Length)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WildcardFilter_InvalidTermination"), new object[] { clientString }), "clientString");
					}
					if (clientString[i + 1] == '\\')
					{
						stringBuilder.Append('\\');
						i++;
					}
					else
					{
						if (clientString[i + 1] != '*')
						{
							throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_WildcardFilter_InvalidSyntax"), new object[] { clientString }), "clientString");
						}
						if (wildcard.Equals("*"))
						{
							stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, escapeFormat, new object[] { wildcard }));
						}
						else
						{
							stringBuilder.Append('*');
						}
						i++;
					}
				}
				else if (!wildcard.Equals("*") && i + wildcard.Length - 1 < clientString.Length && clientString.Substring(i, wildcard.Length).Equals(wildcard))
				{
					stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, escapeFormat, new object[] { wildcard }));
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

		// Token: 0x06020388 RID: 131976 RVA: 0x00B2A7B8 File Offset: 0x00B289B8
		internal static string ReverseFixupWildcardedString(string clientString, string wildcard, string escapeFormat)
		{
			if (clientString == null)
			{
				return null;
			}
			string text = string.Format(CultureInfo.CurrentCulture, escapeFormat, new object[] { wildcard });
			if (!(wildcard == "*"))
			{
				return clientString.Replace(text, "\0").Replace(wildcard, "\u0001").Replace("\\", "\\\\")
					.Replace("*", "\\*")
					.Replace("\u0001", "*")
					.Replace("\0", wildcard);
			}
			if (escapeFormat == "\\{0}")
			{
				return clientString;
			}
			return clientString.Replace(text, "\\*");
		}

		// Token: 0x06020389 RID: 131977 RVA: 0x00B2A85A File Offset: 0x00B28A5A
		internal static string EscapeWildcards(string unescaped)
		{
			return unescaped.Replace("\\", "\\\\").Replace("*", "\\*");
		}

		// Token: 0x0602038A RID: 131978 RVA: 0x00B2A87C File Offset: 0x00B28A7C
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

		// Token: 0x0602038B RID: 131979 RVA: 0x00B2A914 File Offset: 0x00B28B14
		internal static bool AreTypesIncompatible(ITypeDescriptor td, object tdValue, ITypeReflector reflector)
		{
			Type dotNetType = reflector.GetDotNetType(td);
			return (tdValue != null && !dotNetType.IsAssignableFrom(tdValue.GetType())) || (tdValue == null && dotNetType.IsValueType && (!dotNetType.IsGenericType || !dotNetType.GetGenericTypeDefinition().Equals(typeof(Nullable<>))));
		}

		// Token: 0x0602038C RID: 131980 RVA: 0x00B2A96C File Offset: 0x00B28B6C
		internal static bool IsMutable(Type t)
		{
			return !(t == typeof(byte)) && !(t == typeof(sbyte)) && !(t == typeof(short)) && !(t == typeof(ushort)) && !(t == typeof(int)) && !(t == typeof(uint)) && !(t == typeof(long)) && !(t == typeof(ulong)) && !(t == typeof(float)) && !(t == typeof(double)) && !(t == typeof(string)) && !(t == typeof(char)) && !(t == typeof(bool)) && !(t == typeof(DateTime)) && !(t == typeof(TimeSpan)) && !(t == typeof(Guid)) && !(t == typeof(decimal)) && !t.IsEnum;
		}

		// Token: 0x0602038D RID: 131981 RVA: 0x00B2AAD8 File Offset: 0x00B28CD8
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

		// Token: 0x0602038E RID: 131982 RVA: 0x00B2AB24 File Offset: 0x00B28D24
		public static bool IsPrimitive(Type type)
		{
			return type.FullName.StartsWith("System.", StringComparison.Ordinal) && (type == typeof(byte) || type == typeof(sbyte) || type == typeof(short) || type == typeof(ushort) || type == typeof(short) || type == typeof(int) || type == typeof(long) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(float) || type == typeof(double) || type == typeof(string) || type == typeof(char) || type == typeof(bool) || type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(TimeSpan) || type == typeof(Guid) || type == typeof(decimal));
		}
	}
}
