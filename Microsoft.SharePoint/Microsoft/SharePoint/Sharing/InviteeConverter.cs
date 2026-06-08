using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001ECD RID: 7885
	internal class InviteeConverter : JavaScriptConverter
	{
		// Token: 0x17005EB4 RID: 24244
		// (get) Token: 0x0601387A RID: 79994 RVA: 0x0078C284 File Offset: 0x0078A484
		public override IEnumerable<Type> SupportedTypes
		{
			get
			{
				return InviteeConverter.supportedTypes;
			}
		}

		// Token: 0x0601387B RID: 79995 RVA: 0x0078C28C File Offset: 0x0078A48C
		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			Invitee invitee = obj as Invitee;
			if (invitee != null)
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

		// Token: 0x0601387C RID: 79996 RVA: 0x0078C38C File Offset: 0x0078A58C
		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			if (type == typeof(Invitee))
			{
				Invitee invitee = null;
				InviteeType inviteeType = (dictionary.ContainsKey("Type") ? ((InviteeType)dictionary["Type"]) : ((InviteeType)0));
				int num = (dictionary.ContainsKey("PId") ? ((int)dictionary["PId"]) : 0);
				bool flag = dictionary.ContainsKey("ShareByEmailGuest") && (bool)dictionary["ShareByEmailGuest"];
				string text = (dictionary.ContainsKey("Email") ? ((string)dictionary["Email"]).Trim() : null);
				int num2 = (dictionary.ContainsKey("InvitedBy") ? ((int)dictionary["InvitedBy"]) : 0);
				DateTime? dateTime = (dictionary.ContainsKey("InvitedOn") ? ((DateTime?)dictionary["InvitedOn"]) : null);
				switch (inviteeType)
				{
				case InviteeType.UserInvitee:
					invitee = new UserInvitee
					{
						PrincipalId = num,
						IsShareByEmailGuest = flag,
						InvitedBy = num2,
						InvitedOn = dateTime
					};
					break;
				case InviteeType.GroupInvitee:
					invitee = new GroupInvitee
					{
						PrincipalId = num,
						InvitedBy = num2,
						InvitedOn = dateTime
					};
					break;
				case InviteeType.EmailInvitee:
					invitee = new EmailInvitee
					{
						EmailAddress = text,
						InvitedBy = num2,
						InvitedOn = dateTime
					};
					break;
				}
				return invitee;
			}
			return null;
		}

		// Token: 0x0400CBE8 RID: 52200
		private const string TypeParameter = "Type";

		// Token: 0x0400CBE9 RID: 52201
		private const string PIDParameter = "PId";

		// Token: 0x0400CBEA RID: 52202
		private const string IsShareByEmailGuestParameter = "ShareByEmailGuest";

		// Token: 0x0400CBEB RID: 52203
		private const string EmailParameter = "Email";

		// Token: 0x0400CBEC RID: 52204
		private const string InvitedByParameter = "InvitedBy";

		// Token: 0x0400CBED RID: 52205
		private const string InvitedOnParameter = "InvitedOn";

		// Token: 0x0400CBEE RID: 52206
		private static readonly ReadOnlyCollection<Type> supportedTypes = new ReadOnlyCollection<Type>(new List<Type>(new Type[] { typeof(Invitee) }));
	}
}
