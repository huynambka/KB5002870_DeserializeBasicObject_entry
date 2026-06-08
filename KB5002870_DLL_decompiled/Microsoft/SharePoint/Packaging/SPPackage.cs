using System;
using System.IO.Packaging;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPPackage : IDisposable
{
	private bool hasBeenDisposed;

	protected TemporaryDirectory tempDir;

	private Package opcPackage;

	internal string TempDirPath => tempDir.FullPath;

	internal string PackageFileName { get; set; }

	internal SPPackage(Package opcPackage, TemporaryDirectory tempDir)
	{
		if (opcPackage == null)
		{
			throw new ArgumentNullException("opcPackage");
		}
		if (tempDir == null)
		{
			throw new ArgumentNullException("tempDir");
		}
		this.tempDir = tempDir;
		this.opcPackage = opcPackage;
	}

	~SPPackage()
	{
		Dispose(isDisposing: false);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool isDisposing)
	{
		if (!hasBeenDisposed)
		{
			if (!isDisposing)
			{
				ULS.SendTraceTag(1439708u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Monitorable, "IDisposable.Dispose not called or Dispose failed on SPPackage.");
			}
			if (opcPackage != null)
			{
				opcPackage.Close();
			}
			if (tempDir != null)
			{
				SPAppFileSystemUtility.ElevateToDisposeTempDir(tempDir);
			}
		}
		hasBeenDisposed = true;
	}
}
