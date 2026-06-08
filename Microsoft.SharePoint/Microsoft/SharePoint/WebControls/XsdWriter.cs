using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023EC RID: 9196
	internal class XsdWriter
	{
		// Token: 0x06016987 RID: 92551 RVA: 0x008A2D7E File Offset: 0x008A0F7E
		public XsdWriter()
		{
			this._requiresRootTag = true;
		}

		// Token: 0x06016988 RID: 92552 RVA: 0x008A2D8D File Offset: 0x008A0F8D
		internal void SetTargetList(SPList spList)
		{
			this._spList = spList;
			this._listIsSet = true;
		}

		// Token: 0x17006C55 RID: 27733
		// (get) Token: 0x0601698A RID: 92554 RVA: 0x008A2DA6 File Offset: 0x008A0FA6
		// (set) Token: 0x06016989 RID: 92553 RVA: 0x008A2D9D File Offset: 0x008A0F9D
		internal SPWeb CurrentWeb
		{
			get
			{
				return this._spWeb;
			}
			set
			{
				this._spWeb = value;
			}
		}

		// Token: 0x0601698B RID: 92555 RVA: 0x008A2DB0 File Offset: 0x008A0FB0
		internal string WriteXsd(SPFieldCollection targetFields)
		{
			List<XsdWriter.ColumnInfo> list = new List<XsdWriter.ColumnInfo>();
			SPField[] array = new SPField[targetFields.Count];
			for (int i = 0; i < targetFields.Count; i++)
			{
				array[i] = targetFields[i];
			}
			this.BuildColumnInfo(array, array.Length, list);
			this.WriteDataXsd(list, "Rows", "Row");
			string text = null;
			try
			{
				this._msData.Position = 0L;
				StreamReader streamReader = new StreamReader(this._msData, new UTF8Encoding(), true, 4096);
				text = streamReader.ReadToEnd();
			}
			catch (Exception)
			{
				throw;
			}
			return text;
		}

		// Token: 0x0601698C RID: 92556 RVA: 0x008A2E4C File Offset: 0x008A104C
		private void BuildColumnInfo(SPField[] rgspfFields, int cFields, List<XsdWriter.ColumnInfo> alColumns)
		{
			try
			{
				for (int i = 0; i < cFields; i++)
				{
					SPField spfield = rgspfFields[i];
					string internalName = spfield.InternalName;
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					bool flag4 = false;
					bool flag5 = true;
					string[] array = null;
					SPFieldType spfieldType = spfield.Type;
					if (spfieldType == SPFieldType.Calculated)
					{
						spfieldType = ((SPFieldCalculated)spfield).OutputType;
					}
					else if (spfieldType == SPFieldType.Note)
					{
						flag3 = ((SPFieldMultiLineText)spfield).RichText;
						flag4 = true;
						flag2 = false;
					}
					else
					{
						flag = spfieldType == SPFieldType.Choice && !((SPFieldMultiChoice)spfield).FillInChoice;
						flag2 = spfieldType == SPFieldType.Lookup || spfieldType == SPFieldType.User;
						if (flag)
						{
							this.GetChoiceFields(out array, (SPFieldMultiChoice)spfield);
						}
						else if (flag2)
						{
							if (spfieldType == SPFieldType.Lookup)
							{
								flag2 = this.GetLookupFields(out array, (SPFieldLookup)spfield);
							}
							else
							{
								this.GetUsers(out array, (SPFieldLookup)spfield);
							}
						}
					}
					if (spfieldType == SPFieldType.DateTime)
					{
						try
						{
							flag5 = ((SPFieldDateTime)spfield).DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
						}
						catch (ArgumentException)
						{
						}
					}
					if (spfieldType == SPFieldType.Lookup && (spfield.InternalName == "Last_x0020_Modified" || spfield.InternalName == "Created_x0020_Date"))
					{
						spfieldType = SPFieldType.DateTime;
					}
					string text = this.STSTypeToXSDType(spfieldType);
					bool flag6 = spfieldType != SPFieldType.Computed && spfield.Sortable;
					int num = 0;
					if (spfieldType == SPFieldType.Currency)
					{
						if (spfield.Type == SPFieldType.Calculated)
						{
							num = ((SPFieldCalculated)spfield).CurrencyLocaleId;
						}
						else
						{
							num = ((SPFieldCurrency)spfield).CurrencyLocaleId;
						}
					}
					int num2;
					if (internalName == "File_x0020_Size" && this._spList != null && this._spList.BaseType == SPBaseType.DocumentLibrary)
					{
						num2 = 3;
					}
					else if (spfield.TypeAsString == "File")
					{
						num2 = this.GetFilterSupportLevel(SPFieldType.Text);
					}
					else
					{
						num2 = this.GetFilterSupportLevel(spfieldType);
					}
					string text2 = spfield.Title;
					if (!string.IsNullOrEmpty(spfield.AuthoringInfo))
					{
						text2 += " ";
						text2 += spfield.AuthoringInfo;
					}
					SPChoiceFormatType spchoiceFormatType = SPChoiceFormatType.Dropdown;
					if (spfield.Type == SPFieldType.Choice)
					{
						SPFieldChoice spfieldChoice = spfield as SPFieldChoice;
						if (spfieldChoice != null)
						{
							spchoiceFormatType = spfieldChoice.EditFormat;
						}
					}
					if (flag || flag2)
					{
						alColumns.Add(new XsdWriter.ColumnInfo(internalName, text, !spfield.Required, spfield.ReadOnlyField, flag6, num2, num, text2, XsdWriter.ColumnInfo.SchemaDataTypes.Enumeration, array, spchoiceFormatType));
					}
					else
					{
						alColumns.Add(new XsdWriter.ColumnInfo(internalName, text, !spfield.Required, spfield.ReadOnlyField, flag6, spfieldType == SPFieldType.URL, flag3, num2, num, text2, flag4, flag5));
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0601698D RID: 92557 RVA: 0x008A30F8 File Offset: 0x008A12F8
		internal int GetFilterSupportLevel(SPFieldType fieldType)
		{
			return 0;
		}

		// Token: 0x0601698E RID: 92558 RVA: 0x008A30FC File Offset: 0x008A12FC
		internal void GetChoiceFields(out string[] szChoices, SPFieldMultiChoice spfField)
		{
			int count = spfField.Choices.Count;
			szChoices = new string[count];
			for (int i = 0; i < count; i++)
			{
				szChoices[i] = spfField.Choices[i];
			}
		}

		// Token: 0x0601698F RID: 92559 RVA: 0x008A313C File Offset: 0x008A133C
		internal bool GetLookupFields(out string[] szChoices, SPFieldLookup spFieldLookup)
		{
			string lookupList = spFieldLookup.LookupList;
			string lookupField = spFieldLookup.LookupField;
			Guid guid;
			try
			{
				guid = new Guid(lookupList);
			}
			catch
			{
				szChoices = new string[0];
				return false;
			}
			SPWeb spweb = this.CurrentWeb;
			if (spFieldLookup.LookupWebId != spweb.ID)
			{
				try
				{
					spweb = this.CurrentWeb.Site.OpenWeb(spFieldLookup.LookupWebId);
				}
				catch (Exception)
				{
					spweb = this.CurrentWeb;
				}
			}
			SPList splist = spweb.Lists[guid];
			SPQuery spquery = new SPQuery();
			spquery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\"/>", new object[] { lookupField });
			spquery.RowLimit = 200U;
			spquery.ViewAttributes = "Scope=\"Recursive\"";
			new StringBuilder();
			spquery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
			SPListItemCollection items = splist.GetItems(spquery);
			int count = items.Count;
			szChoices = new string[count];
			for (int i = 0; i < count; i++)
			{
				SPListItem splistItem = items[i];
				object obj = splistItem[lookupField];
				szChoices[i] = ((obj != null) ? obj.ToString() : "");
			}
			return true;
		}

		// Token: 0x06016990 RID: 92560 RVA: 0x008A328C File Offset: 0x008A148C
		internal void GetUsers(out string[] szChoices, SPFieldLookup spFieldLookup)
		{
			string lookupField = spFieldLookup.LookupField;
			SPUserCollection allUsers = this.CurrentWeb.AllUsers;
			int count = allUsers.Count;
			szChoices = new string[count];
			for (int i = 0; i < count; i++)
			{
				SPUser spuser = allUsers[i];
				if (lookupField == "EMail")
				{
					szChoices[i] = spuser.Email;
				}
				else if (lookupField == "Login")
				{
					szChoices[i] = spuser.LoginName;
				}
				else if (lookupField == "ID")
				{
					szChoices[i] = spuser.ID.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					szChoices[i] = spuser.Name;
				}
			}
		}

		// Token: 0x06016991 RID: 92561 RVA: 0x008A333C File Offset: 0x008A153C
		private string STSTypeToXSDType(SPFieldType spft)
		{
			switch (spft)
			{
			case SPFieldType.Integer:
			case SPFieldType.Counter:
			case SPFieldType.MaxItems:
				return "int";
			case SPFieldType.Text:
				return "string";
			case SPFieldType.Note:
			case SPFieldType.Choice:
			case SPFieldType.Lookup:
			case SPFieldType.Computed:
			case SPFieldType.Threading:
			case SPFieldType.Guid:
			case SPFieldType.MultiChoice:
			case SPFieldType.GridChoice:
			case SPFieldType.Calculated:
				return "string";
			case SPFieldType.DateTime:
				return "dateTime";
			case SPFieldType.Boolean:
			case SPFieldType.Attachments:
			case SPFieldType.Recurrence:
			case SPFieldType.AllDayEvent:
				return "boolean";
			case SPFieldType.Number:
				return "float";
			case SPFieldType.Currency:
				return "decimal";
			case SPFieldType.URL:
				return "anyURI";
			}
			return "string";
		}

		// Token: 0x06016992 RID: 92562 RVA: 0x008A3422 File Offset: 0x008A1622
		internal void CreateNewXmlTextWriter(out XmlTextWriter xtw, out MemoryStream ms)
		{
			ms = new MemoryStream(4096);
			xtw = new XmlTextWriter(ms, new UTF8Encoding());
			xtw.Formatting = Formatting.Indented;
		}

		// Token: 0x17006C56 RID: 27734
		// (get) Token: 0x06016993 RID: 92563 RVA: 0x008A3446 File Offset: 0x008A1646
		// (set) Token: 0x06016994 RID: 92564 RVA: 0x008A344E File Offset: 0x008A164E
		internal bool RequiresRootTag
		{
			get
			{
				return this._requiresRootTag;
			}
			set
			{
				this._requiresRootTag = value;
			}
		}

		// Token: 0x06016995 RID: 92565 RVA: 0x008A3457 File Offset: 0x008A1657
		internal void WriteResponseOpenTag(XmlTextWriter xtw)
		{
			if (this.RequiresRootTag)
			{
				xtw.WriteStartElement(null, "dsQueryResponse", null);
				xtw.WriteAttributeString(null, "status", null, "success");
			}
		}

		// Token: 0x06016996 RID: 92566 RVA: 0x008A3480 File Offset: 0x008A1680
		internal void WriteSchemaStart(out XmlTextWriter xtw, string szTargetNS)
		{
			this.CreateNewXmlTextWriter(out this._xtwData, out this._msData);
			xtw = this._xtwData;
			this.WriteResponseOpenTag(xtw);
			xtw.WriteStartElement("x", "schema", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteAttributeString("xmlns", "d", null, "http://schemas.microsoft.com/sharepoint/dsp");
			if (szTargetNS != null && szTargetNS.Length > 0)
			{
				xtw.WriteAttributeString(null, "targetNamespace", null, szTargetNS);
				xtw.WriteAttributeString(null, "elementFormDefault", null, "qualified");
				xtw.WriteAttributeString(null, "attributeFormDefault", null, "unqualified");
			}
		}

		// Token: 0x06016997 RID: 92567 RVA: 0x008A3520 File Offset: 0x008A1720
		internal void WriteDataXsd(List<XsdWriter.ColumnInfo> alColumns, string szTable, string szRow)
		{
			if (alColumns == null)
			{
				return;
			}
			string text = "http://schemas.microsoft.com/sharepoint/dsp";
			try
			{
				XmlTextWriter xmlTextWriter;
				this.WriteSchemaStart(out xmlTextWriter, text);
				xmlTextWriter.WriteStartElement("x", "element", null);
				xmlTextWriter.WriteAttributeString(null, "name", null, szTable);
				xmlTextWriter.WriteStartElement("x", "complexType", null);
				xmlTextWriter.WriteStartElement("x", "sequence", null);
				xmlTextWriter.WriteAttributeString(null, "maxOccurs", null, "unbounded");
				xmlTextWriter.WriteStartElement("x", "element", null);
				xmlTextWriter.WriteAttributeString(null, "name", null, szRow);
				xmlTextWriter.WriteAttributeString(null, "minOccurs", null, "0");
				xmlTextWriter.WriteStartElement("x", "complexType", null);
				for (int i = 0; i < alColumns.Count; i++)
				{
					XsdWriter.ColumnInfo columnInfo = alColumns[i];
					xmlTextWriter.WriteStartElement("x", "attribute", null);
					xmlTextWriter.WriteAttributeString(null, "name", null, columnInfo.szName);
					if (!columnInfo.fAllowNull)
					{
						xmlTextWriter.WriteAttributeString(null, "use", null, "required");
					}
					if (!columnInfo.fSortable)
					{
						xmlTextWriter.WriteAttributeString("d", "sortable", "http://schemas.microsoft.com/sharepoint/dsp", "false");
					}
					if (columnInfo.fReadOnly)
					{
						xmlTextWriter.WriteAttributeString("d", "readOnly", "http://schemas.microsoft.com/sharepoint/dsp", "true");
					}
					if (columnInfo.fUrlDescription)
					{
						xmlTextWriter.WriteAttributeString("d", "urlDescription", "http://schemas.microsoft.com/sharepoint/dsp", "true");
					}
					if (columnInfo.fRichText)
					{
						xmlTextWriter.WriteAttributeString("d", "html", "http://schemas.microsoft.com/sharepoint/dsp", "true");
					}
					if (columnInfo.iCurrency != 0)
					{
						xmlTextWriter.WriteAttributeString("d", "currency", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo.iCurrency.ToString(NumberFormatInfo.InvariantInfo));
					}
					if (columnInfo.szDisplayName != null)
					{
						xmlTextWriter.WriteAttributeString("d", "displayName", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo.szDisplayName);
					}
					if (columnInfo.xsdtCategory == XsdWriter.ColumnInfo.SchemaDataTypes.Enumeration)
					{
						xmlTextWriter.WriteAttributeString("d", "outputFormat", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo._eDisplayType.ToString());
						xmlTextWriter.WriteStartElement("x", "simpleType", null);
						xmlTextWriter.WriteStartElement("x", "restriction", null);
						xmlTextWriter.WriteStartAttribute(null, "base", null);
						xmlTextWriter.WriteQualifiedName(columnInfo.szBaseType, "http://www.w3.org/2001/XMLSchema");
						xmlTextWriter.WriteEndAttribute();
						bool flag = false;
						if (columnInfo.fLookup)
						{
							flag = true;
						}
						for (int j = 0; j < columnInfo.rgszEnumValues.Length; j++)
						{
							xmlTextWriter.WriteStartElement("x", "enumeration", null);
							xmlTextWriter.WriteAttributeString(null, "value", null, columnInfo.rgszEnumValues[j]);
							if (flag)
							{
								xmlTextWriter.WriteAttributeString("d", "lookupId", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo.rgszLookupIds[j]);
							}
							xmlTextWriter.WriteEndElement();
						}
						xmlTextWriter.WriteEndElement();
						xmlTextWriter.WriteEndElement();
					}
					else
					{
						xmlTextWriter.WriteStartAttribute(null, "type", null);
						if (columnInfo.fUrlDescription)
						{
							xmlTextWriter.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
						}
						else
						{
							xmlTextWriter.WriteQualifiedName(columnInfo.szBaseType, "http://www.w3.org/2001/XMLSchema");
						}
						xmlTextWriter.WriteEndAttribute();
						if (columnInfo.szBaseType == "dateTime")
						{
							xmlTextWriter.WriteAttributeString("d", "outputFormat", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo._fDateOnly ? "DateOnly" : "DateTime");
						}
						else if (columnInfo.szBaseType == "string" && columnInfo._fMultiLine)
						{
							xmlTextWriter.WriteAttributeString("d", "outputFormat", "http://schemas.microsoft.com/sharepoint/dsp", "multiLineText");
						}
					}
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				if (this.RequiresRootTag)
				{
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.Flush();
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x0400E6E1 RID: 59105
		private SPList _spList;

		// Token: 0x0400E6E2 RID: 59106
		private bool _listIsSet;

		// Token: 0x0400E6E3 RID: 59107
		private MemoryStream _msData;

		// Token: 0x0400E6E4 RID: 59108
		private XmlTextWriter _xtwData;

		// Token: 0x0400E6E5 RID: 59109
		private bool _requiresRootTag;

		// Token: 0x0400E6E6 RID: 59110
		private SPWeb _spWeb;

		// Token: 0x020023ED RID: 9197
		internal class XsdTypes
		{
			// Token: 0x0400E6E7 RID: 59111
			internal const string BINARY = "base64Binary";

			// Token: 0x0400E6E8 RID: 59112
			internal const string BOOLEAN = "boolean";

			// Token: 0x0400E6E9 RID: 59113
			internal const string BYTE = "byte";

			// Token: 0x0400E6EA RID: 59114
			internal const string DATETIME = "dateTime";

			// Token: 0x0400E6EB RID: 59115
			internal const string DECIMAL = "decimal";

			// Token: 0x0400E6EC RID: 59116
			internal const string DOUBLE = "double";

			// Token: 0x0400E6ED RID: 59117
			internal const string DURATION = "duration";

			// Token: 0x0400E6EE RID: 59118
			internal const string FLOAT = "float";

			// Token: 0x0400E6EF RID: 59119
			internal const string INT = "int";

			// Token: 0x0400E6F0 RID: 59120
			internal const string INTEGER = "integer";

			// Token: 0x0400E6F1 RID: 59121
			internal const string LONG = "long";

			// Token: 0x0400E6F2 RID: 59122
			internal const string SHORT = "short";

			// Token: 0x0400E6F3 RID: 59123
			internal const string STRING = "string";

			// Token: 0x0400E6F4 RID: 59124
			internal const string UNSIGNEDBYTE = "unsignedByte";

			// Token: 0x0400E6F5 RID: 59125
			internal const string UNSIGNEDINT = "unsignedInt";

			// Token: 0x0400E6F6 RID: 59126
			internal const string UNSIGNEDLONG = "unsignedLong";

			// Token: 0x0400E6F7 RID: 59127
			internal const string UNSIGNEDSHORT = "unsignedShort";

			// Token: 0x0400E6F8 RID: 59128
			internal const string URI = "anyURI";
		}

		// Token: 0x020023EE RID: 9198
		internal class ColumnInfo
		{
			// Token: 0x06016999 RID: 92569 RVA: 0x008A391C File Offset: 0x008A1B1C
			internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName, bool fMultiLine, bool fDateOnly)
			{
				this.Init(szName, szDT, fAllowNull, fReadOnly, fSortable, fUrlDescription, fRichText, iFilterSupport, iCurrency, szDisplayName, XsdWriter.ColumnInfo.SchemaDataTypes.Primitive, null, null, false, SPChoiceFormatType.RadioButtons, fMultiLine, fDateOnly);
			}

			// Token: 0x0601699A RID: 92570 RVA: 0x008A396C File Offset: 0x008A1B6C
			internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, int iFilterSupport, int iCurrency, string szDisplayName, XsdWriter.ColumnInfo.SchemaDataTypes xsdtCategory, string[] rgszEnumValues, SPChoiceFormatType eDisplayType)
			{
				this.Init(szName, szDT, fAllowNull, fReadOnly, fSortable, false, false, iFilterSupport, iCurrency, szDisplayName, xsdtCategory, rgszEnumValues, null, false, eDisplayType, false, false);
			}

			// Token: 0x0601699B RID: 92571 RVA: 0x008A39BC File Offset: 0x008A1BBC
			private void Init(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName, XsdWriter.ColumnInfo.SchemaDataTypes xsdtCategory, string[] rgszEnumValues, string[] rgszLookupIds, bool fLookup, SPChoiceFormatType eDisplayType, bool fMultiLine, bool fDateOnly)
			{
				this.szName = szName;
				this.szBaseType = szDT;
				this.fAllowNull = fAllowNull;
				this.fReadOnly = fReadOnly;
				this.fSortable = fSortable;
				this.fUrlDescription = fUrlDescription;
				this.fRichText = fRichText;
				this.iFilterSupport = iFilterSupport;
				this.iCurrency = iCurrency;
				this.szDisplayName = szDisplayName;
				this.xsdtCategory = xsdtCategory;
				this.rgszEnumValues = rgszEnumValues;
				this.rgszLookupIds = rgszLookupIds;
				this.fLookup = fLookup;
				this._eDisplayType = eDisplayType;
				this._fMultiLine = fMultiLine;
				this._fDateOnly = fDateOnly;
			}

			// Token: 0x0400E6F9 RID: 59129
			internal string szName;

			// Token: 0x0400E6FA RID: 59130
			internal string szBaseType;

			// Token: 0x0400E6FB RID: 59131
			internal XsdWriter.ColumnInfo.SchemaDataTypes xsdtCategory;

			// Token: 0x0400E6FC RID: 59132
			internal bool fAllowNull = true;

			// Token: 0x0400E6FD RID: 59133
			internal bool fReadOnly = true;

			// Token: 0x0400E6FE RID: 59134
			internal bool fSortable = true;

			// Token: 0x0400E6FF RID: 59135
			internal bool fUrlDescription;

			// Token: 0x0400E700 RID: 59136
			internal int iFilterSupport;

			// Token: 0x0400E701 RID: 59137
			internal int iCurrency;

			// Token: 0x0400E702 RID: 59138
			internal string[] rgszEnumValues;

			// Token: 0x0400E703 RID: 59139
			internal string[] rgszLookupIds;

			// Token: 0x0400E704 RID: 59140
			internal bool fLookup;

			// Token: 0x0400E705 RID: 59141
			internal bool fRichText;

			// Token: 0x0400E706 RID: 59142
			internal string szDisplayName;

			// Token: 0x0400E707 RID: 59143
			internal SPChoiceFormatType _eDisplayType = SPChoiceFormatType.RadioButtons;

			// Token: 0x0400E708 RID: 59144
			internal bool _fMultiLine;

			// Token: 0x0400E709 RID: 59145
			internal bool _fDateOnly;

			// Token: 0x020023EF RID: 9199
			internal enum SchemaDataTypes
			{
				// Token: 0x0400E70B RID: 59147
				Primitive,
				// Token: 0x0400E70C RID: 59148
				Enumeration
			}
		}

		// Token: 0x020023F0 RID: 9200
		internal class ValidNamespace
		{
			// Token: 0x0601699C RID: 92572 RVA: 0x008A3A4E File Offset: 0x008A1C4E
			private ValidNamespace()
			{
			}

			// Token: 0x0400E70D RID: 59149
			internal const string HS = "http://schemas.microsoft.com/hs/2001/10/core";

			// Token: 0x0400E70E RID: 59150
			internal const string DSP = "http://schemas.microsoft.com/sharepoint/dsp";

			// Token: 0x0400E70F RID: 59151
			internal const string SOAP = "http://schemas.xmlsoap.org/soap/envelope/";

			// Token: 0x0400E710 RID: 59152
			internal const string SS = "http://schemas.xmlsoap.org/soap/security/2000-12";

			// Token: 0x0400E711 RID: 59153
			internal const string XDB = "urn:schemas-microsoft-com:xdb";

			// Token: 0x0400E712 RID: 59154
			internal const string XSD = "http://www.w3.org/2001/XMLSchema";
		}

		// Token: 0x020023F1 RID: 9201
		internal class KeyWords
		{
			// Token: 0x0601699D RID: 92573 RVA: 0x008A3A56 File Offset: 0x008A1C56
			private KeyWords()
			{
			}

			// Token: 0x0400E713 RID: 59155
			internal const string Envelope = "Envelope";

			// Token: 0x0400E714 RID: 59156
			internal const string Header = "Header";

			// Token: 0x0400E715 RID: 59157
			internal const string versions = "versions";

			// Token: 0x0400E716 RID: 59158
			internal const string version = "version";

			// Token: 0x0400E717 RID: 59159
			internal const string locale = "locale";

			// Token: 0x0400E718 RID: 59160
			internal const string lcid = "lcid";

			// Token: 0x0400E719 RID: 59161
			internal const string dataRoot = "dataRoot";

			// Token: 0x0400E71A RID: 59162
			internal const string root = "root";

			// Token: 0x0400E71B RID: 59163
			internal const string request = "request";

			// Token: 0x0400E71C RID: 59164
			internal const string method = "method";

			// Token: 0x0400E71D RID: 59165
			internal const string system = "system";

			// Token: 0x0400E71E RID: 59166
			internal const string content = "content";

			// Token: 0x0400E71F RID: 59167
			internal const string method_query = "query";

			// Token: 0x0400E720 RID: 59168
			internal const string insert = "insert";

			// Token: 0x0400E721 RID: 59169
			internal const string delete = "delete";

			// Token: 0x0400E722 RID: 59170
			internal const string replace = "replace";

			// Token: 0x0400E723 RID: 59171
			internal const string update = "update";

			// Token: 0x0400E724 RID: 59172
			internal const string document = "document";

			// Token: 0x0400E725 RID: 59173
			internal const string authentication = "authentication";

			// Token: 0x0400E726 RID: 59174
			internal const string useExplicit = "useExplicit";

			// Token: 0x0400E727 RID: 59175
			internal const string password = "password";

			// Token: 0x0400E728 RID: 59176
			internal const string userId = "userId";

			// Token: 0x0400E729 RID: 59177
			internal const string connection = "connection";

			// Token: 0x0400E72A RID: 59178
			internal const string connectionString = "connectionString";

			// Token: 0x0400E72B RID: 59179
			internal const string displayName = "displayName";

			// Token: 0x0400E72C RID: 59180
			internal const string columnMapping = "columnMapping";

			// Token: 0x0400E72D RID: 59181
			internal const string element = "element";

			// Token: 0x0400E72E RID: 59182
			internal const string attribute = "attribute";

			// Token: 0x0400E72F RID: 59183
			internal const string resultContent = "resultContent";

			// Token: 0x0400E730 RID: 59184
			internal const string schemaOnly = "schemaOnly";

			// Token: 0x0400E731 RID: 59185
			internal const string dataOnly = "dataOnly";

			// Token: 0x0400E732 RID: 59186
			internal const string both = "both";

			// Token: 0x0400E733 RID: 59187
			internal const string resultNamespace = "resultNamespace";

			// Token: 0x0400E734 RID: 59188
			internal const string resultPrefix = "resultPrefix";

			// Token: 0x0400E735 RID: 59189
			internal const string resultRoot = "resultRoot";

			// Token: 0x0400E736 RID: 59190
			internal const string resultRow = "resultRow";

			// Token: 0x0400E737 RID: 59191
			internal const string contentType = "contentType";

			// Token: 0x0400E738 RID: 59192
			internal const string rowReturning = "rowReturning";

			// Token: 0x0400E739 RID: 59193
			internal const string nonRowReturning = "nonRowReturning";

			// Token: 0x0400E73A RID: 59194
			internal const string id = "id";

			// Token: 0x0400E73B RID: 59195
			internal const string serverParameters = "serverParameters";

			// Token: 0x0400E73C RID: 59196
			internal const string supportFiltering = "supportFiltering";

			// Token: 0x0400E73D RID: 59197
			internal const string supportOrdering = "supportOrdering";

			// Token: 0x0400E73E RID: 59198
			internal const string comparisonLocale = "comparisonLocale";

			// Token: 0x0400E73F RID: 59199
			internal const string unSafe = "unsafe";

			// Token: 0x0400E740 RID: 59200
			internal const string updateable = "updateable";

			// Token: 0x0400E741 RID: 59201
			internal const string supportPaging = "supportPaging";

			// Token: 0x0400E742 RID: 59202
			internal const string forwardOnly = "forwardOnly";

			// Token: 0x0400E743 RID: 59203
			internal const string twoWay = "twoWay";

			// Token: 0x0400E744 RID: 59204
			internal const string none = "none";

			// Token: 0x0400E745 RID: 59205
			internal const string querySupport = "querySupport";

			// Token: 0x0400E746 RID: 59206
			internal const string Object = "Object";

			// Token: 0x0400E747 RID: 59207
			internal const string ObjectProperties = "ObjectProperties";

			// Token: 0x0400E748 RID: 59208
			internal const string ObjectPropertiesType = "ObjectPropertiesType";

			// Token: 0x0400E749 RID: 59209
			internal const string multiLineText = "multiLineText";

			// Token: 0x0400E74A RID: 59210
			internal const string DateOnly = "DateOnly";

			// Token: 0x0400E74B RID: 59211
			internal const string DateTime = "DateTime";

			// Token: 0x0400E74C RID: 59212
			internal const string Body = "Body";

			// Token: 0x0400E74D RID: 59213
			internal const string queryRequest = "queryRequest";

			// Token: 0x0400E74E RID: 59214
			internal const string dsQueryResponse = "dsQueryResponse";

			// Token: 0x0400E74F RID: 59215
			internal const string ptQueryResponse = "ptQueryResponse";

			// Token: 0x0400E750 RID: 59216
			internal const string dsQuery = "dsQuery";

			// Token: 0x0400E751 RID: 59217
			internal const string select = "select";

			// Token: 0x0400E752 RID: 59218
			internal const string status = "status";

			// Token: 0x0400E753 RID: 59219
			internal const string ptQuery = "ptQuery";

			// Token: 0x0400E754 RID: 59220
			internal const string success = "success";

			// Token: 0x0400E755 RID: 59221
			internal const string failure = "failure";

			// Token: 0x0400E756 RID: 59222
			internal const string service = "service";

			// Token: 0x0400E757 RID: 59223
			internal const string detail = "detail";

			// Token: 0x0400E758 RID: 59224
			internal const string queryType = "queryType";

			// Token: 0x0400E759 RID: 59225
			internal const string rootFormat = "rootFormat";

			// Token: 0x0400E75A RID: 59226
			internal const string authMethod = "authMethod";

			// Token: 0x0400E75B RID: 59227
			internal const string provider = "provider";

			// Token: 0x0400E75C RID: 59228
			internal const string any = "any";

			// Token: 0x0400E75D RID: 59229
			internal const string dsp = "dsp";

			// Token: 0x0400E75E RID: 59230
			internal const string DspPrefix = "d";

			// Token: 0x0400E75F RID: 59231
			internal const string localhost = "localhost";

			// Token: 0x0400E760 RID: 59232
			internal const string att_name = "name";

			// Token: 0x0400E761 RID: 59233
			internal const string startPosition = "startPosition";

			// Token: 0x0400E762 RID: 59234
			internal const string pagingInfo = "pagingInfo";

			// Token: 0x0400E763 RID: 59235
			internal const string previous = "previous";

			// Token: 0x0400E764 RID: 59236
			internal const string next = "next";

			// Token: 0x0400E765 RID: 59237
			internal const string UnderscoreRow = "_Row";

			// Token: 0x0400E766 RID: 59238
			internal const string AllFields = "AllFields";

			// Token: 0x0400E767 RID: 59239
			internal const string And = "And";

			// Token: 0x0400E768 RID: 59240
			internal const string ASC = "ASC";

			// Token: 0x0400E769 RID: 59241
			internal const string Contains = "Contains";

			// Token: 0x0400E76A RID: 59242
			internal const string CDATA = "CDATA";

			// Token: 0x0400E76B RID: 59243
			internal const string DataSet = "DataSet";

			// Token: 0x0400E76C RID: 59244
			internal const string Default = "Default";

			// Token: 0x0400E76D RID: 59245
			internal const string DESC = "DESC";

			// Token: 0x0400E76E RID: 59246
			internal const string Description = "Description";

			// Token: 0x0400E76F RID: 59247
			internal const string Direction = "Direction";

			// Token: 0x0400E770 RID: 59248
			internal const string DSPQ = "DSPQ";

			// Token: 0x0400E771 RID: 59249
			internal const string Field = "Field";

			// Token: 0x0400E772 RID: 59250
			internal const string FieldRef = "FieldRef";

			// Token: 0x0400E773 RID: 59251
			internal const string Fields = "Fields";

			// Token: 0x0400E774 RID: 59252
			internal const string MapPrefix = "map";

			// Token: 0x0400E775 RID: 59253
			internal const string Name = "Name";

			// Token: 0x0400E776 RID: 59254
			internal const string Alias = "Alias";

			// Token: 0x0400E777 RID: 59255
			internal const string Or = "Or";

			// Token: 0x0400E778 RID: 59256
			internal const string OrderBy = "OrderBy";

			// Token: 0x0400E779 RID: 59257
			internal const string OrderField = "OrderField";

			// Token: 0x0400E77A RID: 59258
			internal const string Parameter = "ServerParameter";

			// Token: 0x0400E77B RID: 59259
			internal const string Parameters = "ServerParameters";

			// Token: 0x0400E77C RID: 59260
			internal const string Query = "Query";

			// Token: 0x0400E77D RID: 59261
			internal const string Required = "Required";

			// Token: 0x0400E77E RID: 59262
			internal const string RowLimit = "RowLimit";

			// Token: 0x0400E77F RID: 59263
			internal const string SERVERERROR = "Server Error";

			// Token: 0x0400E780 RID: 59264
			internal const string ServerParameter = "ServerParameter";

			// Token: 0x0400E781 RID: 59265
			internal const string ServerParameterInfo = "ServerParameterInfo";

			// Token: 0x0400E782 RID: 59266
			internal const string ServerParametersE = "ServerParameters";

			// Token: 0x0400E783 RID: 59267
			internal const string Type = "Type";

			// Token: 0x0400E784 RID: 59268
			internal const string V1 = "1.0";

			// Token: 0x0400E785 RID: 59269
			internal const string Value = "Value";

			// Token: 0x0400E786 RID: 59270
			internal const string att_value = "value";

			// Token: 0x0400E787 RID: 59271
			internal const string Where = "Where";
		}

		// Token: 0x020023F2 RID: 9202
		internal class XsdKeys
		{
			// Token: 0x0601699E RID: 92574 RVA: 0x008A3A5E File Offset: 0x008A1C5E
			private XsdKeys()
			{
			}

			// Token: 0x0400E788 RID: 59272
			internal const string attribute = "attribute";

			// Token: 0x0400E789 RID: 59273
			internal const string attributeFormDefault = "attributeFormDefault";

			// Token: 0x0400E78A RID: 59274
			internal const string BASE = "base";

			// Token: 0x0400E78B RID: 59275
			internal const string choice = "choice";

			// Token: 0x0400E78C RID: 59276
			internal const string all = "all";

			// Token: 0x0400E78D RID: 59277
			internal const string complexType = "complexType";

			// Token: 0x0400E78E RID: 59278
			internal const string element = "element";

			// Token: 0x0400E78F RID: 59279
			internal const string elementFormDefault = "elementFormDefault";

			// Token: 0x0400E790 RID: 59280
			internal const string enumeration = "enumeration";

			// Token: 0x0400E791 RID: 59281
			internal const string extension = "extension";

			// Token: 0x0400E792 RID: 59282
			internal const string FALSE = "false";

			// Token: 0x0400E793 RID: 59283
			internal const string group = "group";

			// Token: 0x0400E794 RID: 59284
			internal const string id = "id";

			// Token: 0x0400E795 RID: 59285
			internal const string isConst = "is-constant";

			// Token: 0x0400E796 RID: 59286
			internal const string maxOccurs = "maxOccurs";

			// Token: 0x0400E797 RID: 59287
			internal const string minOccurs = "minOccurs";

			// Token: 0x0400E798 RID: 59288
			internal const string name = "name";

			// Token: 0x0400E799 RID: 59289
			internal const string nillable = "nillable";

			// Token: 0x0400E79A RID: 59290
			internal const string none = "none";

			// Token: 0x0400E79B RID: 59291
			internal const string optional = "optional";

			// Token: 0x0400E79C RID: 59292
			internal const string qualified = "qualified";

			// Token: 0x0400E79D RID: 59293
			internal const string readOnly = "readOnly";

			// Token: 0x0400E79E RID: 59294
			internal const string Ref = "ref";

			// Token: 0x0400E79F RID: 59295
			internal const string restriction = "restriction";

			// Token: 0x0400E7A0 RID: 59296
			internal const string required = "required";

			// Token: 0x0400E7A1 RID: 59297
			internal const string schema = "schema";

			// Token: 0x0400E7A2 RID: 59298
			internal const string sequence = "sequence";

			// Token: 0x0400E7A3 RID: 59299
			internal const string simpleContent = "simpleContent";

			// Token: 0x0400E7A4 RID: 59300
			internal const string simpleType = "simpleType";

			// Token: 0x0400E7A5 RID: 59301
			internal const string sortable = "sortable";

			// Token: 0x0400E7A6 RID: 59302
			internal const string urlDescription = "urlDescription";

			// Token: 0x0400E7A7 RID: 59303
			internal const string targetNamespace = "targetNamespace";

			// Token: 0x0400E7A8 RID: 59304
			internal const string TRUE = "true";

			// Token: 0x0400E7A9 RID: 59305
			internal const string type = "type";

			// Token: 0x0400E7AA RID: 59306
			internal const string unbounded = "unbounded";

			// Token: 0x0400E7AB RID: 59307
			internal const string unqualified = "unqualified";

			// Token: 0x0400E7AC RID: 59308
			internal const string use = "use";

			// Token: 0x0400E7AD RID: 59309
			internal const string VALUE = "value";

			// Token: 0x0400E7AE RID: 59310
			internal const string xmlns = "xmlns";

			// Token: 0x0400E7AF RID: 59311
			internal const string xsd = "x";

			// Token: 0x0400E7B0 RID: 59312
			internal const string lookupId = "lookupId";

			// Token: 0x0400E7B1 RID: 59313
			internal const string richtext = "html";

			// Token: 0x0400E7B2 RID: 59314
			internal const string semicolon = ";";

			// Token: 0x0400E7B3 RID: 59315
			internal const string filterSupport = "filterSupport";

			// Token: 0x0400E7B4 RID: 59316
			internal const string currency = "currency";

			// Token: 0x0400E7B5 RID: 59317
			internal const string outputFormat = "outputFormat";
		}

		// Token: 0x020023F3 RID: 9203
		internal class ErrorCodes
		{
			// Token: 0x0601699F RID: 92575 RVA: 0x008A3A66 File Offset: 0x008A1C66
			private ErrorCodes()
			{
			}

			// Token: 0x0400E7B6 RID: 59318
			internal const string SYNTAX = "Client.Dsp.Syntax";

			// Token: 0x0400E7B7 RID: 59319
			internal const string FIELD = "Client.Dsp.Syntax.InvalidField";

			// Token: 0x0400E7B8 RID: 59320
			internal const string LOCALHOST = "Client.Dsp.Syntax.DataRoot.Localhost";

			// Token: 0x0400E7B9 RID: 59321
			internal const string AUTH = "Client.Dsp.Authentication";

			// Token: 0x0400E7BA RID: 59322
			internal const string SECURITY = "Client.Dsp.Security.CrossDomainDataAccess";

			// Token: 0x0400E7BB RID: 59323
			internal const string VERSION = "Client.Dsp.Version";

			// Token: 0x0400E7BC RID: 59324
			internal const string PARAM = "Client.Dsp.ParametersRequired";

			// Token: 0x0400E7BD RID: 59325
			internal const string INVALIDSITE = "Client.Dsp.InvalidSite";

			// Token: 0x0400E7BE RID: 59326
			internal const string EXEC = "Server.Dsp.QueryExecution";

			// Token: 0x0400E7BF RID: 59327
			internal const string INVALIDOBJ = "Server.Dsp.QueryExecution.InvalidObject";

			// Token: 0x0400E7C0 RID: 59328
			internal const string INTERNAL = "Server.Dsp.InternalError";

			// Token: 0x0400E7C1 RID: 59329
			internal const string CONFIG = "Server.Dsp.Configuration";

			// Token: 0x0400E7C2 RID: 59330
			internal const string DISABLED = "Server.Dsp.Configuration.Disabled";

			// Token: 0x0400E7C3 RID: 59331
			internal const string PROVIDER = "Server.Dsp.Configuration.OleDbProviderDisabled";

			// Token: 0x0400E7C4 RID: 59332
			internal const string UPDATEDISABLED = "Server.Dsp.Configuration.UpdateDisabled";

			// Token: 0x0400E7C5 RID: 59333
			internal const string CONNECT = "Server.Dsp.Connect";
		}
	}
}
