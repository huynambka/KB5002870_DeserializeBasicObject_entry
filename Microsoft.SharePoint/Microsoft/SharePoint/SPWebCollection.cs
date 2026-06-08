using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020007F1 RID: 2033
	[ClientCallableType(Name = "WebCollection", CollectionChildItemType = typeof(SPWeb), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ServerTypeId = "{c197d59e-d070-43bf-ad5e-10d6152e38a6}", OnChildItemEnumerated = "{1}.Dispose();")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPWebCollection : SPBaseCollection, IEnumerable<SPWeb>, IEnumerable
	{
		// Token: 0x06005468 RID: 21608 RVA: 0x0028E3ED File Offset: 0x0028C5ED
		internal SPWebCollection(SPWebCollection.ISPWebCollectionProvider provider, Guid parentWebId)
		{
			this.m_Provider = provider;
			this.m_guidParentWebId = parentWebId;
		}

		// Token: 0x06005469 RID: 21609 RVA: 0x0028E404 File Offset: 0x0028C604
		private void EnsureWebsData()
		{
			if (!this.m_bWebsDataInited)
			{
				this.m_Provider.GetWebsData(out this.m_strWebNames, out this.m_strServiceRelUrls, out this.m_guidWebIds, out this.m_nLanguages, out this.m_strTitles, out this.m_strDescriptions, out this.m_strCreationTimes, out this.m_strModifiedTimes, out this.m_strUserModifiedTimes, out this.m_bUserIsWebAdmins, out this.m_nWebTemplates, out this.m_nProvisionConfigs, out this.m_nMeetingCounts, out this.m_uiVersions, out this.m_flags, out this.m_masterUrls, out this.m_customMasterUrls, out this.m_appInstanceIds);
				if (this.m_masterUrls != null)
				{
					for (int i = 0; i < this.m_strWebNames.Length; i++)
					{
						if (this.m_masterUrls[i] != null && this.m_masterUrls[i].Length == 0)
						{
							this.m_masterUrls[i] = null;
						}
						if (this.m_customMasterUrls[i] != null && this.m_customMasterUrls[i].Length == 0)
						{
							this.m_customMasterUrls[i] = null;
						}
					}
				}
				this.m_bWebsDataInited = true;
			}
		}

		// Token: 0x0600546A RID: 21610 RVA: 0x0028E4F9 File Offset: 0x0028C6F9
		internal void SetWebsDataAsDirty()
		{
			this.m_bWebsDataInited = false;
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x0600546B RID: 21611 RVA: 0x0028E502 File Offset: 0x0028C702
		public string[] Names
		{
			get
			{
				this.EnsureWebsData();
				return this.m_strServiceRelUrls;
			}
		}

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x0600546C RID: 21612 RVA: 0x0028E510 File Offset: 0x0028C710
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public List<SPWebInfo> WebsInfo
		{
			get
			{
				this.EnsureWebsData();
				if (this.m_websInfo == null)
				{
					this.m_websInfo = new List<SPWebInfo>();
					for (int i = 0; i < this.Count; i++)
					{
						string text;
						if (this.m_Provider.ParentServerRelativeUrl == "/")
						{
							text = "/" + this.m_strServiceRelUrls[i];
						}
						else if (this.m_strServiceRelUrls[i].Length == 0)
						{
							text = this.m_Provider.ParentServerRelativeUrl;
						}
						else
						{
							text = this.m_Provider.ParentServerRelativeUrl + "/" + this.m_strServiceRelUrls[i];
						}
						SPWebInfo spwebInfo = new SPWebInfo(this.m_strTitles[i], text, this.m_guidWebIds[i], (uint)this.m_nLanguages[i], (this.m_strDescriptions == null) ? null : this.m_strDescriptions[i], (this.m_nWebTemplates == null) ? (-1) : this.m_nWebTemplates[i], (this.m_nProvisionConfigs == null) ? -1 : this.m_nProvisionConfigs[i], (this.m_strModifiedTimes == null) ? null : this.m_strModifiedTimes[i], (this.m_uiVersions == null) ? (-1) : this.m_uiVersions[i], (this.m_flags == null) ? (-1) : this.m_flags[i], (this.m_masterUrls == null) ? null : this.m_masterUrls[i], (this.m_customMasterUrls == null) ? null : this.m_customMasterUrls[i], this.m_appInstanceIds[i], this.m_Provider.SiteId, Guid.Empty, DateTime.MinValue, 0);
						this.m_websInfo.Add(spwebInfo);
					}
				}
				return this.m_websInfo;
			}
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x0600546D RID: 21613 RVA: 0x0028E6B0 File Offset: 0x0028C8B0
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureWebsData();
				return this.m_strWebNames.Length;
			}
		}

		// Token: 0x0600546E RID: 21614 RVA: 0x0028E6C0 File Offset: 0x0028C8C0
		private SPWeb GetMinimalWeb(int i)
		{
			SPWeb spweb = this.m_Provider.OpenWeb(this.m_strServiceRelUrls[i]);
			uint num = (uint)this.m_nLanguages[i];
			int num2 = ((this.m_nWebTemplates == null) ? (-1) : this.m_nWebTemplates[i]);
			string text = null;
			if (num2 != -1)
			{
				text = this.m_Provider.GetSubWebTemplateName(num2, num);
			}
			spweb.SetSomeProperties(this.m_Provider.ParentServerRelativeUrl, this.m_strWebNames[i], this.m_strServiceRelUrls[i], this.m_guidWebIds[i], num, this.m_strTitles[i], (this.m_strDescriptions == null) ? null : this.m_strDescriptions[i], (this.m_strCreationTimes == null) ? null : this.m_strCreationTimes[i], (this.m_strModifiedTimes == null) ? null : this.m_strModifiedTimes[i], (this.m_strUserModifiedTimes == null) ? null : this.m_strUserModifiedTimes[i], (this.m_bUserIsWebAdmins == null) ? TriState.NA : (this.m_bUserIsWebAdmins[i] ? TriState.True : TriState.False), num2, text, (this.m_nProvisionConfigs == null) ? -1 : this.m_nProvisionConfigs[i], (this.m_nMeetingCounts == null) ? -2 : this.m_nMeetingCounts[i], this.m_guidParentWebId, (this.m_uiVersions == null) ? (-1) : this.m_uiVersions[i], (this.m_flags == null) ? (-1) : this.m_flags[i], (this.m_masterUrls == null) ? null : this.m_masterUrls[i], (this.m_customMasterUrls == null) ? null : this.m_customMasterUrls[i], (this.m_appInstanceIds == null) ? null : new Guid?(this.m_appInstanceIds[i]));
			return spweb;
		}

		// Token: 0x170017A6 RID: 6054
		public SPWeb this[string name]
		{
			get
			{
				if (this.m_bWebsDataInited)
				{
					if (name.Length > 0 && name[0] == '/')
					{
						name = SPUtility.ConvertToServiceRelUrl(name, this.m_Provider.ParentServerRelativeUrl);
					}
					for (int i = 0; i < this.m_strWebNames.Length; i++)
					{
						if (SPUtility.StsCompareStrings(this.m_strServiceRelUrls[i], name))
						{
							return this.GetMinimalWeb(i);
						}
					}
					throw new ArgumentException();
				}
				return this.m_Provider.OpenWeb(name);
			}
		}

		// Token: 0x06005470 RID: 21616 RVA: 0x0028E8D1 File Offset: 0x0028CAD1
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x06005471 RID: 21617 RVA: 0x0028E8DA File Offset: 0x0028CADA
		internal override void Undirty()
		{
			this.EnsureWebsData();
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06005472 RID: 21618 RVA: 0x0028E8E2 File Offset: 0x0028CAE2
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bWebsDataInited;
			}
		}

		// Token: 0x170017A8 RID: 6056
		public SPWeb this[int i]
		{
			get
			{
				this.EnsureWebsData();
				if (0 <= i && i < this.m_strWebNames.Length)
				{
					return this.GetMinimalWeb(i);
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x170017A9 RID: 6057
		public SPWeb this[Guid id]
		{
			get
			{
				this.EnsureWebsData();
				for (int i = 0; i < this.m_strWebNames.Length; i++)
				{
					if (id == this.m_guidWebIds[i])
					{
						return this.GetMinimalWeb(i);
					}
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x06005475 RID: 21621 RVA: 0x0028E960 File Offset: 0x0028CB60
		public SPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
		{
			return this.Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere, Guid.Empty);
		}

		// Token: 0x06005476 RID: 21622 RVA: 0x0028E984 File Offset: 0x0028CB84
		internal SPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere, Guid appInstanceId)
		{
			if (strWebTemplate != null && bConvertIfThere)
			{
				throw new ArgumentException(SPResource.GetString("CantSetBothWebTemplateAndConvert", new object[0]));
			}
			if (strWebTemplate != null && (SPUtility.StsCompareStrings(strWebTemplate, "GLOBAL") || SPUtility.StsStartsWith(strWebTemplate, "GLOBAL#")))
			{
				throw new ArgumentException(SPResource.GetString("WebTemplateShouldNotBeGlobal", new object[0]));
			}
			if (bConvertIfThere && useUniquePermissions)
			{
				throw new ArgumentException(SPResource.GetString("CantSetBotUniquePermAndConvert", new object[0]));
			}
			SPWeb spweb = this.m_Provider.CreateWeb(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere, appInstanceId);
			this.SetWebsDataAsDirty();
			return spweb;
		}

		// Token: 0x06005477 RID: 21623 RVA: 0x0028EA24 File Offset: 0x0028CC24
		public SPWeb Add(string strWebUrl, string strTitle, string strDescription, uint nLCID, SPWebTemplate WebTemplate, bool useUniquePermissions, bool bConvertIfThere)
		{
			string text = null;
			if (WebTemplate != null)
			{
				text = WebTemplate.Name;
			}
			return this.Add(strWebUrl, strTitle, strDescription, nLCID, text, useUniquePermissions, bConvertIfThere);
		}

		// Token: 0x06005478 RID: 21624 RVA: 0x0028EA4F File Offset: 0x0028CC4F
		internal SPWeb Add(string strFullWebUrl, string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool useUniquePermissions, bool bConvertIfThere)
		{
			SPWebCollection.ValidateWebUrl(new Uri(strFullWebUrl));
			return this.Add(strWebUrl, strTitle, strDescription, nLCID, strWebTemplate, useUniquePermissions, bConvertIfThere);
		}

		// Token: 0x06005479 RID: 21625 RVA: 0x0028EA70 File Offset: 0x0028CC70
		public SPWeb Add(string strWebUrl)
		{
			SPWeb spweb = this.m_Provider.CreateWeb(strWebUrl);
			this.SetWebsDataAsDirty();
			return spweb;
		}

		// Token: 0x0600547A RID: 21626 RVA: 0x0028EA94 File Offset: 0x0028CC94
		[ClientCallableExceptionConstraint(FixedId = "c", ErrorType = typeof(SPException), Condition = "Web creation failed because the specified web site address is already in use.", ErrorCode = -2147024713)]
		[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ResourceUsageHints = ResourceUsageHints.LongOperation, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
		internal SPWeb Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWebCreationInformation parameters)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			string url = parameters.Url;
			string title = parameters.Title;
			string description = parameters.Description;
			uint num = (uint)parameters.Language;
			if (num == 0U)
			{
				num = this.m_Provider.DefaultLanguage;
			}
			string text = parameters.WebTemplate;
			if (string.IsNullOrEmpty(text))
			{
				text = this.m_Provider.DefaultWebTemplate;
			}
			bool flag = !parameters.UseSamePermissionsAsParentSite;
			SPWeb spweb2;
			using (new SPMaxSPRequestResourcesScope(50))
			{
				SPWeb spweb = this.Add(url, title, description, num, text, flag, false);
				spweb2 = spweb;
			}
			return spweb2;
		}

		// Token: 0x0600547B RID: 21627 RVA: 0x0028EB44 File Offset: 0x0028CD44
		public void Delete(string strWebUrl)
		{
			this.Delete(strWebUrl, false);
		}

		// Token: 0x0600547C RID: 21628 RVA: 0x0028EB4E File Offset: 0x0028CD4E
		internal void Delete(string strWebUrl, bool bCheckComplianceFlags)
		{
			this.m_Provider.OpenWeb(strWebUrl).Delete(false, bCheckComplianceFlags);
			this.SetWebsDataAsDirty();
		}

		// Token: 0x0600547D RID: 21629 RVA: 0x0028EB6C File Offset: 0x0028CD6C
		internal static void ValidateWebUrl(Uri strFullUrl)
		{
			string text = HttpUtility.UrlDecode(strFullUrl.AbsolutePath);
			if (SPGlobal.ContainReservedWebNames(text, true))
			{
				throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { text }));
			}
			if (SPConstants.SitePathMaxLength < text.Length)
			{
				throw new SPException(SPResource.GetString("NameTooLong", new object[]
				{
					text,
					SPConstants.SitePathMaxLength
				}));
			}
		}

		// Token: 0x0600547E RID: 21630 RVA: 0x0028EBE0 File Offset: 0x0028CDE0
		IEnumerator<SPWeb> IEnumerable<SPWeb>.GetEnumerator()
		{
			return base.GetTypedEnumerator<SPWeb>();
		}

		// Token: 0x04003343 RID: 13123
		private SPWebCollection.ISPWebCollectionProvider m_Provider;

		// Token: 0x04003344 RID: 13124
		private Guid[] m_guidWebIds;

		// Token: 0x04003345 RID: 13125
		private string[] m_strWebNames;

		// Token: 0x04003346 RID: 13126
		private string[] m_strServiceRelUrls;

		// Token: 0x04003347 RID: 13127
		private int[] m_nLanguages;

		// Token: 0x04003348 RID: 13128
		private string[] m_strTitles;

		// Token: 0x04003349 RID: 13129
		private string[] m_strDescriptions;

		// Token: 0x0400334A RID: 13130
		private string[] m_strCreationTimes;

		// Token: 0x0400334B RID: 13131
		private string[] m_strModifiedTimes;

		// Token: 0x0400334C RID: 13132
		private string[] m_strUserModifiedTimes;

		// Token: 0x0400334D RID: 13133
		private bool[] m_bUserIsWebAdmins;

		// Token: 0x0400334E RID: 13134
		private int[] m_nWebTemplates;

		// Token: 0x0400334F RID: 13135
		private short[] m_nProvisionConfigs;

		// Token: 0x04003350 RID: 13136
		private short[] m_nMeetingCounts;

		// Token: 0x04003351 RID: 13137
		private int[] m_uiVersions;

		// Token: 0x04003352 RID: 13138
		private int[] m_flags;

		// Token: 0x04003353 RID: 13139
		private string[] m_masterUrls;

		// Token: 0x04003354 RID: 13140
		private string[] m_customMasterUrls;

		// Token: 0x04003355 RID: 13141
		private Guid[] m_appInstanceIds;

		// Token: 0x04003356 RID: 13142
		private bool m_bWebsDataInited;

		// Token: 0x04003357 RID: 13143
		private Guid m_guidParentWebId;

		// Token: 0x04003358 RID: 13144
		private List<SPWebInfo> m_websInfo;

		// Token: 0x020007F2 RID: 2034
		internal interface ISPWebCollectionProvider
		{
			// Token: 0x170017AA RID: 6058
			// (get) Token: 0x0600547F RID: 21631
			Guid SiteId { get; }

			// Token: 0x170017AB RID: 6059
			// (get) Token: 0x06005480 RID: 21632
			string ParentServerRelativeUrl { get; }

			// Token: 0x170017AC RID: 6060
			// (get) Token: 0x06005481 RID: 21633
			uint DefaultLanguage { get; }

			// Token: 0x170017AD RID: 6061
			// (get) Token: 0x06005482 RID: 21634
			string DefaultWebTemplate { get; }

			// Token: 0x06005483 RID: 21635
			SPWeb OpenWeb(string strName);

			// Token: 0x06005484 RID: 21636
			SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere);

			// Token: 0x06005485 RID: 21637
			SPWeb CreateWeb(string strWebUrl, string strTitle, string strDescription, uint nLCID, string strWebTemplate, bool bCreateUniqueSubweb, bool bConvertIfThere, Guid appInstanceId);

			// Token: 0x06005486 RID: 21638
			SPWeb CreateWeb(string strWebUrl);

			// Token: 0x06005487 RID: 21639
			void GetWebsData(out string[] strNames, out string[] strServiceRelUrl, out Guid[] guidWebIds, out int[] nLanguages, out string[] strTitles, out string[] strDescriptions, out string[] strCreationTimes, out string[] strModifiedTimes, out string[] strUserModifiedTimes, out bool[] bUserIsWebAdmins, out int[] nWebTemplates, out short[] nProvisionConfigs, out short[] nMeetingCounts, out int[] nUIVersions, out int[] nFlags, out string[] strMasterUrls, out string[] strCustomMasterUrls, out Guid[] guidAppInstanceIds);

			// Token: 0x06005488 RID: 21640
			string GetSubWebTemplateName(int templateID, uint language);
		}
	}
}
