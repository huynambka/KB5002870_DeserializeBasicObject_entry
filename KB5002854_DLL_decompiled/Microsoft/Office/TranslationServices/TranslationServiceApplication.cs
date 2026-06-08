using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Local;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.TranslationServices.MachineTranslation;
using Microsoft.Office.TranslationServices.Messages;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Word.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("e97456d9-0e03-45b0-abdb-d0c4f715fc33")]
[ServiceBehavior(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/service")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TranslationServiceApplicationBackup]
public sealed class TranslationServiceApplication : ConversionServiceApplication, ITranslationServiceApplication, IConversionServiceApplication
{
	internal const int MaximumFileSizeMin = 100;

	internal const int MaximumBinaryFileSizeMax = 524288;

	internal const int MaximumTextFileSizeMax = 15360;

	internal const int MaximumBinaryFileSizeDefault = 51200;

	internal const int MaximumTextFileSizeDefault = 5120;

	internal const int MaximumWordCharacterCountMin = 10000;

	internal const int MaximumWordCharacterCountMax = 10000000;

	internal const int MaximumWordCharacterCountDefault = 500000;

	internal const int MaximumConnectionIdleTimeMin = 0;

	internal const int MaximumConnectionIdleTimeMax = 200000;

	internal const int MaximumConnectionIdleTimeDefault = 55000;

	internal const string ClassId = "ad07fa8a-d276-4218-a962-33cad610561f";

	internal const string VersionString = "1.0.0.0";

	[Persisted]
	private QueueDatabase m_database;

	[Persisted]
	private SortedSet<string> m_extensions;

	[Persisted]
	private string[] m_languages;

	[Persisted]
	private string m_machineTranslationClientId;

	[Persisted]
	private string m_machineTranslationCategory;

	[Persisted]
	private string m_machineTranslationWebProxyAddress;

	[Persisted]
	private string m_machineTranslationAddress;

	[Persisted]
	private bool m_disableBinaryFileScan;

	[Persisted]
	private int m_maxBinaryFileSize;

	[Persisted]
	private int m_maxTextFileSize;

	[Persisted]
	private int m_maxWordCharacterCount;

	[Persisted]
	private int m_maxConnectionIdleTime;

	public override QueueDatabase Database
	{
		get
		{
			return m_database;
		}
		internal set
		{
			m_database = value;
		}
	}

	public int TranslationsPerInstance
	{
		get
		{
			return base.ConversionsPerInstance;
		}
		set
		{
			base.ConversionsPerInstance = value;
		}
	}

	public int MaximumSyncTranslationRequests
	{
		get
		{
			return base.MaximumSyncConversionRequests;
		}
		set
		{
			base.MaximumSyncConversionRequests = value;
		}
	}

	public new TimeSpan TimerJobFrequency => base.TimerJobFrequency;

	public new TimeSpan KeepAliveTimeout
	{
		get
		{
			return base.KeepAliveTimeout;
		}
		set
		{
			base.KeepAliveTimeout = value;
		}
	}

	public TimeSpan MaximumTranslationTime
	{
		get
		{
			return base.MaximumConversionTime;
		}
		set
		{
			base.MaximumConversionTime = value;
		}
	}

	public int MaximumTranslationAttempts
	{
		get
		{
			return base.MaximumConversionAttempts;
		}
		set
		{
			base.MaximumConversionAttempts = value;
		}
	}

	public new int RecycleProcessThreshold
	{
		get
		{
			return base.RecycleProcessThreshold;
		}
		set
		{
			base.RecycleProcessThreshold = value;
		}
	}

	public new int TotalActiveProcesses
	{
		get
		{
			return base.TotalActiveProcesses;
		}
		set
		{
			base.TotalActiveProcesses = value;
		}
	}

	public new TimeSpan BatchWorkerTimeout
	{
		get
		{
			return base.BatchWorkerTimeout;
		}
		set
		{
			base.BatchWorkerTimeout = value;
		}
	}

	public new int JobExpirationDays
	{
		get
		{
			return base.JobExpirationDays;
		}
		set
		{
			base.JobExpirationDays = value;
		}
	}

	public new int MaximumItemsPerDay
	{
		get
		{
			return base.MaximumItemsPerDay;
		}
		set
		{
			base.MaximumItemsPerDay = value;
		}
	}

	public new int MaximumItemsPerPartitionPerDay
	{
		get
		{
			return base.MaximumItemsPerPartitionPerDay;
		}
		set
		{
			base.MaximumItemsPerPartitionPerDay = value;
		}
	}

	public new bool InterleaveItemsByPartition
	{
		get
		{
			return base.InterleaveItemsByPartition;
		}
		set
		{
			base.InterleaveItemsByPartition = value;
		}
	}

	public string MachineTranslationClientId
	{
		get
		{
			return m_machineTranslationClientId;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			m_machineTranslationClientId = value;
		}
	}

	public string MachineTranslationCategory
	{
		get
		{
			return m_machineTranslationCategory;
		}
		set
		{
			m_machineTranslationCategory = value;
		}
	}

	public string MachineTranslationWebProxyAddress
	{
		get
		{
			return m_machineTranslationWebProxyAddress;
		}
		set
		{
			if (value != null && (!Uri.TryCreate(value, UriKind.Absolute, out var result) || string.CompareOrdinal(result.Scheme, "http") != 0 || result.AbsolutePath.Length > 1 || result.Fragment.Length > 0 || result.Query.Length > 0))
			{
				throw new ArgumentException(ResourceHelper.GetString(LocStringId.InvalidWebProxyAddress));
			}
			m_machineTranslationWebProxyAddress = value;
		}
	}

	public string MachineTranslationAddress
	{
		get
		{
			return m_machineTranslationAddress;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!Uri.TryCreate(value, UriKind.Absolute, out var result) || (string.CompareOrdinal(result.Scheme, "https") != 0 && string.CompareOrdinal(result.Scheme, "http") != 0))
			{
				throw new ArgumentException(ResourceHelper.GetString(LocStringId.InvalidMachineTranslationAddress));
			}
			m_machineTranslationAddress = value;
		}
	}

	public bool DisableBinaryFileScan
	{
		get
		{
			return m_disableBinaryFileScan;
		}
		set
		{
			m_disableBinaryFileScan = value;
		}
	}

	public int MaximumBinaryFileSize
	{
		get
		{
			return m_maxBinaryFileSize;
		}
		set
		{
			if (value < 100 || value > 524288)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxBinaryFileSize = value;
		}
	}

	public int MaximumTextFileSize
	{
		get
		{
			return m_maxTextFileSize;
		}
		set
		{
			if (value < 100 || value > 15360)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxTextFileSize = value;
		}
	}

	public int MaximumWordCharacterCount
	{
		get
		{
			return m_maxWordCharacterCount;
		}
		set
		{
			if (value < 10000 || value > 10000000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxWordCharacterCount = value;
		}
	}

	public int MaximumConnectionIdleTime
	{
		get
		{
			return m_maxConnectionIdleTime;
		}
		set
		{
			if (value < 0 || value > 200000)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_maxConnectionIdleTime = value;
		}
	}

	public override string TypeName => ResourceHelper.GetString(LocStringId.ServiceAppTypeName);

	public override Guid ApplicationClassId => new Guid("ad07fa8a-d276-4218-a962-33cad610561f");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override SPAdministrationLink ManageLink => new SPAdministrationLink($"/_admin/TranslationServiceManage.aspx?id={((SPPersistedObject)this).Id:N}");

	public override SPAdministrationLink PropertiesLink => new SPAdministrationLink($"/_admin/TranslationServiceProperties.aspx?id={((SPPersistedObject)this).Id:N}");

	internal string[] Languages
	{
		get
		{
			return m_languages;
		}
		set
		{
			m_languages = value;
		}
	}

	internal string AppId
	{
		get
		{
			if (m_machineTranslationClientId.Length == 0)
			{
				return "2FECCABEFBE338CC16A089DE0E6B088161E1B40A";
			}
			return m_machineTranslationClientId;
		}
	}

	public TranslationServiceApplication()
	{
	}

	internal TranslationServiceApplication(string name, TranslationService service, QueueDatabase database, QueueJob queueJob, SPIisWebServiceApplicationPool appPool)
		: base(name, (SPIisWebService)(object)service, queueJob, appPool)
	{
		m_database = database;
		m_extensions = new SortedSet<string>(TranslationService.EnumerateFileExtensions());
		m_languages = new string[36]
		{
			"ar", "bg", "ca", "zh-Hans", "zh-Hant", "cs", "da", "nl", "en", "et",
			"fi", "fr", "de", "el", "he", "hi", "hu", "id", "it", "ja",
			"ko", "lv", "lt", "no", "pl", "pt", "ro", "ru", "sk", "sl",
			"es", "sv", "th", "tr", "uk", "vi"
		};
		MicrosoftTranslatorSettings microsoftTranslatorSettings = new MicrosoftTranslatorSettings();
		m_machineTranslationClientId = "";
		m_machineTranslationCategory = null;
		m_machineTranslationWebProxyAddress = microsoftTranslatorSettings.ProxyAddress;
		m_machineTranslationAddress = microsoftTranslatorSettings.ServiceAddress;
		m_disableBinaryFileScan = false;
		m_maxBinaryFileSize = 51200;
		m_maxTextFileSize = 5120;
		m_maxWordCharacterCount = 500000;
		m_maxConnectionIdleTime = 55000;
	}

	public override void Provision()
	{
		Microsoft.Office.ConversionServices.Log.TraceTag(1832482161u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "{0:T}: Begin provisioning", this);
		base.Provision();
		((TranslationService)(object)((SPPersistedObject)this).Parent).RunLanguageTimerJob();
		Microsoft.Office.ConversionServices.Log.TraceTag(1832482162u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "{0:T}: End provisioning ", this);
	}

	public override void Unprovision(bool deleteData)
	{
		Microsoft.Office.ConversionServices.Log.TraceTag(1832482163u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "{0:T}: Begin unprovisioning", this);
		base.Unprovision(deleteData);
		Microsoft.Office.ConversionServices.Log.TraceTag(1832482164u, Microsoft.Office.ConversionServices.Log.Category.ServiceInit, Microsoft.Office.ConversionServices.Log.Level.Info, "{0:T}: End unprovisioning", this);
	}

	GetConfigurationResponse ITranslationServiceApplication.GetConfiguration(GetConfigurationRequest request)
	{
		GetConfigurationResponse getConfigurationResponse = new GetConfigurationResponse();
		getConfigurationResponse.Languages = m_languages;
		getConfigurationResponse.Extensions = m_extensions.ToArray();
		getConfigurationResponse.MaxBinaryFileSize = m_maxBinaryFileSize * 1024;
		getConfigurationResponse.MaxTextFileSize = m_maxTextFileSize * 1024;
		return getConfigurationResponse;
	}

	internal override void AddWorkerSettings(LocalConversionItem convertRequest)
	{
		string parserType = GetParserType(convertRequest.InputTempFile);
		if (parserType != null)
		{
			convertRequest.AddWorkerSetting("transParserType", parserType);
		}
		convertRequest.AddWorkerSetting("transMaxSegmentLength", Microsoft.Office.Web.Common.RequestPipe.TranslationService.MaxSegmentLength);
		if (parserType != null && parserType.Contains("WordParser"))
		{
			convertRequest.AddWorkerSetting("wordDisableBinaryFileScan", m_disableBinaryFileScan);
			convertRequest.AddWorkerSetting("wordEnabledFormats", "docx,dotx,doc,dot,dotm,docm,rtf");
			convertRequest.AddWorkerSetting("Dpi", 96);
			convertRequest.AddWorkerSetting("transMaxCharacterCount", m_maxWordCharacterCount);
		}
		string extension = Path.GetExtension(convertRequest.InputTempFile).Substring(1).ToLowerInvariant();
		convertRequest.MaxInputFileSize = (TranslationService.IsBinaryFileExtension(extension) ? m_maxBinaryFileSize : m_maxTextFileSize) * 1024;
	}

	internal override void ReportCompletedConversion(LocalConversionItem convertRequest, Result? errorCode)
	{
		Microsoft.Office.ConversionServices.Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_TRANSLATIONSERVICESITEMSTRANSLATED, 1u);
		WriteToItemStream(convertRequest, errorCode);
		if (errorCode.HasValue && errorCode.Value != Result.NotFailed)
		{
			ReportFailedConversion(errorCode.Value);
		}
	}

	private void WriteToItemStream(LocalConversionItem convertRequest, Result? errorCode)
	{
		uint inputFileSize = (uint)convertRequest.InputFileSize;
		uint num = ((convertRequest.ConversionStopwatch != null) ? ((uint)convertRequest.ConversionStopwatch.Elapsed.TotalSeconds) : 0u);
		if (num > 1023)
		{
			num = 1023u;
		}
		uint num2 = (uint)convertRequest.TranslationRequestCount;
		if (num2 > 63)
		{
			num2 = 63u;
		}
		uint num3 = TranslationService.GetExtensionIndex(Path.GetExtension(convertRequest.OutputTempFile));
		if (num3 > 255)
		{
			num3 = 255u;
		}
		uint num4 = (uint)(errorCode.HasValue ? errorCode.Value : Result.NotFailed);
		if (num4 > 255)
		{
			num4 = 255u;
		}
		uint value = num | (num2 << 10) | (num3 << 16) | (num4 << 24);
		Microsoft.Office.ConversionServices.Log.SqmDataPointSafely2(SQM.AddTo2WideStream, SQMDP.DATAID_TRANSLATIONSERVICESITEMSTREAM, inputFileSize, value);
	}

	private void ReportFailedConversion(Result result)
	{
		Microsoft.Office.ConversionServices.Log.SqmDataPointSafely1(SQM.DpIncrement, SQMDP.DATAID_TRANSLATIONSERVICESITEMSFAILED, 1u);
		if (result == Result.TranslationServiceUnavailable)
		{
			Microsoft.Office.ConversionServices.Log.Event.MachineTranslationFailure.Send(((SPPersistedObject)this).Name);
		}
		if (result == Result.UnknownFailure)
		{
			Microsoft.Office.ConversionServices.Log.Event.UnexpectedWorkerFailure.Send(((SPPersistedObject)this).Name);
		}
	}

	public void EnableFileExtension(string fileExtension)
	{
		if (fileExtension == null)
		{
			throw new ArgumentNullException("fileExtension");
		}
		fileExtension = fileExtension.ToLowerInvariant();
		if (TranslationService.GetParserForFileExtension(fileExtension) == null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.FileExtensionNotSupported, fileExtension));
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137239u, Microsoft.Office.ConversionServices.Log.Category.ObjectModel, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T}: Enabling extension '{1}'", this, fileExtension);
		m_extensions.Add(fileExtension);
	}

	public void DisableFileExtension(string fileExtension)
	{
		if (fileExtension == null)
		{
			throw new ArgumentNullException("fileExtension");
		}
		fileExtension = fileExtension.ToLowerInvariant();
		if (TranslationService.GetParserForFileExtension(fileExtension) == null)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.FileExtensionNotSupported, fileExtension));
		}
		Microsoft.Office.ConversionServices.Log.TraceTag(137240u, Microsoft.Office.ConversionServices.Log.Category.ObjectModel, Microsoft.Office.ConversionServices.Log.Level.Verbose, "{0:T}: Disabling extension '{1}'", this, fileExtension);
		m_extensions.Remove(fileExtension);
	}

	public void SetEnabledFileExtensions(IEnumerable<string> fileExtensions)
	{
		SortedSet<string> sortedSet = new SortedSet<string>();
		if (fileExtensions != null)
		{
			foreach (string fileExtension in fileExtensions)
			{
				string text = ((fileExtension == null) ? "" : fileExtension.ToLowerInvariant());
				if (TranslationService.GetParserForFileExtension(text) == null)
				{
					throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.FileExtensionNotSupported, fileExtension));
				}
				sortedSet.Add(text);
			}
		}
		m_extensions = sortedSet;
	}

	public IEnumerable<string> EnumerateEnabledFileExtensions()
	{
		return m_extensions;
	}

	internal bool IsFileExtensionEnabled(string fileExtension)
	{
		return m_extensions.Contains(fileExtension);
	}

	internal string GetParserType(string file)
	{
		string extension = Path.GetExtension(file);
		if (extension == null)
		{
			return null;
		}
		extension = extension.Substring(1).ToLowerInvariant();
		if (!m_extensions.Contains(extension))
		{
			return null;
		}
		Type parserForFileExtension = TranslationService.GetParserForFileExtension(extension);
		if (!(parserForFileExtension == null))
		{
			return parserForFileExtension.AssemblyQualifiedName;
		}
		return null;
	}

	internal MicrosoftTranslatorSettings GetMicrosoftTranslatorSettings()
	{
		MicrosoftTranslatorSettings microsoftTranslatorSettings = new MicrosoftTranslatorSettings();
		microsoftTranslatorSettings.GetAppId = () => AppId;
		microsoftTranslatorSettings.ProxyAddress = m_machineTranslationWebProxyAddress;
		microsoftTranslatorSettings.ServiceAddress = m_machineTranslationAddress;
		return microsoftTranslatorSettings;
	}
}
