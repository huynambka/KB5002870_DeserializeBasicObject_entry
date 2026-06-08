using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.ConversionServices.Conversions;

public abstract class ConversionJob
{
	internal ConversionServiceApplicationProxy m_serviceAppProxy;

	private bool m_canceled;

	private Guid? m_subscriptionId;

	private SPUserToken m_userToken;

	private ConversionJobSettings m_settings;

	private bool m_locked;

	private LooseItemGroup m_looseItemGroup;

	private List<Group> m_groups;

	private bool m_started;

	private Ucid m_ucid;

	private string m_name;

	private int m_itemCount;

	internal Guid JobId => (Guid)m_ucid;

	internal Ucid Ucid => m_ucid;

	internal ConversionJobSettings Settings => m_settings;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	internal bool Canceled => m_canceled;

	internal bool Started => m_started;

	internal SPUserToken UserToken
	{
		get
		{
			return m_userToken;
		}
		set
		{
			ThrowIfLocked();
			m_userToken = value;
		}
	}

	internal Guid? SubscriptionId
	{
		get
		{
			return m_subscriptionId;
		}
		set
		{
			ThrowIfLocked();
			m_subscriptionId = value;
		}
	}

	internal ConversionServiceApplicationProxy ServiceApplicationProxy => m_serviceAppProxy;

	internal abstract SPUserToken ContextUserToken { get; }

	internal ConversionJob(ConversionServiceApplicationProxy serviceApplicationProxy, ConversionJobSettings settings)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("conversionJobSettings");
		}
		if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		m_serviceAppProxy = serviceApplicationProxy;
		m_settings = settings;
		m_groups = new List<Group>();
		m_looseItemGroup = new LooseItemGroup();
		m_ucid = Ucid.Create();
	}

	internal void AddFile(string inputFile, string outputFile)
	{
		if (string.IsNullOrEmpty(inputFile))
		{
			throw new ArgumentNullException("inputFile");
		}
		if (string.IsNullOrEmpty(outputFile))
		{
			throw new ArgumentNullException("outputFile");
		}
		ThrowIfStarted();
		using (new Correlator(m_ucid))
		{
			Log.TraceTag(1832021360u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: AddFile start: source='{0}'; dest='{1}'", inputFile, outputFile);
			AddFileCore(inputFile, outputFile);
			Log.TraceTag(1832021361u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: AddFile end: source='{0}'; dest='{1}'", inputFile, outputFile);
		}
	}

	private void ThrowIfStarted()
	{
		if (Started)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmAddJobStarted_Id, m_ucid));
		}
	}

	private void ThrowIfLocked()
	{
		if (m_locked)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmConversionJobLocked));
		}
	}

	internal int AddFolder(SPFolder inputFolder, SPFolder outputFolder, bool recursion)
	{
		if (inputFolder == null)
		{
			throw new ArgumentNullException("inputFolder");
		}
		if (outputFolder == null)
		{
			throw new ArgumentNullException("outputFolder");
		}
		ThrowIfStarted();
		using (new Correlator(m_ucid))
		{
			Log.TraceTag(1832021362u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: AddFolder start: source='{0}'; dest='{1}'; recurse={2}", inputFolder, outputFolder, recursion);
			if (!inputFolder.Exists)
			{
				throw new DirectoryNotFoundException(ResourceHelper.FormatString(LocStringId.InputFolderNotFound_Url, inputFolder.ServerRelativeUrl));
			}
			if (!outputFolder.Exists)
			{
				throw new DirectoryNotFoundException(ResourceHelper.FormatString(LocStringId.OutputFolderNotFound_Url, outputFolder.ServerRelativeUrl));
			}
			if (inputFolder.ParentListId.Equals(Guid.Empty))
			{
				throw new ArgumentException(ResourceHelper.FormatString(LocStringId.InputFolderNotInList_Url, inputFolder.ServerRelativeUrl), "inputFolder");
			}
			if (outputFolder.ParentListId.Equals(Guid.Empty))
			{
				throw new ArgumentException(ResourceHelper.FormatString(LocStringId.OutputFolderNotInList_Url, outputFolder.ServerRelativeUrl), "outputFolder");
			}
			int count;
			using (UserRequestContext userRequestContext = new UserRequestContext(ContextUserToken, inputFolder.ParentWeb))
			{
				using UserRequestContext userRequestContext2 = new UserRequestContext(ContextUserToken, outputFolder.ParentWeb);
				SPFolder folder = userRequestContext.GetFolder(inputFolder);
				SPList list = userRequestContext.Web.GetList(folder.ServerRelativeUrl);
				SPFolder folder2 = userRequestContext2.GetFolder(outputFolder);
				SPList list2 = userRequestContext2.Web.GetList(folder2.ServerRelativeUrl);
				FolderIterator folderIterator = new FolderIterator(list, folder, list2, folder2, recursion, Settings);
				folderIterator.Execute();
				AddGroup(folderIterator.Group);
				count = folderIterator.Group.Count;
			}
			Log.TraceTag(1832021363u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: AddFolder end: source='{0}'; dest='{1}'; recurse={2}", inputFolder, outputFolder, recursion);
			return count;
		}
	}

	internal int AddLibrary(SPList inputList, SPList outputList)
	{
		if (inputList == null)
		{
			throw new ArgumentNullException("inputList");
		}
		if (outputList == null)
		{
			throw new ArgumentNullException("outputList");
		}
		ThrowIfStarted();
		using (new Correlator(m_ucid))
		{
			Log.TraceTag(1832021364u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: AddLibrary start: source='{0}'; dest='{1}'", inputList, outputList);
			int count;
			using (UserRequestContext userRequestContext = new UserRequestContext(ContextUserToken, inputList.ParentWeb))
			{
				using UserRequestContext userRequestContext2 = new UserRequestContext(ContextUserToken, outputList.ParentWeb);
				SPList list = userRequestContext.GetList(inputList);
				SPList list2 = userRequestContext2.GetList(outputList);
				FolderIterator folderIterator = new FolderIterator(list, list.RootFolder, list2, list2.RootFolder, recurse: true, Settings);
				folderIterator.Execute();
				AddGroup(folderIterator.Group);
				count = folderIterator.Group.Count;
			}
			Log.TraceTag(1832021365u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: AddLibrary end: source='{0}'; dest='{1}'", inputList, outputList);
			return count;
		}
	}

	internal void Start()
	{
		if (Started)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmStartJobStarted_Id, m_ucid));
		}
		if (Canceled)
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmStartJobCancelled_Id, m_ucid));
		}
		if (m_groups.Count == 0 && m_looseItemGroup.Count == 0)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmStartJobEmpty));
		}
		if (m_userToken == null || m_userToken.BinaryToken == null)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmStartJobNullUserToken));
		}
		using (new Correlator(m_ucid))
		{
			Log.TraceTag(1832021366u, Log.Category.ObjectModel, Log.Level.Verbose, "Submitting job");
			Log.TraceTag(1832021367u, Log.Category.ObjectModel, Log.Level.Verbose, "Licensing check start");
			if (Licensing.HasExpired)
			{
				throw new LicensingException(ResourceHelper.GetString(LocStringId.OmStartJobLicensingHasExpired));
			}
			Log.TraceTag(1832021368u, Log.Category.ObjectModel, Log.Level.Verbose, "Licensing check end");
			m_started = true;
			Stopwatch stopwatch = Log.StartPerfStopwatch();
			if (!m_serviceAppProxy.AddJob(m_ucid, m_subscriptionId, m_userToken, m_settings, m_name, m_itemCount))
			{
				OnItemLimitExceeded();
			}
			Ucid ucid = new Ucid(m_ucid.JobId, 0);
			int maxSize = (int)((double)m_serviceAppProxy.MaximumGroupSize * 0.8);
			int maximumItemCount = m_serviceAppProxy.MaximumItemCount;
			foreach (Group group in m_groups)
			{
				LinkedListNode<GroupItem> linkedListNode = group.Items.First;
				while (linkedListNode != null)
				{
					ucid.GroupId++;
					using (new Correlator(ucid))
					{
						linkedListNode = group.GetItemsChunk(linkedListNode, maxSize, maximumItemCount, out var itemUrls);
						m_serviceAppProxy.AddGroup(ucid, group.InputRoot.AbsoluteUri, group.OutputRoot.AbsoluteUri, itemUrls);
					}
				}
			}
			LinkedListNode<LooseItem> linkedListNode2 = m_looseItemGroup.Items.First;
			while (linkedListNode2 != null)
			{
				ucid.GroupId++;
				using (new Correlator(ucid))
				{
					linkedListNode2 = m_looseItemGroup.GetItemsChunk(linkedListNode2, maxSize, maximumItemCount, out var inputUrls, out var outputUrls);
					m_serviceAppProxy.AddItems(ucid, inputUrls, outputUrls);
				}
			}
			m_serviceAppProxy.SubmitJob(m_ucid);
			Log.StopPerfStopwatch(stopwatch, Log.POID.ConvSrvOmInstance_Obj, m_ucid.ToString(), Log.PCID.ConvSrvOmJobStart, Log.PCID.ConvSrvOmJobStartBase);
			Log.TraceTag(1832021369u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: ConversionJob.Start complete. Execution time= {0} seconds", stopwatch.Elapsed.TotalSeconds);
			Log.SqmDataPointSafely1(SQM.AddTo1WideStream, SQMDP.DATAID_WORDSERVERJOBSIZE, (uint)m_itemCount);
		}
	}

	private void AddFileCore(string inputFileName, string outputFileName)
	{
		using (UserRequestContext userRequestContext = new UserRequestContext(ContextUserToken, inputFileName))
		{
			using UserRequestContext userRequestContext2 = new UserRequestContext(ContextUserToken, outputFileName);
			SPFile file = userRequestContext.Web.GetFile(inputFileName);
			SPFile file2 = userRequestContext2.Web.GetFile(outputFileName);
			SPList inputList = userRequestContext.Web.Lists[file.ParentFolder.ParentListId];
			SPList outputList = userRequestContext2.Web.Lists[file2.ParentFolder.ParentListId];
			FolderIterator folderIterator = new FolderIterator(inputList, file.ParentFolder, outputList, file2.ParentFolder, recurse: false, Settings);
			folderIterator.CheckSingleItem(file, file2);
			m_looseItemGroup.AddItem(inputFileName, outputFileName);
		}
		m_settings.Locked = (m_locked = true);
		m_itemCount++;
	}

	internal void Cancel()
	{
		if (Started)
		{
			if (Canceled)
			{
				throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.OmCancelJobCancelled_Id, m_ucid));
			}
			using (new Correlator(m_ucid))
			{
				m_serviceAppProxy.CancelJob(m_ucid, m_subscriptionId);
			}
			m_canceled = true;
		}
	}

	internal static void CancelJob(ConversionServiceApplicationProxy serviceApplicationProxy, Guid jobId, Guid? subscriptionId)
	{
		if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		using (new Correlator(jobId))
		{
			serviceApplicationProxy.CancelJob((Ucid)jobId, subscriptionId);
		}
	}

	internal void AddGroup(Group group)
	{
		if (group.Count != 0)
		{
			m_settings.Locked = (m_locked = true);
			m_groups.Add(group);
			m_itemCount += group.Count;
		}
	}

	internal IEnumerable<KeyValuePair<string, string>> EnumerateItems()
	{
		foreach (Group group in EnumerateGroups())
		{
			string inputRoot = group.InputRoot.ToString();
			string outputRoot = group.OutputRoot.ToString();
			foreach (GroupItem item in group.Items)
			{
				yield return new KeyValuePair<string, string>(SPUrlUtility.CombineUrl(inputRoot, item.Url), SPUrlUtility.CombineUrl(outputRoot, FolderIterator.GetOutputFilename(m_settings, item.Url)));
			}
		}
		foreach (LooseItem item2 in m_looseItemGroup.Items)
		{
			yield return new KeyValuePair<string, string>(item2.InputUrl, item2.OutputUrl);
		}
	}

	internal IEnumerable<Group> EnumerateGroups()
	{
		return m_groups;
	}

	internal virtual void OnItemLimitExceeded()
	{
	}
}
