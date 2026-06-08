using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

internal class SeoFeatureHandler : SPFeatureReceiver
{
	private const string AssociateSeoColumnsUpgradeAction = "AssociateSeoColumns";

	private static Guid[] seoFieldIds = new Guid[4]
	{
		FieldId.BrowserTitle,
		FieldId.MetaDescription,
		FieldId.SeoKeywords,
		FieldId.RobotsNoIndex
	};

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "receiverProperties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "receiverProperties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "receiverProperties.Feature.Parent");
		((SPFeatureReceiver)this).FeatureActivated(properties);
		ULS.SendTraceTag(1594821u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SEO feature activating.");
		try
		{
			object parent = properties.Feature.Parent;
			SPSite val = (SPSite)((parent is SPSite) ? parent : null);
			if (val != null)
			{
				AddSeoColumns(val.RootWeb);
			}
			else
			{
				ULS.SendTraceTag(1594822u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SEO Feature activation failed. SPSite is null.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1594823u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SEO Feature activation failed. Exception: {0}.", ex.ToString());
			throw;
		}
		ULS.SendTraceTag(1594824u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SEO feature activation event handled successfully.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		ULS.SendTraceTag(1594826u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "SEO Feature deactivation event handled.");
	}

	private static void AddSeoColumns(SPWeb web)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		SPContentTypeCollection contentTypes = web.ContentTypes;
		SPFieldCollection fields = web.Fields;
		SPContentType val = contentTypes[ContentTypeId.Page];
		if (val == null)
		{
			ULS.SendTraceTag(1594827u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Failed activating SEO feature. Unable to find Page content type.");
			throw new SPException(Resources.GetString("SeoMissingPageContentTypeException"));
		}
		Guid[] array = seoFieldIds;
		for (int i = 0; i < array.Length; i++)
		{
			Guid guid = array[i];
			if (val.Fields.Contains(guid))
			{
				continue;
			}
			if (fields.Contains(guid))
			{
				ULS.SendTraceTag(1594828u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "SeoFeatureHandler.addSeoColumns(), Adding field: '{0}'.", guid.ToString());
				try
				{
					val.FieldLinks.Add(new SPFieldLink(fields[guid]));
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(1644384u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SeoFeatureHandler.addSeoColumns(), failed adding field: '{0}', {1}-{2}.", guid.ToString(), ((Exception)(object)ex2).GetType(), ((Exception)(object)ex2).StackTrace);
				}
			}
			else
			{
				ULS.SendTraceTag(1644385u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "SeoFeatureHandler.addSeoColumns(), Unable to find field: '{0}'.", guid.ToString());
			}
		}
		val.UpdateIncludingSealedAndReadOnly(true);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val != null)
		{
			ULS.SendTraceTag(2373572u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "SeoFeatureHandler.FeatureUpgrading(), Starting upgrading: '{0}'", upgradeActionName);
			string text;
			if ((text = upgradeActionName) != null && text == "AssociateSeoColumns")
			{
				AddSeoColumns(val.RootWeb);
			}
			ULS.SendTraceTag(2373573u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "SeoFeatureHandler.FeatureUpgrading(), Completed upgrading: '{0}'", upgradeActionName);
		}
	}

	public static string GetCrawledPropertyName(string propertyName)
	{
		return SeoSettings.CrawledPropertyPrefix + propertyName;
	}
}
