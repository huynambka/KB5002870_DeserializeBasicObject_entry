using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Solution
{
	private sealed class LiveCountHolder
	{
		private static int _count;

		private static FormServerPerfmonManager _perfmonManager = FormServer.PerfmonManager;

		internal LiveCountHolder()
		{
			Interlocked.Increment(ref _count);
			ULS.PerfmonInstanceSet(_perfmonManager.TotalsHandle, PCID.IpfsInstanceLiveSolutionObjects, _count);
		}

		~LiveCountHolder()
		{
			Interlocked.Decrement(ref _count);
			ULS.PerfmonInstanceSet(_perfmonManager.TotalsHandle, PCID.IpfsInstanceLiveSolutionObjects, _count);
		}
	}

	private sealed class BusinessLogicLoaderHolder
	{
		private BusinessLogicLoader _businessLogicLoader;

		internal BusinessLogicLoaderHolder(BusinessLogicLoader businessLogicLoader)
		{
			_businessLogicLoader = businessLogicLoader;
		}

		~BusinessLogicLoaderHolder()
		{
			_businessLogicLoader.Disconnect();
			_businessLogicLoader = null;
		}
	}

	internal enum DelayLoadOptions
	{
		AllowDelayLoad,
		DisallowDelayLoad
	}

	internal abstract class SolutionFileVisitor
	{
		internal abstract void VisitFile(SolutionFile file, BrowserType browserType);
	}

	internal sealed class DeseriaizationSolutionFileVisitor : SolutionFileVisitor
	{
		private DelayLoadOptions _delayLoadOptions;

		private Solution _solution;

		internal DeseriaizationSolutionFileVisitor(Solution solution, DelayLoadOptions delayLoadOptions)
		{
			_solution = solution;
			_delayLoadOptions = delayLoadOptions;
		}

		internal override void VisitFile(SolutionFile file, BrowserType browserType)
		{
			if (_delayLoadOptions == DelayLoadOptions.DisallowDelayLoad)
			{
				file.DeserializeStream(_solution.SolutionStreams);
			}
			else if (_solution._requiredFiles.ContainsKey(file.Name))
			{
				file.DeserializeStream(_solution.SolutionStreams);
			}
			else if (IsPreferredBrowserType(browserType))
			{
				file.DeserializeStream(_solution.SolutionStreams);
			}
			else if (file.Extension.Equals("xsd", StringComparison.OrdinalIgnoreCase))
			{
				file.ReleaseStream();
			}
		}

		private static bool IsPreferredBrowserType(BrowserType browserType)
		{
			FormsServiceHelper.PreferredBrowser cachedBrowserStreams = FormsServiceHelper.CachedBrowserStreams;
			bool result = false;
			switch (browserType)
			{
			case BrowserType.IE:
				result = 0 == 0;
				break;
			case BrowserType.Safari:
				result = (cachedBrowserStreams & FormsServiceHelper.PreferredBrowser.Safari) == FormsServiceHelper.PreferredBrowser.Safari;
				break;
			case BrowserType.Netscape:
				result = (cachedBrowserStreams & FormsServiceHelper.PreferredBrowser.Netscape) == FormsServiceHelper.PreferredBrowser.Netscape || (cachedBrowserStreams & FormsServiceHelper.PreferredBrowser.FireFox) == FormsServiceHelper.PreferredBrowser.FireFox;
				break;
			}
			return result;
		}
	}

	internal class CollectImageFilesVisitor : ControlTreeVisitor
	{
		internal SortedList<string, string> _fileNames;

		internal CollectImageFilesVisitor()
		{
			_fileNames = new SortedList<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		internal override void VisitLeafControl(LeafControl control)
		{
			base.VisitLeafControl(control);
			if (control is InlineImage inlineImage && !_fileNames.ContainsKey(inlineImage.ImageName))
			{
				_fileNames.Add(inlineImage.ImageName, inlineImage.ImageName);
			}
		}
	}

	private class CollectFilesByTypeVisitor : SolutionFileVisitor
	{
		private Dictionary<BrowserType, List<SolutionFile>> _allFiles;

		private BrowserType _desiredType;

		private SolutionFile _fileToSearch;

		public BrowserType DesiredType => _desiredType;

		internal CollectFilesByTypeVisitor(SolutionFile fileToSearch)
		{
			_fileToSearch = fileToSearch;
			_allFiles = new Dictionary<BrowserType, List<SolutionFile>>();
			_allFiles[BrowserType.IE] = new List<SolutionFile>();
			_allFiles[BrowserType.Mobile] = new List<SolutionFile>();
			_allFiles[BrowserType.Netscape] = new List<SolutionFile>();
			_allFiles[BrowserType.None] = new List<SolutionFile>();
			_allFiles[BrowserType.Safari] = new List<SolutionFile>();
			_allFiles[BrowserType.IE7Strict] = new List<SolutionFile>();
		}

		internal override void VisitFile(SolutionFile file, BrowserType browserType)
		{
			_allFiles[browserType].Add(file);
			if (file == _fileToSearch)
			{
				_desiredType = browserType;
			}
		}

		internal List<SolutionFile> MatchingFiles()
		{
			return _allFiles[_desiredType];
		}
	}

	internal const int CURRENT_SOLUTION_SERIALIZATION_VERSION = 47;

	internal const string ManifestFileName = "manifest.xsf";

	internal const string AspxFile = "aspx";

	internal const string CssExtension = ".css";

	internal const string AspxExtension = ".aspx";

	private static int SerializationVersion = InitializeSerializationVersion();

	private LiveCountHolder _liveCountHolder = new LiveCountHolder();

	private XmlNamespaceManager _manifestNamespaceManager;

	private TokenizedNameTable _tokenizedNameTable;

	private List<ISolutionComponent> _components;

	private ConverterLog _converterLog;

	private XPathManager _xPathManager;

	private SolutionInformation _information;

	private Files _files;

	private VersionUpgrade _versionUpgrade;

	private Views _views;

	private DataAdapters _dataAdapters;

	private DataObjects _dataObjects;

	private Toolbar _toolbar;

	private SchemaValidation _schemaValidation;

	private EventManagerHost _eventsManager;

	private BusinessLogicLoader _businessLogicLoader;

	private BusinessLogicLoaderHolder _businessLogicLoaderHolder;

	private DeclarativeValidation _declarativeValidation;

	private Calculations _calculations;

	private SolutionSecurityManager _securityManager;

	private SignedDataDefinitions _signedDataDefinitions;

	private Rules _rules;

	private string _submitRuleSetName;

	private RuntimeOptimizations _runtimeOptimizations;

	private string _templateFingerprint;

	private WebPartPromotedFields _webPartPromotion;

	private bool _extensionFunctionWithExpensiveLookupExists;

	private byte[] _perSolutionCanarySalt = new byte[64];

	private byte[] _perSolutionViewStateSalt = new byte[64];

	private DataSetValidation _dataSetValidation;

	private PostViewConversionSqm _postViewConversionSqm;

	private bool _solutionHasCSAMarkedControls;

	private SortedList<string, string> _requiredFiles;

	private bool _supportsDisplayFormOptimization;

	private Base64NodeNamesTable _base64NodeNamesTable;

	private SolutionStreams _solutionStreams;

	private object _fileLoadingLock = new object();

	private StopWatch _stopWatch;

	private int _calculationTimeoutMs;

	internal int CalculationTimeoutMs
	{
		get
		{
			return _calculationTimeoutMs;
		}
		set
		{
			_calculationTimeoutMs = value;
		}
	}

	internal StopWatch StopWatch
	{
		get
		{
			if (_stopWatch == null)
			{
				_stopWatch = new StopWatch();
			}
			return _stopWatch;
		}
	}

	internal Base64NodeNamesTable Base64NodeNames => _base64NodeNamesTable;

	internal XmlNamespaceManager ManifestNamespaceManager => _manifestNamespaceManager;

	internal ConverterLog ConverterLog => _converterLog;

	internal XPathManager XPathManager => _xPathManager;

	internal SolutionInformation Information => _information;

	internal Files Files => _files;

	internal VersionUpgrade VersionUpgrade => _versionUpgrade;

	internal Views Views => _views;

	internal SchemaValidation SchemaValidation => _schemaValidation;

	internal DeclarativeValidation DeclarativeValidation => _declarativeValidation;

	internal Calculations Calculations => _calculations;

	internal BusinessLogicLoader BusinessLogicLoader => _businessLogicLoader;

	internal DataAdapters DataAdapters => _dataAdapters;

	internal DataObjects DataObjects => _dataObjects;

	internal Toolbar Toolbar => _toolbar;

	internal EventManagerHost EventsManager => _eventsManager;

	internal SolutionSecurityManager SecurityManager => _securityManager;

	internal SignedDataDefinitions SignatureDefinitions => _signedDataDefinitions;

	internal RuntimeOptimizations RuntimeOptimizations => _runtimeOptimizations;

	internal string TemplateFingerprint => _templateFingerprint;

	internal byte[] PerSolutionCanarySalt => _perSolutionCanarySalt;

	internal byte[] PerSolutionViewStateSalt => _perSolutionViewStateSalt;

	internal WebPartPromotedFields WebPartFields => _webPartPromotion;

	internal TokenizedNameTable NameTable => _tokenizedNameTable;

	private List<ISolutionComponent> Components => _components;

	internal Rules Rules => _rules;

	internal string SubmitRulesSetName
	{
		get
		{
			return _submitRuleSetName;
		}
		set
		{
			_submitRuleSetName = value;
		}
	}

	internal PostViewConversionSqm PostViewConversionSqm
	{
		get
		{
			if (_postViewConversionSqm == null)
			{
				_postViewConversionSqm = new PostViewConversionSqm(this);
			}
			return _postViewConversionSqm;
		}
	}

	internal bool SolutionHasCSAMarkedControls
	{
		get
		{
			return _solutionHasCSAMarkedControls;
		}
		set
		{
			_solutionHasCSAMarkedControls = value;
		}
	}

	internal bool ExtensionFunctionWithExpensiveLookupExists
	{
		get
		{
			return _extensionFunctionWithExpensiveLookupExists;
		}
		set
		{
			_extensionFunctionWithExpensiveLookupExists = value;
		}
	}

	internal DataSetValidation DataSetValidation => _dataSetValidation;

	internal SolutionStreams SolutionStreams => _solutionStreams;

	internal bool SupportsDisplayFormOptimization
	{
		get
		{
			return _supportsDisplayFormOptimization;
		}
		set
		{
			_supportsDisplayFormOptimization = value;
		}
	}

	internal bool RequireStateForDisplayForm { get; set; }

	internal Solution(ConversionContext context)
	{
		_manifestNamespaceManager = XPathNamespaceManager.GetBuiltInManifestNamespaceManager();
		_components = new List<ISolutionComponent>();
		_tokenizedNameTable = new TokenizedNameTable();
		_base64NodeNamesTable = new Base64NodeNamesTable();
		if (SolutionInformation.IsConversionInProgress)
		{
			_converterLog = context.ConverterLog;
			_components.Add(_converterLog);
		}
		_components.Add(new SolutionInformation.SolutionFormatVersionParser(this));
		SolutionXsfValidator item = new SolutionXsfValidator(this);
		_components.Add(item);
		_xPathManager = new XPathManager(this);
		_components.Add(_xPathManager);
		_information = new SolutionInformation();
		_components.Add(_information);
		_files = new Files(this);
		_components.Add(_files);
		_versionUpgrade = new VersionUpgrade(this);
		_components.Add(_versionUpgrade);
		_dataObjects = new DataObjects(this);
		_components.Add(_dataObjects);
		_schemaValidation = new SchemaValidation(this);
		_components.Add(_schemaValidation);
		_views = new Views(this);
		_components.Add(_views);
		_declarativeValidation = new DeclarativeValidation(this);
		_components.Add(_declarativeValidation);
		_calculations = new Calculations(this);
		_components.Add(_calculations);
		_securityManager = new SolutionSecurityManager(this);
		_components.Add(_securityManager);
		_rules = new Rules(this);
		_components.Add(_rules);
		_businessLogicLoader = new BusinessLogicLoader(this);
		_businessLogicLoaderHolder = new BusinessLogicLoaderHolder(_businessLogicLoader);
		_components.Add(_businessLogicLoader);
		_eventsManager = new EventManagerHost(this);
		_components.Add(_eventsManager);
		_dataAdapters = new DataAdapters(this);
		_components.Add(_dataAdapters);
		_toolbar = new Toolbar(this);
		_components.Add(_toolbar);
		_signedDataDefinitions = new SignedDataDefinitions(this);
		_components.Add(_signedDataDefinitions);
		_runtimeOptimizations = new RuntimeOptimizations(this);
		_components.Add(_runtimeOptimizations);
		_webPartPromotion = new WebPartPromotedFields();
		_components.Add(_webPartPromotion);
	}

	internal static Solution ConstructFromSerializedStream(ConversionContext context, SolutionStreams solutionStreams, string assemblyRootFolder, SolutionIdentity solutionIdForErrorsOnly, DelayLoadOptions delayLoadOptions)
	{
		GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
		Solution solution = new Solution(context);
		solution.Information.AssemblyRoot = assemblyRootFolder;
		solution._solutionStreams = solutionStreams;
		using (EnhancedBinaryReader reader = solutionStreams.ReaderForStream(""))
		{
			solution.Deserialize(reader, solutionIdForErrorsOnly);
		}
		solution.VisitSolutionFiles(new DeseriaizationSolutionFileVisitor(solution, delayLoadOptions));
		solution._solutionStreams = null;
		return solution;
	}

	private void VisitSolutionFiles(SolutionFileVisitor visitor)
	{
		foreach (SolutionFile value in Files.Values)
		{
			visitor.VisitFile(value, BrowserType.None);
		}
		foreach (View value2 in Views.Values)
		{
			foreach (BrowserType key in value2.GeneratedFiles.Keys)
			{
				visitor.VisitFile(value2.GeneratedFiles[key].CssFile, key);
				visitor.VisitFile(value2.GeneratedFiles[key].ViewScriptFile, key);
			}
		}
	}

	internal static Solution ConstructFromXsnFile(ConversionContext context, SolutionCabinet solutionCabinet, SolutionIdentity solutionId)
	{
		Solution solution = new Solution(context);
		RandomNumberGenerator randomNumberGenerator = new RNGCryptoServiceProvider();
		randomNumberGenerator.GetBytes(solution._perSolutionCanarySalt);
		randomNumberGenerator.GetBytes(solution._perSolutionViewStateSalt);
		if (solutionCabinet.HasAssemblyPath)
		{
			solution.Information.AssemblyRoot = solutionCabinet.GetAssemblyRoot();
		}
		Exception nonWatsonException = null;
		ULS.SendWatsonOnExceptionTag(1831954023u, ULSCat.msoulscat_formservices_deployment, "ConstructFromXsnFile failed with unhandled exception", fRethrowException: true, delegate
		{
			try
			{
				CultureUtils.SetCultureForConversion(context);
				solution.LoadFromXsn(context, solutionCabinet, solutionId);
				solution.CalculationTimeoutMs = 600000;
				SolutionConverter.ConvertSolution(solution);
				solution.CollectListOfRequiredFiles();
				solution.PostViewConversionProcessing();
				context.OnPostConversion(solution);
			}
			catch (XslRecursiveDepthException)
			{
				solution.ConverterLog.Add(ConverterLogId.ConverterXslStackOverflow, ConverterLogLocation.NoInformation());
			}
			catch (ConverterException ex2)
			{
				nonWatsonException = ex2;
			}
			catch (InfoPathEffectiveXmlSchemaTypeException)
			{
				throw;
			}
		}, delegate(Exception e)
		{
			Exception ex = ConverterException.GetConverterException(e);
			if (ex == null)
			{
				ex = e;
			}
			if (solution != null && solution.ConverterLog != null && !(ex is ConverterException))
			{
				if (UserMessages.IsFatalException(e))
				{
					solution.ConverterLog.Add(ConverterLogId.ConverterUnhandledException, ConverterLogLocation.NoInformation());
				}
				else
				{
					solution.ConverterLog.Add(ConverterLogId.ConverterUnhandledExceptionNoThrow, ConverterLogLocation.NoInformation());
				}
			}
		}, null);
		if (nonWatsonException != null)
		{
			throw nonWatsonException;
		}
		return solution;
	}

	private void CollectListOfRequiredFiles()
	{
		CollectImageFilesVisitor collectImageFilesVisitor = new CollectImageFilesVisitor();
		foreach (View value in Views.Values)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831954025u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering CollectListOfRequiredFiles visitor. FormTemplate: {0}", (_information != null) ? _information.Name.ToString() : string.Empty);
			}
			try
			{
				collectImageFilesVisitor.VisitControl(value.ViewControl);
			}
			finally
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831954026u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving CollectListOfRequiredFiles visitor. FormTemplate: {0}", (_information != null) ? _information.Name.ToString() : string.Empty);
				}
			}
		}
		_requiredFiles = collectImageFilesVisitor._fileNames;
		if (!string.IsNullOrEmpty(VersionUpgrade.UpgradeXsl))
		{
			_requiredFiles.Add(VersionUpgrade.UpgradeXsl, VersionUpgrade.UpgradeXsl);
		}
		for (int i = 0; i < DataAdapters.Count; i++)
		{
			DataAdapter dataAdapter = DataAdapters[i];
			if (dataAdapter is DataAdapterXmlFile { IsFileInSolution: not false } dataAdapterXmlFile)
			{
				string text = dataAdapterXmlFile.ComputeSolutionFileName();
				if (!_requiredFiles.ContainsKey(text))
				{
					_requiredFiles.Add(text, text);
				}
			}
		}
	}

	private void LoadFromXsn(ConversionContext context, SolutionCabinet solutionCabinet, SolutionIdentity solutionId)
	{
		Information.SolutionCabinet = solutionCabinet;
		Information.SetSolutionId(solutionId);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831954027u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Begin Conversion of {0}", solutionId.DisplayValue);
		}
		_templateFingerprint = ComputeTemplateFingerprint(solutionCabinet);
		_submitRuleSetName = "";
		XPathNavigator xPathNavigator = LoadManifest(solutionCabinet);
		xPathNavigator = xPathNavigator.SelectSingleNode("/xsf:xDocumentClass", _manifestNamespaceManager);
		ParseManifest(context, xPathNavigator);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High))
		{
			ULS.SendTraceTag(1831954028u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "End Conversion of {0}", solutionId.DisplayValue);
		}
	}

	private XPathNavigator LoadManifest(SolutionCabinet solutionCabinet)
	{
		SafeXmlDocument safeXmlDocument = null;
		try
		{
			using (Stream stream = solutionCabinet.GetManifestStream())
			{
				stream.Position = 0L;
				safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				safeXmlDocument.SafeLoad(stream);
				stream.Position = 0L;
				byte[] array = new byte[stream.Length];
				stream.Read(array, 0, (int)stream.Length);
				_files.Add("manifest.xsf", new SolutionFile(this, "manifest.xsf", array, SolutionFile.CompressType.None));
			}
			if (!SolutionXsfValidator.IsXsfDocument(safeXmlDocument))
			{
				ConverterLog.Add(ConverterLogId.ConverterErrorGenericCorruptXsn, ConverterLogLocation.NoInformation());
			}
		}
		catch (XmlException ex)
		{
			ConverterLog.Add(ConverterLogId.ConverterXsfSchemaValidationFailureInvalidXml, null, ex.Message);
		}
		catch (FileNotFoundException)
		{
			ConverterLog.Add(ConverterLogId.ConverterPackageFileNotFound, ConverterLogLocation.NoInformation(), "manifest.xsf");
		}
		return safeXmlDocument.CreateNavigator();
	}

	private void ParseManifest(ConversionContext context, XPathNavigator node)
	{
		context.OnBeforeComponentsParse(this);
		foreach (ISolutionComponent component in Components)
		{
			component.Parse(node, _manifestNamespaceManager, context);
			context.OnComponentParsed(this, component);
		}
		context.OnAfterComponentsParse(this);
	}

	private void PostViewConversionProcessing()
	{
		_postViewConversionSqm.AddToSQM();
		RuntimeOptimizations.AnalyzeForFirstRequest();
		if (_solutionHasCSAMarkedControls)
		{
			ConverterLog.Add(ConverterLogId.SnippetRoundtripSummaryMessage, ConverterLogLocation.NoInformation());
		}
		foreach (View value in Views.Values)
		{
			FinalizeControlTreeVisitor finalizeControlTreeVisitor = new FinalizeControlTreeVisitor();
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831954029u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering finalize control tree visitor. FormTemplate: {0}", (_information != null) ? _information.Name.ToString() : string.Empty);
			}
			try
			{
				finalizeControlTreeVisitor.VisitControl(value.ViewControl);
			}
			finally
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831954030u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving finalize control tree visitor. FormTemplate: {0}", (_information != null) ? _information.Name.ToString() : string.Empty);
				}
			}
		}
	}

	internal bool ViewIsImmutableForFirstRequest()
	{
		bool flag = true;
		foreach (ISolutionComponent component in Components)
		{
			flag &= component.ViewIsImmutableForFirstRequest();
		}
		return flag;
	}

	internal XmlDocument CreateManifestInstanceForPublicOM()
	{
		XmlDocument xmlDocument = new InfoPathXmlDocument();
		using (Stream input = Files["manifest.xsf"].ReadFile())
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		((InfoPathXmlDocument)xmlDocument).ReadOnlyStatus = true;
		return xmlDocument;
	}

	internal void SetUpDataSet()
	{
		if (_dataSetValidation == null)
		{
			SchemaNavigator schemaNavigator = (SchemaNavigator)((IXPathNavigable)SchemaValidation).CreateNavigator();
			_dataSetValidation = DataSetValidation.ParseDataSetConstraints(schemaNavigator, this);
			if (Files != null)
			{
				XmlDocument andPopulateTemplateSeedFile = Files.GetAndPopulateTemplateSeedFile();
				_dataSetValidation.EnsureNoMultipleDataSets(andPopulateTemplateSeedFile, ConverterLog);
			}
		}
	}

	private string ComputeTemplateFingerprint(SolutionCabinet solutionCabinet)
	{
		string result = string.Empty;
		try
		{
			result = solutionCabinet.ComputeTemplateFingerprint();
		}
		catch (InfoPathLocalizedException)
		{
			ULS.ShipAssertTag(1831954031u, ULSCat.msoulscat_formservices_deployment, false, "ComputeTemplateFingerprint failed, possibly user deployed a corrupt xsn file");
			ConverterLog.Add(ConverterLogId.ConverterErrorGenericCorruptXsn, ConverterLogLocation.NoInformation());
		}
		return result;
	}

	internal static int InitializeSerializationVersion()
	{
		return 47;
	}

	internal void Serialize(EnhancedBinaryWriter writer, SolutionStreams solutionStreams)
	{
		_solutionStreams = solutionStreams;
		ULS.SendWatsonOnExceptionTag(1831954032u, ULSCat.msoulscat_formservices_deployment, "Solution serialization failure", fRethrowException: true, delegate
		{
			writer.Write(SerializationVersion);
			writer.Write(_templateFingerprint);
			writer.WriteArray(_perSolutionCanarySalt, _perSolutionCanarySalt.Length);
			writer.WriteArray(_perSolutionViewStateSalt, _perSolutionViewStateSalt.Length);
			writer.WriteStringOrNull(_submitRuleSetName);
			writer.Write(_extensionFunctionWithExpensiveLookupExists);
			_tokenizedNameTable.Serialize(writer);
			foreach (ISolutionComponent component in _components)
			{
				component.Serialize(writer);
			}
			writer.Write(_dataSetValidation != null);
			if (_dataSetValidation != null)
			{
				_dataSetValidation.Serialize(writer);
			}
			List<string> list = new List<string>(_requiredFiles.Values);
			writer.WriteList(list);
			writer.Write(_supportsDisplayFormOptimization);
			writer.Write(RequireStateForDisplayForm);
			_base64NodeNamesTable.Serialize(writer);
		}, null, null);
		_solutionStreams = null;
	}

	private void Deserialize(EnhancedBinaryReader reader, SolutionIdentity solutionIdForErrorsOnly)
	{
		Exception nonWatsonException = null;
		ULS.SendWatsonOnExceptionTag(1831954033u, ULSCat.msoulscat_formservices_runtime, "Solution deserialization failed with unhandled exception", fRethrowException: true, delegate
		{
			int num = reader.ReadInt32();
			if (num != SerializationVersion)
			{
				Monitoring.LogEventTag(1831954034u, MonitoringEvent.IpfsConvertedDataVersionMismatch, solutionIdForErrorsOnly.DisplayValue, SerializationVersion.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture));
				nonWatsonException = new InfoPathConvertedDataMismatchException();
			}
			else
			{
				_templateFingerprint = reader.ReadString();
				_perSolutionCanarySalt = reader.ReadByteArray();
				_perSolutionViewStateSalt = reader.ReadByteArray();
				_submitRuleSetName = reader.ReadStringOrNull();
				_extensionFunctionWithExpensiveLookupExists = reader.ReadBoolean();
				_tokenizedNameTable = new TokenizedNameTable(reader);
				foreach (ISolutionComponent component in _components)
				{
					if (component is BusinessLogicLoader)
					{
						try
						{
							component.Deserialize(reader);
						}
						catch (Exception exception)
						{
							Monitoring.LogExceptionTag(1831954036u, MonitoringEvent.IpfsBusinessLogicLoadException, this, exception);
							throw;
						}
					}
					else
					{
						component.Deserialize(reader);
					}
				}
				if (reader.ReadBoolean())
				{
					_dataSetValidation = new DataSetValidation(reader, this);
					if (Files != null)
					{
						Files.GetAndPopulateTemplateSeedFile();
					}
				}
				List<string> list = new List<string>();
				reader.ReadList(list);
				_requiredFiles = new SortedList<string, string>(list.Count, StringComparer.OrdinalIgnoreCase);
				foreach (string item in list)
				{
					_requiredFiles.Add(item, item);
				}
				_supportsDisplayFormOptimization = reader.ReadBoolean();
				RequireStateForDisplayForm = reader.ReadBoolean();
				_base64NodeNamesTable = new Base64NodeNamesTable(reader);
				_xPathManager.RemoveNonDeserializedXPaths();
			}
		}, null, null);
		if (nonWatsonException != null)
		{
			throw nonWatsonException;
		}
	}

	internal void EnsureFileData(SolutionFile solutionFile)
	{
		if (_solutionStreams != null)
		{
			solutionFile.DeserializeStream(_solutionStreams);
			return;
		}
		SolutionStreams streams = SolutionCache.GetStreams(Information.SolutionId);
		lock (_fileLoadingLock)
		{
			if (solutionFile.HasStreams())
			{
				return;
			}
			CollectFilesByTypeVisitor collectFilesByTypeVisitor = new CollectFilesByTypeVisitor(solutionFile);
			VisitSolutionFiles(collectFilesByTypeVisitor);
			if (collectFilesByTypeVisitor.DesiredType == BrowserType.None)
			{
				ULS.SendTraceTag(1831954037u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "On-demand loading of single file. solution {0}, file: {1}, size: {2}", Information.SolutionId.DisplayValue, solutionFile.Name, streams.OriginalStreamSize(solutionFile.Name));
				solutionFile.DeserializeStream(streams);
				return;
			}
			ULS.SendTraceTag(1831954038u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "On-demand loading of group of files. solution {0}, browser type: {1}", Information.SolutionId.DisplayValue, (int)collectFilesByTypeVisitor.DesiredType);
			foreach (SolutionFile item in collectFilesByTypeVisitor.MatchingFiles())
			{
				ULS.SendTraceTag(1831954039u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "On-demand loading of group of files - file names. file: {0}, size: {1}", item.Name, streams.OriginalStreamSize(item.Name));
				item.DeserializeStream(streams);
			}
		}
	}

	internal int Complexity()
	{
		return XPathManager.Complexity();
	}
}
