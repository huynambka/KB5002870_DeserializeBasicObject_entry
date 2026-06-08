using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.IO;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DCB RID: 7627
	internal class SPSidMapping
	{
		// Token: 0x06012DAE RID: 77230 RVA: 0x0073F8F0 File Offset: 0x0073DAF0
		public int WriteSidMapping(SecurityIdentifier source, Guid target, Guid subscriptionId)
		{
			Collection<SidMapData> collection = new Collection<SidMapData>();
			SidMapData sidMapData = new SidMapData(source, target, subscriptionId);
			collection.Add(sidMapData);
			return this.WriteSidMappings(collection);
		}

		// Token: 0x06012DAF RID: 77231 RVA: 0x0073F91C File Offset: 0x0073DB1C
		public int WriteSidMappings(ICollection<SidMapData> mappingData)
		{
			if (mappingData == null)
			{
				ULS.SendTraceTag(20754513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in parameter mappingData.");
				throw new ArgumentNullException("mappingData");
			}
			int num = 0;
			ULS.SendTraceTag(20754514U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Checking funSite of {0} mappings.", new object[] { mappingData.Count });
			Dictionary<Guid, Collection<SidMapData>> dictionary = new Dictionary<Guid, Collection<SidMapData>>();
			foreach (SidMapData sidMapData in mappingData)
			{
				if (!dictionary.ContainsKey(sidMapData.subscriptionId))
				{
					dictionary.Add(sidMapData.subscriptionId, new Collection<SidMapData>());
				}
				dictionary[sidMapData.subscriptionId].Add(sidMapData);
			}
			ULS.SendTraceTag(20754515U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Checking state of {0} sites before attempting write.", new object[] { dictionary.Keys.Count });
			foreach (Guid guid in dictionary.Keys)
			{
				using (SPSite funSite = this.GetFunSite(guid))
				{
					if (funSite.ReadOnly)
					{
						ULS.SendTraceTag(20754516U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site {0} in subsciption {1} is in readonly mode.", new object[]
						{
							funSite.Url,
							guid.ToString()
						});
						throw new InvalidOperationException();
					}
				}
			}
			ULS.SendTraceTag(20754517U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding sid mappings to {0} subscriptions.", new object[] { dictionary.Keys.Count });
			foreach (Guid guid2 in dictionary.Keys)
			{
				HashSet<string> hashSet = new HashSet<string>();
				Guid guid3 = this.m_subscriptionToFunSite[guid2];
				SPStoredProceduresContent.tvpArrayOfSidMappings tvpArrayOfSidMappings;
				SqlCommand sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out tvpArrayOfSidMappings);
				ULS.SendTraceTag(20754518U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding {0} source sid mappings to subscription {1}.", new object[]
				{
					dictionary[guid2].Count,
					guid2.ToString()
				});
				try
				{
					int num2 = 0;
					foreach (SidMapData sidMapData2 in dictionary[guid2])
					{
						if (!hashSet.Add(sidMapData2.source.ToString()))
						{
							ULS.SendTraceTag(22288529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping duplicate source SID to object ID mapping. Source SID: '{0}'.", new object[] { sidMapData2.source.ToString() });
						}
						else
						{
							num2++;
							tvpArrayOfSidMappings.Add(guid3, sidMapData2.source.ToString(), sidMapData2.target.ToString());
							if (10000 < num2)
							{
								ULS.SendTraceTag(20754519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running batched data query for subscription {0}.", new object[] { guid2.ToString() });
								num += this.ExecuteSiteCmd(guid2, sqlCommand);
								sqlCommand.Dispose();
								sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out tvpArrayOfSidMappings);
								num2 = 0;
							}
						}
					}
					if (0 < num2)
					{
						ULS.SendTraceTag(20754520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running remaining batched data query for {0}.", new object[] { guid2.ToString() });
						num += this.ExecuteSiteCmd(guid2, sqlCommand);
					}
				}
				finally
				{
					sqlCommand.Dispose();
				}
				sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out tvpArrayOfSidMappings);
				ULS.SendTraceTag(20754521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Adding {0} target sid mappings to subscription {1}.", new object[]
				{
					dictionary[guid2].Count,
					guid2.ToString()
				});
				try
				{
					int num3 = 0;
					foreach (SidMapData sidMapData3 in dictionary[guid2])
					{
						if (!(null == sidMapData3.targetSID))
						{
							if (!hashSet.Add(sidMapData3.targetSID.ToString()))
							{
								ULS.SendTraceTag(22288530U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping duplicate target SID to object ID mapping. Source SID: '{0}'.", new object[] { sidMapData3.targetSID.ToString() });
							}
							else
							{
								num3++;
								tvpArrayOfSidMappings.Add(guid3, sidMapData3.targetSID.ToString(), sidMapData3.target.ToString());
								if (10000 < num3)
								{
									ULS.SendTraceTag(20754522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running batched data query for subscription {0}.", new object[] { guid2.ToString() });
									num += this.ExecuteSiteCmd(guid2, sqlCommand);
									sqlCommand.Dispose();
									sqlCommand = SPStoredProceduresContent.proc_SetSidMapping(out tvpArrayOfSidMappings);
									num3 = 0;
								}
							}
						}
					}
					if (0 < num3)
					{
						ULS.SendTraceTag(20754523U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Running remaining batched data query for {0}.", new object[] { guid2.ToString() });
						num += this.ExecuteSiteCmd(guid2, sqlCommand);
					}
				}
				finally
				{
					sqlCommand.Dispose();
				}
			}
			return num;
		}

		// Token: 0x06012DB0 RID: 77232 RVA: 0x0073FF68 File Offset: 0x0073E168
		private int ExecuteSiteCmd(Guid subscriptionId, SqlCommand cmd)
		{
			int num = 0;
			using (SPSite funSite = this.GetFunSite(subscriptionId))
			{
				if (funSite.ReadOnly)
				{
					ULS.SendTraceTag(20754524U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Site {0} in subsciption {1} is in readonly mode.", new object[]
					{
						funSite.Url,
						subscriptionId.ToString()
					});
					throw new InvalidOperationException();
				}
				num = funSite.ContentDatabase.SqlSession.ExecuteNonQuery(cmd);
			}
			return num;
		}

		// Token: 0x06012DB1 RID: 77233 RVA: 0x0073FFF4 File Offset: 0x0073E1F4
		public bool ReadSidMapping(SecurityIdentifier source, Guid subscriptionId, out Guid target)
		{
			if (null == source)
			{
				ULS.SendTraceTag(20754525U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in source SecurityIdentifier.");
				throw new ArgumentNullException("source");
			}
			if (Guid.Empty == subscriptionId)
			{
				ULS.SendTraceTag(20754526U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty subscription ID.");
				throw new ArgumentException(null, "subscriptionId");
			}
			bool flag = false;
			target = Guid.Empty;
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				using (SPSite funSite = this.GetFunSite(subscriptionId))
				{
					SPContentDatabase contentDatabase = funSite.ContentDatabase;
					using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetSidMapping(new Guid?(funSite.ID), source.ToString()))
					{
						using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.Read())
							{
								string text = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
								target = new Guid(text);
								flag = true;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06012DB2 RID: 77234 RVA: 0x00740140 File Offset: 0x0073E340
		public bool ReadSidMapping(SecurityIdentifier source, Guid subscriptionId, out SecurityIdentifier target)
		{
			if (null == source)
			{
				ULS.SendTraceTag(20754527U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in source SecurityIdentifier.");
				throw new ArgumentNullException("source");
			}
			if (Guid.Empty == subscriptionId)
			{
				ULS.SendTraceTag(20754528U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty subscription ID.");
				throw new ArgumentException(null, "subscriptionId");
			}
			bool flag = false;
			target = null;
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				using (SPSite funSite = this.GetFunSite(subscriptionId))
				{
					SPContentDatabase contentDatabase = funSite.ContentDatabase;
					using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_GetMostRecentSid(new Guid?(funSite.ID), source.ToString()))
					{
						using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.Read())
							{
								string text = (sqlDataReader.IsDBNull(0) ? null : sqlDataReader.GetString(0));
								target = new SecurityIdentifier(text);
								flag = true;
							}
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06012DB3 RID: 77235 RVA: 0x00740280 File Offset: 0x0073E480
		private SPSite GetFunSite(Guid subscriptionId)
		{
			Guid guid = Guid.Empty;
			if (this.m_subscriptionToFunSite.ContainsKey(subscriptionId))
			{
				guid = this.m_subscriptionToFunSite[subscriptionId];
			}
			else
			{
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(subscriptionId, true))
				{
					if (sptenantStore == null)
					{
						ULS.SendTraceTag(20754529U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to load tenant store for {0}.", new object[] { subscriptionId.ToString() });
						throw new ArgumentException(null, "subscriptionId");
					}
					guid = sptenantStore.SiteId;
					if (Guid.Empty == guid)
					{
						ULS.SendTraceTag(20754530U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to get fun site for {0}.", new object[] { subscriptionId.ToString() });
						throw new ArgumentException(null, "subscriptionId");
					}
					this.m_subscriptionToFunSite.Add(subscriptionId, guid);
				}
			}
			SPSite spsite = null;
			try
			{
				spsite = new SPSite(guid, SPUserToken.SystemAccount);
				SPSite.BitField flags = spsite.Flags;
				ULS.SendTraceTag(20754531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Got property from site {0}. No need to invalidate.", new object[] { guid.ToString() });
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(20754560U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "FileNotFoundException getting property from site {0}. Invalidating site cache.", new object[] { guid.ToString() });
				SPSite.InvalidateCacheEntry(new Uri(spsite.Url), spsite.ID);
				spsite.Dispose();
				spsite = new SPSite(guid, SPUserToken.SystemAccount);
			}
			return spsite;
		}

		// Token: 0x0400C5E8 RID: 50664
		private readonly Dictionary<Guid, Guid> m_subscriptionToFunSite = new Dictionary<Guid, Guid>();
	}
}
