using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.WebControls;

internal class XsdWriter
{
	internal class XsdTypes
	{
		internal const string BINARY = "base64Binary";

		internal const string BOOLEAN = "boolean";

		internal const string BYTE = "byte";

		internal const string DATETIME = "dateTime";

		internal const string DECIMAL = "decimal";

		internal const string DOUBLE = "double";

		internal const string DURATION = "duration";

		internal const string FLOAT = "float";

		internal const string INT = "int";

		internal const string INTEGER = "integer";

		internal const string LONG = "long";

		internal const string SHORT = "short";

		internal const string STRING = "string";

		internal const string UNSIGNEDBYTE = "unsignedByte";

		internal const string UNSIGNEDINT = "unsignedInt";

		internal const string UNSIGNEDLONG = "unsignedLong";

		internal const string UNSIGNEDSHORT = "unsignedShort";

		internal const string URI = "anyURI";
	}

	internal class ColumnInfo
	{
		internal enum SchemaDataTypes
		{
			Primitive,
			Enumeration
		}

		internal string szName;

		internal string szBaseType;

		internal SchemaDataTypes xsdtCategory;

		internal bool fAllowNull = true;

		internal bool fReadOnly = true;

		internal bool fSortable = true;

		internal bool fUrlDescription;

		internal int iFilterSupport;

		internal int iCurrency;

		internal string[] rgszEnumValues;

		internal string[] rgszLookupIds;

		internal bool fLookup;

		internal bool fRichText;

		internal string szDisplayName;

		internal SPChoiceFormatType _eDisplayType = SPChoiceFormatType.RadioButtons;

		internal bool _fMultiLine;

		internal bool _fDateOnly;

		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName, bool fMultiLine, bool fDateOnly)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fSortable, fUrlDescription, fRichText, iFilterSupport, iCurrency, szDisplayName, SchemaDataTypes.Primitive, null, null, fLookup: false, SPChoiceFormatType.RadioButtons, fMultiLine, fDateOnly);
		}

		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, int iFilterSupport, int iCurrency, string szDisplayName, SchemaDataTypes xsdtCategory, string[] rgszEnumValues, SPChoiceFormatType eDisplayType)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fSortable, fUrlDescription: false, fRichText: false, iFilterSupport, iCurrency, szDisplayName, xsdtCategory, rgszEnumValues, null, fLookup: false, eDisplayType, fMultiLine: false, fDateOnly: false);
		}

		private void Init(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName, SchemaDataTypes xsdtCategory, string[] rgszEnumValues, string[] rgszLookupIds, bool fLookup, SPChoiceFormatType eDisplayType, bool fMultiLine, bool fDateOnly)
		{
			this.szName = szName;
			szBaseType = szDT;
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
			_eDisplayType = eDisplayType;
			_fMultiLine = fMultiLine;
			_fDateOnly = fDateOnly;
		}
	}

	internal class ValidNamespace
	{
		internal const string HS = "http://schemas.microsoft.com/hs/2001/10/core";

		internal const string DSP = "http://schemas.microsoft.com/sharepoint/dsp";

		internal const string SOAP = "http://schemas.xmlsoap.org/soap/envelope/";

		internal const string SS = "http://schemas.xmlsoap.org/soap/security/2000-12";

		internal const string XDB = "urn:schemas-microsoft-com:xdb";

		internal const string XSD = "http://www.w3.org/2001/XMLSchema";

		private ValidNamespace()
		{
		}
	}

	internal class KeyWords
	{
		internal const string Envelope = "Envelope";

		internal const string Header = "Header";

		internal const string versions = "versions";

		internal const string version = "version";

		internal const string locale = "locale";

		internal const string lcid = "lcid";

		internal const string dataRoot = "dataRoot";

		internal const string root = "root";

		internal const string request = "request";

		internal const string method = "method";

		internal const string system = "system";

		internal const string content = "content";

		internal const string method_query = "query";

		internal const string insert = "insert";

		internal const string delete = "delete";

		internal const string replace = "replace";

		internal const string update = "update";

		internal const string document = "document";

		internal const string authentication = "authentication";

		internal const string useExplicit = "useExplicit";

		internal const string password = "password";

		internal const string userId = "userId";

		internal const string connection = "connection";

		internal const string connectionString = "connectionString";

		internal const string displayName = "displayName";

		internal const string columnMapping = "columnMapping";

		internal const string element = "element";

		internal const string attribute = "attribute";

		internal const string resultContent = "resultContent";

		internal const string schemaOnly = "schemaOnly";

		internal const string dataOnly = "dataOnly";

		internal const string both = "both";

		internal const string resultNamespace = "resultNamespace";

		internal const string resultPrefix = "resultPrefix";

		internal const string resultRoot = "resultRoot";

		internal const string resultRow = "resultRow";

		internal const string contentType = "contentType";

		internal const string rowReturning = "rowReturning";

		internal const string nonRowReturning = "nonRowReturning";

		internal const string id = "id";

		internal const string serverParameters = "serverParameters";

		internal const string supportFiltering = "supportFiltering";

		internal const string supportOrdering = "supportOrdering";

		internal const string comparisonLocale = "comparisonLocale";

		internal const string unSafe = "unsafe";

		internal const string updateable = "updateable";

		internal const string supportPaging = "supportPaging";

		internal const string forwardOnly = "forwardOnly";

		internal const string twoWay = "twoWay";

		internal const string none = "none";

		internal const string querySupport = "querySupport";

		internal const string Object = "Object";

		internal const string ObjectProperties = "ObjectProperties";

		internal const string ObjectPropertiesType = "ObjectPropertiesType";

		internal const string multiLineText = "multiLineText";

		internal const string DateOnly = "DateOnly";

		internal const string DateTime = "DateTime";

		internal const string Body = "Body";

		internal const string queryRequest = "queryRequest";

		internal const string dsQueryResponse = "dsQueryResponse";

		internal const string ptQueryResponse = "ptQueryResponse";

		internal const string dsQuery = "dsQuery";

		internal const string select = "select";

		internal const string status = "status";

		internal const string ptQuery = "ptQuery";

		internal const string success = "success";

		internal const string failure = "failure";

		internal const string service = "service";

		internal const string detail = "detail";

		internal const string queryType = "queryType";

		internal const string rootFormat = "rootFormat";

		internal const string authMethod = "authMethod";

		internal const string provider = "provider";

		internal const string any = "any";

		internal const string dsp = "dsp";

		internal const string DspPrefix = "d";

		internal const string localhost = "localhost";

		internal const string att_name = "name";

		internal const string startPosition = "startPosition";

		internal const string pagingInfo = "pagingInfo";

		internal const string previous = "previous";

		internal const string next = "next";

		internal const string UnderscoreRow = "_Row";

		internal const string AllFields = "AllFields";

		internal const string And = "And";

		internal const string ASC = "ASC";

		internal const string Contains = "Contains";

		internal const string CDATA = "CDATA";

		internal const string DataSet = "DataSet";

		internal const string Default = "Default";

		internal const string DESC = "DESC";

		internal const string Description = "Description";

		internal const string Direction = "Direction";

		internal const string DSPQ = "DSPQ";

		internal const string Field = "Field";

		internal const string FieldRef = "FieldRef";

		internal const string Fields = "Fields";

		internal const string MapPrefix = "map";

		internal const string Name = "Name";

		internal const string Alias = "Alias";

		internal const string Or = "Or";

		internal const string OrderBy = "OrderBy";

		internal const string OrderField = "OrderField";

		internal const string Parameter = "ServerParameter";

		internal const string Parameters = "ServerParameters";

		internal const string Query = "Query";

		internal const string Required = "Required";

		internal const string RowLimit = "RowLimit";

		internal const string SERVERERROR = "Server Error";

		internal const string ServerParameter = "ServerParameter";

		internal const string ServerParameterInfo = "ServerParameterInfo";

		internal const string ServerParametersE = "ServerParameters";

		internal const string Type = "Type";

		internal const string V1 = "1.0";

		internal const string Value = "Value";

		internal const string att_value = "value";

		internal const string Where = "Where";

		private KeyWords()
		{
		}
	}

	internal class XsdKeys
	{
		internal const string attribute = "attribute";

		internal const string attributeFormDefault = "attributeFormDefault";

		internal const string BASE = "base";

		internal const string choice = "choice";

		internal const string all = "all";

		internal const string complexType = "complexType";

		internal const string element = "element";

		internal const string elementFormDefault = "elementFormDefault";

		internal const string enumeration = "enumeration";

		internal const string extension = "extension";

		internal const string FALSE = "false";

		internal const string group = "group";

		internal const string id = "id";

		internal const string isConst = "is-constant";

		internal const string maxOccurs = "maxOccurs";

		internal const string minOccurs = "minOccurs";

		internal const string name = "name";

		internal const string nillable = "nillable";

		internal const string none = "none";

		internal const string optional = "optional";

		internal const string qualified = "qualified";

		internal const string readOnly = "readOnly";

		internal const string Ref = "ref";

		internal const string restriction = "restriction";

		internal const string required = "required";

		internal const string schema = "schema";

		internal const string sequence = "sequence";

		internal const string simpleContent = "simpleContent";

		internal const string simpleType = "simpleType";

		internal const string sortable = "sortable";

		internal const string urlDescription = "urlDescription";

		internal const string targetNamespace = "targetNamespace";

		internal const string TRUE = "true";

		internal const string type = "type";

		internal const string unbounded = "unbounded";

		internal const string unqualified = "unqualified";

		internal const string use = "use";

		internal const string VALUE = "value";

		internal const string xmlns = "xmlns";

		internal const string xsd = "x";

		internal const string lookupId = "lookupId";

		internal const string richtext = "html";

		internal const string semicolon = ";";

		internal const string filterSupport = "filterSupport";

		internal const string currency = "currency";

		internal const string outputFormat = "outputFormat";

		private XsdKeys()
		{
		}
	}

	internal class ErrorCodes
	{
		internal const string SYNTAX = "Client.Dsp.Syntax";

		internal const string FIELD = "Client.Dsp.Syntax.InvalidField";

		internal const string LOCALHOST = "Client.Dsp.Syntax.DataRoot.Localhost";

		internal const string AUTH = "Client.Dsp.Authentication";

		internal const string SECURITY = "Client.Dsp.Security.CrossDomainDataAccess";

		internal const string VERSION = "Client.Dsp.Version";

		internal const string PARAM = "Client.Dsp.ParametersRequired";

		internal const string INVALIDSITE = "Client.Dsp.InvalidSite";

		internal const string EXEC = "Server.Dsp.QueryExecution";

		internal const string INVALIDOBJ = "Server.Dsp.QueryExecution.InvalidObject";

		internal const string INTERNAL = "Server.Dsp.InternalError";

		internal const string CONFIG = "Server.Dsp.Configuration";

		internal const string DISABLED = "Server.Dsp.Configuration.Disabled";

		internal const string PROVIDER = "Server.Dsp.Configuration.OleDbProviderDisabled";

		internal const string UPDATEDISABLED = "Server.Dsp.Configuration.UpdateDisabled";

		internal const string CONNECT = "Server.Dsp.Connect";

		private ErrorCodes()
		{
		}
	}

	private SPList _spList;

	private bool _listIsSet;

	private MemoryStream _msData;

	private XmlTextWriter _xtwData;

	private bool _requiresRootTag;

	private SPWeb _spWeb;

	internal SPWeb CurrentWeb
	{
		get
		{
			return _spWeb;
		}
		set
		{
			_spWeb = value;
		}
	}

	internal bool RequiresRootTag
	{
		get
		{
			return _requiresRootTag;
		}
		set
		{
			_requiresRootTag = value;
		}
	}

	public XsdWriter()
	{
		_requiresRootTag = true;
	}

	internal void SetTargetList(SPList spList)
	{
		_spList = spList;
		_listIsSet = true;
	}

	internal string WriteXsd(SPFieldCollection targetFields)
	{
		List<ColumnInfo> alColumns = new List<ColumnInfo>();
		SPField[] array = new SPField[targetFields.Count];
		for (int i = 0; i < targetFields.Count; i++)
		{
			array[i] = targetFields[i];
		}
		BuildColumnInfo(array, array.Length, alColumns);
		WriteDataXsd(alColumns, "Rows", "Row");
		string text = null;
		try
		{
			_msData.Position = 0L;
			StreamReader streamReader = new StreamReader(_msData, new UTF8Encoding(), detectEncodingFromByteOrderMarks: true, 4096);
			return streamReader.ReadToEnd();
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void BuildColumnInfo(SPField[] rgspfFields, int cFields, List<ColumnInfo> alColumns)
	{
		try
		{
			for (int i = 0; i < cFields; i++)
			{
				SPField sPField = rgspfFields[i];
				string internalName = sPField.InternalName;
				bool flag = false;
				bool flag2 = false;
				bool fRichText = false;
				bool fMultiLine = false;
				bool fDateOnly = true;
				string[] szChoices = null;
				SPFieldType sPFieldType = sPField.Type;
				if (sPFieldType == SPFieldType.Calculated)
				{
					sPFieldType = ((SPFieldCalculated)sPField).OutputType;
				}
				else if (sPFieldType == SPFieldType.Note)
				{
					fRichText = ((SPFieldMultiLineText)sPField).RichText;
					fMultiLine = true;
					flag2 = false;
				}
				else
				{
					flag = sPFieldType == SPFieldType.Choice && !((SPFieldMultiChoice)sPField).FillInChoice;
					flag2 = sPFieldType == SPFieldType.Lookup || sPFieldType == SPFieldType.User;
					if (flag)
					{
						GetChoiceFields(out szChoices, (SPFieldMultiChoice)sPField);
					}
					else if (flag2)
					{
						if (sPFieldType == SPFieldType.Lookup)
						{
							flag2 = GetLookupFields(out szChoices, (SPFieldLookup)sPField);
						}
						else
						{
							GetUsers(out szChoices, (SPFieldLookup)sPField);
						}
					}
				}
				if (sPFieldType == SPFieldType.DateTime)
				{
					try
					{
						fDateOnly = ((SPFieldDateTime)sPField).DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
					}
					catch (ArgumentException)
					{
					}
				}
				string text = null;
				if (sPFieldType == SPFieldType.Lookup && (sPField.InternalName == "Last_x0020_Modified" || sPField.InternalName == "Created_x0020_Date"))
				{
					sPFieldType = SPFieldType.DateTime;
				}
				text = STSTypeToXSDType(sPFieldType);
				bool fSortable = sPFieldType != SPFieldType.Computed && sPField.Sortable;
				int iCurrency = 0;
				if (sPFieldType == SPFieldType.Currency)
				{
					iCurrency = ((sPField.Type != SPFieldType.Calculated) ? ((SPFieldCurrency)sPField).CurrencyLocaleId : ((SPFieldCalculated)sPField).CurrencyLocaleId);
				}
				int iFilterSupport = ((internalName == "File_x0020_Size" && _spList != null && _spList.BaseType == SPBaseType.DocumentLibrary) ? 3 : ((!(sPField.TypeAsString == "File")) ? GetFilterSupportLevel(sPFieldType) : GetFilterSupportLevel(SPFieldType.Text)));
				string text2 = sPField.Title;
				if (!string.IsNullOrEmpty(sPField.AuthoringInfo))
				{
					text2 += " ";
					text2 += sPField.AuthoringInfo;
				}
				SPChoiceFormatType eDisplayType = SPChoiceFormatType.Dropdown;
				if (sPField.Type == SPFieldType.Choice && sPField is SPFieldChoice sPFieldChoice)
				{
					eDisplayType = sPFieldChoice.EditFormat;
				}
				if (flag || flag2)
				{
					alColumns.Add(new ColumnInfo(internalName, text, !sPField.Required, sPField.ReadOnlyField, fSortable, iFilterSupport, iCurrency, text2, ColumnInfo.SchemaDataTypes.Enumeration, szChoices, eDisplayType));
				}
				else
				{
					alColumns.Add(new ColumnInfo(internalName, text, !sPField.Required, sPField.ReadOnlyField, fSortable, sPFieldType == SPFieldType.URL, fRichText, iFilterSupport, iCurrency, text2, fMultiLine, fDateOnly));
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	internal int GetFilterSupportLevel(SPFieldType fieldType)
	{
		return 0;
	}

	internal void GetChoiceFields(out string[] szChoices, SPFieldMultiChoice spfField)
	{
		int count = spfField.Choices.Count;
		szChoices = new string[count];
		for (int i = 0; i < count; i++)
		{
			szChoices[i] = spfField.Choices[i];
		}
	}

	internal bool GetLookupFields(out string[] szChoices, SPFieldLookup spFieldLookup)
	{
		string lookupList = spFieldLookup.LookupList;
		string lookupField = spFieldLookup.LookupField;
		Guid uniqueID;
		try
		{
			uniqueID = new Guid(lookupList);
		}
		catch
		{
			szChoices = new string[0];
			return false;
		}
		SPWeb sPWeb = CurrentWeb;
		if (spFieldLookup.LookupWebId != sPWeb.ID)
		{
			try
			{
				sPWeb = CurrentWeb.Site.OpenWeb(spFieldLookup.LookupWebId);
			}
			catch (Exception)
			{
				sPWeb = CurrentWeb;
			}
		}
		SPList sPList = sPWeb.Lists[uniqueID];
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\"/>", new object[1] { lookupField });
		sPQuery.RowLimit = 200u;
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		new StringBuilder();
		sPQuery.Query = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" /></OrderBy>";
		SPListItemCollection items = sPList.GetItems(sPQuery);
		int count = items.Count;
		szChoices = new string[count];
		for (int i = 0; i < count; i++)
		{
			SPListItem sPListItem = items[i];
			object obj2 = sPListItem[lookupField];
			szChoices[i] = ((obj2 != null) ? obj2.ToString() : "");
		}
		return true;
	}

	internal void GetUsers(out string[] szChoices, SPFieldLookup spFieldLookup)
	{
		string lookupField = spFieldLookup.LookupField;
		SPUserCollection allUsers = CurrentWeb.AllUsers;
		int count = allUsers.Count;
		szChoices = new string[count];
		for (int i = 0; i < count; i++)
		{
			SPUser sPUser = allUsers[i];
			switch (lookupField)
			{
			case "EMail":
				szChoices[i] = sPUser.Email;
				break;
			case "Login":
				szChoices[i] = sPUser.LoginName;
				break;
			case "ID":
				szChoices[i] = sPUser.ID.ToString(CultureInfo.InvariantCulture);
				break;
			default:
				szChoices[i] = sPUser.Name;
				break;
			}
		}
	}

	private string STSTypeToXSDType(SPFieldType spft)
	{
		string text = null;
		switch (spft)
		{
		case SPFieldType.Integer:
		case SPFieldType.Counter:
		case SPFieldType.MaxItems:
			return "int";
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
		case SPFieldType.Text:
			return "string";
		case SPFieldType.DateTime:
			return "dateTime";
		case SPFieldType.URL:
			return "anyURI";
		case SPFieldType.Number:
			return "float";
		case SPFieldType.Boolean:
		case SPFieldType.Attachments:
		case SPFieldType.Recurrence:
		case SPFieldType.AllDayEvent:
			return "boolean";
		case SPFieldType.Currency:
			return "decimal";
		default:
			return "string";
		}
	}

	internal void CreateNewXmlTextWriter(out XmlTextWriter xtw, out MemoryStream ms)
	{
		ms = new MemoryStream(4096);
		xtw = new XmlTextWriter(ms, new UTF8Encoding());
		xtw.Formatting = Formatting.Indented;
	}

	internal void WriteResponseOpenTag(XmlTextWriter xtw)
	{
		if (RequiresRootTag)
		{
			xtw.WriteStartElement(null, "dsQueryResponse", null);
			xtw.WriteAttributeString(null, "status", null, "success");
		}
	}

	internal void WriteSchemaStart(out XmlTextWriter xtw, string szTargetNS)
	{
		CreateNewXmlTextWriter(out _xtwData, out _msData);
		xtw = _xtwData;
		WriteResponseOpenTag(xtw);
		xtw.WriteStartElement("x", "schema", "http://www.w3.org/2001/XMLSchema");
		xtw.WriteAttributeString("xmlns", "d", null, "http://schemas.microsoft.com/sharepoint/dsp");
		if (szTargetNS != null && szTargetNS.Length > 0)
		{
			xtw.WriteAttributeString(null, "targetNamespace", null, szTargetNS);
			xtw.WriteAttributeString(null, "elementFormDefault", null, "qualified");
			xtw.WriteAttributeString(null, "attributeFormDefault", null, "unqualified");
		}
	}

	internal void WriteDataXsd(List<ColumnInfo> alColumns, string szTable, string szRow)
	{
		if (alColumns == null)
		{
			return;
		}
		string szTargetNS = "http://schemas.microsoft.com/sharepoint/dsp";
		try
		{
			WriteSchemaStart(out var xtw, szTargetNS);
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szTable);
			xtw.WriteStartElement("x", "complexType", null);
			xtw.WriteStartElement("x", "sequence", null);
			xtw.WriteAttributeString(null, "maxOccurs", null, "unbounded");
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szRow);
			xtw.WriteAttributeString(null, "minOccurs", null, "0");
			xtw.WriteStartElement("x", "complexType", null);
			for (int i = 0; i < alColumns.Count; i++)
			{
				ColumnInfo columnInfo = alColumns[i];
				xtw.WriteStartElement("x", "attribute", null);
				xtw.WriteAttributeString(null, "name", null, columnInfo.szName);
				if (!columnInfo.fAllowNull)
				{
					xtw.WriteAttributeString(null, "use", null, "required");
				}
				if (!columnInfo.fSortable)
				{
					xtw.WriteAttributeString("d", "sortable", "http://schemas.microsoft.com/sharepoint/dsp", "false");
				}
				if (columnInfo.fReadOnly)
				{
					xtw.WriteAttributeString("d", "readOnly", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (columnInfo.fUrlDescription)
				{
					xtw.WriteAttributeString("d", "urlDescription", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (columnInfo.fRichText)
				{
					xtw.WriteAttributeString("d", "html", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (columnInfo.iCurrency != 0)
				{
					xtw.WriteAttributeString("d", "currency", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo.iCurrency.ToString(NumberFormatInfo.InvariantInfo));
				}
				if (columnInfo.szDisplayName != null)
				{
					xtw.WriteAttributeString("d", "displayName", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo.szDisplayName);
				}
				if (columnInfo.xsdtCategory == ColumnInfo.SchemaDataTypes.Enumeration)
				{
					xtw.WriteAttributeString("d", "outputFormat", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo._eDisplayType.ToString());
					xtw.WriteStartElement("x", "simpleType", null);
					xtw.WriteStartElement("x", "restriction", null);
					xtw.WriteStartAttribute(null, "base", null);
					xtw.WriteQualifiedName(columnInfo.szBaseType, "http://www.w3.org/2001/XMLSchema");
					xtw.WriteEndAttribute();
					bool flag = false;
					if (columnInfo.fLookup)
					{
						flag = true;
					}
					for (int j = 0; j < columnInfo.rgszEnumValues.Length; j++)
					{
						xtw.WriteStartElement("x", "enumeration", null);
						xtw.WriteAttributeString(null, "value", null, columnInfo.rgszEnumValues[j]);
						if (flag)
						{
							xtw.WriteAttributeString("d", "lookupId", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo.rgszLookupIds[j]);
						}
						xtw.WriteEndElement();
					}
					xtw.WriteEndElement();
					xtw.WriteEndElement();
				}
				else
				{
					xtw.WriteStartAttribute(null, "type", null);
					if (columnInfo.fUrlDescription)
					{
						xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
					}
					else
					{
						xtw.WriteQualifiedName(columnInfo.szBaseType, "http://www.w3.org/2001/XMLSchema");
					}
					xtw.WriteEndAttribute();
					if (columnInfo.szBaseType == "dateTime")
					{
						xtw.WriteAttributeString("d", "outputFormat", "http://schemas.microsoft.com/sharepoint/dsp", columnInfo._fDateOnly ? "DateOnly" : "DateTime");
					}
					else if (columnInfo.szBaseType == "string" && columnInfo._fMultiLine)
					{
						xtw.WriteAttributeString("d", "outputFormat", "http://schemas.microsoft.com/sharepoint/dsp", "multiLineText");
					}
				}
				xtw.WriteEndElement();
			}
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			if (RequiresRootTag)
			{
				xtw.WriteEndElement();
			}
			xtw.Flush();
		}
		catch (Exception)
		{
			throw;
		}
	}
}
