using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015E6 RID: 5606
	[ClientCallableType(Name = "RelatedFieldExtendedData", ServerTypeId = "{45fbcb1b-f734-4a96-86fe-836835c605f0}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPRelatedFieldExtendedData
	{
		// Token: 0x170045DE RID: 17886
		// (get) Token: 0x0600E4C3 RID: 58563 RVA: 0x0059EBBD File Offset: 0x0059CDBD
		internal static SPRelatedFieldExtendedData.SPRelatedFieldComparer ComparerInstance
		{
			get
			{
				if (SPRelatedFieldExtendedData.s_comparer == null)
				{
					SPRelatedFieldExtendedData.s_comparer = new SPRelatedFieldExtendedData.SPRelatedFieldComparer();
				}
				return SPRelatedFieldExtendedData.s_comparer;
			}
		}

		// Token: 0x170045DF RID: 17887
		// (get) Token: 0x0600E4C4 RID: 58564 RVA: 0x0059EBD5 File Offset: 0x0059CDD5
		internal Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
		}

		// Token: 0x170045E0 RID: 17888
		// (get) Token: 0x0600E4C5 RID: 58565 RVA: 0x0059EBDD File Offset: 0x0059CDDD
		[ClientCallable]
		public Guid WebId
		{
			get
			{
				return this.m_webId;
			}
		}

		// Token: 0x170045E1 RID: 17889
		// (get) Token: 0x0600E4C6 RID: 58566 RVA: 0x0059EBE5 File Offset: 0x0059CDE5
		[ClientCallable]
		public Guid ListId
		{
			get
			{
				return this.m_listId;
			}
		}

		// Token: 0x170045E2 RID: 17890
		// (get) Token: 0x0600E4C7 RID: 58567 RVA: 0x0059EBED File Offset: 0x0059CDED
		[ClientCallable]
		public Guid FieldId
		{
			get
			{
				return this.m_fieldId;
			}
		}

		// Token: 0x170045E3 RID: 17891
		// (get) Token: 0x0600E4C8 RID: 58568 RVA: 0x0059EBF5 File Offset: 0x0059CDF5
		[ClientCallable]
		public string ResolvedListTitle
		{
			get
			{
				return this.m_resolvedListTitle;
			}
		}

		// Token: 0x170045E4 RID: 17892
		// (get) Token: 0x0600E4C9 RID: 58569 RVA: 0x0059EBFD File Offset: 0x0059CDFD
		[ClientCallable]
		public string ListImageUrl
		{
			get
			{
				return this.m_listImageUrl;
			}
		}

		// Token: 0x170045E5 RID: 17893
		// (get) Token: 0x0600E4CA RID: 58570 RVA: 0x0059EC05 File Offset: 0x0059CE05
		[ClientCallable]
		public string ToolTipDescription
		{
			get
			{
				return this.m_toolTipDescription;
			}
		}

		// Token: 0x0600E4CB RID: 58571 RVA: 0x0059EC0D File Offset: 0x0059CE0D
		public SPRelatedFieldExtendedData()
		{
		}

		// Token: 0x0600E4CC RID: 58572 RVA: 0x0059EC15 File Offset: 0x0059CE15
		internal SPRelatedFieldExtendedData(Guid siteId, Guid webId, Guid listId, Guid fieldId)
		{
			this.m_siteId = siteId;
			this.m_webId = webId;
			this.m_listId = listId;
			this.m_fieldId = fieldId;
		}

		// Token: 0x170045E6 RID: 17894
		// (get) Token: 0x0600E4CD RID: 58573 RVA: 0x0059EC3A File Offset: 0x0059CE3A
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetRelatedFieldDataCanonicalId(this);
			}
		}

		// Token: 0x0600E4CE RID: 58574 RVA: 0x0059EC44 File Offset: 0x0059CE44
		private void CalculateTitleAndUrl(SPList relatedList, Guid fieldId, bool includeFieldInformation)
		{
			string title = relatedList.Title;
			string title2 = relatedList.Fields[fieldId].Title;
			if (includeFieldInformation)
			{
				this.m_resolvedListTitle = SPResource.GetString("cui_RelatedListFieldTitle", new object[] { title, title2 });
			}
			else
			{
				this.m_resolvedListTitle = title;
			}
			this.m_toolTipDescription = SPResource.GetString("cui_RelatedListFieldToolTip", new object[] { title2, title });
			this.m_listImageUrl = relatedList.ImageUrl;
		}

		// Token: 0x0600E4CF RID: 58575 RVA: 0x0059ECC4 File Offset: 0x0059CEC4
		internal static SPRelatedFieldExtendedData GetRelatedFieldData(SPSite currentSite, SPWeb listWeb, SPRelatedField relatedField, bool includeFieldInformation)
		{
			SPRelatedFieldExtendedData sprelatedFieldExtendedData = null;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					if (relatedField.WebId == listWeb.ID)
					{
						SPList splist = listWeb.Lists[relatedField.ListId];
						if (!splist.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
						{
							return null;
						}
						sprelatedFieldExtendedData = new SPRelatedFieldExtendedData(currentSite.ID, relatedField.WebId, relatedField.ListId, relatedField.FieldId);
						sprelatedFieldExtendedData.CalculateTitleAndUrl(splist, relatedField.FieldId, includeFieldInformation);
					}
					else
					{
						using (SPWeb spweb = currentSite.AllWebs[relatedField.WebId])
						{
							if (spweb != null)
							{
								SPList splist2 = spweb.Lists[relatedField.ListId];
								if (!splist2.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
								{
									return null;
								}
								sprelatedFieldExtendedData = new SPRelatedFieldExtendedData(currentSite.ID, relatedField.WebId, relatedField.ListId, relatedField.FieldId);
								sprelatedFieldExtendedData.CalculateTitleAndUrl(splist2, relatedField.FieldId, includeFieldInformation);
							}
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
					sprelatedFieldExtendedData = null;
				}
			}
			return sprelatedFieldExtendedData;
		}

		// Token: 0x04008FEE RID: 36846
		private Guid m_siteId;

		// Token: 0x04008FEF RID: 36847
		private Guid m_webId;

		// Token: 0x04008FF0 RID: 36848
		private Guid m_listId;

		// Token: 0x04008FF1 RID: 36849
		private Guid m_fieldId;

		// Token: 0x04008FF2 RID: 36850
		private string m_resolvedListTitle;

		// Token: 0x04008FF3 RID: 36851
		private string m_toolTipDescription;

		// Token: 0x04008FF4 RID: 36852
		private string m_listImageUrl;

		// Token: 0x04008FF5 RID: 36853
		private static SPRelatedFieldExtendedData.SPRelatedFieldComparer s_comparer;

		// Token: 0x020015E7 RID: 5607
		internal class SPRelatedFieldComparer : IComparer<SPRelatedFieldExtendedData>
		{
			// Token: 0x0600E4D1 RID: 58577 RVA: 0x0059EDF2 File Offset: 0x0059CFF2
			public int Compare(SPRelatedFieldExtendedData x, SPRelatedFieldExtendedData y)
			{
				return string.Compare(x.ResolvedListTitle, y.ResolvedListTitle, true, Thread.CurrentThread.CurrentUICulture);
			}
		}
	}
}
