using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Sharing;

internal class InviteeConverter : JavaScriptConverter
{
	private const string TypeParameter = "Type";

	private const string PIDParameter = "PId";

	private const string IsShareByEmailGuestParameter = "ShareByEmailGuest";

	private const string EmailParameter = "Email";

	private const string InvitedByParameter = "InvitedBy";

	private const string InvitedOnParameter = "InvitedOn";

	private static readonly ReadOnlyCollection<Type> supportedTypes = new ReadOnlyCollection<Type>(new List<Type>(new Type[1] { typeof(Invitee) }));

	public override IEnumerable<Type> SupportedTypes => supportedTypes;

	public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
	{
		if (obj is Invitee invitee)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Type", invitee.Type);
			switch (invitee.Type)
			{
			case InviteeType.UserInvitee:
			{
				UserInvitee userInvitee = (UserInvitee)invitee;
				dictionary.Add("PId", userInvitee.PrincipalId);
				if (userInvitee.IsShareByEmailGuest)
				{
					dictionary.Add("ShareByEmailGuest", userInvitee.IsShareByEmailGuest);
				}
				break;
			}
			case InviteeType.GroupInvitee:
			{
				GroupInvitee groupInvitee = (GroupInvitee)invitee;
				dictionary.Add("PId", groupInvitee.PrincipalId);
				break;
			}
			case InviteeType.EmailInvitee:
			{
				EmailInvitee emailInvitee = (EmailInvitee)invitee;
				dictionary.Add("Email", emailInvitee.EmailAddress);
				break;
			}
			}
			dictionary.Add("InvitedBy", invitee.InvitedBy);
			dictionary.Add("InvitedOn", invitee.InvitedOn);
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
		if (type == typeof(Invitee))
		{
			Invitee result = null;
			InviteeType inviteeType = (dictionary.ContainsKey("Type") ? ((InviteeType)dictionary["Type"]) : ((InviteeType)0));
			int principalId = (dictionary.ContainsKey("PId") ? ((int)dictionary["PId"]) : 0);
			bool isShareByEmailGuest = dictionary.ContainsKey("ShareByEmailGuest") && (bool)dictionary["ShareByEmailGuest"];
			string emailAddress = (dictionary.ContainsKey("Email") ? ((string)dictionary["Email"]).Trim() : null);
			int invitedBy = (dictionary.ContainsKey("InvitedBy") ? ((int)dictionary["InvitedBy"]) : 0);
			DateTime? invitedOn = (dictionary.ContainsKey("InvitedOn") ? ((DateTime?)dictionary["InvitedOn"]) : ((DateTime?)null));
			switch (inviteeType)
			{
			case InviteeType.UserInvitee:
			{
				UserInvitee userInvitee = new UserInvitee();
				userInvitee.PrincipalId = principalId;
				userInvitee.IsShareByEmailGuest = isShareByEmailGuest;
				userInvitee.InvitedBy = invitedBy;
				userInvitee.InvitedOn = invitedOn;
				result = userInvitee;
				break;
			}
			case InviteeType.GroupInvitee:
			{
				GroupInvitee groupInvitee = new GroupInvitee();
				groupInvitee.PrincipalId = principalId;
				groupInvitee.InvitedBy = invitedBy;
				groupInvitee.InvitedOn = invitedOn;
				result = groupInvitee;
				break;
			}
			case InviteeType.EmailInvitee:
			{
				EmailInvitee emailInvitee = new EmailInvitee();
				emailInvitee.EmailAddress = emailAddress;
				emailInvitee.InvitedBy = invitedBy;
				emailInvitee.InvitedOn = invitedOn;
				result = emailInvitee;
				break;
			}
			}
			return result;
		}
		return null;
	}
}
