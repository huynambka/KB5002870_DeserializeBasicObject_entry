using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeAssemblyFileDefinition
{
	private string fileName;

	private byte[] fileContents;

	private Stream fileStream;

	public string FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
		}
	}

	public byte[] FileContents
	{
		get
		{
			return fileContents;
		}
		set
		{
			fileContents = value;
		}
	}

	public Stream FileStream
	{
		get
		{
			return fileStream;
		}
		set
		{
			fileStream = value;
		}
	}
}
