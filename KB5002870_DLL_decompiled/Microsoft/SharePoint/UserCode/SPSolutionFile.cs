using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionFile
{
	private string solutionLocation;

	private string solutionFilePath;

	private ReadOnlyCollection<byte> binary;

	public string Location => solutionFilePath;

	internal SPSolutionFile(string solutionLocation, string solutionFileDir, string solutionFileName)
	{
		if (solutionLocation == null || solutionFileName == null)
		{
			throw new ArgumentNullException();
		}
		this.solutionLocation = solutionLocation;
		solutionFilePath = (string.IsNullOrEmpty(solutionFileDir) ? solutionFileName : Path.Combine(solutionFileDir, solutionFileName));
	}

	public ReadOnlyCollection<byte> OpenBinary()
	{
		if (binary == null)
		{
			string path = Path.Combine(solutionLocation, solutionFilePath);
			byte[] array;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				array = new byte[fileStream.Length];
				fileStream.Read(array, 0, array.Length);
			}
			binary = new ReadOnlyCollection<byte>(array);
		}
		return binary;
	}
}
