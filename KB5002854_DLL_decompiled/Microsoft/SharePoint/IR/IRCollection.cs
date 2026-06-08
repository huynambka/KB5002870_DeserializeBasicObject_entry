using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IR;

[DataContract]
internal class IRCollection : IRStorageEntityBase
{
	private Guid collectionId;

	private string title;

	private string coverId;

	private DateTime createdDateTime;

	private DateTime lastModifiedDateTime;

	private int childCount;

	[DataMember]
	internal Guid CollectionId
	{
		get
		{
			return collectionId;
		}
		set
		{
			collectionId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRCollection().CollectionId));
		}
	}

	[DataMember]
	internal string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRCollection().Title));
		}
	}

	[DataMember]
	internal string CoverId
	{
		get
		{
			return coverId;
		}
		set
		{
			coverId = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRCollection().CoverId));
		}
	}

	[DataMember]
	internal DateTime CreatedDateTime
	{
		get
		{
			return createdDateTime;
		}
		set
		{
			createdDateTime = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRCollection().CreatedDateTime));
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
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRCollection().LastModifiedDateTime));
		}
	}

	[DataMember]
	internal int ChildCount
	{
		get
		{
			return childCount;
		}
		set
		{
			childCount = value;
			base.ChangedFields.Add(ItemReferenceUtil.GetMemberName(() => new IRCollection().ChildCount));
		}
	}
}
