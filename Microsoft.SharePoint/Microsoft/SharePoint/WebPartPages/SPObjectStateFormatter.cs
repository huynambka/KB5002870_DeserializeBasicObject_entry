using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003015 RID: 12309
	internal sealed class SPObjectStateFormatter : IFormatter
	{
		// Token: 0x0601DCC7 RID: 122055 RVA: 0x00A4C11C File Offset: 0x00A4A31C
		public SPObjectStateFormatter()
			: this(true)
		{
		}

		// Token: 0x0601DCC8 RID: 122056 RVA: 0x00A4C125 File Offset: 0x00A4A325
		internal SPObjectStateFormatter(bool throwOnErrorDeserializing)
		{
			this._throwOnErrorDeserializing = throwOnErrorDeserializing;
		}

		// Token: 0x0601DCC9 RID: 122057 RVA: 0x00A4C134 File Offset: 0x00A4A334
		private void AddDeserializationStringReference(string s)
		{
			if (this._stringTableCount == 255)
			{
				this._stringTableCount = 0;
			}
			this._stringList[this._stringTableCount] = s;
			this._stringTableCount++;
		}

		// Token: 0x0601DCCA RID: 122058 RVA: 0x00A4C166 File Offset: 0x00A4A366
		private void AddDeserializationTypeReference(Type type)
		{
			this._typeList.Add(type);
		}

		// Token: 0x0601DCCB RID: 122059 RVA: 0x00A4C178 File Offset: 0x00A4A378
		private void AddSerializationStringReference(string s)
		{
			if (this._stringTableCount == 255)
			{
				this._stringTableCount = 0;
			}
			string text = this._stringList[this._stringTableCount];
			if (text != null)
			{
				this._stringTable.Remove(text);
			}
			this._stringTable[s] = this._stringTableCount;
			this._stringList[this._stringTableCount] = s;
			this._stringTableCount++;
		}

		// Token: 0x0601DCCC RID: 122060 RVA: 0x00A4C1EC File Offset: 0x00A4A3EC
		private void AddSerializationTypeReference(Type type)
		{
			int count = this._typeTable.Count;
			this._typeTable[type] = count;
		}

		// Token: 0x0601DCCD RID: 122061 RVA: 0x00A4C218 File Offset: 0x00A4A418
		public object Deserialize(Stream inputStream)
		{
			if (inputStream == null)
			{
				throw new ArgumentNullException("inputStream");
			}
			Exception ex = null;
			this.InitializeDeserializer();
			SPObjectStateFormatter.SerializerBinaryReader serializerBinaryReader = new SPObjectStateFormatter.SerializerBinaryReader(inputStream);
			try
			{
				byte b = serializerBinaryReader.ReadByte();
				if (b == 255)
				{
					byte b2 = serializerBinaryReader.ReadByte();
					if (b2 == 1)
					{
						return this.DeserializeValue(serializerBinaryReader);
					}
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			throw new ArgumentException(WebPartPageResource.GetString("InvalidSerializedData"), ex);
		}

		// Token: 0x0601DCCE RID: 122062 RVA: 0x00A4C294 File Offset: 0x00A4A494
		public object Deserialize(string inputString)
		{
			if (string.IsNullOrEmpty(inputString))
			{
				throw new ArgumentNullException("inputString");
			}
			byte[] array = Convert.FromBase64String(inputString);
			int num = array.Length;
			object obj = null;
			MemoryStream memoryStream = SPObjectStateFormatter.GetMemoryStream();
			try
			{
				memoryStream.Write(array, 0, num);
				memoryStream.Position = 0L;
				obj = this.Deserialize(memoryStream);
			}
			finally
			{
				SPObjectStateFormatter.ReleaseMemoryStream(memoryStream);
			}
			return obj;
		}

		// Token: 0x0601DCCF RID: 122063 RVA: 0x00A4C2FC File Offset: 0x00A4A4FC
		private IndexedString DeserializeIndexedString(SPObjectStateFormatter.SerializerBinaryReader reader, byte token)
		{
			if (token == 31)
			{
				int num = (int)reader.ReadByte();
				return new IndexedString(this._stringList[num]);
			}
			string text = reader.ReadString();
			this.AddDeserializationStringReference(text);
			return new IndexedString(text);
		}

		// Token: 0x0601DCD0 RID: 122064 RVA: 0x00A4C338 File Offset: 0x00A4A538
		private Type DeserializeType(SPObjectStateFormatter.SerializerBinaryReader reader)
		{
			byte b = reader.ReadByte();
			if (b == 43)
			{
				int num = reader.ReadEncodedInt32();
				return (Type)this._typeList[num];
			}
			string text = reader.ReadString();
			Type type = null;
			try
			{
				SerializationBinder binder = this.Binder;
				if (b == 42)
				{
					type = binder.BindToType(SPObjectStateFormatter.SystemWebAssembly.FullName, text);
				}
				else
				{
					type = binder.BindToType(null, text);
				}
			}
			catch (Exception ex)
			{
				if (this._throwOnErrorDeserializing)
				{
					throw;
				}
				ULS.SendTraceTag(3981579U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to deserialize type. {0}", new object[] { ex.ToString() });
			}
			this.AddDeserializationTypeReference(type);
			return type;
		}

		// Token: 0x0601DCD1 RID: 122065 RVA: 0x00A4C3FC File Offset: 0x00A4A5FC
		private object DeserializeValue(SPObjectStateFormatter.SerializerBinaryReader reader)
		{
			byte b = reader.ReadByte();
			byte b2 = b;
			switch (b2)
			{
			case 1:
				return reader.ReadInt16();
			case 2:
				return reader.ReadEncodedInt32();
			case 3:
				return reader.ReadByte();
			case 4:
				return reader.ReadChar();
			case 5:
				return reader.ReadString();
			case 6:
				return DateTime.FromBinary(reader.ReadInt64());
			case 7:
				return reader.ReadDouble();
			case 8:
				return reader.ReadSingle();
			case 9:
				return Color.FromArgb(reader.ReadInt32());
			case 10:
				return Color.FromKnownColor((KnownColor)reader.ReadEncodedInt32());
			case 11:
			{
				Type type = this.DeserializeType(reader);
				int num = reader.ReadEncodedInt32();
				return Enum.ToObject(type, num);
			}
			case 12:
				return Color.Empty;
			case 13:
			case 14:
			case 17:
			case 18:
			case 19:
			case 26:
			case 29:
			case 32:
			case 33:
			case 34:
			case 35:
			case 36:
			case 37:
			case 38:
			case 39:
			case 41:
			case 42:
			case 43:
			case 44:
			case 45:
			case 46:
			case 47:
			case 48:
			case 49:
				break;
			case 15:
				return new Pair(this.DeserializeValue(reader), this.DeserializeValue(reader));
			case 16:
				return new Triplet(this.DeserializeValue(reader), this.DeserializeValue(reader), this.DeserializeValue(reader));
			case 20:
			{
				Type type2 = this.DeserializeType(reader);
				int num2 = reader.ReadEncodedInt32();
				Array array = Array.CreateInstance(type2, num2);
				for (int i = 0; i < num2; i++)
				{
					array.SetValue(this.DeserializeValue(reader), i);
				}
				return array;
			}
			case 21:
			{
				int num3 = reader.ReadEncodedInt32();
				string[] array2 = new string[num3];
				for (int j = 0; j < num3; j++)
				{
					array2[j] = reader.ReadString();
				}
				return array2;
			}
			case 22:
			{
				int num4 = reader.ReadEncodedInt32();
				ArrayList arrayList = new ArrayList(num4);
				for (int k = 0; k < num4; k++)
				{
					arrayList.Add(this.DeserializeValue(reader));
				}
				return arrayList;
			}
			case 23:
			case 24:
			{
				int num5 = reader.ReadEncodedInt32();
				IDictionary dictionary;
				if (b == 23)
				{
					dictionary = new Hashtable(num5);
				}
				else
				{
					dictionary = new HybridDictionary(num5);
				}
				for (int l = 0; l < num5; l++)
				{
					dictionary.Add(this.DeserializeValue(reader), this.DeserializeValue(reader));
				}
				return dictionary;
			}
			case 25:
				return this.DeserializeType(reader);
			case 27:
				return new Unit(reader.ReadDouble(), (UnitType)reader.ReadInt32());
			case 28:
				return Unit.Empty;
			case 30:
			case 31:
				return this.DeserializeIndexedString(reader, b);
			case 40:
			{
				object obj = null;
				Type type3 = this.DeserializeType(reader);
				string text = reader.ReadString();
				if (type3 != null)
				{
					TypeConverter converter = TypeDescriptor.GetConverter(type3);
					try
					{
						obj = converter.ConvertFromInvariantString(text);
					}
					catch (Exception ex)
					{
						if (this._throwOnErrorDeserializing)
						{
							throw;
						}
						ULS.SendTraceTag(3981580U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to deserialize TypeConverted value. {0}", new object[] { ex.ToString() });
					}
				}
				return obj;
			}
			case 50:
			{
				int num6 = reader.ReadEncodedInt32();
				byte[] array3 = new byte[num6];
				if (num6 != 0)
				{
					reader.Read(array3, 0, num6);
				}
				object obj2 = null;
				MemoryStream memoryStream = SPObjectStateFormatter.GetMemoryStream();
				try
				{
					memoryStream.Write(array3, 0, num6);
					memoryStream.Position = 0L;
					obj2 = ((IFormatter)new BinaryFormatter
					{
						Binder = this.Binder,
						SurrogateSelector = new DataSetSurrogateSelector(XmlValidator.Default)
					}).Deserialize(memoryStream);
				}
				catch (Exception ex2)
				{
					if (this._throwOnErrorDeserializing)
					{
						throw;
					}
					ULS.SendTraceTag(3981581U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Failed to deserialize value. {0}", new object[] { ex2.ToString() });
				}
				finally
				{
					SPObjectStateFormatter.ReleaseMemoryStream(memoryStream);
				}
				return obj2;
			}
			default:
				if (b2 != 60)
				{
					switch (b2)
					{
					case 100:
						return null;
					case 101:
						return string.Empty;
					case 102:
						return 0;
					case 103:
						return true;
					case 104:
						return false;
					}
				}
				else
				{
					Type type4 = this.DeserializeType(reader);
					int num7 = reader.ReadEncodedInt32();
					int num8 = reader.ReadEncodedInt32();
					if (num8 > num7)
					{
						throw new InvalidOperationException(WebPartPageResource.GetString("InvalidSerializedData"));
					}
					Array array4 = Array.CreateInstance(type4, num7);
					for (int m = 0; m < num8; m++)
					{
						int num9 = reader.ReadEncodedInt32();
						if (num9 >= num7 || num9 < 0)
						{
							throw new InvalidOperationException(WebPartPageResource.GetString("InvalidSerializedData"));
						}
						array4.SetValue(this.DeserializeValue(reader), num9);
					}
					return array4;
				}
				break;
			}
			throw new InvalidOperationException(WebPartPageResource.GetString("InvalidSerializedData"));
		}

		// Token: 0x0601DCD2 RID: 122066 RVA: 0x00A4C8FC File Offset: 0x00A4AAFC
		private static MemoryStream GetMemoryStream()
		{
			MemoryStream memoryStream = null;
			if (SPObjectStateFormatter._streams.Count > 0)
			{
				lock (SPObjectStateFormatter._streams)
				{
					if (SPObjectStateFormatter._streams.Count > 0)
					{
						memoryStream = (MemoryStream)SPObjectStateFormatter._streams.Pop();
					}
				}
			}
			if (memoryStream == null)
			{
				memoryStream = new MemoryStream(2048);
			}
			return memoryStream;
		}

		// Token: 0x0601DCD3 RID: 122067 RVA: 0x00A4C970 File Offset: 0x00A4AB70
		private void InitializeDeserializer()
		{
			this._typeList = new ArrayList();
			for (int i = 0; i < SPObjectStateFormatter.KnownTypes.Length; i++)
			{
				this.AddDeserializationTypeReference(SPObjectStateFormatter.KnownTypes[i]);
			}
			this._stringList = new string[255];
			this._stringTableCount = 0;
		}

		// Token: 0x0601DCD4 RID: 122068 RVA: 0x00A4C9C0 File Offset: 0x00A4ABC0
		private void InitializeSerializer()
		{
			this._typeTable = new HybridDictionary();
			for (int i = 0; i < SPObjectStateFormatter.KnownTypes.Length; i++)
			{
				this.AddSerializationTypeReference(SPObjectStateFormatter.KnownTypes[i]);
			}
			this._stringList = new string[255];
			this._stringTable = new Hashtable();
			this._stringTableCount = 0;
		}

		// Token: 0x0601DCD5 RID: 122069 RVA: 0x00A4CA1C File Offset: 0x00A4AC1C
		private static void ReleaseMemoryStream(MemoryStream stream)
		{
			stream.Position = 0L;
			stream.SetLength(0L);
			lock (SPObjectStateFormatter._streams)
			{
				SPObjectStateFormatter._streams.Push(stream);
			}
		}

		// Token: 0x0601DCD6 RID: 122070 RVA: 0x00A4CA70 File Offset: 0x00A4AC70
		public string Serialize(object stateGraph)
		{
			string text = null;
			MemoryStream memoryStream = SPObjectStateFormatter.GetMemoryStream();
			try
			{
				this.Serialize(memoryStream, stateGraph);
				memoryStream.SetLength(memoryStream.Position);
				byte[] buffer = memoryStream.GetBuffer();
				int num = (int)memoryStream.Length;
				text = Convert.ToBase64String(buffer, 0, num);
			}
			finally
			{
				SPObjectStateFormatter.ReleaseMemoryStream(memoryStream);
			}
			return text;
		}

		// Token: 0x0601DCD7 RID: 122071 RVA: 0x00A4CACC File Offset: 0x00A4ACCC
		public void Serialize(Stream outputStream, object stateGraph)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			this.InitializeSerializer();
			SPObjectStateFormatter.SerializerBinaryWriter serializerBinaryWriter = new SPObjectStateFormatter.SerializerBinaryWriter(outputStream);
			serializerBinaryWriter.Write(byte.MaxValue);
			serializerBinaryWriter.Write(1);
			this.SerializeValue(serializerBinaryWriter, stateGraph);
		}

		// Token: 0x0601DCD8 RID: 122072 RVA: 0x00A4CB10 File Offset: 0x00A4AD10
		private void SerializeIndexedString(SPObjectStateFormatter.SerializerBinaryWriter writer, string s)
		{
			object obj = this._stringTable[s];
			if (obj != null)
			{
				writer.Write(31);
				writer.Write((byte)((int)obj));
				return;
			}
			this.AddSerializationStringReference(s);
			writer.Write(30);
			writer.Write(s);
		}

		// Token: 0x0601DCD9 RID: 122073 RVA: 0x00A4CB5C File Offset: 0x00A4AD5C
		private void SerializeType(SPObjectStateFormatter.SerializerBinaryWriter writer, Type type)
		{
			object obj = this._typeTable[type];
			if (obj != null)
			{
				writer.Write(43);
				writer.WriteEncoded((int)obj);
				return;
			}
			SerializationBinder binder = this.Binder;
			string text;
			string text2;
			binder.BindToName(type, out text, out text2);
			this.AddSerializationTypeReference(type);
			if (type.Assembly == SPObjectStateFormatter.SystemWebAssembly)
			{
				writer.Write(42);
				writer.Write(type.FullName);
				return;
			}
			writer.Write(41);
			writer.Write(type.AssemblyQualifiedName);
		}

		// Token: 0x0601DCDA RID: 122074 RVA: 0x00A4CBE4 File Offset: 0x00A4ADE4
		private void SerializeValue(SPObjectStateFormatter.SerializerBinaryWriter writer, object value)
		{
			try
			{
				Stack stack = new Stack();
				stack.Push(value);
				do
				{
					value = stack.Pop();
					if (value == null)
					{
						writer.Write(100);
					}
					else if (value is string)
					{
						string text = (string)value;
						if (text.Length == 0)
						{
							writer.Write(101);
						}
						else
						{
							writer.Write(5);
							writer.Write(text);
						}
					}
					else if (value is int)
					{
						int num = (int)value;
						if (num == 0)
						{
							writer.Write(102);
						}
						else
						{
							writer.Write(2);
							writer.WriteEncoded(num);
						}
					}
					else if (value is Pair)
					{
						writer.Write(15);
						Pair pair = (Pair)value;
						stack.Push(pair.Second);
						stack.Push(pair.First);
					}
					else if (value is Triplet)
					{
						writer.Write(16);
						Triplet triplet = (Triplet)value;
						stack.Push(triplet.Third);
						stack.Push(triplet.Second);
						stack.Push(triplet.First);
					}
					else if (value is IndexedString)
					{
						this.SerializeIndexedString(writer, ((IndexedString)value).Value);
					}
					else if (value.GetType() == typeof(ArrayList))
					{
						writer.Write(22);
						ArrayList arrayList = (ArrayList)value;
						writer.WriteEncoded(arrayList.Count);
						for (int i = arrayList.Count - 1; i >= 0; i--)
						{
							stack.Push(arrayList[i]);
						}
					}
					else if (value is bool)
					{
						if ((bool)value)
						{
							writer.Write(103);
						}
						else
						{
							writer.Write(104);
						}
					}
					else if (value is byte)
					{
						writer.Write(3);
						writer.Write((byte)value);
					}
					else if (value is char)
					{
						writer.Write(4);
						writer.Write((char)value);
					}
					else if (value is DateTime)
					{
						writer.Write(6);
						writer.Write(((DateTime)value).ToBinary());
					}
					else if (value is double)
					{
						writer.Write(7);
						writer.Write((double)value);
					}
					else if (value is short)
					{
						writer.Write(1);
						writer.Write((short)value);
					}
					else if (value is float)
					{
						writer.Write(8);
						writer.Write((float)value);
					}
					else
					{
						if (value is IDictionary)
						{
							bool flag = false;
							if (value.GetType() == typeof(Hashtable))
							{
								writer.Write(23);
								flag = true;
							}
							else if (value.GetType() == typeof(HybridDictionary))
							{
								writer.Write(24);
								flag = true;
							}
							if (flag)
							{
								IDictionary dictionary = (IDictionary)value;
								writer.WriteEncoded(dictionary.Count);
								if (dictionary.Count == 0)
								{
									goto IL_06FF;
								}
								using (IDictionaryEnumerator enumerator = dictionary.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
										stack.Push(dictionaryEntry.Value);
										stack.Push(dictionaryEntry.Key);
									}
									goto IL_06FF;
								}
							}
						}
						if (value is Type)
						{
							writer.Write(25);
							this.SerializeType(writer, (Type)value);
						}
						else
						{
							Type type = value.GetType();
							if (value is Array)
							{
								if (((Array)value).Rank <= 1)
								{
									Type elementType = type.GetElementType();
									if (elementType == typeof(string))
									{
										string[] array = (string[])value;
										bool flag2 = false;
										for (int j = 0; j < array.Length; j++)
										{
											if (array[j] == null)
											{
												flag2 = true;
												break;
											}
										}
										if (!flag2)
										{
											writer.Write(21);
											writer.WriteEncoded(array.Length);
											for (int k = 0; k < array.Length; k++)
											{
												writer.Write(array[k]);
											}
											goto IL_06FF;
										}
									}
									Array array2 = (Array)value;
									if (array2.Length > 3)
									{
										int num2 = array2.Length / 4 + 1;
										int num3 = 0;
										List<int> list = new List<int>(num2);
										for (int l = 0; l < array2.Length; l++)
										{
											if (array2.GetValue(l) != null)
											{
												num3++;
												if (num3 >= num2)
												{
													break;
												}
												list.Add(l);
											}
										}
										if (num3 < num2)
										{
											writer.Write(60);
											this.SerializeType(writer, elementType);
											writer.WriteEncoded(array2.Length);
											writer.WriteEncoded(num3);
											using (List<int>.Enumerator enumerator2 = list.GetEnumerator())
											{
												while (enumerator2.MoveNext())
												{
													int num4 = enumerator2.Current;
													writer.WriteEncoded(num4);
													this.SerializeValue(writer, array2.GetValue(num4));
												}
												goto IL_06FF;
											}
										}
									}
									writer.Write(20);
									this.SerializeType(writer, elementType);
									writer.WriteEncoded(array2.Length);
									for (int m = array2.Length - 1; m >= 0; m--)
									{
										stack.Push(array2.GetValue(m));
									}
								}
								else
								{
									ULS.SendTraceTag(3981586U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "Serializing an Array of Rank > 1 not supported {0}.", new object[] { value.ToString() });
								}
							}
							else
							{
								if (type.IsEnum)
								{
									Type underlyingType = Enum.GetUnderlyingType(type);
									if (underlyingType == typeof(int))
									{
										writer.Write(11);
										this.SerializeType(writer, type);
										writer.WriteEncoded((int)value);
										goto IL_06FF;
									}
								}
								if (type == typeof(Color))
								{
									Color color = (Color)value;
									if (color.IsEmpty)
									{
										writer.Write(12);
									}
									else if (!color.IsNamedColor)
									{
										writer.Write(9);
										writer.Write(color.ToArgb());
									}
									else
									{
										writer.Write(10);
										writer.WriteEncoded((int)color.ToKnownColor());
									}
								}
								else if (value is Unit)
								{
									Unit unit = (Unit)value;
									if (unit.IsEmpty)
									{
										writer.Write(28);
									}
									else
									{
										writer.Write(27);
										writer.Write(unit.Value);
										writer.Write((int)unit.Type);
									}
								}
								else
								{
									TypeConverter converter = TypeDescriptor.GetConverter(type);
									bool flag3 = SPObjectStateFormatter.CanConvertToFrom(converter, typeof(string));
									if (flag3)
									{
										writer.Write(40);
										this.SerializeType(writer, type);
										writer.Write(converter.ConvertToInvariantString(null, value));
									}
									else
									{
										IFormatter formatter = new BinaryFormatter();
										formatter.Binder = this.Binder;
										MemoryStream memoryStream = new MemoryStream(256);
										formatter.Serialize(memoryStream, value);
										byte[] buffer = memoryStream.GetBuffer();
										int num5 = (int)memoryStream.Length;
										writer.Write(50);
										writer.WriteEncoded(num5);
										if (buffer.Length != 0)
										{
											writer.Write(buffer, 0, num5);
										}
									}
								}
							}
						}
					}
					IL_06FF:;
				}
				while (stack.Count > 0);
			}
			catch (Exception ex)
			{
				throw new ArgumentException(WebPartPageResource.GetStringTemp("ErrorSerializingValue", value.ToString(), value.GetType().FullName), ex);
			}
		}

		// Token: 0x1700992E RID: 39214
		// (get) Token: 0x0601DCDB RID: 122075 RVA: 0x00A4D370 File Offset: 0x00A4B570
		// (set) Token: 0x0601DCDC RID: 122076 RVA: 0x00A4D378 File Offset: 0x00A4B578
		public SerializationBinder Binder
		{
			get
			{
				return this._serializationBinder;
			}
			set
			{
				this._serializationBinder = value;
			}
		}

		// Token: 0x1700992F RID: 39215
		// (get) Token: 0x0601DCDD RID: 122077 RVA: 0x00A4D381 File Offset: 0x00A4B581
		// (set) Token: 0x0601DCDE RID: 122078 RVA: 0x00A4D388 File Offset: 0x00A4B588
		StreamingContext IFormatter.Context
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17009930 RID: 39216
		// (get) Token: 0x0601DCDF RID: 122079 RVA: 0x00A4D38F File Offset: 0x00A4B58F
		// (set) Token: 0x0601DCE0 RID: 122080 RVA: 0x00A4D396 File Offset: 0x00A4B596
		ISurrogateSelector IFormatter.SurrogateSelector
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0601DCE1 RID: 122081 RVA: 0x00A4D39D File Offset: 0x00A4B59D
		object IFormatter.Deserialize(Stream serializationStream)
		{
			return this.Deserialize(serializationStream);
		}

		// Token: 0x0601DCE2 RID: 122082 RVA: 0x00A4D3A6 File Offset: 0x00A4B5A6
		void IFormatter.Serialize(Stream serializationStream, object stateGraph)
		{
			this.Serialize(serializationStream, stateGraph);
		}

		// Token: 0x0601DCE3 RID: 122083 RVA: 0x00A4D3B0 File Offset: 0x00A4B5B0
		private static bool CanConvertToFrom(TypeConverter converter, Type type)
		{
			return converter != null && converter.CanConvertTo(type) && converter.CanConvertFrom(type) && !(converter is ReferenceConverter);
		}

		// Token: 0x04018F49 RID: 102217
		private const byte Token_Int16 = 1;

		// Token: 0x04018F4A RID: 102218
		private const byte Token_Int32 = 2;

		// Token: 0x04018F4B RID: 102219
		private const byte Token_Byte = 3;

		// Token: 0x04018F4C RID: 102220
		private const byte Token_Char = 4;

		// Token: 0x04018F4D RID: 102221
		private const byte Token_String = 5;

		// Token: 0x04018F4E RID: 102222
		private const byte Token_DateTime = 6;

		// Token: 0x04018F4F RID: 102223
		private const byte Token_Double = 7;

		// Token: 0x04018F50 RID: 102224
		private const byte Token_Single = 8;

		// Token: 0x04018F51 RID: 102225
		private const byte Token_Color = 9;

		// Token: 0x04018F52 RID: 102226
		private const byte Token_KnownColor = 10;

		// Token: 0x04018F53 RID: 102227
		private const byte Token_IntEnum = 11;

		// Token: 0x04018F54 RID: 102228
		private const byte Token_EmptyColor = 12;

		// Token: 0x04018F55 RID: 102229
		private const byte Token_Pair = 15;

		// Token: 0x04018F56 RID: 102230
		private const byte Token_Triplet = 16;

		// Token: 0x04018F57 RID: 102231
		private const byte Token_Array = 20;

		// Token: 0x04018F58 RID: 102232
		private const byte Token_StringArray = 21;

		// Token: 0x04018F59 RID: 102233
		private const byte Token_ArrayList = 22;

		// Token: 0x04018F5A RID: 102234
		private const byte Token_Hashtable = 23;

		// Token: 0x04018F5B RID: 102235
		private const byte Token_HybridDictionary = 24;

		// Token: 0x04018F5C RID: 102236
		private const byte Token_Type = 25;

		// Token: 0x04018F5D RID: 102237
		private const byte Token_Unit = 27;

		// Token: 0x04018F5E RID: 102238
		private const byte Token_EmptyUnit = 28;

		// Token: 0x04018F5F RID: 102239
		private const byte Token_IndexedStringAdd = 30;

		// Token: 0x04018F60 RID: 102240
		private const byte Token_IndexedString = 31;

		// Token: 0x04018F61 RID: 102241
		private const byte Token_StringFormatted = 40;

		// Token: 0x04018F62 RID: 102242
		private const byte Token_TypeRefAdd = 41;

		// Token: 0x04018F63 RID: 102243
		private const byte Token_TypeRefAddSystemWeb = 42;

		// Token: 0x04018F64 RID: 102244
		private const byte Token_TypeRef = 43;

		// Token: 0x04018F65 RID: 102245
		private const byte Token_BinarySerialized = 50;

		// Token: 0x04018F66 RID: 102246
		private const byte Token_SparseArray = 60;

		// Token: 0x04018F67 RID: 102247
		private const byte Token_Null = 100;

		// Token: 0x04018F68 RID: 102248
		private const byte Token_EmptyString = 101;

		// Token: 0x04018F69 RID: 102249
		private const byte Token_ZeroInt32 = 102;

		// Token: 0x04018F6A RID: 102250
		private const byte Token_True = 103;

		// Token: 0x04018F6B RID: 102251
		private const byte Token_False = 104;

		// Token: 0x04018F6C RID: 102252
		private const byte Marker_Format = 255;

		// Token: 0x04018F6D RID: 102253
		private const byte Marker_Version_1 = 1;

		// Token: 0x04018F6E RID: 102254
		private const int StringTableSize = 255;

		// Token: 0x04018F6F RID: 102255
		internal static readonly Assembly SystemWebAssembly = typeof(HttpContext).Assembly;

		// Token: 0x04018F70 RID: 102256
		private static readonly Type[] KnownTypes = new Type[]
		{
			typeof(object),
			typeof(int),
			typeof(string),
			typeof(bool)
		};

		// Token: 0x04018F71 RID: 102257
		private static readonly Stack _streams = new Stack();

		// Token: 0x04018F72 RID: 102258
		private IDictionary _typeTable;

		// Token: 0x04018F73 RID: 102259
		private IDictionary _stringTable;

		// Token: 0x04018F74 RID: 102260
		private IList _typeList;

		// Token: 0x04018F75 RID: 102261
		private int _stringTableCount;

		// Token: 0x04018F76 RID: 102262
		private string[] _stringList;

		// Token: 0x04018F77 RID: 102263
		private bool _throwOnErrorDeserializing;

		// Token: 0x04018F78 RID: 102264
		private SerializationBinder _serializationBinder;

		// Token: 0x02003016 RID: 12310
		private sealed class SerializerBinaryReader : BinaryReader
		{
			// Token: 0x0601DCE5 RID: 122085 RVA: 0x00A4D444 File Offset: 0x00A4B644
			public SerializerBinaryReader(Stream stream)
				: base(stream)
			{
			}

			// Token: 0x0601DCE6 RID: 122086 RVA: 0x00A4D44D File Offset: 0x00A4B64D
			public int ReadEncodedInt32()
			{
				return base.Read7BitEncodedInt();
			}
		}

		// Token: 0x02003017 RID: 12311
		private sealed class SerializerBinaryWriter : BinaryWriter
		{
			// Token: 0x0601DCE7 RID: 122087 RVA: 0x00A4D455 File Offset: 0x00A4B655
			public SerializerBinaryWriter(Stream stream)
				: base(stream)
			{
			}

			// Token: 0x0601DCE8 RID: 122088 RVA: 0x00A4D45E File Offset: 0x00A4B65E
			public void WriteEncoded(int value)
			{
				base.Write7BitEncodedInt(value);
			}
		}
	}
}
