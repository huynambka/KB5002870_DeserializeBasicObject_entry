using System;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class SiteAction : SPAction
{
	protected SPSite Site
	{
		get
		{
			object upgradableObject = ((SPAction)this).UpgradableObject;
			return (SPSite)((upgradableObject is SPSite) ? upgradableObject : null);
		}
	}

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}

	protected virtual bool ShouldUpgrade()
	{
		return true;
	}

	protected virtual bool ShouldUpgradeWebs()
	{
		return false;
	}

	protected virtual bool ShouldUpgradeWeb(SPWeb web)
	{
		return false;
	}

	protected virtual bool ShouldUpgradeCentralAdmin()
	{
		return false;
	}

	protected void UninstallFeatures(Guid[] featureGuids)
	{
		SPFarm local = SPFarm.Local;
		foreach (Guid guid in featureGuids)
		{
			((SPAction)this).Log.InfoTag(2467604u, string.Format(CultureInfo.InvariantCulture, "Uninstalling Feature Definition {0}", new object[1] { guid }));
			SPFeatureDefinition val = local.FeatureDefinitions[guid];
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				local.FeatureDefinitions.Remove(guid, true);
				((SPAction)this).Log.InfoTag(2467605u, string.Format(CultureInfo.InvariantCulture, "Uninstalled Feature Definition {0}", new object[1] { guid }));
			}
			else
			{
				((SPAction)this).Log.InfoTag(2467606u, string.Format(CultureInfo.InvariantCulture, "Uninstall not needed for Feature Definition {0} (since it is not installed)", new object[1] { guid }));
			}
		}
	}

	protected void InstallFeatures(Guid[] featureGuids, string[] featurePaths)
	{
		SPFarm local = SPFarm.Local;
		for (int i = 0; i < featureGuids.Length; i = checked(i + 1))
		{
			Guid guid = featureGuids[i];
			string text = featurePaths[i];
			((SPAction)this).Log.InfoTag(2467607u, string.Format(CultureInfo.InvariantCulture, "Installing Feature Definition {0} from {1}", new object[2] { guid, text }));
			SPFeatureDefinition val = local.FeatureDefinitions[guid];
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				local.FeatureDefinitions.Add(text, guid);
				((SPAction)this).Log.InfoTag(2467608u, string.Format(CultureInfo.InvariantCulture, "Installed Feature Definition {0}", new object[1] { guid }));
			}
			else
			{
				((SPAction)this).Log.InfoTag(2467609u, string.Format(CultureInfo.InvariantCulture, "Install not needed for Feature Definition {0} (since it is already installed from {1})", new object[2] { guid, val.RootDirectory }));
			}
		}
	}

	protected void DeactivateFeatures(SPFeatureCollection features, Guid[] featureGuids)
	{
		foreach (Guid featureGuid in featureGuids)
		{
			DeactivateFeature(features, featureGuid, force: false);
		}
	}

	protected void DeactivateFeature(SPFeatureCollection features, Guid featureGuid, bool force)
	{
		SPFeature val = features[featureGuid];
		if (val != null && !force)
		{
			((SPAction)this).Log.InfoTag(2467610u, string.Format(CultureInfo.InvariantCulture, "Deactivate feature {0} on global portal {1}", new object[2] { featureGuid, Site.ServerRelativeUrl }));
			features.Remove(featureGuid, true);
			return;
		}
		if (force)
		{
			((SPAction)this).Log.InfoTag(2467611u, string.Format(CultureInfo.InvariantCulture, "Force deactivate feature {0} on global portal {1}", new object[2] { featureGuid, Site.ServerRelativeUrl }));
			try
			{
				features.Remove(featureGuid, true);
				return;
			}
			catch (InvalidOperationException)
			{
				return;
			}
		}
		((SPAction)this).Log.InfoTag(2467612u, string.Format(CultureInfo.InvariantCulture, "Skipping Deactive web-feature {0} on global portal {1} since it isn't active", new object[2] { featureGuid, Site.ServerRelativeUrl }));
	}

	protected void ActivateFeatures(SPFeatureCollection features, Guid[] featureGuids)
	{
		ActivateFeatures(features, featureGuids, Site.Url);
	}

	protected void ActivateFeatures(SPFeatureCollection features, Guid[] featureGuids, string featureScope)
	{
		foreach (Guid featureGuid in featureGuids)
		{
			ActivateFeature(features, featureGuid, featureScope, force: false);
		}
	}

	protected void ActivateFeature(SPFeatureCollection features, Guid featureGuid, bool force)
	{
		ActivateFeature(features, featureGuid, Site.Url, force);
	}

	protected void ActivateFeature(SPFeatureCollection features, Guid featureGuid, string featureScope, bool force)
	{
		SPFeature val = features[featureGuid];
		if (val == null && !force)
		{
			((SPAction)this).Log.InfoTag(2467613u, string.Format(CultureInfo.InvariantCulture, "Activate feature {0} on {1}", new object[2] { featureGuid, featureScope }));
			val = features.Add(featureGuid);
			if (val == null)
			{
				((SPAction)this).Log.ErrorTag(2467614u, string.Format(CultureInfo.InvariantCulture, "Feature activation failed for {0}.  Null was returned.", new object[1] { featureGuid }));
			}
		}
		else if (force)
		{
			((SPAction)this).Log.InfoTag(2467615u, string.Format(CultureInfo.InvariantCulture, "Force activate feature {0} on {1}", new object[2] { featureGuid, featureScope }));
			val = features.Add(featureGuid, force);
			if (val == null)
			{
				((SPAction)this).Log.ErrorTag(2467616u, string.Format(CultureInfo.InvariantCulture, "Force feature activation failed for {0}.  Null was returned.", new object[1] { featureGuid }));
			}
		}
		else
		{
			((SPAction)this).Log.InfoTag(2467617u, string.Format(CultureInfo.InvariantCulture, "Skipping activate of feature {0} on {1} since it is already active", new object[2] { featureGuid, featureScope }));
		}
	}

	protected void IndexWebFields(SPWeb web, Guid[] fieldIds)
	{
		((SPAction)this).Log.InfoTag(2467618u, "Indexing web fields on web: " + web.Url);
		for (int i = 0; i < fieldIds.Length; i = checked(i + 1))
		{
			SPField val = web.Fields[fieldIds[i]];
			((SPAction)this).Log.InfoTag(2467619u, "Adding index to web.Fields[\"{0}\"], title: '{1}'", new object[2]
			{
				fieldIds[i],
				val.Title
			});
			AddNVPIndexForField(val, pushChangesToLists: true);
		}
		((SPAction)this).Log.InfoTag(2467648u, "Finished indexing web fields on web: " + web.Url);
	}

	protected void AddNVPIndexesForListFields(SPWeb web, string[] listUrls, string[] fieldNames)
	{
		((SPAction)this).Log.InfoTag(2467649u, "Adding NVP indexes for fields on lists in web: {0}", new object[1] { web.Url });
		for (int i = 0; i < listUrls.Length; i = checked(i + 1))
		{
			((SPAction)this).Log.InfoTag(2467650u, "Adding index to field: '{0}' for list: '{1}'", new object[2]
			{
				fieldNames[i],
				listUrls[i]
			});
			SPList list = null;
			if (TryGetListByUrl(web, listUrls[i], out list))
			{
				AddNVPIndexForField(list, fieldNames[i]);
				continue;
			}
			((SPAction)this).Log.WarningTag(2467651u, "List '{0}' not found on web '{1}'", new object[2]
			{
				listUrls[i],
				web.ServerRelativeUrl
			});
		}
		((SPAction)this).Log.InfoTag(2467652u, "Finished adding NVP indexes for fields on lists in web: {0}", new object[1] { web.Url });
	}

	private void AddNVPIndexForField(SPList list, string fieldName)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (string.IsNullOrEmpty(fieldName))
		{
			throw new ArgumentNullException("fieldName");
		}
		try
		{
			SPField field = list.Fields.GetField(fieldName);
			AddNVPIndexForField(field);
		}
		catch (ArgumentException)
		{
			((SPAction)this).Log.WarningTag(2467653u, "Could not find field '{0}' on 1ist '{1}' not found on web '{2}'", new object[3]
			{
				fieldName,
				list.Title,
				list.ParentWeb.ServerRelativeUrl
			});
		}
	}

	private void AddNVPIndexForField(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		AddNVPIndexForField(field, pushChangesToLists: false);
	}

	private void AddNVPIndexForField(SPField field, bool pushChangesToLists)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		((SPAction)this).Log.InfoTag(2467654u, string.Format(CultureInfo.InvariantCulture, "Setting field '{0}' to be indexed{1}", new object[2]
		{
			field.Title,
			pushChangesToLists ? " and pushing changes down to lists." : ""
		}));
		field.Indexed = true;
		field.Update(pushChangesToLists);
	}

	public override void Upgrade()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		((SPAction)this).Log.InfoTag(2467655u, string.Format(CultureInfo.InvariantCulture, "ENTER --  " + ((object)this).GetType().Name + "::Upgrade, site = {0}", new object[1] { Site.Url }));
		if (ShouldUpgrade())
		{
			((SPAction)this).Log.InfoTag(2467656u, "SiteAction: ShouldUpgrade() returned true, upgrade will be performed.");
			Upgrade(Site);
			if (ShouldUpgradeWebs())
			{
				((SPAction)this).Log.InfoTag(2467657u, "SiteAction: ShouldUpgradeWebs() returned true, iterating over the webs.");
				foreach (SPWeb item in (SPBaseCollection)Site.AllWebs)
				{
					SPWeb val = item;
					try
					{
						if (ShouldUpgradeWeb(val))
						{
							((SPAction)this).Log.InfoTag(2467658u, string.Format(CultureInfo.InvariantCulture, "SiteAction: Upgrading web: {0}", new object[1] { val.Url }));
							SPSite val2 = new SPSite(Site.ID);
							try
							{
								SPWeb val3 = val2.OpenWeb(val.ID);
								try
								{
									UpgradeWeb(val3);
								}
								catch (Exception ex)
								{
									((SPAction)this).Log.ErrorTag(2467659u, string.Format(CultureInfo.InvariantCulture, "SiteAction: UpgradeWeb failed for web: '{0}'", new object[1] { val3.Url }), ex);
									throw;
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
						}
						else
						{
							((SPAction)this).Log.InfoTag(2467660u, string.Format(CultureInfo.InvariantCulture, "SiteAction: Skipping upgrade of web: {0}", new object[1] { val.Url }));
						}
					}
					finally
					{
						val.Close();
					}
				}
			}
		}
		else
		{
			((SPAction)this).Log.InfoTag(2467661u, "SiteAction: ShouldUpgrade() returned false, skip upgrade.");
		}
		if (Site.WebApplication is SPAdministrationWebApplication)
		{
			((SPAction)this).Log.InfoTag(2467662u, "SiteAction: This site is a Central Admin site, checking if upgrade needs to be done.");
			if (ShouldUpgradeCentralAdmin())
			{
				((SPAction)this).Log.InfoTag(2467663u, "SiteAction: ShouldUpgradeCentralAdmin() returned true, upgrade will be performed.");
				UpgradeCentralAdminSite(Site);
			}
		}
		((SPAction)this).Log.InfoTag(2467664u, string.Format(CultureInfo.InvariantCulture, "LEAVE --  " + ((object)this).GetType().Name + "::Upgrade, site = {0}", new object[1] { Site.Url }));
	}

	protected virtual void Upgrade(SPSite site)
	{
	}

	protected virtual void UpgradeWeb(SPWeb web)
	{
	}

	protected virtual void UpgradeCentralAdminSite(SPSite site)
	{
	}

	private bool TryGetListByUrl(SPWeb web, string listUrlName, out SPList list)
	{
		//IL_0075: Expected O, but got Unknown
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(listUrlName))
		{
			throw new ArgumentNullException("listUrlName");
		}
		bool result = false;
		try
		{
			string text = SearchFeaturesUtility.ConcatUrls(web.Url, listUrlName);
			list = web.GetList(text);
			result = true;
		}
		catch (ArgumentException ex)
		{
			((SPAction)this).Log.InfoTag(2467665u, "TryGetListByUrl: ArgumentException when attempting get list from Url {0} {1}", new object[2] { listUrlName, ex.Message });
			list = null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			((SPAction)this).Log.InfoTag(2467666u, "TryGetListByUrl: SPException when attempting get list from Url {0} {1}", new object[2]
			{
				listUrlName,
				((Exception)(object)ex3).Message
			});
			list = null;
		}
		catch (FileNotFoundException ex4)
		{
			((SPAction)this).Log.InfoTag(2467667u, "TryGetListByUrl: FileNotFoundException when attempting get list from Url {0} {1}", new object[2] { listUrlName, ex4.Message });
			list = null;
		}
		return result;
	}
}
