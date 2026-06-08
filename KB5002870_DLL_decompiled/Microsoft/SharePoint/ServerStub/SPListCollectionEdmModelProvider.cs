using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ServerStub;

internal sealed class SPListCollectionEdmModelProvider : EdmModelProvider
{
	private SPListDataEdmModel m_listDataEdmModel;

	protected override IEdmModel GetEdmModel(ProxyContext proxyContext, EdmModelUsage usage)
	{
		return GetEdmModel(proxyContext, usage, null);
	}

	protected override IEdmModel GetEdmModel(ProxyContext proxyContext, EdmModelUsage usage, object target)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (m_listDataEdmModel == null)
		{
			m_listDataEdmModel = new SPListDataEdmModel(proxyContext, usage, target);
		}
		return (IEdmModel)(object)m_listDataEdmModel;
	}

	protected override IEnumerable<TypeInformation> GetTypes(ProxyContext proxyContext)
	{
		return GetTypes(proxyContext, EdmModelUsage.Metadata, null);
	}

	protected override IEnumerable<TypeInformation> GetTypes(ProxyContext proxyContext, EdmModelUsage usage, object target)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (usage == EdmModelUsage.Metadata || target is SPListItem || target is SPListItemEntityCollection)
		{
			if (m_listDataEdmModel == null)
			{
				m_listDataEdmModel = new SPListDataEdmModel(proxyContext, usage, target);
			}
			return m_listDataEdmModel.GetTypes();
		}
		return Enumerable.Empty<TypeInformation>();
	}

	protected override bool TryResolveResource(ProxyContext proxyContext, string pathSegment, out object value)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		if (string.IsNullOrEmpty(pathSegment))
		{
			throw new ArgumentNullException("pathSegment");
		}
		if (SPContext.Current != null && SPContext.Current.Web != null && ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)65536))
		{
			SPList val = null;
			using (new SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					foreach (SPList item in (SPBaseCollection)SPContext.Current.Web.Lists)
					{
						SPList val2 = item;
						string listItemEntityTypeName = SPListItemEntityMetadata.GetListItemEntityTypeName(val2);
						string entitySetNameFromListItemEntityTypeName = SPListItemEntityMetadata.GetEntitySetNameFromListItemEntityTypeName(listItemEntityTypeName);
						if (string.Equals(entitySetNameFromListItemEntityTypeName, pathSegment, StringComparison.OrdinalIgnoreCase))
						{
							value = val2.ItemEntitySet;
							return true;
						}
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					ULS.SendTraceTag(2402498u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Cannot get list collection. Exception={0}", new object[1] { ex.ToString() });
				}
			}
			if (((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)134217728))
			{
				val = SPContext.Current.Web.SiteUserInfoList;
				string listItemEntityTypeName2 = SPListItemEntityMetadata.GetListItemEntityTypeName(val);
				string entitySetNameFromListItemEntityTypeName2 = SPListItemEntityMetadata.GetEntitySetNameFromListItemEntityTypeName(listItemEntityTypeName2);
				if (string.Equals(entitySetNameFromListItemEntityTypeName2, pathSegment, StringComparison.OrdinalIgnoreCase))
				{
					value = val.ItemEntitySet;
					return true;
				}
			}
		}
		value = null;
		return false;
	}
}
