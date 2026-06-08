using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Word.Server;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices;

internal class FolderIterator
{
	private SPList m_inputList;

	private SPList m_outputList;

	private SPFolder m_inputFolder;

	private SPFolder m_outputFolder;

	private bool m_recurse;

	private SPFolderCollection m_outputSubFolders;

	private Group m_group;

	private ConversionJobSettings m_settings;

	private FolderIterator m_parent;

	private ContentIterator m_contentIterator;

	private int m_depth;

	private bool m_outputRootChecked;

	private bool m_outputFolderExists;

	private int m_filesAdded;

	private int m_filesScanned;

	private int m_foldersScanned;

	private int m_foldersCreated;

	internal ContentIterator ContentIterator => m_contentIterator;

	internal SPList InputList => m_inputList;

	internal SPList OutputList => m_outputList;

	internal SPSecurableObject InputRoot
	{
		get
		{
			if (m_inputFolder.Item != null)
			{
				return (SPSecurableObject)(object)m_inputFolder.Item;
			}
			return (SPSecurableObject)(object)m_inputList;
		}
	}

	internal SPSecurableObject OutputRoot
	{
		get
		{
			if (m_outputFolder.Item != null)
			{
				return (SPSecurableObject)(object)m_outputFolder.Item;
			}
			return (SPSecurableObject)(object)m_outputList;
		}
	}

	internal Group Group => m_group;

	internal int Depth => m_depth;

	internal ConversionJobSettings Settings => m_settings;

	internal int FilesAdded => m_filesAdded;

	internal int FilesScanned => m_filesScanned;

	internal int FoldersScanned => m_foldersScanned;

	internal int FoldersCreated => m_foldersCreated;

	internal static bool IsExtensionReadable(ConversionJobSettings settings, string extension)
	{
		return WordServiceFormats.IsExtensionReadable(extension);
	}

	internal static string GetOutputFilename(ConversionJobSettings settings, string inputFilename)
	{
		string text = inputFilename;
		if (settings != null && settings.OutputFormat != SaveFormat.Automatic)
		{
			text = Path.ChangeExtension(text, WordServiceFormats.GetDefaultExtension(settings.OutputFormat));
		}
		return text;
	}

	internal FolderIterator(FolderIterator parent, SPFolder inputFolder, SPFolder outputFolder)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		m_parent = parent;
		m_inputList = parent.InputList;
		m_outputList = parent.OutputList;
		m_settings = parent.Settings;
		m_inputFolder = inputFolder;
		m_outputFolder = outputFolder;
		m_group = parent.Group;
		m_recurse = true;
		m_depth = parent.Depth + 1;
	}

	internal FolderIterator(SPList inputList, SPFolder inputFolder, SPList outputList, SPFolder outputFolder, bool recurse, ConversionJobSettings settings)
	{
		m_inputList = inputList;
		m_inputFolder = inputFolder;
		m_outputList = outputList;
		m_outputFolder = outputFolder;
		m_recurse = recurse;
		m_settings = settings;
		Uri inputRoot = new Uri(inputFolder.GetAbsoluteUrl());
		Uri outputRoot = new Uri(outputFolder.GetAbsoluteUrl());
		m_group = new Group(inputRoot, outputRoot);
	}

	private void ProcessListItemFile(SPListItem item)
	{
		m_filesScanned++;
		SPFile file = item.File;
		string extension = Path.GetExtension(file.Name);
		if (IsExtensionReadable(m_settings, extension))
		{
			Uri uri = new Uri(file.GetAbsoluteUrl());
			string itemUrl = uri.AbsoluteUri.Substring(m_group.InputRoot.AbsoluteUri.Length);
			string outputFilename = GetOutputFilename(m_settings, file.Name);
			string text = "/" + m_outputFolder.Url + "/" + outputFilename;
			string outputUrl = m_outputList.ParentWeb.Url + text;
			CheckInputFile(item);
			CheckOutputFile(outputUrl);
			m_group.AddItem(itemUrl);
			m_filesAdded++;
		}
	}

	private void CheckInputFile(SPListItem item)
	{
		if (((SPSecurableObject)item).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)item).CheckPermissions((SPBasePermissions)65569);
		}
	}

	private void CheckOutputFile(string outputUrl)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		CheckOutputRoot();
		if (!m_outputFolderExists)
		{
			return;
		}
		SPFile file = m_outputList.ParentWeb.GetFile(outputUrl);
		if (file.Exists)
		{
			if ((int)file.CheckOutType != 2)
			{
				throw new Exception(ResourceHelper.FormatString(LocStringId.OutputFileCheckedOutError_Filename, file));
			}
			if (((SPSecurableObject)file.Item).HasUniqueRoleAssignments)
			{
				((SPSecurableObject)file.Item).CheckPermissions((SPBasePermissions)65574);
			}
			if (m_settings.OutputSaveBehavior == SaveBehavior.NeverOverwrite)
			{
				throw new Exception(ResourceHelper.FormatString(LocStringId.OutputFileAlreadyExists_Filename, file));
			}
			if (m_settings.OutputSaveBehavior == SaveBehavior.AppendOnly && !m_outputList.EnableVersioning)
			{
				throw new Exception(ResourceHelper.FormatString(LocStringId.OutputFileExistsNoVersioning_Filename, file));
			}
		}
	}

	private void ProcessListItemFolder(SPListItem item)
	{
		if (m_recurse)
		{
			m_foldersScanned++;
			SPFolder folder = item.Folder;
			string text = m_outputFolder.Url + "/" + folder.Name;
			SPFolder folder2 = m_outputList.ParentWeb.GetFolder(text);
			FolderIterator folderIterator = new FolderIterator(this, folder, folder2);
			folderIterator.Execute();
			m_filesAdded += folderIterator.FilesAdded;
			m_filesScanned += folderIterator.FilesScanned;
			m_foldersScanned += folderIterator.FoldersScanned;
			m_foldersCreated += folderIterator.FoldersCreated;
		}
	}

	private void ProcessListItems(SPListItemCollection items)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val = item;
			if ((int)val.FileSystemObjectType == 0)
			{
				ProcessListItemFile(val);
			}
			else if ((int)val.FileSystemObjectType == 1)
			{
				ProcessListItemFolder(val);
			}
		}
	}

	private bool ProcessListItemsError(SPListItemCollection items, Exception exc)
	{
		Log.SendExceptionTag(1832023609u, Log.Category.ObjectModel, exc);
		return true;
	}

	internal static SPQuery GetBaseQuery(SPFolder folder)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewFields = "<FieldRef Name=\"ID\" />" + "<FieldRef Name=\"Title\" />" + "<FieldRef Name=\"FileRef\" />" + "<FieldRef Name=\"FileDirRef\" />" + "<FieldRef Name=\"FileLeafRef\" />" + "<FieldRef Name=\"FSObjType\" />" + "<FieldRef Name=\"IsCheckedoutToLocal\" />" + "<FieldRef Name=\"CheckoutUserId\" />";
		val.ViewFieldsOnly = true;
		val.IncludePermissions = true;
		val.Folder = folder;
		val.RowLimit = 2000u;
		val.Query = ContentIterator.ItemEnumerationOrderByPath;
		return val;
	}

	private void CheckInputRoot()
	{
		InputRoot.CheckPermissions((SPBasePermissions)67174433);
	}

	protected void CreateOutputSubFolder(SPFolder outputSubFolder)
	{
		if (m_parent != null)
		{
			m_parent.CreateOutputSubFolder(outputSubFolder);
			return;
		}
		if (m_outputSubFolders == null)
		{
			m_outputSubFolders = m_outputFolder.SubFolders;
		}
		m_outputSubFolders.Add(outputSubFolder.Url);
		m_foldersCreated++;
	}

	protected void CheckOutputRoot()
	{
		if (!m_outputRootChecked)
		{
			m_outputRootChecked = true;
			if (m_parent != null)
			{
				m_parent.CheckOutputRoot();
			}
			m_outputFolderExists = m_outputFolder.Exists;
			if (m_outputFolderExists)
			{
				OutputRoot.CheckPermissions((SPBasePermissions)67174435);
				return;
			}
			Log.ShipAssertTag(1832023651u, Log.Category.ObjectModel, m_parent != null, "Root output folder must exist!");
			m_parent.CreateOutputSubFolder(m_outputFolder);
		}
	}

	internal void Execute()
	{
		Log.TraceTag(1832023652u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: FolderIterator start: source='{0}'; dest='{1}'; depth={2}, recurse={3}", m_inputFolder, m_outputFolder, m_depth, m_recurse);
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		CheckInputRoot();
		SPQuery baseQuery = GetBaseQuery(m_inputFolder);
		ContentIterator ciParent = null;
		if (m_parent != null)
		{
			ciParent = m_parent.ContentIterator;
		}
		m_contentIterator = new ContentIterator(string.Format(CultureInfo.CurrentUICulture, "WordServices-FolderIterator-{0}", new object[1] { m_depth }), ciParent);
		m_contentIterator.ProcessListItems(m_inputList, baseQuery, (ContentIterator.ItemsProcessor)ProcessListItems, (ContentIterator.ItemsProcessorErrorCallout)ProcessListItemsError);
		stopwatch.Stop();
		Log.TraceTag(1832023653u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: FolderIterator end: source='{0}'; dest='{1}'; depth={2}; elapsed time={3:N} ms; files added={4}/{5}; sub-folders={6}", m_inputFolder, m_outputFolder, m_depth, stopwatch.ElapsedMilliseconds, m_depth, m_filesAdded, m_filesScanned, m_foldersScanned);
	}

	internal void CheckSingleItem(SPFile inputFile, SPFile outputFile, bool checkFileSize = true)
	{
		Log.TraceTag(1832023654u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: FolderIterator start a single item: source='{0}'; dest='{1}'", inputFile.Url, outputFile.Url);
		Stopwatch stopwatch = Log.StartPerfStopwatch();
		try
		{
			CheckInputFile(inputFile.Item);
			CheckOutputFile(outputFile.Url);
		}
		catch (Exception ex)
		{
			Log.TraceTag(2143118u, Log.Category.ObjectModel, Log.Level.Info, "OM: Check file failed: {0}", ex);
			throw;
		}
		stopwatch.Stop();
		Log.TraceTag(1832023656u, Log.Category.ObjectModel, Log.Level.Verbose, "OM: FolderIterator start a single item: source='{0}'; dest='{1}'; elapsed time={2:N} ms", inputFile.Url, outputFile.Url, stopwatch.ElapsedMilliseconds);
	}
}
