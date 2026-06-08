using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F0C RID: 7948
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionPropertyCollection : SPSiteSubscriptionSettingsObject, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x06013B2E RID: 80686 RVA: 0x007A2CBC File Offset: 0x007A0EBC
		internal static bool ShouldStopReadsFromSubsSettingsDB(Guid subscriptionId)
		{
			return false;
		}

		// Token: 0x06013B2F RID: 80687 RVA: 0x007A2CBF File Offset: 0x007A0EBF
		internal static bool ShouldSkipProxy(Guid subscriptionId)
		{
			return false;
		}

		// Token: 0x06013B30 RID: 80688 RVA: 0x007A2CC2 File Offset: 0x007A0EC2
		internal static SPSiteSubscriptionPropertyCollection CreateNew(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid typeId)
		{
			return new SPSiteSubscriptionPropertyCollection(applicationProxy, siteSubscriptionId, typeId);
		}

		// Token: 0x06013B31 RID: 80689 RVA: 0x007A2CCC File Offset: 0x007A0ECC
		internal static SPSiteSubscriptionPropertyCollection CreateExisting(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid typeId, Guid id, long version, string xml)
		{
			SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection = new SPSiteSubscriptionPropertyCollection(applicationProxy, siteSubscriptionId, typeId, id, version);
			spsiteSubscriptionPropertyCollection.Deserialize(xml);
			return spsiteSubscriptionPropertyCollection;
		}

		// Token: 0x06013B32 RID: 80690 RVA: 0x007A2CF0 File Offset: 0x007A0EF0
		internal static SPSiteSubscriptionPropertyCollection CreateNewOrExistingWithTenantStore(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid typeId, bool useTenantStoreCache, int freshnessDelayInMinutes)
		{
			SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection = new SPSiteSubscriptionPropertyCollection(applicationProxy, siteSubscriptionId, typeId);
			if (!spsiteSubscriptionPropertyCollection.UseTenantStore)
			{
				throw new InvalidOperationException("SPSiteSubscriptionPropertyCollection: CreateNewOrExistingWithTenantStore called without TenantStore being setup properly for SiteSubscription '" + siteSubscriptionId.ToString() + "'");
			}
			string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, typeId, SPTenantStore.DefaultVersion);
			ULS.SendTraceTag(4747275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionPropertyCollection: CreateNewOrExistingWithTenantStore: Calling TenantStore to get property '{0}' for Tenant '{1}'...", new object[] { propertyNameFromPropertySetIdTypeIdVersion, siteSubscriptionId });
			string text = string.Empty;
			using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, freshnessDelayInMinutes))
			{
				text = sptenantStore.GetProperty(propertyNameFromPropertySetIdTypeIdVersion);
			}
			ULS.SendTraceTag(4747276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionPropertyCollection: CreateNewOrExistingWithTenantStore: Got value for property '{0}' for Tenant '{1}': '{2}'. Ready to deserialize...", new object[] { propertyNameFromPropertySetIdTypeIdVersion, siteSubscriptionId, text });
			if (!string.IsNullOrEmpty(text))
			{
				spsiteSubscriptionPropertyCollection.Deserialize(text);
			}
			return spsiteSubscriptionPropertyCollection;
		}

		// Token: 0x06013B33 RID: 80691 RVA: 0x007A2DE8 File Offset: 0x007A0FE8
		private SPSiteSubscriptionPropertyCollection(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid typeId)
			: base(applicationProxy, siteSubscriptionId)
		{
			if (Guid.Empty == siteSubscriptionId)
			{
				throw new ArgumentOutOfRangeException("siteSubscriptionId");
			}
			if (Guid.Empty == typeId)
			{
				throw new ArgumentOutOfRangeException("typeId");
			}
			this.m_typeId = typeId;
			this.m_Entries = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x06013B34 RID: 80692 RVA: 0x007A2E44 File Offset: 0x007A1044
		internal static void SetDefaultSubscriptionSettings(SPTenantStore tenantStore)
		{
		}

		// Token: 0x06013B35 RID: 80693 RVA: 0x007A2E48 File Offset: 0x007A1048
		private SPSiteSubscriptionPropertyCollection(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid typeId, Guid id, long version)
			: base(applicationProxy, siteSubscriptionId, id, version)
		{
			if (Guid.Empty == siteSubscriptionId)
			{
				throw new ArgumentOutOfRangeException("siteSubscriptionId");
			}
			if (Guid.Empty == typeId)
			{
				throw new ArgumentOutOfRangeException("typeId");
			}
			this.m_typeId = typeId;
		}

		// Token: 0x17005F36 RID: 24374
		// (get) Token: 0x06013B36 RID: 80694 RVA: 0x007A2E98 File Offset: 0x007A1098
		// (set) Token: 0x06013B37 RID: 80695 RVA: 0x007A2EA0 File Offset: 0x007A10A0
		internal Dictionary<string, object> Entries
		{
			get
			{
				return this.m_Entries;
			}
			set
			{
				this.m_Entries = value;
			}
		}

		// Token: 0x06013B38 RID: 80696 RVA: 0x007A2EA9 File Offset: 0x007A10A9
		public void Add(string key, string value)
		{
			SPSiteSubscriptionPropertyCollection.ValidateValue(value);
			this.m_Entries.Add(key, value);
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, "", (value == null) ? "" : value, TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B39 RID: 80697 RVA: 0x007A2EDD File Offset: 0x007A10DD
		public void Add(string key, int value)
		{
			this.m_Entries.Add(key, value);
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, "", value.ToString(), TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B3A RID: 80698 RVA: 0x007A2F0C File Offset: 0x007A110C
		public void Add(string key, long value)
		{
			this.m_Entries.Add(key, value);
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, "", value.ToString(), TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B3B RID: 80699 RVA: 0x007A2F3B File Offset: 0x007A113B
		public void Add(string key, bool value)
		{
			this.m_Entries.Add(key, value);
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, "", value.ToString(), TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B3C RID: 80700 RVA: 0x007A2F6A File Offset: 0x007A116A
		public void Add(string key, Guid value)
		{
			this.m_Entries.Add(key, value);
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, "", value.ToString(), TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B3D RID: 80701 RVA: 0x007A2F9F File Offset: 0x007A119F
		public void Add(string key, DateTime value)
		{
			this.m_Entries.Add(key, value);
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, "", value.ToString(), TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B3E RID: 80702 RVA: 0x007A2FD4 File Offset: 0x007A11D4
		public bool Remove(string key)
		{
			object obj = null;
			if (this.m_Entries.ContainsKey(key))
			{
				obj = this.m_Entries[key];
			}
			ULS.SendTraceTag(8763468U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, string.Concat(new string[]
			{
				"SPSiteSubscriptionPropertyCollection_Remove: detected Subscription Settings Property Removal: key [",
				key,
				"], value [",
				(obj == null) ? "<null>" : obj.ToString(),
				"], Subscription GUID [",
				base.SiteSubscriptionId.ToString(),
				"]."
			}));
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, (obj == null) ? "" : obj.ToString(), "", TenantStorePropertyOperationType.Delete, TenantPropertyOperationTargetStore.Uninitialized);
			return this.m_Entries.Remove(key);
		}

		// Token: 0x06013B3F RID: 80703 RVA: 0x007A309A File Offset: 0x007A129A
		public bool ContainsKey(string key)
		{
			return this.m_Entries.ContainsKey(key);
		}

		// Token: 0x06013B40 RID: 80704 RVA: 0x007A30A8 File Offset: 0x007A12A8
		public void SetValue(string key, string value)
		{
			SPSiteSubscriptionPropertyCollection.ValidateValue(value);
			string text = "";
			TenantStorePropertyOperationType tenantStorePropertyOperationType = TenantStorePropertyOperationType.Update;
			this.GetPropertyCurrentValueAndOperationType(key, out text, out tenantStorePropertyOperationType);
			string text2 = string.Empty;
			try
			{
				if (this.m_Entries.ContainsKey(key))
				{
					text2 = (string)this.m_Entries[key];
				}
			}
			catch
			{
				text2 = string.Empty;
			}
			SPSiteSubscriptionSettings.ThrowIfCriticalPropertyEmpty(base.SiteSubscriptionId, key, value, text2, typeof(string));
			this.m_Entries[key] = value;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, text, (value == null) ? "" : value, tenantStorePropertyOperationType, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B41 RID: 80705 RVA: 0x007A3150 File Offset: 0x007A1350
		public void SetValue(string key, int value)
		{
			string text = "";
			TenantStorePropertyOperationType tenantStorePropertyOperationType = TenantStorePropertyOperationType.Update;
			this.GetPropertyCurrentValueAndOperationType(key, out text, out tenantStorePropertyOperationType);
			this.m_Entries[key] = value;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, text, value.ToString(), tenantStorePropertyOperationType, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B42 RID: 80706 RVA: 0x007A319C File Offset: 0x007A139C
		public void SetValue(string key, long value)
		{
			string text = "";
			TenantStorePropertyOperationType tenantStorePropertyOperationType = TenantStorePropertyOperationType.Update;
			this.GetPropertyCurrentValueAndOperationType(key, out text, out tenantStorePropertyOperationType);
			this.m_Entries[key] = value;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, text, value.ToString(), tenantStorePropertyOperationType, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B43 RID: 80707 RVA: 0x007A31E8 File Offset: 0x007A13E8
		public void SetValue(string key, bool value)
		{
			string text = "";
			TenantStorePropertyOperationType tenantStorePropertyOperationType = TenantStorePropertyOperationType.Update;
			this.GetPropertyCurrentValueAndOperationType(key, out text, out tenantStorePropertyOperationType);
			this.m_Entries[key] = value;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, text, value.ToString(), tenantStorePropertyOperationType, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B44 RID: 80708 RVA: 0x007A3234 File Offset: 0x007A1434
		public void SetValue(string key, Guid value)
		{
			string text = "";
			TenantStorePropertyOperationType tenantStorePropertyOperationType = TenantStorePropertyOperationType.Update;
			this.GetPropertyCurrentValueAndOperationType(key, out text, out tenantStorePropertyOperationType);
			Guid guid = Guid.Empty;
			try
			{
				if (this.m_Entries.ContainsKey(key))
				{
					guid = (Guid)this.m_Entries[key];
				}
			}
			catch
			{
				guid = Guid.Empty;
			}
			SPSiteSubscriptionSettings.ThrowIfCriticalPropertyEmpty(base.SiteSubscriptionId, key, value, guid, typeof(Guid));
			this.m_Entries[key] = value;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, text, value.ToString(), tenantStorePropertyOperationType, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B45 RID: 80709 RVA: 0x007A32E8 File Offset: 0x007A14E8
		public void SetValue(string key, DateTime value)
		{
			string text = "";
			TenantStorePropertyOperationType tenantStorePropertyOperationType = TenantStorePropertyOperationType.Update;
			this.GetPropertyCurrentValueAndOperationType(key, out text, out tenantStorePropertyOperationType);
			this.m_Entries[key] = value;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, key, text, value.ToString(), tenantStorePropertyOperationType, TenantPropertyOperationTargetStore.Uninitialized);
		}

		// Token: 0x06013B46 RID: 80710 RVA: 0x007A3338 File Offset: 0x007A1538
		private void GetPropertyCurrentValueAndOperationType(string key, out string currentValue, out TenantStorePropertyOperationType operationType)
		{
			currentValue = "";
			operationType = TenantStorePropertyOperationType.Update;
			try
			{
				if (!string.IsNullOrEmpty(key))
				{
					if (this.m_Entries.ContainsKey(key))
					{
						currentValue = ((this.m_Entries[key] == null) ? "" : this.m_Entries[key].ToString());
					}
					else
					{
						operationType = TenantStorePropertyOperationType.Add;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23950790U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSiteSubscriptionPropertyCollection.GetPropertyCurrentValueAndOperationType: error getting property:{0} current value and operation type for tenant:{1}, exception:{2}.", new object[]
				{
					(key == null) ? "" : key,
					base.SiteSubscriptionId,
					ex.ToString()
				});
			}
		}

		// Token: 0x06013B47 RID: 80711 RVA: 0x007A33EC File Offset: 0x007A15EC
		private void AddPropertyUsageLog(Guid siteSubscriptionId, string propertyName, string currentValue, string targetValue, TenantStorePropertyOperationType operationType, TenantPropertyOperationTargetStore targetStore = TenantPropertyOperationTargetStore.Uninitialized)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				return;
			}
			SPTenantStore.AddTenantStorePropertyUsageLog(siteSubscriptionId, propertyName, currentValue, targetValue, operationType, targetStore);
		}

		// Token: 0x06013B48 RID: 80712 RVA: 0x007A3405 File Offset: 0x007A1605
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.m_Entries.GetEnumerator();
		}

		// Token: 0x06013B49 RID: 80713 RVA: 0x007A3417 File Offset: 0x007A1617
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_Entries.GetEnumerator();
		}

		// Token: 0x06013B4A RID: 80714 RVA: 0x007A3429 File Offset: 0x007A1629
		protected override string Serialize()
		{
			return SPSiteSubscriptionPropertyCollection.XmlFromProperties(this.m_Entries);
		}

		// Token: 0x06013B4B RID: 80715 RVA: 0x007A3438 File Offset: 0x007A1638
		protected override void Deserialize(string xmlData)
		{
			this.m_Entries = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData);
			if (SPSiteSubscriptionSettingsObjectType.AdminProperties == this.m_typeId && SPWebService.ContentService != null && SPWebService.ContentService.UserAccountDirectoryPathIsImmutable)
			{
				object obj = null;
				if (this.m_Entries.TryGetValue("UserAccountDirectoryPath", out obj))
				{
					this.m_UserAccountDirectoryPathLoaded = (string)obj;
				}
			}
		}

		// Token: 0x06013B4C RID: 80716 RVA: 0x007A34A0 File Offset: 0x007A16A0
		protected override void StoreObject(string xmlData)
		{
			if (base.UseTenantStore)
			{
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(base.SiteSubscriptionId, false))
				{
					if (!string.IsNullOrEmpty(this.m_UserAccountDirectoryPathLoaded))
					{
						object obj = null;
						if (this.m_Entries.TryGetValue("UserAccountDirectoryPath", out obj) && obj != null)
						{
							string text = (string)obj;
							if (text != this.m_UserAccountDirectoryPathLoaded)
							{
								bool flag = true;
								string empty = string.Empty;
								if (flag)
								{
									throw new SPException("The value of UserAccountDirectoryPath cannot be changed. Reason: " + empty);
								}
							}
						}
					}
					string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, this.m_typeId, SPTenantStore.DefaultVersion);
					sptenantStore.AddOrUpdateProperty(propertyNameFromPropertySetIdTypeIdVersion, xmlData);
					if (!base.BypassSubscriptionSettingsServiceOnWrite)
					{
						SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = base.ApplicationProxy.GetSubscriptionPropertySet(base.SiteSubscriptionId, this.m_typeId, true);
						if (subscriptionPropertySet != null && subscriptionPropertySet.Exists)
						{
							base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(subscriptionPropertySet.PropertySetId, this.m_typeId, subscriptionPropertySet.Version, xmlData), true);
						}
						else
						{
							base.ApplicationProxy.SetSubscriptionPropertySet(base.SiteSubscriptionId, new SPSubscriptionSettingsPropertySet(Guid.Empty, this.m_typeId, base.Version, xmlData), true);
						}
						this.AddPropertyUsageLog(base.SiteSubscriptionId, (subscriptionPropertySet != null && subscriptionPropertySet.Exists) ? subscriptionPropertySet.PropertySetId.ToString() : Guid.Empty.ToString(), (subscriptionPropertySet != null && subscriptionPropertySet.Exists && subscriptionPropertySet.Xml != null) ? subscriptionPropertySet.Xml : "", (xmlData == null) ? "" : xmlData, TenantStorePropertyOperationType.Update, TenantPropertyOperationTargetStore.SubSettingsDBDualWrite);
					}
					goto IL_02A2;
				}
			}
			SPSubscriptionSettingsPropertySetInfo spsubscriptionSettingsPropertySetInfo;
			if (Guid.Empty == base.Id)
			{
				spsubscriptionSettingsPropertySetInfo = base.ApplicationProxy.SetSubscriptionPropertySet(base.SiteSubscriptionId, new SPSubscriptionSettingsPropertySet(base.Id, this.m_typeId, base.Version, xmlData), base.IsFundamentalSiteMissing);
				base.Id = spsubscriptionSettingsPropertySetInfo.PropertySetId;
			}
			else
			{
				if (!string.IsNullOrEmpty(this.m_UserAccountDirectoryPathLoaded))
				{
					object obj2 = null;
					if (this.m_Entries.TryGetValue("UserAccountDirectoryPath", out obj2))
					{
						string text2 = (string)obj2;
						if (text2 != this.m_UserAccountDirectoryPathLoaded)
						{
							throw new SPException("The value of UserAccountDirectoryPath cannot be changed.");
						}
					}
				}
				spsubscriptionSettingsPropertySetInfo = base.ApplicationProxy.SetPropertySet(new SPSubscriptionSettingsPropertySet(base.Id, this.m_typeId, base.Version, xmlData), base.IsFundamentalSiteMissing);
			}
			base.Version = spsubscriptionSettingsPropertySetInfo.Version;
			this.AddPropertyUsageLog(base.SiteSubscriptionId, base.Id.ToString(), "", (xmlData == null) ? "" : xmlData, TenantStorePropertyOperationType.Update, TenantPropertyOperationTargetStore.SubSettingsDB);
			IL_02A2:
			SPSiteSubscriptionSharingSettings.ClearCache(base.SiteSubscriptionId);
		}

		// Token: 0x06013B4D RID: 80717 RVA: 0x007A3778 File Offset: 0x007A1978
		protected override void RemoveObject()
		{
			if (base.UseTenantStore)
			{
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(base.SiteSubscriptionId, false))
				{
					string propertyNameFromPropertySetIdTypeIdVersion = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, this.m_typeId, SPTenantStore.DefaultVersion);
					sptenantStore.RemoveProperty(propertyNameFromPropertySetIdTypeIdVersion);
				}
				if (!base.BypassSubscriptionSettingsServiceOnWrite)
				{
					SPSubscriptionSettingsPropertySetResult subscriptionPropertySet = base.ApplicationProxy.GetSubscriptionPropertySet(base.SiteSubscriptionId, this.m_typeId, true);
					if (subscriptionPropertySet != null && subscriptionPropertySet.Exists)
					{
						base.ApplicationProxy.DeletePropertySet(subscriptionPropertySet.PropertySetId, this.m_typeId, subscriptionPropertySet.Version, true);
						this.AddPropertyUsageLog(base.SiteSubscriptionId, subscriptionPropertySet.PropertySetId.ToString(), (subscriptionPropertySet.Xml == null) ? "" : subscriptionPropertySet.Xml, "", TenantStorePropertyOperationType.Delete, TenantPropertyOperationTargetStore.SubSettingsDBDualWrite);
					}
				}
			}
			else
			{
				base.ApplicationProxy.DeletePropertySet(base.Id, this.m_typeId, base.Version, base.IsFundamentalSiteMissing);
				this.AddPropertyUsageLog(base.SiteSubscriptionId, base.Id.ToString(), "", "", TenantStorePropertyOperationType.Delete, TenantPropertyOperationTargetStore.SubSettingsDB);
			}
			SPSiteSubscriptionSharingSettings.ClearCache(base.SiteSubscriptionId);
		}

		// Token: 0x06013B4E RID: 80718 RVA: 0x007A38C4 File Offset: 0x007A1AC4
		internal static string XmlFromProperties(Dictionary<string, object> entries)
		{
			return SPSiteSubscriptionPropertyCollection.XmlFromProperties(entries, false);
		}

		// Token: 0x06013B4F RID: 80719 RVA: 0x007A38D0 File Offset: 0x007A1AD0
		internal static string XmlFromProperties(Dictionary<string, object> entries, bool includeNamespace)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				SPKeyValuePairSerializer.Serialize(xmlTextWriter, entries, includeNamespace);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06013B50 RID: 80720 RVA: 0x007A391C File Offset: 0x007A1B1C
		internal static Dictionary<string, object> PropertiesFromXml(string xmlData)
		{
			return SPSiteSubscriptionPropertyCollection.PropertiesFromXml(xmlData, false);
		}

		// Token: 0x06013B51 RID: 80721 RVA: 0x007A3928 File Offset: 0x007A1B28
		internal static Dictionary<string, object> PropertiesFromXml(string xmlData, bool validateXml)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			if (validateXml)
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\XML\\SPKeyValuePairs.xsd", 15);
				xmlReaderSettings.Schemas.Add(null, versionedGenericSetupPath);
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.ValidationFlags = XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints;
				xmlReaderSettings.ValidationEventHandler += SPSiteSubscriptionPropertyCollection.SchemaValidationHandler;
			}
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(xmlData), xmlReaderSettings))
			{
				foreach (KeyValuePair<string, object> keyValuePair in SPKeyValuePairSerializer.Deserialize(xmlReader))
				{
					object value = keyValuePair.Value;
					if (value == null)
					{
						dictionary.Add(keyValuePair.Key, value);
					}
					else
					{
						Type type = value.GetType();
						if (type == typeof(string))
						{
							dictionary.Add(keyValuePair.Key, (string)value);
						}
						else if (type == typeof(int))
						{
							dictionary.Add(keyValuePair.Key, (int)value);
						}
						else if (type == typeof(long))
						{
							dictionary.Add(keyValuePair.Key, (long)value);
						}
						else if (type == typeof(bool))
						{
							dictionary.Add(keyValuePair.Key, (bool)value);
						}
						else if (type == typeof(Guid))
						{
							dictionary.Add(keyValuePair.Key, (Guid)value);
						}
						else
						{
							if (!(type == typeof(DateTime)))
							{
								throw new NotSupportedException(SPResource.GetString("UnsupportedDataTypeException", new object[] { type }));
							}
							dictionary.Add(keyValuePair.Key, (DateTime)value);
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06013B52 RID: 80722 RVA: 0x007A3B6C File Offset: 0x007A1D6C
		private static void SchemaValidationHandler(object sender, ValidationEventArgs args)
		{
			throw new SPException(SPResource.GetString("ImportSiteSubscriptionSettingsValidationError", new object[] { args.Message }));
		}

		// Token: 0x06013B53 RID: 80723 RVA: 0x007A3B9C File Offset: 0x007A1D9C
		private static void ValidateValue(string value)
		{
			if (value != null && (long)value.Length > (long)((ulong)SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Value cannot be longger than {0}.", new object[] { SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength }));
			}
		}

		// Token: 0x0400CDDF RID: 52703
		private Guid m_typeId;

		// Token: 0x0400CDE0 RID: 52704
		private Dictionary<string, object> m_Entries;

		// Token: 0x0400CDE1 RID: 52705
		private string m_UserAccountDirectoryPathLoaded;
	}
}
