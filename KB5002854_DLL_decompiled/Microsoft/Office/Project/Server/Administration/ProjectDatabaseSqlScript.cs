using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.Administration;

internal sealed class ProjectDatabaseSqlScript
{
	private const string ContentProvisioningScript = "contentdatabasecreate.sql";

	private const string ContentPopulationScript = "contentdatabasepopulate.sql";

	private const string ContentLocalizedDataScript = "contentdatabasemui.sql";

	private const string ContentProvisionBackCompatScript = "contentdatabasebackcompat.sql";

	private string _fullpath;

	public bool IsDDL { get; private set; }

	public string Name { get; private set; }

	public IEnumerable<string> Lines
	{
		get
		{
			using StreamReader reader = File.OpenText(_fullpath);
			while (!reader.EndOfStream)
			{
				yield return reader.ReadLine();
			}
		}
	}

	public static ProjectDatabaseSqlScript GetProvisioningScript()
	{
		return GetInstance("contentdatabasecreate.sql", isDDL: true);
	}

	public static ProjectDatabaseSqlScript GetPopulateScript()
	{
		return GetInstance("contentdatabasepopulate.sql", isDDL: false);
	}

	public static ProjectDatabaseSqlScript GetLocalizedDataScript()
	{
		return GetInstance("contentdatabasemui.sql", isDDL: false);
	}

	public static ProjectDatabaseSqlScript GetBackCompatProvisioningScript(DatabaseType dbType)
	{
		return GetInstance("contentdatabasebackcompat.sql", isDDL: true);
	}

	private static ProjectDatabaseSqlScript GetInstance(string scriptName, bool isDDL)
	{
		string text = (Path.IsPathRooted(scriptName) ? scriptName : Path.Combine(GetSqlInstallPath(), scriptName));
		if (!File.Exists(text))
		{
			throw new FileNotFoundException("Failed to find the Sql script file at " + text);
		}
		return new ProjectDatabaseSqlScript(text, isDDL);
	}

	private static string GetSqlInstallPath()
	{
		string text = string.Empty;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
		{
			text = registryKey.GetValue("SqlPath") as string;
			if (!string.IsNullOrWhiteSpace(text))
			{
				text = Path.Combine(text, "Project Server\\Core\\");
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("Could not get Project Server install path");
		}
		return text;
	}

	private ProjectDatabaseSqlScript(string fullpath, bool isDDL)
	{
		Name = Path.GetFileNameWithoutExtension(fullpath);
		_fullpath = fullpath;
		IsDDL = isDDL;
	}
}
