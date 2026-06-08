using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal class PrjAdminResourceManager
{
	private const string resourceAssemblyName = "Microsoft.Office.Project.Server.Administration.Intl";

	private const string baseFileName = "PrjAdmin";

	private static ResourceManager resMan;

	static PrjAdminResourceManager()
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.Office.Project.Server.Administration.Intl";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		resMan = new ResourceManager("Microsoft.Office.Project.Server.Administration", Assembly.Load(assemblyName));
	}

	[ComVisible(false)]
	public static UnmanagedMemoryStream GetStream(string name)
	{
		return resMan.GetStream(name, CultureInfo.InvariantCulture);
	}

	[ComVisible(false)]
	public static UnmanagedMemoryStream GetStream(string name, CultureInfo culture)
	{
		return resMan.GetStream(name, culture);
	}

	public static string GetString(string name, ITextConvCultureProvider cultureProvider)
	{
		return resMan.GetString(name, cultureProvider.LanguageCulture);
	}

	public static string GetString(string name, CultureInfo culture)
	{
		return resMan.GetString(name, culture);
	}

	internal static string GetLocalizedString(string tokenName, params object[] parameters)
	{
		return string.Format(Utils.GetUserLocaleCulture(), resMan.GetString(tokenName, Utils.GetUserLanguageCulture()), parameters);
	}

	internal static void LocalizeColumns(DataTable table, ITextConvCultureProvider cultureProvider, params string[] columnNames)
	{
		LocalizeColumns(table, cultureProvider, acceptChanges: true, columnNames);
	}

	internal static void LocalizeColumns(DataTable table, ITextConvCultureProvider cultureProvider, bool acceptChanges, params string[] columnNames)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ResourceManager.LocalizeColumns", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			foreach (string columnName in columnNames)
			{
				VerifyColumnForLocalization(table, columnName);
			}
			foreach (DataRow row in table.Rows)
			{
				foreach (string columnName2 in columnNames)
				{
					if (row[columnName2] == DBNull.Value)
					{
						continue;
					}
					string text = (string)row[columnName2];
					if (text.StartsWith("$Resources:", StringComparison.InvariantCulture))
					{
						string localizedValueFromRes = GetLocalizedValueFromRes(text, cultureProvider);
						if (localizedValueFromRes != null)
						{
							row[columnName2] = localizedValueFromRes;
						}
					}
				}
			}
			if (acceptChanges)
			{
				table.AcceptChanges();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void TrimChanges(DataTable modifiedTable, DataTable originalTable, ITextConvCultureProvider cultureProvider, params string[] columnNames)
	{
		foreach (string columnName in columnNames)
		{
			VerifyColumnForLocalization(originalTable, columnName);
			VerifyColumnForLocalization(modifiedTable, columnName);
		}
		foreach (string columnName2 in columnNames)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (DataRow row in originalTable.Rows)
			{
				string text = row.Field<string>(columnName2);
				if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources:", StringComparison.InvariantCulture))
				{
					string localizedValueFromRes = GetLocalizedValueFromRes(text, cultureProvider);
					if (!string.IsNullOrEmpty(localizedValueFromRes) && !dictionary.ContainsKey(localizedValueFromRes))
					{
						dictionary.Add(localizedValueFromRes, text);
					}
				}
			}
			foreach (DataRow row2 in modifiedTable.Rows)
			{
				string text2 = row2.Field<string>(columnName2);
				if (!string.IsNullOrEmpty(text2) && dictionary.ContainsKey(text2))
				{
					row2[columnName2] = dictionary[text2];
				}
			}
		}
	}

	private static void VerifyColumnForLocalization(DataTable table, string columnName)
	{
		if (!table.Columns.Contains(columnName))
		{
			throw new ArgumentException("Column does not exist in provided datatable.", "columnName");
		}
		if (table.Columns[columnName].DataType != typeof(string))
		{
			throw new ArgumentException("Column exists, but does not contain string data.", "columnName");
		}
	}

	private static string GetLocalizedValueFromRes(string inputValue, ITextConvCultureProvider cultureProvider)
	{
		return GetString(inputValue.Replace("$Resources:", string.Empty).TrimEnd(';'), cultureProvider);
	}
}
