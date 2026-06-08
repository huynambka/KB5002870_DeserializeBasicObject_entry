using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPLicenseRenewalJobDefinition : SPFirstAvailableServiceJobDefinition
{
	internal const string DefaultName = "job-spapp-licenserenewal";

	internal const string DefaultJobSchedule = "hourly between 0 and 59";

	private const int RenewalSucessfulCode = 0;

	private const int LicenseForRenewalAlreadyDeleted = -5;

	private const int SubsequentRenewalTimerJobFailuresBeforeAlert = 5;

	[Persisted]
	private SPLicenseRenewalTimerJobPersistedInformation jobPersistedInformation;

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "SPEntitlementRenewalJobTitle");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "SPEntitlementRenewalJobDescription");

	internal SPLicenseRenewalTimerJobPersistedInformation JobPersistedInformation => jobPersistedInformation;

	public SPLicenseRenewalJobDefinition()
	{
	}

	internal SPLicenseRenewalJobDefinition(string name, SPService parentService)
		: base(name, parentService)
	{
		jobPersistedInformation = new SPLicenseRenewalTimerJobPersistedInformation(SPFarm.Local.TimerService);
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			try
			{
				SPMarketplaceSettings.CheckMarketplaceConnection();
			}
			catch (SPException)
			{
				ULS.SendTraceTag(2462731u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Public SharePoint Store is currently turned off. Renewal of existing licenses is suspended until the SharePoint Store is activated.");
				JobPersistedInformation.NumberOfSubsequentJobFailures = 0;
				JobPersistedInformation.Update();
				return;
			}
			Guid guid = Guid.NewGuid();
			string text = string.Format(CultureInfo.InvariantCulture, "<License Renewal Timer Job Run ID {0}> ", new object[1] { guid });
			ULS.SendTraceTag(1414098u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} has started execution", new object[2] { "job-spapp-licenserenewal", guid }));
			SPAppLicenseCollection sPAppLicenseCollection = null;
			int renewalServiceSubsequentFailureCount = 0;
			bool renewalServiceHasSucceededOnce = false;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			List<LicenseStore> list = new List<LicenseStore>();
			foreach (AppManagementServiceApplication application in ((AppManagementService)base.Parent).Applications)
			{
				LicenseStore item = new LicenseStore(application);
				list.Add(item);
			}
			if (SPGlobal.IsSPO && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementMinDbAppLicensingTimerJob))
			{
				ULS.SendTraceTag(6386113u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is about to add content databases for processing.", new object[2] { "job-spapp-licenserenewal", guid }));
				foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
				{
					ULS.SendTraceTag(6386114u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} will now process webappliation {2}.", new object[3] { "job-spapp-licenserenewal", guid, webApplication.Id }));
					foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
					{
						ULS.SendTraceTag(6386115u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} will now process content database {2} in web application {3}.", "job-spapp-licenserenewal", guid, contentDatabase.Name, webApplication.Name));
						LicenseStore item2 = new LicenseStore(contentDatabase);
						list.Add(item2);
					}
				}
			}
			foreach (LicenseStore item3 in list)
			{
				ULS.SendTraceTag(1414099u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {2} began operating on the app management service application or content database {1}", new object[3] { "job-spapp-licenserenewal", item3.DisplayName, guid }));
				Guid guid2 = Guid.Empty;
				Guid guid3 = Guid.Empty;
				Guid guid4 = Guid.Empty;
				Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
				int num = 0;
				bool flag5 = false;
				while (!flag5)
				{
					Guid value;
					Guid mappingsTicket;
					try
					{
						Guid startingLicenseId = guid4;
						Guid startingProductId = guid3;
						sPAppLicenseCollection = item3.AcquireEntitlementsForRenewal(guid2, startingProductId, startingLicenseId, JobPersistedInformation.MappingsTickets.TryGetValue(item3.Id, out value) ? value : Guid.Empty, out mappingsTicket);
						JobPersistedInformation.MappingsTickets[item3.Id] = mappingsTicket;
					}
					catch (Exception ex2)
					{
						if (MarketplaceUtilities.IsCriticalException(ex2))
						{
							try
							{
								MarkJobFailureForTelemetry(guid, doesRequireOmexAttention: false);
							}
							finally
							{
								throw ex2;
							}
						}
						ULS.SendTraceTag(1414100u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "An error has occured while trying to fetch licenses from the service database or content database bound to {0}: {1}. Skipping this service application or content database for automatic license renewal", new object[2]
						{
							item3.DisplayName,
							ex2.ToString()
						}));
						MarkJobFailureForTelemetry(guid, doesRequireOmexAttention: false);
						throw;
					}
					if (sPAppLicenseCollection.Count() == 0)
					{
						if (guid2 == Guid.Empty && guid3 == Guid.Empty && guid4 == Guid.Empty)
						{
							ULS.SendTraceTag(1414101u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The service database or content database bound to {0} have no licenses to renew", new object[1] { item3.DisplayName }));
						}
						else
						{
							ULS.SendTraceTag(1414102u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "License renewal is completed for the service database or content database bound to {0}", new object[1] { item3.DisplayName }));
						}
						break;
					}
					flag5 = sPAppLicenseCollection.Count() < 1000;
					num++;
					ULS.SendTraceTag(1622624u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "Batch number {0} is fetched from the service database or content database, including {1} licenses to be renewed", new object[2] { num, sPAppLicenseCollection.Count }));
					ULS.SendTraceTag(1622625u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses in this batch along with the associated XML token: "));
					foreach (SPAppLicense item4 in sPAppLicenseCollection)
					{
						ULS.SendTraceTag(1622626u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "License Renewing: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}; Token: {3}", item4.ProductId, item4.DeploymentId, item4.PurchaserIdentity, item4.RawXMLLicenseToken));
					}
					Guid licenseId = sPAppLicenseCollection.Last().LicenseId;
					Guid tenantId = sPAppLicenseCollection.Last().TenantId;
					Guid productId = sPAppLicenseCollection.Last().ProductId;
					List<SPAppLicense> renewedEntitlements = null;
					List<SPAppLicenseKey> entitlementsToBeDeleted = null;
					List<SPAppLicenseKey> entitlementsToBePreserved = null;
					List<SPAppLicenseKey> entitlementsToBeRetried = null;
					bool flag6 = false;
					try
					{
						OfficeProxy.RenewEntitlements(sPAppLicenseCollection, out renewedEntitlements, out entitlementsToBeDeleted, out entitlementsToBePreserved, out entitlementsToBeRetried, text, ref renewalServiceSubsequentFailureCount, ref renewalServiceHasSucceededOnce);
					}
					catch (EntitlementRenewalJobException)
					{
						flag6 = true;
					}
					catch (Exception ex4)
					{
						if (MarketplaceUtilities.IsCriticalException(ex4))
						{
							try
							{
								MarkJobFailureForTelemetry(guid, doesRequireOmexAttention: false);
							}
							finally
							{
								throw ex4;
							}
						}
						ULS.SendTraceTag(2462732u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "An error has occured while trying to get the licenses renewed by the SharePoint Store: {0}", new object[1] { ex4.ToString() }));
						MarkJobFailureForTelemetry(guid, doesRequireOmexAttention: true);
						throw;
					}
					if (flag6 || (sPAppLicenseCollection.Count + (num - 1) * 1000 <= 400 && !renewalServiceHasSucceededOnce))
					{
						ULS.SendTraceTag(1710166u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "Office Marketplace renewal web service failed to respond successfully " + (flag6 ? (5 + " consecutive times. ") : "for all trials. ") + "The timer job {0} with run ID {1} will fail after when done with processing this batch with batch number {2}.", new object[3] { "job-spapp-licenserenewal", guid, num }));
						flag = true;
						flag2 = true;
						if (renewedEntitlements == null)
						{
							renewedEntitlements = new List<SPAppLicense>();
							entitlementsToBeDeleted = new List<SPAppLicenseKey>();
							entitlementsToBePreserved = new List<SPAppLicenseKey>();
							entitlementsToBeRetried = new List<SPAppLicenseKey>();
						}
					}
					CompileEntitlementRenewalResults(sPAppLicenseCollection, ref renewedEntitlements, ref entitlementsToBeDeleted, ref entitlementsToBePreserved, ref entitlementsToBeRetried, text);
					dictionary = new Dictionary<Guid, Guid>();
					foreach (SPAppLicense item5 in sPAppLicenseCollection)
					{
						dictionary[item5.DeploymentId] = item5.TenantId;
					}
					IEnumerable<KeyValuePair<SPAppLicenseKey, int>> source;
					try
					{
						ULS.SendTraceTag(6296027u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "Bulk import license is being called for batch number {0}", num);
						foreach (SPAppLicense item6 in renewedEntitlements)
						{
							ULS.SendTraceTag(6296028u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Renew: License ID: {0}, Asset ID: {1}, Product ID: {2}, Deployment ID: {3}, Purchaser ID: {4}, Tenant ID: {5}", item6.LicenseId, item6.AssetId, item6.ProductId, item6.DeploymentId, item6.PurchaserIdentity, item6.TenantId);
						}
						foreach (SPAppLicenseKey item7 in entitlementsToBeDeleted)
						{
							ULS.SendTraceTag(6296029u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Delete: Product ID: {0}, Deployment ID: {1}, Purchaser ID: {2}", item7.productId, item7.deploymentId, item7.purchaserId);
						}
						foreach (SPAppLicenseKey item8 in entitlementsToBePreserved)
						{
							ULS.SendTraceTag(6296030u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Preserve: Product ID: {0}, Deployment ID: {1}, Purchaser ID: {2}", item8.productId, item8.deploymentId, item8.purchaserId);
						}
						foreach (SPAppLicenseKey item9 in entitlementsToBeRetried)
						{
							ULS.SendTraceTag(6296031u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Retry: Product ID: {0}, Deployment ID: {1}, Purchaser ID: {2}", item9.productId, item9.deploymentId, item9.purchaserId);
						}
						source = item3.BulkImportLicense(renewedEntitlements, entitlementsToBeDeleted, entitlementsToBePreserved, entitlementsToBeRetried, dictionary, guid2, guid3, tenantId, productId, JobPersistedInformation.MappingsTickets.TryGetValue(item3.Id, out value) ? value : Guid.Empty, out mappingsTicket);
						JobPersistedInformation.MappingsTickets[item3.Id] = mappingsTicket;
					}
					catch (Exception ex5)
					{
						if (MarketplaceUtilities.IsCriticalException(ex5))
						{
							try
							{
								MarkJobFailureForTelemetry(guid, doesRequireOmexAttention: false);
							}
							finally
							{
								throw ex5;
							}
						}
						ULS.SendTraceTag(1622666u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense() for the batch number {0} has failed: {1}", new object[2]
						{
							num,
							ex5.ToString()
						}));
						guid4 = licenseId;
						guid3 = productId;
						guid2 = tenantId;
						flag3 = true;
						continue;
					}
					flag4 = true;
					IEnumerable<SPAppLicenseKey> enumerable = from result in source
						where result.Value != 0
						select result.Key;
					IEnumerable<SPAppLicenseKey> enumerable2 = from result in source
						where result.Value == -5
						select result.Key;
					IEnumerable<SPAppLicenseKey> enumerable3 = enumerable.Except(enumerable2);
					if (enumerable.Count() > 0)
					{
						renewedEntitlements = new List<SPAppLicense>();
						entitlementsToBeDeleted = new List<SPAppLicenseKey>();
						entitlementsToBePreserved = new List<SPAppLicenseKey>();
						entitlementsToBeRetried = new List<SPAppLicenseKey>(enumerable3);
						ULS.SendTraceTag(1622667u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "Some of the licenses to be renewed could not be renewed successfully. They will be marked as 'to be retried' and sent back to the database, except those who are missing altogether from the database.");
						ULS.SendTraceTag(1622668u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that failed to be renewed: ");
						foreach (SPAppLicenseKey item10 in enumerable)
						{
							ULS.SendTraceTag(1622669u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense - Failed To Renew: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[3] { item10.productId, item10.deploymentId, item10.purchaserId }));
						}
						if (enumerable2.Count() > 0)
						{
							ULS.SendTraceTag(1946628u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that are missing altogether from the licensing DB (deletion of the licenses from Manage App License UI in the middle of renewal process is a possible cause): ");
							foreach (SPAppLicenseKey item11 in enumerable2)
							{
								ULS.SendTraceTag(1946629u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense - Failed To Renew Due To Missing License: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[3] { item11.productId, item11.deploymentId, item11.purchaserId }));
							}
						}
						if (entitlementsToBeRetried.Count() > 0)
						{
							ULS.SendTraceTag(1946630u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that will be retried to be renewed: ");
							foreach (SPAppLicenseKey item12 in enumerable3)
							{
								ULS.SendTraceTag(1946631u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense - Failed To Renew And Will Retry: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[3] { item12.productId, item12.deploymentId, item12.purchaserId }));
							}
							try
							{
								item3.BulkImportLicense(renewedEntitlements, entitlementsToBeDeleted, entitlementsToBePreserved, entitlementsToBeRetried, dictionary, guid2, guid3, tenantId, productId, JobPersistedInformation.MappingsTickets.TryGetValue(item3.Id, out value) ? value : Guid.Empty, out mappingsTicket);
								JobPersistedInformation.MappingsTickets[item3.Id] = mappingsTicket;
							}
							catch (Exception ex6)
							{
								if (MarketplaceUtilities.IsCriticalException(ex6))
								{
									throw;
								}
								ULS.SendTraceTag(1622670u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "Second BulkImportLicense() for the unsuccessful renewals has failed: {0}", new object[1] { ex6.ToString() }));
								guid4 = licenseId;
								guid3 = productId;
								guid2 = tenantId;
								continue;
							}
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(1710167u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is going to sleep, hence not proceeding onto the next batch.", new object[2] { "job-spapp-licenserenewal", guid }));
						break;
					}
					guid4 = licenseId;
					guid3 = productId;
					guid2 = tenantId;
				}
				if (flag)
				{
					ULS.SendTraceTag(1710168u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is going to sleep, hence not proceeding onto the next app management service application.", new object[2] { "job-spapp-licenserenewal", guid }));
					break;
				}
				ULS.SendTraceTag(1414103u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is proceeding onto the next app management service application", new object[2] { "job-spapp-licenserenewal", guid }));
			}
			if (flag || flag3)
			{
				ULS.SendTraceTag(1414104u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} has failed.", new object[2] { "job-spapp-licenserenewal", guid }));
				MarkJobFailureForTelemetry(guid, flag && flag2);
				throw new EntitlementRenewalJobException(string.Format(CultureInfo.InvariantCulture, "The timer job {0} with run ID {1} has failed.", new object[2] { "job-spapp-licenserenewal", guid }));
			}
			ULS.SendTraceTag(1710169u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} has finished execution successfully.", new object[2] { "job-spapp-licenserenewal", guid }));
			if (flag4)
			{
				JobPersistedInformation.NumberOfSubsequentJobFailures = 0;
			}
		}
		finally
		{
			JobPersistedInformation.Update();
		}
	}

	public override void Delete()
	{
		base.Delete();
		if (jobPersistedInformation != null)
		{
			jobPersistedInformation.Delete();
		}
	}

	public override void Update()
	{
		if (jobPersistedInformation != null)
		{
			jobPersistedInformation.Update();
		}
		base.Update();
	}

	private void MarkJobFailureForTelemetry(Guid jobRunId, bool doesRequireOmexAttention)
	{
		if (++JobPersistedInformation.NumberOfSubsequentJobFailures >= 5)
		{
			string text = null;
			text = ((!doesRequireOmexAttention) ? "This failure requires on-call engineer attention from SharePoint team" : "This failure requires on-call engineer attention from both SharePoint and SharePoint Store teams");
			ULSEvent.eventWSS_LicenseRenewalTimerJobExecutionFailed.Send(typeof(SPLicenseRenewalJobDefinition).FullName, JobPersistedInformation.NumberOfSubsequentJobFailures.ToString(CultureInfo.InvariantCulture), jobRunId.ToString(), text);
			JobPersistedInformation.NumberOfSubsequentJobFailures = 0;
		}
	}

	private static void CompileEntitlementRenewalResults(SPAppLicenseCollection entitlements, ref List<SPAppLicense> renewedEntitlements, ref List<SPAppLicenseKey> entitlementsToBeDeleted, ref List<SPAppLicenseKey> entitlementsToBePreserved, ref List<SPAppLicenseKey> entitlementsToBeRetried, string jobRunIdLogPrefix)
	{
		HashSet<SPAppLicenseKey> acquiredActionableResults = new HashSet<SPAppLicenseKey>();
		HashSet<SPAppLicenseKey> duplicateResults = new HashSet<SPAppLicenseKey>();
		List<IEnumerable<SPAppLicenseKey>> list = new List<IEnumerable<SPAppLicenseKey>>();
		list.Add(renewedEntitlements.Select((SPAppLicense lic) => lic.UniqueKey));
		list.Add(entitlementsToBeDeleted);
		list.Add(entitlementsToBePreserved);
		foreach (IEnumerable<SPAppLicenseKey> item in list)
		{
			foreach (SPAppLicenseKey item2 in item)
			{
				if (acquiredActionableResults.Contains(item2))
				{
					ULS.SendTraceTag(1622671u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The license token with the (Product ID, Deployment ID, Purchaser ID) = ({0}, {1}, {2}) appeared at least twice in the Office Marketplace renewal web service response, possibly with different status codes", new object[3] { item2.productId, item2.deploymentId, item2.purchaserId }));
					duplicateResults.Add(item2);
				}
				else
				{
					acquiredActionableResults.Add(item2);
				}
			}
		}
		foreach (SPAppLicenseKey item3 in entitlementsToBeRetried)
		{
			if (acquiredActionableResults.Contains(item3))
			{
				ULS.SendTraceTag(1622672u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The license token with the (Product ID, Deployment ID, Purchaser ID) = ({0}, {1}, {2}) appeared at least twice in the Office Marketplace renewal web service response, at least once with a status code triggering retry and at least once with a status code triggering some other action.", new object[3] { item3.productId, item3.deploymentId, item3.purchaserId }));
				duplicateResults.Add(item3);
			}
		}
		if (duplicateResults.Count > 0)
		{
			ULS.SendTraceTag(1622673u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "There were at least one duplicate result in the responses returned by Office Marketplace renewal web service, filtering out such values...");
		}
		renewedEntitlements = new List<SPAppLicense>(renewedEntitlements.Where((SPAppLicense lic) => !duplicateResults.Contains(lic.UniqueKey)));
		entitlementsToBeDeleted = new List<SPAppLicenseKey>(entitlementsToBeDeleted.Where((SPAppLicenseKey lic) => !duplicateResults.Contains(lic)));
		entitlementsToBePreserved = new List<SPAppLicenseKey>(entitlementsToBePreserved.Where((SPAppLicenseKey lic) => !duplicateResults.Contains(lic)));
		acquiredActionableResults.ExceptWith(duplicateResults);
		entitlementsToBeRetried = new List<SPAppLicenseKey>(from lic in entitlements
			where !acquiredActionableResults.Contains(lic.UniqueKey)
			select lic.UniqueKey);
		acquiredActionableResults.ExceptWith(entitlements.Select((SPAppLicense lic) => lic.UniqueKey));
		if (acquiredActionableResults.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(1414105u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "Some results returned by Office batch license renewal web service were not requested to be processed.");
		ULS.SendTraceTag(1622674u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that were not requested for renewal but returned by the Office Marketplace renewal web service nevertheless: ");
		foreach (SPAppLicenseKey item4 in acquiredActionableResults)
		{
			ULS.SendTraceTag(1622675u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office Marketplace Renewal Web Service Returned License Not Requested: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[3] { item4.productId, item4.deploymentId, item4.purchaserId }));
		}
	}
}
