using System;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal class AccessObjectFactory
{
	internal static AccessObject CreateAccessObject(string name, AccessObjectType type, XmlNode definitionNode, int? parentId)
	{
		ValidateObjectName(name, type);
		AccessObject accessObject = CreateAccessObject(type);
		accessObject.Name = name;
		accessObject.Definition = definitionNode.OuterXml;
		accessObject.ParentId = parentId;
		ValidateObject(accessObject);
		return accessObject;
	}

	internal static void ValidateObjectName(string name, AccessObjectType type)
	{
		if (DataMacro.IsOnDeployMacro(name) && type != AccessObjectType.DataMacro)
		{
			ULS.SendTraceTag(4470365u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessObjectFactory.CreateAccessObject: The name 'Access_OnDeploy' is reserved OnDeploy Data Macro, cannot be used for other object type '{0}'.", type);
			throw new ApplicationDesignException(AccessServerMessageId.AccessRenameException_OnDeployNameTaken, name);
		}
	}

	internal static AccessObject CreateAccessObjectFromDataRow(DataRow row, SecureSqlCommand command = null, bool validateColumnsInTableCsdl = true)
	{
		try
		{
			int typeNumber = Convert.ToInt32(row["ObjectTypeNumber"], CultureInfo.InvariantCulture);
			SqlSourceType sqlSourceType = SqlUtil.GetSqlSourceType(row["TypeDescription"].ToString().Trim());
			AccessObjectType accessObjectType = AccessObject.GetAccessObjectType(typeNumber, sqlSourceType);
			AccessObject accessObject = CreateAccessObject(accessObjectType);
			accessObject.InitializePropertiesFromSqlDataRow(row);
			if (accessObject.ObjectType == AccessObjectType.Table)
			{
				Table table = accessObject as Table;
				CsdlCompiler csdlCompiler = new CsdlCompiler();
				if (validateColumnsInTableCsdl)
				{
					csdlCompiler.CompileTableFromDefinition(table, table.Definition, new ValidateTableCsdlForHydrate(), command);
				}
				else
				{
					csdlCompiler.CompileTableFromDefinition(table, table.Definition, new ValidateTableCsdlForNameFixup(), command);
				}
				if (table.Columns != null)
				{
					foreach (Column value in table.Columns.Values)
					{
						value.RequiredConstraintExist = TableHelper.IsRequiredColumnEnforcedThroughConstraintOnTable(table, value.Name);
					}
				}
			}
			ValidateObject(accessObject);
			return accessObject;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(128353u, ULSCat.msoulscat_ACCSRV_Publish, ex);
			throw;
		}
	}

	internal static void ValidateObject(AccessObject accessObject)
	{
		if ((accessObject.ObjectType == AccessObjectType.Table || accessObject.ObjectType == AccessObjectType.Form) && accessObject.ParentId.HasValue)
		{
			throw new ApplicationDesignException("Cannot assign parentId to a table or form object.");
		}
		if (!DesignUtilities.IsValidAxlName(accessObject.Name, accessObject.IsEmbedded))
		{
			throw new ApplicationDesignException(AccessServerMessageId.InvalidArgument, "Name");
		}
	}

	private static AccessObject CreateAccessObject(AccessObjectType type)
	{
		switch (type)
		{
		case AccessObjectType.Table:
			return new Table();
		case AccessObjectType.Query:
			return new Query();
		case AccessObjectType.DataMacro:
			return new DataMacro();
		case AccessObjectType.Form:
			return new Form();
		case AccessObjectType.UIMacro:
			return new UIMacro();
		case AccessObjectType.LinkedTable:
			return new LinkedTable();
		case AccessObjectType.EmbeddedExpression:
			return new EmbeddedExpression();
		case AccessObjectType.NavBarSettings:
			return new NavBarSettingsObject();
		default:
			ULS.SendTraceTag(2119829u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessObjectFactory.CreateAccessObject: AccessObjectType '{0}' cannot be created.", type);
			throw new NotImplementedException();
		}
	}
}
