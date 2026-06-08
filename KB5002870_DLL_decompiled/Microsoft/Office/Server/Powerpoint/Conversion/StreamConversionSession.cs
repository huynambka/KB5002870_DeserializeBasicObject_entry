using System;
using System.IO;
using System.IO.Packaging;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.Framework;
using Microsoft.Office.Web.Conversion.Storage;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal class StreamConversionSession : ConversionSession
{
	private StreamConversionRequest m_request;

	private LocalStore m_localStore;

	private ConversionStoreItem m_storeItem;

	private WorkingFolder m_workingFolder;

	public override string LogId => ((ConversionSession)this).Guid.ToString();

	public override bool IsCompleted => false;

	public override bool IsUnique => false;

	public override bool ShouldSendResponseAfterWorkerFinished => true;

	public override string SubscriberId => m_request.Id.ToString();

	private WorkingFolder WorkingFolder
	{
		get
		{
			Log.ShipAssertTag(1832481134u, (LogCategory)684, m_workingFolder != null, "Attempting to use a null working folder");
			return m_workingFolder;
		}
	}

	public StreamConversionSession(StreamConversionRequest request, LocalStore store)
		: base(request.Id, request.Id)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		m_request = request;
		m_localStore = store;
		m_storeItem = new ConversionStoreItem(request.Format);
	}

	public override string GetLocalOutputDirectory()
	{
		return m_workingFolder.WorkingDirectory;
	}

	public override string GetLocalSourceDirectory()
	{
		return m_workingFolder.LocalDocumentDirectory;
	}

	public override string GetLocalSourceFileName()
	{
		return Path.Combine(m_workingFolder.LocalDocumentDirectory, GetInputFileName(m_request.FileExtension));
	}

	public override StoreItem GetStoreItem()
	{
		return (StoreItem)(object)m_storeItem;
	}

	public override FileItem GetFileItemForWrite(string itemName, IStorageAppWorker worker)
	{
		return m_localStore.GetFileItemForWrite(worker, m_workingFolder, itemName, true);
	}

	public override WorkerType GetWorkerTypes()
	{
		return WorkerType.WorkerType2;
	}

	public override void NotifyItemWritten(string itemName, IStorageAppWorker worker)
	{
		((ConversionSession)this).NotifyItemWritten(itemName, worker);
	}

	public override bool ValidateOutputFilename(string fullyQualifiedName)
	{
		return ((ConversionSession)this).ValidateOutputFilename(fullyQualifiedName);
	}

	public override void Close(ConversionResult result)
	{
		m_localStore.UnlockDocumentOutput(ref m_workingFolder, ((ConversionSession)this).Guid.ToString(), ViewFormatHelper.GetOutputFormat((ViewFormat)18, (string)null, false), result);
		Log.TraceTag(136866u, (LogCategory)684, Log.Level.Info, "Session {0} closed", ((ConversionSession)this).LogId);
	}

	public override IAsyncResult BeginPreProcessing(IAppManagerEnvironment env, Guid appManagerGuid, DownloadManager downloadManager, AsyncCallback callback, object state)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		AsyncResult<ConversionResult> asyncResult = new AsyncResult<ConversionResult>(callback, state);
		using (new CorrelationStarter(((ConversionSession)this).CorrelationGuid))
		{
			Log.TraceTag(1832481135u, (LogCategory)684, Log.Level.Verbose, "BeginPreProcessing for {0}", ((ConversionSession)this).LogId);
			try
			{
				m_workingFolder = m_localStore.LockDocumentOutput(((ConversionSession)this).Guid.ToString(), ((StoreItem)m_storeItem).OutputFormat, ((ConversionSession)this).LogId);
				((ConversionSession)this).WorkerRequest = (WorkerRequest)(object)new ConversionWorkerRequest(((ConversionSession)this).Guid, m_storeItem.ConversionFormat, (m_request.Settings == null) ? null : m_request.Settings.ToDictionary(), Path.Combine(m_workingFolder.WorkingDirectory, ((StoreItem)m_storeItem).ItemName));
				if (!((ConversionSession)this).WorkerRequest.IsFileTypeEnabled(m_request.FileExtension))
				{
					Log.TraceTag(295691u, (LogCategory)684, Log.Level.Info, "Request {0} rejected because extension {1} is disabled", ((ConversionSession)this).LogId, m_request.FileExtension);
					return asyncResult.SetCompleted(ConversionResult.DocumentFileExtensionDisabled, null, completedSynchronously: true);
				}
				string localSourceFileName = ((ConversionSession)this).GetLocalSourceFileName();
				if (File.Exists(localSourceFileName))
				{
					Log.TraceTag(295692u, (LogCategory)684, Log.Level.Info, "File {0} is already in the local cache", localSourceFileName);
					return asyncResult.SetCompleted(ConversionResult.Success, null, completedSynchronously: true);
				}
				using FileStream fileStream = new FileStream(localSourceFileName, FileMode.CreateNew);
				Log.TraceTag(1832481136u, (LogCategory)684, Log.Level.Info, "Begin writing stream to local file {0}", localSourceFileName);
				m_request.InputData.CopyTo(fileStream, 65536);
				Log.TraceTag(312914u, (LogCategory)684, Log.Level.Info, "Done writing {0} bytes to local file", fileStream.Length);
				return asyncResult.SetCompleted(ConversionResult.Success, null, completedSynchronously: true);
			}
			catch (IOException ex)
			{
				Log.TraceTag(1832481137u, (LogCategory)684, Log.Level.Error, "I/O exception in BeginPreProcessing for {0}. Exception: {1}", ((ConversionSession)this).LogId, ex);
				return asyncResult.SetCompleted(ConversionResult.CantFindSourceDocument, null, completedSynchronously: true);
			}
		}
	}

	public override ConversionResult EndPreProcessing(IAsyncResult asyncResult)
	{
		return ((ConversionSession)this).EndPreProcessing(asyncResult);
	}

	public Stream GetResponseData()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		Log.TraceTag(136867u, (LogCategory)684, Log.Level.Info, "GetResponseData for {0}", ((ConversionSession)this).LogId);
		if ((int)m_request.Format != 14)
		{
			return m_localStore.GetStoreItemWithAddRef(((ConversionSession)this).Guid.ToString(), (StoreItem)(object)m_storeItem);
		}
		return GetPackageStream();
	}

	private Stream GetPackageStream()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		FileInfo[] files = new DirectoryInfo(m_workingFolder.WorkingDirectory).GetFiles();
		MemoryStream memoryStream = new MemoryStream();
		using (ZipPackage zipPackage = (ZipPackage)Package.Open(memoryStream, FileMode.CreateNew))
		{
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string text = null;
				if (fileInfo.Extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
				{
					text = "image/png";
				}
				else
				{
					if (!fileInfo.Extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					text = "image/jpeg";
				}
				PackagePart packagePart = zipPackage.CreatePart(new Uri("/" + fileInfo.Name, UriKind.Relative), text);
				ConversionStoreItem conversionStoreItem = new ConversionStoreItem(m_request.Format, fileInfo.Name);
				using FileStream fileStream = (FileStream)m_localStore.GetStoreItemWithAddRef(((ConversionSession)this).Guid.ToString(), (StoreItem)(object)conversionStoreItem);
				using Stream destination = packagePart.GetStream();
				fileStream.CopyTo(destination);
			}
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	private static string GetInputFileName(string extension)
	{
		if (extension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			return "input" + extension;
		}
		return "input." + extension;
	}
}
