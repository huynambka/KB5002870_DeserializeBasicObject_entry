using System;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal;

internal sealed class UpgradeUtility
{
	private UpgradeUtility()
	{
	}

	internal static void ReactivateFeature(SPLog log, SPFeatureCollection features, Guid featureId, bool addIfMissing)
	{
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		if (features == null)
		{
			throw new ArgumentNullException("features");
		}
		if (features[featureId] != null)
		{
			log.Info("Reactivating feature " + featureId.ToString());
			try
			{
				features.Remove(featureId, true);
				features.Add(featureId, true);
				return;
			}
			catch (Exception ex)
			{
				log.Info("Unable to activate feature (" + featureId.ToString() + "):" + ex.ToString());
				throw;
			}
		}
		if (addIfMissing)
		{
			log.Info("Activating feature " + featureId.ToString());
			try
			{
				features.Add(featureId, true);
			}
			catch (Exception ex2)
			{
				log.Info("Unable to activate feature (" + featureId.ToString() + "):" + ex2.ToString());
				throw;
			}
		}
	}

	internal static void DeactivateFeature(SPLog log, SPFeatureCollection features, Guid featureId)
	{
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		if (features == null)
		{
			throw new ArgumentNullException("features");
		}
		if (features[featureId] != null)
		{
			log.Info("Deactivating feature " + featureId.ToString());
			try
			{
				features.Remove(featureId, true);
			}
			catch (Exception ex)
			{
				log.Info("Unable to deactivate feature (" + featureId.ToString() + "):" + ex.ToString());
				throw;
			}
		}
	}

	internal static void PropagateContentTypeUpdates(SPLog log, SPContentType siteContentType, SPList list, params Guid[] fieldIds)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		SPContentType val = list.ContentTypes[siteContentType.Name];
		foreach (Guid guid in fieldIds)
		{
			SPField val2;
			try
			{
				val2 = siteContentType.Fields[guid];
			}
			catch (Exception ex)
			{
				log.Info(string.Concat("Unable to upgrade content type (", val.Name.ToString(), "). The field ", guid, " does not exist in the source content type: ", ex.ToString()));
				throw;
			}
			if (val.FieldLinks[guid] != null)
			{
				val.FieldLinks.Delete(guid);
				val.Update(false);
			}
			val.FieldLinks.Add(new SPFieldLink(val2));
			val.Update(false);
		}
	}
}
