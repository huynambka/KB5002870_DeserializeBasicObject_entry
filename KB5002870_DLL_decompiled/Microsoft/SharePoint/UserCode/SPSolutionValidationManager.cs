using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal class SPSolutionValidationManager
{
	internal static bool IsValidSolution(Guid siteCollectionId, SPUserCodeExecutionContext executionContext)
	{
		bool valid = false;
		string solutionValidatorsHash = SPUserCodeService.Local.SolutionValidatorsHash;
		string solutionValidatorsHash2 = executionContext.SolutionValidatorsHash;
		if (solutionValidatorsHash2 == solutionValidatorsHash)
		{
			valid = CheckLastValidationResult(executionContext);
		}
		else
		{
			SPUserCodeSolutionPackage solutionPackage = null;
			Guid solutionId = executionContext.SolutionId;
			string solutionHash = executionContext.SolutionHash;
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(siteCollectionId);
					solutionPackage = SPSolutionLanguagePack.CreateSolutionPackage(sPSite.Request, siteCollectionId, solutionId, solutionHash);
					SPWeb web = null;
					if (solutionPackage != null)
					{
						valid = IsValidSolution(sPSite, web, solutionPackage, validatingForRunningSolution: true);
					}
					else
					{
						valid = false;
					}
				});
			}
			finally
			{
				if (solutionPackage != null)
				{
					solutionPackage.CloseTempDirectory(delete: true);
				}
			}
		}
		return valid;
	}

	private static bool CheckLastValidationResult(SPUserCodeExecutionContext executionContext)
	{
		string solutionValidationErrorUrl = executionContext.SolutionValidationErrorUrl;
		string solutionValidationErrorMessage = executionContext.SolutionValidationErrorMessage;
		bool result;
		if (!string.IsNullOrEmpty(solutionValidationErrorUrl) || !string.IsNullOrEmpty(solutionValidationErrorMessage))
		{
			result = false;
			HandleValidationError(solutionValidationErrorUrl, solutionValidationErrorMessage);
		}
		else
		{
			result = true;
		}
		return result;
	}

	private static void HandleValidationError(string solutionValidationErrorUrl, string solutionValidationErrorMessage)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			if (!string.IsNullOrEmpty(solutionValidationErrorUrl))
			{
				SPUtility.Redirect(solutionValidationErrorUrl, SPRedirectFlags.Default, current);
			}
			else if (!string.IsNullOrEmpty(solutionValidationErrorMessage))
			{
				throw new SPException(solutionValidationErrorMessage);
			}
		}
		throw new SPUserCodeValidationFailedException(solutionValidationErrorMessage, solutionValidationErrorUrl);
	}

	internal static bool IsValidSolution(SPSite site, SPWeb web, SPUserCodeSolutionPackage solutionPackage, bool validatingForRunningSolution)
	{
		bool result = true;
		SPSolutionValidationProperties sPSolutionValidationProperties = new SPSolutionValidationProperties(site, solutionPackage);
		RunSolutionValidators(solutionPackage, sPSolutionValidationProperties);
		if (validatingForRunningSolution && !site.ContentDatabase.CachedIsReadOnly)
		{
			result = UpdateSolutionValidationResult(site, web, solutionPackage, sPSolutionValidationProperties);
		}
		if (!sPSolutionValidationProperties.Valid)
		{
			HandleValidationError(sPSolutionValidationProperties.ValidationErrorUrl, sPSolutionValidationProperties.ValidationErrorMessage);
		}
		if (sPSolutionValidationProperties.Valid)
		{
			return result;
		}
		return false;
	}

	private static bool UpdateSolutionValidationResult(SPSite site, SPWeb web, SPUserCodeSolutionPackage solutionPackage, SPSolutionValidationProperties solutionValidationProperties)
	{
		string solutionValidationErrorUrl = (solutionValidationProperties.Valid ? null : solutionValidationProperties.ValidationErrorUrl);
		string solutionValidationErrorMessage = (solutionValidationProperties.Valid ? null : solutionValidationProperties.ValidationErrorMessage);
		return solutionPackage.UpdateSolutionValidationInfo(site, web, SPUserCodeService.Local.SolutionValidatorsHash, solutionValidationErrorUrl, solutionValidationErrorMessage);
	}

	private static void RunSolutionValidators(SPUserCodeSolutionPackage solutionPackage, SPSolutionValidationProperties solutionValidationProperties)
	{
		solutionValidationProperties.Valid = true;
		foreach (SPSolutionValidator solutionValidator in SPUserCodeService.Local.SolutionValidators)
		{
			solutionValidationProperties.Valid = false;
			RunSolutionValidator(solutionPackage, solutionValidator, solutionValidationProperties);
			if (!solutionValidationProperties.Valid)
			{
				if (string.IsNullOrEmpty(solutionValidationProperties.ValidationErrorMessage) && string.IsNullOrEmpty(solutionValidationProperties.ValidationErrorUrl))
				{
					solutionValidationProperties.ValidationErrorMessage = SPResource.GetString("SolutionValidatorFailure");
				}
				break;
			}
		}
	}

	private static void RunSolutionValidator(SPUserCodeSolutionPackage solutionPackage, SPSolutionValidator solutionValidator, SPSolutionValidationProperties solutionValidationProperties)
	{
		try
		{
			RunSolutionValidatorHelper(solutionPackage, solutionValidator, solutionValidationProperties);
		}
		catch (Exception innerEx)
		{
			throw new SPException(SPResource.GetString("SolutionValidatorFailure"), innerEx);
		}
	}

	private static void RunSolutionValidatorHelper(SPUserCodeSolutionPackage solutionPackage, SPSolutionValidator solutionValidator, SPSolutionValidationProperties solutionValidationProperties)
	{
		solutionValidationProperties.Valid = false;
		solutionValidationProperties.ValidationErrorUrl = null;
		solutionValidationProperties.ValidationErrorMessage = null;
		solutionValidator.ValidateSolution(solutionValidationProperties);
		foreach (SPSolutionPackage.SolutionFile solutionPackageFile in solutionPackage.SolutionPackageFiles)
		{
			if (solutionValidationProperties.Valid)
			{
				switch (solutionPackageFile.FileType)
				{
				case SPSolutionPackage.SolutionFileType.GlobalAssembly:
				case SPSolutionPackage.SolutionFileType.ApplicationAssembly:
				{
					SPSolutionFile assembly = new SPSolutionFile(solutionPackage.CabExtractDirectory, solutionPackageFile.FileDir, solutionPackageFile.FileName);
					solutionValidator.ValidateAssembly(solutionValidationProperties, assembly);
					break;
				}
				}
				continue;
			}
			break;
		}
	}
}
