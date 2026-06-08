using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageMetadataCollection", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{2BFE7293-9251-4061-9B40-7059BECC014C}", CollectionChildItemType = typeof(SitePageMetadata), CollectionIndexerMethodClientName = "GetById", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SitePageMetadataCollection : IEnumerable<SitePageMetadata>, IEnumerable
{
	private const string SPListItemUIVersion = "_UIVersion";

	private const int SPListItemMaxMinorVersion = 512;

	private readonly SPList pagesLibrary;

	private readonly int promotedStateFilter;

	private readonly bool publishedFilter;

	private readonly string metadataFilter;

	[ClientCallable(IsBeta = true)]
	public SitePageMetadataCollection()
	{
		pagesLibrary = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
		promotedStateFilter = -1;
		publishedFilter = false;
		metadataFilter = null;
	}

	[ClientCallable(IsBeta = true)]
	public SitePageMetadataCollection(int promotedState, bool published, string metadataFilter)
	{
		pagesLibrary = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
		promotedStateFilter = promotedState;
		publishedFilter = published;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexNewsMetadataFiltering))
		{
			this.metadataFilter = metadataFilter;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SitePageMetadata GetById(int id)
	{
		SitePageMetadata sitePageMetadata = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageMetadataCollection.GetById", TaggingUtilities.ReserveTag(19711814u), TaggingUtilities.ReserveTag(19711815u), TaggingUtilities.ReserveTag(19711816u), (SPLogType)0);
		try
		{
			SPListItem itemById = pagesLibrary.GetItemById(id);
			SitePageCollection.ValidateSitePageContentType(itemById);
			sitePageMetadata = GetSitePageMetadata(itemById, publishedFilter);
			if (sitePageMetadata == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19711817u), "Requested page not found or there is no requested published version");
				throw new ArgumentException(Resources.GetString("SitePageNotPublished"), "id");
			}
			sPReliabilityMonitor.Success();
			return sitePageMetadata;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19711818u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception while getting a page by Id");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19711819u), ex);
			throw;
		}
	}

	public IEnumerator<SitePageMetadata> GetEnumerator()
	{
		bool isNews = promotedStateFilter > 0;
		uint startTag = (isNews ? TaggingUtilities.ReserveTag(20244674u) : TaggingUtilities.ReserveTag(20244675u));
		uint successTag = (isNews ? TaggingUtilities.ReserveTag(20244676u) : TaggingUtilities.ReserveTag(20244677u));
		uint failureTag = (isNews ? TaggingUtilities.ReserveTag(20244678u) : TaggingUtilities.ReserveTag(20244679u));
		SPListItemCollection items = null;
		SPQuery metadataQuery = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageMetadataCollection.GetEnumerator", startTag, successTag, failureTag, (SPLogType)0))
		{
			try
			{
				bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexNewsMetadataFiltering);
				if (flag && !string.IsNullOrWhiteSpace(metadataFilter))
				{
					metadataQuery = new SPQuery();
					metadataQuery.Query = metadataFilter;
				}
				CamlQueryHelper camlQueryHelper = (flag ? new CamlQueryHelper(metadataQuery) : new CamlQueryHelper());
				bool flag2 = promotedStateFilter >= 0;
				if (flag2)
				{
					camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Eq, "PromotedState", (SPFieldType)9, promotedStateFilter.ToString(CultureInfo.InvariantCulture));
					if (promotedStateFilter == 0)
					{
						camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.IsNull, "PromotedState", (SPFieldType)9);
						camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Or);
					}
					else if (promotedStateFilter > 0)
					{
						camlQueryHelper.AddOrderByClause("FirstPublishedDate", sortAscending: false);
					}
				}
				if (publishedFilter)
				{
					camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.Geq, "_UIVersion", (SPFieldType)9, 512.ToString(CultureInfo.InvariantCulture));
					if (flag2)
					{
						camlQueryHelper.AddWhereClause(CamlQueryHelper.OperationType.And);
					}
				}
				SPQuery query = camlQueryHelper.Query;
				query.ExpandUserField = true;
				items = pagesLibrary.GetItems(query);
				sPReliabilityMonitor.Success();
			}
			catch (ClientServiceException ex)
			{
				ULS.SendExceptionTag(20464003u, ULSCat.msoulscat_CMS_Publishing, ex, "Client service error while retrieving site pages");
				if (ex.ErrorInformation != null && ex.ErrorInformation.HttpStatusCode == HttpStatusCode.NotImplemented)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20464004u), ex);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20464005u), ex);
				}
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(20244680u, ULSCat.msoulscat_CMS_Publishing, ex2, "Error while retrieving site pages");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20244681u), ex2);
				throw;
			}
		}
		if (items == null)
		{
			yield break;
		}
		IEnumerator en;
		try
		{
			en = ((SPBaseCollection)items).GetEnumerator();
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			if (ex4.ErrorCode == -2130575340)
			{
				ClientServiceException ex5 = new ClientServiceException();
				ex5.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.NotImplemented
				};
				throw ex5;
			}
			throw;
		}
		if (!en.MoveNext())
		{
			if (isNews && pagesLibrary.ItemCount == 0)
			{
				SitePageUtility.ThrowIfNewsNotAvailable();
			}
			yield break;
		}
		do
		{
			SPListItem item = (SPListItem)en.Current;
			SitePageMetadata page = GetSitePageMetadata(item, publishedFilter);
			if (page != null)
			{
				yield return page;
			}
		}
		while (en.MoveNext());
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private SitePageMetadata GetSitePageMetadata(SPListItem item, bool onlyPublished)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		bool flag = promotedStateFilter > 0;
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20244682u) : TaggingUtilities.ReserveTag(20244683u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20244684u) : TaggingUtilities.ReserveTag(20244685u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20244686u) : TaggingUtilities.ReserveTag(20244687u));
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageMetadataCollection.GetSitePageMetadata", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			if (onlyPublished && (int)item.Level != 1 && item.Versions != null)
			{
				foreach (SPListItemVersion item2 in (SPBaseCollection)item.Versions)
				{
					SPListItemVersion val = item2;
					if ((int)val.Level == 1)
					{
						SitePageMetadata result = new SitePageMetadata(item, val);
						sPReliabilityMonitor.Success();
						return result;
					}
				}
				sPReliabilityMonitor.Success();
				return null;
			}
			SitePageMetadata result2 = new SitePageMetadata(item);
			sPReliabilityMonitor.Success();
			return result2;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20244688u, ULSCat.msoulscat_CMS_Publishing, ex, "Error while retrieving site pages");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20244689u), ex);
			throw;
		}
	}
}
