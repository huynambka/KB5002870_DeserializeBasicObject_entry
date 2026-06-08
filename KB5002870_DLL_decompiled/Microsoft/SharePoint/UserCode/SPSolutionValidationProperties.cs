using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionValidationProperties
{
	private SPSite site;

	private SPUserCodeSolutionPackage solutionPackage;

	private bool valid;

	private string validationErrorMessage;

	private string validationErrorUrl;

	private SPSolutionFile packageFile;

	private ReadOnlyCollection<SPSolutionFile> files;

	private static int maxValidationErrorMessageLength = 4000;

	private static int maxValidationErrorUrlLength = 4000;

	public SPSite Site => site;

	public bool Valid
	{
		get
		{
			return valid;
		}
		set
		{
			valid = value;
		}
	}

	public string ValidationErrorMessage
	{
		get
		{
			return (validationErrorMessage == null) ? SPResource.GetString("SolutionValidatorFailure") : validationErrorMessage;
		}
		set
		{
			if (value != null && value.Length > maxValidationErrorMessageLength)
			{
				string message = SPResource.GetString("SolutionValidationErrorMessageTooLong", maxValidationErrorMessageLength);
				throw new ArgumentException(message);
			}
			validationErrorMessage = value;
		}
	}

	public string ValidationErrorUrl
	{
		get
		{
			return validationErrorUrl;
		}
		set
		{
			if (value != null && value.Length > maxValidationErrorUrlLength)
			{
				string message = SPResource.GetString("SolutionValidationErrorUrlTooLong", maxValidationErrorUrlLength);
				throw new ArgumentException(message);
			}
			validationErrorUrl = value;
		}
	}

	public string Name
	{
		get
		{
			string result = null;
			if (solutionPackage != null)
			{
				result = solutionPackage.Name;
			}
			return result;
		}
	}

	public Guid SolutionId
	{
		get
		{
			Guid result = Guid.Empty;
			if (solutionPackage != null)
			{
				result = solutionPackage.SolutionId;
			}
			return result;
		}
	}

	public string Id
	{
		get
		{
			string result = string.Empty;
			if (solutionPackage != null)
			{
				result = solutionPackage.SolutionHash;
			}
			return result;
		}
	}

	public SPSolutionFile PackageFile
	{
		get
		{
			if (packageFile == null)
			{
				packageFile = new SPSolutionFile(solutionPackage.TempDirectory, null, solutionPackage.Name);
			}
			return packageFile;
		}
	}

	public ReadOnlyCollection<SPSolutionFile> Files
	{
		get
		{
			if (files == null)
			{
				List<SPSolutionPackage.SolutionFile> solutionPackageFiles = solutionPackage.SolutionPackageFiles;
				int count = solutionPackageFiles.Count;
				if (count > 0)
				{
					SPSolutionFile[] array = new SPSolutionFile[count];
					for (int i = 0; i < count; i++)
					{
						array[i] = new SPSolutionFile(solutionPackage.CabExtractDirectory, solutionPackageFiles[i].FileDir, solutionPackageFiles[i].FileName);
					}
					files = new ReadOnlyCollection<SPSolutionFile>(array);
				}
			}
			return files;
		}
	}

	internal SPSolutionValidationProperties(SPSite site, SPUserCodeSolutionPackage solutionPackage)
	{
		this.site = site;
		this.solutionPackage = solutionPackage;
	}
}
