using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200025F RID: 607
	internal class SPActivityNative : ISPActivity
	{
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001EEE RID: 7918 RVA: 0x001D2640 File Offset: 0x001D0840
		// (set) Token: 0x06001EEF RID: 7919 RVA: 0x001D2648 File Offset: 0x001D0848
		public DateTime? CoalescedTime { get; set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x001D2651 File Offset: 0x001D0851
		// (set) Token: 0x06001EF1 RID: 7921 RVA: 0x001D2659 File Offset: 0x001D0859
		public bool IsEditActivityCoalesced { get; set; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x001D2662 File Offset: 0x001D0862
		// (set) Token: 0x06001EF3 RID: 7923 RVA: 0x001D266A File Offset: 0x001D086A
		public ActivityCreationAttributes ActivityCreationAttributes { get; set; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x001D2673 File Offset: 0x001D0873
		// (set) Token: 0x06001EF5 RID: 7925 RVA: 0x001D2680 File Offset: 0x001D0880
		public string ActorLoginName
		{
			get
			{
				return this.actor.LoginName;
			}
			set
			{
				this.actor.LoginName = value;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001EF6 RID: 7926 RVA: 0x001D268E File Offset: 0x001D088E
		// (set) Token: 0x06001EF7 RID: 7927 RVA: 0x001D269B File Offset: 0x001D089B
		public string ActorUserKey
		{
			get
			{
				return this.actor.UserKey;
			}
			set
			{
				this.actor.UserKey = value;
			}
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x001D26AC File Offset: 0x001D08AC
		public void SetSqlActivityType(long type)
		{
			if (type < 0L)
			{
				SPActivityAccessor.SPActivityTypeSQLExternal spactivityTypeSQLExternal = (SPActivityAccessor.SPActivityTypeSQLExternal)(type & -1L);
				this.activityTypes = SPActivityAccessor.GetActivityTypes(spactivityTypeSQLExternal);
				return;
			}
			if (type > 0L)
			{
				SPActivityAccessor.SPActivityTypeSQLInternal spactivityTypeSQLInternal = (SPActivityAccessor.SPActivityTypeSQLInternal)(type & long.MaxValue);
				this.activityTypes = SPActivityAccessor.GetActivityTypes(spactivityTypeSQLInternal);
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x001D26ED File Offset: 0x001D08ED
		public bool HaveRecordableActivity
		{
			get
			{
				return this.ActivityTypes != null && this.ActivityCreationAttributes != null;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x001D2708 File Offset: 0x001D0908
		public int? UIVersion
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06001EFB RID: 7931 RVA: 0x001D271E File Offset: 0x001D091E
		// (set) Token: 0x06001EFC RID: 7932 RVA: 0x001D2726 File Offset: 0x001D0926
		public bool IsEditActivityOfMultiAuth { get; set; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001EFD RID: 7933 RVA: 0x001D272F File Offset: 0x001D092F
		string ISPActivity.ActivityId
		{
			get
			{
				return this.ActivityCreationAttributes.ActivityId;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06001EFE RID: 7934 RVA: 0x001D273C File Offset: 0x001D093C
		public IEnumerable<SPActivityType> ActivityTypes
		{
			get
			{
				return this.activityTypes;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06001EFF RID: 7935 RVA: 0x001D2744 File Offset: 0x001D0944
		DateTime ISPActivity.RecordedTime
		{
			get
			{
				return this.ActivityCreationAttributes.ActivityTime;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001F00 RID: 7936 RVA: 0x001D2754 File Offset: 0x001D0954
		DateTime? ISPActivity.ObservedTime
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001F01 RID: 7937 RVA: 0x001D276A File Offset: 0x001D096A
		bool ISPActivity.IsCoalesced
		{
			get
			{
				return this.IsEditActivityCoalesced;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001F02 RID: 7938 RVA: 0x001D2772 File Offset: 0x001D0972
		DateTime? ISPActivity.LastRecordedTime
		{
			get
			{
				return this.CoalescedTime;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06001F03 RID: 7939 RVA: 0x001D277C File Offset: 0x001D097C
		string ISPActivity.UIVersionLabel
		{
			get
			{
				if (this.UIVersion == null)
				{
					return null;
				}
				return SPListItemVersion.VersionLabelFromId(this.UIVersion.Value);
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x001D27AE File Offset: 0x001D09AE
		ISPActivityUser ISPActivity.ActorUser
		{
			get
			{
				return this.actor;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06001F05 RID: 7941 RVA: 0x001D27B6 File Offset: 0x001D09B6
		bool ISPActivity.IsInDoc
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001F06 RID: 7942 RVA: 0x001D27B9 File Offset: 0x001D09B9
		string ISPActivity.InDocContentId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001F07 RID: 7943 RVA: 0x001D27BC File Offset: 0x001D09BC
		string ISPActivity.InDocNavigationId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x001D27E6 File Offset: 0x001D09E6
		OutputProperties ISPActivity.GetOutputProperties(SPActivityType type)
		{
			if (type == SPActivityType.Rename)
			{
				return delegate(string key)
				{
					if (key != null && key == "RenameOldName")
					{
						return "oldname.txt";
					}
					return null;
				};
			}
			return null;
		}

		// Token: 0x0400154F RID: 5455
		private SPActivityNative.SPActvityNativeUser actor = new SPActivityNative.SPActvityNativeUser();

		// Token: 0x04001550 RID: 5456
		private List<SPActivityType> activityTypes;

		// Token: 0x02000260 RID: 608
		private class SPActvityNativeUser : ISPActivityUser
		{
			// Token: 0x17000784 RID: 1924
			// (get) Token: 0x06001F0B RID: 7947 RVA: 0x001D281E File Offset: 0x001D0A1E
			public string Email
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17000785 RID: 1925
			// (get) Token: 0x06001F0C RID: 7948 RVA: 0x001D2821 File Offset: 0x001D0A21
			public string Title
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17000786 RID: 1926
			// (get) Token: 0x06001F0D RID: 7949 RVA: 0x001D2824 File Offset: 0x001D0A24
			// (set) Token: 0x06001F0E RID: 7950 RVA: 0x001D282C File Offset: 0x001D0A2C
			public string LoginName { get; set; }

			// Token: 0x17000787 RID: 1927
			// (get) Token: 0x06001F0F RID: 7951 RVA: 0x001D2835 File Offset: 0x001D0A35
			public bool IsActive
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000788 RID: 1928
			// (get) Token: 0x06001F10 RID: 7952 RVA: 0x001D2838 File Offset: 0x001D0A38
			public bool IsShareByLinkGuestUser
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000789 RID: 1929
			// (get) Token: 0x06001F11 RID: 7953 RVA: 0x001D283B File Offset: 0x001D0A3B
			public bool IsShareByEmailGuestUser
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06001F12 RID: 7954 RVA: 0x001D283E File Offset: 0x001D0A3E
			public void SetIdentity(ActivityIdentity identity)
			{
				identity.Name = this.Title;
				identity.Email = this.Email;
				identity.UserPrincipalName = ActivityUtils.UpnFromLoginName(this.LoginName);
				identity.UserKey = this.UserKey;
			}

			// Token: 0x1700078A RID: 1930
			// (get) Token: 0x06001F13 RID: 7955 RVA: 0x001D2875 File Offset: 0x001D0A75
			// (set) Token: 0x06001F14 RID: 7956 RVA: 0x001D287D File Offset: 0x001D0A7D
			public string UserKey { get; set; }
		}
	}
}
