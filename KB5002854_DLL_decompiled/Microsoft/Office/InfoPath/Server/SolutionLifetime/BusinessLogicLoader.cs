using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Remoting;
using System.Security;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.CLRLoader;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal sealed class BusinessLogicLoader : IInfoPathHostItemProvider, ISolutionComponent, IBinarySerializable
{
	internal const string ManagedOMVersionXPath = "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:managedCode/@version";

	internal const string RootAssemblyXPath = "/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file[xsf:fileProperties/xsf:property[@name=\"fileType\"][@type=\"string\"][@value=\"rootAssembly\"]]/@name";

	private bool _hasBusinessLogic;

	private bool _doneParsing;

	private XmlFormProxy _xmlFormProxy;

	private Dictionary<string, Assembly> _businessLogicAssemblies = new Dictionary<string, Assembly>(StringComparer.Ordinal);

	private string _rootAssemblyFileName;

	private WeakReference _solution;

	private string _urlEvidence = string.Empty;

	private RuntimeLoader _runtimeLoader;

	private string[] SupportedOMVersions = new string[3] { "2.0", "3.0", "15.0" };

	private static SqmBucketData<SQMDP>[] _bucketAssemblies;

	private static int _numberOfAssembliesLoad;

	private Solution Solution => (Solution)_solution.Target;

	internal string UrlEvidence => _urlEvidence;

	internal bool AllowEventsHookup
	{
		get
		{
			if (_hasBusinessLogic)
			{
				return !_doneParsing;
			}
			return false;
		}
	}

	internal bool Enabled => _hasBusinessLogic;

	internal BusinessLogicLoader(Solution solution)
	{
		_solution = new WeakReference(solution);
		_xmlFormProxy = new XmlFormProxy();
	}

	static BusinessLogicLoader()
	{
		_bucketAssemblies = new SqmBucketData<SQMDP>[4]
		{
			new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSCOUNTBLASSEMBLIESINFORM0, 0uL),
			new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSCOUNTBLASSEMBLIESINFORM1, 1uL),
			new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSCOUNTBLASSEMBLIESINFORM2, 2uL),
			new SqmBucketData<SQMDP>(SQMDP.DATAID_IPFSCOUNTBLASSEMBLIESINFORM3, 3uL)
		};
		AppDomain.CurrentDomain.DomainUnload += AppDomainUnloadHandler;
	}

	private static void AppDomainUnloadHandler(object sender, EventArgs args)
	{
		if (_numberOfAssembliesLoad > 0)
		{
			int numberOfAssembliesLoad = _numberOfAssembliesLoad;
			_numberOfAssembliesLoad = 0;
			ULS.PerfmonInstanceIncrement(FormServer.PerfmonManager.TotalsHandle, PCID.IpfsInstanceAssembliesInMemory, -1 * numberOfAssembliesLoad);
		}
	}

	internal void Disconnect()
	{
		bool isPartialTrustAppDomain = PartialTrustExecutorHelper.IsPartialTrustAppDomain;
		try
		{
			if (isPartialTrustAppDomain)
			{
				new NamedPermissionSet("FullTrust").Assert();
			}
			if (_runtimeLoader != null && _runtimeLoader.IsLoaded)
			{
				_runtimeLoader.UnloadRuntime();
			}
		}
		finally
		{
			if (isPartialTrustAppDomain)
			{
				CodeAccessPermission.RevertAssert();
			}
			_runtimeLoader = null;
		}
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file[xsf:fileProperties/xsf:property[@name=\"fileType\"][@type=\"string\"][@value=\"rootAssembly\"]]/@name", solutionNamespaceManager);
		if (xPathNavigator != null && !string.IsNullOrEmpty(xPathNavigator.Value))
		{
			_rootAssemblyFileName = xPathNavigator.Value;
			SolutionFile solutionFile = Solution.Files[_rootAssemblyFileName];
			_hasBusinessLogic = true;
			XPathNavigator xPathNavigator2 = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:managedCode/@version", solutionNamespaceManager);
			if (xPathNavigator2 == null || !IsSupportedOMVersion(xPathNavigator2.Value))
			{
				if (!SolutionInformation.IsConversionInProgress)
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.UnsupportedOMVersion));
				}
				Solution.ConverterLog.Add(ConverterLogId.UnsupportedOMVersion, ConverterLogLocation.Manifest(documentClassNode));
			}
			if (!(context is DesignCheckerVerificationContext))
			{
				List<SolutionFile> dependentAssemblies = GetDependentAssemblies();
				foreach (SolutionFile item in dependentAssemblies)
				{
					LoadUserAssembly(item);
				}
				if (SolutionInformation.IsConversionInProgress && !SolutionInformation.IsVerificationInProgress)
				{
					int num = ((_businessLogicAssemblies.Count + 1 >= _bucketAssemblies.Length) ? (_bucketAssemblies.Length - 1) : (_businessLogicAssemblies.Count + 1));
					InfoPathSqm.IncrementBucketCounter(_bucketAssemblies, (ulong)num);
				}
				Assembly rootAssembly = LoadUserAssembly(solutionFile);
				if (((SolutionInformation.IsConversionInProgress || SolutionInformation.IsVerificationInProgress) && !context.DeployInPartialTrust) || (context.DeployInPartialTrust && SolutionInformation.IsConversionInProgress && PartialTrustExecutorHelper.IsPartialTrustAppDomain))
				{
					VerifyUsingFxCop(rootAssembly);
				}
				if (!SolutionInformation.IsVerificationInProgress)
				{
					try
					{
						Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
						{
							InitializeAddin(rootAssembly);
						});
					}
					catch (Exception exception)
					{
						if (!UserMessages.IsFatalException(exception) && SolutionInformation.IsConversionInProgress)
						{
							Solution.ConverterLog.Add(ConverterLogId.OMInternalStartupFailed, ConverterLogLocation.NoInformation());
						}
						throw;
					}
				}
			}
		}
		else if (SolutionInformation.IsConversionInProgress && !SolutionInformation.IsVerificationInProgress)
		{
			InfoPathSqm.IncrementBucketCounter(_bucketAssemblies, 0uL);
		}
		_doneParsing = true;
	}

	private void InitializeAddin(Assembly rootAssembly)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		try
		{
			string fullName = typeof(RuntimeLoader).Assembly.FullName;
			string fullName2 = typeof(RuntimeLoader).FullName;
			ObjectHandle objectHandle = Activator.CreateInstance(AppDomain.CurrentDomain, fullName, fullName2);
			_runtimeLoader = (RuntimeLoader)objectHandle.Unwrap();
			_runtimeLoader.LoadAndInitializeAddIn((IInfoPathHostItemProvider)(object)this, rootAssembly);
		}
		catch (Exception exception)
		{
			_runtimeLoader = null;
			if (!UserMessages.IsFatalException(exception))
			{
				throw OMExceptionManager.GetInternalExceptionFromPublicException(null, exception);
			}
			throw;
		}
		ULS.SendTraceTag(1831893099u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Invoked Startup on BusinessLogic.");
	}

	private List<SolutionFile> GetDependentAssemblies()
	{
		List<SolutionFile> list = new List<SolutionFile>();
		foreach (SolutionFile value2 in Solution.Files.Values)
		{
			if (value2.Properties.TryGetValue("fileType", out var value) && string.Compare(value.Value, "refAssembly", StringComparison.OrdinalIgnoreCase) == 0)
			{
				list.Add(value2);
			}
		}
		return list;
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_hasBusinessLogic);
		if (_hasBusinessLogic)
		{
			writer.Write(_rootAssemblyFileName);
			writer.Write(_urlEvidence);
		}
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_hasBusinessLogic = reader.ReadBoolean();
		if (_hasBusinessLogic)
		{
			List<SolutionFile> dependentAssemblies = GetDependentAssemblies();
			_rootAssemblyFileName = reader.ReadString();
			_urlEvidence = reader.ReadString();
			SolutionFile solutionFile = Solution.Files[_rootAssemblyFileName];
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain || !Solution.Information.IsPartialTrustEnabled)
			{
				foreach (SolutionFile item in dependentAssemblies)
				{
					LoadUserAssembly(item);
				}
				Assembly rootAssembly = LoadUserAssembly(solutionFile);
				InitializeAddin(rootAssembly);
			}
		}
		_doneParsing = true;
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	public ManagedObjectWrapper GetHostObject(string primaryType, string primaryCookie)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		if (primaryType == typeof(Application).FullName)
		{
			ApplicationHost.EnsureApplication();
			return new ManagedObjectWrapper(AppDomain.CurrentDomain.GetData("ServerApplication"));
		}
		if (primaryType == typeof(EventManager).FullName)
		{
			return new ManagedObjectWrapper((object)Solution.EventsManager);
		}
		if (primaryType == typeof(XmlForm).FullName)
		{
			if (AllowEventsHookup)
			{
				if (!SolutionInformation.IsConversionInProgress)
				{
					throw new InfoPathLocalizedException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMOperationNotAllowedAtThisTime));
				}
				Solution.ConverterLog.Add(ConverterLogId.OMOperationNotAllowedAtThisTime, ConverterLogLocation.NoInformation());
			}
			return new ManagedObjectWrapper((object)_xmlFormProxy);
		}
		throw new ArgumentOutOfRangeException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BusinessLogicInvalidPrimaryType), new object[1] { primaryType }));
	}

	internal bool AttachAssemblyResolveHandler()
	{
		bool result = false;
		if (_hasBusinessLogic)
		{
			ULS.SendTraceTag(1831893103u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Attaching AssemblyResolver.");
			if (GlobalStorage.GetItem<Dictionary<string, Assembly>>(GlobalItems.BusinessLogicAssemblies) == null)
			{
				AppDomain.CurrentDomain.AssemblyResolve += AssemblyResolveHandler;
				GlobalStorage.SetItem(GlobalItems.BusinessLogicAssemblies, _businessLogicAssemblies);
				ULS.SendTraceTag(1831893104u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Attached AssemblyResolver.");
				result = true;
			}
		}
		return result;
	}

	internal void DetachAssemblyResolveHandler()
	{
		if (_hasBusinessLogic)
		{
			ULS.SendTraceTag(1831893106u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Detaching AssemblyResolver.");
			GlobalStorage.Remove(GlobalItems.BusinessLogicAssemblies);
			AppDomain.CurrentDomain.AssemblyResolve -= AssemblyResolveHandler;
			ULS.SendTraceTag(1831893107u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Detached AssemblyResolver.");
		}
	}

	private static Assembly AssemblyResolveHandler(object sender, ResolveEventArgs args)
	{
		Dictionary<string, Assembly> item = GlobalStorage.GetItem<Dictionary<string, Assembly>>(GlobalItems.BusinessLogicAssemblies);
		string assemblyKeyName = GetAssemblyKeyName(args.Name);
		if (item != null && item.TryGetValue(assemblyKeyName, out var value))
		{
			ULS.SendTraceTag(1831893108u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "AssemblyResolveHandler called and resolved.");
			return value;
		}
		ULS.SendTraceTag(1831893109u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "AssemblyResolveHandler failed to find assembly." + assemblyKeyName);
		return null;
	}

	private void AssemblyLoadedHandler(object sender, AssemblyLoadEventArgs args)
	{
		_numberOfAssembliesLoad++;
		ULS.PerfmonInstanceIncrement(FormServer.PerfmonManager.TotalsHandle, PCID.IpfsInstanceAssembliesInMemory, 1L);
	}

	private Assembly LoadUserAssembly(SolutionFile solutionFile)
	{
		Assembly businessLogicAssembly = null;
		string assemblyFilePath = string.Empty;
		if (Solution.Information.IsPartialTrustEnabled && !PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterBusinessLogicNotSupported);
		}
		if (Solution.Information.SolutionId.Model == SolutionDeploymentModel.IW && !Solution.Information.IsPartialTrustEnabled)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ConverterBusinessLogicNotSupported);
		}
		try
		{
			assemblyFilePath = Path.Combine(Solution.Information.AssemblyRoot, solutionFile.Name);
		}
		catch (ArgumentException ex)
		{
			if (!SolutionInformation.IsConversionInProgress)
			{
				ULS.ShipAssertTag(1831893111u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected ArgumentException occurred loading an assembly: {0}", ex.Message);
				throw;
			}
			Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex.Message);
		}
		ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose);
		ULS.SendTraceTag(1831893113u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Loading assembly from " + assemblyFilePath + ((Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.FullTrust) ? " in FullTrust mode" : " in DomainTrust mode"));
		Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(delegate
		{
			try
			{
				try
				{
					if (!SolutionInformation.IsConversionInProgress)
					{
						AppDomain.CurrentDomain.AssemblyLoad += AssemblyLoadedHandler;
					}
					businessLogicAssembly = Assembly.LoadFrom(assemblyFilePath);
					ULS.SendTraceTag(1831893114u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Loading assembly succeeded.");
				}
				finally
				{
					if (!SolutionInformation.IsConversionInProgress)
					{
						AppDomain.CurrentDomain.AssemblyLoad -= AssemblyLoadedHandler;
					}
				}
			}
			catch (ArgumentNullException ex2)
			{
				if (SolutionInformation.IsConversionInProgress)
				{
					Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex2.Message);
					return;
				}
				ULS.ShipAssertTag(1831893296u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected ArgumentNull failure occurred loading assembly: {0}", ex2.Message);
				throw;
			}
			catch (FileNotFoundException ex3)
			{
				if (SolutionInformation.IsConversionInProgress)
				{
					Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex3.Message);
					return;
				}
				ULS.ShipAssertTag(1831893297u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected FileNotFound failure occurred loading assembly: {0}", ex3.Message);
				throw;
			}
			catch (FileLoadException ex4)
			{
				if (SolutionInformation.IsConversionInProgress)
				{
					Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex4.Message);
					return;
				}
				ULS.ShipAssertTag(1831893298u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected FileLoad failure occurred loading assembly: {0}", ex4.Message);
				throw;
			}
			catch (BadImageFormatException ex5)
			{
				if (SolutionInformation.IsConversionInProgress)
				{
					Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex5.Message);
					return;
				}
				ULS.ShipAssertTag(1831893299u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected BadImageFormat failure occurred loading assembly: {0}", ex5.Message);
				throw;
			}
			catch (SecurityException ex6)
			{
				if (SolutionInformation.IsConversionInProgress)
				{
					Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex6.Message);
					return;
				}
				ULS.ShipAssertTag(1831893300u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected SecurityException failure occurred loading assembly: {0}", ex6.Message);
				throw;
			}
			catch (ArgumentException ex7)
			{
				if (SolutionInformation.IsConversionInProgress)
				{
					Solution.ConverterLog.Add(ConverterLogId.AssemblyLoadFailure, ConverterLogLocation.Create(solutionFile.Name), solutionFile.Name, ex7.Message);
					return;
				}
				ULS.ShipAssertTag(1831893301u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "An unexpected ArgumentException failure occurred loading assembly: {0}", ex7.Message);
				throw;
			}
		});
		if (businessLogicAssembly != null && !SolutionInformation.IsConversionInProgress && !SolutionInformation.IsVerificationInProgress)
		{
			if (businessLogicAssembly.GetName().GetPublicKeyToken().Length != 0)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSTRONGNAMEDASSEMBLY);
			}
			else
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSIMPLENAMEDASSEMBLY);
			}
		}
		_businessLogicAssemblies.Add(GetAssemblyKeyName(businessLogicAssembly.FullName), businessLogicAssembly);
		return businessLogicAssembly;
	}

	private bool IsSupportedOMVersion(string version)
	{
		string[] supportedOMVersions = SupportedOMVersions;
		foreach (string value in supportedOMVersions)
		{
			if (version.Equals(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private void VerifyUsingFxCop(Assembly rootAssembly)
	{
		Type startupType = GetStartupType(rootAssembly);
		if (startupType == null)
		{
			return;
		}
		RuleBase.CompatibilityLevel compatLevel = (Solution.Information.AllowClientOnlyCode ? RuleBase.CompatibilityLevel.AllowClientOnlyCode : RuleBase.CompatibilityLevel.FailClientOnlyCode);
		List<RuleBase> list = new List<RuleBase>();
		list.Add(new DetectMemberVariables(startupType.FullName, compatLevel, rootAssembly));
		list.Add(new DetectUnsupportedNamespaces(startupType.FullName, compatLevel, rootAssembly));
		list.Add(new DetectUnsupportedFunctions(startupType.FullName, compatLevel, rootAssembly));
		IEnumerable<Problem> enumerable;
		try
		{
			BusinessLogicScanner businessLogicScanner = new BusinessLogicScanner(startupType.Module, Solution.ConverterLog);
			enumerable = businessLogicScanner.Analyze(startupType, list);
		}
		catch (ArgumentNullException)
		{
			ULS.ShipAssertTag(1831893303u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "Could not run FxCop business logic verification");
			Solution.ConverterLog.Add(ConverterLogId.FxCopFailedToRunRules, ConverterLogLocation.Create(new FileInfo(rootAssembly.Location).Name));
			return;
		}
		foreach (Problem item in enumerable)
		{
			string fileName = ((rootAssembly.Location == item.SourceFile) ? Path.GetFileName(rootAssembly.Location) : item.SourceFile);
			if (item.Resolution.Items.Count == 0)
			{
				Solution.ConverterLog.Add(GetConverterMessageIdForRule(item.MessageLevel, item.Resolution.RuleName, item.Resolution.Items), ConverterLogLocation.Create(fileName));
				continue;
			}
			Solution.ConverterLog.Add(GetConverterMessageIdForRule(item.MessageLevel, item.Resolution.RuleName, item.Resolution.Items), ConverterLogLocation.Create(fileName), item.Resolution.Items[0]);
		}
		foreach (RuleBase item2 in list)
		{
			RuleBase ruleBase = item2;
			if (ruleBase != null && ruleBase.ProblemCount >= 10)
			{
				Solution.ConverterLog.Add(ConverterLogId.FxCopRuleTooManyWarnings, ConverterLogLocation.Create(new FileInfo(rootAssembly.Location).Name), ruleBase.Name);
			}
		}
	}

	private static ConverterLogId GetConverterMessageIdForRule(Problem.MessageLevels messageLevel, string ruleName, IList items)
	{
		switch (ruleName)
		{
		case "DetectMemberVariables":
			if (messageLevel != Problem.MessageLevels.Error)
			{
				return ConverterLogId.FxCopDetectMemberVariablesWarning;
			}
			return ConverterLogId.FxCopDetectMemberVariablesError;
		case "DetectUnsupportedNamespaces":
		{
			string text = (string)items[0];
			if (text.Contains("System.Windows.Forms"))
			{
				if (messageLevel == Problem.MessageLevels.Error)
				{
					return ConverterLogId.FxCopDetectUnsupportedNamespacesWindowsFormsError;
				}
				return ConverterLogId.FxCopDetectUnsupportedNamespacesWindowsFormsWarning;
			}
			break;
		}
		case "DetectUnsupportedFunction":
			if (messageLevel != Problem.MessageLevels.Error)
			{
				return ConverterLogId.FxCopDetectUnsupportedFunctionsWarning;
			}
			return ConverterLogId.FxCopDetectUnsupportedFunctionsError;
		}
		return ConverterLogId.FxCopDetectMemberVariablesError;
	}

	internal string SetEvidenceUrl()
	{
		Uri uri;
		if (Solution.SecurityManager.SolutionSecurityLevel == SecurityLevel.Domain)
		{
			uri = new Uri(AppDomain.CurrentDomain.BaseDirectory);
		}
		else
		{
			if (Solution.SecurityManager.SolutionSecurityLevel != SecurityLevel.FullTrust)
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.BusinessLogicInvalidSolutionSecurityLevel));
			}
			uri = new Uri(Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase));
		}
		_urlEvidence = uri.GetLeftPart(UriPartial.Path);
		return _urlEvidence;
	}

	private static string GetAssemblyKeyName(string assemblyName)
	{
		int num = assemblyName.IndexOf(" Culture", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			int num2 = assemblyName.IndexOf(',', num);
			if (num2 > num)
			{
				return assemblyName.Remove(num, num2 - num + 1);
			}
		}
		return assemblyName;
	}

	private Type GetStartupType(Assembly rootAssembly)
	{
		Type result = null;
		try
		{
			Type[] types = rootAssembly.GetTypes();
			foreach (Type type in types)
			{
				if (type.BaseType != null && type.BaseType.FullName == "Microsoft.Office.InfoPath.XmlFormHostItem")
				{
					result = type;
					break;
				}
			}
		}
		catch (ReflectionTypeLoadException ex)
		{
			if (!SolutionInformation.IsConversionInProgress)
			{
				ULS.ShipAssertTag(1831893348u, ULSCat.msoulscat_formservices_runtime_businesslogic, false, "ReflectionTypeLoadException thrown while loading assembly for runtime");
				throw;
			}
			string text = ((ex.LoaderExceptions == null) ? ex.Message : ex.LoaderExceptions[0].Message);
			Solution.ConverterLog.Add(ConverterLogId.BusinessLogicReferencedAssemblyNotFound, ConverterLogLocation.Create(new FileInfo(rootAssembly.Location).Name), text);
		}
		return result;
	}
}
