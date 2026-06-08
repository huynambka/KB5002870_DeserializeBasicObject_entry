using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(List), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", RequiredRight = ResourceRight.None, RESTfulQueryResultMethodName = "GetLists", ServerTypeId = "06D8463B-A0AC-4F5C-AA4C-F586835F7C3C", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ListEntitySet : IEnumerable<List>, IEnumerable
{
	private readonly Site m_site;

	private static readonly Guid AttemptListFilteringKillSwitch = Guid.Parse("03c06b48-5ccf-4e57-af45-c469e9237db4");

	public ListEntitySet(Site site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_site = site;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public List Create(IDictionary<string, object> list)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.AddListMonitoringData.APIName, TaggingUtilities.ReserveTag(22577558u), TaggingUtilities.ReserveTag(22577559u), TaggingUtilities.ReserveTag(22577560u));
		ISPListWrapper iSPListWrapper = null;
		try
		{
			if (list.TryGetValue("name", out var _))
			{
				throw new BadArgumentFileServiceException(MonitoringDataProvider.AddListMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Cannot define a 'name' for a list as it is assigned by the server. Instead, provide 'displayName'");
			}
			list.TryGetValue("description", out var value2);
			string description = (string)value2;
			list.TryGetValue("displayName", out var value3);
			string title = (string)value3;
			list.TryGetValue("list", out var value4);
			ListInfoFacet listInfoFacet = (ListInfoFacet)value4;
			SPListTemplateType templateType = (SPListTemplateType)100;
			if (listInfoFacet != null && listInfoFacet.Template != null)
			{
				templateType = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), listInfoFacet.Template, ignoreCase: true);
			}
			iSPListWrapper = m_site.WebWrapper.AddList(title, description, templateType);
			bool flag = false;
			if (listInfoFacet != null)
			{
				if (listInfoFacet.ContentTypesEnabledSpecified)
				{
					iSPListWrapper.ContentTypesEnabled = listInfoFacet.ContentTypesEnabled;
					flag = true;
				}
				if (listInfoFacet.HiddenSpecified)
				{
					iSPListWrapper.Hidden = listInfoFacet.Hidden;
					flag = true;
				}
			}
			list.TryGetValue("columns", out var value5);
			List<ColumnDefinition> list2 = value5 as List<ColumnDefinition>;
			if (list2 == null && value5 is List<Dictionary<string, IClientValue>> source)
			{
				list2 = source.Select((Dictionary<string, IClientValue> x) => new ColumnDefinition(x)).ToList();
			}
			if (list2 != null)
			{
				foreach (ColumnDefinition item in list2)
				{
					ISPFieldWrapper iSPFieldWrapper = null;
					if (item.Lookup != null)
					{
						iSPFieldWrapper = iSPListWrapper.AddLookupField(item.Name, Guid.Parse(item.Lookup.ListId), item.Required);
					}
					else
					{
						SPFieldType? type = item.Type;
						if (!type.HasValue)
						{
							throw new BadArgumentFileServiceException(MonitoringDataProvider.AddListMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Unable to determine type of provided column definition");
						}
						iSPFieldWrapper = iSPListWrapper.AddField(item.Name, type.GetValueOrDefault(), item.Required);
					}
					item.ApplyTo(iSPFieldWrapper);
					iSPFieldWrapper.Update();
				}
				flag = true;
			}
			if (flag)
			{
				iSPListWrapper.Update();
			}
			List result = new List(m_site, iSPListWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result;
		}
		catch (Exception e)
		{
			if (iSPListWrapper != null)
			{
				try
				{
					iSPListWrapper.Delete();
				}
				catch
				{
				}
			}
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.AddListMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public List GetById(string id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetListByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(19714818u), TaggingUtilities.ReserveTag(19714819u), TaggingUtilities.ReserveTag(19714820u));
		try
		{
			ISPListWrapper iSPListWrapper = null;
			if (Guid.TryParse(id, out var result))
			{
				iSPListWrapper = m_site.WebWrapper.GetList(result);
			}
			if (iSPListWrapper == null)
			{
				iSPListWrapper = m_site.WebWrapper.GetListByTitle(id);
			}
			if (iSPListWrapper == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified list was not found");
			}
			List result2 = new List(m_site, iSPListWrapper);
			iSPReliabilityMonitorWrapper.Success();
			return result2;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetListByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	public IEnumerator<List> GetEnumerator()
	{
		return Enumerable.Empty<List>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<List> GetLists(RESTfulQuery query)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.EnumerateListsMonitoringData.APIName, TaggingUtilities.ReserveTag(19714821u), TaggingUtilities.ReserveTag(19714822u), TaggingUtilities.ReserveTag(19714823u));
		try
		{
			string text = null;
			if (!FeatureHelper.Instance.IsKilled(AttemptListFilteringKillSwitch, "20180330", "AttemptListFilteringKillSwitch") && query.QueryableExpression != null)
			{
				EdmParserNode filter = query.QueryableExpression.Filter;
				if (filter != null)
				{
					if (!(filter.Exp1.Value == "displayName") || filter.TokenType != Tokens.Eq)
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.EnumerateListsMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The provided filter statement is not supported");
					}
					text = filter.Exp2.Value;
				}
			}
			RESTfulQueryResult<List> rESTfulQueryResult = null;
			if (text != null)
			{
				ISPListWrapper listByTitle = m_site.WebWrapper.GetListByTitle(text);
				rESTfulQueryResult = new RESTfulQueryResult<List>((listByTitle == null) ? Enumerable.Empty<List>() : new List[1]
				{
					new List(m_site, listByTitle)
				});
			}
			else
			{
				IEnumerable<List> enumerable = from x in m_site.WebWrapper.Lists
					select new List(m_site, x) into x
					where x.System == null || query.ShouldSelectProperty("system", excludeFromDefaultRetrieval: true)
					select x;
				rESTfulQueryResult = ManualSkipToken.FromQuery(query).ApplyToList(enumerable);
			}
			iSPReliabilityMonitorWrapper.Success();
			return rESTfulQueryResult;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.EnumerateListsMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}
}
