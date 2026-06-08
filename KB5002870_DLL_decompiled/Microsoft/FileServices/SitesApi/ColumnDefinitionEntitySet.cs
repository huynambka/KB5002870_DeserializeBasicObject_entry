using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ServerTypeId = "7c646b4f-1cfe-4045-847d-67a116705406", ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(ColumnDefinition), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal class ColumnDefinitionEntitySet : IEnumerable<ColumnDefinition>, IEnumerable
{
	private readonly Uri m_parentUrlPath;

	private readonly ISPFieldWrapperSource m_spFieldWrapperSource;

	public ColumnDefinitionEntitySet(Uri parentUrlPath, ISPFieldWrapperSource spFieldWrapperSource)
	{
		if (spFieldWrapperSource == null)
		{
			throw new ArgumentNullException("spFieldWrapperSource");
		}
		m_parentUrlPath = parentUrlPath;
		m_spFieldWrapperSource = spFieldWrapperSource;
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnDefinition Create(ColumnDefinition columnDefinition)
	{
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.CreateListColumnMonitoringData.APIName, TaggingUtilities.ReserveTag(22586132u), TaggingUtilities.ReserveTag(22586133u), TaggingUtilities.ReserveTag(22586134u));
		try
		{
			ISPFieldWrapper iSPFieldWrapper = null;
			if (columnDefinition.Id != null)
			{
				ISPFieldWrapper iSPFieldWrapper2 = null;
				iSPFieldWrapper2 = ((!Guid.TryParse(columnDefinition.Id, out var result)) ? m_spFieldWrapperSource.GetAvailableField(columnDefinition.Id) : m_spFieldWrapperSource.GetAvailableField(result));
				if (iSPFieldWrapper2 == null)
				{
					throw new ItemNotFoundFileServiceException(MonitoringDataProvider.CreateListColumnMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified site column was not found");
				}
				iSPFieldWrapper = m_spFieldWrapperSource.AddField(iSPFieldWrapper2);
			}
			else
			{
				bool flag = false;
				if (columnDefinition.NameConflictBehavior != null)
				{
					switch (columnDefinition.NameConflictBehavior)
					{
					case "rename":
						flag = true;
						break;
					default:
						throw new BadArgumentFileServiceException(MonitoringDataProvider.CreateListColumnMonitoringData, exposeMessageToClient: true, isExpected: true, null, "An invalid @name.conflictBehavior value was provided");
					case "fail":
						break;
					}
				}
				if (string.IsNullOrEmpty(columnDefinition.Name))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.CreateListColumnMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Column name was not provided");
				}
				if (!flag && m_spFieldWrapperSource.GetField(columnDefinition.Name) != null)
				{
					throw new NameAlreadyExistsFileServiceException(MonitoringDataProvider.CreateListColumnMonitoringData, exposeMessageToClient: true, isExpected: true, null, "A field with the specified name already exists");
				}
				if (columnDefinition.Lookup != null)
				{
					iSPFieldWrapper = m_spFieldWrapperSource.AddLookupField(columnDefinition.Name, Guid.Parse(columnDefinition.Lookup.ListId), columnDefinition.Required);
				}
				else
				{
					SPFieldType? type = columnDefinition.Type;
					if (!type.HasValue)
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.CreateListColumnMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Unable to determine type of provided column definition");
					}
					iSPFieldWrapper = m_spFieldWrapperSource.AddField(columnDefinition.Name, type.GetValueOrDefault(), columnDefinition.Required);
				}
				columnDefinition.ApplyTo(iSPFieldWrapper);
				iSPFieldWrapper.Update();
			}
			m_spFieldWrapperSource.Update();
			ColumnDefinition result2 = new ColumnDefinition(m_parentUrlPath, iSPFieldWrapper, m_spFieldWrapperSource);
			iSPReliabilityMonitorWrapper.Success();
			return result2;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.CreateListColumnMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public ColumnDefinition GetById(string id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetListColumnByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(22586135u), TaggingUtilities.ReserveTag(22586136u), TaggingUtilities.ReserveTag(22586137u));
		try
		{
			ISPFieldWrapper iSPFieldWrapper = null;
			iSPFieldWrapper = ((!Guid.TryParse(id, out var result)) ? m_spFieldWrapperSource.GetField(id) : m_spFieldWrapperSource.GetField(result));
			if (iSPFieldWrapper == null)
			{
				throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetListItemByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "The specified column was not found");
			}
			ColumnDefinition result2 = new ColumnDefinition(m_parentUrlPath, iSPFieldWrapper, m_spFieldWrapperSource);
			iSPReliabilityMonitorWrapper.Success();
			return result2;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetListItemByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	IEnumerator<ColumnDefinition> IEnumerable<ColumnDefinition>.GetEnumerator()
	{
		return Enumerable.Empty<ColumnDefinition>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<ListItem>().GetEnumerator();
	}

	internal RESTfulQueryResult<ColumnDefinition> GetRESTfulQueryResult(RESTfulQuery query)
	{
		return new RESTfulQueryResult<ColumnDefinition>(from x in m_spFieldWrapperSource.Fields
			select new ColumnDefinition(m_parentUrlPath, x, m_spFieldWrapperSource) into x
			where !x.Hidden || query.ShouldSelectProperty("hidden", excludeFromDefaultRetrieval: true)
			select x);
	}
}
