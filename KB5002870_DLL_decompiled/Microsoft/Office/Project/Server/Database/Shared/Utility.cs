using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.Database.Shared;

internal static class Utility
{
	private static string _sqlScriptPath;

	private static SPLanguageCollection langCol;

	private static readonly HashSet<string> s_builtInSqlTypes = new HashSet<string>
	{
		"uniqueidentifier", "int", "integer", "tinyint", "smallint", "bigint", "float", "bit", "ntext", "text",
		"datetime", "image", "decimal", "char", "varchar", "binary", "varbinary", "nchar", "nvarchar", "sql_variant"
	};

	internal static string GetSqlScriptPath()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_sqlScriptPath == null)
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
				{
					_sqlScriptPath = registryKey.GetValue("SqlPath") as string;
				}
				_sqlScriptPath = Path.Combine(_sqlScriptPath, "Project Server\\CORE");
			}
			return _sqlScriptPath;
		}
		catch (Exception ex)
		{
			string text = "Failed to retrieve sql path information from registry key";
			throw new SPUpgradeException(text, ex);
		}
	}

	internal static SPLanguageCollection GetInstalledLanguages()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		if (langCol == null)
		{
			SPGlobalAdmin val = new SPGlobalAdmin();
			try
			{
				langCol = val.InstalledLanguages;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		return langCol;
	}

	internal static string GetLocalizedUpgradeScript(int lcid, string section, string version)
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			string path = Path.Combine(GetSqlScriptPath(), lcid.ToString());
			path = Path.Combine(path, "LocalizedUpgrade.xml");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(File.OpenRead(path)))
			{
				xmlDocument.Load(reader);
			}
			string xpath = "/projectserverupgrade/" + section + "/upgrader[@version='" + version + "']";
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(xpath);
			foreach (XmlNode item in xmlNodeList)
			{
				foreach (XmlNode item2 in item)
				{
					if (item2.NodeType == XmlNodeType.CDATA)
					{
						stringBuilder.Append(item2.InnerText);
					}
				}
			}
			if (stringBuilder.Length != 0)
			{
				text = stringBuilder.ToString();
			}
			string text2 = text.Replace("]+]>", "]]>");
			return GenerateSqlLcidDeclaration(lcid) + text2;
		}
		catch (Exception ex)
		{
			string text3 = $"Failed to retrieve localized script for LCID: {lcid} section: {section} version: {version}";
			throw new SPUpgradeException(text3, ex);
		}
	}

	private static string GenerateSqlLcidDeclaration(int lcid)
	{
		return $"DECLARE @CURRENT_LCID int \nSET @CURRENT_LCID = {lcid} \n\n";
	}

	internal static string NormalizeWhiteSpaces(string s)
	{
		return Regex.Replace(s, "\\s+", " ");
	}

	internal static void GetNameParts(string databaseObjectName, out string schemaName, out string objectName)
	{
		schemaName = null;
		objectName = null;
		if (string.IsNullOrWhiteSpace(databaseObjectName))
		{
			throw new ArgumentNullException("databaseObjectName");
		}
		string[] array = databaseObjectName.Split('.');
		if (array.Length > 2)
		{
			ULS.SendTraceTag(4261279u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "B2B upgrade: database object name: {0}, name parts: {1}", databaseObjectName, string.Join(", ", array));
			throw new NotSupportedException("only schema name and object name supported");
		}
		if (array.Length == 2)
		{
			schemaName = array[0];
			objectName = array[1];
		}
		else if (array.Length == 1)
		{
			objectName = array[0];
		}
	}

	internal static bool IsBuiltInSqlType(string sqlType)
	{
		return s_builtInSqlTypes.Contains(sqlType.ToLowerInvariant());
	}

	internal static T GetCustomAttribute<T>(Type type) where T : Attribute
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		T val = (from attr in type.GetCustomAttributes(typeof(T), inherit: false)
			select attr as T into attr
			where attr != null
			select attr).FirstOrDefault();
		if (val == null)
		{
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Type '{0}' does not have the required [{1}] attribute defined", new object[2]
			{
				type.FullName,
				typeof(T).Name
			}));
		}
		return val;
	}
}
