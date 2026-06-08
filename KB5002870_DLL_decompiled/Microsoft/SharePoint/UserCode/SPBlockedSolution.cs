using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBlockedSolution : SPAutoSerializingObject
{
	[Persisted]
	private string fileName;

	[Persisted]
	private string signature;

	[Persisted]
	private string message;

	public string FileName => fileName;

	public string Signature => signature;

	public string Message => message;

	public SPBlockedSolution()
	{
	}

	public SPBlockedSolution(string fileName, string signature, string message)
	{
		fileName = Path.GetFileName(fileName);
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentNullException("fileName");
		}
		string extension = Path.GetExtension(fileName);
		if (!SPUtility.StsCompareStrings(extension, ".wsp"))
		{
			throw new ArgumentException(SPResource.GetString("UserSolutionsFileExtension", fileName));
		}
		if (string.IsNullOrEmpty(signature))
		{
			throw new ArgumentNullException("signature");
		}
		this.fileName = fileName;
		this.signature = signature;
		this.message = message;
	}
}
