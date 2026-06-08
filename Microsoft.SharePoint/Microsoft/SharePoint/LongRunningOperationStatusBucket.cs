using System;
using System.Collections;
using System.Globalization;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001FF0 RID: 8176
	internal class LongRunningOperationStatusBucket
	{
		// Token: 0x170060E3 RID: 24803
		// (get) Token: 0x06014280 RID: 82560 RVA: 0x007CE611 File Offset: 0x007CC811
		public static TimeSpan RunTimeOut
		{
			get
			{
				return new TimeSpan(0, 2, 0);
			}
		}

		// Token: 0x170060E4 RID: 24804
		// (get) Token: 0x06014281 RID: 82561 RVA: 0x007CE61B File Offset: 0x007CC81B
		public static TimeSpan PurgeTimeOut
		{
			get
			{
				return new TimeSpan(2, 0, 0, 0);
			}
		}

		// Token: 0x06014282 RID: 82562 RVA: 0x007CE626 File Offset: 0x007CC826
		private LongRunningOperationStatusBucket()
		{
		}

		// Token: 0x06014283 RID: 82563 RVA: 0x007CE65C File Offset: 0x007CC85C
		private LongRunningOperationStatusBucket(Guid guidJobId, string strUserName, LongRunningOperationStatus stStatus, string strWaitMessage, string strStatusDescription, string strNavigateWhenDoneUrl, string strRetryNavigateUrl, int cTotalOperationsToBePerformed, int cOperationsPerformed, DateTime dtStarted, DateTime dtLastUpdated, string jobTitle)
		{
			this.m_guidJobId = guidJobId;
			this.m_strUserName = strUserName;
			this.m_stStatus = stStatus;
			this.m_strWaitMessage = strWaitMessage;
			this.m_strStatusDescription = strStatusDescription;
			this.m_strNavigateWhenDoneUrl = strNavigateWhenDoneUrl;
			this.m_strRetryNavigateUrl = strRetryNavigateUrl;
			this.m_cTotalOperationsToBePerformed = cTotalOperationsToBePerformed;
			this.m_cOperationsPerformed = cOperationsPerformed;
			this.m_dtStarted = dtStarted;
			this.m_dtLastUpdated = dtLastUpdated;
			this.m_jobTitle = jobTitle;
		}

		// Token: 0x170060E5 RID: 24805
		// (get) Token: 0x06014284 RID: 82564 RVA: 0x007CE6F9 File Offset: 0x007CC8F9
		public string Key
		{
			get
			{
				if (this.JobId != Guid.Empty)
				{
					return LongRunningOperationStatusBucket.GetKey(this.JobId);
				}
				return null;
			}
		}

		// Token: 0x170060E6 RID: 24806
		// (get) Token: 0x06014285 RID: 82565 RVA: 0x007CE71A File Offset: 0x007CC91A
		public bool IsActive
		{
			get
			{
				return this.JobId != Guid.Empty && this.Status == LongRunningOperationStatus.Running;
			}
		}

		// Token: 0x170060E7 RID: 24807
		// (get) Token: 0x06014286 RID: 82566 RVA: 0x007CE73A File Offset: 0x007CC93A
		public Guid JobId
		{
			get
			{
				return this.m_guidJobId;
			}
		}

		// Token: 0x170060E8 RID: 24808
		// (get) Token: 0x06014287 RID: 82567 RVA: 0x007CE742 File Offset: 0x007CC942
		public string UserName
		{
			get
			{
				return this.m_strUserName;
			}
		}

		// Token: 0x170060E9 RID: 24809
		// (get) Token: 0x06014288 RID: 82568 RVA: 0x007CE74A File Offset: 0x007CC94A
		// (set) Token: 0x06014289 RID: 82569 RVA: 0x007CE752 File Offset: 0x007CC952
		public LongRunningOperationStatus Status
		{
			get
			{
				return this.m_stStatus;
			}
			set
			{
				this.m_stStatus = value;
			}
		}

		// Token: 0x170060EA RID: 24810
		// (get) Token: 0x0601428A RID: 82570 RVA: 0x007CE75C File Offset: 0x007CC95C
		public string StatusAsString
		{
			get
			{
				switch (this.m_stStatus)
				{
				case LongRunningOperationStatus.NotStarted:
					return SPResource.GetString("LongRunningOper_StatusNotStarted_Text", new object[0]);
				case LongRunningOperationStatus.Running:
					if (this.HasTimedOut)
					{
						return SPResource.GetString("LongRunningOper_StatusTimedOut_Text", new object[0]);
					}
					return SPResource.GetString("LongRunningOper_StatusRunning_Text", new object[0]);
				case LongRunningOperationStatus.Successful:
					return SPResource.GetString("LongRunningOper_StatusSuccessful_Text", new object[0]);
				case LongRunningOperationStatus.Failed:
					return SPResource.GetString("LongRunningOper_StatusFailed_Text", new object[0]);
				default:
					return null;
				}
			}
		}

		// Token: 0x170060EB RID: 24811
		// (get) Token: 0x0601428B RID: 82571 RVA: 0x007CE7E6 File Offset: 0x007CC9E6
		// (set) Token: 0x0601428C RID: 82572 RVA: 0x007CE7EE File Offset: 0x007CC9EE
		public string WaitMessage
		{
			get
			{
				return this.m_strWaitMessage;
			}
			set
			{
				this.m_strWaitMessage = value;
			}
		}

		// Token: 0x170060EC RID: 24812
		// (get) Token: 0x0601428D RID: 82573 RVA: 0x007CE7F7 File Offset: 0x007CC9F7
		// (set) Token: 0x0601428E RID: 82574 RVA: 0x007CE7FF File Offset: 0x007CC9FF
		public string StatusDescription
		{
			get
			{
				return this.m_strStatusDescription;
			}
			set
			{
				this.m_strStatusDescription = value;
			}
		}

		// Token: 0x170060ED RID: 24813
		// (get) Token: 0x0601428F RID: 82575 RVA: 0x007CE808 File Offset: 0x007CCA08
		// (set) Token: 0x06014290 RID: 82576 RVA: 0x007CE810 File Offset: 0x007CCA10
		public string JobTitle
		{
			get
			{
				return this.m_jobTitle;
			}
			set
			{
				this.m_jobTitle = value;
			}
		}

		// Token: 0x170060EE RID: 24814
		// (get) Token: 0x06014291 RID: 82577 RVA: 0x007CE819 File Offset: 0x007CCA19
		// (set) Token: 0x06014292 RID: 82578 RVA: 0x007CE821 File Offset: 0x007CCA21
		public string NavigateWhenDoneUrl
		{
			get
			{
				return this.m_strNavigateWhenDoneUrl;
			}
			set
			{
				this.m_strNavigateWhenDoneUrl = value;
			}
		}

		// Token: 0x170060EF RID: 24815
		// (get) Token: 0x06014293 RID: 82579 RVA: 0x007CE82A File Offset: 0x007CCA2A
		// (set) Token: 0x06014294 RID: 82580 RVA: 0x007CE832 File Offset: 0x007CCA32
		public string RetryNavigateUrl
		{
			get
			{
				return this.m_strRetryNavigateUrl;
			}
			set
			{
				this.m_strRetryNavigateUrl = value;
			}
		}

		// Token: 0x170060F0 RID: 24816
		// (get) Token: 0x06014295 RID: 82581 RVA: 0x007CE83B File Offset: 0x007CCA3B
		// (set) Token: 0x06014296 RID: 82582 RVA: 0x007CE843 File Offset: 0x007CCA43
		public int TotalOperationsToBePerformed
		{
			get
			{
				return this.m_cTotalOperationsToBePerformed;
			}
			set
			{
				this.m_cTotalOperationsToBePerformed = value;
			}
		}

		// Token: 0x170060F1 RID: 24817
		// (get) Token: 0x06014297 RID: 82583 RVA: 0x007CE84C File Offset: 0x007CCA4C
		// (set) Token: 0x06014298 RID: 82584 RVA: 0x007CE854 File Offset: 0x007CCA54
		public int OperationsPerformed
		{
			get
			{
				return this.m_cOperationsPerformed;
			}
			set
			{
				this.m_cOperationsPerformed = value;
			}
		}

		// Token: 0x170060F2 RID: 24818
		// (get) Token: 0x06014299 RID: 82585 RVA: 0x007CE85D File Offset: 0x007CCA5D
		public DateTime Started
		{
			get
			{
				return this.m_dtStarted;
			}
		}

		// Token: 0x170060F3 RID: 24819
		// (get) Token: 0x0601429A RID: 82586 RVA: 0x007CE865 File Offset: 0x007CCA65
		public DateTime LastUpdated
		{
			get
			{
				return this.m_dtLastUpdated;
			}
		}

		// Token: 0x170060F4 RID: 24820
		// (get) Token: 0x0601429B RID: 82587 RVA: 0x007CE870 File Offset: 0x007CCA70
		public bool HasTimedOut
		{
			get
			{
				return DateTime.UtcNow.Subtract(this.LastUpdated).Minutes > 2;
			}
		}

		// Token: 0x170060F5 RID: 24821
		// (get) Token: 0x0601429C RID: 82588 RVA: 0x007CE8A0 File Offset: 0x007CCAA0
		public bool ShouldBePurged
		{
			get
			{
				return DateTime.UtcNow.Subtract(this.LastUpdated).Days >= 2;
			}
		}

		// Token: 0x0601429D RID: 82589 RVA: 0x007CE8D0 File Offset: 0x007CCAD0
		public void Update(SPSite site, SPContext ctx)
		{
			this.m_dtLastUpdated = DateTime.UtcNow;
			SmartXmlNode smartXmlNode = new SmartXmlNode("<StatusBucket/>");
			SmartXmlNode smartXmlNode2 = smartXmlNode["StatusBucket"];
			smartXmlNode2["JobId"].Value = this.JobId.ToString();
			smartXmlNode2["UserName"].Value = this.UserName;
			smartXmlNode2["Status"].Value = this.Status.ToString();
			smartXmlNode2["WaitMessage"].Value = this.WaitMessage;
			smartXmlNode2["StatusDescription"].Value = this.StatusDescription;
			smartXmlNode2["NavigateWhenDoneUrl"].Value = this.NavigateWhenDoneUrl;
			smartXmlNode2["RetryNavigateUrl"].Value = this.RetryNavigateUrl;
			smartXmlNode2["TotalOperationsToBePerformed"].Value = this.TotalOperationsToBePerformed.ToString(NumberFormatInfo.InvariantInfo);
			smartXmlNode2["OperationsPerformed"].Value = this.OperationsPerformed.ToString(NumberFormatInfo.InvariantInfo);
			smartXmlNode2["Started"].Value = this.Started.ToString("s", DateTimeFormatInfo.InvariantInfo);
			smartXmlNode2["LastUpdated"].Value = this.LastUpdated.ToString("s", DateTimeFormatInfo.InvariantInfo);
			smartXmlNode2["JobTitle"].Value = this.JobTitle;
			string outerXml = smartXmlNode.XmlNode.OuterXml;
			ULS.SendTraceTag(962999910U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LongRunningOperation status update: " + outerXml);
			LongRunningOperationStatusBucket.SetStatusBucketString(site, ctx, this.JobId, outerXml, this.RequiredRight);
		}

		// Token: 0x0601429E RID: 82590 RVA: 0x007CEA9D File Offset: 0x007CCC9D
		public void Remove(SPSite site, SPContext ctx)
		{
			LongRunningOperationStatusBucket.SetStatusBucketString(site, ctx, this.JobId, string.Empty, this.RequiredRight);
		}

		// Token: 0x0601429F RID: 82591 RVA: 0x007CEAB7 File Offset: 0x007CCCB7
		private static string GetKey(Guid guidJobId)
		{
			return "portallongrunningoperationstatusbucket-" + guidJobId.ToString();
		}

		// Token: 0x060142A0 RID: 82592 RVA: 0x007CEAD0 File Offset: 0x007CCCD0
		private static SPListItem GetUserInfoItem(SPSite site)
		{
			SPList siteUserInfoList = site.RootWeb.SiteUserInfoList;
			SPUser currentUser = site.RootWeb.CurrentUser;
			return siteUserInfoList.GetItemById(currentUser.ID);
		}

		// Token: 0x060142A1 RID: 82593 RVA: 0x007CEB04 File Offset: 0x007CCD04
		private static string GetStatusBucketString(SPSite site, SPContext ctx, Guid guidJobId)
		{
			string text2;
			lock ("portallongrunningoperationstatusbucket-")
			{
				try
				{
					Hashtable properties = LongRunningOperationStatusBucket.GetUserInfoItem(site).Properties;
					text2 = (string)properties[LongRunningOperationStatusBucket.GetKey(guidJobId)];
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation4", new object[0]), ex);
				}
			}
			return text2;
		}

		// Token: 0x060142A2 RID: 82594 RVA: 0x007CEB84 File Offset: 0x007CCD84
		private static void SetStatusBucketString(SPSite site, SPContext ctx, Guid guidJobId, string strStatusBucket, SPBasePermissions rightRequired)
		{
			lock ("portallongrunningoperationstatusbucket-")
			{
				string key = LongRunningOperationStatusBucket.GetKey(guidJobId);
				SPListItem userInfoItem = LongRunningOperationStatusBucket.GetUserInfoItem(site);
				Hashtable properties = userInfoItem.Properties;
				if (strStatusBucket == null || strStatusBucket.Length <= 0)
				{
					if (properties.ContainsKey(key))
					{
						properties.Remove(key);
					}
				}
				else
				{
					properties[key] = strStatusBucket;
				}
				try
				{
					LongRunningOperationStatusBucket[] allJobs = LongRunningOperationStatusBucket.GetAllJobs(properties);
					if (allJobs != null && allJobs.Length > 0)
					{
						foreach (LongRunningOperationStatusBucket longRunningOperationStatusBucket in allJobs)
						{
							if (longRunningOperationStatusBucket.ShouldBePurged && properties.ContainsKey(longRunningOperationStatusBucket.Key))
							{
								properties.Remove(longRunningOperationStatusBucket.Key);
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation6", new object[0]), ex);
				}
				try
				{
					userInfoItem.Update();
				}
				catch (Exception ex2)
				{
					throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation7", new object[0]), ex2);
				}
				site.RootWeb.Close();
			}
		}

		// Token: 0x060142A3 RID: 82595 RVA: 0x007CECB0 File Offset: 0x007CCEB0
		public static LongRunningOperationStatusBucket NewJob(Guid guidJobId)
		{
			LongRunningOperationStatusBucket longRunningOperationStatusBucket;
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				if (current == null)
				{
					throw new InvalidOperationException("WindowsIdentity.GetCurrent() cannot be null when creating a new LongRunningOperationStatusBucket instance.");
				}
				if (current.Name == null || current.Name.Length <= 0)
				{
					throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation5", new object[0]));
				}
				longRunningOperationStatusBucket = new LongRunningOperationStatusBucket(guidJobId, current.Name, LongRunningOperationStatus.NotStarted, string.Empty, string.Empty, string.Empty, string.Empty, 0, 0, DateTime.UtcNow, DateTime.UtcNow, string.Empty);
			}
			return longRunningOperationStatusBucket;
		}

		// Token: 0x060142A4 RID: 82596 RVA: 0x007CED50 File Offset: 0x007CCF50
		public static LongRunningOperationStatusBucket GetJob(SPSite site, SPContext ctx, Guid guidJobId)
		{
			string statusBucketString = LongRunningOperationStatusBucket.GetStatusBucketString(site, ctx, guidJobId);
			if (statusBucketString == null || statusBucketString.Length <= 0)
			{
				ULS.SendTraceTag(962999911U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperation was unable to parse status bucket string for Job " + guidJobId.ToString() + " because the string was empty.");
				return null;
			}
			LongRunningOperationStatusBucket longRunningOperationStatusBucket = LongRunningOperationStatusBucket.ParseStatusBucketString(statusBucketString);
			if (longRunningOperationStatusBucket.JobId != guidJobId)
			{
				ULS.SendTraceTag(962999912U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperation was unable to load the status bucket string for Job " + guidJobId.ToString() + ". The JobId in the database does not match.");
				return null;
			}
			return longRunningOperationStatusBucket;
		}

		// Token: 0x060142A5 RID: 82597 RVA: 0x007CEDE8 File Offset: 0x007CCFE8
		private static LongRunningOperationStatusBucket ParseStatusBucketString(string strStatusBucket)
		{
			Guid guid = Guid.Empty;
			string text = null;
			LongRunningOperationStatus longRunningOperationStatus = LongRunningOperationStatus.NotStarted;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string text6 = null;
			int num = -1;
			int num2 = -1;
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			SmartXmlNode smartXmlNode = null;
			try
			{
				smartXmlNode = new SmartXmlNode(strStatusBucket);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(962999913U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperation::ParseStatusBucketString - Unable to parse status bucket XML string: " + ex.ToString());
				return null;
			}
			try
			{
				SmartXmlNode smartXmlNode2 = smartXmlNode["StatusBucket"];
				guid = new Guid(smartXmlNode2["JobId"].Value);
				text = smartXmlNode2["UserName"].Value;
				longRunningOperationStatus = (LongRunningOperationStatus)Enum.Parse(longRunningOperationStatus.GetType(), smartXmlNode2["Status"].Value, true);
				text2 = smartXmlNode2["WaitMessage"].Value;
				text3 = smartXmlNode2["StatusDescription"].Value;
				text4 = smartXmlNode2["NavigateWhenDoneUrl"].Value;
				text5 = smartXmlNode2["RetryNavigateUrl"].Value;
				num = int.Parse(smartXmlNode2["TotalOperationsToBePerformed"].Value, NumberFormatInfo.InvariantInfo);
				num2 = int.Parse(smartXmlNode2["OperationsPerformed"].Value, NumberFormatInfo.InvariantInfo);
				dateTime = DateTime.ParseExact(smartXmlNode2["Started"].Value, "s", DateTimeFormatInfo.InvariantInfo);
				dateTime2 = DateTime.ParseExact(smartXmlNode2["LastUpdated"].Value, "s", DateTimeFormatInfo.InvariantInfo);
				text6 = smartXmlNode2["JobTitle"].Value;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(962999914U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LongRunningOperation::ParseStatusBucketString - Unable to extract field values from status bucket XML string for job " + guid.ToString() + ": " + ex2.ToString());
				return null;
			}
			return new LongRunningOperationStatusBucket(guid, text, longRunningOperationStatus, text2, text3, text4, text5, num, num2, dateTime, dateTime2, text6);
		}

		// Token: 0x060142A6 RID: 82598 RVA: 0x007CF024 File Offset: 0x007CD224
		private static LongRunningOperationStatusBucket[] GetAllJobs(Hashtable bagRootWeb)
		{
			ArrayList arrayList = new ArrayList();
			try
			{
				foreach (object obj in bagRootWeb.Keys)
				{
					string text = (string)obj;
					if (text.StartsWith("portallongrunningoperationstatusbucket-"))
					{
						string text2 = (string)bagRootWeb[text];
						if (text2 != null && text2.Length > 0)
						{
							LongRunningOperationStatusBucket longRunningOperationStatusBucket = null;
							try
							{
								longRunningOperationStatusBucket = LongRunningOperationStatusBucket.ParseStatusBucketString(text2);
							}
							catch
							{
								longRunningOperationStatusBucket = null;
							}
							if (longRunningOperationStatusBucket == null)
							{
								int num = text.IndexOf('-');
								if (num < text.Length - 1)
								{
									Guid guid = Guid.Empty;
									try
									{
										guid = new Guid(text.Substring(text.IndexOf('-') + 1));
									}
									catch
									{
										guid = Guid.Empty;
									}
									if (guid != Guid.Empty)
									{
										longRunningOperationStatusBucket = new LongRunningOperationStatusBucket(guid, string.Empty, LongRunningOperationStatus.Failed, string.Empty, string.Empty, string.Empty, string.Empty, -1, -1, DateTime.MinValue, DateTime.MinValue, string.Empty);
									}
								}
							}
							if (longRunningOperationStatusBucket != null)
							{
								arrayList.Add(longRunningOperationStatusBucket);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation3", new object[0]), ex);
			}
			return (LongRunningOperationStatusBucket[])arrayList.ToArray(typeof(LongRunningOperationStatusBucket));
		}

		// Token: 0x060142A7 RID: 82599 RVA: 0x007CF1E0 File Offset: 0x007CD3E0
		public static LongRunningOperationStatusBucket[] GetAllJobs(SPSite site, SPContext ctx)
		{
			Hashtable hashtable = null;
			try
			{
				hashtable = LongRunningOperationStatusBucket.GetUserInfoItem(site).Properties;
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(SPResource.GetString("LongRunningOper_ExceptionMessage_InvalidOperation2", new object[0]), ex);
			}
			return LongRunningOperationStatusBucket.GetAllJobs(hashtable);
		}

		// Token: 0x060142A8 RID: 82600 RVA: 0x007CF22C File Offset: 0x007CD42C
		public static void PurgeOldEntries(SPSite site, SPContext ctx)
		{
			LongRunningOperationStatusBucket[] allJobs = LongRunningOperationStatusBucket.GetAllJobs(site, ctx);
			if (allJobs != null && allJobs.Length > 0)
			{
				foreach (LongRunningOperationStatusBucket longRunningOperationStatusBucket in allJobs)
				{
					if (longRunningOperationStatusBucket.ShouldBePurged)
					{
						longRunningOperationStatusBucket.Remove(site, ctx);
					}
				}
			}
		}

		// Token: 0x0400D35B RID: 54107
		private const int s_cminElapsedForTimeOut = 2;

		// Token: 0x0400D35C RID: 54108
		private const int s_cdayElapsedForPurging = 2;

		// Token: 0x0400D35D RID: 54109
		private const string s_strPropertyBagKeyNamePrefix = "portallongrunningoperationstatusbucket-";

		// Token: 0x0400D35E RID: 54110
		private Guid m_guidJobId = Guid.Empty;

		// Token: 0x0400D35F RID: 54111
		private string m_strUserName;

		// Token: 0x0400D360 RID: 54112
		private LongRunningOperationStatus m_stStatus;

		// Token: 0x0400D361 RID: 54113
		private string m_strWaitMessage;

		// Token: 0x0400D362 RID: 54114
		private string m_strStatusDescription;

		// Token: 0x0400D363 RID: 54115
		private string m_jobTitle;

		// Token: 0x0400D364 RID: 54116
		private string m_strNavigateWhenDoneUrl;

		// Token: 0x0400D365 RID: 54117
		private string m_strRetryNavigateUrl;

		// Token: 0x0400D366 RID: 54118
		private int m_cTotalOperationsToBePerformed;

		// Token: 0x0400D367 RID: 54119
		private int m_cOperationsPerformed;

		// Token: 0x0400D368 RID: 54120
		private DateTime m_dtStarted = DateTime.MinValue;

		// Token: 0x0400D369 RID: 54121
		private DateTime m_dtLastUpdated = DateTime.MinValue;

		// Token: 0x0400D36A RID: 54122
		internal SPBasePermissions RequiredRight = SPBasePermissions.ManageWeb;

		// Token: 0x02001FF1 RID: 8177
		private enum GetOrSet
		{
			// Token: 0x0400D36C RID: 54124
			Get,
			// Token: 0x0400D36D RID: 54125
			Set
		}
	}
}
