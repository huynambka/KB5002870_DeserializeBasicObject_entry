using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceModel;
using System.Threading;
using Microsoft.Ceres.ContentEngine.Services.SubmissionService;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Feeding;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[Guid("0FF1CE16-0041-0000-0000-000000000000")]
[ProgId("OSearch16.CSSFeedersManager")]
internal class CSSFeedersManager : MarshalByRefObject, ICSSFeedersManager
{
	private const string URL_ATTR_1 = "B725F130-47EF-101A-A5F1-02608C9EEBAC:#11";

	private const string URL_ATTR_2 = "49691C90-7E17-101A-A91C-08002B2ECDA9:#9";

	private const string URL_ATTR_3 = "70EB7A10-55D9-11CF-B75B-00AA0051FE20:#2";

	private const string PID_STG_WRITETIME = "B725F130-47EF-101A-A5F1-02608C9EEBAC:#14";

	private const string SERVICE_ACCOUNT_READ_PERMISSION = "349F7282-1BC9-4471-970C-A4A879A3477D:-1";

	private const string CORRELATIONID = "correlationid";

	private const string SECURITY_DESCRIPTOR_NT = "docaclms";

	private const string SECURITY_DESCRIPTOR_CLAIMS = "spacl";

	private const char ID_SEPARATOR = ',';

	private const string ALLACCESS = "grantaccesstoall";

	private const int m_NumberOfDocumentBuckets = 256;

	private const int m_sizeOfOutstandingDocumentsPerFlowInMegs = 20;

	private Uri[] m_CssNodes;

	private double[] m_numberOfCSSFeedersPerFlowPerCPU = new double[2];

	private int[] m_numberOfCSSFeedersPerFlow = new int[2];

	private ReaderWriterLockSlim m_rwlCSSFeeders = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private Dictionary<string, List<CSSFeeder>>[] m_CSSFeeders = new Dictionary<string, List<CSSFeeder>>[2];

	private string m_serviceAccount = WindowsIdentity.GetCurrent().Name;

	private EndpointIdentity m_serviceIdentity;

	private SecurityMode m_securityMode = SecurityMode.Transport;

	public static string ProtocolPrefix = "ssic://";

	public static uint CONTENTPI_E_RETRY = 2147749241u;

	public static uint CONTENTPI_E_RETRY_LIMIT = 2147749269u;

	private ReaderWriterLockSlim[] m_rwlOpenedDocuments = new ReaderWriterLockSlim[256];

	private Dictionary<string, CTSDocument>[] m_openedDocuments = new Dictionary<string, CTSDocument>[256];

	private ReaderWriterLockSlim[] m_rwlReadyDocuments = new ReaderWriterLockSlim[2];

	private Dictionary<string, List<CTSDocument>>[] m_readyDocuments = new Dictionary<string, List<CTSDocument>>[2];

	private Dictionary<string, long>[] m_readyDocumentsSize = new Dictionary<string, long>[2];

	private Dictionary<string, DateTime>[] m_LastDocumentSubmitTime = new Dictionary<string, DateTime>[2];

	private int m_FlowInactivityTimeout = 1200;

	private List<List<CTSDocument>>[] m_readyBatches = new List<List<CTSDocument>>[2];

	private long[] m_numberReadyDocuments = new long[2];

	private long[] m_numberDocumentsInPlugin = new long[2];

	private double m_maxBatchSizeInMegs = 5.0;

	private int m_maxNumberOfDocsInBatch = 1000;

	private int m_maxTimeBeforeSubmissionsInSeconds = 10;

	private DateTime[] m_lastSubmissionTime = new DateTime[2];

	private List<string> m_failedCSS = new List<string>();

	private ReaderWriterLockSlim m_rwlCallback = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	private ICompleteDocument m_callback;

	private int m_maxCSSFeederIdleCounter = 6000;

	private int m_numberOfSubmitAttempts = 2;

	private int m_numberOfSubmitRetries = 1;

	private int m_numberOfRetriesTimedOutSession = 1;

	private int m_numberOfRetriesTimedOutDocument = 1;

	private int m_numberOfRetriesSubmittedWithTimedOutDocument = 2;

	private int m_numberOfRetriesTransientErrors = 1;

	private int m_numberOfRetriesInPluginInfiniteRetryErrors = 2;

	private int m_sessionNotRespondingTimeInSeconds = 1200;

	private int m_documentLostTimeInSeconds_FirstAttempt = 3600;

	private int m_documentLostTimeInSeconds_SecondAttempt = 1800;

	private ManualResetEvent shutdownEvent = new ManualResetEvent(initialState: false);

	private bool m_DebugFlow;

	private bool m_bInitialized;

	private Random rand = new Random();

	private int m_traceCounter;

	private bool m_perfcountersEnabled;

	private ULSPerfmonInstance[] m_perfmonInstances = new ULSPerfmonInstance[2];

	private object m_totalSubmitsLock = new object();

	private long m_totalSubmits;

	private object m_totalCallbacksLock = new object();

	private long m_totalCallbacks;

	private int m_activityReportMultiplier = 5000;

	private Thread m_internalPingThread;

	private string m_researchFolder = string.Empty;

	private bool m_skipSubmit;

	private string m_componentName = string.Empty;

	private string[] m_feederGroupNames = new string[2] { "Regular Crawl", "Continuous Crawl" };

	private int m_numberActiveFeederGroups = 2;

	private int[] documentIdsForTrace;

	internal Uri[] CSSNodes => m_CssNodes;

	internal SecurityMode SecurityMode => m_securityMode;

	internal EndpointIdentity ServiceIdentity => m_serviceIdentity;

	internal string ComponentName => m_componentName;

	internal int NumberOfSubmitAttempts => m_numberOfSubmitAttempts;

	internal int NumberOfSubmitRetries => m_numberOfSubmitRetries;

	internal int NumberOfRetriesTimedOutSession => m_numberOfRetriesTimedOutSession;

	internal int NumberOfRetriesTimedOutDocument => m_numberOfRetriesTimedOutDocument;

	internal int NumberOfRetriesSubmittedWithTimedOutDocument => m_numberOfRetriesSubmittedWithTimedOutDocument;

	internal int NumberOfRetriesTransientErrors => m_numberOfRetriesTransientErrors;

	internal int NumberOfRetriesInPluginInfiniteRetryErrors => m_numberOfRetriesInPluginInfiniteRetryErrors;

	internal int SessionNotRespondingTimeInSeconds => m_sessionNotRespondingTimeInSeconds;

	internal int SizeOfOutstandingDocumentsPerFlowInMegs => 20;

	internal int DocumentLostTimeInSeconds_FirstAttempt => m_documentLostTimeInSeconds_FirstAttempt;

	internal int DocumentLostTimeInSeconds_SecondAttempt => m_documentLostTimeInSeconds_SecondAttempt;

	internal bool SkipSubmit => m_skipSubmit;

	public CSSFeedersManager()
	{
		ULS.SendTraceTag(4072086u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::CSSFeedersManager: is called from the process running as {0}", m_serviceAccount);
		m_serviceIdentity = EndpointIdentity.CreateUpnIdentity(m_serviceAccount);
	}

	public void Init(string addresses, ICompleteDocument onCompletion, int numberOfCSSFeedersPerFlowForRegularCrawl, double numberOfCSSFeedersPerFlowPerCPUForRegularCrawl, int numberOfCSSFeedersPerFlowForContinuousCrawl, double numberOfCSSFeedersPerFlowPerCPUForContinuousCrawl, string debugDocumentIds)
	{
		if (string.IsNullOrEmpty(addresses))
		{
			throw new ExeptionWithHResult(2147749326L);
		}
		ULS.SendTraceTag(4072087u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Init: addresses = {0}", addresses);
		for (int i = 0; i < 256; i++)
		{
			m_rwlOpenedDocuments[i] = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
			m_openedDocuments[i] = new Dictionary<string, CTSDocument>();
		}
		for (int j = 0; j < m_numberActiveFeederGroups; j++)
		{
			m_CSSFeeders[j] = new Dictionary<string, List<CSSFeeder>>();
			m_rwlReadyDocuments[j] = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
			m_readyDocuments[j] = new Dictionary<string, List<CTSDocument>>();
			m_readyBatches[j] = new List<List<CTSDocument>>();
			m_readyDocumentsSize[j] = new Dictionary<string, long>();
			m_LastDocumentSubmitTime[j] = new Dictionary<string, DateTime>();
			m_numberReadyDocuments[j] = 0L;
			m_numberDocumentsInPlugin[j] = 0L;
		}
		m_numberOfCSSFeedersPerFlow[0] = numberOfCSSFeedersPerFlowForRegularCrawl;
		m_numberOfCSSFeedersPerFlowPerCPU[0] = numberOfCSSFeedersPerFlowPerCPUForRegularCrawl;
		m_numberOfCSSFeedersPerFlow[1] = numberOfCSSFeedersPerFlowForContinuousCrawl;
		m_numberOfCSSFeedersPerFlowPerCPU[1] = numberOfCSSFeedersPerFlowPerCPUForContinuousCrawl;
		string[] array = addresses.Split(',');
		m_CssNodes = new Uri[array.Length];
		for (int k = 0; k < array.Length; k++)
		{
			m_CssNodes[k] = new Uri(array[k]);
		}
		m_rwlCallback.EnterWriteLock();
		m_callback = onCompletion;
		m_rwlCallback.ExitWriteLock();
		m_internalPingThread = new Thread(InternalPingThread);
		if (m_internalPingThread == null)
		{
			throw new ExeptionWithHResult(2147942414L);
		}
		m_internalPingThread.Start();
		m_bInitialized = true;
		if (string.IsNullOrEmpty(debugDocumentIds))
		{
			return;
		}
		string[] array2 = debugDocumentIds.Split(',');
		if (array2 != null && array2.Length > 0)
		{
			documentIdsForTrace = Array.ConvertAll(array2, (string id) => int.TryParse(id.Trim(), out var result) ? result : (-1));
		}
	}

	public void EnablePerfCounters(string componentName)
	{
		if (string.IsNullOrEmpty(componentName))
		{
			return;
		}
		try
		{
			for (int i = 0; i < m_numberActiveFeederGroups; i++)
			{
				m_perfmonInstances[i] = new ULSPerfmonInstance(POID.MssContentPIInstance_Obj, componentName + " -" + m_feederGroupNames[i]);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072088u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Init: failed to initialize perf counters, exeption {0}", ex.Message);
			throw;
		}
		m_componentName = componentName;
		m_perfcountersEnabled = true;
		ResetPerfCounters();
	}

	internal void ResetPerfCounters()
	{
		for (int i = 0; i < m_numberActiveFeederGroups; i++)
		{
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchDocumentCount, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchDocumentCount_recent, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchSize, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchSize_recent, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgCallbackTime, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgCallbackTime_recent, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgSubmitTime, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgSubmitTime_recent, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIBatchesReadyByDocumentCount, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIBatchesReadyBySize, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIBatchesReadyByTimeout, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIBatchesSingleDocument, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICSSReconnects, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICTSSessionRefresh, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICTSSessionCreated, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICTSSessionClosed, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICTSSessionLost, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICTSSessionDocumentLost, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPICTSSessionNoCallbacks, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIDocumentsFailedCallback, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIDocumentsFailedInSubmit, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIDocumentsLost, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIDocumentsRetriesAfterFailedSubmit, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIDocumentsRetriesAfterTransientError, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIItemsReady, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIItemsSubmitted, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIItemsDone, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIItemsInPlugin, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIMetadataBytes, 0L);
			m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIDocumentBytes, 0L);
		}
	}

	public void EnableResearch(string researchFolder)
	{
		m_researchFolder = researchFolder;
	}

	public void TurnSkipSubmit()
	{
		m_skipSubmit = true;
	}

	private int GetFeederIndex(int feedersGroupType)
	{
		return rand.Next(m_numberOfCSSFeedersPerFlow[feedersGroupType]);
	}

	internal void ResetServiceIdentityToDefault()
	{
		m_serviceAccount = string.Empty;
		m_serviceIdentity = EndpointIdentity.CreateUpnIdentity(m_serviceAccount);
	}

	internal int GetNumberOfCSSFeedersPerFlow(int feedersGroup)
	{
		return m_numberOfCSSFeedersPerFlow[feedersGroup];
	}

	internal void SetNumberOfCSSFeedersPerFlow(int feedersGroup, int value)
	{
		m_numberOfCSSFeedersPerFlow[feedersGroup] = value;
	}

	internal double GetNumberOfCSSFeedersPerFlowPerCPU(int feedersGroup)
	{
		return m_numberOfCSSFeedersPerFlowPerCPU[feedersGroup];
	}

	public void CreateDocument(int docID, string strDocID)
	{
		ULS.SendTraceTag(4072089u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeedersManager::CreateDocument: docID = {0} strDocID = {1} ", docID, strDocID);
		if (GetWriterLock(m_rwlOpenedDocuments[docID % 256]))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		try
		{
			m_openedDocuments[docID % 256].Remove(strDocID);
			m_openedDocuments[docID % 256].Add(strDocID, new CTSDocument(strDocID));
			m_openedDocuments[docID % 256][strDocID].ResearchFolder = m_researchFolder;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072090u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::CreateDocument: exception caught: " + ex.Message);
			throw new ExeptionWithHResult(2147749326L);
		}
		finally
		{
			m_rwlOpenedDocuments[docID % 256].ExitWriteLock();
		}
	}

	public static long StringSize(string str)
	{
		return 24 + SizeEstimates.String(str);
	}

	public void SetProperty(int docID, string strDocID, string propertyName, int iVarType, object variantValue)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(4072091u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName is null or empty", docID, strDocID);
			throw new ExeptionWithHResult(2147749326L);
		}
		if (propertyName == "B725F130-47EF-101A-A5F1-02608C9EEBAC:#11" || propertyName == "70EB7A10-55D9-11CF-B75B-00AA0051FE20:#2")
		{
			if (GetReaderLock(m_rwlOpenedDocuments[docID % 256]))
			{
				throw new ExeptionWithHResult(2147749155L);
			}
			bool flag2 = !m_openedDocuments[docID % 256][strDocID].Properties.ContainsKey("49691C90-7E17-101A-A91C-08002B2ECDA9:#9");
			m_rwlOpenedDocuments[docID % 256].ExitReadLock();
			if (flag2)
			{
				SetProperty(docID, strDocID, "49691C90-7E17-101A-A91C-08002B2ECDA9:#9", iVarType, variantValue);
			}
		}
		if (propertyName == "349F7282-1BC9-4471-970C-A4A879A3477D:-1")
		{
			m_openedDocuments[docID % 256][strDocID].ServiceAccountReadPermission = true;
			return;
		}
		if (propertyName == "correlationid")
		{
			if (variantValue != null)
			{
				m_openedDocuments[docID % 256][strDocID].CorrelationId = (string)variantValue;
			}
			return;
		}
		bool flag3 = false;
		if (GetReaderLock(m_rwlOpenedDocuments[docID % 256]))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		try
		{
			ULS.SendTraceTag(4072092u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.VerboseEx, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} iVarType = {3}", docID, strDocID, propertyName, iVarType);
			if (propertyName == "B725F130-47EF-101A-A5F1-02608C9EEBAC:#14" && m_openedDocuments[docID % 256][strDocID].Properties.ContainsKey(propertyName))
			{
				return;
			}
			if (!m_openedDocuments[docID % 256][strDocID].Properties.ContainsKey(propertyName))
			{
				m_openedDocuments[docID % 256][strDocID].Properties.Add(propertyName, new VariantProperties());
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += StringSize(propertyName);
			}
			else if (m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type != (VarEnum)iVarType)
			{
				return;
			}
			if (propertyName == "49691C90-7E17-101A-A91C-08002B2ECDA9:#9")
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Clear();
			}
			switch ((VarEnum)iVarType)
			{
			case VarEnum.VT_I1:
			case VarEnum.VT_UI1:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((int)Convert.ToByte(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072093u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 4);
				}
				break;
			case VarEnum.VT_UI2:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((int)Convert.ToUInt16(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072094u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 4);
				}
				break;
			case VarEnum.VT_I2:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((int)Convert.ToInt16(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072095u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 4);
				}
				break;
			case VarEnum.VT_UI4:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToUInt32(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072096u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 4);
				}
				break;
			case VarEnum.VT_I4:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToInt32(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072097u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 4);
				}
				break;
			case VarEnum.VT_UI8:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToUInt64(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 24L;
				if (flag3)
				{
					ULS.SendTraceTag(4072098u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 8);
				}
				break;
			case VarEnum.VT_I8:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToInt64(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 24L;
				if (flag3)
				{
					ULS.SendTraceTag(4072099u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 8);
				}
				break;
			case VarEnum.VT_R4:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((float)variantValue);
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072128u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 4);
				}
				break;
			case VarEnum.VT_R8:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToDouble(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 24L;
				if (flag3)
				{
					ULS.SendTraceTag(4072129u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 8);
				}
				break;
			case VarEnum.VT_BOOL:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToBoolean(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 17L;
				if (flag3)
				{
					ULS.SendTraceTag(4072130u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 1);
				}
				break;
			case VarEnum.VT_DATE:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(Convert.ToDateTime(variantValue));
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 32L;
				if (flag3)
				{
					ULS.SendTraceTag(4072131u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 8 + 8);
				}
				break;
			case VarEnum.VT_BSTR:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((string)variantValue);
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += StringSize((string)variantValue);
				if (flag3)
				{
					ULS.SendTraceTag(4072132u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + StringSize((string)variantValue));
				}
				break;
			case (VarEnum)8208:
			case (VarEnum)8209:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				byte[] array4 = (byte[])variantValue;
				for (int l = 0; l < array4.Length; l++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((int)array4[l]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array4.Length * 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072133u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array4.Length * 20L);
				}
				break;
			}
			case (VarEnum)8194:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				short[] array12 = (short[])variantValue;
				for (int num7 = 0; num7 < array12.Length; num7++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((int)array12[num7]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array12.Length * 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072134u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array12.Length * 20L);
				}
				break;
			}
			case (VarEnum)8210:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				ushort[] array10 = (ushort[])variantValue;
				for (int num5 = 0; num5 < array10.Length; num5++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((int)array10[num5]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array10.Length * 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072135u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array10.Length * 20L);
				}
				break;
			}
			case (VarEnum)8195:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I4;
				int[] array7 = (int[])variantValue;
				for (int num2 = 0; num2 < array7.Length; num2++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array7[num2]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array7.Length * 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072136u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array7.Length * 20L);
				}
				break;
			}
			case (VarEnum)8211:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_UI4;
				uint[] array5 = (uint[])variantValue;
				for (int m = 0; m < array5.Length; m++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array5[m]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array5.Length * 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072137u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array5.Length * 20L);
				}
				break;
			}
			case (VarEnum)8212:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_I8;
				long[] array2 = (long[])variantValue;
				for (int j = 0; j < array2.Length; j++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array2[j]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array2.Length * 24L;
				if (flag3)
				{
					ULS.SendTraceTag(4072138u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array2.Length * 24L);
				}
				break;
			}
			case (VarEnum)8213:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_UI8;
				ulong[] array11 = (ulong[])variantValue;
				for (int num6 = 0; num6 < array11.Length; num6++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array11[num6]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array11.Length * 24L;
				if (flag3)
				{
					ULS.SendTraceTag(4072139u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array11.Length * 24L);
				}
				break;
			}
			case (VarEnum)8196:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_R4;
				float[] array9 = (float[])variantValue;
				for (int num4 = 0; num4 < array9.Length; num4++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array9[num4]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array9.Length * 20L;
				if (flag3)
				{
					ULS.SendTraceTag(4072140u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array9.Length * 20L);
				}
				break;
			}
			case (VarEnum)8197:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_R8;
				double[] array8 = (double[])variantValue;
				for (int num3 = 0; num3 < array8.Length; num3++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array8[num3]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array8.Length * 24L;
				if (flag3)
				{
					ULS.SendTraceTag(4072141u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array8.Length * 24L);
				}
				break;
			}
			case (VarEnum)8203:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_BOOL;
				bool[] array6 = (bool[])variantValue;
				for (int n = 0; n < array6.Length; n++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array6[n]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array6.Length * 17L;
				if (flag3)
				{
					ULS.SendTraceTag(4072142u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array6.Length * 17L);
				}
				break;
			}
			case (VarEnum)8199:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_DATE;
				DateTime[] array3 = (DateTime[])variantValue;
				for (int k = 0; k < array3.Length; k++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array3[k]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += (long)array3.Length * 32L;
				if (flag3)
				{
					ULS.SendTraceTag(4072143u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + (long)array3.Length * 32L);
				}
				break;
			}
			case (VarEnum)8200:
			{
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_BSTR;
				string[] array = (string[])variantValue;
				long num = 0L;
				for (int i = 0; i < array.Length; i++)
				{
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(array[i]);
					num += StringSize(array[i]);
				}
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += num;
				if (flag3)
				{
					ULS.SendTraceTag(4072144u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + num);
				}
				break;
			}
			case VarEnum.VT_BLOB:
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = (VarEnum)iVarType;
				m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add((byte[])variantValue);
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += 32 + SizeEstimates.ValueArray<byte>(1L, (byte[])variantValue);
				if (flag3)
				{
					ULS.SendTraceTag(4072145u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: docID = {0} , strDocID = {1} propertyName = {2} size = {3}", docID, strDocID, propertyName, StringSize(propertyName) + 16 + 8 + 8 + SizeEstimates.ValueArray<byte>(1L, (byte[])variantValue));
				}
				break;
			default:
				ULS.SendTraceTag(4072146u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: unsupported property type docID = {0} , strDocID = {1} propertyName = {2} iVarType = {3}", docID, strDocID, propertyName, iVarType);
				break;
			case (VarEnum)8204:
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072147u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetProperty: exception caught: " + ex.Message);
			throw new ExeptionWithHResult(2147749326L);
		}
		finally
		{
			m_rwlOpenedDocuments[docID % 256].ExitReadLock();
		}
	}

	public void SetBLOB(int docID, string strDocID, string propertyName, byte[] propertyValue)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(4072148u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetBLOB: docID = {0} , strDocID = {1} propertyName is null or empty", docID, strDocID);
			throw new ExeptionWithHResult(2147749326L);
		}
		ULS.SendTraceTag(4072149u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.VerboseEx, "CSSFeedersManager::SetBLOB: docID = {0} , strDocID = {1} propertyName = {2} ", docID, strDocID, propertyName);
		if (propertyValue == null)
		{
			ULS.SendTraceTag(4072150u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetBLOB: docID = {0} , strDocID = {1} propertyName = {2} , propertyValue is null ", docID, strDocID, propertyName);
			throw new ExeptionWithHResult(2147749326L);
		}
		if (GetReaderLock(m_rwlOpenedDocuments[docID % 256]))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		try
		{
			if (!m_openedDocuments[docID % 256][strDocID].Properties.ContainsKey(propertyName))
			{
				m_openedDocuments[docID % 256][strDocID].Properties.Add(propertyName, new VariantProperties());
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += StringSize(propertyName);
			}
			else if (m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type != VarEnum.VT_BLOB)
			{
				return;
			}
			if (propertyName == "docaclms" || propertyName == "spacl")
			{
				if (propertyValue.Length > 0)
				{
					m_openedDocuments[docID % 256][strDocID].Properties.Remove("grantaccesstoall");
				}
				if (m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Count > 0)
				{
					byte[] array = (byte[])m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values[0];
					if (array.Length != 0)
					{
						return;
					}
					m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Clear();
				}
			}
			m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_BLOB;
			m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(propertyValue);
			m_openedDocuments[docID % 256][strDocID].SizeInBytes += 32 + SizeEstimates.ValueArray<byte>(1L, propertyValue);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072151u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetBlob: exception caught: " + ex.Message);
			throw new ExeptionWithHResult(2147749326L);
		}
		finally
		{
			m_rwlOpenedDocuments[docID % 256].ExitReadLock();
		}
	}

	public void SetGuid(int docID, string strDocID, string propertyName, Guid propertyValue)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			ULS.SendTraceTag(4072152u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetGuid: docID = {0} , strDocID = {1} propertyName is null or empty", docID, strDocID);
			throw new ExeptionWithHResult(2147749326L);
		}
		ULS.SendTraceTag(4072153u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.VerboseEx, "CSSFeedersManager::SetGuid: docID = {0} , strDocID = {1} propertyName = {2} ", docID, strDocID, propertyName);
		if (GetReaderLock(m_rwlOpenedDocuments[docID % 256]))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		try
		{
			if (!m_openedDocuments[docID % 256][strDocID].Properties.ContainsKey(propertyName))
			{
				m_openedDocuments[docID % 256][strDocID].Properties.Add(propertyName, new VariantProperties());
				m_openedDocuments[docID % 256][strDocID].SizeInBytes += StringSize(propertyName);
			}
			else if (m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type != VarEnum.VT_CLSID)
			{
				return;
			}
			m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_type = VarEnum.VT_CLSID;
			m_openedDocuments[docID % 256][strDocID].Properties[propertyName].m_values.Add(propertyValue);
			m_openedDocuments[docID % 256][strDocID].SizeInBytes += 32L;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072155u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SetGuid: exception caught: " + ex.Message);
			throw new ExeptionWithHResult(2147749326L);
		}
		finally
		{
			m_rwlOpenedDocuments[docID % 256].ExitReadLock();
		}
	}

	private bool GetReaderLock(ReaderWriterLockSlim rwlock)
	{
		if (shutdownEvent.WaitOne(0))
		{
			return true;
		}
		rwlock.TryEnterReadLock(-1);
		if (shutdownEvent.WaitOne(0))
		{
			rwlock.ExitReadLock();
			return true;
		}
		return false;
	}

	private bool GetWriterLock(ReaderWriterLockSlim rwlock)
	{
		if (shutdownEvent.WaitOne(0))
		{
			return true;
		}
		rwlock.TryEnterWriteLock(-1);
		if (shutdownEvent.WaitOne(0))
		{
			rwlock.ExitWriteLock();
			return true;
		}
		return false;
	}

	private bool CreateFeedersForFlowIfNeeded(string crawlerFlow, int feedersGroupType)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		CSSFeeder cSSFeeder = null;
		Dictionary<string, List<CSSFeeder>> dictionary = m_CSSFeeders[feedersGroupType];
		if (GetReaderLock(m_rwlCSSFeeders))
		{
			return false;
		}
		try
		{
			if (dictionary.ContainsKey(crawlerFlow) && dictionary[crawlerFlow].Count == m_numberOfCSSFeedersPerFlow[feedersGroupType])
			{
				for (int i = 0; i < m_numberOfCSSFeedersPerFlow[feedersGroupType]; i++)
				{
					dictionary[crawlerFlow][i].Ping();
				}
				return true;
			}
		}
		finally
		{
			m_rwlCSSFeeders.ExitReadLock();
		}
		bool flag = m_numberOfCSSFeedersPerFlow[feedersGroupType] == -1;
		if (GetWriterLock(m_rwlCSSFeeders))
		{
			return false;
		}
		try
		{
			int num = (dictionary.ContainsKey(crawlerFlow) ? dictionary[crawlerFlow].Count : 0);
			if (m_numberOfCSSFeedersPerFlow[feedersGroupType] == -1 && num > 0)
			{
				return false;
			}
			if (!dictionary.ContainsKey(crawlerFlow) || dictionary[crawlerFlow].Count != m_numberOfCSSFeedersPerFlow[feedersGroupType])
			{
				FeedingSessionSettings val = new FeedingSessionSettings();
				val.MaxLatency = TimeSpan.Zero;
				val.PerformancePolicy = (PerformancePolicy)0;
				val.Properties = new Dictionary<string, string>();
				val.Flow = crawlerFlow;
				val.FlowInput = null;
				val.Causality = (Causality)2;
				val.NodeSet = null;
				val.DocumentIdField = "id";
				val.CallbackLevel = (CallbackLevel)2;
				val.DebugFlow = m_DebugFlow;
				FeedingSessionSettings wcfSettings = val;
				List<CSSFeeder> list = new List<CSSFeeder>();
				try
				{
					int num2 = m_numberOfCSSFeedersPerFlow[feedersGroupType];
					if (dictionary.ContainsKey(crawlerFlow))
					{
						num2 -= dictionary[crawlerFlow].Count;
					}
					for (int j = 0; j < num2 || (m_numberOfCSSFeedersPerFlow[feedersGroupType] == -1 && list.Count == 0); j++)
					{
						try
						{
							cSSFeeder = new CSSFeeder(this, wcfSettings, feedersGroupType);
						}
						catch (OutOfMemoryException)
						{
							ULS.SendTraceTag(4072156u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "CSSFeedersManager::GetFeeder: out of memory exception in CSSFeeder constructor");
							throw new ExeptionWithHResult(2147942414L);
						}
						list.Add(cSSFeeder);
					}
					ULS.SendTraceTag(4072157u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "CSSFeedersManager::GetFeeder: created new set of CSSFeeders for the flow {0} awaiting initialization", crawlerFlow);
				}
				catch (ExeptionWithHResult)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4072158u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "CSSFeedersManager::GetFeeder: exception caught while trying to connect: " + ex2.Message);
					throw;
				}
				if (dictionary.ContainsKey(crawlerFlow))
				{
					dictionary[crawlerFlow].AddRange(list);
				}
				else
				{
					dictionary.Add(crawlerFlow, list);
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4072159u, ULSCat.msoulscat_SEARCH_Common, ULSTraceLevel.High, "CSSFeedersManager::GetFeeder: exception caught while trying to connect: " + ex3.Message);
			int num3 = (dictionary.ContainsKey(crawlerFlow) ? dictionary[crawlerFlow].Count : 0);
			if (!flag && num3 > 0)
			{
				return true;
			}
			return false;
		}
		finally
		{
			m_rwlCSSFeeders.ExitWriteLock();
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	public void NeedToCreateFeeder(int docID, string strDocID, string crawlerFlow, int feedersGroupType, out int bNeedToCreate)
	{
		bNeedToCreate = 1;
		Dictionary<string, List<CSSFeeder>> dictionary = m_CSSFeeders[feedersGroupType];
		if (GetReaderLock(m_rwlCSSFeeders))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		try
		{
			if (dictionary.ContainsKey(crawlerFlow))
			{
				bNeedToCreate = 0;
			}
		}
		finally
		{
			m_rwlCSSFeeders.ExitReadLock();
		}
	}

	public void ItemStatus(int docID, out string status)
	{
		status = string.Empty;
		for (int i = 0; i < m_numberActiveFeederGroups; i++)
		{
			if (GetReaderLock(m_rwlReadyDocuments[i]))
			{
				return;
			}
			try
			{
				foreach (string key in m_readyDocuments[i].Keys)
				{
					foreach (CTSDocument item in m_readyDocuments[i][key])
					{
						if (item.DocID == ProtocolPrefix + docID)
						{
							status = "Document is in ready queue waiting to be placed in batch";
							return;
						}
					}
				}
			}
			finally
			{
				m_rwlReadyDocuments[i].ExitReadLock();
			}
		}
		for (int j = 0; j < m_numberActiveFeederGroups; j++)
		{
			lock (m_readyBatches[j])
			{
				foreach (List<CTSDocument> item2 in m_readyBatches[j])
				{
					foreach (CTSDocument item3 in item2)
					{
						if (item3.DocID == ProtocolPrefix + docID)
						{
							status = "Document is in batch wating to be submitted";
							return;
						}
					}
				}
			}
		}
		for (int k = 0; k < m_numberActiveFeederGroups; k++)
		{
			if (GetReaderLock(m_rwlCSSFeeders))
			{
				break;
			}
			try
			{
				foreach (KeyValuePair<string, List<CSSFeeder>> item4 in m_CSSFeeders[k])
				{
					foreach (CSSFeeder item5 in item4.Value)
					{
						status = item5.ItemStatus(docID);
						if (!string.IsNullOrEmpty(status))
						{
							return;
						}
					}
				}
			}
			finally
			{
				m_rwlCSSFeeders.ExitReadLock();
			}
		}
	}

	public void SubmitDocument(int docID, string strDocID, int operationType, string crawlerFlow, int feedersGroupType)
	{
		bool flag = false;
		ULSTraceLevel level = ULSTraceLevel.Verbose;
		if (documentIdsForTrace != null)
		{
			int num = Array.IndexOf(documentIdsForTrace, docID);
			if (num > -1)
			{
				flag = true;
				level = ULSTraceLevel.High;
			}
		}
		ULS.SendTraceTag(4072160u, ULSCat.msoulscat_SEARCH_ContentPI, level, "CSSFeedersManager::SubmitDocument: strDocID = {0} crawlerFlow = {1}", strDocID, crawlerFlow);
		if (GetReaderLock(m_rwlOpenedDocuments[docID % 256]))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		CTSDocument cTSDocument = null;
		try
		{
			cTSDocument = m_openedDocuments[docID % 256][strDocID];
		}
		finally
		{
			m_rwlOpenedDocuments[docID % 256].ExitReadLock();
			if (flag && cTSDocument != null)
			{
				cTSDocument.EnableAdditionalLog = true;
			}
		}
		if (operationType == 0)
		{
			if (!cTSDocument.Properties.ContainsKey("49691C90-7E17-101A-A91C-08002B2ECDA9:#9"))
			{
				ULS.SendTraceTag(4072161u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SubmitDocument: strDocID = {0} failing document with no URL_ATTR_2 property", strDocID);
				throw new ExeptionWithHResult(2147749326L);
			}
			if (cTSDocument.Properties["49691C90-7E17-101A-A91C-08002B2ECDA9:#9"].m_values.Count != 1)
			{
				ULS.SendTraceTag(4072162u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SubmitDocument: strDocID = {0} failing document with URL_ATTR_2 property containing {1} items (not 1)", strDocID, cTSDocument.Properties["49691C90-7E17-101A-A91C-08002B2ECDA9:#9"].m_values.Count);
				throw new ExeptionWithHResult(2147749326L);
			}
			string value = cTSDocument.Properties["49691C90-7E17-101A-A91C-08002B2ECDA9:#9"].m_values[0] as string;
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(4072163u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::SubmitDocument: strDocID = {0} failing document with URL_ATTR_2 property containing null or empty string", strDocID);
				throw new ExeptionWithHResult(2147749326L);
			}
		}
		AddSizeOverhead(cTSDocument);
		switch (operationType)
		{
		case 0:
			cTSDocument.SetOperation("insert");
			break;
		case 1:
			cTSDocument.SetOperation("delete");
			break;
		case 2:
			cTSDocument.SetOperation("update");
			break;
		default:
			throw new ExeptionWithHResult(2147749326L);
		}
		cTSDocument.CompressDocument();
		bool flag2 = false;
		if (GetWriterLock(m_rwlReadyDocuments[feedersGroupType]))
		{
			throw new ExeptionWithHResult(2147749155L);
		}
		try
		{
			if (!m_readyDocuments[feedersGroupType].ContainsKey(crawlerFlow))
			{
				m_readyDocuments[feedersGroupType].Add(crawlerFlow, new List<CTSDocument>());
				m_readyDocumentsSize[feedersGroupType].Add(crawlerFlow, 0L);
				m_LastDocumentSubmitTime[feedersGroupType].Add(crawlerFlow, DateTime.UtcNow);
			}
			m_readyDocuments[feedersGroupType][crawlerFlow].Add(cTSDocument);
			m_readyDocumentsSize[feedersGroupType][crawlerFlow] += cTSDocument.SizeInBytes;
			m_LastDocumentSubmitTime[feedersGroupType][crawlerFlow] = DateTime.UtcNow;
			if ((double)m_readyDocumentsSize[feedersGroupType][crawlerFlow] >= m_maxBatchSizeInMegs * 1024.0 * 1024.0 || m_readyDocuments[feedersGroupType][crawlerFlow].Count >= m_maxNumberOfDocsInBatch)
			{
				flag2 = true;
			}
		}
		finally
		{
			m_rwlReadyDocuments[feedersGroupType].ExitWriteLock();
		}
		IncrementCounter(PCID.MssContentPIItemsInPlugin, feedersGroupType, 1);
		lock (m_numberDocumentsInPlugin)
		{
			m_numberDocumentsInPlugin[feedersGroupType]++;
		}
		CompleteSubmit(docID, strDocID);
		if (flag2)
		{
			AddBatchToReadyList(crawlerFlow, feedersGroupType, enoughReadyDocuments: true);
		}
	}

	private void AddSizeOverhead(CTSDocument doc)
	{
		doc.SizeInBytes += 48 + SizeEstimates.DictionaryOverhead<string, VariantProperties>(doc.Properties) + 72 + (long)doc.Properties.Count * 8L + (long)doc.Properties.Count * 40L;
		foreach (KeyValuePair<string, VariantProperties> property in doc.Properties)
		{
			if (property.Value.m_values.Count > 1)
			{
				doc.SizeInBytes += 40L;
			}
		}
	}

	internal List<CTSDocument> GetBatchToSubmit(int feedersGroupType)
	{
		lock (m_readyBatches[feedersGroupType])
		{
			if (m_readyBatches[feedersGroupType].Count > 0)
			{
				List<CTSDocument> list = m_readyBatches[feedersGroupType][0];
				m_readyBatches[feedersGroupType].RemoveAt(0);
				m_numberReadyDocuments[feedersGroupType] -= list.Count;
				IncrementCounter(PCID.MssContentPIItemsReady, feedersGroupType, -list.Count);
				return list;
			}
			return null;
		}
	}

	internal void SubmitBatch(List<CTSDocument> batch, int feedersGroupType)
	{
		lock (m_readyBatches[feedersGroupType])
		{
			m_readyBatches[feedersGroupType].Add(batch);
			m_numberReadyDocuments[feedersGroupType] += batch.Count;
			IncrementCounter(PCID.MssContentPIItemsReady, feedersGroupType, batch.Count);
		}
	}

	internal void ResubmitDocument(CTSDocument doc, int feedersGroupType, string crawlerFlow)
	{
		if (GetWriterLock(m_rwlReadyDocuments[feedersGroupType]))
		{
			return;
		}
		try
		{
			m_readyDocuments[feedersGroupType][crawlerFlow].Add(doc);
			m_readyDocumentsSize[feedersGroupType][crawlerFlow] += doc.SizeInBytes;
		}
		finally
		{
			m_rwlReadyDocuments[feedersGroupType].ExitWriteLock();
		}
	}

	private void AddBatchToReadyList(string crawlerFlow, int feedersGroupType, bool enoughReadyDocuments)
	{
		if (!CreateFeedersForFlowIfNeeded(crawlerFlow, feedersGroupType))
		{
			return;
		}
		List<CTSDocument> list = new List<CTSDocument>();
		if (GetWriterLock(m_rwlReadyDocuments[feedersGroupType]))
		{
			return;
		}
		bool flag = true;
		try
		{
			int num = 0;
			double num2 = 0.0;
			for (int i = 0; i < m_readyDocuments[feedersGroupType][crawlerFlow].Count; i++)
			{
				CTSDocument cTSDocument = m_readyDocuments[feedersGroupType][crawlerFlow][i];
				if ((double)cTSDocument.SizeInBytes + num2 > m_maxBatchSizeInMegs * 1024.0 * 1024.0 && num != 0)
				{
					IncrementCounter(PCID.MssContentPIBatchesReadyBySize, feedersGroupType, 1);
					flag = false;
					break;
				}
				num2 += (double)cTSDocument.SizeInBytes;
				list.Add(cTSDocument);
				m_readyDocumentsSize[feedersGroupType][crawlerFlow] -= cTSDocument.SizeInBytes;
				if (num == m_maxNumberOfDocsInBatch - 1)
				{
					IncrementCounter(PCID.MssContentPIBatchesReadyByDocumentCount, feedersGroupType, 1);
					flag = false;
					break;
				}
				num++;
			}
			for (int j = 0; j < list.Count; j++)
			{
				m_readyDocuments[feedersGroupType][crawlerFlow].RemoveAt(0);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072192u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::AddBatchToReadyList: throw exception {0}", ex.Message);
		}
		finally
		{
			m_rwlReadyDocuments[feedersGroupType].ExitWriteLock();
		}
		if (list.Count != 0)
		{
			if (flag)
			{
				IncrementCounter(PCID.MssContentPIBatchesReadyByTimeout, feedersGroupType, 1);
			}
			SubmitBatch(list, feedersGroupType);
			ref DateTime reference = ref m_lastSubmissionTime[feedersGroupType];
			reference = DateTime.UtcNow;
			if (enoughReadyDocuments)
			{
				ULS.SendTraceTag(4072193u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeedersManager::AddBatchToReadyList: the batch has been submitted because feeder manager has enough ready documents");
			}
			else
			{
				ULS.SendTraceTag(4072194u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeedersManager::AddBatchToReadyList: the batch has been submitted because of timeout");
			}
		}
	}

	private void CompleteSubmit(int docID, string strDocID)
	{
		if (GetWriterLock(m_rwlOpenedDocuments[docID % 256]))
		{
			return;
		}
		try
		{
			m_openedDocuments[docID % 256].Remove(strDocID);
		}
		finally
		{
			m_rwlOpenedDocuments[docID % 256].ExitWriteLock();
		}
	}

	public void AbandonDocument(int docID, string strDocID)
	{
		CompleteSubmit(docID, strDocID);
	}

	private void InternalPingThread()
	{
		long num = 0L;
		try
		{
			while (!shutdownEvent.WaitOne(0))
			{
				DateTime utcNow = DateTime.UtcNow;
				InternalPing();
				num++;
				int num2 = ((30000 - (int)(DateTime.UtcNow - utcNow).TotalMilliseconds > 0) ? (30000 - (int)(DateTime.UtcNow - utcNow).TotalMilliseconds) : 0);
				if (num2 > 0)
				{
					Thread.Sleep(num2);
				}
				if (num == 9223372036854775806L)
				{
					num = 0L;
				}
			}
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4072195u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "CSSFeedersManager::PingRun throw unexpected exception, message = {0}", new object[1] { ex2.Message }));
		}
	}

	public void Ping(bool bGCCollect)
	{
		if (!m_bInitialized || shutdownEvent.WaitOne(0))
		{
			return;
		}
		if (bGCCollect)
		{
			try
			{
				GCCollect(bCalledFromWipeoutConnector: false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4072196u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping excetion thrown by GCCollect, ignored message = {0} ", ex.Message);
			}
		}
		if (!m_internalPingThread.IsAlive)
		{
			ULS.SendTraceTag(4072197u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping starting stopped InternalPingThread");
			m_internalPingThread.Start();
		}
	}

	private void InternalPing()
	{
		for (int i = 0; i < m_numberActiveFeederGroups; i++)
		{
			string crawlerFlow = string.Empty;
			long num = 0L;
			if (GetReaderLock(m_rwlReadyDocuments[i]))
			{
				return;
			}
			try
			{
				foreach (string key in m_readyDocuments[i].Keys)
				{
					if (m_readyDocumentsSize[i][key] > num)
					{
						crawlerFlow = key;
						num = m_readyDocumentsSize[i][key];
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4072198u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping excetion when interating collections of ready documents, ignored message = {0} ", ex.Message);
				return;
			}
			finally
			{
				m_rwlReadyDocuments[i].ExitReadLock();
			}
			if ((DateTime.UtcNow - m_lastSubmissionTime[i]).TotalSeconds > (double)m_maxTimeBeforeSubmissionsInSeconds && num != 0)
			{
				AddBatchToReadyList(crawlerFlow, i, enoughReadyDocuments: false);
			}
		}
		List<KeyValuePair<string, CSSFeeder>>[] array = new List<KeyValuePair<string, CSSFeeder>>[m_numberActiveFeederGroups];
		for (int j = 0; j < m_numberActiveFeederGroups; j++)
		{
			array[j] = new List<KeyValuePair<string, CSSFeeder>>();
		}
		bool flag = false;
		for (int k = 0; k < m_numberActiveFeederGroups; k++)
		{
			if (GetReaderLock(m_rwlCSSFeeders))
			{
				return;
			}
			try
			{
				foreach (KeyValuePair<string, List<CSSFeeder>> item in m_CSSFeeders[k])
				{
					if (!m_LastDocumentSubmitTime[k].ContainsKey(item.Key))
					{
						ULS.SendTraceTag(4072199u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping unexpected : there is a set of feeders for the flow {0} and feeder group {1} but m_LastDocumentSubmitTime has no record of submit ", item.Key, m_feederGroupNames[k]);
						continue;
					}
					foreach (CSSFeeder item2 in item.Value)
					{
						item2.CheckForProblems();
						if ((int)(DateTime.UtcNow - m_LastDocumentSubmitTime[k][item.Key]).TotalSeconds >= m_FlowInactivityTimeout && item2.IdleCounter > m_maxCSSFeederIdleCounter)
						{
							flag = true;
							array[k].Add(new KeyValuePair<string, CSSFeeder>(item.Key, item2));
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4072200u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping excetion when interating collections of cssfeeders, ignored message = {0} ", ex2.Message);
				return;
			}
			finally
			{
				m_rwlCSSFeeders.ExitReadLock();
			}
		}
		if (flag)
		{
			if (GetWriterLock(m_rwlCSSFeeders))
			{
				return;
			}
			try
			{
				for (int l = 0; l < m_numberActiveFeederGroups; l++)
				{
					foreach (KeyValuePair<string, CSSFeeder> item3 in array[l])
					{
						item3.Value.Terminate(bWipeoutConnector: false);
						m_CSSFeeders[l][item3.Key].Remove(item3.Value);
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4072201u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping excetion when removing from collection of cssfeeders, ignored message = {0} ", ex3.Message);
				return;
			}
			finally
			{
				m_rwlCSSFeeders.ExitWriteLock();
			}
		}
		if (m_traceCounter % 3 == 0)
		{
			TraceSessionsActivity();
		}
		m_traceCounter++;
		if (m_traceCounter == 2147483646)
		{
			m_traceCounter = 0;
		}
	}

	private void TraceSessionsActivity()
	{
		for (int i = 0; i < m_numberActiveFeederGroups; i++)
		{
			int num = 0;
			int[] array = new int[7];
			int[] array2 = new int[7];
			int num2 = 0;
			int num3 = 0;
			if (GetReaderLock(m_rwlCSSFeeders))
			{
				break;
			}
			try
			{
				foreach (KeyValuePair<string, List<CSSFeeder>> item in m_CSSFeeders[i])
				{
					foreach (CSSFeeder item2 in item.Value)
					{
						num += item2.NumberSubmittedDocs;
						if (item2.EverSubmittedItem)
						{
							for (int j = 0; j < 7; j++)
							{
								array2[j] += item2.GetAveragePerfValue(j);
								array[j] += item2.GetAveragePerfValue_Recent(j);
							}
							num3 += item2.NumberTimeoutExceptions;
							num2++;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4072202u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping excetion when interating collections of cssfeeders to calculate counters, ignored message = {0} ", ex.Message);
				break;
			}
			finally
			{
				m_rwlCSSFeeders.ExitReadLock();
			}
			ULS.SendTraceTag(4072203u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager statistics {0} group: #items in plugin {1}; #items in batches ready to submit: {2}; # submitted = {3}", m_feederGroupNames[i], m_numberDocumentsInPlugin[i], m_numberReadyDocuments[i], num);
			if (num2 > 0)
			{
				for (int k = 0; k < 7; k++)
				{
					array2[k] /= num2;
					array[k] /= num2;
				}
				ULS.SendTraceTag(4072204u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager statistics {0} group: avg submit time {1} sec; avg processing time {2}", m_feederGroupNames[i], array[0] / 1000, array[4] / 1000);
				if (m_perfcountersEnabled)
				{
					lock (m_perfmonInstances)
					{
						if (!m_bInitialized)
						{
							break;
						}
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgSubmitTime_recent, array[0] / 1000);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchDocumentCount_recent, array[2]);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchSize_recent, array[3] / 1000);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgCallbackTime_recent, array[4] / 1000);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgSubmitTime, array2[0] / 1000);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchDocumentCount, array2[2]);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgBatchSize, array2[3] / 1000);
						m_perfmonInstances[i].PerfmonSet(PCID.MssContentPIAvgCallbackTime, array2[4] / 1000);
					}
				}
				if (GetReaderLock(m_rwlCSSFeeders))
				{
					break;
				}
				try
				{
					foreach (KeyValuePair<string, List<CSSFeeder>> item3 in m_CSSFeeders[i])
					{
						foreach (CSSFeeder item4 in item3.Value)
						{
							item4.DumpSessionsStatistics();
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4072205u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Ping excetion when interating collections of cssfeeders to dump statistics, ignored message = {0} ", ex2.Message);
					break;
				}
				finally
				{
					m_rwlCSSFeeders.ExitReadLock();
				}
			}
			else
			{
				ULS.SendTraceTag(4072206u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager statistics {0} group: there are no active feeders or none of the feeders ever submitted any items", m_feederGroupNames[i]);
			}
		}
	}

	internal void IncrementCounter(PCID perfCounter, int feedersGroupType, int value)
	{
		if (!m_bInitialized || !m_perfcountersEnabled)
		{
			return;
		}
		lock (m_perfmonInstances)
		{
			if (m_bInitialized)
			{
				m_perfmonInstances[feedersGroupType].PerfmonIncrement(perfCounter, value);
			}
		}
	}

	internal void ReportSubmit()
	{
		lock (m_totalSubmitsLock)
		{
			m_totalSubmits++;
			if (m_totalSubmits == 9223372036854775806L)
			{
				m_totalSubmits = 0L;
			}
			if (m_totalSubmits % m_activityReportMultiplier == 0)
			{
				ULS.SendTraceTag(4072207u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::ReportSubmit : plugin submitted another {0} items to CTS", m_activityReportMultiplier);
			}
		}
	}

	internal void ReportCallback()
	{
		lock (m_totalCallbacksLock)
		{
			m_totalCallbacks++;
			if (m_totalCallbacks == 9223372036854775806L)
			{
				m_totalCallbacks = 0L;
			}
			if (m_totalCallbacks % m_activityReportMultiplier == 0)
			{
				ULS.SendTraceTag(4072208u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::ReportSubmit : plugin received another {0} callbacks from CTS", m_activityReportMultiplier);
			}
		}
	}

	public static void GCCollect(bool bCalledFromWipeoutConnector)
	{
		if (bCalledFromWipeoutConnector)
		{
			ULS.SendTraceTag(4072209u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Medium, "CSSFeedersManager::GCCollect called from WipeoutConnector");
		}
		else
		{
			ULS.SendTraceTag(4072210u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Medium, "CSSFeedersManager::GCCollect called from Ping");
		}
		GC.Collect();
	}

	internal void ReportConnectionToCSS(bool success, string address)
	{
		if (!success)
		{
			lock (m_failedCSS)
			{
				if (!m_failedCSS.Contains(address))
				{
					m_failedCSS.Add(address);
					ULS.SendMappedEventTag(4072213u, ULSEvent.eventGathererCSSConnector_FailedToConnectToCSS, address);
					ULS.SendTraceTag(4072214u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::ReportConnectionToCSS failed to connect to CSS " + address);
				}
				return;
			}
		}
		lock (m_failedCSS)
		{
			if (m_failedCSS.Contains(address))
			{
				m_failedCSS.Remove(address);
				ULS.SendMappedEventTag(4072211u, ULSEvent.eventGathererCSSConnector_ConnectedToCSS, address);
				ULS.SendTraceTag(4072212u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::ReportConnectionToCSS successfully connected to CSS " + address);
			}
		}
	}

	public void Shutdown()
	{
		ULS.SendTraceTag(4072215u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Shutdown called ");
		WipeOutConnector(bShutdown: true);
		ULS.SendTraceTag(4072216u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Shutdown completed ");
	}

	public void Abort()
	{
		ULS.SendTraceTag(4072217u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Abort called ");
		WipeOutConnector(bShutdown: false);
		ULS.SendTraceTag(4072218u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::Abort completed ");
	}

	public void WipeOutConnector(bool bShutdown)
	{
		if (!m_bInitialized)
		{
			return;
		}
		shutdownEvent.Set();
		if (bShutdown)
		{
			m_bInitialized = false;
			m_rwlCallback.EnterWriteLock();
			m_callback = null;
			m_rwlCallback.ExitWriteLock();
			m_rwlCallback.Dispose();
			m_rwlCallback = null;
		}
		try
		{
			for (int i = 0; i < 256; i++)
			{
				m_rwlOpenedDocuments[i].EnterWriteLock();
				try
				{
					m_openedDocuments[i].Clear();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4072219u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::WipeOutConnector excetion thrown, ignored message = {0} ", ex.Message);
				}
				finally
				{
					m_rwlOpenedDocuments[i].ExitWriteLock();
					if (bShutdown)
					{
						m_rwlOpenedDocuments[i].Dispose();
						m_rwlOpenedDocuments[i] = null;
					}
				}
			}
			if (bShutdown)
			{
				m_rwlOpenedDocuments = null;
				m_openedDocuments = null;
			}
			m_rwlCSSFeeders.EnterWriteLock();
			try
			{
				for (int j = 0; j < m_numberActiveFeederGroups; j++)
				{
					foreach (KeyValuePair<string, List<CSSFeeder>> item in m_CSSFeeders[j])
					{
						for (int k = 0; k < item.Value.Count; k++)
						{
							item.Value[k].Terminate(bWipeoutConnector: true);
						}
					}
					m_CSSFeeders[j].Clear();
					if (bShutdown)
					{
						m_CSSFeeders[j] = null;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4072220u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::WipeOutConnector excetion thrown, ignored message = {0} ", ex2.Message);
			}
			finally
			{
				m_rwlCSSFeeders.ExitWriteLock();
			}
			if (bShutdown)
			{
				m_rwlCSSFeeders.Dispose();
				m_rwlCSSFeeders = null;
			}
			for (int l = 0; l < m_numberActiveFeederGroups; l++)
			{
				m_rwlReadyDocuments[l].EnterWriteLock();
				try
				{
					if (bShutdown)
					{
						m_readyDocuments[l] = null;
						m_readyDocumentsSize[l] = null;
					}
					else
					{
						m_readyDocuments[l].Clear();
						m_readyDocumentsSize[l].Clear();
					}
				}
				finally
				{
					m_rwlReadyDocuments[l].ExitWriteLock();
					if (bShutdown)
					{
						m_rwlReadyDocuments[l].Dispose();
						m_rwlReadyDocuments[l] = null;
					}
				}
			}
			for (int m = 0; m < m_numberActiveFeederGroups; m++)
			{
				lock (m_readyBatches[m])
				{
					m_readyBatches[m].Clear();
				}
			}
			if (bShutdown)
			{
				if (m_perfcountersEnabled)
				{
					lock (m_perfmonInstances)
					{
						for (int n = 0; n < m_numberActiveFeederGroups; n++)
						{
							m_perfmonInstances[n].Dispose();
						}
					}
				}
			}
			else
			{
				ResetPerfCounters();
			}
			GCCollect(bCalledFromWipeoutConnector: true);
			GC.WaitForPendingFinalizers();
		}
		finally
		{
			if (!bShutdown)
			{
				shutdownEvent.Reset();
			}
		}
		if (bShutdown)
		{
			shutdownEvent.Dispose();
		}
	}

	public void PrepareShutdown()
	{
		shutdownEvent.Set();
		if (!m_bInitialized)
		{
			return;
		}
		m_rwlCSSFeeders.EnterReadLock();
		try
		{
			for (int i = 0; i < m_numberActiveFeederGroups; i++)
			{
				foreach (KeyValuePair<string, List<CSSFeeder>> item in m_CSSFeeders[i])
				{
					foreach (CSSFeeder item2 in item.Value)
					{
						item2.PrepareShutdown();
					}
				}
			}
		}
		finally
		{
			m_rwlCSSFeeders.ExitReadLock();
		}
	}

	internal void CallbackReceived(DocumentCallback callback, int feedersGroupType)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Invalid comparison between Unknown and I4
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(4072221u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.Verbose, "CSSFeedersManager::CallbackReceived: Suceess = {0} strDocID = {1}", callback.Success, callback.DocumentID);
		if (!m_bInitialized)
		{
			return;
		}
		if (callback.DocumentID.IndexOf("ssic://") == -1)
		{
			ULS.SendTraceTag(4072222u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::CallbackReceived: DocumentID = {0} has incorrect format", callback.DocumentID);
			return;
		}
		string s = callback.DocumentID.Substring(ProtocolPrefix.Length);
		if (!int.TryParse(s, out var result))
		{
			ULS.SendTraceTag(4072223u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::CallbackReceived: DocumentID = {0} has incorrect format", callback.DocumentID);
			return;
		}
		IncrementCounter(PCID.MssContentPIItemsInPlugin, feedersGroupType, -1);
		lock (m_numberDocumentsInPlugin)
		{
			m_numberDocumentsInPlugin[feedersGroupType]--;
		}
		string text = string.Empty;
		if (callback.Messages != null)
		{
			foreach (Message message in callback.Messages)
			{
				if ((int)message.MessageType == 1 || (int)message.MessageType == 2)
				{
					text = text + message.MessageText + "; ";
				}
			}
		}
		if (GetReaderLock(m_rwlCallback))
		{
			return;
		}
		int status = (callback.Success ? 1 : 0);
		if (!m_bInitialized)
		{
			return;
		}
		try
		{
			if (m_callback != null)
			{
				m_callback.CompleteDocument(result, status, text, callback.ErrorID);
			}
			else
			{
				ULS.SendTraceTag(4072224u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, "CSSFeedersManager::CallbackReceived: invalidated hander; success = {0} strDocID = {1}", callback.Success, callback.DocumentID);
			}
		}
		finally
		{
			m_rwlCallback.ExitReadLock();
		}
		string text2 = string.Empty;
		if (!callback.Success)
		{
			text2 = string.Format(CultureInfo.InvariantCulture, "CSSFeedersManager::session_CallbackReceived: Document {0} processing failed. Error messages: {1}, errorID = {2}", new object[3] { result, text, callback.ErrorID });
		}
		else if (callback.Success && callback.ErrorID != 0)
		{
			text2 = string.Format(CultureInfo.InvariantCulture, "CSSFeedersManager::session_CallbackReceived: Document {0} processing returned a warning. Error messages: {1}, errorID = {2}", new object[3] { result, text, callback.ErrorID });
		}
		if (!string.IsNullOrEmpty(text2))
		{
			if (!string.IsNullOrEmpty(callback.HostName))
			{
				text2 = text2 + "  hostName = " + callback.HostName;
			}
			if (!string.IsNullOrEmpty(callback.NodeName))
			{
				text2 = text2 + "  nodeName = " + callback.NodeName;
			}
			ULS.SendTraceTag(4072225u, ULSCat.msoulscat_SEARCH_ContentPI, ULSTraceLevel.High, text2);
		}
	}

	internal static string GetExceptionMessage(Exception ex, int level = 1, string message = "")
	{
		if (level == 10)
		{
			return message;
		}
		object obj = message;
		message = string.Concat(obj, "Exception type is ", ex.GetType().ToString(), " message = ", ex.Message, ';');
		if (ex.InnerException != null)
		{
			return GetExceptionMessage(ex.InnerException, level + 1, message);
		}
		return message;
	}
}
