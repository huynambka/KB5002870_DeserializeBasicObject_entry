using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JsonUtilities
{
	// Token: 0x02001C03 RID: 7171
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class Serializer
	{
		// Token: 0x170056F3 RID: 22259
		// (get) Token: 0x06011D12 RID: 72978 RVA: 0x006E402F File Offset: 0x006E222F
		// (set) Token: 0x06011D13 RID: 72979 RVA: 0x006E4037 File Offset: 0x006E2237
		public Serializer BaseSerializer
		{
			get
			{
				return this._baseSerializer;
			}
			set
			{
				this._baseSerializer = value;
			}
		}

		// Token: 0x170056F4 RID: 22260
		// (get) Token: 0x06011D14 RID: 72980 RVA: 0x006E4040 File Offset: 0x006E2240
		public static Serializer Shared
		{
			get
			{
				if (Serializer._shared == null)
				{
					Serializer._shared = new Serializer();
				}
				return Serializer._shared;
			}
		}

		// Token: 0x06011D15 RID: 72981 RVA: 0x006E4058 File Offset: 0x006E2258
		public Serializer()
		{
			this._encoders = new Dictionary<Type, JsonEncoder>(0);
		}

		// Token: 0x06011D16 RID: 72982 RVA: 0x006E406C File Offset: 0x006E226C
		public Serializer(IDictionary<Type, JsonEncoder> encoders)
		{
			this._encoders = encoders;
		}

		// Token: 0x06011D17 RID: 72983 RVA: 0x006E407B File Offset: 0x006E227B
		public Serializer(IDictionary<Type, JsonEncoder> encoders, Serializer baseSerializer)
			: this(encoders)
		{
			this._baseSerializer = baseSerializer;
		}

		// Token: 0x06011D18 RID: 72984 RVA: 0x006E408C File Offset: 0x006E228C
		public JsonEncoder GetEncoderForType(Type t)
		{
			JsonEncoder jsonEncoder = null;
			if (this._encoders.ContainsKey(t))
			{
				jsonEncoder = this._encoders[t];
			}
			if (jsonEncoder != null)
			{
				return jsonEncoder;
			}
			if (this.BaseSerializer == null)
			{
				return null;
			}
			return this.BaseSerializer.GetEncoderForType(t);
		}

		// Token: 0x06011D19 RID: 72985 RVA: 0x006E40D4 File Offset: 0x006E22D4
		private string WriteKeyValuePair<T, U>(T key, U value)
		{
			string text = this.SerializeToJson(value);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return this.SerializeToJson(key, true) + ":" + text;
		}

		// Token: 0x06011D1A RID: 72986 RVA: 0x006E4110 File Offset: 0x006E2310
		private string SerializeToJson(IEnumerable enmbl)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (enmbl != null)
			{
				stringBuilder.Append("[");
				bool flag = false;
				foreach (object obj in enmbl)
				{
					if (flag)
					{
						stringBuilder.Append(",");
					}
					string text = this.SerializeToJson(obj);
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.Append(text);
					}
					flag = true;
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06011D1B RID: 72987 RVA: 0x006E41B4 File Offset: 0x006E23B4
		private string SerializeToJson(IDictionary dict)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (dict != null)
			{
				stringBuilder.Append("{");
				bool flag = false;
				foreach (object obj in dict)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Key != null && dictionaryEntry.Value != null)
					{
						string text = this.WriteKeyValuePair<object, object>(dictionaryEntry.Key, dictionaryEntry.Value);
						if (!string.IsNullOrEmpty(text))
						{
							if (flag)
							{
								stringBuilder.Append(",");
							}
							stringBuilder.Append(text);
							flag = true;
						}
					}
				}
				stringBuilder.Append("}");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06011D1C RID: 72988 RVA: 0x006E427C File Offset: 0x006E247C
		private string SerializeToJson(DataSet ds)
		{
			if (ds != null && ds.Tables != null)
			{
				Dictionary<string, DataTable> dictionary = new Dictionary<string, DataTable>();
				foreach (object obj in ds.Tables)
				{
					DataTable dataTable = (DataTable)obj;
					dictionary[dataTable.TableName] = dataTable;
				}
				return this.SerializeToJson(dictionary);
			}
			return null;
		}

		// Token: 0x06011D1D RID: 72989 RVA: 0x006E42F8 File Offset: 0x006E24F8
		private string SerializeToJson(DataTable dt)
		{
			return this.SerializeToJson(dt.Rows);
		}

		// Token: 0x06011D1E RID: 72990 RVA: 0x006E4308 File Offset: 0x006E2508
		private string SerializeToJson(DataRow dr)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (dr != null && dr.Table != null && dr.Table.Columns != null)
			{
				stringBuilder.Append("{");
				bool flag = false;
				foreach (object obj in dr.Table.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					string text = this.WriteKeyValuePair<string, object>(dataColumn.ColumnName, dr[dataColumn]);
					if (!string.IsNullOrEmpty(text))
					{
						if (flag)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(text);
						flag = true;
					}
				}
				stringBuilder.Append("}");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06011D1F RID: 72991 RVA: 0x006E43E4 File Offset: 0x006E25E4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string SerializeToJson(object o)
		{
			return this.SerializeToJson(o, false);
		}

		// Token: 0x06011D20 RID: 72992 RVA: 0x006E43F0 File Offset: 0x006E25F0
		internal string SerializeToJson(object o, bool isKey)
		{
			if (o == null || o == DBNull.Value)
			{
				return null;
			}
			JsonEncoder encoderForType = this.GetEncoderForType(o.GetType());
			if (encoderForType != null)
			{
				return encoderForType(this, o);
			}
			JsonGenerator jsonGenerator = o as JsonGenerator;
			if (jsonGenerator != null)
			{
				string text = jsonGenerator(this);
				if (!isKey)
				{
					return text;
				}
				return JsonUtility.QuoteAndJsonEncode(text);
			}
			else
			{
				IJsonSerializable jsonSerializable = o as IJsonSerializable;
				if (jsonSerializable != null)
				{
					string text2 = jsonSerializable.ToJson(this);
					if (!isKey)
					{
						return text2;
					}
					return JsonUtility.QuoteAndJsonEncode(text2);
				}
				else
				{
					bool? flag = o as bool?;
					if (flag != null)
					{
						string text3 = flag.Value.ToString(CultureInfo.InvariantCulture).ToLowerInvariant();
						if (!isKey)
						{
							return text3;
						}
						return JsonUtility.QuoteAndJsonEncode(text3);
					}
					else
					{
						decimal? num = o as decimal?;
						if (num != null)
						{
							string text4 = num.Value.ToString(CultureInfo.InvariantCulture);
							if (!isKey)
							{
								return text4;
							}
							return JsonUtility.QuoteAndJsonEncode(text4);
						}
						else
						{
							DateTime? dateTime = o as DateTime?;
							if (dateTime != null)
							{
								string text5 = JsonUtility.SerializeDateTime(dateTime.Value);
								if (!isKey)
								{
									return text5;
								}
								return JsonUtility.QuoteAndJsonEncode(text5);
							}
							else if (o is float || o is double)
							{
								string text6 = ((double)o).ToString(CultureInfo.InvariantCulture);
								if (!isKey)
								{
									return text6;
								}
								return JsonUtility.QuoteAndJsonEncode(text6);
							}
							else
							{
								if (o is char || o is string || o is Guid)
								{
									return JsonUtility.QuoteAndJsonEncode(o.ToString());
								}
								if (o is Enum || o is sbyte || o is short || o is int || o is long)
								{
									string text7 = ((long)Convert.ChangeType(o, typeof(long), CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture);
									if (!isKey)
									{
										return text7;
									}
									return JsonUtility.QuoteAndJsonEncode(text7.ToString());
								}
								else if (o is byte || o is ushort || o is uint || o is ulong)
								{
									string text8 = ((ulong)Convert.ChangeType(o, typeof(ulong), CultureInfo.InvariantCulture)).ToString(CultureInfo.InvariantCulture);
									if (!isKey)
									{
										return text8;
									}
									return JsonUtility.QuoteAndJsonEncode(text8.ToString());
								}
								else
								{
									DataSet dataSet = o as DataSet;
									if (dataSet != null)
									{
										return this.SerializeToJson(dataSet);
									}
									DataTable dataTable = o as DataTable;
									if (dataTable != null)
									{
										return this.SerializeToJson(dataTable);
									}
									DataRow dataRow = o as DataRow;
									if (dataRow != null)
									{
										return this.SerializeToJson(dataRow);
									}
									IDictionary dictionary = o as IDictionary;
									if (dictionary != null)
									{
										return this.SerializeToJson(dictionary);
									}
									IEnumerable enumerable = o as IEnumerable;
									if (enumerable != null)
									{
										return this.SerializeToJson(enumerable);
									}
									return JsonUtility.SerializeToJsonFromProperties(this, o);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400BA81 RID: 47745
		private IDictionary<Type, JsonEncoder> _encoders;

		// Token: 0x0400BA82 RID: 47746
		private Serializer _baseSerializer;

		// Token: 0x0400BA83 RID: 47747
		private static Serializer _shared;
	}
}
