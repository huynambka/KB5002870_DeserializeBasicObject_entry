using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Sharing;

internal class InternalSharingLinkInfoConverter : JavaScriptConverter
{
	private const string LinkKindParameter = "LinkKind";

	private const string ExpirationDateTimeParameter = "ExpirationDateTime";

	private const string ExpirationModifiedDateParameter = "ExpirationModifiedDate";

	private const string UrlParameter = "Url";

	private const string IsActiveParameter = "IsActive";

	private const string ShareIdParameter = "ShareId";

	private const string GroupIdParameter = "GroupId";

	private const string AuthKeyParameter = "AuthKey";

	private const string CreatedByIdParameter = "CreatedById";

	private const string LastModifiedByIdParameter = "LastModifiedById";

	private const string CreatedDateParameter = "CreatedDate";

	private const string LastModifiedDateParameter = "LastModifiedDate";

	private const string ObjectTypeParameter = "ObjectType";

	private const string FlagsParameter = "Flags";

	private const string RoleDefinitionIdParameter = "RoleDefinitionId";

	private const string IsDeletedParameter = "IsDeleted";

	private const string GuestPrincipalIsLinkClaimParameter = "HasLinkClaim";

	private const string PasswordHashParameter = "PHash";

	private const string PasswordLastChangedParameter = "PHashChanged";

	private const string PasswordLastChangedByIdParameter = "PHashLastChangedById";

	private const string InviteesParameter = "Invitees";

	private const string PriorAssociatedUsersParameter = "PriorAssociatedUsers";

	private static readonly ReadOnlyCollection<Type> supportedTypes = new ReadOnlyCollection<Type>(new List<Type>(new Type[1] { typeof(InternalSharingLinkInfo) }));

	public override IEnumerable<Type> SupportedTypes => supportedTypes;

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		if (obj is InternalSharingLinkInfo internalSharingLinkInfo)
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
			if (internalSharingLinkInfo.CreatedDate.HasValue)
			{
				dictionary.Add("CreatedDate", internalSharingLinkInfo.CreatedDate);
			}
			if (internalSharingLinkInfo.LastModifiedDate.HasValue)
			{
				dictionary.Add("LastModifiedDate", internalSharingLinkInfo.LastModifiedDate);
			}
			if (internalSharingLinkInfo.ObjectType != SPSharedObjectType.Unknown)
			{
				dictionary.Add("ObjectType", internalSharingLinkInfo.ObjectType);
			}
			if (internalSharingLinkInfo.Flags != 0)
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
			if (internalSharingLinkInfo.PasswordLastChanged.HasValue)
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

	public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
	{
		if (dictionary == null)
		{
			throw new ArgumentNullException("dictionary");
		}
		if (type == typeof(InternalSharingLinkInfo))
		{
			SharingLinkKind linkKind = (dictionary.ContainsKey("LinkKind") ? ((SharingLinkKind)dictionary["LinkKind"]) : SharingLinkKind.Uninitialized);
			DateTime? expirationDateTime = (dictionary.ContainsKey("ExpirationDateTime") ? ((DateTime?)dictionary["ExpirationDateTime"]) : ((DateTime?)null));
			DateTime? expirationModifiedDate = (dictionary.ContainsKey("ExpirationModifiedDate") ? ((DateTime?)dictionary["ExpirationModifiedDate"]) : ((DateTime?)null));
			string url = (dictionary.ContainsKey("Url") ? ((string)dictionary["Url"]) : string.Empty);
			bool flag = dictionary.ContainsKey("IsActive") && (bool)dictionary["IsActive"];
			Guid shareId = (dictionary.ContainsKey("ShareId") ? Guid.Parse((string)dictionary["ShareId"]) : Guid.NewGuid());
			string text = (dictionary.ContainsKey("AuthKey") ? ((string)dictionary["AuthKey"]) : string.Empty);
			int groupId = (dictionary.ContainsKey("GroupId") ? ((int)dictionary["GroupId"]) : 0);
			int roleDefinitionId = (dictionary.ContainsKey("RoleDefinitionId") ? ((int)dictionary["RoleDefinitionId"]) : 0);
			int createdById = (dictionary.ContainsKey("CreatedById") ? ((int)dictionary["CreatedById"]) : 0);
			int lastModifiedById = (dictionary.ContainsKey("LastModifiedById") ? ((int)dictionary["LastModifiedById"]) : 0);
			DateTime? createdDate = (dictionary.ContainsKey("CreatedDate") ? ((DateTime?)dictionary["CreatedDate"]) : ((DateTime?)null));
			DateTime? lastModifiedDate = (dictionary.ContainsKey("LastModifiedDate") ? ((DateTime?)dictionary["LastModifiedDate"]) : ((DateTime?)null));
			SPSharedObjectType objectType = (dictionary.ContainsKey("ObjectType") ? ((SPSharedObjectType)dictionary["ObjectType"]) : SPSharedObjectType.Unknown);
			ulong flags = (dictionary.ContainsKey("Flags") ? Convert.ToUInt64(dictionary["Flags"], CultureInfo.InvariantCulture) : 0);
			string passwordHash = (dictionary.ContainsKey("PHash") ? ((string)dictionary["PHash"]) : string.Empty);
			DateTime? passwordLastChanged = (dictionary.ContainsKey("PHashChanged") ? ((DateTime?)dictionary["PHashChanged"]) : ((DateTime?)null));
			int passwordLastChangedById = (dictionary.ContainsKey("PHashLastChangedById") ? ((int)dictionary["PHashLastChangedById"]) : 0);
			List<Invitee> invitees = null;
			if (dictionary.ContainsKey("Invitees"))
			{
				object obj = dictionary["Invitees"];
				invitees = serializer.ConvertToType<List<Invitee>>(obj);
			}
			List<int> priorAssociatedUsers = (dictionary.ContainsKey("PriorAssociatedUsers") ? ((ArrayList)dictionary["PriorAssociatedUsers"]) : null)?.Cast<int>().ToList();
			bool isDeleted = (dictionary.ContainsKey("IsDeleted") && (bool)dictionary["IsDeleted"]) || (!flag && !dictionary.ContainsKey("IsDeleted"));
			bool hasLinkClaim = (dictionary.ContainsKey("HasLinkClaim") ? ((bool)dictionary["HasLinkClaim"]) : (!string.IsNullOrEmpty(text)));
			InternalSharingLinkInfo internalSharingLinkInfo = new InternalSharingLinkInfo(linkKind, expirationDateTime, url, flag, groupId, shareId, text, createdById, lastModifiedById, createdDate, lastModifiedDate, objectType, (SPShareFlags)flags, roleDefinitionId, isDeleted, hasLinkClaim, passwordHash, passwordLastChanged, passwordLastChangedById, invitees, priorAssociatedUsers);
			internalSharingLinkInfo.ExpirationModifiedDate = expirationModifiedDate;
			internalSharingLinkInfo.ShareIdIsRecorded = dictionary.ContainsKey("ShareId");
			return internalSharingLinkInfo;
		}
		return null;
	}
}
