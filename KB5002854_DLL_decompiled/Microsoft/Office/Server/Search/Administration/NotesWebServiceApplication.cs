using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.NotesWebServiceWrapper;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("e2fb2960-9264-41d9-a97e-c923d8e431a5")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class NotesWebServiceApplication : SPIisWebServiceApplication, INotesWebServiceApplication
{
	private CNotesData cNotesData;

	private Timer attachmentDirCleanupTimer;

	private string attachmentDirectory;

	public override string DisplayName => ((SPPersistedObject)this).TypeName;

	public override string TypeName => StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceName);

	protected override string InstallPath => SearchAdminUtils.InstallationLocation + "WebServices\\LotusNotes";

	protected override string VirtualPath => "NotesWebService.svc";

	protected override string DefaultEndpointName => "http";

	public override Guid ApplicationClassId => new Guid("e2fb2961-9264-41d9-a97e-c923d8e431a5");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public NotesWebServiceApplication()
	{
		cNotesData = new CNotesData();
		SetupAttachmentDirCleanupTimer();
	}

	private NotesWebServiceApplication(string name, NotesWebService service, SPIisWebServiceApplicationPool applicationPool)
		: base(name, (SPIisWebService)(object)service, applicationPool)
	{
		cNotesData = new CNotesData();
		SetupAttachmentDirCleanupTimer();
	}

	private void SetupAttachmentDirCleanupTimer()
	{
		LoadAttachmentDirectory();
		if (attachmentDirectory != null)
		{
			attachmentDirCleanupTimer = new Timer(CleanupUndeletedAttachments, null, 0, 600000);
		}
	}

	private void LoadAttachmentDirectory()
	{
		attachmentDirectory = null;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Setup");
			object value = registryKey.GetValue("InstallDirectory");
			if (value is string)
			{
				attachmentDirectory = (string)value;
				attachmentDirectory = Path.Combine(attachmentDirectory, "Data");
				attachmentDirectory = Path.Combine(attachmentDirectory, "NotesAttachment");
			}
			else
			{
				ULS.SendTraceTag(1684682551u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The Notes attachment directory path cannot be read from the registry to start the Notes attachment cleanup timer job");
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(1684682552u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The Notes attachment directory path cannot be read from the registry to start the Notes attachment cleanup timer job");
		}
	}

	private void CleanupUndeletedAttachments(object state)
	{
		object obj = 1;
		lock (obj)
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				string[] files;
				try
				{
					files = Directory.GetFiles(attachmentDirectory);
				}
				catch (DirectoryNotFoundException)
				{
					return;
				}
				DateTime dateTime = DateTime.Now.Subtract(new TimeSpan(0, 5, 0));
				string[] array = files;
				foreach (string text in array)
				{
					DateTime lastAccessTime = File.GetLastAccessTime(text);
					if (lastAccessTime < dateTime)
					{
						try
						{
							File.Delete(text);
						}
						catch (Exception)
						{
							ULS.SendTraceTag(1684682553u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Cannot Delete the downloaded Notes Attachment " + text);
						}
					}
				}
			}
		}
	}

	public static NotesWebServiceApplication Create(string name, NotesWebService service, SPIisWebServiceApplicationPool applicationPool)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)service)
		{
			throw new ArgumentNullException("service");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		NotesWebServiceApplication notesWebServiceApplication = new NotesWebServiceApplication(name, service, applicationPool);
		((SPPersistedObject)notesWebServiceApplication).Update();
		((SPIisWebServiceApplication)notesWebServiceApplication).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1, string.Empty);
		((SPIisWebServiceApplication)notesWebServiceApplication).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, string.Empty);
		return notesWebServiceApplication;
	}

	public override void Provision()
	{
		UpgradeEndpoints();
		((SPIisWebServiceApplication)this).Provision();
		((SPPersistedObject)this).Update();
	}

	public SERVERITEM[] EnumerateServers()
	{
		string[] serverNames = null;
		string[] displayUrls = null;
		SERVERITEM[] array = null;
		try
		{
			cNotesData.EnumerateServers(out serverNames, out displayUrls);
		}
		catch (COMException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.EnumerateServers(out serverNames, out displayUrls);
			}
			catch (COMException ex2)
			{
				ULS.SendTraceTag(1684682593u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in EnumerateServers {0}", ex2.ToString());
				ProcessCOMException(ex2.ErrorCode);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684682594u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateServers {0}", ex3.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_SERVERNAMES"));
			}
		}
		catch (NullReferenceException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.EnumerateServers(out serverNames, out displayUrls);
			}
			catch (COMException ex5)
			{
				ULS.SendTraceTag(1684682595u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in EnumerateServers {0}", ex5.ToString());
				ProcessCOMException(ex5.ErrorCode);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1684682596u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateServers {0}", ex6.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_SERVERNAMES"));
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684682597u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateServers {0}", ex7.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_SERVERNAMES"));
		}
		if (serverNames == null)
		{
			ULS.SendTraceTag(1684682598u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The requested item cannot be found");
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_ITEM_NOT_FOUND"));
		}
		if (serverNames.Length != displayUrls.Length)
		{
			ULS.SendTraceTag(1684682599u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "The number of server names ({0}) and display urls ({1}) are different", serverNames.Length, displayUrls.Length);
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		array = new SERVERITEM[serverNames.Length];
		for (int i = 0; i < serverNames.Length; i++)
		{
			array[i] = default(SERVERITEM);
			array[i].serverId = serverNames[i];
			array[i].displayUrl = displayUrls[i].Replace('\\', '/');
			ULS.SendTraceTag(1684682600u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Notes Server - {0} \t Display Url - {1}", array[i].serverId, array[i].displayUrl);
		}
		return array;
	}

	public SERVERITEM GetServer(string serverName)
	{
		ULS.SendTraceTag(1684682601u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.VerboseEx, "Server Name : {0}", serverName);
		return new SERVERITEM
		{
			serverId = serverName
		};
	}

	public DATABASEITEMID[] EnumerateDatabases(string serverName, string lastSeenDatabase)
	{
		string[] databaseNames = null;
		string[] lastModifiedTimes = null;
		string[] displayUrls = null;
		string[] NTSecurityDescriptors = null;
		try
		{
			cNotesData.EnumerateDatabases(serverName, lastSeenDatabase, out databaseNames, out lastModifiedTimes, out displayUrls, out NTSecurityDescriptors);
		}
		catch (COMException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.EnumerateDatabases(serverName, lastSeenDatabase, out databaseNames, out lastModifiedTimes, out displayUrls, out NTSecurityDescriptors);
			}
			catch (COMException ex2)
			{
				ULS.SendTraceTag(1684682602u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in EnumerateDatabases {0}", ex2.ToString());
				ProcessCOMException(ex2.ErrorCode);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684682603u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateDatabases {0}", ex3.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (NullReferenceException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.EnumerateDatabases(serverName, lastSeenDatabase, out databaseNames, out lastModifiedTimes, out displayUrls, out NTSecurityDescriptors);
			}
			catch (COMException ex5)
			{
				ULS.SendTraceTag(1684682604u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in EnumerateDatabases {0}", ex5.ToString());
				ProcessCOMException(ex5.ErrorCode);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1684682605u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateDatabases {0}", ex6.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684682606u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateDatabases {0}", ex7.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		if (databaseNames == null)
		{
			ULS.SendTraceTag(1684682607u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The requested item cannot be found");
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_ITEM_NOT_FOUND"));
		}
		if (databaseNames.Length != lastModifiedTimes.Length)
		{
			ULS.SendTraceTag(1684682608u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "The number of database names ({0}) and last modified times ({1}) are different", databaseNames.Length, lastModifiedTimes.Length);
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		DATABASEITEMID[] array = new DATABASEITEMID[databaseNames.Length];
		for (int i = 0; i < databaseNames.Length; i++)
		{
			array[i] = default(DATABASEITEMID);
			array[i].databaseId = databaseNames[i];
			try
			{
				array[i].lastModifiedTime = DateTime.Parse(lastModifiedTimes[i], CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				array[i].lastModifiedTime = DateTime.MinValue;
			}
			ULS.SendTraceTag(1684682609u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Database Name - {0} \t Last Modified Time - {1}", array[i].databaseId, array[i].lastModifiedTime);
		}
		return array;
	}

	public DATABASEITEM GetDatabase(string databaseName)
	{
		string lastModifiedTime = null;
		string displayUrl = null;
		string NTSecurityDescriptor = null;
		try
		{
			cNotesData.GetDatabase(databaseName, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor);
		}
		catch (COMException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.GetDatabase(databaseName, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor);
			}
			catch (COMException ex2)
			{
				ULS.SendTraceTag(1684682610u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in GetDatabase {0}", ex2.ToString());
				ProcessCOMException(ex2.ErrorCode);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684682611u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in GetDatabase {0}", ex3.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (NullReferenceException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.GetDatabase(databaseName, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor);
			}
			catch (COMException ex5)
			{
				ULS.SendTraceTag(1684682612u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in GetDatabase {0}", ex5.ToString());
				ProcessCOMException(ex5.ErrorCode);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1684682613u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in GetDatabase {0}", ex6.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684682614u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in GetDatabase {0}", ex7.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		if (displayUrl == null || NTSecurityDescriptor == null)
		{
			ULS.SendTraceTag(1684682615u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The requested item cannot be found");
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_ITEM_NOT_FOUND"));
		}
		DATABASEITEM result = new DATABASEITEM
		{
			databaseId = databaseName
		};
		try
		{
			result.lastModifiedTime = DateTime.Parse(lastModifiedTime, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			result.lastModifiedTime = DateTime.MinValue;
		}
		result.displayUrl = displayUrl.Replace('\\', '/');
		ULS.SendTraceTag(1684682616u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Database Name - {0} \t Last Modified Time - {1} \t Display Url - {2}", result.databaseId, result.lastModifiedTime, result.displayUrl);
		result.securityDesc = default(SecurityDescriptor);
		CommonSecurityDescriptor commonSecurityDescriptor = new CommonSecurityDescriptor(isContainer: false, isDS: false, NTSecurityDescriptor);
		byte[] array = new byte[commonSecurityDescriptor.BinaryLength];
		commonSecurityDescriptor.GetBinaryForm(array, 0);
		result.securityDesc.SD = array;
		result.securityDesc.isNTSD = true;
		return result;
	}

	public NOTESITEM[] EnumerateItems(string databasePath, string lastSeenItem)
	{
		string[] documentIDs = null;
		string[] lastModifiedTimes = null;
		string[] displayUrls = null;
		try
		{
			cNotesData.EnumerateItems(databasePath, lastSeenItem, out documentIDs, out lastModifiedTimes, out displayUrls);
		}
		catch (COMException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.EnumerateItems(databasePath, lastSeenItem, out documentIDs, out lastModifiedTimes, out displayUrls);
			}
			catch (COMException ex2)
			{
				ULS.SendTraceTag(1684682617u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in EnumerateItems {0}", ex2.ToString());
				ProcessCOMException(ex2.ErrorCode);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684682618u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in EnumerateItems {0}", ex3.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (NullReferenceException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.EnumerateItems(databasePath, lastSeenItem, out documentIDs, out lastModifiedTimes, out displayUrls);
			}
			catch (COMException ex5)
			{
				ULS.SendTraceTag(1684682800u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in EnumerateItems {0}", ex5.ToString());
				ProcessCOMException(ex5.ErrorCode);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1684682801u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in GetDatabase {0}", ex6.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684682802u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in GetDatabase {0}", ex7.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		if (documentIDs == null)
		{
			ULS.SendTraceTag(1684682803u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Cannot retrieve the items in the database {0}.", databasePath.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_ITEM_NOT_FOUND"));
		}
		if (documentIDs.Length != lastModifiedTimes.Length && documentIDs.Length != displayUrls.Length)
		{
			ULS.SendTraceTag(1684682804u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "The number of items ({0}), last modified times ({1}) and display urls ({2}) are different", documentIDs.Length, lastModifiedTimes.Length, displayUrls.Length);
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		NOTESITEM[] array = new NOTESITEM[documentIDs.Length];
		for (int i = 0; i < documentIDs.Length; i++)
		{
			array[i] = default(NOTESITEM);
			array[i].itemId = documentIDs[i];
			try
			{
				array[i].lastModifiedTime = DateTime.Parse(lastModifiedTimes[i], CultureInfo.InvariantCulture);
			}
			catch (Exception)
			{
				array[i].lastModifiedTime = DateTime.MinValue;
			}
			array[i].displayUrl = displayUrls[i].Replace('\\', '/');
			ULS.SendTraceTag(1684682805u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Item Id - {0} \t Last Modified Time - {1} \t Display Url - {2}", array[i].itemId, array[i].lastModifiedTime, array[i].displayUrl);
		}
		return array;
	}

	public NOTESITEM FetchItem(string itemId)
	{
		string text = null;
		string lastModifiedTime = null;
		string displayUrl = null;
		string NTSecurityDescriptor = null;
		string[] propName = null;
		string[] propType = null;
		string[] propValue = null;
		string[] attachmentName = null;
		try
		{
			cNotesData.FetchItem(itemId, out text, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor, out propName, out propValue, out propType, out attachmentName);
		}
		catch (COMException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.FetchItem(itemId, out text, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor, out propName, out propValue, out propType, out attachmentName);
			}
			catch (COMException ex2)
			{
				ULS.SendTraceTag(1684682806u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in FetchItem {0}", ex2.ToString());
				ProcessCOMException(ex2.ErrorCode);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684682807u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchItem {0}", ex3.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (NullReferenceException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.FetchItem(itemId, out text, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor, out propName, out propValue, out propType, out attachmentName);
			}
			catch (COMException ex5)
			{
				ULS.SendTraceTag(1684682808u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in FetchItem {0}", ex5.ToString());
				ProcessCOMException(ex5.ErrorCode);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1684682809u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchItem {0}", ex6.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684682849u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchItem {0}", ex7.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		NOTESITEM result = new NOTESITEM
		{
			itemId = itemId,
			displayUrl = displayUrl.Replace('\\', '/')
		};
		try
		{
			result.lastModifiedTime = DateTime.Parse(lastModifiedTime, CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			result.lastModifiedTime = DateTime.MinValue;
		}
		INDEXABLECONTENT itemContent = new INDEXABLECONTENT
		{
			content = null,
			extension = "txt"
		};
		try
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			itemContent.content = uTF8Encoding.GetBytes(text);
		}
		catch
		{
			ULS.SendTraceTag(1684682850u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "The indexable content cannot be obtained for item {0}", result.itemId);
			itemContent.content = new byte[0];
		}
		result.itemContent = itemContent;
		ULS.SendTraceTag(1684682851u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Item Id - {0} \t Last Modified Time - {1}", result.itemId, result.lastModifiedTime);
		if (propName != null && propName.Length > 0)
		{
			PROPERTY[] array = new PROPERTY[propName.Length];
			for (int i = 0; i < propName.Length; i++)
			{
				array[i] = default(PROPERTY);
				array[i].Name = propName[i];
				try
				{
					if (propType[i].Equals("Text", StringComparison.InvariantCultureIgnoreCase))
					{
						array[i].Value = propValue[i];
					}
					else if (propType[i].Equals("Number", StringComparison.InvariantCultureIgnoreCase))
					{
						array[i].Value = long.Parse(propValue[i]);
					}
					else if (propType[i].Equals("Date", StringComparison.InvariantCultureIgnoreCase))
					{
						array[i].Value = DateTime.Parse(propValue[i], CultureInfo.InvariantCulture);
					}
					else
					{
						array[i].Value = propValue[i];
					}
				}
				catch (Exception)
				{
					array[i].Value = propValue[i];
				}
				ULS.SendTraceTag(1684682852u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Property Name - {0} \t Value - {1} \t Type - {2}", array[i].Name, array[i].Value, propType[i]);
			}
			result.itemProps = array;
		}
		result.securityDesc = default(SecurityDescriptor);
		CommonSecurityDescriptor commonSecurityDescriptor = new CommonSecurityDescriptor(isContainer: false, isDS: false, NTSecurityDescriptor);
		byte[] array2 = new byte[commonSecurityDescriptor.BinaryLength];
		commonSecurityDescriptor.GetBinaryForm(array2, 0);
		result.securityDesc.SD = array2;
		result.securityDesc.isNTSD = true;
		if (attachmentName != null && attachmentName.Length > 0)
		{
			NOTESATTACHMENTID[] array3 = new NOTESATTACHMENTID[attachmentName.Length];
			for (int j = 0; j < attachmentName.Length; j++)
			{
				array3[j] = default(NOTESATTACHMENTID);
				array3[j].itemId = itemId;
				array3[j].attachmentName = attachmentName[j];
				ULS.SendTraceTag(1684682853u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Attachment Id - {0} \t Name - {1}", array3[j].itemId, array3[j].attachmentName);
			}
			result.attachmentId = array3;
		}
		return result;
	}

	public NOTESATTACHMENT FetchAttachment(string itemId, string attachmentName)
	{
		string attachmentLocalFileName = null;
		byte[] array = null;
		NOTESATTACHMENT result = default(NOTESATTACHMENT);
		try
		{
			cNotesData.GetAttachment(itemId, attachmentName, out attachmentLocalFileName);
		}
		catch (COMException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.GetAttachment(itemId, attachmentName, out attachmentLocalFileName);
			}
			catch (COMException ex2)
			{
				ULS.SendTraceTag(1684682854u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in FetchAttachment {0}", ex2.ToString());
				ProcessCOMException(ex2.ErrorCode);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1684682855u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchAttachment {0}", ex3.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (NullReferenceException)
		{
			try
			{
				cNotesData = new CNotesData();
				cNotesData.GetAttachment(itemId, attachmentName, out attachmentLocalFileName);
			}
			catch (COMException ex5)
			{
				ULS.SendTraceTag(1684682856u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "COMException in FetchAttachment {0}", ex5.ToString());
				ProcessCOMException(ex5.ErrorCode);
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1684682857u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchAttachment {0}", ex6.ToString());
				throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
			}
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(1684682858u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchAttachment {0}", ex7.ToString());
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		if (attachmentLocalFileName == null)
		{
			ULS.SendTraceTag(1684682859u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The temp file name for the attachment {0} could not be obtained", itemId + "\\" + attachmentName);
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_ITEM_NOT_FOUND"));
		}
		FileStream fileStream = null;
		try
		{
			fileStream = new FileStream(attachmentLocalFileName, FileMode.Open, FileAccess.Read);
			array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			NOTESATTACHMENTID attachmentId = new NOTESATTACHMENTID
			{
				itemId = itemId,
				attachmentName = attachmentName
			};
			INDEXABLECONTENT attachmentContent = default(INDEXABLECONTENT);
			attachmentContent.content = new byte[array.Length];
			attachmentContent.content = (byte[])array.Clone();
			int num = attachmentLocalFileName.LastIndexOf('.');
			if (num != -1)
			{
				string extension = attachmentLocalFileName.Substring(num + 1);
				attachmentContent.extension = extension;
			}
			result.attachmentId = attachmentId;
			result.attachmentContent = attachmentContent;
		}
		catch (FileNotFoundException ex8)
		{
			ULS.SendTraceTag(1684682860u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Exception in FetchAttachment {0}", ex8.ToString());
			ULS.SendTraceTag(1684682861u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "The temp file  {0} for the attachment {1} could not be found in the temp directory", attachmentLocalFileName, itemId + "\\" + attachmentName);
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		}
		finally
		{
			try
			{
				fileStream.Close();
			}
			catch (Exception)
			{
				array = null;
				ULS.SendTraceTag(1684682862u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Temp  file {0} for the attachment {1} could not be closed.", attachmentLocalFileName, itemId + "\\" + attachmentName);
			}
		}
		try
		{
			File.Delete(attachmentLocalFileName);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(1684682863u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "Temp  file {0} for the attachment {1} could not be Deleted.The file needs to be deleted manually.", attachmentLocalFileName, itemId + "\\" + attachmentName);
		}
		return result;
	}

	private SPIisWebServiceEndpoint GetEndpointByName(string endpointName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		if (endpointName == null)
		{
			return null;
		}
		SPIisWebServiceEndpoint result = null;
		foreach (SPIisWebServiceEndpoint endpoint in ((SPIisWebServiceApplication)this).Endpoints)
		{
			SPIisWebServiceEndpoint val = endpoint;
			if (string.Equals(endpointName, ((SPPersistedObject)val).Name, StringComparison.Ordinal))
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private void UpgradeEndpoints()
	{
		SPIisWebServiceEndpoint endpointByName = GetEndpointByName("http");
		if ((SPPersistedObject)null == (SPPersistedObject)(object)endpointByName)
		{
			ULS.SendTraceTag(1731342450u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Adding the http endpoint to application '{0}", ((object)this).ToString());
			((SPIisWebServiceApplication)this).AddServiceEndpoint("http", (SPIisWebServiceBindingType)1, string.Empty);
		}
		SPIisWebServiceEndpoint endpointByName2 = GetEndpointByName("https");
		if ((SPPersistedObject)null == (SPPersistedObject)(object)endpointByName2)
		{
			ULS.SendTraceTag(1731342451u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Adding the https endpoint to application '{0}", ((object)this).ToString());
			((SPIisWebServiceApplication)this).AddServiceEndpoint("https", (SPIisWebServiceBindingType)2, string.Empty);
		}
		SPIisWebServiceEndpoint endpointByName3 = GetEndpointByName(string.Empty);
		if (!((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName3))
		{
			return;
		}
		try
		{
			ULS.SendTraceTag(1731342452u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Removing the old endpoint from application '{0}", ((object)this).ToString());
			SPIisWebServiceEndpoint defaultEndpoint = ((SPIisWebServiceApplication)this).DefaultEndpoint;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultEndpoint && string.Equals(((SPPersistedObject)endpointByName3).Name, ((SPPersistedObject)defaultEndpoint).Name, StringComparison.Ordinal))
			{
				endpointByName = GetEndpointByName("http");
				endpointByName2 = GetEndpointByName("https");
				if ((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName)
				{
					((SPIisWebServiceApplication)this).DefaultEndpoint = endpointByName;
					((SPPersistedObject)this).Update();
				}
				else
				{
					if (!((SPPersistedObject)null != (SPPersistedObject)(object)endpointByName2))
					{
						ULS.SendTraceTag(1731342453u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "An error occurred while deleting the old endpoint from application '{0}'.  The net.tcp endpoint cannot be deleted because an alternative default endpoint cannot be found.", ((object)this).ToString());
						return;
					}
					((SPIisWebServiceApplication)this).DefaultEndpoint = endpointByName2;
					((SPPersistedObject)this).Update();
				}
			}
			((SPPersistedObject)endpointByName3).Unprovision();
			((SPPersistedObject)endpointByName3).Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731342454u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "An error occurred while deleting the net.tcp endpoint from application '{0}'.  Exception details: {1}", ((object)this).ToString(), ex.ToString());
		}
	}

	private void ProcessCOMException(long errorCode)
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		switch ((uint)errorCode)
		{
		case 2147755521u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_UNEXPECTED_STATE"));
		case 271874u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_S_IGNORE_ID"));
		case 2147755524u:
			throw new ObjectNotFoundException(StringResourceManager.GetStringByStringId("NOTESPH_E_ITEM_NOT_FOUND"));
		case 2147755525u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_SERVER_CONFIG"));
		case 2147755526u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_ATTACHMENTS"));
		case 2147755527u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_NO_NTID"));
		case 2147755528u:
			throw new AccessDeniedException(StringResourceManager.GetStringByStringId("NOTESPH_E_DB_ACCESS_DENIED"));
		case 2147755529u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_NOTESSETUP_ID_MAPPING_ERROR"));
		case 271888u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_S_LISTKNOWNFIELDS"));
		case 2147755537u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("NOTESPH_E_FAIL"));
		case 2147750405u:
			throw new AccessDeniedException(StringResourceManager.GetStringByStringId("PRTH_E_ACCESS_DENIED"));
		case 2147750406u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("PRTH_E_SERVER_ERROR"));
		case 2147750400u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("PRTH_E_COMM_ERROR"));
		case 2147750401u:
			throw new ObjectNotFoundException(StringResourceManager.GetStringByStringId("PRTH_E_OBJ_NOT_FOUND"));
		case 2147750408u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("PRTH_E_BAD_REQUEST"));
		case 2147942414u:
			throw new ApplicationException(StringResourceManager.GetStringByStringId("E_OUTOFMEMORY"));
		}
	}
}
