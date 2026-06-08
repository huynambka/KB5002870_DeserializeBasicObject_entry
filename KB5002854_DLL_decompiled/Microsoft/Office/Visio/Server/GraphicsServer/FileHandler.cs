using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class FileHandler
{
	private const string VisioServerStreamName = "VisioServerData";

	private long diagramSize;

	private Core core;

	private DiagramRequest diagramRequest;

	private Guid fileUniqueID;

	private DateTime timeLastModified;

	internal FileHandler(Core core)
	{
		this.core = core;
	}

	public PublishedDiagram OpenFile(DiagramRequest request)
	{
		ULS.SendTraceTag(1647601770u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.OpenFile");
		return OpenFile(request, needXml: false);
	}

	public PublishedDiagram OpenFile(DiagramRequest request, bool needXml)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		ULS.SendTraceTag(1681160822u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.OpenFile(request, needXml)");
		diagramRequest = request;
		string text = ((BaseRequestContract)request).FileUri.ToString();
		if (!text.EndsWith("VDW", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(897087025u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "The file {0} is not a .vdw file", text);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)15));
		}
		if (core.EnablePublishedFileCache)
		{
			PublishedFileCacheItem publishedFileCacheItem = PublishedFileCacheManager.Get(diagramRequest);
			if (publishedFileCacheItem != null && publishedFileCacheItem.PublishedFile != null)
			{
				ULS.SendTraceTag(909207920u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "The file {0} exists in the file cache", ((BaseRequestContract)diagramRequest).FileUri.ToString());
				return (PublishedDiagram)publishedFileCacheItem.PublishedFile;
			}
		}
		ULS.SendTraceTag(4285460u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] Begin loading file: {0} Available Memory: {1}", ((BaseRequestContract)request).FileUri.AbsoluteUri, PerfmonMemoryCounter.AvailableMemoryInMB().ToString());
		PerfmonDuration val = new PerfmonDuration();
		val.Start(PCID.VsrvVGSFileRetrievalAndParsingTime, PCID.VsrvVGSFileRetrievalAndParsingTimeBase);
		PublishedDiagram publishedDiagram = new PublishedDiagram(text);
		publishedDiagram.CurrentPageIndex = Convert.ToUInt64(((BaseRequestContract)request).PageNumber);
		IStorage storage = Open(readOnly: true);
		IStream stm = Open(storage, "VisioServerData", readOnly: true);
		using (MemoryStream memoryStream = Read(stm))
		{
			storage.Revert();
			Close(storage, stm);
			if (memoryStream == null)
			{
				ULS.SendTraceTag(897087026u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "The file {0} does not contain server data", text);
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)16));
			}
			try
			{
				MetroHandler metroHandler = new MetroHandler();
				metroHandler.ProcessMetroPackage(memoryStream, publishedDiagram, needXml, diagramRequest.HcSettings);
			}
			catch (FaultException<VisioGraphicsServiceFault>)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULSEvent.eventVsrvFileParseFailed.Send(text, ex2.ToString());
				ULS.SendTraceTag(4015199u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Failed to Open File: Exception={0}", ex2);
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)17));
			}
		}
		publishedDiagram.FileUniqueID = fileUniqueID;
		publishedDiagram.TimeLastModified = timeLastModified;
		publishedDiagram.UpdateFileNames();
		val.End();
		ULS.SendTraceTag(4285461u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "[Telemetry] Loading file complete: {0} Available Memory: {1} and FileSize: {2} MBytes", ((BaseRequestContract)request).FileUri.AbsoluteUri, PerfmonMemoryCounter.AvailableMemoryInMB().ToString(), diagramSize);
		if (core.EnablePublishedFileCache)
		{
			PublishedFileCacheItem publishedFileCacheItem = new PublishedFileCacheItem();
			publishedFileCacheItem.PublishedFile = publishedDiagram;
			PublishedFileCacheManager.Add(request, publishedFileCacheItem);
		}
		return publishedDiagram;
	}

	internal static MemoryStream IStreamToStream(IStream stm)
	{
		stm.Stat(out var pstatstg, 1);
		MemoryStream memoryStream = new MemoryStream(checked((int)pstatstg.cbSize));
		try
		{
			byte[] array = new byte[4096];
			stm.Seek(0L, 0, IntPtr.Zero);
			IntPtr intPtr = Marshal.AllocHGlobal(4);
			try
			{
				int num = 0;
				do
				{
					stm.Read(array, 4096, intPtr);
					num = Marshal.ReadInt32(intPtr);
					if (num > 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				while (num > 0);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			MemoryStream result = memoryStream;
			memoryStream = null;
			return result;
		}
		finally
		{
			memoryStream?.Dispose();
		}
	}

	internal static void Write(Stream stream, IStorage storage, IStream stm)
	{
		IntPtr zero = IntPtr.Zero;
		stm.Stat(out var pstatstg, 1);
		stm.Seek(0L, 0, zero);
		if (pstatstg.cbSize != stream.Length)
		{
			stm.SetSize(stream.Length);
			stm.Commit(0);
			stm.Seek(0L, 0, zero);
		}
		byte[] array = new byte[4096];
		int num = 0;
		stream.Seek(0L, SeekOrigin.Begin);
		while ((num = stream.Read(array, 0, 4096)) > 0)
		{
			stm.Write(array, num, zero);
		}
		stm.Commit(0);
		storage.Commit(0u);
	}

	internal static void Close(IStorage storage, IStream stm)
	{
		Marshal.ReleaseComObject(storage);
		Marshal.ReleaseComObject(stm);
	}

	internal static IStream Open(IStorage storage, string streamName, bool readOnly)
	{
		ULS.SendTraceTag(1681160824u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.Open(IStorage, readOnly)");
		try
		{
			uint grfMode = ((!readOnly) ? 18u : 16u);
			return storage.OpenStream(streamName, IntPtr.Zero, grfMode, 0u);
		}
		catch (COMException ex)
		{
			ULS.SendTraceTag(1633973045u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "Failed to retrieve the Visio server stream {0} from the file. {1}", streamName, ex.Message);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)17));
		}
	}

	internal IStorage Open(bool readOnly)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		ULS.SendTraceTag(1681160823u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.Open");
		int num = 0;
		uint grfMode = ((!readOnly) ? 18u : 32u);
		IStorage stgOpen;
		if (diagramRequest.IsSharePointLocation)
		{
			PerfmonDuration val = new PerfmonDuration();
			val.Start(PCID.VsrvVGSFileRetrievalTime, PCID.VsrvVGSFileRetrievalTimeBase);
			byte[] fileContents = GetFileContents();
			val.End();
			int num2 = fileContents.Length;
			SQM.AddToAvgDp(SQMDP.DATAID_VISIOSERVER_VDWSIZE, checked((uint)num2));
			diagramSize = num2;
			ValidateDiagramSize();
			ILockBytes plkbyt = null;
			IntPtr intPtr = Marshal.AllocHGlobal(num2);
			Marshal.Copy(fileContents, 0, intPtr, num2);
			if ((num = VGSNativeMethods.CreateILockBytesOnHGlobal(intPtr, fDeleteOnRelease: true, out plkbyt)) != 0)
			{
				ULS.SendTraceTag(897087028u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "Failed on CreateILockBytes with error code {0}", num);
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)17));
			}
			if ((num = VGSNativeMethods.StgOpenStorageOnILockBytes(plkbyt, null, grfMode, IntPtr.Zero, 0u, out stgOpen)) != 0)
			{
				ULS.SendTraceTag(897087029u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "Failed on StgOpenStorageOnILockBytes with error code {0}", num);
				throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)17));
			}
		}
		else if ((num = VGSNativeMethods.StgOpenStorage(((BaseRequestContract)diagramRequest).FileUri.OriginalString, IntPtr.Zero, grfMode, IntPtr.Zero, 0u, out stgOpen)) != 0)
		{
			ULS.SendTraceTag(909208114u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "The file {0} failed on StgOpenStorage with error code {1}", ((BaseRequestContract)diagramRequest).FileUri.ToString(), num);
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)17));
		}
		return stgOpen;
	}

	internal void SaveFile(DiagramRequest request, string savePath, PublishedDiagram publishedDiagram)
	{
		ULS.SendTraceTag(1681160825u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.SaveFile");
		if (savePath != null && savePath.Length != 0 && !savePath.Equals(((BaseRequestContract)request).FileUri.OriginalString, StringComparison.OrdinalIgnoreCase))
		{
			File.Copy(((BaseRequestContract)request).FileUri.OriginalString, savePath);
			((BaseRequestContract)request).FileUri = new Uri(savePath);
		}
		IStorage storage = Open(readOnly: false);
		IStream stm = Open(storage, "VisioServerData", readOnly: false);
		try
		{
			MemoryStream stream = Read(stm);
			MetroHandler.Update(stream, publishedDiagram);
			Write(stream, storage, stm);
		}
		finally
		{
			Close(storage, stm);
		}
	}

	private static MemoryStream Read(IStream stm)
	{
		ULS.SendTraceTag(1647601775u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.Read");
		return IStreamToStream(stm);
	}

	private void ValidateDiagramSize()
	{
		ULS.SendTraceTag(1647601773u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.ValidateDiagramSize");
		if (diagramSize <= VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxDiagramSize)
		{
			return;
		}
		ULS.SendTraceTag(897087031u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Diagram size exceeds the maximum permitted");
		throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)20));
	}

	private byte[] GetFileContents()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Invalid comparison between Unknown and I8
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		ULS.SendTraceTag(1647601774u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Entering FileHandler.GetFileContents");
		bool catchAccessDeniedException = false;
		try
		{
			catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			SPSecurity.CatchAccessDeniedException = false;
			SPSite val = new SPSite(((BaseRequestContract)diagramRequest).FileUri.OriginalString, SecurityUtility.GetUserTokenFromClaimsIdentity(((BaseRequestContract)diagramRequest).FileUri));
			try
			{
				SPWeb val2 = val.OpenWeb();
				try
				{
					val2.BypassUseRemoteApis();
					SPFile file = val2.GetFile(((BaseRequestContract)diagramRequest).FileUri.OriginalString);
					try
					{
						return GetFileContents(file);
					}
					catch (UnauthorizedAccessException ex)
					{
						ULS.SendTraceTag(4015200u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "FileHandler.GetFileContents: Exception={0}", ex);
						SPBasePermissions effectiveRawPermissions = file.EffectiveRawPermissions;
						if ((long)(effectiveRawPermissions & 1) != 1)
						{
							ULS.SendTraceTag(1635280952u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "Access denied. A minimum of read permission to the file {0} is required to access it.", ((BaseRequestContract)diagramRequest).FileUri.ToString());
							throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)18));
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.SendTraceTag(1731295073u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Elevating privileges for retrieving the file properties and contents.");
			byte[] fileBytes = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Expected O, but got Unknown
				SPSite val3 = new SPSite(((BaseRequestContract)diagramRequest).FileUri.OriginalString);
				try
				{
					SPWeb val4 = val3.OpenWeb();
					try
					{
						val4.BypassUseRemoteApis();
						SPFile file2 = val4.GetFile(((BaseRequestContract)diagramRequest).FileUri.OriginalString);
						fileBytes = GetFileContents(file2);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			});
			return fileBytes;
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
	}

	private byte[] GetFileContents(SPFile file)
	{
		timeLastModified = file.TimeLastModified;
		fileUniqueID = file.UniqueId;
		return file.OpenBinary();
	}
}
