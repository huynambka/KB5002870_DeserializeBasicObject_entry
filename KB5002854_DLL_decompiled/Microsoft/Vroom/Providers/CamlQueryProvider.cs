using System;
using System.Collections.Generic;
using System.Text;
using System.Web.OData.Query;
using System.Xml;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Helpers.CamlQueryBuilder;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Models.SitesApi;
using Microsoft.Vroom.Query;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class CamlQueryProvider : ICamlQueryProvider
{
	private readonly ICamlFieldMapper camlFieldMapper;

	private readonly ISelma selma;

	public CamlQueryProvider(ISelma selma, ICamlFieldMapper camlFieldMapper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)camlFieldMapper, "camlFieldMapper");
		this.camlFieldMapper = camlFieldMapper;
		this.selma = selma;
	}

	public ISPQuery BuildQuery(ResourceHandle resourceHandle, IEnumerable<string> viewFields)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.ViewAttributes = "Scope=\"RecursiveAll\"";
		SPQuery val2 = val;
		SetViewFields(val2, viewFields);
		SetQueryForSingleItem(val2, resourceHandle);
		ISPQuery iSPQuery = selma.Get<ISPQuery>((object)new
		{
			underlying = val2
		});
		iSPQuery.ResourceHandle = resourceHandle;
		return iSPQuery;
	}

	public ISPQuery BuildQuery(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.ViewAttributes = "Scope=\"RecursiveAll\"";
		SPQuery val2 = val;
		SetViewFields(val2, (ODataQueryOptions)(object)queryOptions);
		SetQueryForSingleItem(val2, resourceHandle);
		ISPQuery iSPQuery = selma.Get<ISPQuery>((object)new
		{
			underlying = val2
		});
		iSPQuery.ResourceHandle = resourceHandle;
		return iSPQuery;
	}

	public ISPQuery BuildQuery(ListItemKey listItemKey, ODataQueryOptions<ListItem> queryOptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.ViewAttributes = "Scope=\"RecursiveAll\"";
		SPQuery val2 = val;
		SetViewFields(val2, (ODataQueryOptions)(object)queryOptions);
		SetQueryForSingleItemByListItemId(val2, listItemKey);
		return selma.Get<ISPQuery>((object)new
		{
			underlying = val2
		});
	}

	public ISPQuery BuildQueryForChildren(ResourceHandle resourceHandle, ODataQueryOptions<Item> queryOptions)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		ISPFolder folder = resourceHandle.GetFolder();
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.Folder = SPWrapperBase<SPFolder>.Unwrap(folder);
		SPQuery val2 = val;
		SetViewFields(val2, (ODataQueryOptions)(object)queryOptions);
		SetRowLimit(val2, (ODataQueryOptions)(object)queryOptions);
		SetPagingPosition(val2, (ODataQueryOptions)(object)queryOptions);
		SetQueryForEnumeration(val2);
		ISPQuery iSPQuery = selma.Get<ISPQuery>((object)new
		{
			underlying = val2
		});
		iSPQuery.ResourceHandle = resourceHandle;
		return iSPQuery;
	}

	public ISPQuery BuildQueryForChildren(ODataQueryOptions<ListItem> queryOptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		SPQuery val2 = val;
		SetViewFields(val2, (ODataQueryOptions)(object)queryOptions);
		SetRowLimit(val2, (ODataQueryOptions)(object)queryOptions);
		SetPagingPosition(val2, (ODataQueryOptions)(object)queryOptions);
		SetQueryForEnumeration(val2);
		return selma.Get<ISPQuery>((object)new
		{
			underlying = val2
		});
	}

	private void SetQueryForEnumeration(SPQuery query)
	{
		using CamlQueryBuilder camlQueryBuilder = new CamlQueryBuilder();
		query.Query = camlQueryBuilder.ToString();
	}

	private void SetQueryForSingleItem(SPQuery query, ResourceHandle resourceHandle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		ItemKey itemKey = resourceHandle.ItemKey;
		if (itemKey.IsRoot)
		{
			throw ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)1, "You cannot query for the root folder"), TaggingUtilities.ReserveTag(24971222u));
		}
		if (itemKey.ItemId == VroomSPConstants.RootFolderId && !string.IsNullOrEmpty(itemKey.RelativePath))
		{
			ISPList list = resourceHandle.GetList();
			string serverRelativeUrl = $"{list.RootFolder.ServerRelativeUrl}/{itemKey.RelativePath.Trim('/')}";
			SetQueryForSingleItemByPath(query, serverRelativeUrl);
		}
		else if (string.IsNullOrEmpty(itemKey.RelativePath))
		{
			SetQueryForSingleItemByUniqueId(query, itemKey.ItemId);
		}
		else if (itemKey.ItemId != VroomSPConstants.RootFolderId)
		{
			string serverRelativeUrlFromUniqueId = resourceHandle.GetWeb().GetServerRelativeUrlFromUniqueId(itemKey.ItemId);
			serverRelativeUrlFromUniqueId = $"{serverRelativeUrlFromUniqueId}/{itemKey.RelativePath.Trim('/')}";
			SetQueryForSingleItemByPath(query, serverRelativeUrlFromUniqueId);
		}
	}

	private void SetQueryForSingleItemByListItemId(SPQuery query, ListItemKey listItemKey)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (string.IsNullOrEmpty(listItemKey.Id) && listItemKey.UniqueId == default(Guid))
		{
			throw new ArgumentException("You have not provided a value for the unique id or the listitem id");
		}
		WhereClause whereClause;
		if (listItemKey.UniqueId != default(Guid))
		{
			whereClause = new WhereClause(new ComparisonStatement<Guid>(ComparisonType.Equals, "UniqueId", listItemKey.UniqueId.ToString("B")));
			query.QueryOpt = (SPQueryOpt)1;
		}
		else
		{
			if (!int.TryParse(listItemKey.Id, out var result))
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The listitem id provided is not in the correct format")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(24700104u));
			}
			query.SingleItemId = result;
			query.QueryOpt = (SPQueryOpt)2;
			whereClause = new WhereClause(new ComparisonStatement<int>(ComparisonType.Equals, "ID", listItemKey.Id));
		}
		query.RowLimit = 1u;
		CamlQueryBuilder camlQueryBuilder = new CamlQueryBuilder();
		camlQueryBuilder.Where = whereClause;
		using CamlQueryBuilder camlQueryBuilder2 = camlQueryBuilder;
		query.Query = camlQueryBuilder2.ToString();
	}

	private void SetQueryForSingleItemByUniqueId(SPQuery query, Guid uniqueId)
	{
		WhereClause whereClause = new WhereClause(new ComparisonStatement<string>(ComparisonType.Equals, "UniqueId", uniqueId.ToString()));
		query.QueryOpt = (SPQueryOpt)1;
		query.RowLimit = 1u;
		CamlQueryBuilder camlQueryBuilder = new CamlQueryBuilder();
		camlQueryBuilder.Where = whereClause;
		using CamlQueryBuilder camlQueryBuilder2 = camlQueryBuilder;
		query.Query = camlQueryBuilder2.ToString();
	}

	private void SetQueryForSingleItemByPath(SPQuery query, string serverRelativeUrl)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		int num = serverRelativeUrl.LastIndexOf('/');
		if (num == -1)
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Path must contain at least one directory.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23725392u));
		}
		WhereClause whereClause = new WhereClause(new ComparisonStatement<string>(ComparisonType.Equals, "FileDirRef", serverRelativeUrl.Substring(0, num)), new ComparisonStatement<string>(ComparisonType.Equals, "FileLeafRef", serverRelativeUrl.Substring(num + 1)));
		query.RowLimit = 1u;
		CamlQueryBuilder camlQueryBuilder = new CamlQueryBuilder();
		camlQueryBuilder.Where = whereClause;
		using CamlQueryBuilder camlQueryBuilder2 = camlQueryBuilder;
		query.Query = camlQueryBuilder2.ToString();
	}

	private void SetViewFields(SPQuery query, ODataQueryOptions queryOptions)
	{
		SetViewFields(query, (IEnumerable<string>)camlFieldMapper.GetRequestedFieldNames(queryOptions));
	}

	private void SetViewFields(SPQuery query, IEnumerable<string> viewFields)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			using XmlWriter xmlWriter2 = XmlWriter.Create(stringBuilder2, new XmlWriterSettings
			{
				ConformanceLevel = ConformanceLevel.Fragment
			});
			foreach (string viewField in viewFields)
			{
				WriteFieldRefNode(xmlWriter, viewField);
				if (viewField.Contains("_x005f_"))
				{
					WriteProjectedFieldNode(xmlWriter2, viewField);
				}
			}
			xmlWriter.Flush();
			xmlWriter2.Flush();
		}
		query.ViewFields = stringBuilder.ToString();
		query.ProjectedFields = stringBuilder2.ToString();
	}

	private void SetRowLimit(SPQuery camlQuery, ODataQueryOptions queryOptions)
	{
		camlQuery.RowLimit = queryOptions.GetRowLimit(selma.Get<ISPSite>("ResourceHandle"));
	}

	private void SetPagingPosition(SPQuery camlQuery, ODataQueryOptions queryOptions)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SkipToken requestSkipToken = ODataQueryOptionsExtensions.GetRequestSkipToken(queryOptions);
		if (requestSkipToken != null && !string.IsNullOrEmpty(requestSkipToken.CustomPayload))
		{
			camlQuery.ListItemCollectionPosition = new SPListItemCollectionPosition(requestSkipToken.CustomPayload);
		}
	}

	private static void WriteFieldRefNode(XmlWriter xmlWriter, string fieldRefName)
	{
		xmlWriter.WriteStartElement("FieldRef");
		xmlWriter.WriteAttributeString("Name", fieldRefName);
		xmlWriter.WriteEndElement();
	}

	private static void WriteProjectedFieldNode(XmlWriter xmlWriter, string fieldName)
	{
		string[] array = fieldName.Split(new string[1] { "_x005f_" }, 2, StringSplitOptions.None);
		xmlWriter.WriteStartElement("Field");
		xmlWriter.WriteAttributeString("Name", fieldName);
		xmlWriter.WriteAttributeString("Type", "Lookup");
		xmlWriter.WriteAttributeString("FieldRef", array[0]);
		xmlWriter.WriteAttributeString("ShowField", array[1]);
		xmlWriter.WriteEndElement();
	}
}
