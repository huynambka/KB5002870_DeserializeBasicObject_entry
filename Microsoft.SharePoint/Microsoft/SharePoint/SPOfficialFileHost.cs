using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001557 RID: 5463
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPOfficialFileHost : SPAutoSerializingObject
	{
		// Token: 0x0600DFE9 RID: 57321 RVA: 0x005882D4 File Offset: 0x005864D4
		public SPOfficialFileHost()
		{
			this.m_UniqueId = Guid.NewGuid().ToString();
		}

		// Token: 0x0600DFEA RID: 57322 RVA: 0x0058832C File Offset: 0x0058652C
		public SPOfficialFileHost(bool bCreateUniqueId)
		{
			if (bCreateUniqueId)
			{
				this.m_UniqueId = Guid.NewGuid().ToString();
			}
		}

		// Token: 0x0600DFEB RID: 57323 RVA: 0x00588388 File Offset: 0x00586588
		internal SPOfficialFileHost(string serializedHost)
		{
			if (!string.IsNullOrEmpty(serializedHost))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(serializedHost)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					while (xmlTextReader.Read() && !xmlTextReader.EOF)
					{
						string localName;
						if (xmlTextReader.NodeType == XmlNodeType.Element && (localName = xmlTextReader.LocalName) != null)
						{
							if (!(localName == "name"))
							{
								if (!(localName == "url"))
								{
									if (!(localName == "id"))
									{
										if (!(localName == "act"))
										{
											if (!(localName == "show"))
											{
												if (localName == "exp")
												{
													this.m_Explanation = xmlTextReader.ReadString();
												}
											}
											else
											{
												this.m_ShowOnSendToSubMenu = bool.Parse(xmlTextReader.ReadString());
											}
										}
										else
										{
											this.m_action = SPOfficialFileHost.GetActionFromString(xmlTextReader.ReadString());
										}
									}
									else
									{
										this.m_UniqueId = xmlTextReader.ReadString();
									}
								}
								else
								{
									this.m_OfficialFileUrl = xmlTextReader.ReadString();
								}
							}
							else
							{
								this.m_OfficialFileName = xmlTextReader.ReadString();
							}
						}
					}
				}
			}
		}

		// Token: 0x17004485 RID: 17541
		// (get) Token: 0x0600DFEC RID: 57324 RVA: 0x005884E0 File Offset: 0x005866E0
		// (set) Token: 0x0600DFED RID: 57325 RVA: 0x005884E8 File Offset: 0x005866E8
		public string OfficialFileName
		{
			get
			{
				return this.m_OfficialFileName;
			}
			set
			{
				this.m_OfficialFileName = value;
			}
		}

		// Token: 0x17004486 RID: 17542
		// (get) Token: 0x0600DFEE RID: 57326 RVA: 0x005884F1 File Offset: 0x005866F1
		// (set) Token: 0x0600DFEF RID: 57327 RVA: 0x0058850D File Offset: 0x0058670D
		public Uri OfficialFileUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_OfficialFileUrl))
				{
					return null;
				}
				return new Uri(this.m_OfficialFileUrl);
			}
			set
			{
				if (value != null)
				{
					this.m_OfficialFileUrl = SPOfficialFileHost.ConvertToServiceUrl(value.AbsoluteUri);
					return;
				}
				this.m_OfficialFileUrl = string.Empty;
			}
		}

		// Token: 0x17004487 RID: 17543
		// (get) Token: 0x0600DFF0 RID: 57328 RVA: 0x00588535 File Offset: 0x00586735
		// (set) Token: 0x0600DFF1 RID: 57329 RVA: 0x0058853D File Offset: 0x0058673D
		public bool ShowOnSendToMenu
		{
			get
			{
				return this.m_ShowOnSendToSubMenu;
			}
			set
			{
				this.m_ShowOnSendToSubMenu = value;
			}
		}

		// Token: 0x17004488 RID: 17544
		// (get) Token: 0x0600DFF2 RID: 57330 RVA: 0x00588546 File Offset: 0x00586746
		// (set) Token: 0x0600DFF3 RID: 57331 RVA: 0x0058854E File Offset: 0x0058674E
		public string Explanation
		{
			get
			{
				return this.m_Explanation;
			}
			set
			{
				this.m_Explanation = value;
			}
		}

		// Token: 0x17004489 RID: 17545
		// (get) Token: 0x0600DFF4 RID: 57332 RVA: 0x00588557 File Offset: 0x00586757
		// (set) Token: 0x0600DFF5 RID: 57333 RVA: 0x0058855F File Offset: 0x0058675F
		public SPOfficialFileAction Action
		{
			get
			{
				return this.m_action;
			}
			set
			{
				this.m_action = value;
			}
		}

		// Token: 0x1700448A RID: 17546
		// (get) Token: 0x0600DFF6 RID: 57334 RVA: 0x00588568 File Offset: 0x00586768
		public Guid UniqueId
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_UniqueId))
				{
					return Guid.Empty;
				}
				return new Guid(this.m_UniqueId);
			}
		}

		// Token: 0x0600DFF7 RID: 57335 RVA: 0x00588588 File Offset: 0x00586788
		public void CopyFrom(SPOfficialFileHost srcHost)
		{
			if (srcHost != null)
			{
				this.OfficialFileName = srcHost.OfficialFileName;
				this.OfficialFileUrl = srcHost.OfficialFileUrl;
				this.ShowOnSendToMenu = srcHost.ShowOnSendToMenu;
				this.Explanation = srcHost.Explanation;
				this.Action = srcHost.Action;
			}
		}

		// Token: 0x0600DFF8 RID: 57336 RVA: 0x005885D4 File Offset: 0x005867D4
		internal static string ConvertToServiceUrl(string officialFileUrl)
		{
			if (string.IsNullOrEmpty(officialFileUrl))
			{
				return string.Empty;
			}
			string text = officialFileUrl;
			if (!officialFileUrl.EndsWith(".asmx", StringComparison.OrdinalIgnoreCase))
			{
				text = SPUrlUtility.CombineUrl(officialFileUrl, "/_vti_bin/officialfile.asmx");
			}
			return text;
		}

		// Token: 0x0600DFF9 RID: 57337 RVA: 0x0058860C File Offset: 0x0058680C
		internal string SerializeHost()
		{
			string text;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
				{
					xmlTextWriter.WriteStartElement("root");
					xmlTextWriter.WriteElementString("name", this.m_OfficialFileName);
					xmlTextWriter.WriteElementString("url", this.m_OfficialFileUrl);
					xmlTextWriter.WriteElementString("id", this.m_UniqueId);
					xmlTextWriter.WriteElementString("act", OfficialFile.OfficialFileActionAsString[(int)this.m_action]);
					xmlTextWriter.WriteElementString("show", this.m_ShowOnSendToSubMenu.ToString());
					xmlTextWriter.WriteElementString("exp", this.m_Explanation);
					xmlTextWriter.WriteEndElement();
				}
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x0600DFFA RID: 57338 RVA: 0x005886EC File Offset: 0x005868EC
		private static SPOfficialFileAction GetActionFromString(string action)
		{
			if (string.IsNullOrEmpty(action))
			{
				return SPOfficialFileAction.Copy;
			}
			if (action != null)
			{
				if (action == "Copy")
				{
					return SPOfficialFileAction.Copy;
				}
				if (action == "Move")
				{
					return SPOfficialFileAction.Move;
				}
				if (action == "Link")
				{
					return SPOfficialFileAction.Link;
				}
			}
			return SPOfficialFileAction.Copy;
		}

		// Token: 0x0600DFFB RID: 57339 RVA: 0x00588738 File Offset: 0x00586938
		public static SPOfficialFileHost GetHostById(SPSite site, Guid id)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			SPOfficialFileHost spofficialFileHost = OfficialFile.FindOfficialFileTarget(site.WebApplication.OfficialFileHosts, id);
			if (spofficialFileHost == null && site.SiteSubscription != null)
			{
				SPServiceContext context = SPServiceContext.GetContext(site);
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(context);
				if (settings != null)
				{
					string subscriptionConnectionsString = SubscriptionSendToConnectionsCache.GetSubscriptionConnectionsString(settings);
					Collection<SPOfficialFileHost> collection = OfficialFile.DeserializeConnections(subscriptionConnectionsString);
					if (collection != null && collection.Count > 0)
					{
						spofficialFileHost = OfficialFile.FindOfficialFileTarget(collection, id);
					}
				}
			}
			return spofficialFileHost;
		}

		// Token: 0x0600DFFC RID: 57340 RVA: 0x005887A8 File Offset: 0x005869A8
		public OfficialFileResult PrepareForSubmission(SPFile file, SPOfficialFileSubmissionMode submissionMode, out string strAdditionalInfo)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			OfficialFileResult officialFileResult = OfficialFileResult.Success;
			SPWeb web = file.Web;
			int num = web.Site.WebApplication.MaximumFileSize;
			if (num <= 2047)
			{
				num *= 1048576;
			}
			else
			{
				num = int.MaxValue;
			}
			bool flag = this.Action == SPOfficialFileAction.Copy;
			bool flag2 = file.CheckOutType != SPFile.SPCheckOutType.None;
			if (flag2 && ((submissionMode != SPOfficialFileSubmissionMode.ExpirationPolicy && !flag) || !file.CheckedOutByUser.Sid.Equals(web.Site.SystemAccount.Sid, StringComparison.OrdinalIgnoreCase)))
			{
				officialFileResult = OfficialFileResult.FileCheckedOut;
				strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionFileCheckedOut", new object[0]);
			}
			else if (file.Length > (long)num)
			{
				officialFileResult = OfficialFileResult.FileRejected;
				strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionTooBig", new object[0]);
			}
			else
			{
				strAdditionalInfo = null;
			}
			return officialFileResult;
		}

		// Token: 0x0600DFFD RID: 57341 RVA: 0x00588875 File Offset: 0x00586A75
		public List<RecordsRepositoryProperty> GetPropertiesForSubmission(SPListItem item, bool bIncludeAuditHistory, bool? bUseFieldGuid)
		{
			return SPOfficialFileHost.GetPropertiesForSubmission(item, this.Action, bIncludeAuditHistory, bUseFieldGuid);
		}

		// Token: 0x0600DFFE RID: 57342 RVA: 0x00588885 File Offset: 0x00586A85
		public static List<RecordsRepositoryProperty> GetPropertiesForSubmission(SPListItem item, SPOfficialFileAction action, bool bIncludeAuditHistory, bool? bUseFieldGuid)
		{
			return OfficialFile.RgofpFromListItem(item, action, bIncludeAuditHistory, bUseFieldGuid);
		}

		// Token: 0x0600DFFF RID: 57343 RVA: 0x00588890 File Offset: 0x00586A90
		public string RunStandardPostProcessor(SPFile file, SPOfficialFileSubmissionMode submissionMode, string submitter, XmlDocument submissionResult)
		{
			return OfficialFile.DefaultPostProcessor(file, this, submitter, submissionMode, submissionResult);
		}

		// Token: 0x0600E000 RID: 57344 RVA: 0x005888A0 File Offset: 0x00586AA0
		public OfficialFileResult RunPostProcessing(string resultXmlFragment, SPFile.CustomFileSubmissionPostProcessing customProcessor, out string strAdditionalInfo)
		{
			strAdditionalInfo = string.Empty;
			if (!string.IsNullOrEmpty(resultXmlFragment))
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml("<root>" + resultXmlFragment + "</root>");
				OfficialFileResult officialFileResult = OfficialFile.ProcessSubmissionResult(xmlDocument, out strAdditionalInfo);
				if ((officialFileResult == OfficialFileResult.Success || officialFileResult == OfficialFileResult.MoreInformation) && customProcessor != null)
				{
					customProcessor(xmlDocument);
				}
				return officialFileResult;
			}
			return OfficialFileResult.UnknownError;
		}

		// Token: 0x0600E001 RID: 57345 RVA: 0x00588924 File Offset: 0x00586B24
		public OfficialFileResult RunStandardPostProcessing(SPFile file, SPOfficialFileSubmissionMode submissionMode, string submitter, string resultXmlFragment, out string strAdditionalInfo)
		{
			string strTempAdditionalInfo = string.Empty;
			OfficialFileResult officialFileResult = this.RunPostProcessing(resultXmlFragment, delegate(XmlDocument submissionResult)
			{
				strTempAdditionalInfo = this.RunStandardPostProcessor(file, submissionMode, submitter, submissionResult);
			}, out strAdditionalInfo);
			if (!string.IsNullOrEmpty(strTempAdditionalInfo))
			{
				strAdditionalInfo = strTempAdditionalInfo;
			}
			return officialFileResult;
		}

		// Token: 0x04008CE2 RID: 36066
		private const string propRoot = "root";

		// Token: 0x04008CE3 RID: 36067
		private const string propOfficialFileName = "name";

		// Token: 0x04008CE4 RID: 36068
		private const string propOfficialFileUrl = "url";

		// Token: 0x04008CE5 RID: 36069
		private const string propOfficialFileId = "id";

		// Token: 0x04008CE6 RID: 36070
		private const string propOfficialAction = "act";

		// Token: 0x04008CE7 RID: 36071
		private const string propShow = "show";

		// Token: 0x04008CE8 RID: 36072
		private const string propExplanation = "exp";

		// Token: 0x04008CE9 RID: 36073
		private const string webserviceUrl = "/_vti_bin/officialfile.asmx";

		// Token: 0x04008CEA RID: 36074
		private const string webServiceExtn = ".asmx";

		// Token: 0x04008CEB RID: 36075
		[Persisted]
		private string m_OfficialFileName = string.Empty;

		// Token: 0x04008CEC RID: 36076
		[Persisted]
		private string m_OfficialFileUrl = string.Empty;

		// Token: 0x04008CED RID: 36077
		[Persisted]
		private bool m_ShowOnSendToSubMenu;

		// Token: 0x04008CEE RID: 36078
		[Persisted]
		private string m_Explanation = string.Empty;

		// Token: 0x04008CEF RID: 36079
		[Persisted]
		private SPOfficialFileAction m_action;

		// Token: 0x04008CF0 RID: 36080
		[Persisted]
		private string m_UniqueId = string.Empty;
	}
}
