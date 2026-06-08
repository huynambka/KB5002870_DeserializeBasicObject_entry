using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Search.Server.comadmin;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.NotesWebServiceWrapper;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CNotesData : IDisposable
{
	private INotesData iNotesData;

	public CNotesData()
	{
		try
		{
			NotesDataClass notesDataClass = new NotesDataClass();
			iNotesData = notesDataClass;
		}
		catch (COMException ex)
		{
			if (ex.ErrorCode == -2147221164)
			{
				ULS.SendTraceTag(1443680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CNotesData ctor:  Caught COM exception with error code == REGDB_E_CLASSNOTREG.  This typically means the Lotus Notes connector has not been installed.  Exception: {0}", ex.ToString());
			}
			else
			{
				ProcessException(ex);
			}
		}
		catch (Exception ex2)
		{
			ProcessException(ex2);
		}
	}

	public void EnumerateServers(out string[] serverNames, out string[] displayUrls)
	{
		iNotesData.EnumerateServers(out serverNames, out displayUrls);
	}

	public void EnumerateDatabases(string containerName, string lastSeenDatabase, out string[] databaseNames, out string[] lastModifiedTimes, out string[] displayUrls, out string[] NTSecurityDescriptors)
	{
		iNotesData.EnumerateDatabases(containerName, lastSeenDatabase, out databaseNames, out lastModifiedTimes, out displayUrls, out NTSecurityDescriptors);
	}

	public void GetDatabase(string databasePath, out string lastModifiedTime, out string displayUrl, out string NTSecurityDescriptor)
	{
		iNotesData.GetDatabase(databasePath, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor);
	}

	public void EnumerateItems(string databasePath, string lastSeenItem, out string[] documentIDs, out string[] lastModifiedTimes, out string[] displayUrls)
	{
		iNotesData.EnumerateItems(databasePath, lastSeenItem, out documentIDs, out lastModifiedTimes, out displayUrls);
	}

	public void FetchItem(string noteID, out string text, out string lastModifiedTime, out string displayUrl, out string NTSecurityDescriptor, out string[] propName, out string[] propValue, out string[] propType, out string[] attachmentName)
	{
		iNotesData.FetchItem(noteID, out text, out lastModifiedTime, out displayUrl, out NTSecurityDescriptor, out propName, out propValue, out propType, out attachmentName);
	}

	public void GetAttachment(string noteID, string attachmentName, out string attachmentLocalFileName)
	{
		iNotesData.GetAttachment(noteID, attachmentName, out attachmentLocalFileName);
	}

	public void GetDocumentSecurityDescriptor(string databasePath, string notesID, out string NTSecurityDescriptor)
	{
		iNotesData.GetDocumentSecurityDescriptor(databasePath, notesID, out NTSecurityDescriptor);
	}

	public void GetDatabaseSecurityDescriptor(string databasePath, out string NTSecurityDescriptor)
	{
		iNotesData.GetDatabaseSecurityDescriptor(databasePath, out NTSecurityDescriptor);
	}

	public void Dispose()
	{
		Marshal.ReleaseComObject(iNotesData);
		iNotesData = null;
	}

	private void ProcessException(Exception ex)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1443681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CNotesData ctor:  Caught exception instantiating NotesDataClass.  Will restart Lotus Notes connector webservice.  Original exception:  {0}", ex.ToString());
		COMAdminCatalog val = (COMAdminCatalog)new COMAdminCatalogClass();
		((ICOMAdminCatalog2)val).Connect("");
		_ = (COMAdminCatalogCollection)((ICOMAdminCatalog2)val).GetCollection("Applications");
		try
		{
			((ICOMAdminCatalog2)val).ShutdownApplication("Notes Application");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1443682u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CNotesData ctor:  Caught exception stopping Lotus Notes connector webservice: {0}", ex2.ToString());
			return;
		}
		try
		{
			((ICOMAdminCatalog2)val).StartApplication("Notes Application");
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1443683u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CNotesData ctor:  Caught exception starting Lotus Notes connector webservice: {0}", ex3.ToString());
		}
	}
}
