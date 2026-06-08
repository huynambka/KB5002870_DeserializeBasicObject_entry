using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal sealed class SharedGroup : SharedItem
{
	private Dictionary<string, TaxonomyRights> unprocessedPermissions;

	private SPAcl<TaxonomyRights> acl;

	private readonly ISecurityProvider securityProvider;

	private string description;

	private GroupType type;

	private string name;

	private List<int> termSetIds;

	private List<Guid> siteCollectionIds;

	private SharedUrlStringCollection siteCollectionUrls;

	internal override ItemType ItemType => ItemType.Group;

	internal SPAcl<TaxonomyRights> Acl
	{
		get
		{
			if (acl == null)
			{
				acl = new SPAcl<TaxonomyRights>();
			}
			EnsurePermissionDeserialized();
			return acl;
		}
	}

	internal Dictionary<string, TaxonomyRights> UnprocessedPermissions => unprocessedPermissions;

	internal string Description
	{
		get
		{
			return description;
		}
		set
		{
			EnsureItemNotInCache();
			description = value;
		}
	}

	internal GroupType Type
	{
		get
		{
			return type;
		}
		set
		{
			EnsureItemNotInCache();
			type = value;
		}
	}

	internal string Name
	{
		get
		{
			return name;
		}
		set
		{
			EnsureItemNotInCache();
			name = value;
		}
	}

	internal List<int> TermSetIds
	{
		get
		{
			if (termSetIds == null)
			{
				termSetIds = new List<int>();
			}
			return termSetIds;
		}
	}

	internal List<Guid> SiteCollectionIds
	{
		get
		{
			if (siteCollectionIds == null)
			{
				siteCollectionIds = new List<Guid>();
			}
			return siteCollectionIds;
		}
	}

	internal SharedUrlStringCollection SiteCollectionUrls
	{
		get
		{
			if (siteCollectionUrls == null)
			{
				siteCollectionUrls = new SharedUrlStringCollection();
			}
			return siteCollectionUrls;
		}
	}

	private SharedGroup()
	{
	}

	internal SharedGroup(IDataReader dataReader)
		: base(dataReader)
	{
		securityProvider = SecurityProvider.CreateDefaultSecurityProvider(base.PartitionId);
		Name = dataReader.GetString("a12");
		Type = (GroupType)dataReader.GetInt("a15");
		if (!dataReader.IsNull("a11"))
		{
			Description = dataReader.GetString("a11");
		}
		else
		{
			Description = string.Empty;
		}
	}

	internal SharedGroup(string name, int temporaryId, Guid siteGroupId, Guid uniqueGroupId)
		: base(temporaryId, siteGroupId, uniqueGroupId)
	{
		securityProvider = SecurityProvider.CreateDefaultSecurityProvider(base.PartitionId);
		Name = name;
		Description = string.Empty;
		acl = new SPAcl<TaxonomyRights>();
	}

	internal SharedGroup(SharedGroup source)
		: base(source)
	{
		securityProvider = source.securityProvider;
		Name = source.Name;
		Description = source.Description;
		Type = source.Type;
		termSetIds = CommonUtilities.Clone(source.termSetIds);
		siteCollectionIds = CommonUtilities.Clone(source.siteCollectionIds);
		siteCollectionUrls = new SharedUrlStringCollection();
		foreach (string siteCollectionUrl in source.SiteCollectionUrls)
		{
			siteCollectionUrls.Add(siteCollectionUrl);
		}
		acl = new SPAcl<TaxonomyRights>(source.Acl);
		if (source.UnprocessedPermissions != null && source.UnprocessedPermissions.Count > 0)
		{
			unprocessedPermissions = new Dictionary<string, TaxonomyRights>(source.UnprocessedPermissions);
		}
	}

	internal void DeletePermissions()
	{
		Security.DeletePermissions(acl);
	}

	internal void DeletePermissions(string principalName)
	{
		Security.DeletePermissions(principalName, acl);
	}

	internal void DeserializePermission(IDataReader reader)
	{
		securityProvider.DeserializePermission(reader, Acl, SiteCollectionIds, SiteCollectionUrls);
	}

	internal void DeferDeserializePermission(IDataReader reader)
	{
		string text = reader.GetString("a2");
		if (unprocessedPermissions == null)
		{
			unprocessedPermissions = new Dictionary<string, TaxonomyRights>();
		}
		Guid empty = Guid.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (text.StartsWith("SiteCollectionId:", StringComparison.Ordinal))
		{
			try
			{
				empty = new Guid(text.Substring("SiteCollectionId:".Length));
				if (!SiteCollectionIds.Contains(empty))
				{
					SiteCollectionIds.Add(empty);
				}
				return;
			}
			catch (FormatException)
			{
				return;
			}
		}
		if (text.StartsWith("SiteCollectionUrl:", StringComparison.OrdinalIgnoreCase))
		{
			string urlString = text.Substring("SiteCollectionUrl:".Length);
			SiteCollectionUrls.Add(urlString);
		}
		else if (!UnprocessedPermissions.ContainsKey(text))
		{
			TaxonomyRights value = (TaxonomyRights)checked((ulong)reader.GetInt("a4"));
			UnprocessedPermissions.Add(text, value);
		}
	}

	private void EnsurePermissionDeserialized()
	{
		if (UnprocessedPermissions != null && UnprocessedPermissions.Count > 0)
		{
			securityProvider.AddPermissions(acl, UnprocessedPermissions);
			UnprocessedPermissions.Clear();
		}
	}

	internal void DeserializeTermSetIds(IDataReader reader)
	{
		int item = reader.GetInt("a6");
		if (!TermSetIds.Contains(item))
		{
			TermSetIds.Add(item);
		}
	}

	internal override SharedItem GetClone()
	{
		return new SharedGroup(this);
	}

	internal void SetPermissions(string principalName, TaxonomyRights rights, bool doAppend)
	{
		EnsureItemNotInCache();
		securityProvider.SetPermissions(principalName, rights, doAppend, Acl);
	}

	internal override void SerializeToExternalFormat<T>(XmlWriter writer, SharedItemManager itemManager, SerializationContext<T> context, int clientLcid, int termSetId, string wssIds)
	{
		throw new NotImplementedException();
	}
}
