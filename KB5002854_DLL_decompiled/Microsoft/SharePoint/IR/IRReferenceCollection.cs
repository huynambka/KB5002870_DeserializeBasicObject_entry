using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR;

[DataContract]
internal class IRReferenceCollection : IRStorageEntityBase
{
	private Guid referenceCollectionId;

	private string collectionId;

	private string referenceId;

	private string role;

	private DateTime lastModifiedDateTime;

	private string createdByID;

	private string createdByDisplayName;

	private string createdBySipAddress;

	private Guid createdByTenantId;

	private string createdByTenantName;

	private DateTime createdByDateTime;

	[DataMember]
	internal Guid ReferenceCollectionId
	{
		get
		{
			return referenceCollectionId;
		}
		set
		{
			referenceCollectionId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().ReferenceCollectionId));
		}
	}

	[DataMember]
	internal string CollectionId
	{
		get
		{
			return collectionId;
		}
		set
		{
			collectionId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CollectionId));
		}
	}

	[DataMember]
	internal string ReferenceId
	{
		get
		{
			return referenceId;
		}
		set
		{
			referenceId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().ReferenceId));
		}
	}

	[DataMember]
	internal string Role
	{
		get
		{
			return role;
		}
		set
		{
			role = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().Role));
		}
	}

	[DataMember]
	internal DateTime LastModifiedDateTime
	{
		get
		{
			return lastModifiedDateTime;
		}
		set
		{
			lastModifiedDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().LastModifiedDateTime));
		}
	}

	[DataMember]
	internal string CreatedByID
	{
		get
		{
			return createdByID;
		}
		set
		{
			createdByID = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CreatedByID));
		}
	}

	[DataMember]
	internal string CreatedByDisplayName
	{
		get
		{
			return createdByDisplayName;
		}
		set
		{
			createdByDisplayName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CreatedByDisplayName));
		}
	}

	[DataMember]
	internal string CreatedBySipAddress
	{
		get
		{
			return createdBySipAddress;
		}
		set
		{
			createdBySipAddress = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CreatedBySipAddress));
		}
	}

	[DataMember]
	internal Guid CreatedByTenantId
	{
		get
		{
			return createdByTenantId;
		}
		set
		{
			createdByTenantId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CreatedByTenantId));
		}
	}

	[DataMember]
	internal string CreatedByTenantName
	{
		get
		{
			return createdByTenantName;
		}
		set
		{
			createdByTenantName = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CreatedByTenantName));
		}
	}

	[DataMember]
	internal DateTime CreatedByDateTime
	{
		get
		{
			return createdByDateTime;
		}
		set
		{
			createdByDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRReferenceCollection().CreatedByDateTime));
		}
	}

	public override Guid GetUinqueId()
	{
		return ReferenceCollectionId;
	}
}
