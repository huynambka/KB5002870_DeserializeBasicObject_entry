using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Data.WebService;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Template;

internal class ApplicationCreator
{
	private const string ListAttributeName = "List";

	private const string ShowFieldAttributeName = "ShowField";

	private const string InternalFieldAttributeName = "Name";

	private const string AttachmentsFileNameColumn = "FileName";

	private const string AttachmentsFileDataColumn = "FileData";

	private const string MultipleValueColumn = "Value";

	private const int FileTypeLengthOffset = 8;

	private const int FileTypeFieldOffset = 12;

	private static readonly XNamespace SoapNamespace = "http://schemas.microsoft.com/sharepoint/soap/";

	private static readonly XName ValidationElementName = SoapNamespace + "Validation";

	private static readonly XName FormulaElementName = SoapNamespace + "Formula";

	private static readonly XName DefaultFormulaElementName = SoapNamespace + "DefaultFormula";

	private SPWeb m_web;

	private string m_templateName;

	private Template m_template;

	private MSysAso m_systemList;

	private ApplicationCreator(SPWeb web, Template template, string templateName)
	{
		m_web = web;
		m_template = template;
		m_templateName = templateName;
	}

	internal static void Create(SPWeb web, Stream stream, string templateName, bool isUploadedTemplate)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		using (new AutoThreadCulture(web))
		{
			string url = web.Url;
			long ticks = DateTime.UtcNow.Ticks;
			ULS.SendTraceTag(1651078194u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.Create: Started instantiating template: Url={0}, FileName={1}", url, templateName);
			try
			{
				int maxBytesToRead;
				if (isUploadedTemplate)
				{
					try
					{
						maxBytesToRead = 1048576 * ServerSettings.GetApplication(web.Site).TemplateSizeMax;
					}
					catch (InvalidOperationException)
					{
						throw new TemplateInstantiationException(AccessServerMessageId.FailedToRetrieveAccessServiceApplication);
					}
				}
				else
				{
					maxBytesToRead = -1;
				}
				Template template = Template.ReadTemplate(stream, templateName, maxBytesToRead);
				SetSiteLocales(web, template, out var setDataLocaleFailed, out var setCollationFailed);
				if (isUploadedTemplate)
				{
					ApplicationCreator applicationCreator = new ApplicationCreator(web, template, templateName);
					applicationCreator.CreateApplication();
				}
				else
				{
					web.ApplyWebTemplate("ACCSRV#0");
					Guid iD = web.ID;
					SPSite site = web.Site;
					SPWeb val = site.OpenWeb(iD);
					try
					{
						ApplicationCreator applicationCreator2 = new ApplicationCreator(val, template, templateName);
						applicationCreator2.CreateApplication();
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				LogSiteLocaleErrors(web, template, templateName, setDataLocaleFailed, setCollationFailed);
				TimeSpan timeSpan = new TimeSpan(DateTime.UtcNow.Ticks - ticks);
				ULS.SendTraceTag(1651078195u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.Create: Successfully instantiated template: Elapsed time={0}, Url={1}, FileName={2}", timeSpan, url, templateName);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1651078196u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.Create: Error instantiating template: Url={0}, FileName={1}, Exception={2}", url, templateName, ex2);
				if (ex2 is TemplateInstantiationException || ex2 is SPException)
				{
					throw;
				}
				if (ex2 is ArgumentException)
				{
					throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, templateName);
				}
				throw new TemplateInstantiationException(AccessServerMessageId.InternalError);
			}
		}
	}

	private static void LogSiteLocaleErrors(SPWeb web, Template template, string templateName, bool setDataLocaleFailed, bool setCollationFailed)
	{
		if (setDataLocaleFailed)
		{
			LoggingTable.LogEvent(web, LoggingCategory.Compatibility, AccessServerObjectType.Unknown, templateName, StringManager.StringId.TemplateInstantiation_DataLocaleFailure, template.DataCulture.Name, web.Locale.Name);
		}
		if (setCollationFailed)
		{
			LoggingTable.LogEvent(web, LoggingCategory.Compatibility, AccessServerObjectType.Unknown, templateName, StringManager.StringId.TemplateInstantiation_CollationFailure, template.CollationCulture.Name, new CultureInfo((int)web.RegionalSettings.CollationLCID).Name);
		}
	}

	private SPFieldUrlValue ConvertToUrlValue(string value)
	{
		try
		{
			return DataUtilities.ConvertToUrlValue(value);
		}
		catch
		{
			throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
		}
	}

	private void CreateApplication()
	{
		//IL_00fc: Expected O, but got Unknown
		m_systemList = new MSysAso(m_web);
		VersioningUtilities.SetAccessServicesVersion(m_web, m_template.AccessServicesVersion);
		CreateLists();
		AddLookupFields();
		AddSampleData();
		foreach (Table value in m_template.Tables.Values)
		{
			m_systemList.AddItem(value.Name, AccessServerObjectType.Entity, AccessServerObjectFlags.None, value.DataMacroAxl, isServerObject: true, value.ClientProperties);
		}
		foreach (DatabaseObject databaseObject in m_template.DatabaseObjects)
		{
			try
			{
				databaseObject.Publish(m_systemList);
			}
			catch (SPDuplicateValuesFoundException)
			{
				ULS.SendTraceTag(1701525297u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ApplicationCreator.CreateApplication: Duplicate MSysASO entry: Name: '{0}'; Type: '{1}'", databaseObject.Name, databaseObject.Type);
				throw;
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(1701525298u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ApplicationCreator.CreateApplication: Error: Name: '{0}'; Type: '{1}'; Error: {2}", databaseObject.Name, databaseObject.Type, ex3);
				throw;
			}
		}
		ObjectCompilationEngine.CompileObjectsInThread(m_web);
	}

	private static void SetSiteLocales(SPWeb web, Template template, out bool setDataLocaleFailed, out bool setCollationFailed)
	{
		//IL_00c7: Expected O, but got Unknown
		//IL_0109: Expected O, but got Unknown
		SPRegionalSettings regionalSettings = web.RegionalSettings;
		bool flag = false;
		setDataLocaleFailed = false;
		setCollationFailed = false;
		if (template.DataCulture != null)
		{
			int lCID = template.DataCulture.LCID;
			if (lCID != web.Locale.LCID)
			{
				ULS.SendTraceTag(1718366330u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ApplicationCreator.SetSiteLocales: Attempting to set data locale to {0}.", lCID);
				regionalSettings.LocaleId = (uint)lCID;
				flag = true;
			}
		}
		if (template.CollationCulture != null)
		{
			int lCID2 = template.CollationCulture.LCID;
			try
			{
				short num = (short)regionalSettings.GetDefaultCollation(lCID2);
				if (regionalSettings.Collation != num)
				{
					ULS.SendTraceTag(1731342953u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ApplicationCreator.SetSiteLocales: Attempting to set collation locale to {0}.", lCID2);
					regionalSettings.Collation = num;
					flag = true;
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				setCollationFailed = true;
				ULS.SendTraceTag(1718366329u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.SetSiteLocales: Failed to retrieve collation for LCID = {0}.  Exception: {1}", lCID2, ex2);
			}
		}
		if (flag)
		{
			try
			{
				web.Update();
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				setCollationFailed = (setDataLocaleFailed = true);
				ULS.SendTraceTag(1718366512u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.SetSiteLocales: Exception while setting data/collation locales: {0}", ex4);
			}
			ULS.SendTraceTag(1718366513u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ApplicationCreator.SetSiteLocales: Succeeded setting data/collation locales.");
		}
	}

	private void CreateLists()
	{
		foreach (Table value in m_template.Tables.Values)
		{
			value.ListId = m_web.Lists.Add(value.Name, (string)null, (SPListTemplateType)value.TemplateId);
			SPList list = m_web.Lists[value.ListId];
			foreach (UpdateListCaml updateListCommand in value.UpdateListCommands)
			{
				SetListProperties(list, updateListCommand);
				ApplySchemaUpdates(value, list, updateListCommand.NewFields, updateListCommand.UpdateFields, resolveLookups: false);
			}
		}
	}

	private void SetListProperties(SPList list, UpdateListCaml caml)
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Invalid comparison between Unknown and I4
		if (!string.IsNullOrEmpty(caml.Title))
		{
			list.Title = caml.Title;
		}
		if (!string.IsNullOrEmpty(caml.Description))
		{
			list.Description = caml.Description;
		}
		if (!string.IsNullOrEmpty(caml.Direction))
		{
			list.Direction = caml.Direction;
		}
		if (!string.IsNullOrEmpty(caml.ValidationFormula))
		{
			list.ValidationFormula = LocalizeExpression(caml.ValidationFormula);
		}
		if (!string.IsNullOrEmpty(caml.ValidationMessage))
		{
			list.ValidationMessage = caml.ValidationMessage;
		}
		if (caml.EnableAttachments.HasValue)
		{
			list.EnableAttachments = caml.EnableAttachments.Value;
		}
		if (caml.EnableVersioning.HasValue)
		{
			list.EnableVersioning = caml.EnableVersioning.Value;
		}
		if (caml.PreserveEmptyValues.HasValue && caml.PreserveEmptyValues.Value)
		{
			list.CalculationOptions = (SPCalculationOptions)(list.CalculationOptions | 1);
		}
		if (caml.StrictTypeCoercion.HasValue && caml.StrictTypeCoercion.Value)
		{
			list.CalculationOptions = (SPCalculationOptions)(list.CalculationOptions | 2);
		}
		if (caml.EnforceDataValidation.HasValue)
		{
			list.EnforceDataValidation = caml.EnforceDataValidation.Value;
		}
		if (!list.EnforceDataValidation || (int)list.CalculationOptions != 3)
		{
			ULS.SendTraceTag(1680896614u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.SetListProperties: Required properties not set on list '{0}'.", list.Title);
			throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
		}
		list.Update();
	}

	private string LocalizeExpression(string localeNeutralExpression)
	{
		if (string.IsNullOrEmpty(localeNeutralExpression))
		{
			return localeNeutralExpression;
		}
		if (AbstractSyntaxTreeNode.LocalizeExpression(null, m_web.GetAccessDataLCID(), localeNeutralExpression, out var result))
		{
			return (string)result;
		}
		ULS.SendTraceTag(1702193975u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.LocalizeExpression: Failed to localize '{0}' into locale {1}.", localeNeutralExpression, m_web.Locale.LCID);
		throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
	}

	private void AddLookupFields()
	{
		foreach (Table value in m_template.Tables.Values)
		{
			SPList list = m_web.Lists[value.ListId];
			foreach (UpdateListCaml updateListCommand in value.UpdateListCommands)
			{
				ApplySchemaUpdates(value, list, updateListCommand.NewLookupFields, updateListCommand.UpdateLookupFields, resolveLookups: true);
			}
		}
	}

	private void ApplySchemaUpdates(Table table, SPList list, IEnumerable<string> newFields, IEnumerable<FieldUpdate> fieldUpdates, bool resolveLookups)
	{
		//IL_0049: Expected O, but got Unknown
		//IL_0139: Expected O, but got Unknown
		SPFieldCollection fields = list.Fields;
		foreach (string newField in newFields)
		{
			XDocument xDocument = XDocument.Parse(newField);
			if (resolveLookups)
			{
				ResolveLookup(table, xDocument);
			}
			LocalizeExpressions(xDocument);
			string text = xDocument.ToString(SaveOptions.DisableFormatting);
			try
			{
				fields.AddFieldAsXml(text, true, (SPAddFieldOptions)0);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1647801711u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.ApplySchemaUpdates: Error adding field: List: {0}. SchemaXml: {1}. Exception: {2}", list.Title, text, ex2);
				throw;
			}
		}
		foreach (FieldUpdate fieldUpdate in fieldUpdates)
		{
			string internalName = fieldUpdate.InternalName;
			XDocument xDocument2 = XDocument.Parse(fieldUpdate.SchemaXml);
			SPField val;
			if (!string.IsNullOrEmpty(internalName))
			{
				val = fields.GetFieldByInternalName(internalName);
			}
			else
			{
				val = fields[fieldUpdate.DisplayName];
				xDocument2.Root.SetAttributeValue("Name", val.InternalName);
				if (resolveLookups)
				{
					ResolveLookup(table, xDocument2);
				}
			}
			LocalizeExpressions(xDocument2);
			string text2 = xDocument2.ToString(SaveOptions.DisableFormatting);
			try
			{
				val.SchemaXml = text2;
				val.Update();
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				ULS.SendTraceTag(1634235189u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.ApplySchemaUpdates: Error updating field: List: {0}, SchemaXml: {1}. Exception: {2}", list.Title, text2, ex4);
				throw;
			}
		}
	}

	private void LocalizeExpressions(XDocument document)
	{
		foreach (XElement item in document.Root.Descendants())
		{
			XName name = item.Name;
			if (name == FormulaElementName || name == DefaultFormulaElementName || name == ValidationElementName)
			{
				item.Value = LocalizeExpression(item.Value);
			}
		}
	}

	private void ResolveLookup(Table childTable, XDocument fieldXml)
	{
		XAttribute xAttribute = fieldXml.Root.Attribute("List");
		XAttribute xAttribute2 = fieldXml.Root.Attribute("ShowField");
		string value;
		SPList bindableList;
		try
		{
			value = xAttribute.Value;
			bindableList = m_web.GetBindableList(value);
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1647801712u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.ResolveLookup: Failed to resolve list name '{0}'.  Child table name was '{1}'.", xAttribute.Value, childTable.Name);
			throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
		}
		SPField val;
		try
		{
			string value2 = xAttribute2.Value;
			val = bindableList.Fields[value2];
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1700933742u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.ResolveLookup: Failed to look up field name: {0}", xAttribute2.Value);
			throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
		}
		xAttribute.Value = bindableList.ID.ToString("D");
		xAttribute2.Value = val.InternalName;
		if (!value.Equals("UserInfo", StringComparison.Ordinal))
		{
			Table parent = m_template.Tables[value];
			m_template.AddLookupDependency(childTable, parent);
		}
	}

	private void AddSampleData()
	{
		int num = m_template.Tables.Values.Sum((Table t) => t.SampleDataRowCount);
		if (num == 0)
		{
			return;
		}
		List<Update> list = new List<Update>(num);
		UpdateListsOptions updateListsOptions = UpdateListsOptions.None;
		if (!m_template.TryGetTableOrderingForSampleData(out var ordering))
		{
			ordering = m_template.Tables.Values;
			updateListsOptions |= UpdateListsOptions.AllowPartialUpdates;
		}
		foreach (Table item in ordering)
		{
			DataTable sampleData = item.SampleData;
			if (sampleData == null)
			{
				continue;
			}
			SPList val = m_web.Lists[item.ListId];
			SPFieldCollection fields = val.Fields;
			int num2 = 0;
			FindMultiValuedAndAttachmentFields(sampleData, fields, out var multiValuedFields, out var attachmentsRelation);
			ProcessDataTableColumns(sampleData, fields, out var columnTypes, out var idColumn, out var fieldValueCount);
			string listName = item.ListId.ToString("D");
			foreach (DataRow row in sampleData.Rows)
			{
				Update update = new Update();
				update.Command = UpdateCommand.Insert;
				update.ListName = listName;
				if (idColumn == null)
				{
					update.Id = num2++;
				}
				list.Add(update);
				List<FieldValue> list2 = new List<FieldValue>(fieldValueCount);
				PopulateUpdateWithScalarData(item, row, columnTypes, idColumn, update, list2);
				PopulateUpdateWithMultiValuedData(row, multiValuedFields, list2);
				PopulateUpdateWithAttachments(row, attachmentsRelation, update);
				update.Fields = list2.ToArray();
			}
			item.SampleData = null;
		}
		UpdateListsImpl updateListsImpl = new UpdateListsImpl();
		Collection<Update> updates = new Collection<Update>(list);
		Update[] results = updateListsImpl.UpdateLists(updates, m_web, updateListsOptions);
		LogSampleDataFailures(results);
	}

	private void FindMultiValuedAndAttachmentFields(DataTable sampleData, SPFieldCollection fields, out Dictionary<DataRelation, SPField> multiValuedFields, out DataRelation attachmentsRelation)
	{
		DataRelationCollection childRelations = sampleData.ChildRelations;
		multiValuedFields = new Dictionary<DataRelation, SPField>(childRelations.Count);
		attachmentsRelation = null;
		foreach (DataRelation item in childRelations)
		{
			DataTable childTable = item.ChildTable;
			DataColumnCollection columns = childTable.Columns;
			if (columns.Contains("Value"))
			{
				SPField value = fields[childTable.TableName];
				multiValuedFields.Add(item, value);
				continue;
			}
			if (columns.Contains("FileName") && columns.Contains("FileData"))
			{
				if (attachmentsRelation == null)
				{
					attachmentsRelation = item;
					continue;
				}
				ULS.SendTraceTag(1664117369u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.AddSampleData: Multiple attachment columns found for table '{0}'.", sampleData.TableName);
				throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
			}
			ULS.SendTraceTag(1664117370u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.AddSampleData: Found complex data that does not correspond to any multivalued field or Attachments column. Table: '{0}', Field: '{1}'", sampleData.TableName, childTable.TableName);
			throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
		}
	}

	private static void ProcessDataTableColumns(DataTable sampleData, SPFieldCollection fields, out Dictionary<DataColumn, SPFieldType> columnTypes, out DataColumn idColumn, out int fieldValueCount)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		columnTypes = new Dictionary<DataColumn, SPFieldType>(((SPBaseCollection)fields).Count);
		idColumn = null;
		fieldValueCount = 0;
		foreach (DataColumn column in sampleData.Columns)
		{
			if (column.ColumnMapping != MappingType.Hidden)
			{
				SPField val;
				try
				{
					val = fields[column.ColumnName];
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1650735215u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "ApplicationCreator.AddSampleData: No column with display name '{0}' exists in table '{1}'.", column.ColumnName, fields.List.Title);
					throw;
				}
				string internalName = val.InternalName;
				if (string.Equals(internalName, "ID", StringComparison.Ordinal))
				{
					idColumn = column;
				}
				else
				{
					fieldValueCount++;
				}
				column.Caption = internalName;
				columnTypes[column] = val.Type;
			}
		}
	}

	private void PopulateUpdateWithScalarData(Table table, DataRow row, Dictionary<DataColumn, SPFieldType> columnTypes, DataColumn idColumn, Update update, List<FieldValue> fieldValues)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		DataTable sampleData = table.SampleData;
		foreach (DataColumn column in sampleData.Columns)
		{
			if (column.ColumnMapping == MappingType.Hidden)
			{
				continue;
			}
			object obj = row[column];
			if (column == idColumn)
			{
				update.Id = GetNonnegativeInt32FromObject(obj, table.HasChildTables);
				continue;
			}
			string value;
			if (!DBNull.Value.Equals(obj))
			{
				SPFieldType val = columnTypes[column];
				if ((int)val != 7)
				{
					if ((int)val == 11)
					{
						value = obj as string;
						if (!string.IsNullOrEmpty(value))
						{
							obj = ConvertToUrlValue(value);
						}
					}
				}
				else
				{
					obj = GetNonnegativeInt32FromObject(obj, negateReturnValue: true);
				}
			}
			value = Convert.ToString(obj, CultureInfo.InvariantCulture);
			fieldValues.Add(new FieldValue(column.Caption, value));
		}
	}

	private void PopulateUpdateWithMultiValuedData(DataRow row, Dictionary<DataRelation, SPField> multiValuedFields, List<FieldValue> fieldValues)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		foreach (KeyValuePair<DataRelation, SPField> multiValuedField in multiValuedFields)
		{
			DataRelation key = multiValuedField.Key;
			SPField value = multiValuedField.Value;
			if ((int)value.Type == 15)
			{
				SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue();
				DataRow[] childRows = row.GetChildRows(key);
				foreach (DataRow dataRow in childRows)
				{
					string text = Convert.ToString(dataRow["Value"], CultureInfo.InvariantCulture);
					val.Add(text);
				}
				FieldValue item = new FieldValue(value.InternalName, ((object)val).ToString());
				fieldValues.Add(item);
				continue;
			}
			SPFieldLookupValueCollection val2 = new SPFieldLookupValueCollection();
			DataRow[] childRows2 = row.GetChildRows(key);
			foreach (DataRow dataRow2 in childRows2)
			{
				int nonnegativeInt32FromObject = GetNonnegativeInt32FromObject(dataRow2["Value"], negateReturnValue: true);
				string text2 = Convert.ToString(nonnegativeInt32FromObject, CultureInfo.InvariantCulture);
				((List<SPFieldLookupValue>)(object)val2).Add(new SPFieldLookupValue(text2));
			}
			FieldValue item2 = new FieldValue(value.InternalName, ((object)val2).ToString());
			fieldValues.Add(item2);
		}
	}

	private void PopulateUpdateWithAttachments(DataRow row, DataRelation relation, Update update)
	{
		if (relation == null)
		{
			return;
		}
		DataRow[] childRows = row.GetChildRows(relation);
		int num = childRows.Length;
		if (num == 0)
		{
			return;
		}
		Attachment[] array = (update.Attachments = new Attachment[num]);
		for (int i = 0; i < num; i++)
		{
			DataRow dataRow = childRows[i];
			byte[] array3 = (byte[])dataRow["FileData"];
			int num2 = 12 + 2 * BitConverter.ToInt32(array3, 8);
			int num3 = array3.Length - num2;
			if (num2 < 12 || num3 <= 0)
			{
				ULS.SendTraceTag(1647408183u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.AddSampleData: Bad attachment header: startIndex = {0}, dataSize = {1}", num2, num3);
				throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
			}
			byte[] array4 = new byte[num3];
			Array.Copy(array3, num2, array4, 0, num3);
			array[i] = new Attachment((string)dataRow["FileName"], array4);
		}
	}

	private void LogSampleDataFailures(Update[] results)
	{
		Dictionary<string, int> dictionary = null;
		foreach (Update update in results)
		{
			if (update.ErrorCode != 0)
			{
				string listName = update.ListName;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, int>(m_template.Tables.Count);
				}
				if (dictionary.TryGetValue(listName, out var value))
				{
					dictionary[listName] = value + 1;
				}
				else
				{
					dictionary.Add(listName, 1);
				}
				ULS.SendTraceTag(1664644150u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "ApplicationCreator.LogSampleDataFailures: List='{0}', ClientId='{1}', ErrorCode='{2}', ErrorMessage='{3}'", listName, update.Id, update.ErrorCode, update.ErrorMessage);
			}
		}
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			string title = m_web.Lists[new Guid(item.Key)].Title;
			int value2 = item.Value;
			LoggingTable.LogEvent(m_web, LoggingCategory.Data, AccessServerObjectType.Entity, title, StringManager.StringId.TemplateSampleDataError, value2);
		}
	}

	private int GetNonnegativeInt32FromObject(object obj, bool negateReturnValue)
	{
		try
		{
			int num = (int)obj;
			if (num >= 0)
			{
				return negateReturnValue ? (-num) : num;
			}
			ULS.SendTraceTag(1664709733u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.GetNonnegativeInt32FromObject: Negative ID value found: {0}", num);
		}
		catch (InvalidCastException)
		{
			ULS.SendTraceTag(1664709734u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "ApplicationCreator.GetNonnegativeInt32FromObject: Non-integral value: {0}", obj);
		}
		throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, m_templateName);
	}
}
