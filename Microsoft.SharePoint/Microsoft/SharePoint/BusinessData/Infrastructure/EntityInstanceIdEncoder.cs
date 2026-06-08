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

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003602 RID: 13826
	[ClientCallableType(Name = "EntityInstanceIdEncoder", ServerTypeId = "{7B23E667-073D-42E2-B519-2FF52345735A}", ManagedClientNamespace = "Microsoft.BusinessData.Infrastructure", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework | ClientLibraryTargets.Silverlight)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class EntityInstanceIdEncoder
	{
		// Token: 0x06020295 RID: 131733 RVA: 0x00B25630 File Offset: 0x00B23830
		static EntityInstanceIdEncoder()
		{
			lock (EntityInstanceIdEncoder.lockMask)
			{
				byte b;
				for (b = 0; b < 10; b += 1)
				{
					EntityInstanceIdEncoder.revHexChars[(int)b] = b;
				}
				for (byte b2 = 49; b2 <= 54; b2 += 1)
				{
					byte[] array = EntityInstanceIdEncoder.revHexChars;
					int num = (int)b2;
					byte b3 = b;
					b = b3 + 1;
					array[num] = b3;
				}
				b = 0;
				Type[] array2 = EntityInstanceIdEncoder.types;
				byte b4 = b;
				b = b4 + 1;
				array2[(int)b4] = typeof(bool);
				Type[] array3 = EntityInstanceIdEncoder.types;
				byte b5 = b;
				b = b5 + 1;
				array3[(int)b5] = typeof(byte);
				Type[] array4 = EntityInstanceIdEncoder.types;
				byte b6 = b;
				b = b6 + 1;
				array4[(int)b6] = typeof(DateTime);
				Type[] array5 = EntityInstanceIdEncoder.types;
				byte b7 = b;
				b = b7 + 1;
				array5[(int)b7] = typeof(decimal);
				Type[] array6 = EntityInstanceIdEncoder.types;
				byte b8 = b;
				b = b8 + 1;
				array6[(int)b8] = typeof(double);
				Type[] array7 = EntityInstanceIdEncoder.types;
				byte b9 = b;
				b = b9 + 1;
				array7[(int)b9] = typeof(short);
				Type[] array8 = EntityInstanceIdEncoder.types;
				byte b10 = b;
				b = b10 + 1;
				array8[(int)b10] = typeof(int);
				Type[] array9 = EntityInstanceIdEncoder.types;
				byte b11 = b;
				b = b11 + 1;
				array9[(int)b11] = typeof(long);
				Type[] array10 = EntityInstanceIdEncoder.types;
				byte b12 = b;
				b = b12 + 1;
				array10[(int)b12] = typeof(sbyte);
				Type[] array11 = EntityInstanceIdEncoder.types;
				byte b13 = b;
				b = b13 + 1;
				array11[(int)b13] = typeof(float);
				Type[] array12 = EntityInstanceIdEncoder.types;
				byte b14 = b;
				b = b14 + 1;
				array12[(int)b14] = typeof(string);
				Type[] array13 = EntityInstanceIdEncoder.types;
				byte b15 = b;
				b = b15 + 1;
				array13[(int)b15] = typeof(ushort);
				Type[] array14 = EntityInstanceIdEncoder.types;
				byte b16 = b;
				b = b16 + 1;
				array14[(int)b16] = typeof(uint);
				Type[] array15 = EntityInstanceIdEncoder.types;
				byte b17 = b;
				b = b17 + 1;
				array15[(int)b17] = typeof(ulong);
				Type[] array16 = EntityInstanceIdEncoder.types;
				byte b18 = b;
				b = b18 + 1;
				array16[(int)b18] = typeof(Guid);
				Type[] array17 = EntityInstanceIdEncoder.types;
				byte b19 = b;
				b = b19 + 1;
				array17[(int)b19] = typeof(object);
				Type[] array18 = EntityInstanceIdEncoder.types;
				byte b20 = b;
				b = b20 + 1;
				array18[(int)b20] = typeof(char);
				Type[] array19 = EntityInstanceIdEncoder.types;
				byte b21 = b;
				b = b21 + 1;
				array19[(int)b21] = typeof(TimeSpan);
				b = 0;
				foreach (Type type in EntityInstanceIdEncoder.types)
				{
					IDictionary<Type, byte> dictionary = EntityInstanceIdEncoder.typeHash;
					Type type2 = type;
					byte b22 = b;
					b = b22 + 1;
					dictionary[type2] = b22;
				}
				b = 0;
				while ((int)b < EntityInstanceIdEncoder.types.Length)
				{
					if (!EntityInstanceIdEncoder.types[(int)b].Equals(typeof(string)) && !EntityInstanceIdEncoder.types[(int)b].Equals(typeof(object)) && !EntityInstanceIdEncoder.types[(int)b].Equals(typeof(Guid)))
					{
						EntityInstanceIdEncoder.parseMethods[(int)b] = EntityInstanceIdEncoder.types[(int)b].GetMethod("Parse", BindingFlags.Static | BindingFlags.Public, null, new Type[] { typeof(string) }, null);
					}
					b += 1;
				}
			}
		}

		// Token: 0x06020296 RID: 131734 RVA: 0x00B25968 File Offset: 0x00B23B68
		[ClientCallableExceptionConstraint(FixedId = "argumentoutofrange", ErrorType = typeof(ArgumentOutOfRangeException), Condition = "Need less than 26 subIdentifiers.")]
		[ClientCallable]
		[ClientCallableExceptionConstraint(FixedId = "argumentnull", ErrorType = typeof(ArgumentNullException), Condition = "Atleast one of the parameters is null.")]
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
				if (EntityInstanceIdEncoder.typeHash.ContainsKey(type))
				{
					char c = (char)(EntityInstanceIdEncoder.typeHash[type] + 97);
					stringBuilder.Append(c);
				}
				else
				{
					type = typeof(object);
					char c2 = (char)(EntityInstanceIdEncoder.typeHash[type] + 97);
					stringBuilder.Append(c2);
				}
				string text;
				if (type.Equals(typeof(string)))
				{
					text = (string)subIdentifiers[i];
				}
				else if (type.Equals(typeof(DateTime)))
				{
					DateTime dateTime = (DateTime)subIdentifiers[i];
					text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[]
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
					EntityInstanceIdEncoder.HexEncode((char)(text.Length << 2), stringBuilder);
					EntityInstanceIdEncoder.HexEncode(text, stringBuilder);
				}
				else
				{
					EntityInstanceIdEncoder.HexEncode((char)text.Length, stringBuilder);
					stringBuilder.Append(text);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06020297 RID: 131735 RVA: 0x00B25B54 File Offset: 0x00B23D54
		public static object[] DecodeEntityInstanceId(string encodedId)
		{
			if (string.IsNullOrEmpty(encodedId))
			{
				throw new ArgumentException(Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_EntityInstanceIdEncoder_IdNull"), "encodedId");
			}
			if (encodedId.StartsWith("__", StringComparison.Ordinal))
			{
				int num = "__".Length;
				object[] array2;
				try
				{
					char c = encodedId[num++];
					object[] array = new object[(int)(c - 'a')];
					for (int i = 0; i < array.Length; i++)
					{
						char c2 = encodedId[num++] - 'a';
						Type type = EntityInstanceIdEncoder.types[(int)c2];
						char c3 = EntityInstanceIdEncoder.HexDecode(encodedId, num);
						num += 4;
						string text = ((!type.Equals(typeof(Guid))) ? EntityInstanceIdEncoder.HexDecode(encodedId, num, (int)c3).ToString() : encodedId.Substring(num, (int)c3));
						num += (int)c3;
						if (type.Equals(typeof(string)))
						{
							array[i] = text;
						}
						else if (type.Equals(typeof(DateTime)))
						{
							array[i] = new DateTime(long.Parse(text.Substring(1), NumberFormatInfo.InvariantInfo), (DateTimeKind)(text[0] - 'a'));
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
							array[i] = EntityInstanceIdEncoder.parseMethods[(int)c2].Invoke(null, new object[] { text });
						}
					}
					array2 = array;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1701935718U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Rethrowing exception: Error decoding EntityInstanceId '" + encodedId + "': " + ex.ToString());
					throw;
				}
				return array2;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Microsoft.BusinessData.Resources.ResourceManager.GetString("ApplicationRegistry_EntityInstanceIdEncoder_BadEncoding"), new object[] { encodedId }));
		}

		// Token: 0x06020298 RID: 131736 RVA: 0x00B25D78 File Offset: 0x00B23F78
		public static bool IsEncodedIdentifier(string candidateIdentifier)
		{
			if (candidateIdentifier == null)
			{
				throw new ArgumentNullException("candidateIdentifier");
			}
			return candidateIdentifier.StartsWith("__", StringComparison.Ordinal);
		}

		// Token: 0x06020299 RID: 131737 RVA: 0x00B25D94 File Offset: 0x00B23F94
		private static void HexEncode(string data, StringBuilder buf)
		{
			for (int i = 0; i < data.Length; i++)
			{
				EntityInstanceIdEncoder.HexEncode(data[i], buf);
			}
		}

		// Token: 0x0602029A RID: 131738 RVA: 0x00B25DC0 File Offset: 0x00B23FC0
		private static void HexEncode(char chr, StringBuilder buf)
		{
			for (int i = 0; i < 4; i++)
			{
				buf.Append(EntityInstanceIdEncoder.hexChars[(int)((chr & (char)EntityInstanceIdEncoder.masks[i]) >> ((i << 2) & 31))]);
			}
		}

		// Token: 0x0602029B RID: 131739 RVA: 0x00B25DF8 File Offset: 0x00B23FF8
		private static StringBuilder HexDecode(string data, int index, int charsToRead)
		{
			StringBuilder stringBuilder = new StringBuilder(charsToRead >> 2);
			for (int i = index; i < index + charsToRead; i += 4)
			{
				char c = EntityInstanceIdEncoder.HexDecode(data, i);
				stringBuilder.Append(c);
			}
			return stringBuilder;
		}

		// Token: 0x0602029C RID: 131740 RVA: 0x00B25E30 File Offset: 0x00B24030
		private static char HexDecode(string data, int index)
		{
			char c = '\0';
			for (int i = 0; i < 4; i++)
			{
				byte b = EntityInstanceIdEncoder.revHexChars[(int)(data[i + index] - '0')];
				c = (char)((int)c | ((int)b << (i << 2)));
			}
			return c;
		}

		// Token: 0x0602029D RID: 131741 RVA: 0x00B25E6C File Offset: 0x00B2406C
		internal static bool IsSupportedIdentifierType(Type t)
		{
			foreach (Type type in EntityInstanceIdEncoder.types)
			{
				if (t == type)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0401A4BC RID: 107708
		private const string prefix = "__";

		// Token: 0x0401A4BD RID: 107709
		private static object lockMask = new object();

		// Token: 0x0401A4BE RID: 107710
		private static ushort[] masks = new ushort[] { 15, 240, 3840, 61440 };

		// Token: 0x0401A4BF RID: 107711
		private static char[] hexChars = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'a', 'b', 'c', 'd', 'e', 'f'
		};

		// Token: 0x0401A4C0 RID: 107712
		private static byte[] revHexChars = new byte[55];

		// Token: 0x0401A4C1 RID: 107713
		private static Type[] types = new Type[18];

		// Token: 0x0401A4C2 RID: 107714
		private static MethodInfo[] parseMethods = new MethodInfo[18];

		// Token: 0x0401A4C3 RID: 107715
		private static IDictionary<Type, byte> typeHash = new Dictionary<Type, byte>();
	}
}
