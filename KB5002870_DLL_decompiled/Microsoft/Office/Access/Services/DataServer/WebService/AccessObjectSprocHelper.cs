using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.WebService;

public static class AccessObjectSprocHelper
{
	private const string AttributeForType = "data-moa-type";

	private const string AttributeForFormType = "data-moa-formType";

	private const string AttributeForDisplayName = "data-moa-caption";

	private const string AttributeForVisiblity = "data-moa-visibility";

	private const string AttributeForId = "data-moa-id";

	private const string AttributeForOnStartMacro = "data-moa-onload";

	private const string AttributeForFormSource = "sourcetype";

	private const string HiddenAttribute = "hidden";

	private const string ShownAttribute = "show";

	private const string AlchemyFormAttribute = "alchemy";

	private const string AccessFormAttribute = "access";

	private const string DivElement = "div";

	private const string NavBarSettingsIDAttribute = "NavigationBarSettings";

	private const string DataSourceInfoTypeAttribute = "access.datasourceinfo";

	private const string FormInfoTypeAttribute = "access.forminfo";

	internal static SqlString GetCommandTextToLoadObjectDefinition(string objectId, int objectType, string parentId)
	{
		return SqlString.Format("SELECT [Definition] FROM {0} WHERE [ObjectName] IN ({1}) AND [ObjectTypeNumber] = {2} AND [ParentId] = {3}", SqlString.QualifiedIdentifier("AccessSystem", "Objects"), SqlString.Value(objectId), SqlString.Value(objectType.ToString(CultureInfo.InvariantCulture)), SqlString.Value(parentId));
	}

	internal static string GetObjectDefinitionByIDAndTypeNumber(SqlCommandScope scope, string objectId, int objectType, string parentId)
	{
		string result = null;
		using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = GetCommandTextToLoadObjectDefinition(objectId, objectType, parentId);
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged(scope);
		while (sqlDataReader.Read())
		{
			result = sqlDataReader.GetString(0);
		}
		return result;
	}

	internal static SqlString GetCommandTextForOfficeAppSettingsUpdate()
	{
		return SqlString.QualifiedIdentifier("AccessSystem", "OfficeAppSettingsUpdate");
	}

	internal static void ExecuteOfficeAppSettingsUpdate(SqlCommandScope scope, string officeAppId, string officeAppSettings, int parentId)
	{
		using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.CommandText = GetCommandTextForOfficeAppSettingsUpdate();
		secureSqlCommand.Parameters.AddWithValue("@officeAppId", officeAppId);
		secureSqlCommand.Parameters.AddWithValue("@newDefinition", officeAppSettings);
		secureSqlCommand.Parameters.AddWithValue("@parentId", parentId);
		secureSqlCommand.Parameters.Add("@createdBy", SqlDbType.NVarChar, 255).Value = ContextScope.Current.User.Name;
		secureSqlCommand.Parameters.Add("@description", SqlDbType.NVarChar, 350).Value = DBNull.Value;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("ObjectName", typeof(string));
		dataTable.Columns.Add("ObjectType", typeof(int));
		SqlParameter sqlParameter = secureSqlCommand.Parameters.AddWithValue("supportingObjects", dataTable.CreateDataReader());
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "AccessSystem.ObjectNameList";
		secureSqlCommand.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
		secureSqlCommand.ExecuteNonQueryLogged(scope);
	}

	internal static SqlString GetCommandTextToFindObjectByNameAndType(string objectName, AccessObjectType objectType)
	{
		Tuple<int, string> objectTypeNumberAndDescription = AccessObject.GetObjectTypeNumberAndDescription(objectType);
		SqlString sqlString = (string.IsNullOrEmpty(objectTypeNumberAndDescription.Item2) ? SqlString.Empty : SqlString.Format(" AND [TypeDescription] = {0}", SqlString.Value(objectTypeNumberAndDescription.Item2)));
		return SqlString.Format("SELECT [ObjectName], [ID] FROM [AccessSystem].[ObjectSelect] WHERE ObjectName = {0} AND [ObjectTypeNumber] = {1} {2}", SqlString.Value(objectName), SqlString.Value(objectTypeNumberAndDescription.Item1.ToString(CultureInfo.InvariantCulture)), sqlString);
	}

	internal static Dictionary<string, int> FindObjectByIDAndType(SqlCommandScope scope, string objectName, AccessObjectType accessObjectType)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(SqlIdentifierComparer.Comparer);
		using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = GetCommandTextToFindObjectByNameAndType(objectName, accessObjectType);
		using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GenerateObjectName"))
		{
			using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged(CommandBehavior.SingleResult);
			while (sqlDataReader.Read())
			{
				dictionary.Add((string)sqlDataReader["ObjectName"], (int)sqlDataReader["ID"]);
			}
			return dictionary;
		}
	}

	internal static int GetNumberOfActiveApprovals(SecureSqlCommand command, string tableName)
	{
		int num = 0;
		using (command)
		{
			command.CommandType = CommandType.Text;
			command.CommandText = SqlString.Format("IF object_id('[Access].{0}') is not null SELECT COUNT(*) FROM [Access].{0} WHERE Stage != 'Complete' AND Stage != 'Request' ELSE SELECT 0", SqlString.Identifier(tableName));
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetNumberOfActiveApprovals");
			monitoredScopeToLogResponseData.AppendNote(command);
			return (int)command.ExecuteScalar();
		}
	}

	internal static void InsertExternalDataSource(ApplicationCommandScope commandScope, string sourceName, Uri sourceUri, string sourceType)
	{
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "InsertExternalDataSource");
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandType = CommandType.StoredProcedure;
				secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "InsertExternalDataSource");
				secureSqlCommand.Parameters.Add("@SourceName", SqlDbType.NVarChar, 255).Value = sourceName;
				secureSqlCommand.Parameters.Add("@SourceUri", SqlDbType.NVarChar, -1).Value = sourceUri.ToString();
				secureSqlCommand.Parameters.Add("@SourceType", SqlDbType.NVarChar, 255).Value = sourceType;
				monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
				secureSqlCommand.ExecuteNonQueryLogged(commandScope);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException errorDetails)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(errorDetails);
				throw;
			}
			catch (SqlException ex)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				sqlTransaction.Rollback();
				ULS.SendExceptionTag(7399518u, ULSCat.msoulscat_ACCSRV_Design, ex, "InsertExternalDataSourcee: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
	}

	internal static XmlNode SerializeNavBarSettings(NavBarSettings navBarSettings)
	{
		if (navBarSettings == null || navBarSettings.DataSourceInfos == null)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = (XmlElement)xmlDocument.AppendChild(xmlDocument.CreateElement("div"));
		xmlElement.SetAttribute("data-moa-id", "NavigationBarSettings");
		DataSourceInfo[] dataSourceInfos = navBarSettings.DataSourceInfos;
		foreach (DataSourceInfo dataSourceInfo in dataSourceInfos)
		{
			XmlElement xmlElement2 = xmlDocument.CreateElement("div");
			xmlElement2.SetAttribute("data-moa-id", dataSourceInfo.InternalName);
			xmlElement2.SetAttribute("data-moa-caption", dataSourceInfo.DisplayName);
			xmlElement2.SetAttribute("data-moa-type", "access.datasourceinfo");
			xmlElement2.SetAttribute("data-moa-visibility", dataSourceInfo.Hidden ? "hidden" : "show");
			xmlElement2.GetAttribute("data-moa-onload", navBarSettings.HasOnStartMacro.ToString());
			xmlElement.AppendChild(xmlElement2);
			if (dataSourceInfo.Forms != null)
			{
				FormInfo[] forms = dataSourceInfo.Forms;
				foreach (FormInfo formInfo in forms)
				{
					XmlElement xmlElement3 = xmlDocument.CreateElement("div");
					xmlElement3.SetAttribute("data-moa-id", formInfo.Name);
					xmlElement3.SetAttribute("data-moa-type", "access.forminfo");
					xmlElement3.SetAttribute("data-moa-formType", string.Concat(formInfo.FormType));
					xmlElement3.SetAttribute("data-moa-caption", formInfo.DisplayName);
					xmlElement3.SetAttribute("data-moa-visibility", formInfo.Hidden ? "hidden" : "show");
					xmlElement3.SetAttribute("sourcetype", formInfo.IsAlchemyForm ? "alchemy" : "access");
					xmlElement2.AppendChild(xmlElement3);
				}
			}
		}
		return xmlElement;
	}

	internal static void ParseNavBarSettings(string tempNavBarSettings, out List<DataSourceInfo> infos, out bool hasOnStartMacro)
	{
		XElement xElement = XmlUtilities.ParseWithoutValidation(tempNavBarSettings);
		infos = new List<DataSourceInfo>();
		hasOnStartMacro = false;
		if (xElement == null)
		{
			return;
		}
		XAttribute xAttribute = xElement.Attribute("data-moa-onload");
		hasOnStartMacro = xAttribute != null && bool.Parse(xAttribute.Value);
		foreach (XElement item in xElement.Elements("div"))
		{
			DataSourceInfo dataSourceInfo = new DataSourceInfo();
			dataSourceInfo.InternalName = item.Attribute("data-moa-id").Value;
			dataSourceInfo.DisplayName = item.Attribute("data-moa-caption").Value;
			dataSourceInfo.Hidden = item.Attribute("data-moa-visibility").Value == "hidden";
			List<FormInfo> list = new List<FormInfo>();
			foreach (XElement item2 in item.Elements("div"))
			{
				FormInfo formInfo = new FormInfo();
				formInfo.Name = item2.Attribute("data-moa-id").Value;
				formInfo.DisplayName = item2.Attribute("data-moa-caption").Value;
				formInfo.Hidden = item2.Attribute("data-moa-visibility").Value == "hidden";
				formInfo.FormType = int.Parse(item2.Attribute("data-moa-formType").Value, CultureInfo.InvariantCulture);
				XAttribute xAttribute2 = item2.Attribute("sourcetype");
				formInfo.IsAlchemyForm = xAttribute2 == null || xAttribute2.Value == "alchemy";
				list.Add(formInfo);
			}
			dataSourceInfo.Forms = list.ToArray();
			infos.Add(dataSourceInfo);
		}
	}

	public static void ParseOfficeAppSettings(string officeAppSettings, AppsForOfficeSettings appsForOfficeSettings)
	{
		if (appsForOfficeSettings == null)
		{
			return;
		}
		XElement xElement = XmlUtilities.ParseWithoutValidation(officeAppSettings);
		if (xElement == null)
		{
			return;
		}
		XName elementName = XName.Get("Binding", xElement.Name.NamespaceName);
		IEnumerable<XElement> elementsWithName = XmlUtilities.GetElementsWithName(xElement, elementName);
		if (elementsWithName.Count() > 0)
		{
			string[][] array = new string[elementsWithName.Count()][];
			int num = 0;
			foreach (XElement item in elementsWithName)
			{
				List<string> list = new List<string>();
				XAttribute xAttribute = item.Attribute("Name");
				XAttribute xAttribute2 = item.Attribute("Type");
				XAttribute xAttribute3 = item.Attribute("Object");
				XName descendentName = XName.Get("ColumnName", xElement.Name.NamespaceName);
				if (xAttribute != null && xAttribute.Value != null)
				{
					list.Add(xAttribute.Value.ToString());
					list.Add((xAttribute2 != null && xAttribute2.Value != null) ? xAttribute2.Value.ToString() : string.Empty);
					list.Add((xAttribute3 != null && xAttribute3.Value != null) ? xAttribute3.Value.ToString() : string.Empty);
					list.AddRange(ParseColumnHeaders(item, descendentName).ToArray());
					array[num] = list.ToArray();
					num++;
				}
			}
			appsForOfficeSettings.Bindings = array;
		}
		XName elementName2 = xElement.Name.Namespace + "CustomSetting";
		IEnumerable<XElement> elementsWithName2 = XmlUtilities.GetElementsWithName(xElement, elementName2);
		if (elementsWithName2.Count() <= 0)
		{
			return;
		}
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		foreach (XElement item2 in elementsWithName2)
		{
			string text = (string)item2.Attribute("Name");
			string text2 = (string)item2.Attribute("Value");
			if (text != null && text2 != null)
			{
				list2.Add(text);
				list3.Add(text2);
			}
		}
		appsForOfficeSettings.PropertyKeys = list2.ToArray();
		appsForOfficeSettings.PropertyValues = list3.ToArray();
	}

	public static string SerializeAppsForOfficesettings(AppsForOfficeSettings appsForOfficeSettings)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		if (appsForOfficeSettings != null)
		{
			xmlTextWriter.WriteStartElement("AppForOffice");
			if (appsForOfficeSettings.Bindings != null)
			{
				string[][] bindings = appsForOfficeSettings.Bindings;
				foreach (string[] array in bindings)
				{
					xmlTextWriter.WriteStartElement("Binding");
					xmlTextWriter.WriteAttributeString("Name", array[0]);
					xmlTextWriter.WriteAttributeString("Type", array[1]);
					xmlTextWriter.WriteAttributeString("Object", array[2]);
					if (array.Length > 3)
					{
						xmlTextWriter.WriteStartElement("ColumnNames");
						for (int j = 3; j < array.Length; j++)
						{
							xmlTextWriter.WriteStartElement("ColumnName");
							xmlTextWriter.WriteString(array[j]);
							xmlTextWriter.WriteEndElement();
						}
						xmlTextWriter.WriteEndElement();
					}
					xmlTextWriter.WriteEndElement();
				}
			}
			if (appsForOfficeSettings.PropertyKeys != null && appsForOfficeSettings.PropertyValues != null)
			{
				xmlTextWriter.WriteStartElement("CustomSettings");
				for (int k = 0; k < appsForOfficeSettings.PropertyKeys.Length; k++)
				{
					xmlTextWriter.WriteStartElement("CustomSetting");
					xmlTextWriter.WriteAttributeString("Name", appsForOfficeSettings.PropertyKeys[k]);
					xmlTextWriter.WriteAttributeString("Value", appsForOfficeSettings.PropertyValues[k]);
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
			}
			xmlTextWriter.WriteEndElement();
		}
		return stringWriter.ToString();
	}

	private static List<string> ParseColumnHeaders(XElement rootNode, XName descendentName)
	{
		List<string> list = new List<string>();
		if (rootNode != null && descendentName != null)
		{
			IEnumerable<XElement> enumerable = from node in rootNode.Descendants(descendentName)
				where null != node.Value
				select node;
			foreach (XElement item in enumerable)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}
}
