using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001F8 RID: 504
	internal class ActivityUtils
	{
		// Token: 0x06001C0A RID: 7178 RVA: 0x001C41BA File Offset: 0x001C23BA
		public static void ValidateGuid(string guid)
		{
			Guid.Parse(guid);
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x001C41C3 File Offset: 0x001C23C3
		public static void ValidateDateTimeOffset(string dateTimeOffset)
		{
			DateTimeOffset.Parse(dateTimeOffset);
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x001C41CC File Offset: 0x001C23CC
		public static void ValidateActivityClientIdentity(params ActivityClientIdentity[] identities)
		{
			if (identities == null)
			{
				return;
			}
			foreach (ActivityClientIdentity activityClientIdentity in identities)
			{
			}
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x001C41F4 File Offset: 0x001C23F4
		public static PickerEntity GetPickerEntity(SPListItem listItem, string lookupEntity, out SPUser spUser)
		{
			PickerEntity pickerEntity = null;
			spUser = null;
			string text = (SPGlobal.IsSPO ? "FederatedDirectoryClaimProvider,Tenant,ExtranetUsers" : null);
			try
			{
				Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters
				{
					AllowEmailAddresses = false,
					AllowMultipleEntities = false,
					MaximumEntitySuggestions = 1,
					Web = listItem.Web,
					EnabledClaimProviders = text,
					PrincipalSource = SPPrincipalSource.All,
					PrincipalType = SPPrincipalType.User
				};
				clientPeoplePickerQueryParameters.QueryString = lookupEntity;
				List<PickerEntity> list = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(clientPeoplePickerQueryParameters);
				if (list != null && list.Count == 1 && list[0].IsResolved)
				{
					pickerEntity = list[0];
					spUser = listItem.Web.AllUsers.GetByLoginNoThrow(pickerEntity.Key);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23392662U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.GetPickerEntity: Exception while Getting PickerEntity. Exception: [{0}]", new object[] { ex });
			}
			return pickerEntity;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x001C42E4 File Offset: 0x001C24E4
		public static SPUser TryEnsureUser(SPListItem listItem, string resolvedEntity)
		{
			SPUser spuser = null;
			try
			{
				spuser = listItem.Web.EnsureUser(resolvedEntity);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23392663U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.EnsurePermissionedEntity: Exception while using EnsureUser. Exception: [{0}]", new object[] { ex });
			}
			return spuser;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x001C4338 File Offset: 0x001C2538
		private static List<RecipientInternal> ConvertActivityClientIdentitiesToRecipientInternals(ActivityClientIdentity[] identities)
		{
			List<RecipientInternal> list = new List<RecipientInternal>();
			if (identities == null)
			{
				throw new ArgumentNullException("identities");
			}
			foreach (ActivityClientIdentity activityClientIdentity in identities)
			{
				RecipientInternal recipientInternal = new RecipientInternal();
				if (!string.IsNullOrEmpty(activityClientIdentity.Email))
				{
					recipientInternal.Email = activityClientIdentity.Email;
					list.Add(recipientInternal);
				}
				else if (!string.IsNullOrEmpty(activityClientIdentity.ObjectId))
				{
					string[] array = activityClientIdentity.ObjectId.Split(new string[] { "::" }, StringSplitOptions.RemoveEmptyEntries);
					if (array != null && array.Length == 3)
					{
						recipientInternal.Email = array[1];
					}
					else
					{
						recipientInternal.Email = activityClientIdentity.ObjectId;
					}
					list.Add(recipientInternal);
				}
			}
			return new HashSet<RecipientInternal>(list).ToList<RecipientInternal>();
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x001C4404 File Offset: 0x001C2604
		public static List<SPActivityUser> ValidateActivityClientIdentities(SPListItem item, ActivityClientIdentity[] identities, SPActivityAccessor.SPActivityPeopleTypeSQL audienceType, out List<SPUser> validatedSPUserList)
		{
			List<SPActivityUser> list = new List<SPActivityUser>();
			validatedSPUserList = new List<SPUser>();
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (identities == null || identities.Length == 0)
			{
				return list;
			}
			ULS.SendTraceTag(23392664U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.ValidateActivityClientIdentities: Validating {0} ActivityClientIdentities for audience type: {1}", new object[]
			{
				identities.Count<ActivityClientIdentity>(),
				audienceType.ToString()
			});
			List<RecipientInternal> list2 = ActivityUtils.ConvertActivityClientIdentitiesToRecipientInternals(identities);
			List<SPUserPermissionResult> list3 = item.CheckPermissionsInternal(list2.ToArray());
			foreach (SPUserPermissionResult spuserPermissionResult in list3)
			{
				if (spuserPermissionResult.HasAccess && !string.IsNullOrEmpty(spuserPermissionResult.ResolvedEntity))
				{
					if (spuserPermissionResult.User == null)
					{
						spuserPermissionResult.User = ActivityUtils.TryEnsureUser(item, spuserPermissionResult.ResolvedEntity);
					}
					if (spuserPermissionResult.User != null)
					{
						list.Add(new SPActivityUser(audienceType, spuserPermissionResult.User.ID));
						validatedSPUserList.Add(spuserPermissionResult.User);
					}
				}
			}
			ULS.SendTraceTag(23392665U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.ValidateActivityClientIdentities: Number of validated audience: {0}", new object[] { list.Count });
			return list;
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x001C4550 File Offset: 0x001C2750
		public static List<SPActivityUser> ValidateActivityClientIdentities(ActivityResource resource, ActivityClientIdentity[] identities, SPActivityAccessor.SPActivityPeopleTypeSQL audienceType, out List<SPUser> validatedSPUserList)
		{
			List<SPActivityUser> list = new List<SPActivityUser>();
			validatedSPUserList = new List<SPUser>();
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			if (identities == null || identities.Length == 0)
			{
				return list;
			}
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem != null)
			{
				return ActivityUtils.ValidateActivityClientIdentities(activityResourceListItem.Item, identities, audienceType, out validatedSPUserList);
			}
			List<SPActivityUser> list2 = new List<SPActivityUser>();
			foreach (ActivityClientIdentity activityClientIdentity in identities)
			{
				if (activityClientIdentity.Email != null)
				{
					list2.Add(new SPActivityUser
					{
						IdType = SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email,
						IdText = activityClientIdentity.Email,
						PeopleType = audienceType
					});
				}
			}
			return list2;
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x001C45F4 File Offset: 0x001C27F4
		public static ContentActions? ValidateAction(string contentAction)
		{
			if (contentAction == null)
			{
				return null;
			}
			char[] array = contentAction.ToLower().ToCharArray();
			if (array.Length > 0)
			{
				array[0] = char.ToUpper(array[0]);
				string text = new string(array);
				ContentActions contentActions;
				if (Enum.TryParse<ContentActions>(text, out contentActions))
				{
					return new ContentActions?(contentActions);
				}
			}
			throw new ArgumentException("contentAction has illegal value");
		}

		// Token: 0x06001C13 RID: 7187 RVA: 0x001C4650 File Offset: 0x001C2850
		internal static string GenerateUniqueTelemetryId(SPFile spFile, string activityId)
		{
			return string.Join(":", new string[]
			{
				"v1.0",
				spFile.SiteId.ToString(),
				spFile.UniqueId.ToString(),
				activityId
			});
		}

		// Token: 0x06001C14 RID: 7188 RVA: 0x001C46AC File Offset: 0x001C28AC
		internal static string GenerateUniqueTelemetryId(ActivityResource resource, string activityId)
		{
			return string.Join(":", new string[]
			{
				"v1.0",
				resource.SiteId.ToString(),
				resource.UniqueId.ToString(),
				activityId
			});
		}

		// Token: 0x06001C15 RID: 7189 RVA: 0x001C4708 File Offset: 0x001C2908
		internal static string GetServerRelativeUrl(SPWeb web, string initUrl)
		{
			string text = web.GetServerRelativeUrlFromUrl(initUrl);
			if (text.StartsWith("/", StringComparison.InvariantCulture))
			{
				text = text.Substring(1);
			}
			return text;
		}

		// Token: 0x06001C16 RID: 7190 RVA: 0x001C4734 File Offset: 0x001C2934
		internal static T DeserializeFromStream<T>(Stream stream) where T : class
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (!stream.CanRead)
			{
				throw new ArgumentException("Json stream must support reading.");
			}
			T t;
			using (StreamReader streamReader = new StreamReader(stream))
			{
				using (JsonReader jsonReader = new JsonTextReader(streamReader))
				{
					JsonSerializer jsonSerializer = new JsonSerializer();
					t = jsonSerializer.Deserialize<T>(jsonReader);
				}
			}
			return t;
		}

		// Token: 0x06001C17 RID: 7191 RVA: 0x001C47B4 File Offset: 0x001C29B4
		internal static void SerializeToStream(JObject obj, Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			using (StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(false), 1024, true))
			{
				using (JsonTextWriter jsonTextWriter = new JsonTextWriter(streamWriter))
				{
					JsonSerializer jsonSerializer = new JsonSerializer();
					jsonSerializer.Serialize(jsonTextWriter, obj);
					jsonTextWriter.Flush();
					stream.Seek(0L, SeekOrigin.Begin);
				}
			}
		}

		// Token: 0x06001C18 RID: 7192 RVA: 0x001C484C File Offset: 0x001C2A4C
		internal static string FromUrlSafe(string token)
		{
			int num = 4;
			int num2 = (num - token.Length % num) % num;
			return token.Replace("-", "+").Replace("_", "/").PadRight(token.Length + num2, '=');
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x001C4898 File Offset: 0x001C2A98
		internal static string ToUrlSafe(string token)
		{
			return token.Replace("+", "-").Replace("/", "_").Replace("=", string.Empty);
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x001C48D8 File Offset: 0x001C2AD8
		internal static string UpnFromLoginName(string loginName)
		{
			string text = null;
			if (!string.IsNullOrWhiteSpace(loginName) && SPClaimEncodingManager.IsEncodedClaim(loginName))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(loginName);
				text = spclaim.Value;
			}
			return text;
		}
	}
}
