using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class CPVAreaEventReceiver : SPWebEventReceiver
{
	internal const string VariationWebDeleteVariationTopWeb = "VariationWebDeleteVariationTopWeb";

	public override void WebMoving(SPWebEventProperties eventProperties)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		CodeToRunElevated val = null;
		Guid siteID = ((SPEventPropertiesBase)eventProperties).SiteId;
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(eventProperties.Web.Site.ID, eventProperties.Web.Site.Zone);
		if (cachedVariationSettings.Labels.Count <= 0)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val2 = new SPSite(siteID);
				try
				{
					using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val2);
					VariationsPublishingOperationValidator variationsPublishingOperationValidator = new VariationsPublishingOperationValidator(variationSettings, eventProperties.FullUrl, Guid.Empty);
					variationsPublishingOperationValidator.Examine();
					if (variationsPublishingOperationValidator.IsOnVariationTopWeb)
					{
						((SPEventPropertiesBase)eventProperties).ErrorMessage = Resources.GetString("VariationWebMoveVariationTopWeb");
						((SPEventPropertiesBase)eventProperties).Status = (SPEventReceiverStatus)2;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	public override void WebMoved(SPWebEventProperties eventProperties)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		if (!PublishingWeb.IsPublishingWeb(eventProperties.Web))
		{
			return;
		}
		CachedVariationSettings cvs = CachedVariationSettings.CreateVariationSettings(eventProperties.Web.Site.ID, eventProperties.Web.Site.Zone);
		if (cvs.Labels.Count <= 0)
		{
			return;
		}
		Guid siteID = ((SPEventPropertiesBase)eventProperties).SiteId;
		Guid webId = eventProperties.WebId;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			SPSite val = new SPSite(siteID);
			try
			{
				SPWeb val2 = val.OpenWeb(webId);
				try
				{
					SPWeb parentWeb = val2.ParentWeb;
					try
					{
						using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val);
						VariationsPublishingOperationValidator variationsPublishingOperationValidator = new VariationsPublishingOperationValidator(variationSettings, eventProperties.FullUrl, parentWeb.ID);
						variationsPublishingOperationValidator.Examine();
						PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val2);
						if (variationsPublishingOperationValidator.IsOutOfSomeVariationHierarchy)
						{
							VariationsCleanup.HandleWebMovedOut(publishingWeb, variationSettings.GlobalRelationshipList, variationsPublishingOperationValidator.IsOutOfSourceHierarchy);
							eventProperties.InvalidateWeb();
						}
						if (variationsPublishingOperationValidator.IsIntoVariationSourcePublishingWeb)
						{
							VariationsCleanup.HandleWebMovedIntoSource(publishingWeb);
							eventProperties.InvalidateWeb();
							if (variationSettings.EnableAutoSpawn && PublishingWeb.IsPublishingWeb(parentWeb))
							{
								PublishingWeb publishingWeb2 = PublishingWeb.GetPublishingWeb(parentWeb);
								if (publishingWeb2.IsMarkedAsInVariationSourceHierarchy)
								{
									VariationWorkItemHelper.EnqueueCreateTargetWebWorkItem(val, val2, VariationJobType.CreateNewSite, string.Empty, isCreateHierarchies: false, null, cvs);
								}
							}
						}
					}
					finally
					{
						((IDisposable)parentWeb)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
	}

	public override void WebDeleting(SPWebEventProperties eventProperties)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!PublishingWeb.IsPublishingWeb(eventProperties.Web))
		{
			return;
		}
		WebNavigationSettings webNavigationSettings = new WebNavigationSettings(eventProperties.Web);
		if (!webNavigationSettings.GlobalNavigation.InheritPortalSettingsFromParent)
		{
			HashSet<Tuple<Guid, Guid>> termSetReferences = webNavigationSettings.GetTermSetReferences();
			if (termSetReferences.Count > 0)
			{
				TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(eventProperties.Web);
				Dictionary<Guid, TermStore> dictionary = new Dictionary<Guid, TermStore>();
				foreach (Tuple<Guid, Guid> item in termSetReferences)
				{
					TaxonomyNavigation.RemoveAttachedWeb(eventProperties.Web, item.Item1, item.Item2, taxonomySession, dictionary);
				}
				foreach (TermStore value in dictionary.Values)
				{
					try
					{
						value.CommitAll();
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(2212503u, ULSCat.msoulscat_CMS_ContentPropagation, ex, "Failed to detach termset from deleted web");
					}
				}
			}
		}
		if (SPImportContext.Current.IsRunning)
		{
			return;
		}
		Guid siteID = ((SPEventPropertiesBase)eventProperties).SiteId;
		Guid webID = eventProperties.WebId;
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(eventProperties.Web.Site.ID, eventProperties.Web.Site.Zone);
		if (cachedVariationSettings.Labels.Count <= 0)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val2 = new SPSite(siteID);
				try
				{
					SPWeb val3 = val2.OpenWeb(webID);
					try
					{
						using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val2);
						PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val3);
						if (variationSettings.RootPublishingWeb != null)
						{
							if (string.Compare(val3.ServerRelativeUrl, variationSettings.RootPublishingWeb.Web.ServerRelativeUrl, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
							{
								if (variationSettings.SpawnedLabels.Count > 0)
								{
									((SPEventPropertiesBase)eventProperties).ErrorMessage = Resources.GetString("VariationWebDeleteVariationRootWeb");
									((SPEventPropertiesBase)eventProperties).Status = (SPEventReceiverStatus)2;
								}
								else
								{
									SetVariationRootEntryBlank(variationSettings.GlobalRelationshipList);
								}
								return;
							}
							if (IsSomeVariationHierarchyTopArea(variationSettings, eventProperties.FullUrl))
							{
								((SPEventPropertiesBase)eventProperties).ErrorMessage = Resources.GetString("VariationWebDeleteVariationTopWeb");
								((SPEventPropertiesBase)eventProperties).Status = (SPEventReceiverStatus)2;
								return;
							}
						}
						VariationsCleanup.HandleWebDeleting(variationSettings.GlobalRelationshipList, publishingWeb);
						eventProperties.InvalidateWeb();
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	private static bool IsSomeVariationHierarchyTopArea(VariationSettings variationSettings, string fullUrl)
	{
		string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(fullUrl);
		siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
		foreach (VariationLabel spawnedLabel in variationSettings.SpawnedLabels)
		{
			string siteRelativeUrlFromFullUrl2 = CommonUtilities.GetSiteRelativeUrlFromFullUrl(spawnedLabel.TopWebUrl);
			siteRelativeUrlFromFullUrl2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl2);
			if (string.Compare(siteRelativeUrlFromFullUrl2, siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static void SetVariationRootEntryBlank(SPList relationshipList)
	{
		RelationshipListUtility.SetRelationshipListEntryOfVariationRootWeb(relationshipList, string.Empty);
	}
}
