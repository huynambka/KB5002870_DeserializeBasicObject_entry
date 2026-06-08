using System;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class TemporaryFolder : IDisposable
{
	private string _path;

	private bool _useProcessAccount;

	public string Location => _path;

	public static TemporaryFolder Create(string name)
	{
		return new TemporaryFolder(name);
	}

	public static TemporaryFolder Create()
	{
		return new TemporaryFolder(string.Empty);
	}

	public static TemporaryFolder CreateUnderProcessAccount()
	{
		TemporaryFolder folder = null;
		SecurityContext.RunAsProcess(delegate
		{
			folder = Create();
			folder._useProcessAccount = true;
		});
		return folder;
	}

	private TemporaryFolder(string name)
	{
		string tempFileName = Path.GetTempFileName();
		string path = Path.Combine(tempFileName, name);
		File.Delete(tempFileName);
		Directory.CreateDirectory(path);
		_path = path;
	}

	void IDisposable.Dispose()
	{
		if (_path != null)
		{
			ULS.SendWatsonOnExceptionTag(1831958378u, ULSCat.msoulscat_formservices_runtime, "Temporary folder can't be removed", fRethrowException: true, delegate
			{
				try
				{
					if (_useProcessAccount)
					{
						SecurityContext.RunAsProcess(delegate
						{
							Directory.Delete(_path, recursive: true);
						});
					}
					else
					{
						Directory.Delete(_path, recursive: true);
					}
				}
				catch (IOException)
				{
					ULS.ShipAssertTag(1831958379u, ULSCat.msoulscat_formservices_deployment, false, "Temporary folder {0} cant be removed", _path);
				}
				catch (UnauthorizedAccessException)
				{
					ULS.ShipAssertTag(1831958380u, ULSCat.msoulscat_formservices_deployment, false, "Temporary folder {0} cant be removed", _path);
				}
			}, null, null);
			_path = null;
		}
		GC.SuppressFinalize(this);
	}
}
