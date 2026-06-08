using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Host;

internal class ExcelServerHost
{
	private const string HostRegistryName = "AccessHost";

	private const string DefaultHostName = "MossHost";

	private const string DefaultHostAssembly = "Microsoft.Office.Access.Server";

	private const string HostBaseNamespace = "Microsoft.Office.Access.Server.Host";

	private const string HostAppSettingKey = "HostName";

	internal static readonly Guid SkipDomainValidation = Guid.Empty;

	private static IExcelServerHost s_excelServerHost = CreateHost();

	internal static IExcelServerHost Host => s_excelServerHost;

	internal static IExcelServerProxyHost ProxyHost
	{
		get
		{
			if (!(Host is IExcelServerProxyHost result))
			{
				throw new NotImplementedException("The host " + ((Host == null) ? "is null and" : ("'" + Host.GetType().Name + "'")) + " does not implement IExcelServerProxyHost.");
			}
			return result;
		}
	}

	internal static void SetHost(IExcelServerHost host)
	{
		s_excelServerHost = host;
	}

	private static IExcelServerHost CreateHost()
	{
		string text;
		try
		{
			ULS.SendTraceTag(5276707u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerHost.CreateHost: About to try and get the HostName from appSettings.");
			text = ConfigurationManager.AppSettings.Get("HostName");
			ULS.SendTraceTag(5276736u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: appSettings::{0} is set to {1}", "HostName", text);
		}
		catch (ConfigurationErrorsException ex)
		{
			ULS.SendTraceTag(5276737u, UlsInformation.CalculationServer, ULSTraceLevel.High, "ExcelServerHost.CreateHost: Couldn't access appSettings. exception: {0}", ex);
			throw;
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(5276738u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: override host not specified, falling back to default host: {0}", "MossHost");
			text = "MossHost";
		}
		string text2 = "Microsoft.Office.Access.Server";
		string className = "Microsoft.Office.Access.Server.Host." + text;
		try
		{
			return CreateHost(text2, className);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(5276739u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ExcelServerHost.CreateHost: {0} assembly is unavailable", text2);
			throw;
		}
	}

	private static IExcelServerHost CreateHost(string assemblyName, string className)
	{
		try
		{
			ULS.SendTraceTag(5276740u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: Create host was called for assembly {0}, class {1}", assemblyName, className);
			if (ULS.ShouldTrace(UlsInformation.CalculationServer, ULSTraceLevel.Verbose))
			{
				StackTrace stack = new StackTrace(fNeedFileInfo: true);
				ULS.SendTraceTag(5276741u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerHost.CreateHost: Created the host from this location in the code:{0}", new HelperMethods.ExcelServerStackTracer(stack));
			}
			AssemblyName assemblyName2 = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
			ULS.SendTraceTag(5276742u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: Excel Server Host assembly full name is: {0}", assemblyName2.FullName);
			assemblyName2.Name = assemblyName;
			ULS.SendTraceTag(5276743u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: loading assembly {0}", assemblyName2);
			Assembly assembly = Assembly.Load(assemblyName2);
			ULS.SendTraceTag(5276744u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerHost.CreateHost: loaded assembly {0}", assembly);
			ULS.SendTraceTag(5276745u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: instantiating class {0}", className);
			IExcelServerHost result = assembly.CreateInstance(className) as IExcelServerHost;
			ULS.SendTraceTag(5276747u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "ExcelServerHost.CreateHost: instantiated class {0}", className);
			return result;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(5276748u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "ExcelServerHost.CreateHost: got file not found exception {0}, when trying to load assembly {1}", ex, assemblyName);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(5276749u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "ExcelServerHost.CreateHost: got exception {0}", ex2);
			throw;
		}
	}
}
