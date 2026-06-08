using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal static class ProtocolUpgradeActions
{
	private delegate string UpdateObjectHandler(int id, int parentId, string objString);

	private static readonly ProtocolUpgradeAction[] s_protocolUpgradeActions = new ProtocolUpgradeAction[9]
	{
		ProtocolUpgradeAction.CreateAction(new Version(15, 0, 19, 97), parkingVersion: false, Fail),
		ProtocolUpgradeAction.CreateAction(new Version(15, 0, 19, 98), parkingVersion: true, UpgradeProtocolToVersion15_0_19_98),
		ProtocolUpgradeAction.CreateAction(new Version(15, 0, 19, 99), parkingVersion: false, UpgradeProtocolToVersion15_0_19_99),
		ProtocolUpgradeAction.CreateAction(new Version(15, 0, 20, 0), parkingVersion: false, DoNothing),
		ProtocolUpgradeAction.CreateClientCompatibleAction(new Version(15, 0, 21, 0), parkingVersion: false, UpgradeProtocolToVersion15_0_21_0),
		ProtocolUpgradeAction.CreateClientCompatibleAction(new Version(15, 0, 22, 0), parkingVersion: false, DoNothing),
		ProtocolUpgradeAction.CreateClientCompatibleAction(new Version(15, 0, 23, 0), parkingVersion: false, UpgradeProtocolToVersion15_0_23_0),
		ProtocolUpgradeAction.CreateClientCompatibleAction(new Version(15, 0, 24, 0), parkingVersion: false, UpgradeProtocolToVersion15_0_24_0),
		ProtocolUpgradeAction.CreateClientCompatibleAction(new Version(15, 0, 25, 0), parkingVersion: false, UpgradeProtocolToVersion15_0_25_0)
	};

	public static ProtocolUpgradeAction[] List => s_protocolUpgradeActions;

	public static void Fail(SecureSqlCommand command)
	{
		ULS.SendTraceTag(6681551u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "The application's protocol version is too old for us to know how to upgrade it.");
		throw new VersioningException(AccessServerMessageId.UnrecognizedVersion);
	}

	private static void DoNothing(SecureSqlCommand command)
	{
	}

	private static void UpgradeProtocolToVersion15_0_19_98(SecureSqlCommand command)
	{
		UpdateAllObjectsOfType(command, AccessObjectType.Query, delegate(XElement query)
		{
			XNode lastNode = query.LastNode;
			if (lastNode is XComment)
			{
				lastNode.Remove();
			}
		});
	}

	private static void UpgradeProtocolToVersion15_0_19_99(SecureSqlCommand command)
	{
		UpdateAllObjectsOfType(command, AccessObjectType.Query, delegate(XElement query)
		{
			XNode firstNode = query.FirstNode;
			if (firstNode is XComment)
			{
				firstNode.Remove();
			}
		});
	}

	private static void UpgradeProtocolToVersion15_0_21_0(SecureSqlCommand command)
	{
		Regex HeightRegex = new Regex("height\\s*:\\s*(\\d+)\\s*(?:px)?\\s*;", RegexOptions.IgnoreCase);
		UpdateAllObjectsOfType(command, AccessObjectType.Form, delegate(XElement formDefinition)
		{
			XNamespace xNamespace = formDefinition.Name.Namespace;
			IEnumerable<XElement> enumerable = formDefinition.Descendants(xNamespace + "div").Where(delegate(XElement div)
			{
				XAttribute xAttribute2 = div.Attribute("id");
				XAttribute xAttribute3 = div.Attribute("data-moa-type");
				bool flag = xAttribute2?.Value.Equals("acc_list_container", StringComparison.OrdinalIgnoreCase) ?? false;
				bool flag2 = xAttribute3?.Value.Equals("Access.List", StringComparison.OrdinalIgnoreCase) ?? false;
				return flag && flag2;
			});
			foreach (XElement item in enumerable)
			{
				XAttribute xAttribute = item.Attribute("style");
				if (xAttribute != null)
				{
					string value = xAttribute.Value;
					value = value.Trim();
					if (!value.EndsWith(";", StringComparison.OrdinalIgnoreCase))
					{
						value += ";";
					}
					Match match = HeightRegex.Match(value);
					if (match.Success)
					{
						string value2 = match.Groups[1].Value;
						if (int.TryParse(value2, out var result) && result < 120)
						{
							string replacement = string.Format(CultureInfo.InvariantCulture, "height: {0};", new object[1] { "120px" });
							value = Regex.Replace(value, "height\\s*:\\s*(\\d+)\\s*(?:px)?\\s*;", replacement, RegexOptions.IgnoreCase);
						}
					}
					item.SetAttributeValue("style", value);
				}
			}
		});
	}

	private static void UpgradeProtocolToVersion15_0_23_0(SecureSqlCommand command)
	{
		AccessObjectType[] array = new AccessObjectType[3]
		{
			AccessObjectType.EmbeddedExpression,
			AccessObjectType.UIMacro,
			AccessObjectType.Form
		};
		foreach (AccessObjectType objectType in array)
		{
			UpdateAllObjectsOfTypeCore(command, objectType, (int id, int parentId, string content) => content.Replace("Access.Functions.UserLoginName()", "Access.Functions.Deprecated('UserLoginName')"));
		}
	}

	private static void UpgradeProtocolToVersion15_0_24_0(SecureSqlCommand command)
	{
		Dictionary<int, string> embeddedExpressionJSDictionary = new Dictionary<int, string>();
		UpdateAllObjectsOfTypeCore(command, AccessObjectType.EmbeddedExpression, delegate(int id, int parentId, string embeddedObjectJS)
		{
			embeddedExpressionJSDictionary[parentId] = embeddedObjectJS;
			return embeddedObjectJS;
		});
		UpdateAllObjectsOfTypeCore(command, AccessObjectType.Form, delegate(int id, int parentId, string content)
		{
			if (!embeddedExpressionJSDictionary.ContainsKey(id))
			{
				return content;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlUtilities.CreateXmlReader(null, content, validate: false))
			{
				xmlDocument.Load(reader);
			}
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("script");
			for (int i = 0; i < elementsByTagName.Count; i++)
			{
				XmlNode xmlNode = elementsByTagName[i];
				if (xmlNode.Attributes != null)
				{
					XmlAttribute xmlAttribute = xmlNode.Attributes["id"];
					if (xmlAttribute != null && xmlAttribute.Value == "expressionscripts")
					{
						xmlNode.InnerXml = "/*<![CDATA[*/ " + embeddedExpressionJSDictionary[id] + " /*]]>*/";
					}
				}
			}
			return xmlDocument.InnerXml;
		});
	}

	private static void UpgradeProtocolToVersion15_0_25_0(SecureSqlCommand command)
	{
	}

	private static void UpdateAllObjectsOfType(SecureSqlCommand command, AccessObjectType objectType, Action<XElement> action)
	{
		UpdateAllObjectsOfTypeCore(command, objectType, delegate(int id, int parentId, string content)
		{
			XElement xElement = XElement.Parse(content);
			action(xElement);
			return xElement.ToString(SaveOptions.DisableFormatting);
		});
	}

	private static void UpdateAllObjectsOfTypeCore(SecureSqlCommand command, AccessObjectType objectType, UpdateObjectHandler action)
	{
		Tuple<int, string> objectTypeNumberAndDescription = AccessObject.GetObjectTypeNumberAndDescription(objectType);
		command.CommandText = SqlString.Format("SELECT [ID], [ObjectName], [Definition], [Contents], [ParentId] FROM [AccessSystem].[ObjectSelect] WHERE [ObjectTypeNumber] = {0}", SqlString.Value(objectTypeNumberAndDescription.Item1.ToString(CultureInfo.InvariantCulture)));
		if (!string.IsNullOrEmpty(objectTypeNumberAndDescription.Item2))
		{
			command.CommandText += SqlString.Format(" AND [TypeDescription] = {0}", SqlString.Value(objectTypeNumberAndDescription.Item2));
		}
		using SecureSqlDataAdapter secureSqlDataAdapter = new SecureSqlDataAdapter();
		using DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		secureSqlDataAdapter.SelectCommand = command;
		secureSqlDataAdapter.FillLogged(dataSet);
		DataTable dataTable = dataSet.Tables[0];
		bool flag = false;
		switch (objectType)
		{
		case AccessObjectType.Form:
		case AccessObjectType.UIMacro:
		case AccessObjectType.EmbeddedExpression:
			flag = true;
			break;
		}
		foreach (DataRow row in dataTable.Rows)
		{
			try
			{
				int id = (int)row["ID"];
				int parentId = -1;
				if (row["ParentId"] is int)
				{
					parentId = (int)row["ParentId"];
				}
				if (flag)
				{
					if (row["Contents"] is byte[] bytes)
					{
						UTF8Encoding uTF8Encoding = new UTF8Encoding();
						string s = action(id, parentId, uTF8Encoding.GetString(bytes));
						row["Contents"] = uTF8Encoding.GetBytes(s);
					}
				}
				else
				{
					row["Definition"] = action(id, parentId, row["Definition"].ToString());
				}
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(2169052u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "An XMLException was caught while parsing a database object during upgrade. Object ID = {0}. Object Type = {1}. Message = '{2}'.", row["ID"], objectType.ToString(), ex.Message);
				throw;
			}
		}
		command.Parameters.Clear();
		command.Parameters.Add("@ID", SqlDbType.Int, 0, "ID");
		if (flag)
		{
			command.CommandText = SqlString.Constant("UPDATE [AccessSystem].[ObjectStorage] SET [Contents] = @Contents WHERE [ObjectID] = @ID");
			command.Parameters.Add("@Contents", SqlDbType.VarBinary, -1, "Contents");
		}
		else
		{
			command.CommandText = SqlString.Constant("UPDATE [AccessSystem].[Objects] SET [Definition] = @Definition WHERE [ID] = @ID");
			command.Parameters.Add("@Definition", SqlDbType.NVarChar, -1, "Definition");
		}
		secureSqlDataAdapter.UpdateCommand = command;
		secureSqlDataAdapter.Update(dataTable);
		command.Parameters.Clear();
	}

	private static void UpdateAllColumnProperties(SecureSqlCommand command, Action<XElement> action)
	{
		Tuple<int, string> objectTypeNumberAndDescription = AccessObject.GetObjectTypeNumberAndDescription(AccessObjectType.Table);
		command.CommandText = SqlString.Format("SELECT [ID], [ObjectName] FROM [AccessSystem].[ObjectSelect] WHERE [ObjectTypeNumber] = {0}", SqlString.Value(objectTypeNumberAndDescription.Item1.ToString(CultureInfo.InvariantCulture)));
		if (!string.IsNullOrEmpty(objectTypeNumberAndDescription.Item2))
		{
			command.CommandText += SqlString.Format(" AND [TypeDescription] = {0}", SqlString.Value(objectTypeNumberAndDescription.Item2));
		}
		using SecureSqlDataAdapter secureSqlDataAdapter = new SecureSqlDataAdapter();
		using DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		secureSqlDataAdapter.SelectCommand = command;
		secureSqlDataAdapter.FillLogged(dataSet);
		DataTable dataTable = dataSet.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			command.CommandType = CommandType.StoredProcedure;
			command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "GetObjectSchema");
			command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = row["objectName"].ToString();
			command.Parameters.Add("@typeDescription", SqlDbType.NVarChar, 2).Direction = ParameterDirection.Output;
			command.Parameters.Add("@orderBy", SqlDbType.NVarChar, -1).Direction = ParameterDirection.Output;
			using SecureSqlDataAdapter secureSqlDataAdapter2 = new SecureSqlDataAdapter();
			using DataSet dataSet2 = new DataSet();
			dataSet2.Locale = CultureInfo.InvariantCulture;
			secureSqlDataAdapter2.SelectCommand = command;
			secureSqlDataAdapter2.FillLogged(dataSet2);
			command.Parameters.Clear();
			foreach (DataRow row2 in dataSet2.Tables[1].Rows)
			{
				string text = row2["AccessProperties"].ToString();
				if (!string.IsNullOrEmpty(text))
				{
					XElement xElement = XElement.Parse(text);
					action(xElement);
					string text2 = xElement.ToString(SaveOptions.DisableFormatting);
					if (text != text2)
					{
						command.CommandType = CommandType.StoredProcedure;
						command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ColumnPropertiesUpdate");
						command.Parameters.Add("@objectId", SqlDbType.Int).Value = row["ID"];
						command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = row["ObjectName"].ToString();
						command.Parameters.Add("@columnName", SqlDbType.NVarChar, 128).Value = row2["Name"].ToString();
						command.Parameters.Add("@properties", SqlDbType.NVarChar, -1).Value = text2;
						command.Parameters.Add("@extendedAttributes", SqlDbType.NVarChar, -1).Value = DBNull.Value;
						command.ExecuteNonQueryLogged();
						command.Parameters.Clear();
					}
				}
			}
		}
	}
}
