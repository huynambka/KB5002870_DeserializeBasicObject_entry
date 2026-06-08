using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSubscriptionFeaturePack : SPSiteSubscriptionSettingsObject
{
	private const string SpoFeaturePackXmlPath = "\\resources\\onboarding\\featurepacks.xml";

	private static Guid SpoFeaturePackId = new Guid("a8ed4037-dedf-4cc7-a14d-2d3d69c3fd50");

	private static SPSiteSubscriptionFeaturePack spoFeaturePack = null;

	private List<Guid> m_featureDefinitionIds;

	private bool m_wasInitialized;

	private bool m_UseTenantStoreForFeaturePacks;

	private bool m_IsReadOnlyModeDueToFallBack;

	private bool m_IsFundamentalSiteMissing;

	private static string propertySetKey = "FeatureIds";

	private static char Delimiter = ';';

	public IEnumerable<SPFeatureDefinition> FeatureDefinitions
	{
		get
		{
			Initialize();
			SPFarm farmToUse;
			if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				ULS.SendTraceTag(36501155u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: FeatureDefinitions: using SPFarm.Local since ShouldSkipProxy is ON.");
				farmToUse = SPFarm.Local;
			}
			else
			{
				farmToUse = base.ApplicationProxy.Farm;
			}
			foreach (Guid definitionId in m_featureDefinitionIds)
			{
				for (int compatLevel = 15; compatLevel >= 14; compatLevel--)
				{
					SPFeatureDefinition featureDef = farmToUse.FeatureDefinitions[definitionId, compatLevel];
					if (null != featureDef)
					{
						yield return featureDef;
					}
				}
			}
		}
	}

	internal static SPSiteSubscriptionFeaturePack CreateNew(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
	{
		return new SPSiteSubscriptionFeaturePack(applicationProxy);
	}

	internal static SPSiteSubscriptionFeaturePack CreateExisting(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid id, long version, string xml)
	{
		SPSiteSubscriptionFeaturePack sPSiteSubscriptionFeaturePack = new SPSiteSubscriptionFeaturePack(applicationProxy, id, version);
		sPSiteSubscriptionFeaturePack.Deserialize(xml);
		return sPSiteSubscriptionFeaturePack;
	}

	internal static SPSiteSubscriptionFeaturePack CreateExistingWithSiteSubscription(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentNullException("siteSubscriptionId");
		}
		return new SPSiteSubscriptionFeaturePack(applicationProxy, siteSubscriptionId);
	}

	internal static SPSiteSubscriptionFeaturePack GetSpoFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
	{
		if (spoFeaturePack == null)
		{
			spoFeaturePack = new SPSiteSubscriptionFeaturePack(applicationProxy, SpoFeaturePackId, SPTenantStore.DefaultVersion, GetSpoFeatureIds());
			ULS.SendTraceTag(6870482u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Initialized SPO FeaturePack successfully.");
		}
		return spoFeaturePack;
	}

	private static List<Guid> GetSpoFeatureIds()
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		string genericSetupPathWithFallback = SPUtility.GetGenericSetupPathWithFallback("\\resources\\onboarding\\featurepacks.xml");
		using (FileStream stream = new FileStream(genericSetupPathWithFallback, FileMode.Open, FileAccess.Read))
		{
			using StreamReader input = new StreamReader(stream);
			XmlReaderSettings settings = new XmlReaderSettings();
			using XmlReader reader = XmlReader.Create(input, settings);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(reader);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/FeaturePacks/FeaturePack/Feature");
			foreach (XmlNode item in xmlNodeList)
			{
				hashSet.Add(new Guid(item.Attributes["Id"].Value));
			}
		}
		return hashSet.ToList();
	}

	private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
		: base(applicationProxy, Guid.Empty)
	{
		m_featureDefinitionIds = new List<Guid>();
		m_wasInitialized = true;
		CheckFlightForFeaturePack();
	}

	private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid id, long version)
		: base(applicationProxy, Guid.Empty, id, version)
	{
		CheckFlightForFeaturePack();
	}

	private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
		: base(applicationProxy, siteSubscriptionId)
	{
		Initialize();
	}

	private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid id, long version, List<Guid> featureDefinitionIds)
		: base(applicationProxy, Guid.Empty, id, version)
	{
		m_featureDefinitionIds = featureDefinitionIds.GetRange(0, featureDefinitionIds.Count);
		m_wasInitialized = true;
	}

	private void CheckFlightForFeaturePack()
	{
		m_UseTenantStoreForFeaturePacks = false;
		try
		{
			m_UseTenantStoreForFeaturePacks = SPTenantStore.UseTenantStoreForFeaturePacks;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5010311u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CheckFlightForFeaturePack: Error trying to determine value of UseTenantStoreForFeaturePacks, Exception: '{0}'. Reverting to SiteSubscriptionService...", ex.ToString());
			m_UseTenantStoreForFeaturePacks = false;
		}
	}

	public bool Add(SPFeatureDefinition featureDefinition)
	{
		if (null == featureDefinition)
		{
			throw new ArgumentNullException("featureDefinition");
		}
		Initialize();
		Guid id = featureDefinition.Id;
		SPFeatureScope scope = featureDefinition.Scope;
		bool result = false;
		if (SPFeatureScope.Site != scope && SPFeatureScope.Web != scope)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidFeaturePackFeatureDefinitionScope"));
		}
		if (!m_featureDefinitionIds.Contains(id))
		{
			m_featureDefinitionIds.Add(id);
			result = true;
		}
		return result;
	}

	public void Clear()
	{
		Initialize();
		m_featureDefinitionIds.Clear();
	}

	public bool Contains(SPFeatureDefinition featureDef)
	{
		if (null == featureDef)
		{
			throw new ArgumentNullException("featureDef");
		}
		Initialize();
		return m_featureDefinitionIds.Contains(featureDef.Id);
	}

	public bool Remove(SPFeatureDefinition featureDef)
	{
		if (null == featureDef)
		{
			throw new ArgumentNullException("featureDef");
		}
		Initialize();
		return m_featureDefinitionIds.Remove(featureDef.Id);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} Id={1}", new object[2]
		{
			GetType().Name,
			base.Id
		});
	}

	private void Initialize()
	{
		if (m_wasInitialized)
		{
			return;
		}
		if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
		{
			ULS.SendTraceTag(36501184u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack::Initialize: ApplicationProxy is NULL OR ShouldSkipProxy is ON: Using SPO Feature Ids");
			m_featureDefinitionIds = GetSpoFeatureIds();
		}
		else
		{
			CheckFlightForFeaturePack();
			if (base.UseTenantStore && m_UseTenantStoreForFeaturePacks && base.ApplicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127") && SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(base.SiteSubscriptionId, ref m_IsReadOnlyModeDueToFallBack, ref m_IsFundamentalSiteMissing))
			{
				ReadObjectFromTenantStore();
			}
			else
			{
				SPSubscriptionSettingsPropertySetResult propertySet = base.ApplicationProxy.GetPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
				Deserialize(propertySet.Xml);
				base.Version = propertySet.Version;
			}
		}
		m_wasInitialized = true;
	}

	protected override void Deserialize(string xmlData)
	{
		if (string.IsNullOrEmpty(xmlData))
		{
			return;
		}
		Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
		if (dictionary.ContainsKey(propertySetKey))
		{
			m_featureDefinitionIds = new List<Guid>();
			string text = null;
			object value = null;
			if (dictionary.TryGetValue(propertySetKey, out value))
			{
				text = value as string;
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[1] { Delimiter }, StringSplitOptions.RemoveEmptyEntries);
					string[] array2 = array;
					foreach (string g in array2)
					{
						m_featureDefinitionIds.Add(new Guid(g));
					}
					m_wasInitialized = true;
				}
				return;
			}
			throw new InvalidOperationException(SPResource.GetString("UnableToDeserializePropertyCollection"));
		}
		throw new InvalidOperationException(SPResource.GetString("UnableToDeserializePropertyCollection"));
	}

	protected override string Serialize()
	{
		Initialize();
		string text = string.Empty;
		foreach (Guid featureDefinitionId in m_featureDefinitionIds)
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { text, featureDefinitionId, Delimiter });
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add(propertySetKey, text);
		return SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
	}

	protected override void RemoveObject()
	{
		Initialize();
		if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
		{
			ULS.SendTraceTag(36501185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack::RemoveObject: ApplicationProxy is NULL OR ShouldSkipProxy is ON: Nothing to remove");
		}
		else if (base.UseTenantStore && m_UseTenantStoreForFeaturePacks)
		{
			ULS.SendTraceTag(4745422u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePack: RemoveObject: Entering.");
			if (!base.BypassSubscriptionSettingsServiceOnWrite)
			{
				if (base.Id != Guid.Empty)
				{
					SPSubscriptionSettingsPropertySetResult propertySet = base.ApplicationProxy.GetPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
					ULS.SendTraceTag(4813793u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: deleting matching feature Pack Id '{0}', Version '{1}' from Subscription Settings Service...", base.Id, propertySet.Version);
					base.ApplicationProxy.DeletePropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, propertySet.Version);
				}
				else
				{
					ULS.SendTraceTag(4813794u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: no equivalent feature Pack in Subscription Settings Service corresponding to Farm-level Feature Pack '{0}', nothing to do...", base.Id);
				}
			}
			SPFarm local = SPFarm.Local;
			if (!local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				ULS.SendTraceTag(4745423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: No AllFeaturePack data in spFarmLocal: skipping remove...");
				return;
			}
			string xmlData = (string)local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
			Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
			bool flag = false;
			if (dictionary != null)
			{
				ULS.SendTraceTag(4745424u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: feature pack data found in spFarmLocal: processing " + dictionary.Keys.Count + " feature packs...");
				if (dictionary.ContainsKey(base.Id.ToString()))
				{
					ULS.SendTraceTag(4745425u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: feature pack data for Id '{0}' found in spFarmLocal. Removing... ", base.Id.ToString());
					dictionary.Remove(base.Id.ToString());
					string value = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
					try
					{
						local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = value;
						local.Update();
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						ULS.SendTraceTag(4745426u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: concurrency exception while updating spFarmLocal. Trying again... Exception: {0}", ex.ToString());
						SPFarm local2 = SPFarm.Local;
						local2.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = value;
						local2.Update();
					}
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(4745427u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: feature pack data for Id '{0}' NOT found in spFarmLocal: skipping remove...", base.Id.ToString());
			}
		}
		else
		{
			base.ApplicationProxy.DeletePropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, base.Version);
		}
	}

	protected override void StoreObject(string xmlData)
	{
		if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
		{
			ULS.SendTraceTag(36501186u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack::StoreObject: ApplicationProxy is NULL OR ShouldSkipProxy is ON: Nothing to store");
			return;
		}
		if (base.UseTenantStore && m_UseTenantStoreForFeaturePacks)
		{
			ULS.SendTraceTag(4745428u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePack: StoreObject: Entering.");
			Guid id = Guid.NewGuid();
			if (!base.BypassSubscriptionSettingsServiceOnWrite)
			{
				if (base.Id != Guid.Empty)
				{
					SPSubscriptionSettingsPropertySetResult propertySet = base.ApplicationProxy.GetPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
					ULS.SendTraceTag(4813795u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: setting matching feature Pack Id '{0}', Version '{1}' in Subscription Settings Service...", base.Id, propertySet.Version);
					base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, propertySet.Version, xmlData));
				}
				else
				{
					ULS.SendTraceTag(4813824u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: storing new feature Pack with xml '{0}' in Subscription Settings Service...", xmlData);
					SPSubscriptionSettingsPropertySetInfo sPSubscriptionSettingsPropertySetInfo = base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(Guid.Empty, SPSiteSubscriptionSettingsObjectType.FeaturePack, 0L, xmlData));
					id = sPSubscriptionSettingsPropertySetInfo.PropertySetId;
				}
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
			Dictionary<string, object> dictionary = null;
			SPFarm local = SPFarm.Local;
			if (local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				empty = (string)local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
				dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(empty);
				ULS.SendTraceTag(4745429u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data found in spFarmLocal: processing " + dictionary.Keys.Count + " feature packs...");
			}
			else
			{
				dictionary = new Dictionary<string, object>();
				ULS.SendTraceTag(4745430u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data NOT found in spFarmLocal: creating... ");
			}
			if (base.Id == Guid.Empty)
			{
				base.Id = id;
				ULS.SendTraceTag(4745431u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data for new Id '{0}' being added to spFarmLocal... ", base.Id.ToString());
				dictionary.Add(base.Id.ToString(), xmlData);
			}
			else if (dictionary.ContainsKey(base.Id.ToString()))
			{
				ULS.SendTraceTag(4745432u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data for Id '{0}' found in spFarmLocal. Updating... ", base.Id.ToString());
				dictionary[base.Id.ToString()] = xmlData;
			}
			else
			{
				ULS.SendTraceTag(4745433u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data for Id '{0}' not found in spFarmLocal. Adding... ", base.Id.ToString());
				dictionary.Add(base.Id.ToString(), xmlData);
			}
			empty2 = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
			try
			{
				if (!local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
				{
					local.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", empty2);
				}
				else
				{
					local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = empty2;
				}
				local.Update();
				return;
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(4745434u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: StoreObject: concurrency exception while updating spFarmLocal. Trying again... Exception: {0}", ex.ToString());
				SPFarm local2 = SPFarm.Local;
				if (!local2.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
				{
					local2.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", empty2);
				}
				else
				{
					local2.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = empty2;
				}
				local2.Update();
				return;
			}
		}
		SPSubscriptionSettingsPropertySetInfo sPSubscriptionSettingsPropertySetInfo2 = base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, base.Version, xmlData));
		base.Id = sPSubscriptionSettingsPropertySetInfo2.PropertySetId;
		base.Version = sPSubscriptionSettingsPropertySetInfo2.Version;
	}

	internal void ReadObjectFromTenantStore()
	{
		ULS.SendTraceTag(4745435u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePack: ReadObject: Entering.");
		m_featureDefinitionIds = new List<Guid>();
		SPFarm local = SPFarm.Local;
		if (!local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
		{
			ULS.SendTraceTag(4745436u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: ReadObject: AllFeaturePacks data NOT found in spFarmLocal.");
			return;
		}
		string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.FeaturePack, SPTenantStore.DefaultVersion);
		if (base.Id == Guid.Empty)
		{
			if (base.SiteSubscriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(4745437u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: SiteSubscription Id NOT found in this SPSiteSubscriptionFeaturePack.");
				return;
			}
			string text = string.Empty;
			using (SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(base.SiteSubscriptionId, useTenantStoreCache: false))
			{
				text = sPTenantStore.GetProperty(propertyNameFromPropertySetIdTypeIdVersion);
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4745438u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: ReadObject: feature pack Id EMPTY in the tenant store for SiteSubscription '" + base.SiteSubscriptionId.ToString() + "'.");
				return;
			}
			base.Id = new Guid(text);
		}
		string xmlData = (string)local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
		Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
		ULS.SendTraceTag(4745439u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: all feature pack data found in spFarmLocal: processing " + dictionary.Keys.Count + " feature packs...");
		if (!dictionary.ContainsKey(base.Id.ToString()))
		{
			ULS.SendTraceTag(4745440u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: ReadObject: data for feature pack Id '" + base.Id.ToString() + "' for SiteSubscription '" + base.SiteSubscriptionId.ToString() + "' not found in spFarmLocal. Trying to remove featurePackId from TenantStore...");
			using SPTenantStore sPTenantStore2 = SPTenantStore.LoadFromSiteSubscriptionId(base.SiteSubscriptionId, useTenantStoreCache: false);
			try
			{
				sPTenantStore2.RemoveProperty(propertyNameFromPropertySetIdTypeIdVersion);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4745441u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: error removing stale data for feature pack Id '" + base.Id.ToString() + "' for SiteSubscription '" + base.SiteSubscriptionId.ToString() + "'. Ignoring... Exception: " + ex.ToString());
				return;
			}
		}
		string text2 = (string)dictionary[base.Id.ToString()];
		ULS.SendTraceTag(4745442u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: feature pack data for Id '{0}' for SiteSubscription '{1}' found in spFarmLocal: deserializing '{2}'", base.Id.ToString(), base.SiteSubscriptionId.ToString(), text2);
		Deserialize(text2);
		base.Version = SPTenantStore.DefaultVersion;
	}

	internal string GetXml()
	{
		return Serialize();
	}

	internal void AssignFeaturePackToSiteSubscriptionInTenantStore(Guid siteSubscriptionId)
	{
		if (base.Id == Guid.Empty)
		{
			throw new InvalidOperationException("AssignFeaturePackToSiteSubscriptionInTenantStore: FeaturePackId is empty.");
		}
		ULS.SendTraceTag(4745443u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettingsObject: Saving FeaturePack for SubscriptionId: '{0}', FeaturePackId: '{1}'.", siteSubscriptionId, base.Id);
		using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: false);
		string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.FeaturePack, SPTenantStore.DefaultVersion);
		sPTenantStore.AddOrUpdateProperty(propertyNameFromPropertySetIdTypeIdVersion, base.Id.ToString());
	}

	internal static void RemoveFeaturePackFromSiteSubscriptionInTenantStore(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentNullException("siteSubscriptionId");
		}
		using SPTenantStore sPTenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: false);
		string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.FeaturePack, SPTenantStore.DefaultVersion);
		sPTenantStore.RemoveProperty(propertyNameFromPropertySetIdTypeIdVersion);
	}
}
