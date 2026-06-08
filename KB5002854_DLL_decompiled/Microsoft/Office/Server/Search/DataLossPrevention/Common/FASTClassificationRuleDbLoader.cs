using System;
using System.Globalization;
using System.IO;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.CompliancePolicy;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class FASTClassificationRuleDbLoader : IClassificationRuleLoader
{
	public ClassificationRuleLoaderResult GetAllSensitiveTypesDefinition(Guid ruleSetId, IClassificationRuleLoaderIdentifier identifier)
	{
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		if (ruleSetId == ClassificationConstants.OobPackageId)
		{
			throw new ClassificationRuleStorePermanentException("FASTClassificationRuleDbLoader cannot load OOB sensitive types.");
		}
		try
		{
			FASTClassificationRuleDbLoaderIdentifier fASTClassificationRuleDbLoaderIdentifier = null;
			if (identifier != null && !identifier.UseResourceLoader)
			{
				fASTClassificationRuleDbLoaderIdentifier = identifier as FASTClassificationRuleDbLoaderIdentifier;
				if (fASTClassificationRuleDbLoaderIdentifier == null)
				{
					ULS.SendTraceTag(18491154u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "The identifier has unknown type '{0}'", new object[1] { ((object)identifier).GetType().FullName });
				}
			}
			bool flag = false;
			string definitionContent = null;
			string text = null;
			bool flag2 = !CustomClassificationUtils.IsUnifiedCustomClassificationEnabledForTenant(ruleSetId);
			if (flag2)
			{
				flag = fASTClassificationRuleDbLoaderIdentifier?.Disabled ?? false;
			}
			else if (fASTClassificationRuleDbLoaderIdentifier == null || fASTClassificationRuleDbLoaderIdentifier.FileId == null)
			{
				definitionContent = CustomClassificationDbAccess.Singleton.GetCustomSensitiveTypeDefinition(ruleSetId);
				flag = definitionContent == null && fASTClassificationRuleDbLoaderIdentifier != null && fASTClassificationRuleDbLoaderIdentifier.FileId == null;
			}
			else
			{
				flag = !CustomClassificationDbAccess.Singleton.GetChangedCustomSensitiveTypeDefinition(ruleSetId, fASTClassificationRuleDbLoaderIdentifier.FileId, out definitionContent);
				if (flag && definitionContent != null)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "SensitiveType should return null when there has no change. RuleSetId: {0}, SensitiveType Length:{1}", new object[2] { ruleSetId, definitionContent.Length });
					ULS.SendTraceTag(19223774u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)20, text2);
					throw new ClassificationRuleStorePermanentException(text2);
				}
			}
			if (fASTClassificationRuleDbLoaderIdentifier == null && flag)
			{
				ULS.SendTraceTag(19206338u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)15, "When the old identifier is null, hasNoChange should never be true. RuleSetId: {0}", new object[1] { ruleSetId });
				flag = false;
			}
			DateTime dateTime;
			if (flag)
			{
				dateTime = fASTClassificationRuleDbLoaderIdentifier.UpdateTimeUtc;
				text = fASTClassificationRuleDbLoaderIdentifier.FileId;
			}
			else if (definitionContent == null)
			{
				dateTime = DateTime.UtcNow;
			}
			else
			{
				ClassificationSyncFileMetaData classificationSyncFileMetaData = ClassificationSyncFileMetaData.CreateFromDefinitionString(definitionContent);
				if (classificationSyncFileMetaData.TenantId != ruleSetId)
				{
					throw new ClassificationRuleStorePermanentException(string.Format(CultureInfo.InvariantCulture, "Retrieved sensitive types belong to wrong tenant. Expect:{0}, Actual:{1}", new object[2] { ruleSetId, classificationSyncFileMetaData.TenantId }));
				}
				dateTime = classificationSyncFileMetaData.Timestamp;
				text = classificationSyncFileMetaData.FileId;
			}
			ULS.SendTraceTag(19206339u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)(flag ? 100 : 50), "GetAllSensitiveTypesDefinition result: RuleSet:{0}, TenantDisabled:{1}, HasNoChange:{2}, UpdateTimeUtc:{3}, FileId:{4}", new object[5] { ruleSetId, flag2, flag, dateTime, text });
			FASTClassificationRuleDbLoaderIdentifier fASTClassificationRuleDbLoaderIdentifier2 = new FASTClassificationRuleDbLoaderIdentifier();
			fASTClassificationRuleDbLoaderIdentifier2.RuleSetId = ruleSetId;
			fASTClassificationRuleDbLoaderIdentifier2.Disabled = flag2;
			fASTClassificationRuleDbLoaderIdentifier2.UpdateTimeUtc = dateTime;
			fASTClassificationRuleDbLoaderIdentifier2.FileId = text;
			FASTClassificationRuleDbLoaderIdentifier identifier2 = fASTClassificationRuleDbLoaderIdentifier2;
			ClassificationRuleLoaderResult val = new ClassificationRuleLoaderResult();
			val.RuleSetId = ruleSetId;
			val.Identifier = (IClassificationRuleLoaderIdentifier)(object)identifier2;
			val.NoChange = flag;
			val.SensitiveTypesDefinition = definitionContent;
			return val;
		}
		catch (InvalidDataException ex)
		{
			ULS.SendTraceTag(18491155u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "Exception: {0}", new object[1] { ex });
			throw new ClassificationRuleStoreExceptionBase("Sensitive types definition has invalid data.", ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(18491156u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "Exception:{0}", new object[1] { ex2 });
			throw new ClassificationRuleStoreExceptionBase("Unknown exception was thrown.", ex2);
		}
	}
}
