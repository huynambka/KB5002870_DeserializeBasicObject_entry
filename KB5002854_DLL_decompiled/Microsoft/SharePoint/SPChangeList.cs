using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeList", ServerTypeId = "{d3ef3368-ff71-4de1-867c-19693c781587}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeList : SPChange
{
	[Flags]
	private enum SPChangeListFlags
	{
		None = 0,
		SchemaUpdate = 1,
		IndexUpdateOrNoChange = 2
	}

	internal Guid RootFolderId => base.InternalUniqueId;

	[ClientCallable]
	public Guid WebId
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			return base.InternalWebId;
		}
	}

	[ClientCallable(Name = "ListId")]
	public Guid Id
	{
		[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ListId in the SPChangeCollection's ChangeFields is null.")]
		get
		{
			return base.InternalListId;
		}
	}

	[ClientCallable]
	public string Title
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return string.Empty;
			}
			if (base.List != null)
			{
				return base.List.Title;
			}
			return string.Empty;
		}
	}

	[ClientCallable(IsBeta = true)]
	public string Editor
	{
		get
		{
			if (base.Changes.RequireSecurityTrim)
			{
				return base.ModifiedBy;
			}
			return string.Empty;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal SPListTemplateType BaseTemplate
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return SPListTemplateType.NoListTemplate;
			}
			if (base.List != null)
			{
				return base.List.BaseTemplate;
			}
			return SPListTemplateType.NoListTemplate;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[PoundPercentUnsafe(ID = "61e8f771-f174-4c54-8e6d-01a8f007c269", AlternateNotImplemented = true)]
	internal string RootFolderUrl
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return string.Empty;
			}
			if (base.List != null)
			{
				return base.List.RootFolderUrl;
			}
			return string.Empty;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal bool Hidden
	{
		get
		{
			if (!base.Changes.RequireSecurityTrim || base.Changes.Web == null)
			{
				return false;
			}
			if (base.List != null)
			{
				return base.List.Hidden;
			}
			return false;
		}
	}

	[ClientCallable]
	public SPUser Creator
	{
		get
		{
			if (base.Changes.RequireSecurityTrim && base.Changes.Web != null && base.ChangeType == SPChangeType.Add)
			{
				if (base.Changes.Web.SiteUserInfoList.ItemCount > SPWeb.UserInfoListLargeLimit)
				{
					ULS.SendTraceTag(18638931u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UserInfo list is too large to fetch shared with user info at Web {0}, site {1}", base.Changes.Web.ID, base.Changes.Web.Site.ID);
					return null;
				}
				if (base.List != null)
				{
					return base.List.Creator;
				}
			}
			return null;
		}
	}

	public SPContentTypeId ContentTypeId => new SPContentTypeId((byte[])m_row[9]);

	internal bool SiteRestore
	{
		get
		{
			if (base.ChangeType != SPChangeType.Restore)
			{
				return false;
			}
			object obj = m_row[8];
			if (obj is DBNull)
			{
				object obj2 = m_row[6];
				if (obj2 is DBNull)
				{
					return true;
				}
				return false;
			}
			return ((int)obj & 1) != 0;
		}
	}

	internal bool IsSchemaUpdate
	{
		get
		{
			if (base.ChangeType == SPChangeType.Update && base.InternalInt1.HasValue)
			{
				return (base.InternalInt1.Value & 1) != 0;
			}
			return false;
		}
	}

	internal bool IsIndexUpdateOrNoChange
	{
		get
		{
			if (base.ChangeType == SPChangeType.Update && base.InternalInt1.HasValue)
			{
				return (base.InternalInt1.Value & 2) != 0;
			}
			return false;
		}
	}

	internal SPChangeList(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
