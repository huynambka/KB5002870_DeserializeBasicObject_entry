using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class RatingsFeatureReceiver : SPFeatureReceiver
{
	private const string RatingsScalePropertyName = "Ratings_Scale";

	private const string RatingsFilledIconUrlPropertyName = "Ratings_FilledIconUrl";

	private const string RatingsHalfIconUrlPropertyName = "Ratings_HalfIconUrl";

	private SPLog m_log;

	private SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(((object)this).GetType());
			}
			return m_log;
		}
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSite val = (SPSite)properties.Feature.Parent;
		if (val.CompatibilityLevel < 15)
		{
			SPWeb rootWeb = val.RootWeb;
			bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
			try
			{
				rootWeb.AllowUnsafeUpdates = true;
				((StringDictionary)(object)rootWeb.Properties)["Ratings_ImageStripUrl"] = "/_layouts/Images/Ratings.png";
				((StringDictionary)(object)rootWeb.Properties)["Ratings_ImageStripRtlUrl"] = "/_layouts/Images/Ratingsrtl.png";
				((StringDictionary)(object)rootWeb.Properties)["Ratings_EmptyIconUrl"] = "/_layouts/Images/RatingsEmpty.png";
				((StringDictionary)(object)rootWeb.Properties)["Ratings_NewRatingIconUrl"] = "/_layouts/Images/RatingsNew.png";
				((StringDictionary)(object)rootWeb.Properties)["Ratings_FeatureActivated"] = "true";
				rootWeb.Properties.Update();
			}
			finally
			{
				rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSite val = (SPSite)properties.Feature.Parent;
		if (val.CompatibilityLevel < 15)
		{
			SPWeb rootWeb = val.RootWeb;
			bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
			try
			{
				rootWeb.AllowUnsafeUpdates = true;
				((StringDictionary)(object)rootWeb.Properties)["Ratings_FeatureActivated"] = "false";
				rootWeb.Properties.Update();
			}
			finally
			{
				rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPSite val = (SPSite)((parent is SPSite) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString("FeatureIsNotSiteScope", new object[0]));
		}
		if (string.Equals(upgradeActionName, "V14ToV15Upgrade", StringComparison.Ordinal))
		{
			Log.InfoTag(2469900u, "Begin DoV14ToV15Upgrade() [SPSite Url=" + val.RootWeb.Url + "]");
			DoV14ToV15Upgrade(val);
			Log.InfoTag(2469901u, "End DoV14ToV15Upgrade() [SPSite Url=" + val.RootWeb.Url + "]");
		}
		if (string.Equals(upgradeActionName, "SetPushChangesToLists", StringComparison.Ordinal))
		{
			Log.InfoTag(2469902u, "Begin SetPushChangesToLists() [SPSite Url=" + val.RootWeb.Url + "]");
			SetPushChangesToLists(val);
			Log.InfoTag(2469903u, "End SetPushChangesToLists() [SPSite Url=" + val.RootWeb.Url + "]");
		}
	}

	private void DoV14ToV15Upgrade(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (!((StringDictionary)(object)rootWeb.Properties).ContainsKey("Ratings_FeatureActivated") || !(((StringDictionary)(object)rootWeb.Properties)["Ratings_FeatureActivated"] == "true"))
		{
			return;
		}
		bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
		try
		{
			rootWeb.AllowUnsafeUpdates = true;
			((StringDictionary)(object)rootWeb.Properties).Remove("Ratings_ImageStripUrl");
			((StringDictionary)(object)rootWeb.Properties).Remove("Ratings_ImageStripRtlUrl");
			((StringDictionary)(object)rootWeb.Properties).Remove("Ratings_EmptyIconUrl");
			((StringDictionary)(object)rootWeb.Properties).Remove("Ratings_NewRatingIconUrl");
			((StringDictionary)(object)rootWeb.Properties).Remove("Ratings_FeatureActivated");
			rootWeb.Properties.Update();
			UpgradeFields(rootWeb.Fields);
		}
		finally
		{
			rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		checked
		{
			for (int i = 0; i < ((SPBaseCollection)site.AllWebs).Count; i++)
			{
				SPWeb val = site.AllWebs[i];
				if (val == null)
				{
					continue;
				}
				Log.InfoTag(2469904u, "Begin Upgrade Web [SPWeb Url=" + val.Url + "]");
				bool allowUnsafeUpdates2 = val.AllowUnsafeUpdates;
				try
				{
					val.AllowUnsafeUpdates = true;
					for (int j = 0; j < ((SPBaseCollection)val.Lists).Count; j++)
					{
						try
						{
							SPList val2 = val.Lists[j];
							Log.InfoTag(2469905u, string.Concat("Begin DoV14ToV15Upgrade_UpgradeList() [SPList Title=", val2.Title, " ID=", val2.ID, "]"));
							DoV14ToV15Upgrade_UpgradeList(val2, Log);
							Log.InfoTag(2469906u, string.Concat("End DoV14ToV15Upgrade_UpgradeList() [SPList Title=", val2.Title, " ID=", val2.ID, "]"));
						}
						catch (Exception ex)
						{
							Log.WarningTag(3686728u, "Exception encountered while upgrading list.  If you encounter issues with ratings on this list, please disable and re-enable Ratings.  Exception: " + ex.ToString());
						}
					}
				}
				catch (Exception ex2)
				{
					Log.WarningTag(3686729u, "Exception encountered while upgrading web.  If you encounter issues with ratings on any List in this Web, please disable and re-enable Ratings on that list.  Exception: " + ex2.ToString());
				}
				finally
				{
					val.AllowUnsafeUpdates = allowUnsafeUpdates2;
					val.Dispose();
				}
				Log.InfoTag(2469907u, "End Upgrade Web [SPWeb Url=" + val.Url + "]");
			}
		}
	}

	private static void DoV14ToV15Upgrade_UpgradeList(SPList list, SPLog log)
	{
		if (list.HasExternalDataSource)
		{
			return;
		}
		try
		{
			log.Info("Cheking existence of AverageRating in list fields");
			bool flag = list.Fields.Contains(RatingsFeatureConstants.RatingsFieldGuid_AverageRating);
			log.Info("AverageRating exists: " + flag);
			string experience = ReputationHelper.GetExperience(list, addProperty: false);
			if (flag && string.IsNullOrEmpty(experience))
			{
				log.Info("Begin: Enabling O15 Ratings");
				ReputationHelper.EnableReputation(list, "Ratings", upgrade: true);
				log.Info("End: Enabling O15 Ratings");
			}
		}
		catch (Exception ex)
		{
			log.Info("Exception during Ratings list upgrade: " + ex.ToString());
		}
	}

	private static void UpgradeFields(SPFieldCollection fields)
	{
		string text = "$Resources:spscore,Ratings_FieldsGroup_15";
		bool flag = false;
		SPField val = FunctionalityEnablers.TryGetField(fields, RatingsFeatureConstants.RatingsFieldGuid_AverageRating);
		if (val != null)
		{
			if (val.ShowInEditForm == true)
			{
				val.ShowInEditForm = false;
				flag = true;
			}
			if (val.ShowInDisplayForm == true)
			{
				val.ShowInDisplayForm = false;
				flag = true;
			}
			if (string.Compare(val.Group, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				val.Group = text;
				flag = true;
			}
			if (flag)
			{
				val.Update();
				flag = false;
			}
		}
		SPField val2 = FunctionalityEnablers.TryGetField(fields, RatingsFeatureConstants.RatingsFieldGuid_RatingCount);
		if (val2 != null)
		{
			if (val2.ShowInDisplayForm == true)
			{
				val2.ShowInDisplayForm = false;
				flag = true;
			}
			if (string.Compare(val2.Group, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				val2.Group = text;
				flag = true;
			}
			if (flag)
			{
				val2.Update();
				flag = false;
			}
		}
		SPField val3 = FunctionalityEnablers.TryGetField(fields, CommunitiesConstants.ContentReputation_DescendantRatingsCount_FieldId);
		if (val3 != null)
		{
			string title = "$Resources:spscore,ContentReputation_DescendantRatingsCountFieldName";
			val3.Title = title;
			val3.Update();
		}
		SPField val4 = FunctionalityEnablers.TryGetField(fields, CommunitiesConstants.ContentReputation_LikesCount_FieldId);
		if (val4 != null)
		{
			if (string.Compare(val4.Group, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				val4.Group = text;
				flag = true;
			}
			if (val4.ReadOnlyField)
			{
				val4.ReadOnlyField = false;
				flag = true;
			}
			if (val4.Hidden)
			{
				val4.Hidden = false;
				flag = true;
			}
			if (val4.ShowInEditForm == true)
			{
				val4.ShowInEditForm = false;
				flag = true;
			}
			if (val4.ShowInDisplayForm == true)
			{
				val4.ShowInDisplayForm = false;
				flag = true;
			}
			if (val4.ShowInNewForm == true)
			{
				val4.ShowInNewForm = false;
				flag = true;
			}
			if (flag)
			{
				val4.Update();
				flag = false;
			}
		}
	}

	private void SetPushChangesToLists(SPSite site)
	{
		//IL_0046: Expected O, but got Unknown
		try
		{
			SPField val = FunctionalityEnablers.TryGetField(site.RootWeb.Fields, RatingsFeatureConstants.RatingsFieldGuid_AverageRating);
			if (val != null && !val.PushChangesToLists)
			{
				Log.InfoTag(2469908u, "Set PushChangesToLists for averageRatingField");
				val.PushChangesToLists = true;
				val.Update();
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			Log.WarningTag(2742031u, "RatingsFeatureReceiver.SetPushChangesToLists(): Some lists might not have been upgraded to the new Ratings experience because of exception: {0}", (Exception)(object)ex2);
		}
	}
}
