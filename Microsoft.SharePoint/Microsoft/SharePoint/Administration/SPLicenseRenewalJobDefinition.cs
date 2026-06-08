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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200092A RID: 2346
	internal sealed class SPLicenseRenewalJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x0600618E RID: 24974 RVA: 0x002E014D File Offset: 0x002DE34D
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPEntitlementRenewalJobTitle", new object[0]);
			}
		}

		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x0600618F RID: 24975 RVA: 0x002E0164 File Offset: 0x002DE364
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "SPEntitlementRenewalJobDescription", new object[0]);
			}
		}

		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x06006190 RID: 24976 RVA: 0x002E017B File Offset: 0x002DE37B
		internal SPLicenseRenewalTimerJobPersistedInformation JobPersistedInformation
		{
			get
			{
				return this.jobPersistedInformation;
			}
		}

		// Token: 0x06006191 RID: 24977 RVA: 0x002E0183 File Offset: 0x002DE383
		public SPLicenseRenewalJobDefinition()
		{
		}

		// Token: 0x06006192 RID: 24978 RVA: 0x002E018B File Offset: 0x002DE38B
		internal SPLicenseRenewalJobDefinition(string name, SPService parentService)
			: base(name, parentService)
		{
			this.jobPersistedInformation = new SPLicenseRenewalTimerJobPersistedInformation(SPFarm.Local.TimerService);
		}

		// Token: 0x06006193 RID: 24979 RVA: 0x002E01D8 File Offset: 0x002DE3D8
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
					ULS.SendTraceTag(2462731U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Public SharePoint Store is currently turned off. Renewal of existing licenses is suspended until the SharePoint Store is activated.");
					this.JobPersistedInformation.NumberOfSubsequentJobFailures = 0;
					this.JobPersistedInformation.Update();
					return;
				}
				Guid guid = Guid.NewGuid();
				string text = string.Format(CultureInfo.InvariantCulture, "<License Renewal Timer Job Run ID {0}> ", new object[] { guid });
				ULS.SendTraceTag(1414098U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} has started execution", new object[] { "job-spapp-licenserenewal", guid }));
				SPAppLicenseCollection spappLicenseCollection = null;
				int num = 0;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				bool flag5 = false;
				List<LicenseStore> list = new List<LicenseStore>();
				foreach (SPServiceApplication spserviceApplication in ((AppManagementService)base.Parent).Applications)
				{
					AppManagementServiceApplication appManagementServiceApplication = (AppManagementServiceApplication)spserviceApplication;
					LicenseStore licenseStore = new LicenseStore(appManagementServiceApplication);
					list.Add(licenseStore);
				}
				if (SPGlobal.IsSPO && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AppManagementMinDbAppLicensingTimerJob))
				{
					ULS.SendTraceTag(6386113U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is about to add content databases for processing.", new object[] { "job-spapp-licenserenewal", guid }));
					foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
					{
						ULS.SendTraceTag(6386114U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} will now process webappliation {2}.", new object[] { "job-spapp-licenserenewal", guid, spwebApplication.Id }));
						foreach (SPContentDatabase spcontentDatabase in spwebApplication.ContentDatabases)
						{
							ULS.SendTraceTag(6386115U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} will now process content database {2} in web application {3}.", new object[] { "job-spapp-licenserenewal", guid, spcontentDatabase.Name, spwebApplication.Name }));
							LicenseStore licenseStore2 = new LicenseStore(spcontentDatabase);
							list.Add(licenseStore2);
						}
					}
				}
				foreach (LicenseStore licenseStore3 in list)
				{
					ULS.SendTraceTag(1414099U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {2} began operating on the app management service application or content database {1}", new object[] { "job-spapp-licenserenewal", licenseStore3.DisplayName, guid }));
					Guid guid2 = Guid.Empty;
					Guid guid3 = Guid.Empty;
					Guid guid4 = Guid.Empty;
					Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
					int num2 = 0;
					bool flag6 = false;
					while (!flag6)
					{
						try
						{
							LicenseStore licenseStore4 = licenseStore3;
							Guid guid5 = guid4;
							Guid guid6 = guid3;
							Guid guid7;
							Guid guid8;
							spappLicenseCollection = licenseStore4.AcquireEntitlementsForRenewal(guid2, guid6, guid5, this.JobPersistedInformation.MappingsTickets.TryGetValue(licenseStore3.Id, out guid7) ? guid7 : Guid.Empty, out guid8);
							this.JobPersistedInformation.MappingsTickets[licenseStore3.Id] = guid8;
						}
						catch (Exception ex)
						{
							if (MarketplaceUtilities.IsCriticalException(ex))
							{
								try
								{
									this.MarkJobFailureForTelemetry(guid, false);
								}
								finally
								{
									throw ex;
								}
							}
							ULS.SendTraceTag(1414100U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "An error has occured while trying to fetch licenses from the service database or content database bound to {0}: {1}. Skipping this service application or content database for automatic license renewal", new object[]
							{
								licenseStore3.DisplayName,
								ex.ToString()
							}));
							this.MarkJobFailureForTelemetry(guid, false);
							throw;
						}
						if (spappLicenseCollection.Count<SPAppLicense>() == 0)
						{
							if (guid2 == Guid.Empty && guid3 == Guid.Empty && guid4 == Guid.Empty)
							{
								ULS.SendTraceTag(1414101U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The service database or content database bound to {0} have no licenses to renew", new object[] { licenseStore3.DisplayName }));
								break;
							}
							ULS.SendTraceTag(1414102U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "License renewal is completed for the service database or content database bound to {0}", new object[] { licenseStore3.DisplayName }));
							break;
						}
						else
						{
							flag6 = spappLicenseCollection.Count<SPAppLicense>() < 1000;
							num2++;
							ULS.SendTraceTag(1622624U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "Batch number {0} is fetched from the service database or content database, including {1} licenses to be renewed", new object[] { num2, spappLicenseCollection.Count }));
							ULS.SendTraceTag(1622625U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses in this batch along with the associated XML token: ", new object[0]));
							foreach (SPAppLicense spappLicense in spappLicenseCollection)
							{
								ULS.SendTraceTag(1622626U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "License Renewing: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}; Token: {3}", new object[] { spappLicense.ProductId, spappLicense.DeploymentId, spappLicense.PurchaserIdentity, spappLicense.RawXMLLicenseToken }));
							}
							Guid licenseId = spappLicenseCollection.Last<SPAppLicense>().LicenseId;
							Guid tenantId = spappLicenseCollection.Last<SPAppLicense>().TenantId;
							Guid productId = spappLicenseCollection.Last<SPAppLicense>().ProductId;
							List<SPAppLicense> list2 = null;
							List<SPAppLicenseKey> list3 = null;
							List<SPAppLicenseKey> list4 = null;
							List<SPAppLicenseKey> list5 = null;
							bool flag7 = false;
							try
							{
								OfficeProxy.RenewEntitlements(spappLicenseCollection, out list2, out list3, out list4, out list5, text, ref num, ref flag);
							}
							catch (EntitlementRenewalJobException)
							{
								flag7 = true;
							}
							catch (Exception ex2)
							{
								if (MarketplaceUtilities.IsCriticalException(ex2))
								{
									try
									{
										this.MarkJobFailureForTelemetry(guid, false);
									}
									finally
									{
										throw ex2;
									}
								}
								ULS.SendTraceTag(2462732U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "An error has occured while trying to get the licenses renewed by the SharePoint Store: {0}", new object[] { ex2.ToString() }));
								this.MarkJobFailureForTelemetry(guid, true);
								throw;
							}
							if (flag7 || (spappLicenseCollection.Count + (num2 - 1) * 1000 <= 400 && !flag))
							{
								ULS.SendTraceTag(1710166U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "Office Marketplace renewal web service failed to respond successfully " + (flag7 ? (5 + " consecutive times. ") : "for all trials. ") + "The timer job {0} with run ID {1} will fail after when done with processing this batch with batch number {2}.", new object[] { "job-spapp-licenserenewal", guid, num2 }));
								flag2 = true;
								flag3 = true;
								if (list2 == null)
								{
									list2 = new List<SPAppLicense>();
									list3 = new List<SPAppLicenseKey>();
									list4 = new List<SPAppLicenseKey>();
									list5 = new List<SPAppLicenseKey>();
								}
							}
							SPLicenseRenewalJobDefinition.CompileEntitlementRenewalResults(spappLicenseCollection, ref list2, ref list3, ref list4, ref list5, text);
							dictionary = new Dictionary<Guid, Guid>();
							foreach (SPAppLicense spappLicense2 in spappLicenseCollection)
							{
								dictionary[spappLicense2.DeploymentId] = spappLicense2.TenantId;
							}
							IEnumerable<KeyValuePair<SPAppLicenseKey, int>> enumerable;
							try
							{
								ULS.SendTraceTag(6296027U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "Bulk import license is being called for batch number {0}", new object[] { num2 });
								foreach (SPAppLicense spappLicense3 in list2)
								{
									ULS.SendTraceTag(6296028U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Renew: License ID: {0}, Asset ID: {1}, Product ID: {2}, Deployment ID: {3}, Purchaser ID: {4}, Tenant ID: {5}", new object[] { spappLicense3.LicenseId, spappLicense3.AssetId, spappLicense3.ProductId, spappLicense3.DeploymentId, spappLicense3.PurchaserIdentity, spappLicense3.TenantId });
								}
								foreach (SPAppLicenseKey spappLicenseKey in list3)
								{
									ULS.SendTraceTag(6296029U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Delete: Product ID: {0}, Deployment ID: {1}, Purchaser ID: {2}", new object[] { spappLicenseKey.productId, spappLicenseKey.deploymentId, spappLicenseKey.purchaserId });
								}
								foreach (SPAppLicenseKey spappLicenseKey2 in list4)
								{
									ULS.SendTraceTag(6296030U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Preserve: Product ID: {0}, Deployment ID: {1}, Purchaser ID: {2}", new object[] { spappLicenseKey2.productId, spappLicenseKey2.deploymentId, spappLicenseKey2.purchaserId });
								}
								foreach (SPAppLicenseKey spappLicenseKey3 in list5)
								{
									ULS.SendTraceTag(6296031U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, text + "BulkImportLicense - Retry: Product ID: {0}, Deployment ID: {1}, Purchaser ID: {2}", new object[] { spappLicenseKey3.productId, spappLicenseKey3.deploymentId, spappLicenseKey3.purchaserId });
								}
								Guid guid7;
								Guid guid8;
								enumerable = licenseStore3.BulkImportLicense(list2, list3, list4, list5, dictionary, guid2, guid3, tenantId, productId, this.JobPersistedInformation.MappingsTickets.TryGetValue(licenseStore3.Id, out guid7) ? guid7 : Guid.Empty, out guid8);
								this.JobPersistedInformation.MappingsTickets[licenseStore3.Id] = guid8;
							}
							catch (Exception ex3)
							{
								if (MarketplaceUtilities.IsCriticalException(ex3))
								{
									try
									{
										this.MarkJobFailureForTelemetry(guid, false);
									}
									finally
									{
										throw ex3;
									}
								}
								ULS.SendTraceTag(1622666U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense() for the batch number {0} has failed: {1}", new object[]
								{
									num2,
									ex3.ToString()
								}));
								guid4 = licenseId;
								guid3 = productId;
								guid2 = tenantId;
								flag4 = true;
								continue;
							}
							flag5 = true;
							IEnumerable<SPAppLicenseKey> enumerable2 = from result in enumerable
								where result.Value != 0
								select result.Key;
							IEnumerable<SPAppLicenseKey> enumerable3 = from result in enumerable
								where result.Value == -5
								select result.Key;
							IEnumerable<SPAppLicenseKey> enumerable4 = enumerable2.Except<SPAppLicenseKey>(enumerable3);
							if (enumerable2.Count<SPAppLicenseKey>() > 0)
							{
								list2 = new List<SPAppLicense>();
								list3 = new List<SPAppLicenseKey>();
								list4 = new List<SPAppLicenseKey>();
								list5 = new List<SPAppLicenseKey>(enumerable4);
								ULS.SendTraceTag(1622667U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "Some of the licenses to be renewed could not be renewed successfully. They will be marked as 'to be retried' and sent back to the database, except those who are missing altogether from the database.");
								ULS.SendTraceTag(1622668U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that failed to be renewed: ");
								foreach (SPAppLicenseKey spappLicenseKey4 in enumerable2)
								{
									ULS.SendTraceTag(1622669U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense - Failed To Renew: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[] { spappLicenseKey4.productId, spappLicenseKey4.deploymentId, spappLicenseKey4.purchaserId }));
								}
								if (enumerable3.Count<SPAppLicenseKey>() > 0)
								{
									ULS.SendTraceTag(1946628U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that are missing altogether from the licensing DB (deletion of the licenses from Manage App License UI in the middle of renewal process is a possible cause): ");
									foreach (SPAppLicenseKey spappLicenseKey5 in enumerable3)
									{
										ULS.SendTraceTag(1946629U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense - Failed To Renew Due To Missing License: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[] { spappLicenseKey5.productId, spappLicenseKey5.deploymentId, spappLicenseKey5.purchaserId }));
									}
								}
								if (list5.Count<SPAppLicenseKey>() > 0)
								{
									ULS.SendTraceTag(1946630U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that will be retried to be renewed: ");
									foreach (SPAppLicenseKey spappLicenseKey6 in enumerable4)
									{
										ULS.SendTraceTag(1946631U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "BulkImportLicense - Failed To Renew And Will Retry: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[] { spappLicenseKey6.productId, spappLicenseKey6.deploymentId, spappLicenseKey6.purchaserId }));
									}
									try
									{
										Guid guid7;
										Guid guid8;
										licenseStore3.BulkImportLicense(list2, list3, list4, list5, dictionary, guid2, guid3, tenantId, productId, this.JobPersistedInformation.MappingsTickets.TryGetValue(licenseStore3.Id, out guid7) ? guid7 : Guid.Empty, out guid8);
										this.JobPersistedInformation.MappingsTickets[licenseStore3.Id] = guid8;
									}
									catch (Exception ex4)
									{
										if (MarketplaceUtilities.IsCriticalException(ex4))
										{
											throw;
										}
										ULS.SendTraceTag(1622670U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "Second BulkImportLicense() for the unsuccessful renewals has failed: {0}", new object[] { ex4.ToString() }));
										guid4 = licenseId;
										guid3 = productId;
										guid2 = tenantId;
										continue;
									}
								}
							}
							if (flag2)
							{
								ULS.SendTraceTag(1710167U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is going to sleep, hence not proceeding onto the next batch.", new object[] { "job-spapp-licenserenewal", guid }));
								break;
							}
							guid4 = licenseId;
							guid3 = productId;
							guid2 = tenantId;
						}
					}
					if (flag2)
					{
						ULS.SendTraceTag(1710168U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is going to sleep, hence not proceeding onto the next app management service application.", new object[] { "job-spapp-licenserenewal", guid }));
						break;
					}
					ULS.SendTraceTag(1414103U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} is proceeding onto the next app management service application", new object[] { "job-spapp-licenserenewal", guid }));
				}
				if (flag2 || flag4)
				{
					ULS.SendTraceTag(1414104U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} has failed.", new object[] { "job-spapp-licenserenewal", guid }));
					this.MarkJobFailureForTelemetry(guid, flag2 && flag3);
					throw new EntitlementRenewalJobException(string.Format(CultureInfo.InvariantCulture, "The timer job {0} with run ID {1} has failed.", new object[] { "job-spapp-licenserenewal", guid }));
				}
				ULS.SendTraceTag(1710169U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, text + "The timer job {0} with run ID {1} has finished execution successfully.", new object[] { "job-spapp-licenserenewal", guid }));
				if (flag5)
				{
					this.JobPersistedInformation.NumberOfSubsequentJobFailures = 0;
				}
			}
			finally
			{
				this.JobPersistedInformation.Update();
			}
		}

		// Token: 0x06006194 RID: 24980 RVA: 0x002E1430 File Offset: 0x002DF630
		public override void Delete()
		{
			base.Delete();
			if (this.jobPersistedInformation != null)
			{
				this.jobPersistedInformation.Delete();
			}
		}

		// Token: 0x06006195 RID: 24981 RVA: 0x002E1451 File Offset: 0x002DF651
		public override void Update()
		{
			if (this.jobPersistedInformation != null)
			{
				this.jobPersistedInformation.Update();
			}
			base.Update();
		}

		// Token: 0x06006196 RID: 24982 RVA: 0x002E1474 File Offset: 0x002DF674
		private void MarkJobFailureForTelemetry(Guid jobRunId, bool doesRequireOmexAttention)
		{
			if (++this.JobPersistedInformation.NumberOfSubsequentJobFailures >= 5)
			{
				string text;
				if (doesRequireOmexAttention)
				{
					text = "This failure requires on-call engineer attention from both SharePoint and SharePoint Store teams";
				}
				else
				{
					text = "This failure requires on-call engineer attention from SharePoint team";
				}
				ULSEvent.eventWSS_LicenseRenewalTimerJobExecutionFailed.Send(typeof(SPLicenseRenewalJobDefinition).FullName, this.JobPersistedInformation.NumberOfSubsequentJobFailures.ToString(CultureInfo.InvariantCulture), jobRunId.ToString(), text);
				this.JobPersistedInformation.NumberOfSubsequentJobFailures = 0;
			}
		}

		// Token: 0x06006197 RID: 24983 RVA: 0x002E1568 File Offset: 0x002DF768
		private static void CompileEntitlementRenewalResults(SPAppLicenseCollection entitlements, ref List<SPAppLicense> renewedEntitlements, ref List<SPAppLicenseKey> entitlementsToBeDeleted, ref List<SPAppLicenseKey> entitlementsToBePreserved, ref List<SPAppLicenseKey> entitlementsToBeRetried, string jobRunIdLogPrefix)
		{
			HashSet<SPAppLicenseKey> acquiredActionableResults = new HashSet<SPAppLicenseKey>();
			HashSet<SPAppLicenseKey> duplicateResults = new HashSet<SPAppLicenseKey>();
			List<IEnumerable<SPAppLicenseKey>> list = new List<IEnumerable<SPAppLicenseKey>>();
			list.Add(renewedEntitlements.Select<SPAppLicense, SPAppLicenseKey>((SPAppLicense lic) => lic.UniqueKey));
			list.Add(entitlementsToBeDeleted);
			list.Add(entitlementsToBePreserved);
			foreach (IEnumerable<SPAppLicenseKey> enumerable in list)
			{
				foreach (SPAppLicenseKey spappLicenseKey in enumerable)
				{
					if (acquiredActionableResults.Contains(spappLicenseKey))
					{
						ULS.SendTraceTag(1622671U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The license token with the (Product ID, Deployment ID, Purchaser ID) = ({0}, {1}, {2}) appeared at least twice in the Office Marketplace renewal web service response, possibly with different status codes", new object[] { spappLicenseKey.productId, spappLicenseKey.deploymentId, spappLicenseKey.purchaserId }));
						duplicateResults.Add(spappLicenseKey);
					}
					else
					{
						acquiredActionableResults.Add(spappLicenseKey);
					}
				}
			}
			foreach (SPAppLicenseKey spappLicenseKey2 in entitlementsToBeRetried)
			{
				if (acquiredActionableResults.Contains(spappLicenseKey2))
				{
					ULS.SendTraceTag(1622672U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The license token with the (Product ID, Deployment ID, Purchaser ID) = ({0}, {1}, {2}) appeared at least twice in the Office Marketplace renewal web service response, at least once with a status code triggering retry and at least once with a status code triggering some other action.", new object[] { spappLicenseKey2.productId, spappLicenseKey2.deploymentId, spappLicenseKey2.purchaserId }));
					duplicateResults.Add(spappLicenseKey2);
				}
			}
			if (duplicateResults.Count > 0)
			{
				ULS.SendTraceTag(1622673U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "There were at least one duplicate result in the responses returned by Office Marketplace renewal web service, filtering out such values...");
			}
			renewedEntitlements = new List<SPAppLicense>(renewedEntitlements.Where<SPAppLicense>((SPAppLicense lic) => !duplicateResults.Contains(lic.UniqueKey)));
			entitlementsToBeDeleted = new List<SPAppLicenseKey>(entitlementsToBeDeleted.Where<SPAppLicenseKey>((SPAppLicenseKey lic) => !duplicateResults.Contains(lic)));
			entitlementsToBePreserved = new List<SPAppLicenseKey>(entitlementsToBePreserved.Where<SPAppLicenseKey>((SPAppLicenseKey lic) => !duplicateResults.Contains(lic)));
			acquiredActionableResults.ExceptWith(duplicateResults);
			entitlementsToBeRetried = new List<SPAppLicenseKey>(from lic in entitlements
				where !acquiredActionableResults.Contains(lic.UniqueKey)
				select lic.UniqueKey);
			acquiredActionableResults.ExceptWith(entitlements.Select<SPAppLicense, SPAppLicenseKey>((SPAppLicense lic) => lic.UniqueKey));
			if (acquiredActionableResults.Count > 0)
			{
				ULS.SendTraceTag(1414105U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "Some results returned by Office batch license renewal web service were not requested to be processed.");
				ULS.SendTraceTag(1622674U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "The complete list of (Product ID, Deployment ID, Purchaser ID) triples of licenses that were not requested for renewal but returned by the Office Marketplace renewal web service nevertheless: ");
				foreach (SPAppLicenseKey spappLicenseKey3 in acquiredActionableResults)
				{
					ULS.SendTraceTag(1622675U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office Marketplace Renewal Web Service Returned License Not Requested: Product ID: {0} Deployment ID: {1} Purchaser ID: {2}", new object[] { spappLicenseKey3.productId, spappLicenseKey3.deploymentId, spappLicenseKey3.purchaserId }));
				}
			}
		}

		// Token: 0x04003A41 RID: 14913
		internal const string DefaultName = "job-spapp-licenserenewal";

		// Token: 0x04003A42 RID: 14914
		internal const string DefaultJobSchedule = "hourly between 0 and 59";

		// Token: 0x04003A43 RID: 14915
		private const int RenewalSucessfulCode = 0;

		// Token: 0x04003A44 RID: 14916
		private const int LicenseForRenewalAlreadyDeleted = -5;

		// Token: 0x04003A45 RID: 14917
		private const int SubsequentRenewalTimerJobFailuresBeforeAlert = 5;

		// Token: 0x04003A46 RID: 14918
		[Persisted]
		private SPLicenseRenewalTimerJobPersistedInformation jobPersistedInformation;
	}
}
