using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "WebInformationCollection", CollectionChildItemType = typeof(SPWebInformation), CollectionIndexerMethodClientName = "GetById", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{fddc4ee9-dc2e-444e-9d02-664c255da6f1}", SampleUrl = "{apiroot}/web/WebInfos")]
[SubsetCallableType]
internal class SPWebInformationCollection : SPBaseCollection
{
	private ArrayList m_restWebInfos;

	private bool m_isDirty;

	private Dictionary<Guid, int> m_webInfoIdToIndex;

	private SPWebCollection m_webs;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885216u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
			}
			return m_restWebInfos.Count;
		}
	}

	internal override bool IsDirty => m_isDirty;

	internal SPWebInformation this[int index]
	{
		get
		{
			if (m_isDirty)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(885217u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
			}
			return (SPWebInformation)m_restWebInfos[index];
		}
	}

	internal SPWebInformation this[[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(Name = "id")] Guid id]
	{
		[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$0", ErrorType = typeof(ArgumentException), Condition = "The web info specified by id does not exist.")]
		[ClientCallableExceptionConstraint(FixedId = "accessdenied", ErrorCode = 0, Condition = "The user does not have permissions to retrive an SPWebInformation.", ErrorType = typeof(UnauthorizedAccessException))]
		[ClientCallableMethod(Name = "GetById", ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
		get
		{
			if (m_webInfoIdToIndex.ContainsKey(id))
			{
				m_webInfoIdToIndex.TryGetValue(id, out var value);
				return this[value];
			}
			return null;
		}
	}

	internal SPWebInformationCollection(SPWebCollection webs)
	{
		if (webs == null)
		{
			throw new ArgumentNullException("webs");
		}
		m_webs = webs;
		m_restWebInfos = new ArrayList();
		m_webInfoIdToIndex = new Dictionary<Guid, int>();
	}

	internal override object ItemAtIndex(int i)
	{
		if (m_isDirty)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(885215u, ULSCat.msoulscat_WSS_General, "DirtyCollection");
		}
		return this[i];
	}

	internal void Add(SPWebInformation wi)
	{
		if (wi == null)
		{
			throw new ArgumentNullException("wi");
		}
		if (!m_webInfoIdToIndex.ContainsKey(wi.Id))
		{
			m_webInfoIdToIndex.Add(wi.Id, m_restWebInfos.Count);
			m_restWebInfos.Add(wi);
			return;
		}
		throw new ArgumentException(SPResource.GetString("InvalidArgsToRestWebInfo"));
	}

	internal override void Undirty()
	{
	}

	internal void Dirty()
	{
		m_isDirty = true;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, ResourceUsageHints = ResourceUsageHints.LongOperation)]
	internal SPWebInformation Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPWebInfoCreationInformation parameters)
	{
		SPWeb sPWeb = m_webs.Add(parameters.Url, parameters.Title, parameters.Description, parameters.Language, parameters.WebTemplate, parameters.UseUniquePermissions, bConvertIfThere: false);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(sPWeb);
			sPWeb.Update();
		}
		SPWebInformation sPWebInformation = new SPWebInformation(sPWeb.Created, sPWeb.Description, sPWeb.ID, sPWeb.Language, sPWeb.LastItemModifiedDate, sPWeb.Title, sPWeb.WebTemplateId, sPWeb.ServerRelativeUrl, sPWeb.WebTemplate, sPWeb.Configuration);
		Add(sPWebInformation);
		return sPWebInformation;
	}
}
