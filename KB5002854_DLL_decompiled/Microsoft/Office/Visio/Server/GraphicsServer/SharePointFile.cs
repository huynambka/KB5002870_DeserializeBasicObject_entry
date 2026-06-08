using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.ServiceModel;
using System.Threading;
using Cobalt;
using Cobalt.Base.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class SharePointFile : AbstractFile
{
	private readonly Uri fileUrl;

	private Guid uniqueID;

	private string fileETag;

	private bool requiresCheckout;

	private bool readOnly;

	private bool viewOnly;

	private bool spcatchAccessDenied;

	private SPSite spsite;

	private SPWeb spweb;

	private SPFile spfile;

	private MemoryStream memoryStream;

	public override Uri Url => fileUrl;

	public override Guid UniqueID => uniqueID;

	public override string ETag => fileETag;

	public override bool RequiresCheckout => requiresCheckout;

	public override bool ReadOnly => readOnly;

	public override bool ViewOnly => viewOnly;

	internal SharePointFile()
	{
	}

	private SharePointFile(Uri fileUrl, string fileETag)
	{
		this.fileUrl = fileUrl;
		SetETag(fileETag);
	}

	public override AbstractFile GetFile(Uri requestedFileUrl, object userToken, string fileGuid)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		ULS.SendTraceTag(811139u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.GetFile({0})", requestedFileUrl.OriginalString);
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPSecurity.CatchAccessDeniedException = false;
		SPSite val = null;
		SPWeb val2 = null;
		SharePointFile sharePointFile = null;
		SharePointFile sharePointFile2 = null;
		try
		{
			val = ((userToken != null) ? new SPSite(requestedFileUrl.AbsoluteUri, (SPUserToken)userToken) : new SPSite(requestedFileUrl.AbsoluteUri));
			val2 = val.OpenWeb();
			SPFile file;
			if (!string.IsNullOrEmpty(fileGuid))
			{
				if (Guid.TryParse(fileGuid, out var result))
				{
					file = val2.GetFile(result);
					ULS.SendTraceTag(22373909u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "File is opened through Guid");
				}
				else
				{
					file = val2.GetFile(requestedFileUrl.AbsoluteUri);
					ULS.SendTraceTag(22373910u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "File is opened through filename");
				}
			}
			else
			{
				file = val2.GetFile(requestedFileUrl.AbsoluteUri);
			}
			if (file.Exists)
			{
				sharePointFile = new SharePointFile(requestedFileUrl, file.ETag);
				sharePointFile.spcatchAccessDenied = catchAccessDeniedException;
				sharePointFile.spsite = val;
				val = null;
				sharePointFile.spweb = val2;
				val2 = null;
				sharePointFile.spfile = file;
				sharePointFile.uniqueID = file.UniqueId;
				sharePointFile.requiresCheckout = file.RequiresCheckout;
				SPSecurableObject val3 = (SPSecurableObject)((!file.InDocumentLibrary) ? ((object)sharePointFile.spweb) : ((object)file.Item));
				sharePointFile.readOnly = !val3.DoesUserHavePermissions((SPBasePermissions)4) && val3.DoesUserHavePermissions((SPBasePermissions)1);
				sharePointFile.viewOnly = !val3.DoesUserHavePermissions((SPBasePermissions)32) && val3.DoesUserHavePermissions((SPBasePermissions)1);
				sharePointFile2 = sharePointFile;
				sharePointFile = null;
			}
		}
		catch (Exception ex)
		{
			if (ex is SqlException)
			{
				ULSEvent.eventVsrvPermissionDenied.Send(requestedFileUrl.AbsoluteUri);
			}
			throw;
		}
		finally
		{
			try
			{
				((IDisposable)sharePointFile)?.Dispose();
				if (val2 != null)
				{
					val2.Dispose();
				}
				if (val != null)
				{
					val.Dispose();
				}
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}
		if (sharePointFile2 == null)
		{
			ULSEvent.eventVsrvFileNotFound.Send(requestedFileUrl.OriginalString, "Cannot retrieve the file");
			throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.WebPartConfigError));
		}
		ULS.SendTraceTag(811140u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.GetFile succeeded");
		return sharePointFile2;
	}

	private void ExecuteCobaltRequest(RequestBatch requestBatch)
	{
		object context;
		Atom bytes = requestBatch.SerializeInputToProtocol(ProtocolVersion.FssHttp, out context);
		using Stream stream = new StreamFromBytes(bytes);
		Stream stream2 = SPUtility.ExecuteCobaltRequest(stream, spfile, (QuotaLimits)null);
		requestBatch.DeserializeOutputFromProtocol(Atom.CreateFromStream(stream2), context);
	}

	public override void AcquireLock(string clientId, string lockId, TimeSpan timeout)
	{
		ULS.SendTraceTag(811141u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.AcquireLock");
		RequestBatch requestBatch = new RequestBatch();
		JoinCoauthoringRequest joinCoauthoringRequest = requestBatch.CreateRequest<JoinCoauthoringRequest>();
		joinCoauthoringRequest.Input = new JoinCoauthoringRequest.InputType
		{
			AllowFallbackToExclusive = true,
			ClientId = new Guid(clientId),
			ExclusiveLockId = new Guid(lockId),
			SchemaLockId = new Guid(lockId),
			Timeout = checked((uint)timeout.TotalSeconds)
		};
		try
		{
			ExecuteCobaltRequest(requestBatch);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1622880u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.AcquireLock failed: Exception={0}", ex);
			throw;
		}
		if (joinCoauthoringRequest.Error != null)
		{
			switch (joinCoauthoringRequest.Error.ErrorValue)
			{
			case ErrorValue.FileAlreadyCheckedOutOnServer:
				ULS.SendTraceTag(2158661u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "SharePointFile.AcquireLock failed: Trying to join coauthoring failed to acquire the schema lock");
				throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.FileAlreadyCheckedOutOnServer));
			case ErrorValue.DocumentCheckoutRequired:
				ULS.SendTraceTag(2158662u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "SharePointFile.AcquireLock failed: Trying to join coauthoring failed - Document must be checked out first");
				throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.DocumentCheckoutRequired));
			case ErrorValue.FileAlreadyLockedOnServer:
				ULS.SendTraceTag(2158663u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "SharePointFile.AcquireLock failed: Trying to join coauthoring failed - Document is already locked");
				throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.FileAlreadyLockedOnServer));
			default:
				ULS.SendTraceTag(2158664u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "SharePointFile.AcquireLock failed: Trying to join coauthoring failed to acquire the schema lock");
				throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.FileNotLockedOnServer));
			}
		}
	}

	public override void ReleaseLock(string clientId, string lockId)
	{
		ULS.SendTraceTag(811143u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.ReleaseLock");
		RequestBatch requestBatch = new RequestBatch();
		ExitCoauthoringRequest exitCoauthoringRequest = requestBatch.CreateRequest<ExitCoauthoringRequest>();
		exitCoauthoringRequest.Input = new ExitCoauthoringRequest.InputType
		{
			ClientId = new Guid(clientId),
			SchemaLockId = new Guid(lockId)
		};
		try
		{
			ExecuteCobaltRequest(requestBatch);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2158665u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.ReleaseLock failed: Exception={0}", ex);
			throw;
		}
		if (exitCoauthoringRequest.Error == null)
		{
			ULS.SendTraceTag(1669262u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.ReleaseLock succeeded");
		}
		else
		{
			ULS.SendTraceTag(1669263u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.ReleaseLock failed");
		}
	}

	public override Stream OpenStream()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I8
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(811145u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.OpenStream");
		if (memoryStream != null)
		{
			return memoryStream;
		}
		PerfmonDuration perfmonDuration = new PerfmonDuration();
		perfmonDuration.Start(PCID.VsrvVGSFileRetrievalTime, PCID.VsrvVGSFileRetrievalTimeBase);
		bool flag = false;
		try
		{
			InternalOpenStream(spfile);
		}
		catch (UnauthorizedAccessException)
		{
			SPBasePermissions effectiveRawPermissions = spfile.EffectiveRawPermissions;
			if ((long)(effectiveRawPermissions & 1) != 1)
			{
				ULS.SendTraceTag(930000u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.High, "Access denied. A minimum of read permission to the file {0} is required to access it.", spfile.Url);
				throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.VSDXFileLoadPermissionError));
			}
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(930001u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Elevating privileges for retrieving the file properties and contents.");
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Expected O, but got Unknown
					SPSite val2 = new SPSite(fileUrl.AbsoluteUri);
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							val3.BypassUseRemoteApis();
							SPFile file = val3.GetFile(fileUrl.AbsoluteUri);
							InternalOpenStream(file);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		perfmonDuration.End();
		ULS.SendTraceTag(811146u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.OpenStream succeeded");
		return memoryStream;
	}

	public override void SaveStream()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ULS.SendTraceTag(811147u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.SaveStream");
		if (memoryStream == null)
		{
			throw new InvalidOperationException();
		}
		SPFileSaveBinaryParameters val = new SPFileSaveBinaryParameters();
		val.CheckRequiredFields = false;
		val.CreateVersion = false;
		val.LockIdMatch = "29358ec1-e813-4793-8e70-ed0344e7b73c";
		val.FileFormatMetaInfo = null;
		val.ETagMatch = ETagHelper.AddQuotes(fileETag);
		val.RequireWebFilePermissions = true;
		val.CellStoragePartitionsToDelete = new List<string>();
		val.PartitionsToDelete = new HashSet<string>();
		spfile.SaveBinary((Stream)memoryStream, val);
		SetETag(val.OutETagNew);
		ULS.SendTraceTag(811148u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.SaveStream succeeded");
	}

	public override void Close()
	{
		try
		{
			spfile = null;
			if (spweb != null)
			{
				spweb.Dispose();
				spweb = null;
			}
			if (spsite != null)
			{
				spsite.Dispose();
				spsite = null;
			}
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = spcatchAccessDenied;
		}
		if (memoryStream != null)
		{
			memoryStream.Dispose();
			memoryStream = null;
		}
	}

	public override string[] CreateBreadcrumbsInfo()
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return null;
		}
		SPFolder parentFolder = spfile.ParentFolder;
		if (parentFolder == null)
		{
			return null;
		}
		return new string[4]
		{
			parentFolder.Name,
			current.Site.MakeFullUrl(parentFolder.ServerRelativeUrl),
			spfile.Name,
			current.Site.MakeFullUrl(spfile.ServerRelativeUrl)
		};
	}

	private void InternalOpenStream(SPFile file)
	{
		//IL_00ae: Expected O, but got Unknown
		int num = 0;
		checked
		{
			string eTag = default(string);
			while (num < 3)
			{
				ULS.SendTraceTag(2416908u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.InternalOpenStream: AttemptCount={0}", num);
				if (num != 0)
				{
					Thread.Sleep(200);
				}
				try
				{
					using Stream stream = file.OpenBinaryStream((SPOpenBinaryOptions)0, (string)null, ref eTag);
					ValidateDiagramSize(stream.Length);
					SetETag(eTag);
					memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
					break;
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(2416909u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.InternalOpenStream: Exception={0}", ex);
					num++;
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ULS.SendTraceTag(2416910u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Medium, "SharePointFile.InternalOpenStream: Exception={0}", ex3);
					num++;
				}
			}
		}
	}

	private static void ValidateDiagramSize(long size)
	{
		ULS.SendTraceTag(930002u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "SharePointFile.ValidateDiagramSize");
		if (size > VisioServerContext.Default.ConfigurationManager.ServiceSettings.MaxDiagramSize)
		{
			ULS.SendTraceTag(930003u, ULSCat.msoulscat_VSRV_FileHandler, ULSTraceLevel.Verbose, "Diagram size exceeds the maximum permitted");
			throw new FaultException<VisioGraphicsServiceFault>(ExceptionHelper.GenerateException(FaultCode.VSDXFileSizeError));
		}
	}

	private void SetETag(string value)
	{
		fileETag = ETagHelper.RemoveQuotes(value);
	}
}
