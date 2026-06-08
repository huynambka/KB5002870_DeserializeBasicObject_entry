using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F8E RID: 8078
	internal class SPSolutionValidationManager
	{
		// Token: 0x06013EC7 RID: 81607 RVA: 0x007B5D3C File Offset: 0x007B3F3C
		internal static bool IsValidSolution(Guid siteCollectionId, SPUserCodeExecutionContext executionContext)
		{
			bool valid = false;
			string solutionValidatorsHash = SPUserCodeService.Local.SolutionValidatorsHash;
			string solutionValidatorsHash2 = executionContext.SolutionValidatorsHash;
			if (solutionValidatorsHash2 == solutionValidatorsHash)
			{
				valid = SPSolutionValidationManager.CheckLastValidationResult(executionContext);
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
						using (SPSite spsite = new SPSite(siteCollectionId))
						{
							solutionPackage = SPSolutionLanguagePack.CreateSolutionPackage(spsite.Request, siteCollectionId, solutionId, solutionHash);
							SPWeb spweb = null;
							if (solutionPackage != null)
							{
								valid = SPSolutionValidationManager.IsValidSolution(spsite, spweb, solutionPackage, true);
							}
							else
							{
								valid = false;
							}
						}
					});
				}
				finally
				{
					if (solutionPackage != null)
					{
						solutionPackage.CloseTempDirectory(true);
					}
				}
			}
			return valid;
		}

		// Token: 0x06013EC8 RID: 81608 RVA: 0x007B5E00 File Offset: 0x007B4000
		private static bool CheckLastValidationResult(SPUserCodeExecutionContext executionContext)
		{
			string solutionValidationErrorUrl = executionContext.SolutionValidationErrorUrl;
			string solutionValidationErrorMessage = executionContext.SolutionValidationErrorMessage;
			bool flag;
			if (!string.IsNullOrEmpty(solutionValidationErrorUrl) || !string.IsNullOrEmpty(solutionValidationErrorMessage))
			{
				flag = false;
				SPSolutionValidationManager.HandleValidationError(solutionValidationErrorUrl, solutionValidationErrorMessage);
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06013EC9 RID: 81609 RVA: 0x007B5E3C File Offset: 0x007B403C
		private static void HandleValidationError(string solutionValidationErrorUrl, string solutionValidationErrorMessage)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				if (!string.IsNullOrEmpty(solutionValidationErrorUrl))
				{
					SPUtility.Redirect(solutionValidationErrorUrl, SPRedirectFlags.Default, httpContext);
				}
				else if (!string.IsNullOrEmpty(solutionValidationErrorMessage))
				{
					throw new SPException(solutionValidationErrorMessage);
				}
			}
			throw new SPUserCodeValidationFailedException(solutionValidationErrorMessage, solutionValidationErrorUrl);
		}

		// Token: 0x06013ECA RID: 81610 RVA: 0x007B5E7C File Offset: 0x007B407C
		internal static bool IsValidSolution(SPSite site, SPWeb web, SPUserCodeSolutionPackage solutionPackage, bool validatingForRunningSolution)
		{
			bool flag = true;
			SPSolutionValidationProperties spsolutionValidationProperties = new SPSolutionValidationProperties(site, solutionPackage);
			SPSolutionValidationManager.RunSolutionValidators(solutionPackage, spsolutionValidationProperties);
			if (validatingForRunningSolution && !site.ContentDatabase.CachedIsReadOnly)
			{
				flag = SPSolutionValidationManager.UpdateSolutionValidationResult(site, web, solutionPackage, spsolutionValidationProperties);
			}
			if (!spsolutionValidationProperties.Valid)
			{
				SPSolutionValidationManager.HandleValidationError(spsolutionValidationProperties.ValidationErrorUrl, spsolutionValidationProperties.ValidationErrorMessage);
			}
			return spsolutionValidationProperties.Valid && flag;
		}

		// Token: 0x06013ECB RID: 81611 RVA: 0x007B5ED8 File Offset: 0x007B40D8
		private static bool UpdateSolutionValidationResult(SPSite site, SPWeb web, SPUserCodeSolutionPackage solutionPackage, SPSolutionValidationProperties solutionValidationProperties)
		{
			string text = (solutionValidationProperties.Valid ? null : solutionValidationProperties.ValidationErrorUrl);
			string text2 = (solutionValidationProperties.Valid ? null : solutionValidationProperties.ValidationErrorMessage);
			return solutionPackage.UpdateSolutionValidationInfo(site, web, SPUserCodeService.Local.SolutionValidatorsHash, text, text2);
		}

		// Token: 0x06013ECC RID: 81612 RVA: 0x007B5F20 File Offset: 0x007B4120
		private static void RunSolutionValidators(SPUserCodeSolutionPackage solutionPackage, SPSolutionValidationProperties solutionValidationProperties)
		{
			solutionValidationProperties.Valid = true;
			foreach (SPSolutionValidator spsolutionValidator in SPUserCodeService.Local.SolutionValidators)
			{
				solutionValidationProperties.Valid = false;
				SPSolutionValidationManager.RunSolutionValidator(solutionPackage, spsolutionValidator, solutionValidationProperties);
				if (!solutionValidationProperties.Valid)
				{
					if (string.IsNullOrEmpty(solutionValidationProperties.ValidationErrorMessage) && string.IsNullOrEmpty(solutionValidationProperties.ValidationErrorUrl))
					{
						solutionValidationProperties.ValidationErrorMessage = SPResource.GetString("SolutionValidatorFailure", new object[0]);
						break;
					}
					break;
				}
			}
		}

		// Token: 0x06013ECD RID: 81613 RVA: 0x007B5FBC File Offset: 0x007B41BC
		private static void RunSolutionValidator(SPUserCodeSolutionPackage solutionPackage, SPSolutionValidator solutionValidator, SPSolutionValidationProperties solutionValidationProperties)
		{
			try
			{
				SPSolutionValidationManager.RunSolutionValidatorHelper(solutionPackage, solutionValidator, solutionValidationProperties);
			}
			catch (Exception ex)
			{
				throw new SPException(SPResource.GetString("SolutionValidatorFailure", new object[0]), ex);
			}
		}

		// Token: 0x06013ECE RID: 81614 RVA: 0x007B5FFC File Offset: 0x007B41FC
		private static void RunSolutionValidatorHelper(SPUserCodeSolutionPackage solutionPackage, SPSolutionValidator solutionValidator, SPSolutionValidationProperties solutionValidationProperties)
		{
			solutionValidationProperties.Valid = false;
			solutionValidationProperties.ValidationErrorUrl = null;
			solutionValidationProperties.ValidationErrorMessage = null;
			solutionValidator.ValidateSolution(solutionValidationProperties);
			foreach (SPSolutionPackage.SolutionFile solutionFile in solutionPackage.SolutionPackageFiles)
			{
				if (!solutionValidationProperties.Valid)
				{
					break;
				}
				switch (solutionFile.FileType)
				{
				case SPSolutionPackage.SolutionFileType.GlobalAssembly:
				case SPSolutionPackage.SolutionFileType.ApplicationAssembly:
				{
					SPSolutionFile spsolutionFile = new SPSolutionFile(solutionPackage.CabExtractDirectory, solutionFile.FileDir, solutionFile.FileName);
					solutionValidator.ValidateAssembly(solutionValidationProperties, spsolutionFile);
					break;
				}
				}
			}
		}
	}
}
