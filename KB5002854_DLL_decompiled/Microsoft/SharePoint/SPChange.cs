using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Change", ServerTypeId = "{c717121b-f82f-4afb-a2b7-25f67522120f}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
public class SPChange
{
	[Flags]
	internal enum RestoreFlags
	{
		None = 0,
		SiteRestore = 1
	}

	private SPChangeCollection m_changes;

	internal object[] m_row;

	private SPList m_list;

	internal SPChangeCollection Changes => m_changes;

	[ClientCallable]
	public SPChangeType ChangeType => (SPChangeCollection.SPChangeTypeSQL)((int)m_row[11] & -4096) switch
	{
		SPChangeCollection.SPChangeTypeSQL.Add => SPChangeType.Add, 
		SPChangeCollection.SPChangeTypeSQL.Modify => SPChangeType.Update, 
		SPChangeCollection.SPChangeTypeSQL.Delete => SPChangeType.Delete, 
		SPChangeCollection.SPChangeTypeSQL.Rename => SPChangeType.Rename, 
		SPChangeCollection.SPChangeTypeSQL.MoveAway => SPChangeType.MoveAway, 
		SPChangeCollection.SPChangeTypeSQL.MoveInto => SPChangeType.MoveInto, 
		SPChangeCollection.SPChangeTypeSQL.Restore => SPChangeType.Restore, 
		SPChangeCollection.SPChangeTypeSQL.RoleAdd => SPChangeType.RoleAdd, 
		SPChangeCollection.SPChangeTypeSQL.RoleDelete => SPChangeType.RoleDelete, 
		SPChangeCollection.SPChangeTypeSQL.RoleUpdate => SPChangeType.RoleUpdate, 
		SPChangeCollection.SPChangeTypeSQL.AssignmentAdd => SPChangeType.AssignmentAdd, 
		SPChangeCollection.SPChangeTypeSQL.AssignmentDelete => SPChangeType.AssignmentDelete, 
		SPChangeCollection.SPChangeTypeSQL.MemberAdd => SPChangeType.MemberAdd, 
		SPChangeCollection.SPChangeTypeSQL.MemberDelete => SPChangeType.MemberDelete, 
		SPChangeCollection.SPChangeTypeSQL.SystemModify => SPChangeType.SystemUpdate, 
		SPChangeCollection.SPChangeTypeSQL.Navigation => SPChangeType.Navigation, 
		SPChangeCollection.SPChangeTypeSQL.ScopeAdd => SPChangeType.ScopeAdd, 
		SPChangeCollection.SPChangeTypeSQL.ScopeDelete => SPChangeType.ScopeDelete, 
		SPChangeCollection.SPChangeTypeSQL.ListContentTypeAdd => SPChangeType.ListContentTypeAdd, 
		SPChangeCollection.SPChangeTypeSQL.ListContentTypeDelete => SPChangeType.ListContentTypeDelete, 
		SPChangeCollection.SPChangeTypeSQL.Dirty => SPChangeType.Dirty, 
		SPChangeCollection.SPChangeTypeSQL.Activity => SPChangeType.Activity, 
		_ => throw new NotSupportedException(), 
	};

	[ClientCallable]
	public Guid SiteId => (Guid)m_row[2];

	[ClientCallable]
	public DateTime Time => DateTime.SpecifyKind((DateTime)m_row[13], DateTimeKind.Utc);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal string RelativeTime
	{
		get
		{
			if (Changes.Web == null || SPContext.Current == null)
			{
				return string.Empty;
			}
			return SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(Changes.Web, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(Time), bIncludeTime: true);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
	protected SPList List
	{
		get
		{
			if (m_list == null && Changes.Web != null && Changes.RequireSecurityTrim)
			{
				m_list = Changes.Web.Lists.GetListById(InternalListId, bThrowException: false);
			}
			return m_list;
		}
	}

	[ClientCallable]
	public SPChangeToken ChangeToken => new SPChangeToken(this);

	internal long ChangeNumber => (long)m_row[1];

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
	protected Guid InternalWebId
	{
		get
		{
			object obj = m_row[3];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
	protected Guid InternalListId
	{
		get
		{
			object obj = m_row[4];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
	protected Guid InternalUniqueId
	{
		get
		{
			object obj = m_row[6];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (Guid)obj;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
	protected string InternalUrl
	{
		get
		{
			object obj = m_row[10];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (string)obj;
		}
	}

	internal string ItemName
	{
		get
		{
			object obj = m_row[25];
			if (obj is DBNull)
			{
				throw new NotSupportedException();
			}
			return (string)obj;
		}
	}

	internal SPResourcePath Url
	{
		get
		{
			object obj = m_row[10];
			if (obj is DBNull)
			{
				return SPResourcePath.EmptyPath;
			}
			string path = (string)obj;
			return SPResourcePath.FromDecodedUrl(path);
		}
	}

	internal string ModifiedBy
	{
		get
		{
			if ((long)m_row.Length <= 18L)
			{
				return null;
			}
			object obj = m_row[18];
			if (obj is DBNull)
			{
				return null;
			}
			return (string)obj;
		}
	}

	internal int InternalModifiedById
	{
		get
		{
			if ((long)m_row.Length <= 27L)
			{
				return 0;
			}
			object obj = m_row[27];
			if (obj is DBNull)
			{
				return 0;
			}
			return (int)obj;
		}
	}

	internal Guid? DocClientId
	{
		get
		{
			if (!TryGetClientId(out var g))
			{
				return null;
			}
			return g;
		}
	}

	public Guid? CorrelationId
	{
		get
		{
			if ((long)m_row.Length <= 19L)
			{
				return null;
			}
			object obj = m_row[19];
			if (obj is DBNull)
			{
				return null;
			}
			return (Guid)obj;
		}
	}

	internal Guid OriginatorId
	{
		get
		{
			if ((long)m_row.Length <= 21L)
			{
				return Guid.Empty;
			}
			object obj = m_row[21];
			if (!(obj is DBNull))
			{
				return (Guid)obj;
			}
			return Guid.Empty;
		}
	}

	internal int? InternalInt0
	{
		get
		{
			object obj = m_row[8];
			if (!(obj is DBNull))
			{
				return (int)obj;
			}
			return null;
		}
	}

	internal int? InternalInt1
	{
		get
		{
			object obj = m_row[14];
			if (!(obj is DBNull))
			{
				return (int)obj;
			}
			return null;
		}
	}

	internal DateTime ChangeTime => DateTime.SpecifyKind((DateTime)m_row[0], DateTimeKind.Utc);

	internal int? InternalInt2
	{
		get
		{
			if ((long)m_row.Length <= 26L)
			{
				return null;
			}
			object obj = m_row[26];
			if (!(obj is DBNull))
			{
				return (int)obj;
			}
			return null;
		}
	}

	internal SPChange(SPChangeCollection changes, object[] row)
	{
		m_changes = changes;
		m_row = row;
	}

	internal SPChange(SPChangeCollection changes, ArrayList rows, int rowIndex)
	{
		m_changes = changes;
		m_row = (object[])rows[rowIndex];
	}

	internal bool TryGetClientId(out Guid g)
	{
		g = Guid.Empty;
		if (m_row[15] == null || m_row[15] is DBNull)
		{
			return false;
		}
		byte[] array = (byte[])m_row[15];
		if (array == null || array.Length == 0)
		{
			return false;
		}
		try
		{
			g = new Guid(array);
			return true;
		}
		catch (ArgumentNullException)
		{
			return false;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}
}
