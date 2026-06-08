using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ECE RID: 7886
	internal class InternalSharingLinkInfoConverter : JavaScriptConverter
	{
		// Token: 0x17005EB5 RID: 24245
		// (get) Token: 0x0601387F RID: 79999 RVA: 0x0078C565 File Offset: 0x0078A765
		public override IEnumerable<Type> SupportedTypes
		{
			get
			{
				return InternalSharingLinkInfoConverter.supportedTypes;
			}
		}

		// Token: 0x06013880 RID: 80000 RVA: 0x0078C56C File Offset: 0x0078A76C
		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			InternalSharingLinkInfo internalSharingLinkInfo = obj as InternalSharingLinkInfo;
			if (internalSharingLinkInfo != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("LinkKind", internalSharingLinkInfo.LinkKind);
				dictionary.Add("ExpirationDateTime", internalSharingLinkInfo.ExpirationDateTime);
				dictionary.Add("ExpirationModifiedDate", internalSharingLinkInfo.ExpirationModifiedDate);
				dictionary.Add("Url", internalSharingLinkInfo.Url);
				dictionary.Add("IsActive", internalSharingLinkInfo.IsActive);
				dictionary.Add("ShareId", internalSharingLinkInfo.ShareId);
				dictionary.Add("AuthKey", internalSharingLinkInfo.AuthKey);
				if (internalSharingLinkInfo.CreatedById != 0)
				{
					dictionary.Add("CreatedById", internalSharingLinkInfo.CreatedById);
				}
				if (internalSharingLinkInfo.LastModifiedById != 0)
				{
					dictionary.Add("LastModifiedById", internalSharingLinkInfo.LastModifiedById);
				}
				if (internalSharingLinkInfo.CreatedDate != null)
				{
					dictionary.Add("CreatedDate", internalSharingLinkInfo.CreatedDate);
				}
				if (internalSharingLinkInfo.LastModifiedDate != null)
				{
					dictionary.Add("LastModifiedDate", internalSharingLinkInfo.LastModifiedDate);
				}
				if (internalSharingLinkInfo.ObjectType != SPSharedObjectType.Unknown)
				{
					dictionary.Add("ObjectType", internalSharingLinkInfo.ObjectType);
				}
				if (internalSharingLinkInfo.Flags != 0UL)
				{
					dictionary.Add("Flags", internalSharingLinkInfo.Flags);
				}
				dictionary.Add("GroupId", internalSharingLinkInfo.GroupId);
				if (internalSharingLinkInfo.RoleDefinitionId != 0)
				{
					dictionary.Add("RoleDefinitionId", internalSharingLinkInfo.RoleDefinitionId);
				}
				dictionary.Add("IsDeleted", internalSharingLinkInfo.IsDeleted);
				dictionary.Add("HasLinkClaim", internalSharingLinkInfo.HasLinkClaim);
				if (!string.IsNullOrEmpty(internalSharingLinkInfo.PasswordHash))
				{
					dictionary.Add("PHash", internalSharingLinkInfo.PasswordHash);
				}
				if (internalSharingLinkInfo.PasswordLastChanged != null)
				{
					dictionary.Add("PHashChanged", internalSharingLinkInfo.PasswordLastChanged);
				}
				if (internalSharingLinkInfo.PasswordLastChangedById != 0)
				{
					dictionary.Add("PHashLastChangedById", internalSharingLinkInfo.PasswordLastChangedById);
				}
				if (internalSharingLinkInfo.Invitees != null && internalSharingLinkInfo.Invitees.Count > 0)
				{
					dictionary.Add("Invitees", internalSharingLinkInfo.Invitees);
				}
				if (internalSharingLinkInfo.PriorAssociatedUsers != null && internalSharingLinkInfo.PriorAssociatedUsers.Count > 0)
				{
					dictionary.Add("PriorAssociatedUsers", internalSharingLinkInfo.PriorAssociatedUsers);
				}
				return dictionary;
			}
			return new Dictionary<string, object>();
		}

		// Token: 0x06013881 RID: 80001 RVA: 0x0078C7FC File Offset: 0x0078A9FC
		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			if (type == typeof(InternalSharingLinkInfo))
			{
				SharingLinkKind sharingLinkKind = (dictionary.ContainsKey("LinkKind") ? ((SharingLinkKind)dictionary["LinkKind"]) : SharingLinkKind.Uninitialized);
				DateTime? dateTime = (dictionary.ContainsKey("ExpirationDateTime") ? ((DateTime?)dictionary["ExpirationDateTime"]) : null);
				DateTime? dateTime2 = (dictionary.ContainsKey("ExpirationModifiedDate") ? ((DateTime?)dictionary["ExpirationModifiedDate"]) : null);
				string text = (dictionary.ContainsKey("Url") ? ((string)dictionary["Url"]) : string.Empty);
				bool flag = dictionary.ContainsKey("IsActive") && (bool)dictionary["IsActive"];
				Guid guid = (dictionary.ContainsKey("ShareId") ? Guid.Parse((string)dictionary["ShareId"]) : Guid.NewGuid());
				string text2 = (dictionary.ContainsKey("AuthKey") ? ((string)dictionary["AuthKey"]) : string.Empty);
				int num = (dictionary.ContainsKey("GroupId") ? ((int)dictionary["GroupId"]) : 0);
				int num2 = (dictionary.ContainsKey("RoleDefinitionId") ? ((int)dictionary["RoleDefinitionId"]) : 0);
				int num3 = (dictionary.ContainsKey("CreatedById") ? ((int)dictionary["CreatedById"]) : 0);
				int num4 = (dictionary.ContainsKey("LastModifiedById") ? ((int)dictionary["LastModifiedById"]) : 0);
				DateTime? dateTime3 = (dictionary.ContainsKey("CreatedDate") ? ((DateTime?)dictionary["CreatedDate"]) : null);
				DateTime? dateTime4 = (dictionary.ContainsKey("LastModifiedDate") ? ((DateTime?)dictionary["LastModifiedDate"]) : null);
				SPSharedObjectType spsharedObjectType = (dictionary.ContainsKey("ObjectType") ? ((SPSharedObjectType)dictionary["ObjectType"]) : SPSharedObjectType.Unknown);
				ulong num5 = (dictionary.ContainsKey("Flags") ? Convert.ToUInt64(dictionary["Flags"], CultureInfo.InvariantCulture) : 0UL);
				string text3 = (dictionary.ContainsKey("PHash") ? ((string)dictionary["PHash"]) : string.Empty);
				DateTime? dateTime5 = (dictionary.ContainsKey("PHashChanged") ? ((DateTime?)dictionary["PHashChanged"]) : null);
				int num6 = (dictionary.ContainsKey("PHashLastChangedById") ? ((int)dictionary["PHashLastChangedById"]) : 0);
				List<Invitee> list = null;
				if (dictionary.ContainsKey("Invitees"))
				{
					object obj = dictionary["Invitees"];
					list = serializer.ConvertToType<List<Invitee>>(obj);
				}
				ArrayList arrayList = (dictionary.ContainsKey("PriorAssociatedUsers") ? ((ArrayList)dictionary["PriorAssociatedUsers"]) : null);
				List<int> list2 = ((arrayList != null) ? arrayList.Cast<int>().ToList<int>() : null);
				bool flag2 = (dictionary.ContainsKey("IsDeleted") && (bool)dictionary["IsDeleted"]) || (!flag && !dictionary.ContainsKey("IsDeleted"));
				bool flag3 = (dictionary.ContainsKey("HasLinkClaim") ? ((bool)dictionary["HasLinkClaim"]) : (!string.IsNullOrEmpty(text2)));
				return new InternalSharingLinkInfo(sharingLinkKind, dateTime, text, flag, num, guid, text2, num3, num4, dateTime3, dateTime4, spsharedObjectType, (SPShareFlags)num5, num2, flag2, flag3, text3, dateTime5, num6, list, list2)
				{
					ExpirationModifiedDate = dateTime2,
					ShareIdIsRecorded = dictionary.ContainsKey("ShareId")
				};
			}
			return null;
		}

		// Token: 0x0400CBEF RID: 52207
		private const string LinkKindParameter = "LinkKind";

		// Token: 0x0400CBF0 RID: 52208
		private const string ExpirationDateTimeParameter = "ExpirationDateTime";

		// Token: 0x0400CBF1 RID: 52209
		private const string ExpirationModifiedDateParameter = "ExpirationModifiedDate";

		// Token: 0x0400CBF2 RID: 52210
		private const string UrlParameter = "Url";

		// Token: 0x0400CBF3 RID: 52211
		private const string IsActiveParameter = "IsActive";

		// Token: 0x0400CBF4 RID: 52212
		private const string ShareIdParameter = "ShareId";

		// Token: 0x0400CBF5 RID: 52213
		private const string GroupIdParameter = "GroupId";

		// Token: 0x0400CBF6 RID: 52214
		private const string AuthKeyParameter = "AuthKey";

		// Token: 0x0400CBF7 RID: 52215
		private const string CreatedByIdParameter = "CreatedById";

		// Token: 0x0400CBF8 RID: 52216
		private const string LastModifiedByIdParameter = "LastModifiedById";

		// Token: 0x0400CBF9 RID: 52217
		private const string CreatedDateParameter = "CreatedDate";

		// Token: 0x0400CBFA RID: 52218
		private const string LastModifiedDateParameter = "LastModifiedDate";

		// Token: 0x0400CBFB RID: 52219
		private const string ObjectTypeParameter = "ObjectType";

		// Token: 0x0400CBFC RID: 52220
		private const string FlagsParameter = "Flags";

		// Token: 0x0400CBFD RID: 52221
		private const string RoleDefinitionIdParameter = "RoleDefinitionId";

		// Token: 0x0400CBFE RID: 52222
		private const string IsDeletedParameter = "IsDeleted";

		// Token: 0x0400CBFF RID: 52223
		private const string GuestPrincipalIsLinkClaimParameter = "HasLinkClaim";

		// Token: 0x0400CC00 RID: 52224
		private const string PasswordHashParameter = "PHash";

		// Token: 0x0400CC01 RID: 52225
		private const string PasswordLastChangedParameter = "PHashChanged";

		// Token: 0x0400CC02 RID: 52226
		private const string PasswordLastChangedByIdParameter = "PHashLastChangedById";

		// Token: 0x0400CC03 RID: 52227
		private const string InviteesParameter = "Invitees";

		// Token: 0x0400CC04 RID: 52228
		private const string PriorAssociatedUsersParameter = "PriorAssociatedUsers";

		// Token: 0x0400CC05 RID: 52229
		private static readonly ReadOnlyCollection<Type> supportedTypes = new ReadOnlyCollection<Type>(new List<Type>(new Type[] { typeof(InternalSharingLinkInfo) }));
	}
}
