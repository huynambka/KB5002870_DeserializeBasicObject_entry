using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;

namespace Microsoft.SharePoint.Publishing.Administration;

internal static class ContentDeploymentSourceStatus
{
	internal static ContentDeploymentSourceError[] CheckSourceStatus(SPSite site, int maxErrors)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		List<ContentDeploymentSourceError> list = new List<ContentDeploymentSourceError>();
		if (maxErrors == 0)
		{
			return null;
		}
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (site.CompatibilityLevel < 15)
		{
			return null;
		}
		try
		{
			FeatureManifest instance = FeatureManifest.GetInstance();
			bool flag = false;
			foreach (SPFeature item in (IEnumerable<SPFeature>)site.Features)
			{
				if (item.DefinitionId == FeatureIds.ContentDeploymentSource)
				{
					flag = true;
				}
				if (instance.ContainsFeature(item.DefinitionId, webScope: false))
				{
					list.Add(new ContentDeploymentSourceError(site, null, ContentDeploymentSourceErrorType.Feature, item.DefinitionId, ((SPPersistedObject)item.Definition).DisplayName, item.Definition.Hidden));
					if (list.Count >= maxErrors)
					{
						return list.ToArray();
					}
				}
			}
			if (!flag)
			{
				return new ContentDeploymentSourceError[1]
				{
					new ContentDeploymentSourceError(site, null, ContentDeploymentSourceErrorType.NoContentDeploymentSource)
				};
			}
			foreach (SPWeb item2 in (SPBaseCollection)site.AllWebs)
			{
				SPWeb val = item2;
				try
				{
					foreach (SPFeature item3 in (IEnumerable<SPFeature>)val.Features)
					{
						if (instance.ContainsFeature(item3.DefinitionId, webScope: true))
						{
							list.Add(new ContentDeploymentSourceError(site, val, ContentDeploymentSourceErrorType.Feature, item3.DefinitionId, ((SPPersistedObject)item3.Definition).DisplayName, item3.Definition.Hidden));
							if (list.Count >= maxErrors)
							{
								return list.ToArray();
							}
						}
					}
					if (TaxonomyNavigation.AreFriendlyUrlsEnabledForWeb(val))
					{
						list.Add(new ContentDeploymentSourceError(site, val, ContentDeploymentSourceErrorType.MetadataNavigation));
						if (list.Count >= maxErrors)
						{
							return list.ToArray();
						}
					}
					IEnumerable<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(val);
					foreach (SPAppInstance item4 in appInstances)
					{
						list.Add(new ContentDeploymentSourceError(site, val, ContentDeploymentSourceErrorType.App, item4.Id, item4.Title, isFeatureHidden: false));
						if (list.Count >= maxErrors)
						{
							return list.ToArray();
						}
					}
				}
				finally
				{
					val.Dispose();
				}
			}
			return list.ToArray();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1900895u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentSourceStatus.CheckSourceStatus failed with exception {0}", ex.ToString());
			return new ContentDeploymentSourceError[1]
			{
				new ContentDeploymentSourceError(site, null, ContentDeploymentSourceErrorType.UnknownError)
			};
		}
	}
}
