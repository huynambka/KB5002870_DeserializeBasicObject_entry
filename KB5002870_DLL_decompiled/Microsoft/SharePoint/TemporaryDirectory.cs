using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class TemporaryDirectory : IDisposable
{
	private bool directoryHasBeenCreated;

	private string prefix;

	private string basePath;

	private string fullPath;

	private bool hasBeenDisposed;

	public string Prefix => prefix;

	public string BasePath => basePath;

	public string FullPath
	{
		get
		{
			Verify.NotEmptyTag(1717909302u, ULSCat.msoulscat_WSS_General, BasePath, "The BasePath property cannot be null or empty when accessing the FullPath property.");
			if (string.IsNullOrEmpty(fullPath))
			{
				Verify.IsFalseTag(1717909303u, ULSCat.msoulscat_WSS_General, directoryHasBeenCreated, "this.fullPath should never be null or empty when this.directoryHasBeenCreated is true", null);
				string text = (string.IsNullOrEmpty(Prefix) ? "" : Prefix);
				string path = text + Guid.NewGuid().ToString();
				fullPath = SPSolutionExporter.PathCombine(BasePath, path);
			}
			Verify.NotEmptyTag(1717909304u, ULSCat.msoulscat_WSS_General, fullPath, "At this point, the full path string should not be empty.", null);
			return fullPath;
		}
	}

	public TemporaryDirectory()
	{
		ConstructorInitialization(null, null);
	}

	public TemporaryDirectory(string basePath)
	{
		Verify.IsTrueTag(1717909305u, ULSCat.msoulscat_WSS_General, basePath == null || basePath.Length > 0, "The basePath parameter must be either null or non-empty.");
		ConstructorInitialization(basePath, null);
	}

	~TemporaryDirectory()
	{
		Dispose(isDisposing: false);
	}

	public TemporaryDirectory(string basePath, string prefix)
	{
		Verify.IsTrueTag(1717909345u, ULSCat.msoulscat_WSS_General, basePath == null || basePath.Length > 0, "The basePath parameter must be either null or non-empty.");
		Verify.ArgumentNotEmptyTag(1717909346u, ULSCat.msoulscat_WSS_General, prefix, "prefix");
		ConstructorInitialization(basePath, prefix);
	}

	private void ConstructorInitialization(string basePathValue, string prefixValue)
	{
		Verify.IsTrueTag(1717909347u, ULSCat.msoulscat_WSS_General, basePath == null || basePath.Length > 0, "The basePath parameter must be either null or non-empty.");
		Verify.IsTrueTag(1717909348u, ULSCat.msoulscat_WSS_General, prefix == null || prefix.Length > 0, "The prefix parameter must either be null or a non-empty value.");
		prefix = prefixValue;
		if (basePath == null)
		{
			basePath = Path.GetTempPath();
		}
		else
		{
			basePath = basePathValue;
		}
	}

	public void EnsureDirectoryExists()
	{
		SecurityContext.RunAsProcess(delegate
		{
			if (!Directory.Exists(FullPath))
			{
				if (!Directory.Exists(BasePath))
				{
					string text = SPResource.GetString("SitePackaging_ErrorFailedToCreateTemporaryDirectoryBasePathNotFound");
					ULS.SendTraceTag(946354028u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text + " this.basePath = \"" + BasePath + "\"");
					throw new DirectoryNotFoundException(text);
				}
				try
				{
					Directory.CreateDirectory(FullPath);
				}
				catch (Exception innerException)
				{
					string text2 = SPResource.GetString("SitePackaging_ErrorFailedToCreateTemporaryDirectory");
					ULS.SendTraceTag(946365232u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text2 + " this.FullPath = \"" + FullPath + "\"");
					throw new InvalidOperationException(text2, innerException);
				}
				directoryHasBeenCreated = true;
			}
		});
	}

	public string CreateDirectory(string relativePath)
	{
		Verify.ArgumentNotEmptyTag(1717909349u, ULSCat.msoulscat_WSS_General, relativePath, "relativePath");
		string text = ConvertRelativePathToFullPath(relativePath);
		Directory.CreateDirectory(text);
		return text;
	}

	public string ConvertRelativePathToFullPath(string relativePath)
	{
		Verify.ArgumentNotEmptyTag(1717909350u, ULSCat.msoulscat_WSS_General, relativePath, "relativePath");
		return SPSolutionExporter.PathCombine(FullPath, relativePath);
	}

	public string ConvertRelativePathToFullPath(string relativePath, string fileName)
	{
		Verify.ArgumentNotEmptyTag(1717909351u, ULSCat.msoulscat_WSS_General, relativePath, "relativePath");
		Verify.ArgumentNotEmptyTag(1717909352u, ULSCat.msoulscat_WSS_General, fileName, "fileName");
		string path = SPSolutionExporter.PathCombine(FullPath, relativePath);
		return SPSolutionExporter.PathCombine(path, fileName);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (!hasBeenDisposed)
		{
			try
			{
				if (directoryHasBeenCreated && Directory.Exists(BasePath))
				{
					if (!isDisposing)
					{
						ULS.SendTraceTag(1439711u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "IDisposable:Dispose not called or Dispose failed for TemporaryDirectory {0}.", FullPath);
					}
					try
					{
						ULS.SendTraceTag(946365238u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Deleting temporary directory '{0}' and its contents during execution of the Dispose method.", FullPath);
						Directory.Delete(FullPath, recursive: true);
					}
					catch (IOException)
					{
						SecurityContext.RunAsProcess(delegate
						{
							Directory.Delete(FullPath, recursive: true);
						});
					}
					directoryHasBeenCreated = false;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946365281u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete temporary directory: {0}, {1}", FullPath, ex2);
				if (isDisposing)
				{
					throw;
				}
			}
		}
		hasBeenDisposed = true;
	}
}
