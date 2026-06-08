using System;
using System.Collections;
using System.IO;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Deployment;

internal class ImportDataFileManager : DataFileManager
{
	private Hashtable m_fileMap;

	public event EventHandler<SPDeploymentGetDataFileEventArgs> GetDataFile;

	public ImportDataFileManager(SPImportSettings settings)
		: base(settings)
	{
		m_fileMap = new Hashtable();
	}

	internal void OnGetDataFile(SPDeploymentGetDataFileEventArgs e)
	{
		if (this.GetDataFile != null)
		{
			this.GetDataFile(this, e);
		}
	}

	public override void Initialize()
	{
		VerifyDataFileLocation();
		if (base.DeploymentSettings.FileCompression)
		{
			CreateTempDirectory(allowCurrentUserWriteAccess: false);
		}
	}

	public override FileInfo GetNextManifestFile()
	{
		FileInfo result = null;
		if (base.NextManifestFileId < base.ManifestFiles.Count)
		{
			string path = base.ManifestFiles[base.NextManifestFileId];
			result = new FileInfo(Path.Combine(base.DataFilePath, path));
			base.NextManifestFileId++;
		}
		return result;
	}

	public override Stream GetNextManifestStream()
	{
		Stream result = null;
		if (base.NextManifestFileId < base.ManifestFiles.Count)
		{
			string text = base.ManifestFiles[base.NextManifestFileId];
			result = FileStreamFromDataFile(text, out var contentMD);
			base.NextManifestFileId++;
			if (this.GetDataFile != null)
			{
				OnGetDataFile(new SPDeploymentGetDataFileEventArgs(text, contentMD));
			}
		}
		return result;
	}

	public void Uncompress(SPRequest request)
	{
		if (!base.DeploymentSettings.FileCompression)
		{
			return;
		}
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				request.ExtractFilesFromCabinet(base.DataFilePath, base.CompressedFile);
			});
		}
		catch (SPException ex)
		{
			base.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Error, ex.Message);
			base.DeploymentSettings.Logger.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			string strMessage = SPResource.GetString("FailedToUncompressCab");
			SPException ex2 = new SPException(strMessage, ex);
			throw ex2;
		}
	}

	public bool FileExists(string filename)
	{
		return m_fileMap[filename] != null;
	}

	private void VerifyDataFileLocation()
	{
		if (base.DeploymentSettings.FileCompression)
		{
			VerifyFileLocation();
		}
		else
		{
			VerifyDirectoryLocation();
		}
	}

	private void VerifyFileLocation()
	{
		FileStream fileStream = null;
		FileInfo fileInfo = new FileInfo(base.CompressedFile);
		if (fileInfo.Exists)
		{
			fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read);
			fileStream.Close();
			return;
		}
		string message = SPResource.GetString("FileNotFoundExceptionMessage", base.CompressedFile);
		throw new FileNotFoundException(message);
	}

	private void VerifyDirectoryLocation()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(base.DataFilePath);
		if (!directoryInfo.Exists)
		{
			string message = SPResource.GetString("FileNotFoundExceptionMessage", base.DataFilePath);
			throw new FileNotFoundException(message);
		}
	}
}
