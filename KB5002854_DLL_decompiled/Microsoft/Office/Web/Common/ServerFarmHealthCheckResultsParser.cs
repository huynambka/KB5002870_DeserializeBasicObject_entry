using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public static class ServerFarmHealthCheckResultsParser
{
	public static List<ServerFarmHealthResult> GetHealthResults()
	{
		string value = Config.GetValue("ServerFarmHealthResultsFilePath", string.Empty);
		if (string.IsNullOrWhiteSpace(value))
		{
			Log.TraceTag(23078293u, (LogCategory)662, Log.Level.Warning, "Setting ServerFarmHealthResultsFilePath returned a null or empty string");
			return null;
		}
		Log.TraceTag(23078294u, (LogCategory)662, Log.Level.Info, "Reading server farm health results from file [{0}]", value);
		List<ServerFarmHealthResult> list = new List<ServerFarmHealthResult>();
		using FileStream fileStream = ReadFileWithRetries(value);
		if (fileStream == null)
		{
			return null;
		}
		string[] delimiters = new string[1] { "," };
		string[] healthCheckResultsFileFields = ServerFarmHealthChecker.HealthCheckResultsFileFields;
		try
		{
			using CsvParser csvParser = new CsvParser(fileStream, containsHeader: true, healthCheckResultsFileFields, delimiters);
			while (!csvParser.EndOfData)
			{
				ServerFarmHealthResult serverFarmHealthResult = ParseCsvData(csvParser);
				if (serverFarmHealthResult != null)
				{
					list.Add(serverFarmHealthResult);
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			Log.TraceTag(23078295u, (LogCategory)662, Log.Level.Warning, "Could not successfully parse data in [{0}]. Exception [{1}]", value, ex);
			return null;
		}
	}

	private static ServerFarmHealthResult ParseCsvData(ICsvParser csvParser)
	{
		CsvRowEntry csvRowEntry = csvParser.ReadNext();
		if (csvRowEntry == null)
		{
			return null;
		}
		if (csvRowEntry[0].StartsWith("#"))
		{
			return null;
		}
		try
		{
			return new ServerFarmHealthResult
			{
				ServiceType = OfficeServiceType.GetServiceTypeByName(csvRowEntry["Service"]),
				CountOfHealtyMachines = int.Parse(csvRowEntry["HealthyMachineCount"]),
				CountOfMachines = int.Parse(csvRowEntry["TotalMachineCount"]),
				HasMachineMissing = bool.Parse(csvRowEntry["HasMachineMissing"])
			};
		}
		catch (Exception ex)
		{
			Log.TraceTag(23078296u, (LogCategory)662, Log.Level.Warning, "Could not parse Server farm health result in csv parser. csvRow = [{0}]. Exception [{1}]", csvRowEntry.PrintRow(), ex);
		}
		return null;
	}

	private static FileStream ReadFileWithRetries(string filePath)
	{
		int num = 0;
		checked
		{
			do
			{
				try
				{
					return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				}
				catch (IOException ex)
				{
					Log.TraceTag(23078297u, (LogCategory)689, Log.Level.Warning, "IOException while reading the file [{0}]. Exception: [{1}]", filePath, ex);
				}
				catch (Exception ex2)
				{
					if (ex2.IsFatal())
					{
						throw;
					}
					Log.TraceTag(23078298u, (LogCategory)689, Log.Level.Warning, "Exception while reading the file [{0}]. Exception: [{1}]", filePath, ex2);
				}
				num++;
				Log.TraceTag(23078299u, (LogCategory)689, Log.Level.Info, "Failed to read file [{0}] on attempt [{1}]. Retrying.", filePath, num);
				Thread.Sleep(num * 1000);
			}
			while (num <= 3);
			Log.TraceTag(23078300u, (LogCategory)689, Log.Level.Error, "Failed to read file [{0}] after [{1}] attempts. Giving up.", filePath, num - 1);
			return null;
		}
	}
}
