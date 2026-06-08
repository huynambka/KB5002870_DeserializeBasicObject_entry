using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000234 RID: 564
	internal class SPActivity : ISPActivity
	{
		// Token: 0x06001DA0 RID: 7584 RVA: 0x001C8661 File Offset: 0x001C6861
		internal SPActivity(object[] row)
		{
			this.m_row = row;
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x001C867C File Offset: 0x001C687C
		internal long Id
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)0)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (long)obj;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001DA2 RID: 7586 RVA: 0x001C86A7 File Offset: 0x001C68A7
		// (set) Token: 0x06001DA3 RID: 7587 RVA: 0x001C86AF File Offset: 0x001C68AF
		internal bool SupportsNavigationId { get; set; }

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x001C86B8 File Offset: 0x001C68B8
		// (set) Token: 0x06001DA5 RID: 7589 RVA: 0x001C86C0 File Offset: 0x001C68C0
		internal bool SupportsUserInfoFields
		{
			get
			{
				return this.m_supportsUserInfoFields;
			}
			set
			{
				this.m_supportsUserInfoFields = value;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x001C86C9 File Offset: 0x001C68C9
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x001C86D1 File Offset: 0x001C68D1
		internal bool SupportsUrl0
		{
			get
			{
				return this.m_supportsUrl0;
			}
			set
			{
				this.m_supportsUrl0 = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001DA8 RID: 7592 RVA: 0x001C86DA File Offset: 0x001C68DA
		// (set) Token: 0x06001DA9 RID: 7593 RVA: 0x001C86E2 File Offset: 0x001C68E2
		internal bool SupportsScanLimit
		{
			get
			{
				return this.m_supportsScanLimit;
			}
			set
			{
				this.m_supportsScanLimit = value;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x001C86EC File Offset: 0x001C68EC
		internal Guid SiteId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)1)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x001C8718 File Offset: 0x001C6918
		internal Guid WebId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)2)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (Guid)obj;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x001C8744 File Offset: 0x001C6944
		internal Guid ListId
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

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x001C8770 File Offset: 0x001C6970
		internal int? ItemId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)4)];
				if (!(obj is DBNull))
				{
					return (int?)obj;
				}
				return null;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x001C87A0 File Offset: 0x001C69A0
		internal Guid UniqueId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)5)];
				if (obj is DBNull)
				{
					obj = Guid.Empty;
				}
				return (Guid)obj;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001DAF RID: 7599 RVA: 0x001C87D0 File Offset: 0x001C69D0
		internal SPActivityUser Actor
		{
			get
			{
				SPActivityUser spactivityUser = new SPActivityUser();
				spactivityUser.IdType = SPActivityAccessor.SPActivityPeopleIdTypeSQL.UserInfoTable;
				object obj = this.m_row[(int)((UIntPtr)24)];
				spactivityUser.EmailInternal = ((obj is DBNull) ? null : (obj as string));
				obj = this.m_row[(int)((UIntPtr)25)];
				spactivityUser.TitleInternal = ((obj is DBNull) ? null : (obj as string));
				obj = this.m_row[(int)((UIntPtr)26)];
				spactivityUser.LoginNameInternal = ((obj is DBNull) ? null : (obj as string));
				obj = this.m_row[(int)((UIntPtr)27)];
				spactivityUser.IsActiveInternal = !(obj is DBNull) && Convert.ToBoolean(obj);
				obj = this.m_row[(int)((UIntPtr)28)];
				spactivityUser.IsDeleted = !(obj is DBNull) && Convert.ToBoolean(obj);
				return spactivityUser;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x001C8898 File Offset: 0x001C6A98
		public List<SPActivityType> ActivityTypesList
		{
			get
			{
				long num = (long)this.m_row[(int)((UIntPtr)8)];
				if (num < 0L)
				{
					SPActivityAccessor.SPActivityTypeSQLExternal spactivityTypeSQLExternal = (SPActivityAccessor.SPActivityTypeSQLExternal)(num & -1L);
					return SPActivityAccessor.GetActivityTypes(spactivityTypeSQLExternal);
				}
				if (num > 0L)
				{
					SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal = (SPActivityAccessor.SPActivityTypeSQLInternal)(num & long.MaxValue);
					return SPActivityAccessor.GetActivityTypes(spactivityTypeSQLInternal);
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x001C88E2 File Offset: 0x001C6AE2
		internal int ObjectType
		{
			get
			{
				return (int)this.m_row[(int)((UIntPtr)9)];
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x001C88F3 File Offset: 0x001C6AF3
		internal DateTime Time
		{
			get
			{
				return DateTime.SpecifyKind((DateTime)this.m_row[(int)((UIntPtr)10)], DateTimeKind.Utc);
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x001C890C File Offset: 0x001C6B0C
		internal byte[] Acl
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)17)];
				if (obj is DBNull)
				{
					return null;
				}
				return (byte[])obj;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x001C8934 File Offset: 0x001C6B34
		internal Guid? DeliveryId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)2)];
				if (obj is DBNull)
				{
					return null;
				}
				return (Guid?)obj;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x001C8964 File Offset: 0x001C6B64
		internal DateTime? ExternalTime
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)18)];
				if (obj is DBNull)
				{
					return null;
				}
				return new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc));
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x001C89A0 File Offset: 0x001C6BA0
		internal SPActivityToken ParentToken
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)22)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				DateTime dateTime = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc);
				object obj2 = this.m_row[(int)((UIntPtr)23)];
				if (obj2 is DBNull)
				{
					throw new NotSupportedException();
				}
				return new SPActivityToken(dateTime, (long)obj2);
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x001C89F8 File Offset: 0x001C6BF8
		internal byte[] ActivityProperties
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)12)];
				if (obj is DBNull)
				{
					return null;
				}
				return (byte[])obj;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001DB8 RID: 7608 RVA: 0x001C8A20 File Offset: 0x001C6C20
		internal int? Int0
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)13)];
				if (!(obj is DBNull))
				{
					return (int?)obj;
				}
				return null;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x001C8A50 File Offset: 0x001C6C50
		internal string Text0
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)14)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return obj as string;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x001C8A7C File Offset: 0x001C6C7C
		internal string ContentText0
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)15)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return obj as string;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x001C8AA8 File Offset: 0x001C6CA8
		internal byte[] ContentBin0
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)16)];
				if (obj is DBNull)
				{
					return null;
				}
				return (byte[])obj;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x001C8AD0 File Offset: 0x001C6CD0
		internal int AppId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)20)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return (int)obj;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x001C8AFC File Offset: 0x001C6CFC
		internal string People
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)21)];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x001C8B24 File Offset: 0x001C6D24
		internal string NavigationId
		{
			get
			{
				if (!this.SupportsNavigationId)
				{
					return null;
				}
				object obj = this.m_row[(int)((UIntPtr)29)];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x001C8B58 File Offset: 0x001C6D58
		internal string ItemFullUrl
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)11)];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x001C8B80 File Offset: 0x001C6D80
		internal string Url0
		{
			get
			{
				if (!this.m_supportsUrl0)
				{
					return null;
				}
				object obj = this.m_row[(int)((UIntPtr)30)];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x001C8BB4 File Offset: 0x001C6DB4
		internal string ClientContentId
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)19)];
				if (obj is DBNull)
				{
					return null;
				}
				return obj as string;
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x001C8BDC File Offset: 0x001C6DDC
		internal SPActivityToken Token
		{
			get
			{
				return new SPActivityToken(this);
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x001C8BE4 File Offset: 0x001C6DE4
		internal int UIVersionVal
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)6)];
				if (obj is DBNull)
				{
					return SPActivityAccessor.InvalidUIVersion;
				}
				return (int)obj;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x001C8C10 File Offset: 0x001C6E10
		private bool IsExternal
		{
			get
			{
				long num = (long)this.m_row[(int)((UIntPtr)8)];
				return num < 0L;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x001C8C31 File Offset: 0x001C6E31
		public string ActivityId
		{
			get
			{
				return this.Token.ToString();
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x001C8C3E File Offset: 0x001C6E3E
		public IEnumerable<SPActivityType> ActivityTypes
		{
			get
			{
				return this.ActivityTypesList;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x001C8C46 File Offset: 0x001C6E46
		public DateTime RecordedTime
		{
			get
			{
				return this.Time;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x001C8C50 File Offset: 0x001C6E50
		public DateTime? ObservedTime
		{
			get
			{
				if (this.IsExternal)
				{
					return this.ExternalTime;
				}
				return null;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x001C8C78 File Offset: 0x001C6E78
		public bool IsCoalesced
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)18)];
				return !this.IsExternal && !(obj is DBNull);
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x001C8CA8 File Offset: 0x001C6EA8
		public DateTime? LastRecordedTime
		{
			get
			{
				if (!this.IsExternal)
				{
					return this.ExternalTime;
				}
				return null;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x001C8CD0 File Offset: 0x001C6ED0
		public int? UIVersion
		{
			get
			{
				int uiversionVal = this.UIVersionVal;
				if (uiversionVal != SPActivityAccessor.InvalidUIVersion)
				{
					return new int?(uiversionVal);
				}
				return null;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x001C8CFC File Offset: 0x001C6EFC
		public string UIVersionLabel
		{
			get
			{
				int uiversionVal = this.UIVersionVal;
				if (uiversionVal != SPActivityAccessor.InvalidUIVersion)
				{
					return SPListItemVersion.VersionLabelFromId(uiversionVal);
				}
				return null;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x001C8D20 File Offset: 0x001C6F20
		public ISPActivityUser ActorUser
		{
			get
			{
				return this.Actor;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x001C8D28 File Offset: 0x001C6F28
		public bool IsInDoc
		{
			get
			{
				return this.ClientContentId != null;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x001C8D36 File Offset: 0x001C6F36
		public string InDocContentId
		{
			get
			{
				return this.ClientContentId;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x001C8D3E File Offset: 0x001C6F3E
		public string InDocNavigationId
		{
			get
			{
				return this.NavigationId;
			}
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x001C8FE8 File Offset: 0x001C71E8
		public OutputProperties GetOutputProperties(SPActivityType type)
		{
			return delegate(string key)
			{
				switch (type)
				{
				case SPActivityType.DeleteChildItem:
					if (key.Equals("DeleteName"))
					{
						return this.Text0;
					}
					break;
				case SPActivityType.Rename:
					if (key.Equals("RenameOldName"))
					{
						return this.Text0;
					}
					break;
				case SPActivityType.MoveAwayChild:
					if (key.Equals("MoveAwayChildTo"))
					{
						if (this.Url0 == null)
						{
							return null;
						}
						return SPResourcePath.FromDecodedUrl(this.Url0);
					}
					break;
				case SPActivityType.MoveInto:
					if (key.Equals("MoveIntoFrom"))
					{
						if (this.Url0 == null)
						{
							return null;
						}
						return SPResourcePath.FromDecodedUrl(this.Url0);
					}
					break;
				case SPActivityType.AddComment:
					if (key != null)
					{
						if (key == "IsReply")
						{
							return this.Int0 == 1;
						}
						if (key == "CommentAuthor")
						{
							return this.Audience.Find((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentAuthor);
						}
						if (key == "CommentParticipants")
						{
							return this.Audience.Where<SPActivityUser>((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.CommentParticipant);
						}
					}
					break;
				case SPActivityType.AddAtMention:
					if (key.Equals("MentionMentionees"))
					{
						return this.Audience.Where<SPActivityUser>((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.Mentionee);
					}
					break;
				case SPActivityType.Share:
					if (key.Equals("ShareType"))
					{
						SharingActivityType? sharingActivityType = null;
						if (this.Int0 != null)
						{
							sharingActivityType = new SharingActivityType?((SharingActivityType)this.Int0.Value);
						}
						return sharingActivityType;
					}
					if (key.Equals("ShareSharedWith"))
					{
						return this.Audience.Where<SPActivityUser>((SPActivityUser x) => x.PeopleType == SPActivityAccessor.SPActivityPeopleTypeSQL.SharedWithPeople);
					}
					break;
				}
				return null;
			};
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x001C9015 File Offset: 0x001C7215
		internal bool ScanLimitReached
		{
			get
			{
				return this.SupportsScanLimit && (bool)this.m_row[(int)((UIntPtr)32)];
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x001C9030 File Offset: 0x001C7230
		internal bool WhereClause
		{
			get
			{
				return !this.SupportsScanLimit || (bool)this.m_row[(int)((UIntPtr)33)];
			}
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x001C904C File Offset: 0x001C724C
		internal static string InsertActivity(SPFile spFile, SPActivityClient activityClient)
		{
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(spFile);
			return spactivityAccessor.AddActivity(activityClient);
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x001C9068 File Offset: 0x001C7268
		internal static string InsertActivity(SPListItem spListItem, SPActivityClient activityClient)
		{
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(spListItem);
			return spactivityAccessor.AddActivity(activityClient);
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x001C9084 File Offset: 0x001C7284
		internal static ActivityCreationAttributes InsertActivityReturnAttributes(SPFile spFile, SPActivityClient activityClient)
		{
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(spFile);
			return spactivityAccessor.AddActivityReturnAttributes(activityClient);
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x001C90A0 File Offset: 0x001C72A0
		internal static ActivityCreationAttributes InsertActivityReturnAttributes(SPListItem spListItem, SPActivityClient activityClient)
		{
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(spListItem);
			return spactivityAccessor.AddActivityReturnAttributes(activityClient);
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x001C90BC File Offset: 0x001C72BC
		internal static string InsertActivity(SPFolder spFolder, SPActivityClient activityClient)
		{
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(spFolder);
			return spactivityAccessor.AddActivity(activityClient);
		}

		// Token: 0x04001433 RID: 5171
		private object[] m_row;

		// Token: 0x04001434 RID: 5172
		private bool m_supportsUserInfoFields;

		// Token: 0x04001435 RID: 5173
		private bool m_supportsUrl0;

		// Token: 0x04001436 RID: 5174
		private bool m_supportsScanLimit;

		// Token: 0x04001437 RID: 5175
		internal static readonly Guid EnableFilterInvalidUniqueIdKillSwitchId = new Guid("4A7D84DF-B092-4BE4-B80A-3C01E0D52832");

		// Token: 0x04001438 RID: 5176
		internal List<SPActivityUser> Audience = new List<SPActivityUser>();
	}
}
