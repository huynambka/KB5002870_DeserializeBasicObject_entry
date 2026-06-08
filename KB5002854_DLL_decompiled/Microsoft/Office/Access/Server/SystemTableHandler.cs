using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal abstract class SystemTableHandler
{
	protected delegate void FileWriter(TextWriter textWriter);

	private SPWeb m_web;

	private CompilerManager m_manager;

	private bool m_cancelEventWithError;

	private string m_errorMessage;

	public SPWeb Web => m_web;

	public CompilerManager Manager => m_manager;

	public bool CancelEventWithError
	{
		get
		{
			return m_cancelEventWithError;
		}
		set
		{
			m_cancelEventWithError = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return m_errorMessage;
		}
		set
		{
			m_errorMessage = value;
		}
	}

	public SystemTableHandler(SPWeb web, CompilerManager manager)
	{
		m_web = web;
		m_manager = manager;
	}

	public static SystemTableHandler GetHandler(SPWeb web, AccessServerObjectType type)
	{
		return CreateSystemTableHandler(web, type, null);
	}

	public static SystemTableHandler GetHandler(SPWeb web, AccessServerObjectType type, CompilerManager manager)
	{
		return CreateSystemTableHandler(web, type, manager);
	}

	[Conditional("DEBUG")]
	public void AssertFileExists(string fileName)
	{
	}

	[Conditional("DEBUG")]
	public void AssertFileDoesntExist(string fileName)
	{
	}

	public abstract UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item);

	public abstract void ItemAdding(MSysAsoItem item);

	public abstract void ItemUpdating(MSysAsoItem oldItem, MSysAsoItem newItem);

	public abstract void ItemDeleting(MSysAsoItem item);

	public abstract void CompileItem(MSysAsoItem item);

	internal static void BuildShimQuery(StringWriter sw, string baseQueryName, IEnumerable<string> fields)
	{
		using XmlWriter xmlWriter = new XmlTextWriter(sw);
		xmlWriter.WriteStartElement("Query");
		xmlWriter.WriteAttributeString("xmlns", "http://schemas.microsoft.com/office/accessservices/2009/11/application");
		xmlWriter.WriteStartElement("References");
		xmlWriter.WriteStartElement("Reference");
		xmlWriter.WriteAttributeString("Source", baseQueryName);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
		xmlWriter.WriteStartElement("Results");
		foreach (string field in fields)
		{
			xmlWriter.WriteStartElement("Property");
			xmlWriter.WriteAttributeString("Source", baseQueryName);
			xmlWriter.WriteAttributeString("Name", field);
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	protected static void SaveFile(SPFolder folder, string fileName, byte[] fileBytes)
	{
		//IL_004f: Expected O, but got Unknown
		try
		{
			fileName = SPHttpUtility.UrlPathEncode(fileName, false);
			ULS.SendTraceTag(1701276978u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "SystemTableHandler.SaveFile: Saving file '{0}' on thread {1}.", fileName, Thread.CurrentThread.ManagedThreadId);
			folder.Files.Add(fileName, fileBytes, true);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1701276979u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Unexpected, "SystemTableHandler.SaveFile: Failed to save file '{0}'.  Caught exception '{1}'. Please open a bug.", fileName, ex2);
			throw;
		}
	}

	protected static byte[] WritePageToUTF8(FileWriter pageWriter, int defaultSize)
	{
		MemoryStream memoryStream = new MemoryStream(defaultSize);
		using (StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8))
		{
			pageWriter(streamWriter);
			streamWriter.Flush();
		}
		return memoryStream.ToArray();
	}

	protected void DeleteFile(SPFolder folder, string fileName)
	{
		fileName = SPHttpUtility.UrlPathEncode(fileName, false);
		if (folder.TryGetFile(fileName, out var file))
		{
			ULS.SendTraceTag(1701276980u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "SystemTableHandler.DeleteFile: Deleting file '{0}' on thread {1}.", fileName, Thread.CurrentThread.ManagedThreadId);
			file.Delete();
		}
	}

	protected virtual SPFolder GetFolder()
	{
		return Web.Folders["AccessServices"];
	}

	protected bool CheckFileExists(string fileName)
	{
		SPFile file;
		return GetFolder().TryGetFile(fileName, out file);
	}

	protected void AddQueryObject(string queryName, string queryAxl)
	{
		m_manager.MSysAso.AddItem(queryName, AccessServerObjectType.Query, AccessServerObjectFlags.SystemObject, queryAxl);
		m_manager.SystemQueryAdded = true;
	}

	protected void DeleteQueryObject(string queryName)
	{
		if (m_manager == null)
		{
			MSysAso mSysAso = new MSysAso(m_web);
			mSysAso.DeleteItem(queryName, AccessServerObjectType.Query, AccessServerObjectFlags.SystemObject);
		}
		else
		{
			m_manager.MSysAso.DeleteItem(queryName, AccessServerObjectType.Query, AccessServerObjectFlags.SystemObject);
		}
	}

	protected void DeleteSystemQueries(string objectName, AccessServerObjectType objectType)
	{
		MSysAso mSysAso = null;
		mSysAso = ((Manager != null) ? Manager.MSysAso : new MSysAso(Web));
		Regex systemQueryPattern = new Regex("^_sq_[frc]" + objectName + "_[0-9]+$");
		ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection spItems)
		{
			//IL_003b: Expected O, but got Unknown
			for (int num = ((SPBaseCollection)spItems).Count - 1; num >= 0; num--)
			{
				try
				{
					SPListItem val = spItems[num];
					string input = (string)((SPItem)val)["Title"];
					if (systemQueryPattern.IsMatch(input))
					{
						((SPItem)val).Delete();
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode != -2130575338)
					{
						throw;
					}
				}
			}
		};
		mSysAso.ProcessSystemQueries(objectName, objectType, itemsProcessor, null);
	}

	private static SystemTableHandler CreateSystemTableHandler(SPWeb web, AccessServerObjectType objectType, CompilerManager manager)
	{
		switch (objectType)
		{
		case AccessServerObjectType.Entity:
			return new EntityObjectHandler(web);
		case AccessServerObjectType.Query:
			return new QueryObjectHandler(web);
		case AccessServerObjectType.Form:
			return new FormObjectHandler(web, manager);
		case AccessServerObjectType.Report:
			return new ReportObjectHandler(web, manager);
		case AccessServerObjectType.Macro:
			return new MacroObjectHandler(web);
		case AccessServerObjectType.Image:
		case AccessServerObjectType.Cluster:
			return new ImageObjectHandler(web);
		default:
			return null;
		}
	}
}
