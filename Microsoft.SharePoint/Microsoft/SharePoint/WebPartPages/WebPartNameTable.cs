using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FBB RID: 12219
	internal class WebPartNameTable : XmlNameTable
	{
		// Token: 0x0601D94D RID: 121165 RVA: 0x00A30FC2 File Offset: 0x00A2F1C2
		public static WebPartNameTable GlobalNameTable()
		{
			return WebPartNameTable._nameTable;
		}

		// Token: 0x0601D94E RID: 121166 RVA: 0x00A30FC9 File Offset: 0x00A2F1C9
		private static void AddPredefinedString(ushort us, string s)
		{
			if (s != null)
			{
				WebPartNameTable.predefinedStrings[(int)us] = s;
				WebPartNameTable._table[s] = new WebPartNameTable.StringEntry(s, us);
			}
		}

		// Token: 0x0601D94F RID: 121167 RVA: 0x00A30FE8 File Offset: 0x00A2F1E8
		static WebPartNameTable()
		{
			FieldInfo[] fields = typeof(XmlSchema).GetFields();
			ULS.ShipAssertTag(963078201U, ULSCat.msoulscat_WSS_WebParts, fields.Length < 65535);
			WebPartNameTable.predefinedStrings = new string[fields.Length];
			WebPartNameTable._nameTable = new WebPartNameTable();
			WebPartNameTable._table = new Hashtable();
			ushort num = 0;
			while ((int)num < fields.Length)
			{
				FieldInfo fieldInfo = fields[(int)num];
				string text = (string)fieldInfo.GetValue(null);
				if (string.Empty == text)
				{
					text = string.Empty;
				}
				WebPartNameTable.AddPredefinedString(num, text);
				num += 1;
			}
		}

		// Token: 0x0601D950 RID: 121168 RVA: 0x00A31079 File Offset: 0x00A2F279
		public string LookupPredefinedString(ushort us)
		{
			return WebPartNameTable.predefinedStrings[(int)us];
		}

		// Token: 0x0601D951 RID: 121169 RVA: 0x00A31084 File Offset: 0x00A2F284
		public static ushort LookupPredefinedStringConstant(string s)
		{
			ushort num = ushort.MaxValue;
			WebPartNameTable.StringEntry stringEntry = (WebPartNameTable.StringEntry)WebPartNameTable._table[s];
			if (stringEntry != null)
			{
				num = stringEntry._predefinedConstant;
			}
			return num;
		}

		// Token: 0x0601D952 RID: 121170 RVA: 0x00A310B4 File Offset: 0x00A2F2B4
		public override string Add(string array)
		{
			string text = this.Get(array);
			if (text == null)
			{
				lock (WebPartNameTable._table)
				{
					text = this.Get(array);
					if (text == null)
					{
						WebPartNameTable._table[array] = new WebPartNameTable.StringEntry(array);
						text = array;
					}
				}
			}
			return text;
		}

		// Token: 0x0601D953 RID: 121171 RVA: 0x00A31118 File Offset: 0x00A2F318
		public override string Add(char[] array, int offset, int length)
		{
			return this.Add(new string(array, offset, length));
		}

		// Token: 0x0601D954 RID: 121172 RVA: 0x00A31128 File Offset: 0x00A2F328
		public override string Get(string array)
		{
			WebPartNameTable.StringEntry stringEntry = (WebPartNameTable.StringEntry)WebPartNameTable._table[array];
			if (stringEntry != null)
			{
				return stringEntry._s;
			}
			return null;
		}

		// Token: 0x0601D955 RID: 121173 RVA: 0x00A31151 File Offset: 0x00A2F351
		public override string Get(char[] array, int offset, int length)
		{
			return this.Get(new string(array, offset, length));
		}

		// Token: 0x0601D956 RID: 121174 RVA: 0x00A31161 File Offset: 0x00A2F361
		[Conditional("DEBUG")]
		private static void DebugCheckXmlNodeTypes()
		{
		}

		// Token: 0x0601D957 RID: 121175 RVA: 0x00A31163 File Offset: 0x00A2F363
		[Conditional("DEBUG")]
		private static void DebugCheckPredefinedStrings()
		{
		}

		// Token: 0x04018BEA RID: 101354
		private static string[] predefinedStrings;

		// Token: 0x04018BEB RID: 101355
		private static Hashtable _table;

		// Token: 0x04018BEC RID: 101356
		private static WebPartNameTable _nameTable;

		// Token: 0x02002FBC RID: 12220
		public class StringEntry
		{
			// Token: 0x0601D959 RID: 121177 RVA: 0x00A3116D File Offset: 0x00A2F36D
			public StringEntry(string s)
			{
				this._s = s;
				this._predefinedConstant = ushort.MaxValue;
			}

			// Token: 0x0601D95A RID: 121178 RVA: 0x00A31187 File Offset: 0x00A2F387
			public StringEntry(string s, ushort predefinedConstant)
				: this(s)
			{
				this._predefinedConstant = predefinedConstant;
			}

			// Token: 0x04018BED RID: 101357
			public readonly ushort _predefinedConstant;

			// Token: 0x04018BEE RID: 101358
			public readonly string _s;
		}
	}
}
