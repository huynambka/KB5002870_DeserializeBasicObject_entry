using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;

namespace Microsoft.Office.Server.Search.WebControls;

internal class FS14SortProvider : SortProvider
{
	public static string DefaultFASTSearchSortXML => "<?xml version=\"1.0\" encoding=\"utf-8\"?><ResultSorting xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\">   <SortableFields>    <SortableField SupportsSortDirection=\"false\" DefaultSortDirection=\"Ascending\" IsSS14RankProfile=\"false\" IsDefault=\"true\">      <FieldID>default</FieldID>      <Display>true</Display>      <DisplayText>" + StringResourceManager.GetString(LocStringId.SearchResultsSortingRanking) + "</DisplayText>    </SortableField>    <SortableField SupportsSortDirection=\"true\" DefaultSortDirection=\"Ascending\" IsSS14RankProfile=\"false\" IsDefault=\"false\" Type=\"Datetime\">      <FieldID>write</FieldID>      <Display>true</Display>      <DisplayText>" + StringResourceManager.GetString(LocStringId.SearchResultsSortingDate) + "</DisplayText>    </SortableField>  </SortableFields></ResultSorting>";

	public static string GetSortXml()
	{
		ResultSorting resultSorting = new ResultSorting();
		return ResultSorting.GetResultSortingXML(resultSorting);
	}

	internal override ResultSorting GetResultSorting()
	{
		ResultSorting resultSorting = new ResultSorting();
		SchemaContext val = null;
		try
		{
			val = GetSchemaContext();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684943975u, ULSCat.msoulscat_SEARCH_Admin, ex);
		}
		if (val != null)
		{
			try
			{
				FillRankProfiles(val, resultSorting);
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(1684943976u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Could not retrieve RankProfiles from FAST AdminOM(SchemaOM)!");
				resultSorting.SortableFields.Add(GetDefaultRankProfile());
			}
			try
			{
				FillSortFields(val, resultSorting);
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(1684943977u, ULSCat.msoulscat_SEARCH_Admin, ex3, "Could not retrieve Sortable Fields from FAST AdminOM(SchemaOM)!");
				resultSorting.SortableFields.Add(GetDefaultSortableFields());
			}
		}
		else
		{
			resultSorting.SortableFields.Add(GetDefaultRankProfile());
			resultSorting.SortableFields.Add(GetDefaultSortableFields());
		}
		return resultSorting;
	}

	private static void FillRankProfiles(SchemaContext sc, ResultSorting rs)
	{
		foreach (RankProfile item in (IEnumerable<RankProfile>)sc.Schema.AllRankProfiles)
		{
			rs.SortableFields.Add(new SortableField
			{
				DefaultSortDirection = SortDirection.Ascending,
				FieldID = item.Name,
				DisplayText = item.Name,
				IsSS14RankProfile = false,
				SupportsSortDirection = false
			});
		}
	}

	private static void FillSortFields(SchemaContext sc, ResultSorting rs)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		foreach (ManagedProperty item in (IEnumerable<ManagedProperty>)sc.Schema.AllManagedProperties)
		{
			if ((int)item.SortableType == 1 || (int)item.SortableType == 2)
			{
				rs.SortableFields.Add(new SortableField
				{
					DefaultSortDirection = SortDirection.Ascending,
					FieldID = item.Name,
					DisplayText = item.Name,
					IsSS14RankProfile = false,
					SupportsSortDirection = true,
					Type = item.Type
				});
			}
		}
	}

	private static SortableField GetDefaultRankProfile()
	{
		SortableField sortableField = new SortableField();
		sortableField.Display = false;
		sortableField.DisplayText = StringResourceManager.GetString(LocStringId.SearchResultsSortingRanking);
		sortableField.FieldID = "default";
		sortableField.SupportsSortDirection = false;
		return sortableField;
	}

	private static SortableField GetDefaultSortableFields()
	{
		SortableField sortableField = new SortableField();
		sortableField.DefaultSortDirection = SortDirection.Ascending;
		sortableField.Display = true;
		sortableField.DisplayText = StringResourceManager.GetString(LocStringId.SearchResultsSortingDate);
		sortableField.FieldID = "datetime";
		sortableField.SupportsSortDirection = true;
		return sortableField;
	}

	private static SchemaContext GetSchemaContext()
	{
		SPServiceContext current = SPServiceContext.Current;
		SPServiceApplicationProxy defaultProxy = current.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
		SearchServiceApplicationProxy searchServiceApplicationProxy = defaultProxy as SearchServiceApplicationProxy;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)searchServiceApplicationProxy && searchServiceApplicationProxy.FASTAdminProxy != null)
		{
			return searchServiceApplicationProxy.FASTAdminProxy.SchemaContext;
		}
		return null;
	}
}
