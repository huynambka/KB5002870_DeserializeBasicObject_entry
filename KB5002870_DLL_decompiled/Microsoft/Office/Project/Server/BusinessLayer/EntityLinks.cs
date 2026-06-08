using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EntityLinks : BusinessObject
{
	private struct LinkCountInfo
	{
		public Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType LinkType;

		public int Count;
	}

	internal const int MAX_ENTITY_LINKS_PER_ENTITY = 20;

	internal const int MAX_URL_LENGTH_BYTES = 2048;

	internal const int MAX_LABEL_LENGTH = 255;

	internal static string[] ValidUrlSchemes = new string[2]
	{
		Uri.UriSchemeHttp,
		Uri.UriSchemeHttps
	};

	internal static Dictionary<Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType, int> PerEntityLinkLimitByLinkType = new Dictionary<Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType, int> { 
	{
		Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType.Plan,
		1
	} };

	internal virtual bool IsEntityLinksFlightEnabled => Flighting.IsFlightEnabled(_context, ExpFeatureId.ProjectServer_GroupsIntegrationApiSupport);

	public EntityLinks(IPlatformContext context)
		: base(context)
	{
	}

	internal void ThrowIfEntityLinksNotSupported()
	{
		bool isEntityLinksFlightEnabled = IsEntityLinksFlightEnabled;
		if (!isEntityLinksFlightEnabled)
		{
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(19519449u, ULSCat.msoulscat_PS_ProjectServerGeneral, ProjectUsageLogging.Action.Enter, ProjectUsageLogging.Entity.Project, "CSOM", string.Format("Attempt to access EntityLinks with flight {0} and DB Upgrade present", isEntityLinksFlightEnabled ? "enabled" : "disabled"));
			throw new NotImplementedException();
		}
	}

	public EntityLinksDataSet ReadEntityLinksForEntities(Guid[] entityUids)
	{
		ThrowIfEntityLinksNotSupported();
		if (entityUids == null)
		{
			throw new ArgumentNullException("entityUids");
		}
		ISet<Guid> set = entityUids.ToSet();
		if (set.Count != 0)
		{
			return _context.Dal.EntityLink.ReadEntityLinksForEntities(set);
		}
		return new EntityLinksDataSet();
	}

	public void AddDeleteEntityLinksForProjects(EntityLinksDataSet dataset)
	{
		ThrowIfEntityLinksNotSupported();
		if (!ValidateInputDataSetAndGetAddsAndDeletes(dataset, out var adds, out var deletes))
		{
			throw new InvalidOperationException("Null or malformed dataset");
		}
		if (!CanManageEntityLinksForProjects(_context, adds.Concat(deletes)))
		{
			_context.Error.AddGeneralErrorTag(19519450u, ULSCat.msoulscat_PS_ProjectSecurity, "Insufficient permissions to manage links to entities on one or more of the requested projects", PSErrorID.GeneralSecurityAccessDenied);
		}
		else
		{
			CreateDeleteEntityLinks(adds, deletes);
		}
	}

	public void AddDeleteEntityLinksForChildEntitiesOfProject(Guid projectUid, EntityLinksDataSet dataset)
	{
		ThrowIfEntityLinksNotSupported();
		if (!ValidateInputDataSetAndGetAddsAndDeletes(dataset, out var adds, out var deletes))
		{
			throw new InvalidOperationException("Null or malformed dataset");
		}
		if (adds.Any() || deletes.Any())
		{
			if (!CanManageEntityLinksForProjectChildEntities(_context, projectUid))
			{
				_context.Error.AddGeneralErrorTag(19519451u, ULSCat.msoulscat_PS_ProjectSecurity, "Current user does not have rights to manage links to entities on objects within project " + projectUid, PSErrorID.GeneralSecurityAccessDenied);
			}
			else
			{
				CreateDeleteEntityLinks(adds, deletes);
			}
		}
	}

	private void CreateDeleteEntityLinks(IEnumerable<EntityLinksDataSet.EntityLinksRow> addRows, IEnumerable<EntityLinksDataSet.EntityLinksRow> deleteRows)
	{
		if (!ValidateLinks(addRows))
		{
			return;
		}
		ISet<Guid> entityUids = addRows.ToSet((EntityLinksDataSet.EntityLinksRow row) => row.ENTITY_UID);
		ISet<Guid> deleteLinkUids = deleteRows.ToSet((EntityLinksDataSet.EntityLinksRow row) => (Guid)row["ENTITY_LINK_UID", DataRowVersion.Original]);
		IDictionary<Guid, LinkCountInfo[]> linkCountsByEntityId = null;
		_context.Dal.Transact(delegate
		{
			if (deleteLinkUids != null && deleteLinkUids.Any())
			{
				_context.Dal.EntityLink.DeleteEntityLinks(deleteLinkUids);
			}
			if (addRows != null && addRows.Any())
			{
				_context.Dal.EntityLink.CreateEntityLinks(addRows.Select((EntityLinksDataSet.EntityLinksRow row) => row.ToUdt2()));
				DataSet dataSet = _context.Dal.EntityLink.ReadLinkCountsForEntities(entityUids);
				linkCountsByEntityId = (from row in dataSet.Tables[0].Rows.OfType<DataRow>()
					group new LinkCountInfo
					{
						LinkType = (Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType)row.Field<short>("PROPERTY_TYPE"),
						Count = row.Field<int>("ENTITY_LINK_COUNT")
					} by row.Field<Guid>("ENTITY_UID")).ToDictionary((IGrouping<Guid, LinkCountInfo> grp) => grp.Key, (IGrouping<Guid, LinkCountInfo> grp) => grp.ToArray());
				foreach (KeyValuePair<Guid, LinkCountInfo[]> item in linkCountsByEntityId)
				{
					int num = 0;
					LinkCountInfo[] value = item.Value;
					for (int num2 = 0; num2 < value.Length; num2++)
					{
						LinkCountInfo linkCountInfo = value[num2];
						if (ExceedsMaxLinkCountForLinkType(linkCountInfo.LinkType, linkCountInfo.Count, out var limit))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Exceeded maximum allowable links {0} for link type {1}.", new object[2] { limit, linkCountInfo.LinkType }));
						}
						num += linkCountInfo.Count;
					}
					if (num > 20)
					{
						throw new InvalidOperationException("Cannot create more than " + 20 + " links on an entity.");
					}
				}
			}
		}, delegate
		{
			AddMaxLinkCapacityExceededErrorsToContext(linkCountsByEntityId);
		});
	}

	internal static bool CanManageEntityLinksForProjectChildEntities(IPlatformContext context, Guid projectUid)
	{
		Guid[] source = new Guid[2]
		{
			PSSecurityCategoryPermission.CreateObjectLinks,
			PSSecurityCategoryPermission.SaveProject
		};
		PermissionBitmask projPermissions = context.Security.GetProjectPermissions(projectUid);
		return source.Any((Guid perm) => projPermissions[perm]);
	}

	internal static bool CanManageEntityLinksForProjects(IPlatformContext context, IEnumerable<EntityLinksDataSet.EntityLinksRow> addedOrDeletedRows)
	{
		Dictionary<Guid, IEnumerable<Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType>> dictionary = (from linkRow in addedOrDeletedRows.OfType<EntityLinksDataSet.EntityLinksRow>()
			group linkRow by (linkRow.RowState != DataRowState.Deleted) ? linkRow.ENTITY_UID : ((Guid)linkRow["ENTITY_UID", DataRowVersion.Original])).ToDictionary((IGrouping<Guid, EntityLinksDataSet.EntityLinksRow> grp) => grp.Key, (IGrouping<Guid, EntityLinksDataSet.EntityLinksRow> grp) => grp.Select((EntityLinksDataSet.EntityLinksRow link) => (Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType)((link.RowState != DataRowState.Deleted) ? link.PROPERTY_TYPE : ((short)link["PROPERTY_TYPE", DataRowVersion.Original]))).Distinct());
		IDictionary<Guid, PermissionBitmask> projectPermissions = context.Security.GetProjectPermissions(dictionary.Keys.ToSet());
		foreach (KeyValuePair<Guid, IEnumerable<Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType>> item in dictionary)
		{
			if (!projectPermissions.TryGetValue(item.Key, out var value))
			{
				context.Error.AddGeneralErrorTag(19519452u, ULSCat.msoulscat_PS_ProjectSecurity, "Current user does not have rights to project " + item.Key, PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
			if (!value[PSSecurityCategoryPermission.SaveProject] && item.Value.Any((Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType type) => type == Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType.Group))
			{
				context.Error.AddGeneralErrorTag(19519453u, ULSCat.msoulscat_PS_ProjectSecurity, "Current user does not have rights to associate a " + Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType.Group.ToInvariantString() + " + to project " + item.Key, PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
			if (!value[PSSecurityCategoryPermission.CreateObjectLinks] && !value[PSSecurityCategoryPermission.SaveProject])
			{
				context.Error.AddGeneralErrorTag(19519454u, ULSCat.msoulscat_PS_ProjectSecurity, "Current user does not have rights to associate items to project" + item.Key, PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
		}
		return true;
	}

	internal static bool ValidateInputDataSetAndGetAddsAndDeletes(EntityLinksDataSet dataset, out IEnumerable<EntityLinksDataSet.EntityLinksRow> adds, out IEnumerable<EntityLinksDataSet.EntityLinksRow> deletes)
	{
		adds = (deletes = null);
		if (dataset == null || dataset.EntityLinks == null)
		{
			return false;
		}
		EntityLinksDataSet entityLinksDataSet = (dataset.GetChanges() as EntityLinksDataSet) ?? new EntityLinksDataSet();
		Dictionary<DataRowState, IEnumerable<EntityLinksDataSet.EntityLinksRow>> dictionary = (from row in entityLinksDataSet.EntityLinks.Rows.OfType<EntityLinksDataSet.EntityLinksRow>()
			group row by row.RowState).ToDictionary((IGrouping<DataRowState, EntityLinksDataSet.EntityLinksRow> grp) => grp.Key, (IGrouping<DataRowState, EntityLinksDataSet.EntityLinksRow> grp) => grp.AsEnumerable());
		if (dictionary.ContainsKey(DataRowState.Modified))
		{
			throw new NotSupportedException("Can only add or delete entity links");
		}
		adds = (dictionary.TryGetValue(DataRowState.Added, out adds) ? adds.ToArray() : new EntityLinksDataSet.EntityLinksRow[0]);
		deletes = (dictionary.TryGetValue(DataRowState.Deleted, out deletes) ? deletes.ToArray() : new EntityLinksDataSet.EntityLinksRow[0]);
		return true;
	}

	private void AddMaxLinkCapacityExceededErrorsToContext(IDictionary<Guid, LinkCountInfo[]> linkCountsByEntityId)
	{
		if (linkCountsByEntityId == null)
		{
			return;
		}
		foreach (KeyValuePair<Guid, LinkCountInfo[]> item in linkCountsByEntityId)
		{
			int num = 0;
			LinkCountInfo[] value = item.Value;
			for (int i = 0; i < value.Length; i++)
			{
				LinkCountInfo linkCountInfo = value[i];
				if (ExceedsMaxLinkCountForLinkType(linkCountInfo.LinkType, linkCountInfo.Count, out var limit))
				{
					string name = $"Adding link of type {linkCountInfo.LinkType} for entity {item.Key} will result in {linkCountInfo.Count} links of that type, which exceeds the maximum number allowed per entity ({limit}).";
					_context.Error.AddGeneralErrorTag(22824146u, ULSCat.msoulscat_PS_ProjectServerGeneral, name, PSErrorID.EntityLinkMaxLinksLimitReached);
				}
				num += linkCountInfo.Count;
			}
			if (num > 20)
			{
				string name2 = $"Adding links for entity {item.Key} will result in {num} links, which exceeds the maximum number of allowed links ({20}) for the entity.";
				_context.Error.AddGeneralErrorTag(19519455u, ULSCat.msoulscat_PS_ProjectServerGeneral, name2, PSErrorID.EntityLinkMaxLinksLimitReached);
			}
		}
	}

	internal bool ValidateLinks(IEnumerable<EntityLinksDataSet.EntityLinksRow> entityLinkRows)
	{
		if (entityLinkRows == null)
		{
			return true;
		}
		bool flag = true;
		foreach (EntityLinksDataSet.EntityLinksRow entityLinkRow in entityLinkRows)
		{
			flag &= ValidateLinkUrl(entityLinkRow);
			flag &= ValidateLinkLabel(entityLinkRow);
		}
		return flag;
	}

	internal bool ValidateLinkUrl(EntityLinksDataSet.EntityLinksRow linkRow)
	{
		Guid eNTITY_UID = linkRow.ENTITY_UID;
		string pROPERTY_VALUE = linkRow.PROPERTY_VALUE;
		string text = string.Format(CultureInfo.InvariantCulture, "ValidateLinkUrl for entity {0}.", new object[1] { eNTITY_UID });
		if (string.IsNullOrWhiteSpace(pROPERTY_VALUE) || !Uri.IsWellFormedUriString(pROPERTY_VALUE, UriKind.Absolute) || !Uri.TryCreate(pROPERTY_VALUE, UriKind.Absolute, out var result))
		{
			_context.AddGeneralErrorTag(19519456u, ULSCat.msoulscat_PS_ProjectServerGeneral, text, PSErrorID.EntityLinkInvalidLinkUrl);
			return false;
		}
		if (!Uri.CheckSchemeName(result.Scheme) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps))
		{
			string name = string.Format(CultureInfo.InvariantCulture, "{0} Valid schemes are: {1}", new object[2]
			{
				text,
				string.Join(", ", ValidUrlSchemes)
			});
			_context.AddGeneralErrorTag(19519457u, ULSCat.msoulscat_PS_ProjectServerGeneral, name, PSErrorID.EntityLinkUrlInvalidScheme);
			return false;
		}
		if (pROPERTY_VALUE.Length > 2048)
		{
			string name2 = string.Format(CultureInfo.InvariantCulture, "{0} Url exceeds max length of {1} bytes", new object[2] { text, 2048 });
			_context.AddGeneralErrorTag(19519458u, ULSCat.msoulscat_PS_ProjectServerGeneral, name2, PSErrorID.EntityLinkUrlExceedsMaxLength);
			return false;
		}
		return true;
	}

	internal bool ValidateLinkLabel(EntityLinksDataSet.EntityLinksRow linkRow)
	{
		if (!linkRow.IsENTITY_LINK_LABELNull() && linkRow.ENTITY_LINK_LABEL.Length > 255)
		{
			string name = string.Format(CultureInfo.InvariantCulture, "ValidateLinkLabel for entity {0}. Label exceeds max length of {1} bytes", new object[2] { linkRow.ENTITY_UID, 255 });
			_context.AddGeneralErrorTag(20489286u, ULSCat.msoulscat_PS_ProjectServerGeneral, name, PSErrorID.EntityLinkLabelExceedsMaxLength);
			return false;
		}
		return true;
	}

	private static bool ExceedsMaxLinkCountForLinkType(Microsoft.Office.Project.Server.Library.EntityLinks.EntityLinkType linkType, int linkCount, out int limit)
	{
		bool flag = PerEntityLinkLimitByLinkType.TryGetValue(linkType, out limit);
		if (!flag || linkCount <= limit)
		{
			limit = -1;
		}
		return flag;
	}
}
