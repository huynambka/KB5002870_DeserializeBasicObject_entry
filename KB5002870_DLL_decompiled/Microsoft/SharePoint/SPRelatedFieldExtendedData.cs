using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RelatedFieldExtendedData", ServerTypeId = "{45fbcb1b-f734-4a96-86fe-836835c605f0}", FactoryType = typeof(SPObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPRelatedFieldExtendedData
{
	internal class SPRelatedFieldComparer : IComparer<SPRelatedFieldExtendedData>
	{
		public int Compare(SPRelatedFieldExtendedData x, SPRelatedFieldExtendedData y)
		{
			return string.Compare(x.ResolvedListTitle, y.ResolvedListTitle, ignoreCase: true, Thread.CurrentThread.CurrentUICulture);
		}
	}

	private Guid m_siteId;

	private Guid m_webId;

	private Guid m_listId;

	private Guid m_fieldId;

	private string m_resolvedListTitle;

	private string m_toolTipDescription;

	private string m_listImageUrl;

	private static SPRelatedFieldComparer s_comparer;

	internal static SPRelatedFieldComparer ComparerInstance
	{
		get
		{
			if (s_comparer == null)
			{
				s_comparer = new SPRelatedFieldComparer();
			}
			return s_comparer;
		}
	}

	internal Guid SiteId => m_siteId;

	[ClientCallable]
	public Guid WebId => m_webId;

	[ClientCallable]
	public Guid ListId => m_listId;

	[ClientCallable]
	public Guid FieldId => m_fieldId;

	[ClientCallable]
	public string ResolvedListTitle => m_resolvedListTitle;

	[ClientCallable]
	public string ListImageUrl => m_listImageUrl;

	[ClientCallable]
	public string ToolTipDescription => m_toolTipDescription;

	internal string CanonicalId => SPObjectFactory.GetRelatedFieldDataCanonicalId(this);

	public SPRelatedFieldExtendedData()
	{
	}

	internal SPRelatedFieldExtendedData(Guid siteId, Guid webId, Guid listId, Guid fieldId)
	{
		m_siteId = siteId;
		m_webId = webId;
		m_listId = listId;
		m_fieldId = fieldId;
	}

	private void CalculateTitleAndUrl(SPList relatedList, Guid fieldId, bool includeFieldInformation)
	{
		string title = relatedList.Title;
		string title2 = relatedList.Fields[fieldId].Title;
		if (includeFieldInformation)
		{
			m_resolvedListTitle = SPResource.GetString("cui_RelatedListFieldTitle", title, title2);
		}
		else
		{
			m_resolvedListTitle = title;
		}
		m_toolTipDescription = SPResource.GetString("cui_RelatedListFieldToolTip", title2, title);
		m_listImageUrl = relatedList.ImageUrl;
	}

	internal static SPRelatedFieldExtendedData GetRelatedFieldData(SPSite currentSite, SPWeb listWeb, SPRelatedField relatedField, bool includeFieldInformation)
	{
		SPRelatedFieldExtendedData sPRelatedFieldExtendedData = null;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			try
			{
				if (relatedField.WebId == listWeb.ID)
				{
					SPList sPList = listWeb.Lists[relatedField.ListId];
					if (!sPList.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
					{
						return null;
					}
					sPRelatedFieldExtendedData = new SPRelatedFieldExtendedData(currentSite.ID, relatedField.WebId, relatedField.ListId, relatedField.FieldId);
					sPRelatedFieldExtendedData.CalculateTitleAndUrl(sPList, relatedField.FieldId, includeFieldInformation);
				}
				else
				{
					using SPWeb sPWeb = currentSite.AllWebs[relatedField.WebId];
					if (sPWeb != null)
					{
						SPList sPList2 = sPWeb.Lists[relatedField.ListId];
						if (!sPList2.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
						{
							return null;
						}
						sPRelatedFieldExtendedData = new SPRelatedFieldExtendedData(currentSite.ID, relatedField.WebId, relatedField.ListId, relatedField.FieldId);
						sPRelatedFieldExtendedData.CalculateTitleAndUrl(sPList2, relatedField.FieldId, includeFieldInformation);
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				sPRelatedFieldExtendedData = null;
			}
		}
		return sPRelatedFieldExtendedData;
	}
}
