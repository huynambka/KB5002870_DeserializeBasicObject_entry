using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012C4 RID: 4804
	[SubsetCallableType(ForcePolymorphicForReturnTypes = true)]
	[ClientCallableType(Name = "Change", ServerTypeId = "{c717121b-f82f-4afb-a2b7-25f67522120f}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPChange
	{
		// Token: 0x0600BDED RID: 48621 RVA: 0x004CF76F File Offset: 0x004CD96F
		internal SPChange(SPChangeCollection changes, object[] row)
		{
			this.m_changes = changes;
			this.m_row = row;
		}

		// Token: 0x0600BDEE RID: 48622 RVA: 0x004CF785 File Offset: 0x004CD985
		internal SPChange(SPChangeCollection changes, ArrayList rows, int rowIndex)
		{
			this.m_changes = changes;
			this.m_row = (object[])rows[rowIndex];
		}

		// Token: 0x170038B0 RID: 14512
		// (get) Token: 0x0600BDEF RID: 48623 RVA: 0x004CF7A6 File Offset: 0x004CD9A6
		internal SPChangeCollection Changes
		{
			get
			{
				return this.m_changes;
			}
		}

		// Token: 0x170038B1 RID: 14513
		// (get) Token: 0x0600BDF0 RID: 48624 RVA: 0x004CF7B0 File Offset: 0x004CD9B0
		[ClientCallable]
		public SPChangeType ChangeType
		{
			get
			{
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL = (SPChangeCollection.SPChangeTypeSQL)((int)this.m_row[(int)((UIntPtr)11)] & -4096);
				SPChangeCollection.SPChangeTypeSQL spchangeTypeSQL2 = spchangeTypeSQL;
				if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.SystemModify)
				{
					if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.Rename)
					{
						if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.Add)
						{
							if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Activity)
							{
								return SPChangeType.Activity;
							}
							if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Add)
							{
								return SPChangeType.Add;
							}
						}
						else
						{
							if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Modify)
							{
								return SPChangeType.Update;
							}
							if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Delete)
							{
								return SPChangeType.Delete;
							}
							if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Rename)
							{
								return SPChangeType.Rename;
							}
						}
					}
					else if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.RoleAdd)
					{
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.MoveInto)
						{
							return SPChangeType.MoveInto;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Restore)
						{
							return SPChangeType.Restore;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.RoleAdd)
						{
							return SPChangeType.RoleAdd;
						}
					}
					else
					{
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.AssignmentAdd)
						{
							return SPChangeType.AssignmentAdd;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.ScopeAdd)
						{
							return SPChangeType.ScopeAdd;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.SystemModify)
						{
							return SPChangeType.SystemUpdate;
						}
					}
				}
				else if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.AssignmentDelete)
				{
					if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.MemberDelete)
					{
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.MemberAdd)
						{
							return SPChangeType.MemberAdd;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.MemberDelete)
						{
							return SPChangeType.MemberDelete;
						}
					}
					else
					{
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.RoleDelete)
						{
							return SPChangeType.RoleDelete;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.RoleUpdate)
						{
							return SPChangeType.RoleUpdate;
						}
						if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.AssignmentDelete)
						{
							return SPChangeType.AssignmentDelete;
						}
					}
				}
				else if (spchangeTypeSQL2 <= SPChangeCollection.SPChangeTypeSQL.Navigation)
				{
					if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.ScopeDelete)
					{
						return SPChangeType.ScopeDelete;
					}
					if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.MoveAway)
					{
						return SPChangeType.MoveAway;
					}
					if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Navigation)
					{
						return SPChangeType.Navigation;
					}
				}
				else
				{
					if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.ListContentTypeAdd)
					{
						return SPChangeType.ListContentTypeAdd;
					}
					if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.ListContentTypeDelete)
					{
						return SPChangeType.ListContentTypeDelete;
					}
					if (spchangeTypeSQL2 == SPChangeCollection.SPChangeTypeSQL.Dirty)
					{
						return SPChangeType.Dirty;
					}
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x170038B2 RID: 14514
		// (get) Token: 0x0600BDF1 RID: 48625 RVA: 0x004CF93F File Offset: 0x004CDB3F
		[ClientCallable]
		public Guid SiteId
		{
			get
			{
				return (Guid)this.m_row[(int)((UIntPtr)2)];
			}
		}

		// Token: 0x170038B3 RID: 14515
		// (get) Token: 0x0600BDF2 RID: 48626 RVA: 0x004CF94F File Offset: 0x004CDB4F
		[ClientCallable]
		public DateTime Time
		{
			get
			{
				return DateTime.SpecifyKind((DateTime)this.m_row[(int)((UIntPtr)13)], DateTimeKind.Utc);
			}
		}

		// Token: 0x170038B4 RID: 14516
		// (get) Token: 0x0600BDF3 RID: 48627 RVA: 0x004CF968 File Offset: 0x004CDB68
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		internal string RelativeTime
		{
			get
			{
				if (this.Changes.Web == null || SPContext.Current == null)
				{
					return string.Empty;
				}
				return SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(this.Changes.Web, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(this.Time), true);
			}
		}

		// Token: 0x170038B5 RID: 14517
		// (get) Token: 0x0600BDF4 RID: 48628 RVA: 0x004CF9C0 File Offset: 0x004CDBC0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
		protected SPList List
		{
			get
			{
				if (this.m_list == null && this.Changes.Web != null && this.Changes.RequireSecurityTrim)
				{
					this.m_list = this.Changes.Web.Lists.GetListById(this.InternalListId, false);
				}
				return this.m_list;
			}
		}

		// Token: 0x170038B6 RID: 14518
		// (get) Token: 0x0600BDF5 RID: 48629 RVA: 0x004CFA17 File Offset: 0x004CDC17
		[ClientCallable]
		public SPChangeToken ChangeToken
		{
			get
			{
				return new SPChangeToken(this);
			}
		}

		// Token: 0x170038B7 RID: 14519
		// (get) Token: 0x0600BDF6 RID: 48630 RVA: 0x004CFA1F File Offset: 0x004CDC1F
		internal long ChangeNumber
		{
			get
			{
				return (long)this.m_row[(int)((UIntPtr)1)];
			}
		}

		// Token: 0x170038B8 RID: 14520
		// (get) Token: 0x0600BDF7 RID: 48631 RVA: 0x004CFA30 File Offset: 0x004CDC30
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
		protected Guid InternalWebId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)3)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x170038B9 RID: 14521
		// (get) Token: 0x0600BDF8 RID: 48632 RVA: 0x004CFA5C File Offset: 0x004CDC5C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
		protected Guid InternalListId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)4)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x170038BA RID: 14522
		// (get) Token: 0x0600BDF9 RID: 48633 RVA: 0x004CFA88 File Offset: 0x004CDC88
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
		protected Guid InternalUniqueId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)6)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x170038BB RID: 14523
		// (get) Token: 0x0600BDFA RID: 48634 RVA: 0x004CFAB4 File Offset: 0x004CDCB4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedProperty)]
		protected string InternalUrl
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)10)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (string)obj;
			}
		}

		// Token: 0x170038BC RID: 14524
		// (get) Token: 0x0600BDFB RID: 48635 RVA: 0x004CFAE0 File Offset: 0x004CDCE0
		internal string ItemName
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)25)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (string)obj;
			}
		}

		// Token: 0x170038BD RID: 14525
		// (get) Token: 0x0600BDFC RID: 48636 RVA: 0x004CFB0C File Offset: 0x004CDD0C
		internal SPResourcePath Url
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)10)];
				if (obj is DBNull)
				{
					return SPResourcePath.EmptyPath;
				}
				string text = (string)obj;
				return SPResourcePath.FromDecodedUrl(text);
			}
		}

		// Token: 0x170038BE RID: 14526
		// (get) Token: 0x0600BDFD RID: 48637 RVA: 0x004CFB40 File Offset: 0x004CDD40
		internal string ModifiedBy
		{
			get
			{
				if ((long)this.m_row.Length <= 18L)
				{
					return null;
				}
				object obj = this.m_row[(int)((UIntPtr)18)];
				if (obj is DBNull)
				{
					return null;
				}
				return (string)obj;
			}
		}

		// Token: 0x170038BF RID: 14527
		// (get) Token: 0x0600BDFE RID: 48638 RVA: 0x004CFB78 File Offset: 0x004CDD78
		internal int InternalModifiedById
		{
			get
			{
				if ((long)this.m_row.Length <= 27L)
				{
					return 0;
				}
				object obj = this.m_row[(int)((UIntPtr)27)];
				if (obj is DBNull)
				{
					return 0;
				}
				return (int)obj;
			}
		}

		// Token: 0x170038C0 RID: 14528
		// (get) Token: 0x0600BDFF RID: 48639 RVA: 0x004CFBB0 File Offset: 0x004CDDB0
		internal Guid? DocClientId
		{
			get
			{
				Guid guid;
				if (!this.TryGetClientId(out guid))
				{
					return null;
				}
				return new Guid?(guid);
			}
		}

		// Token: 0x0600BE00 RID: 48640 RVA: 0x004CFBD8 File Offset: 0x004CDDD8
		internal bool TryGetClientId(out Guid g)
		{
			g = Guid.Empty;
			if (this.m_row[(int)((UIntPtr)15)] == null || this.m_row[(int)((UIntPtr)15)] is DBNull)
			{
				return false;
			}
			byte[] array = (byte[])this.m_row[(int)((UIntPtr)15)];
			if (array == null || array.Length == 0)
			{
				return false;
			}
			bool flag;
			try
			{
				g = new Guid(array);
				flag = true;
			}
			catch (ArgumentNullException)
			{
				flag = false;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x170038C1 RID: 14529
		// (get) Token: 0x0600BE01 RID: 48641 RVA: 0x004CFC60 File Offset: 0x004CDE60
		public Guid? CorrelationId
		{
			get
			{
				if ((long)this.m_row.Length <= 19L)
				{
					return null;
				}
				object obj = this.m_row[(int)((UIntPtr)19)];
				if (obj is DBNull)
				{
					return null;
				}
				return new Guid?((Guid)obj);
			}
		}

		// Token: 0x170038C2 RID: 14530
		// (get) Token: 0x0600BE02 RID: 48642 RVA: 0x004CFCB0 File Offset: 0x004CDEB0
		internal Guid OriginatorId
		{
			get
			{
				if ((long)this.m_row.Length <= 21L)
				{
					return Guid.Empty;
				}
				object obj = this.m_row[(int)((UIntPtr)21)];
				if (!(obj is DBNull))
				{
					return (Guid)obj;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x170038C3 RID: 14531
		// (get) Token: 0x0600BE03 RID: 48643 RVA: 0x004CFCF0 File Offset: 0x004CDEF0
		internal int? InternalInt0
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)8)];
				if (!(obj is DBNull))
				{
					return new int?((int)obj);
				}
				return null;
			}
		}

		// Token: 0x170038C4 RID: 14532
		// (get) Token: 0x0600BE04 RID: 48644 RVA: 0x004CFD24 File Offset: 0x004CDF24
		internal int? InternalInt1
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)14)];
				if (!(obj is DBNull))
				{
					return new int?((int)obj);
				}
				return null;
			}
		}

		// Token: 0x170038C5 RID: 14533
		// (get) Token: 0x0600BE05 RID: 48645 RVA: 0x004CFD59 File Offset: 0x004CDF59
		internal DateTime ChangeTime
		{
			get
			{
				return DateTime.SpecifyKind((DateTime)this.m_row[(int)((UIntPtr)0)], DateTimeKind.Utc);
			}
		}

		// Token: 0x170038C6 RID: 14534
		// (get) Token: 0x0600BE06 RID: 48646 RVA: 0x004CFD70 File Offset: 0x004CDF70
		internal int? InternalInt2
		{
			get
			{
				if ((long)this.m_row.Length <= 26L)
				{
					return null;
				}
				object obj = this.m_row[(int)((UIntPtr)26)];
				if (!(obj is DBNull))
				{
					return new int?((int)obj);
				}
				return null;
			}
		}

		// Token: 0x04006FEC RID: 28652
		private SPChangeCollection m_changes;

		// Token: 0x04006FED RID: 28653
		internal object[] m_row;

		// Token: 0x04006FEE RID: 28654
		private SPList m_list;

		// Token: 0x020012C5 RID: 4805
		[Flags]
		internal enum RestoreFlags
		{
			// Token: 0x04006FF0 RID: 28656
			None = 0,
			// Token: 0x04006FF1 RID: 28657
			SiteRestore = 1
		}
	}
}
