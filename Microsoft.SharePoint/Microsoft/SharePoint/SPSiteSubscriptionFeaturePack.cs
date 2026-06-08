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

namespace Microsoft.SharePoint
{
	// Token: 0x02001F0A RID: 7946
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionFeaturePack : SPSiteSubscriptionSettingsObject
	{
		// Token: 0x06013B0A RID: 80650 RVA: 0x007A11A0 File Offset: 0x0079F3A0
		internal static SPSiteSubscriptionFeaturePack CreateNew(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
		{
			return new SPSiteSubscriptionFeaturePack(applicationProxy);
		}

		// Token: 0x06013B0B RID: 80651 RVA: 0x007A11A8 File Offset: 0x0079F3A8
		internal static SPSiteSubscriptionFeaturePack CreateExisting(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid id, long version, string xml)
		{
			SPSiteSubscriptionFeaturePack spsiteSubscriptionFeaturePack = new SPSiteSubscriptionFeaturePack(applicationProxy, id, version);
			spsiteSubscriptionFeaturePack.Deserialize(xml);
			return spsiteSubscriptionFeaturePack;
		}

		// Token: 0x06013B0C RID: 80652 RVA: 0x007A11C6 File Offset: 0x0079F3C6
		internal static SPSiteSubscriptionFeaturePack CreateExistingWithSiteSubscription(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			return new SPSiteSubscriptionFeaturePack(applicationProxy, siteSubscriptionId);
		}

		// Token: 0x06013B0D RID: 80653 RVA: 0x007A11E7 File Offset: 0x0079F3E7
		internal static SPSiteSubscriptionFeaturePack GetSpoFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
		{
			if (SPSiteSubscriptionFeaturePack.spoFeaturePack == null)
			{
				SPSiteSubscriptionFeaturePack.spoFeaturePack = new SPSiteSubscriptionFeaturePack(applicationProxy, SPSiteSubscriptionFeaturePack.SpoFeaturePackId, SPTenantStore.DefaultVersion, SPSiteSubscriptionFeaturePack.GetSpoFeatureIds());
				ULS.SendTraceTag(6870482U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Initialized SPO FeaturePack successfully.");
			}
			return SPSiteSubscriptionFeaturePack.spoFeaturePack;
		}

		// Token: 0x06013B0E RID: 80654 RVA: 0x007A1228 File Offset: 0x0079F428
		private static List<Guid> GetSpoFeatureIds()
		{
			HashSet<Guid> hashSet = new HashSet<Guid>();
			string genericSetupPathWithFallback = SPUtility.GetGenericSetupPathWithFallback("\\resources\\onboarding\\featurepacks.xml");
			using (FileStream fileStream = new FileStream(genericSetupPathWithFallback, FileMode.Open, FileAccess.Read))
			{
				using (StreamReader streamReader = new StreamReader(fileStream))
				{
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					using (XmlReader xmlReader = XmlReader.Create(streamReader, xmlReaderSettings))
					{
						XmlDocument xmlDocument = new XmlDocument();
						xmlDocument.Load(xmlReader);
						XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/FeaturePacks/FeaturePack/Feature");
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode = (XmlNode)obj;
							hashSet.Add(new Guid(xmlNode.Attributes["Id"].Value));
						}
					}
				}
			}
			return hashSet.ToList<Guid>();
		}

		// Token: 0x06013B0F RID: 80655 RVA: 0x007A1340 File Offset: 0x0079F540
		private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy)
			: base(applicationProxy, Guid.Empty)
		{
			this.m_featureDefinitionIds = new List<Guid>();
			this.m_wasInitialized = true;
			this.CheckFlightForFeaturePack();
		}

		// Token: 0x06013B10 RID: 80656 RVA: 0x007A1366 File Offset: 0x0079F566
		private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid id, long version)
			: base(applicationProxy, Guid.Empty, id, version)
		{
			this.CheckFlightForFeaturePack();
		}

		// Token: 0x06013B11 RID: 80657 RVA: 0x007A137C File Offset: 0x0079F57C
		private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
			: base(applicationProxy, siteSubscriptionId)
		{
			this.Initialize();
		}

		// Token: 0x06013B12 RID: 80658 RVA: 0x007A138C File Offset: 0x0079F58C
		private SPSiteSubscriptionFeaturePack(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid id, long version, List<Guid> featureDefinitionIds)
			: base(applicationProxy, Guid.Empty, id, version)
		{
			this.m_featureDefinitionIds = featureDefinitionIds.GetRange(0, featureDefinitionIds.Count);
			this.m_wasInitialized = true;
		}

		// Token: 0x06013B13 RID: 80659 RVA: 0x007A13B8 File Offset: 0x0079F5B8
		private void CheckFlightForFeaturePack()
		{
			this.m_UseTenantStoreForFeaturePacks = false;
			try
			{
				this.m_UseTenantStoreForFeaturePacks = SPTenantStore.UseTenantStoreForFeaturePacks;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5010311U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CheckFlightForFeaturePack: Error trying to determine value of UseTenantStoreForFeaturePacks, Exception: '{0}'. Reverting to SiteSubscriptionService...", new object[] { ex.ToString() });
				this.m_UseTenantStoreForFeaturePacks = false;
			}
		}

		// Token: 0x17005F32 RID: 24370
		// (get) Token: 0x06013B14 RID: 80660 RVA: 0x007A1674 File Offset: 0x0079F874
		public IEnumerable<SPFeatureDefinition> FeatureDefinitions
		{
			get
			{
				this.Initialize();
				SPFarm farmToUse = null;
				if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
				{
					ULS.SendTraceTag(36501155U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: FeatureDefinitions: using SPFarm.Local since ShouldSkipProxy is ON.");
					farmToUse = SPFarm.Local;
				}
				else
				{
					farmToUse = base.ApplicationProxy.Farm;
				}
				foreach (Guid definitionId in this.m_featureDefinitionIds)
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
				yield break;
			}
		}

		// Token: 0x06013B15 RID: 80661 RVA: 0x007A1694 File Offset: 0x0079F894
		public bool Add(SPFeatureDefinition featureDefinition)
		{
			if (null == featureDefinition)
			{
				throw new ArgumentNullException("featureDefinition");
			}
			this.Initialize();
			Guid id = featureDefinition.Id;
			SPFeatureScope scope = featureDefinition.Scope;
			bool flag = false;
			if (SPFeatureScope.Site != scope && SPFeatureScope.Web != scope)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidFeaturePackFeatureDefinitionScope", new object[0]));
			}
			if (!this.m_featureDefinitionIds.Contains(id))
			{
				this.m_featureDefinitionIds.Add(id);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06013B16 RID: 80662 RVA: 0x007A1706 File Offset: 0x0079F906
		public void Clear()
		{
			this.Initialize();
			this.m_featureDefinitionIds.Clear();
		}

		// Token: 0x06013B17 RID: 80663 RVA: 0x007A1719 File Offset: 0x0079F919
		public bool Contains(SPFeatureDefinition featureDef)
		{
			if (null == featureDef)
			{
				throw new ArgumentNullException("featureDef");
			}
			this.Initialize();
			return this.m_featureDefinitionIds.Contains(featureDef.Id);
		}

		// Token: 0x06013B18 RID: 80664 RVA: 0x007A1746 File Offset: 0x0079F946
		public bool Remove(SPFeatureDefinition featureDef)
		{
			if (null == featureDef)
			{
				throw new ArgumentNullException("featureDef");
			}
			this.Initialize();
			return this.m_featureDefinitionIds.Remove(featureDef.Id);
		}

		// Token: 0x06013B19 RID: 80665 RVA: 0x007A1774 File Offset: 0x0079F974
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} Id={1}", new object[]
			{
				base.GetType().Name,
				base.Id
			});
		}

		// Token: 0x06013B1A RID: 80666 RVA: 0x007A17B4 File Offset: 0x0079F9B4
		private void Initialize()
		{
			if (!this.m_wasInitialized)
			{
				if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
				{
					ULS.SendTraceTag(36501184U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack::Initialize: ApplicationProxy is NULL OR ShouldSkipProxy is ON: Using SPO Feature Ids");
					this.m_featureDefinitionIds = SPSiteSubscriptionFeaturePack.GetSpoFeatureIds();
				}
				else
				{
					this.CheckFlightForFeaturePack();
					if (base.UseTenantStore && this.m_UseTenantStoreForFeaturePacks && base.ApplicationProxy.Farm.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127") && SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(base.SiteSubscriptionId, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing))
					{
						this.ReadObjectFromTenantStore();
					}
					else
					{
						SPSubscriptionSettingsPropertySetResult propertySet = base.ApplicationProxy.GetPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
						this.Deserialize(propertySet.Xml);
						base.Version = propertySet.Version;
					}
				}
				this.m_wasInitialized = true;
			}
		}

		// Token: 0x06013B1B RID: 80667 RVA: 0x007A1898 File Offset: 0x0079FA98
		protected override void Deserialize(string xmlData)
		{
			if (!string.IsNullOrEmpty(xmlData))
			{
				Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
				if (!dictionary.ContainsKey(SPSiteSubscriptionFeaturePack.propertySetKey))
				{
					throw new InvalidOperationException(SPResource.GetString("UnableToDeserializePropertyCollection", new object[0]));
				}
				this.m_featureDefinitionIds = new List<Guid>();
				object obj = null;
				if (!dictionary.TryGetValue(SPSiteSubscriptionFeaturePack.propertySetKey, out obj))
				{
					throw new InvalidOperationException(SPResource.GetString("UnableToDeserializePropertyCollection", new object[0]));
				}
				string text = obj as string;
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = text.Split(new char[] { SPSiteSubscriptionFeaturePack.Delimiter }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text2 in array)
					{
						this.m_featureDefinitionIds.Add(new Guid(text2));
					}
					this.m_wasInitialized = true;
					return;
				}
			}
		}

		// Token: 0x06013B1C RID: 80668 RVA: 0x007A1974 File Offset: 0x0079FB74
		protected override string Serialize()
		{
			this.Initialize();
			string text = string.Empty;
			foreach (Guid guid in this.m_featureDefinitionIds)
			{
				text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
				{
					text,
					guid,
					SPSiteSubscriptionFeaturePack.Delimiter
				});
			}
			return SPSiteSubscriptionPropertyCollection.XmlFromProperties(new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) { 
			{
				SPSiteSubscriptionFeaturePack.propertySetKey,
				text
			} });
		}

		// Token: 0x06013B1D RID: 80669 RVA: 0x007A1A20 File Offset: 0x0079FC20
		protected override void RemoveObject()
		{
			this.Initialize();
			if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				ULS.SendTraceTag(36501185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack::RemoveObject: ApplicationProxy is NULL OR ShouldSkipProxy is ON: Nothing to remove");
				return;
			}
			if (!base.UseTenantStore || !this.m_UseTenantStoreForFeaturePacks)
			{
				base.ApplicationProxy.DeletePropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, base.Version, false);
				return;
			}
			ULS.SendTraceTag(4745422U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePack: RemoveObject: Entering.");
			if (!base.BypassSubscriptionSettingsServiceOnWrite)
			{
				if (base.Id != Guid.Empty)
				{
					SPSubscriptionSettingsPropertySetResult propertySet = base.ApplicationProxy.GetPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
					ULS.SendTraceTag(4813793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: deleting matching feature Pack Id '{0}', Version '{1}' from Subscription Settings Service...", new object[] { base.Id, propertySet.Version });
					base.ApplicationProxy.DeletePropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, propertySet.Version, false);
				}
				else
				{
					ULS.SendTraceTag(4813794U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: no equivalent feature Pack in Subscription Settings Service corresponding to Farm-level Feature Pack '{0}', nothing to do...", new object[] { base.Id });
				}
			}
			SPFarm local = SPFarm.Local;
			if (!local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				ULS.SendTraceTag(4745423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: No AllFeaturePack data in spFarmLocal: skipping remove...");
				return;
			}
			string text = (string)local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
			Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text);
			bool flag = false;
			if (dictionary != null)
			{
				ULS.SendTraceTag(4745424U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: feature pack data found in spFarmLocal: processing " + dictionary.Keys.Count + " feature packs...");
				if (dictionary.ContainsKey(base.Id.ToString()))
				{
					ULS.SendTraceTag(4745425U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: feature pack data for Id '{0}' found in spFarmLocal. Removing... ", new object[] { base.Id.ToString() });
					dictionary.Remove(base.Id.ToString());
					string text2 = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
					try
					{
						local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text2;
						local.Update();
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						ULS.SendTraceTag(4745426U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: concurrency exception while updating spFarmLocal. Trying again... Exception: {0}", new object[] { ex.ToString() });
						SPFarm local2 = SPFarm.Local;
						local2.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text2;
						local2.Update();
					}
					flag = true;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(4745427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: RemoveObject: feature pack data for Id '{0}' NOT found in spFarmLocal: skipping remove...", new object[] { base.Id.ToString() });
			}
		}

		// Token: 0x06013B1E RID: 80670 RVA: 0x007A1D2C File Offset: 0x0079FF2C
		protected override void StoreObject(string xmlData)
		{
			if (base.ApplicationProxy == null || SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(Guid.Empty))
			{
				ULS.SendTraceTag(36501186U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack::StoreObject: ApplicationProxy is NULL OR ShouldSkipProxy is ON: Nothing to store");
				return;
			}
			if (base.UseTenantStore && this.m_UseTenantStoreForFeaturePacks)
			{
				ULS.SendTraceTag(4745428U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePack: StoreObject: Entering.");
				Guid guid = Guid.NewGuid();
				if (!base.BypassSubscriptionSettingsServiceOnWrite)
				{
					if (base.Id != Guid.Empty)
					{
						SPSubscriptionSettingsPropertySetResult propertySet = base.ApplicationProxy.GetPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack);
						ULS.SendTraceTag(4813795U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: setting matching feature Pack Id '{0}', Version '{1}' in Subscription Settings Service...", new object[] { base.Id, propertySet.Version });
						base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, propertySet.Version, xmlData), false);
					}
					else
					{
						ULS.SendTraceTag(4813824U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: storing new feature Pack with xml '{0}' in Subscription Settings Service...", new object[] { xmlData });
						SPSubscriptionSettingsPropertySetInfo spsubscriptionSettingsPropertySetInfo = base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(Guid.Empty, SPSiteSubscriptionSettingsObjectType.FeaturePack, 0L, xmlData), false);
						guid = spsubscriptionSettingsPropertySetInfo.PropertySetId;
					}
				}
				string text = string.Empty;
				string text2 = string.Empty;
				SPFarm local = SPFarm.Local;
				Dictionary<string, object> dictionary;
				if (local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
				{
					text = (string)local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
					dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text);
					ULS.SendTraceTag(4745429U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data found in spFarmLocal: processing " + dictionary.Keys.Count + " feature packs...");
				}
				else
				{
					dictionary = new Dictionary<string, object>();
					ULS.SendTraceTag(4745430U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data NOT found in spFarmLocal: creating... ");
				}
				if (base.Id == Guid.Empty)
				{
					base.Id = guid;
					ULS.SendTraceTag(4745431U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data for new Id '{0}' being added to spFarmLocal... ", new object[] { base.Id.ToString() });
					dictionary.Add(base.Id.ToString(), xmlData);
				}
				else if (dictionary.ContainsKey(base.Id.ToString()))
				{
					ULS.SendTraceTag(4745432U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data for Id '{0}' found in spFarmLocal. Updating... ", new object[] { base.Id.ToString() });
					dictionary[base.Id.ToString()] = xmlData;
				}
				else
				{
					ULS.SendTraceTag(4745433U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: StoreObject: feature pack data for Id '{0}' not found in spFarmLocal. Adding... ", new object[] { base.Id.ToString() });
					dictionary.Add(base.Id.ToString(), xmlData);
				}
				text2 = SPSiteSubscriptionPropertyCollection.XmlFromProperties(dictionary);
				try
				{
					if (!local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
					{
						local.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", text2);
					}
					else
					{
						local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text2;
					}
					local.Update();
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					ULS.SendTraceTag(4745434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: StoreObject: concurrency exception while updating spFarmLocal. Trying again... Exception: {0}", new object[] { ex.ToString() });
					SPFarm local2 = SPFarm.Local;
					if (!local2.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
					{
						local2.Properties.Add("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127", text2);
					}
					else
					{
						local2.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"] = text2;
					}
					local2.Update();
				}
				return;
			}
			SPSubscriptionSettingsPropertySetInfo spsubscriptionSettingsPropertySetInfo2 = base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(base.Id, SPSiteSubscriptionSettingsObjectType.FeaturePack, base.Version, xmlData), false);
			base.Id = spsubscriptionSettingsPropertySetInfo2.PropertySetId;
			base.Version = spsubscriptionSettingsPropertySetInfo2.Version;
		}

		// Token: 0x06013B1F RID: 80671 RVA: 0x007A2170 File Offset: 0x007A0370
		internal void ReadObjectFromTenantStore()
		{
			ULS.SendTraceTag(4745435U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionFeaturePack: ReadObject: Entering.");
			this.m_featureDefinitionIds = new List<Guid>();
			SPFarm local = SPFarm.Local;
			if (!local.Properties.ContainsKey("AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"))
			{
				ULS.SendTraceTag(4745436U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: ReadObject: AllFeaturePacks data NOT found in spFarmLocal.");
				return;
			}
			string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.FeaturePack, SPTenantStore.DefaultVersion);
			if (base.Id == Guid.Empty)
			{
				if (base.SiteSubscriptionId == Guid.Empty)
				{
					ULS.SendTraceTag(4745437U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: SiteSubscription Id NOT found in this SPSiteSubscriptionFeaturePack.");
					return;
				}
				string text = string.Empty;
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(base.SiteSubscriptionId, false))
				{
					text = sptenantStore.GetProperty(propertyNameFromPropertySetIdTypeIdVersion);
				}
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(4745438U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionFeaturePack: ReadObject: feature pack Id EMPTY in the tenant store for SiteSubscription '" + base.SiteSubscriptionId.ToString() + "'.");
					return;
				}
				base.Id = new Guid(text);
			}
			string text2 = (string)local.Properties["AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127"];
			Dictionary<string, object> dictionary = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text2);
			ULS.SendTraceTag(4745439U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: all feature pack data found in spFarmLocal: processing " + dictionary.Keys.Count + " feature packs...");
			if (!dictionary.ContainsKey(base.Id.ToString()))
			{
				ULS.SendTraceTag(4745440U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Concat(new string[]
				{
					"SPSiteSubscriptionFeaturePack: ReadObject: data for feature pack Id '",
					base.Id.ToString(),
					"' for SiteSubscription '",
					base.SiteSubscriptionId.ToString(),
					"' not found in spFarmLocal. Trying to remove featurePackId from TenantStore..."
				}));
				using (SPTenantStore sptenantStore2 = SPTenantStore.LoadFromSiteSubscriptionId(base.SiteSubscriptionId, false))
				{
					try
					{
						sptenantStore2.RemoveProperty(propertyNameFromPropertySetIdTypeIdVersion);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4745441U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Concat(new string[]
						{
							"SPSiteSubscriptionFeaturePack: ReadObject: error removing stale data for feature pack Id '",
							base.Id.ToString(),
							"' for SiteSubscription '",
							base.SiteSubscriptionId.ToString(),
							"'. Ignoring... Exception: ",
							ex.ToString()
						}));
					}
				}
				return;
			}
			string text3 = (string)dictionary[base.Id.ToString()];
			ULS.SendTraceTag(4745442U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionFeaturePack: ReadObject: feature pack data for Id '{0}' for SiteSubscription '{1}' found in spFarmLocal: deserializing '{2}'", new object[]
			{
				base.Id.ToString(),
				base.SiteSubscriptionId.ToString(),
				text3
			});
			this.Deserialize(text3);
			base.Version = SPTenantStore.DefaultVersion;
		}

		// Token: 0x06013B20 RID: 80672 RVA: 0x007A24CC File Offset: 0x007A06CC
		internal string GetXml()
		{
			return this.Serialize();
		}

		// Token: 0x06013B21 RID: 80673 RVA: 0x007A24D4 File Offset: 0x007A06D4
		internal void AssignFeaturePackToSiteSubscriptionInTenantStore(Guid siteSubscriptionId)
		{
			if (base.Id == Guid.Empty)
			{
				throw new InvalidOperationException("AssignFeaturePackToSiteSubscriptionInTenantStore: FeaturePackId is empty.");
			}
			ULS.SendTraceTag(4745443U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionSettingsObject: Saving FeaturePack for SubscriptionId: '{0}', FeaturePackId: '{1}'.", new object[] { siteSubscriptionId, base.Id });
			using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, false))
			{
				string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.FeaturePack, SPTenantStore.DefaultVersion);
				sptenantStore.AddOrUpdateProperty(propertyNameFromPropertySetIdTypeIdVersion, base.Id.ToString());
			}
		}

		// Token: 0x06013B22 RID: 80674 RVA: 0x007A2588 File Offset: 0x007A0788
		internal static void RemoveFeaturePackFromSiteSubscriptionInTenantStore(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, false))
			{
				string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.FeaturePack, SPTenantStore.DefaultVersion);
				sptenantStore.RemoveProperty(propertyNameFromPropertySetIdTypeIdVersion);
			}
		}

		// Token: 0x0400CDD0 RID: 52688
		private const string SpoFeaturePackXmlPath = "\\resources\\onboarding\\featurepacks.xml";

		// Token: 0x0400CDD1 RID: 52689
		private static Guid SpoFeaturePackId = new Guid("a8ed4037-dedf-4cc7-a14d-2d3d69c3fd50");

		// Token: 0x0400CDD2 RID: 52690
		private static SPSiteSubscriptionFeaturePack spoFeaturePack = null;

		// Token: 0x0400CDD3 RID: 52691
		private List<Guid> m_featureDefinitionIds;

		// Token: 0x0400CDD4 RID: 52692
		private bool m_wasInitialized;

		// Token: 0x0400CDD5 RID: 52693
		private bool m_UseTenantStoreForFeaturePacks;

		// Token: 0x0400CDD6 RID: 52694
		private bool m_IsReadOnlyModeDueToFallBack;

		// Token: 0x0400CDD7 RID: 52695
		private bool m_IsFundamentalSiteMissing;

		// Token: 0x0400CDD8 RID: 52696
		private static string propertySetKey = "FeatureIds";

		// Token: 0x0400CDD9 RID: 52697
		private static char Delimiter = ';';
	}
}
