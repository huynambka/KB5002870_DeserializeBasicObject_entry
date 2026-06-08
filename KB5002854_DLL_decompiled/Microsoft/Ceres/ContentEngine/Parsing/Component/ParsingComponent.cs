using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.Common.Utils.Registry;
using Microsoft.Ceres.ContentEngine.Services.ResourceService;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.DocParsing.Runtime.Client;
using Microsoft.Ceres.DocParsing.Runtime.Core;
using Microsoft.Ceres.Flighting;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public sealed class ParsingComponent : AbstractContainerConfigurable, IDisposable
{
	private const string ComponentName = "ParsingComponent - ";

	private const string DocParsingSubKeyName = "DocParser";

	private const string MaxPoolSizeKeyName = "MaxPoolSize";

	private const string MaxSandboxMemoryKeyName = "MaxSandboxMemory";

	private const string ParsingTimeoutKeyName = "ParsingTimeout";

	private const string MaxSandboxRequestWaitTimeKeyName = "MaxSandboxRequestWaitTime";

	private INodeLocal nodeConfig;

	private IResourceService resourceService;

	private SessionManager sessionManager;

	private IParsingPerformanceMonitor parsingPerformanceMonitor;

	private IParsingComponentConfiguration config;

	internal static PerformanceCounter ComponentLevelPerfCounter { get; private set; }

	internal static Dictionary<FormatHandlerType, PerformanceCounter> FormatHandlerPerfCounterMap { get; private set; }

	internal IParsingPerformanceMonitor PerformanceMonitor
	{
		get
		{
			if (parsingPerformanceMonitor == null)
			{
				parsingPerformanceMonitor = (IParsingPerformanceMonitor)(object)ParsingPerformanceMonitor.Instance;
			}
			return parsingPerformanceMonitor;
		}
		set
		{
			parsingPerformanceMonitor = value;
		}
	}

	[Exposed]
	public IParserService ParserService => (IParserService)(object)sessionManager;

	public override Type ConfigurationType => typeof(IParsingComponentConfiguration);

	internal static void IncrementBase(Counter baseCounter, long value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentLevelPerfCounter != null)
		{
			ComponentLevelPerfCounter.IncrementBase(baseCounter, value);
		}
	}

	internal static void IncrementCounter(Counter counter, long value)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentLevelPerfCounter != null)
		{
			ComponentLevelPerfCounter.Increment(counter, value);
		}
	}

	internal static void IncrementCounter(params Counter[] counter)
	{
		if (ComponentLevelPerfCounter != null)
		{
			ComponentLevelPerfCounter.Increment(counter);
		}
	}

	internal static void DecrementCounter(Counter counter)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		if (ComponentLevelPerfCounter != null)
		{
			ComponentLevelPerfCounter.Decrement((Counter[])(object)new Counter[1] { (Counter)(int)counter });
		}
	}

	internal static void IncrementCounterAndBase(Counter counter, long value, long baseValue)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentLevelPerfCounter != null)
		{
			ComponentLevelPerfCounter.Increment(counter, value, baseValue);
		}
	}

	[Injected(Early = true)]
	public void SetNodeConfiguration(INodeLocal nodeConfiguration)
	{
		nodeConfig = nodeConfiguration;
	}

	[Injected]
	public void SetResourceService(IResourceService service)
	{
		resourceService = service;
	}

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		if (newConfiguration is IParsingComponentConfiguration parsingComponentConfiguration)
		{
			config = parsingComponentConfiguration;
		}
	}

	public override void Readying()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		((AbstractContainerManaged)this).Readying();
		ULS.SendTraceTag(2216141u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, "ParsingComponent - Initializing the parser component.");
		ParserResourceClient parserResourceClient = new ParserResourceClient(resourceService);
		if (config == null)
		{
			throw new ConfigLoadException(Resources.SF_ComponentNotConfigured);
		}
		bool sandboxDebug = false;
		if (nodeConfig.NodeProperties.ContainsKey("Debug"))
		{
			sandboxDebug = (bool)nodeConfig.NodeProperties["Debug"];
		}
		bool sandboxWaitForDebugger = false;
		if (nodeConfig.NodeProperties.ContainsKey("WaitForDebugger"))
		{
			sandboxWaitForDebugger = (bool)nodeConfig.NodeProperties["WaitForDebugger"];
		}
		int num = FindProcessorCount();
		int intRegistryValue = GetIntRegistryValue(2 * num, "MaxPoolSize");
		int intRegistryValue2 = GetIntRegistryValue(0, "ParsingTimeout");
		int maxSessionManagerWorkerPoolSize = 3 * num + intRegistryValue;
		int intRegistryValue3 = GetIntRegistryValue(30000, "MaxSandboxRequestWaitTime");
		int num2 = GetIntRegistryValue(config.MaxSandboxMemory, "MaxSandboxMemory");
		if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)901046459) && num2 == config.MaxSandboxMemory)
		{
			num2 = 400;
		}
		GlobalParsingConfiguration globalParsingConfiguration = new GlobalParsingConfiguration();
		globalParsingConfiguration.MaxSandboxMemory = num2;
		globalParsingConfiguration.MaxSessionManagerWorkerPoolSize = maxSessionManagerWorkerPoolSize;
		globalParsingConfiguration.ParserSandboxExe = FindParserServer();
		globalParsingConfiguration.SandboxConnectionTimeout = config.SandboxConnectionTimeout;
		globalParsingConfiguration.SandboxDataChunkSize = 70;
		globalParsingConfiguration.SandboxStartRetries = config.SandboxStartRetries;
		globalParsingConfiguration.SystemId = nodeConfig.NodeProperties["Node.BasePort"].ToString();
		globalParsingConfiguration.TemporaryFolder = Path.GetFullPath(Path.Combine(nodeConfig.NodeProperties["NodeRoot"].ToString(), "temp", "DocParser"));
		globalParsingConfiguration.SandboxDebug = sandboxDebug;
		globalParsingConfiguration.SandboxWaitForDebugger = sandboxWaitForDebugger;
		globalParsingConfiguration.SandboxParseRetries = config.SandboxParseRetries;
		globalParsingConfiguration.SandboxPackTextBufferSize = config.SandboxPackTextBufferSize;
		globalParsingConfiguration.AuthorizedGroup = config.AuthorizedGroup;
		globalParsingConfiguration.AuthorizedAdministratorsGroup = config.AuthorizedAdministratorsGroup;
		globalParsingConfiguration.MaxPoolSize = intRegistryValue;
		globalParsingConfiguration.MaxInactiveTime = config.MaxInactiveTime;
		globalParsingConfiguration.TimeShare = config.TimeShare;
		globalParsingConfiguration.SessionMaxInactiveTime = config.SessionMaxInactiveTime;
		globalParsingConfiguration.MaxSandboxRequestWaitTime = intRegistryValue3;
		globalParsingConfiguration.MaxNestedDocuments = 0;
		globalParsingConfiguration.ParsingTimeout = intRegistryValue2;
		GlobalParsingConfiguration globalParsingConfiguration2 = globalParsingConfiguration;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2216142u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, "ParsingComponent - Setting up parser performance monitor");
		}
		string text = nodeConfig.NodeProperties["Node.Name"].ToString();
		ComponentLevelPerfCounter = PerformanceCounter.CreateInstance(text, (Category)3);
		FormatHandlerPerfCounterMap = new Dictionary<FormatHandlerType, PerformanceCounter>();
		foreach (FormatHandlerType value2 in Enum.GetValues(typeof(FormatHandlerType)))
		{
			if ((int)value2 != 0)
			{
				string text2 = string.Concat(text, "_", (object)value2, "_FormatHandler");
				PerformanceCounter value = PerformanceCounter.CreateInstance(text2, (Category)4);
				FormatHandlerPerfCounterMap.Add(value2, value);
			}
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2216143u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, "ParsingComponent - Parser performance monitor set up for node {0}", new object[1] { text });
		}
		string text3 = "Parsing component configured:\r\n                        MaxSandboxMemory - {0} MB,\r\n                        SandboxConnectionTimeout - {1} ms,\r\n                        SandboxStartRetries - {2},\r\n                        MaxSessionManagerWorkerPoolSize - {3},\r\n                        SandboxDataChunkSize - {4} KB,\r\n                        SandboxParseRetries - {5},\r\n                        SandboxPackTextBufferSize - {6} chars,\r\n                        AuthorizedGroup - {7},\r\n                        AuthorizedAdministratorsGroup - {8},\r\n                        MaxPoolSize - {9},\r\n                        MaxInactiveTime - {10},\r\n                        TimeShare - {11}, \r\n                        SessionMaxInactiveTime - {12}, \r\n                        MaxSandboxRequestWaitTime - {13} ms,\r\n                        MaxNestedDocuments - {14}, \r\n                        ParsingTimeout - {15} ms";
		ULS.SendTraceTag(2216140u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingComponent - " + text3, new object[16]
		{
			globalParsingConfiguration2.MaxSandboxMemory, globalParsingConfiguration2.SandboxConnectionTimeout, globalParsingConfiguration2.SandboxStartRetries, globalParsingConfiguration2.MaxSessionManagerWorkerPoolSize, globalParsingConfiguration2.SandboxDataChunkSize, globalParsingConfiguration2.SandboxParseRetries, globalParsingConfiguration2.SandboxPackTextBufferSize, globalParsingConfiguration2.AuthorizedGroup, globalParsingConfiguration2.AuthorizedAdministratorsGroup, globalParsingConfiguration2.MaxPoolSize,
			globalParsingConfiguration2.MaxInactiveTime, globalParsingConfiguration2.TimeShare, globalParsingConfiguration2.SessionMaxInactiveTime, globalParsingConfiguration2.MaxSandboxRequestWaitTime, globalParsingConfiguration2.MaxNestedDocuments, globalParsingConfiguration2.ParsingTimeout
		});
		sessionManager = new SessionManager();
		sessionManager.Initialize((IGlobalParsingConfiguration)(object)globalParsingConfiguration2, (IConfigurationProvider)(object)parserResourceClient, (IThreadManager)(object)((AbstractContainerManaged)this).Manager, PerformanceMonitor);
		ULS.SendTraceTag(2216144u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)20, "ParsingComponent - Parsing component initialized successfully.");
	}

	private int FindProcessorCount()
	{
		try
		{
			int num = 0;
			foreach (ManagementBaseObject item in new ManagementObjectSearcher("Select * from Win32_Processor").Get())
			{
				num += int.Parse(item["NumberOfCores"].ToString(), CultureInfo.InvariantCulture);
			}
			return num;
		}
		catch (Exception exc)
		{
			ULS.SendTraceTag(2421192u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "Failed to get number of cores. Using the number of logical processors. Error: {0}", new object[1] { LogUtils.FormatException(exc) });
			return Environment.ProcessorCount;
		}
	}

	private int GetIntRegistryValue(int defaultValue, string registryValueName)
	{
		try
		{
			object value = RegistryUtils.GetValue("DocParser", registryValueName, (object)defaultValue);
			if (value == null)
			{
				return defaultValue;
			}
			return (int)value;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(17840338u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "Failed to read registry value for {0}. Using default value ({1}).", new object[2] { registryValueName, defaultValue });
			return defaultValue;
		}
	}

	private string FindParserServer()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (nodeConfig.NodeProperties.TryGetValue("ParserServerInstallFolder", out var value))
		{
			text = Path.Combine((string)value, "ParserServer.exe");
		}
		else
		{
			string text2 = "InstallationPath";
			SupportedProducts productName = RegistryUtils.GetProductName();
			string path = (string)RegistryUtils.GetValue(productName, text2, (object)null);
			text = Path.Combine(path, Path.Combine("ParserServer", "ParserServer.exe"));
		}
		ULS.SendTraceTag(2216145u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)200, "ParsingComponent - Path to parser server executable: {0}", new object[1] { text });
		return text;
	}

	public override void ShuttingDown()
	{
		ULS.SendTraceTag(2216146u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)50, "ParsingComponent - Shutting down the parsing component.");
		if (sessionManager != null)
		{
			sessionManager.Close();
			sessionManager = null;
		}
	}

	public override void Failing()
	{
		ULS.SendTraceTag(2216147u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DocumentParsing, (ULSTraceLevel)10, "ParsingComponent - Parsing component failed.");
		if (sessionManager != null)
		{
			sessionManager.Close();
			sessionManager = null;
		}
	}

	public void Dispose()
	{
		if (sessionManager != null)
		{
			sessionManager.Dispose();
			sessionManager = null;
		}
	}
}
