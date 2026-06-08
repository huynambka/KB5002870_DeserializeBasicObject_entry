using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[AttributeUsage(AttributeTargets.Field)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PersistedAttribute : Attribute
{
	private PersistedAttributeMergeType m_MergeType;

	private PersistedAttributeDemoteType m_DemoteType;

	public PersistedAttributeMergeType MergeType => m_MergeType;

	internal PersistedAttributeDemoteType DemoteType => m_DemoteType;

	public PersistedAttribute()
	{
	}

	public PersistedAttribute(PersistedAttributeMergeType MergeType)
	{
		m_MergeType = MergeType;
	}

	internal PersistedAttribute(PersistedAttributeDemoteType demoteType)
	{
		m_DemoteType = demoteType;
	}
}
