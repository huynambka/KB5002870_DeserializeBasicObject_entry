using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[ClientCallableType(Name = "EntityInstanceIdEncoder", ServerTypeId = "{7B23E667-073D-42E2-B519-2FF52345735A}", ManagedClientNamespace = "Microsoft.BusinessData.Infrastructure", ClientLibraryTargets = (ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight))]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class EntityInstanceIdEncoder
{
	private const string prefix = "__";

	private static object lockMask;

	private static ushort[] masks;

	private static char[] hexChars;

	private static byte[] revHexChars;

	private static Type[] types;

	private static MethodInfo[] parseMethods;

	private static IDictionary<Type, byte> typeHash;

	static EntityInstanceIdEncoder()
	{
		lockMask = new object();
		masks = new ushort[4] { 15, 240, 3840, 61440 };
		hexChars = new char[16]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'a', 'b', 'c', 'd', 'e', 'f'
		};
		revHexChars = new byte[55];
		types = new Type[18];
		parseMethods = new MethodInfo[18];
		typeHash = new Dictionary<Type, byte>();
		lock (lockMask)
		{
			byte b = 0;
			for (b = 0; b < 10; b++)
			{
				revHexChars[b] = b;
			}
			for (byte b2 = 49; b2 <= 54; b2++)
			{
				revHexChars[b2] = b++;
			}
			b = 0;
			types[b++] = typeof(bool);
			types[b++] = typeof(byte);
			types[b++] = typeof(DateTime);
			types[b++] = typeof(decimal);
			types[b++] = typeof(double);
			types[b++] = typeof(short);
			types[b++] = typeof(int);
			types[b++] = typeof(long);
			types[b++] = typeof(sbyte);
			types[b++] = typeof(float);
			types[b++] = typeof(string);
			types[b++] = typeof(ushort);
			types[b++] = typeof(uint);
			types[b++] = typeof(ulong);
			types[b++] = typeof(Guid);
			types[b++] = typeof(object);
			types[b++] = typeof(char);
			types[b++] = typeof(TimeSpan);
			b = 0;
			Type[] array = types;
			foreach (Type key in array)
			{
				typeHash[key] = b++;
			}
			for (b = 0; b < types.Length; b++)
			{
				if (!types[b].Equals(typeof(string)) && !types[b].Equals(typeof(object)) && !types[b].Equals(typeof(Guid)))
				{
					parseMethods[b] = types[b].GetMethod("Parse", BindingFlags.Static | BindingFlags.Public, null, new Type[1] { typeof(string) }, null);
				}
			}
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
	[ClientCallableExceptionConstraint(FixedId = "argumentoutofrange", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "Need less than 26 subIdentifiers.")]
	[ClientCallable]
	public static string EncodeEntityInstanceId(object[] subIdentifiers)
	{
		if (subIdentifiers == null)
		{
			throw new ArgumentNullException("subIdentifiers");
		}
		if (subIdentifiers.Length > 25)
		{
			throw new ArgumentOutOfRangeException("subIdentifiers", "Need less than 26 subIdentifiers");
		}
		StringBuilder stringBuilder = new StringBuilder("__");
		stringBuilder.Append((char)(subIdentifiers.Length + 97));
		for (int i = 0; i < subIdentifiers.Length; i++)
		{
			Type type = ((subIdentifiers[i] != null) ? subIdentifiers[i].GetType() : typeof(object));
			if (typeHash.ContainsKey(type))
			{
				char value = (char)(typeHash[type] + 97);
				stringBuilder.Append(value);
			}
			else
			{
				type = typeof(object);
				char value2 = (char)(typeHash[type] + 97);
				stringBuilder.Append(value2);
			}
			string text = null;
			if (type.Equals(typeof(string)))
			{
				text = (string)subIdentifiers[i];
			}
			else if (type.Equals(typeof(DateTime)))
			{
				DateTime dateTime = (DateTime)subIdentifiers[i];
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					(char)(97 + dateTime.Kind),
					dateTime.Ticks.ToString(NumberFormatInfo.InvariantInfo)
				});
			}
			else if (type.Equals(typeof(Guid)))
			{
				text = subIdentifiers[i].ToString();
			}
			else if (type.Equals(typeof(object)))
			{
				if (subIdentifiers[i] != null)
				{
					throw new InvalidOperationException("Serialization of complex types is not supported");
				}
				text = "null";
			}
			else
			{
				text = subIdentifiers[i].ToString();
			}
			if (!type.Equals(typeof(Guid)))
			{
				HexEncode((char)(text.Length << 2), stringBuilder);
				HexEncode(text, stringBuilder);
			}
			else
			{
				HexEncode((char)text.Length, stringBuilder);
				stringBuilder.Append(text);
			}
		}
		return stringBuilder.ToString();
	}

	public static object[] DecodeEntityInstanceId(string encodedId)
	{
		if (string.IsNullOrEmpty(encodedId))
		{
			throw new ArgumentException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_EntityInstanceIdEncoder_IdNull"), "encodedId");
		}
		int num = 0;
		if (encodedId.StartsWith("__", StringComparison.Ordinal))
		{
			num = "__".Length;
			try
			{
				char c = encodedId[num++];
				object[] array = new object[c - 97];
				for (int i = 0; i < array.Length; i++)
				{
					char c2 = (char)(encodedId[num++] - 97);
					Type type = types[(uint)c2];
					char c3 = HexDecode(encodedId, num);
					num += 4;
					string text = ((!type.Equals(typeof(Guid))) ? HexDecode(encodedId, num, c3).ToString() : encodedId.Substring(num, c3));
					num += c3;
					if (type.Equals(typeof(string)))
					{
						array[i] = text;
					}
					else if (type.Equals(typeof(DateTime)))
					{
						array[i] = new DateTime(long.Parse(text.Substring(1), NumberFormatInfo.InvariantInfo), (DateTimeKind)(text[0] - 97));
					}
					else if (type.Equals(typeof(Guid)))
					{
						array[i] = new Guid(text);
					}
					else if (type.Equals(typeof(object)))
					{
						if (!text.Equals("null", StringComparison.OrdinalIgnoreCase))
						{
							throw new InvalidOperationException("Deserialization of complex types is not supported");
						}
						array[i] = null;
					}
					else
					{
						array[i] = parseMethods[(uint)c2].Invoke(null, new object[1] { text });
					}
				}
				return array;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701935718u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Rethrowing exception: Error decoding EntityInstanceId '" + encodedId + "': " + ex.ToString());
				throw;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_EntityInstanceIdEncoder_BadEncoding"), new object[1] { encodedId }));
	}

	public static bool IsEncodedIdentifier(string candidateIdentifier)
	{
		if (candidateIdentifier == null)
		{
			throw new ArgumentNullException("candidateIdentifier");
		}
		return candidateIdentifier.StartsWith("__", StringComparison.Ordinal);
	}

	private static void HexEncode(string data, StringBuilder buf)
	{
		for (int i = 0; i < data.Length; i++)
		{
			HexEncode(data[i], buf);
		}
	}

	private static void HexEncode(char chr, StringBuilder buf)
	{
		for (int i = 0; i < 4; i++)
		{
			buf.Append(hexChars[(chr & masks[i]) >> (i << 2)]);
		}
	}

	private static StringBuilder HexDecode(string data, int index, int charsToRead)
	{
		StringBuilder stringBuilder = new StringBuilder(charsToRead >> 2);
		for (int i = index; i < index + charsToRead; i += 4)
		{
			char value = HexDecode(data, i);
			stringBuilder.Append(value);
		}
		return stringBuilder;
	}

	private static char HexDecode(string data, int index)
	{
		char c = '\0';
		for (int i = 0; i < 4; i++)
		{
			byte b = revHexChars[data[i + index] - 48];
			c = (char)(c | (b << (i << 2)));
		}
		return c;
	}

	internal static bool IsSupportedIdentifierType(Type t)
	{
		Type[] array = types;
		foreach (Type type in array)
		{
			if (t == type)
			{
				return true;
			}
		}
		return false;
	}
}
