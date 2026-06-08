using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPEventElement : SPElementDefinition
{
	private delegate string GetSqlToUpdateEventReceiversForSite(SPSite site, byte[] sourceId, Guid SolutionId, SPEventReceiverSource sourceType);

	private delegate string GetSqlToUpdateEventReceiversForWeb(SPWeb web, byte[] sourceId, Guid SolutionId, SPEventReceiverSource sourceType);

	private delegate string GetSqlToUpdateEventReceiversForList(SPList list, byte[] sourceId, Guid SolutionId, SPEventReceiverSource sourceType);

	private SPEventReceiverDefinitionCollection m_eventReceivers;

	public static string RootTag => "Receivers";

	public string ListUrl => GetRootAttrVal("ListUrl");

	public bool RootWebOnly => GetRootAttrIsTrue("RootWebOnly");

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		switch (base.FeatureDefinition.Scope)
		{
		case SPFeatureScope.Site:
			if (SiteScopedReceivers())
			{
				UpdateEventReceiversForSite(site, sqlcmdAppendOnly, GetEventReceivers(site.RootWeb).GetSqlToAddEventReceiversToSite);
			}
			else
			{
				UpdateEventReceiversForWeb(site.RootWeb, sqlcmdAppendOnly, GetEventReceivers(site.RootWeb).GetSqlToAddEventReceiversToWeb);
			}
			break;
		case SPFeatureScope.Web:
		{
			if (RootWebOnly && !web.IsRootWeb)
			{
				ULS.SendTraceTag(1718513714u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Event Receivers in Feature '{0}' were not activated because current web is not the root web.", base.FeatureDefinition.Id.ToString("B"));
				break;
			}
			CheckTemplateId(out var templateIdExists, out var templateId);
			if (!templateIdExists)
			{
				if (ListUrl != null)
				{
					UpdateEventReceiversForList(web, sqlcmdAppendOnly, GetEventReceivers(web).GetSqlToAddEventReceiversToList, bThrowIfListNotFound: true);
				}
				else
				{
					UpdateEventReceiversForWeb(web, sqlcmdAppendOnly, GetEventReceivers(web).GetSqlToAddEventReceiversToWeb);
				}
				break;
			}
			if (ListUrl != null)
			{
				throw new SPException(SPResource.GetString("ElementHasBothTemplateIdAndUrl"));
			}
			UpdateEventReceiversForListTemplate(templateId, web, sqlcmdAppendOnly, GetEventReceivers(web).GetSqlToAddEventReceiversToList);
			break;
		}
		}
	}

	internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		switch (base.FeatureDefinition.Scope)
		{
		case SPFeatureScope.Site:
			if (SiteScopedReceivers())
			{
				UpdateEventReceiversForSite(site, sqlcmdAppendOnly, GetEventReceivers(site.RootWeb).GetSqlToDeleteEventReceiversFromSite);
			}
			else
			{
				UpdateEventReceiversForWeb(site.RootWeb, sqlcmdAppendOnly, GetEventReceivers(site.RootWeb).GetSqlToDeleteEventReceiversFromWeb);
			}
			break;
		case SPFeatureScope.Web:
		{
			if (RootWebOnly && !web.IsRootWeb)
			{
				ULS.SendTraceTag(1718513715u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping deactivation calls for Event Receivers in Feature '{0}' because current web is not the root web.", base.FeatureDefinition.Id.ToString("B"));
				break;
			}
			CheckTemplateId(out var templateIdExists, out var templateId);
			if (!templateIdExists)
			{
				if (ListUrl != null)
				{
					UpdateEventReceiversForList(web, sqlcmdAppendOnly, GetEventReceivers(web).GetSqlToDeleteEventReceiversFromList, bThrowIfListNotFound: false);
				}
				else
				{
					UpdateEventReceiversForWeb(web, sqlcmdAppendOnly, GetEventReceivers(web).GetSqlToDeleteEventReceiversFromWeb);
				}
			}
			else
			{
				UpdateEventReceiversForListTemplate(templateId, web, sqlcmdAppendOnly, GetEventReceivers(web).GetSqlToDeleteEventReceiversFromList);
			}
			break;
		}
		}
	}

	private void UpdateEventReceiversForSite(SPSite site, SPSqlCommand sqlcmdAppendOnly, GetSqlToUpdateEventReceiversForSite getSqlToUpdateEventReceiversForSite)
	{
		Guid solutionId = Guid.Empty;
		if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
		{
			solutionId = base.FeatureDefinition.SolutionId;
		}
		string strQuery = getSqlToUpdateEventReceiversForSite(site, base.FeatureDefinition.Id.ToByteArray(), solutionId, SPEventReceiverSource.Feature);
		sqlcmdAppendOnly.AppendQuery(strQuery);
	}

	private void UpdateEventReceiversForWeb(SPWeb web, SPSqlCommand sqlcmdAppendOnly, GetSqlToUpdateEventReceiversForWeb getSqlToUpdateEventReceiversForWeb)
	{
		Guid solutionId = Guid.Empty;
		if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
		{
			solutionId = base.FeatureDefinition.SolutionId;
		}
		string strQuery = getSqlToUpdateEventReceiversForWeb(web, base.FeatureDefinition.Id.ToByteArray(), solutionId, SPEventReceiverSource.Feature);
		sqlcmdAppendOnly.AppendQuery(strQuery);
	}

	private void UpdateEventReceiversForListTemplate(int templateId, SPWeb web, SPSqlCommand sqlcmdAppendOnly, GetSqlToUpdateEventReceiversForList getSqlToUpdateEventReceiversForList)
	{
		if (templateId == -1)
		{
			return;
		}
		Guid solutionId = Guid.Empty;
		if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
		{
			solutionId = base.FeatureDefinition.SolutionId;
		}
		SPListCollection lists = web.Lists;
		foreach (SPList item in lists)
		{
			if (item.BaseTemplate == (SPListTemplateType)templateId)
			{
				string strQuery = getSqlToUpdateEventReceiversForList(item, base.FeatureDefinition.Id.ToByteArray(), solutionId, SPEventReceiverSource.Feature);
				sqlcmdAppendOnly.AppendQuery(strQuery);
			}
		}
	}

	private void UpdateEventReceiversForList(SPWeb web, SPSqlCommand sqlcmdAppendOnly, GetSqlToUpdateEventReceiversForList getSqlToUpdateEventReceiversForList, bool bThrowIfListNotFound)
	{
		SPList sPList = null;
		string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(ListUrl);
		try
		{
			sPList = web.GetList(serverRelativeUrlFromUrl);
		}
		catch (FileNotFoundException)
		{
			if (bThrowIfListNotFound)
			{
				ULS.SendTraceTag(1668902707u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPEventElement.UpdateEventReceiversForList(). List '{0}' not found.", serverRelativeUrlFromUrl);
				string strMessage = SPResource.GetString("EventReceiverListDoesNotExist", ListUrl);
				throw new SPException(strMessage);
			}
			ULS.SendTraceTag(1668902708u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPEventElement.UpdateEventReceiversForList(). List '{0}' not found.", serverRelativeUrlFromUrl);
			return;
		}
		Guid solutionId = Guid.Empty;
		if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
		{
			solutionId = base.FeatureDefinition.SolutionId;
		}
		string strQuery = getSqlToUpdateEventReceiversForList(sPList, base.FeatureDefinition.Id.ToByteArray(), solutionId, SPEventReceiverSource.Feature);
		sqlcmdAppendOnly.AppendQuery(strQuery);
	}

	private bool SiteScopedReceivers()
	{
		bool result = true;
		string text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "Scope");
		if (!string.IsNullOrEmpty(text))
		{
			result = text switch
			{
				"Site" => true, 
				"Web" => false, 
				_ => throw new SPException(SPResource.GetString("InvalidReceiversScope", text)), 
			};
		}
		return result;
	}

	private void CheckTemplateId(out bool templateIdExists, out int templateId)
	{
		templateId = -1;
		string text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ListTemplateId");
		if (text == null)
		{
			templateIdExists = false;
			return;
		}
		templateIdExists = true;
		if (string.IsNullOrEmpty(text))
		{
			throw new SPException(SPResource.GetString("ReceiversElementMissingListTemplateId"));
		}
		templateId = int.Parse(text, CultureInfo.InvariantCulture);
	}

	private SPEventReceiverDefinitionCollection GetEventReceivers(SPWeb web)
	{
		if (m_eventReceivers == null)
		{
			m_eventReceivers = new SPEventReceiverDefinitionCollection(web, this);
		}
		return m_eventReceivers;
	}

	internal void AddEventReceiversForOneList(SPWeb web, SPList list)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		Guid solutionId = Guid.Empty;
		if (base.FeatureDefinition.SPFeatureDefinitionContext.ShouldRegisterSolutionIdWithEvents)
		{
			solutionId = base.FeatureDefinition.SolutionId;
		}
		string sqlToAddEventReceiversToList = GetEventReceivers(web).GetSqlToAddEventReceiversToList(list, base.FeatureDefinition.Id.ToByteArray(), solutionId, SPEventReceiverSource.Feature);
		if (!string.IsNullOrEmpty(sqlToAddEventReceiversToList))
		{
			sPSqlCommand.SetQuery(sqlToAddEventReceiversToList);
			web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			list.DirtyProps();
		}
	}
}
