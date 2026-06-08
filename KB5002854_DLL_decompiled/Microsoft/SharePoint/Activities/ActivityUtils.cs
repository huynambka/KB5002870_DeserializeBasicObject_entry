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

namespace Microsoft.SharePoint.Activities;

internal class ActivityUtils
{
	public static void ValidateGuid(string guid)
	{
		Guid.Parse(guid);
	}

	public static void ValidateDateTimeOffset(string dateTimeOffset)
	{
		DateTimeOffset.Parse(dateTimeOffset);
	}

	public static void ValidateActivityClientIdentity(params ActivityClientIdentity[] identities)
	{
		if (identities != null)
		{
			for (int i = 0; i < identities.Length; i++)
			{
				_ = identities[i];
			}
		}
	}

	public static PickerEntity GetPickerEntity(SPListItem listItem, string lookupEntity, out SPUser spUser)
	{
		PickerEntity pickerEntity = null;
		spUser = null;
		string enabledClaimProviders = (SPGlobal.IsSPO ? "FederatedDirectoryClaimProvider,Tenant,ExtranetUsers" : null);
		try
		{
			ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters();
			clientPeoplePickerQueryParameters.AllowEmailAddresses = false;
			clientPeoplePickerQueryParameters.AllowMultipleEntities = false;
			clientPeoplePickerQueryParameters.MaximumEntitySuggestions = 1;
			clientPeoplePickerQueryParameters.Web = listItem.Web;
			clientPeoplePickerQueryParameters.EnabledClaimProviders = enabledClaimProviders;
			clientPeoplePickerQueryParameters.PrincipalSource = SPPrincipalSource.All;
			clientPeoplePickerQueryParameters.PrincipalType = SPPrincipalType.User;
			ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters2 = clientPeoplePickerQueryParameters;
			clientPeoplePickerQueryParameters2.QueryString = lookupEntity;
			List<PickerEntity> list = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(clientPeoplePickerQueryParameters2);
			if (list != null && list.Count == 1 && list[0].IsResolved)
			{
				pickerEntity = list[0];
				spUser = listItem.Web.AllUsers.GetByLoginNoThrow(pickerEntity.Key);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23392662u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.GetPickerEntity: Exception while Getting PickerEntity. Exception: [{0}]", ex);
		}
		return pickerEntity;
	}

	public static SPUser TryEnsureUser(SPListItem listItem, string resolvedEntity)
	{
		SPUser result = null;
		try
		{
			result = listItem.Web.EnsureUser(resolvedEntity);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23392663u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.EnsurePermissionedEntity: Exception while using EnsureUser. Exception: [{0}]", ex);
		}
		return result;
	}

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
				string[] array = activityClientIdentity.ObjectId.Split(new string[1] { "::" }, StringSplitOptions.RemoveEmptyEntries);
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
		return new HashSet<RecipientInternal>(list).ToList();
	}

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
		ULS.SendTraceTag(23392664u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.ValidateActivityClientIdentities: Validating {0} ActivityClientIdentities for audience type: {1}", identities.Count(), audienceType.ToString());
		List<RecipientInternal> list2 = ConvertActivityClientIdentitiesToRecipientInternals(identities);
		List<SPUserPermissionResult> list3 = item.CheckPermissionsInternal(list2.ToArray());
		foreach (SPUserPermissionResult item2 in list3)
		{
			if (item2.HasAccess && !string.IsNullOrEmpty(item2.ResolvedEntity))
			{
				if (item2.User == null)
				{
					item2.User = TryEnsureUser(item, item2.ResolvedEntity);
				}
				if (item2.User != null)
				{
					list.Add(new SPActivityUser(audienceType, item2.User.ID));
					validatedSPUserList.Add(item2.User);
				}
			}
		}
		ULS.SendTraceTag(23392665u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ActivityUtils.ValidateActivityClientIdentities: Number of validated audience: {0}", list.Count);
		return list;
	}

	public static List<SPActivityUser> ValidateActivityClientIdentities(ActivityResource resource, ActivityClientIdentity[] identities, SPActivityAccessor.SPActivityPeopleTypeSQL audienceType, out List<SPUser> validatedSPUserList)
	{
		List<SPActivityUser> result = new List<SPActivityUser>();
		validatedSPUserList = new List<SPUser>();
		if (resource == null)
		{
			throw new ArgumentNullException("resource");
		}
		if (identities == null || identities.Length == 0)
		{
			return result;
		}
		if (resource is ActivityResourceListItem activityResourceListItem)
		{
			return ValidateActivityClientIdentities(activityResourceListItem.Item, identities, audienceType, out validatedSPUserList);
		}
		List<SPActivityUser> list = new List<SPActivityUser>();
		foreach (ActivityClientIdentity activityClientIdentity in identities)
		{
			if (activityClientIdentity.Email != null)
			{
				list.Add(new SPActivityUser
				{
					IdType = SPActivityAccessor.SPActivityPeopleIdTypeSQL.PickerEntity_Email,
					IdText = activityClientIdentity.Email,
					PeopleType = audienceType
				});
			}
		}
		return list;
	}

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
			string value = new string(array);
			if (Enum.TryParse<ContentActions>(value, out var result))
			{
				return result;
			}
		}
		throw new ArgumentException("contentAction has illegal value");
	}

	internal static string GenerateUniqueTelemetryId(SPFile spFile, string activityId)
	{
		return string.Join(":", "v1.0", spFile.SiteId.ToString(), spFile.UniqueId.ToString(), activityId);
	}

	internal static string GenerateUniqueTelemetryId(ActivityResource resource, string activityId)
	{
		return string.Join(":", "v1.0", resource.SiteId.ToString(), resource.UniqueId.ToString(), activityId);
	}

	internal static string GetServerRelativeUrl(SPWeb web, string initUrl)
	{
		string text = web.GetServerRelativeUrlFromUrl(initUrl);
		if (text.StartsWith("/", StringComparison.InvariantCulture))
		{
			text = text.Substring(1);
		}
		return text;
	}

	internal static T DeserializeFromStream<T>(Stream stream) where T : class
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanRead)
		{
			throw new ArgumentException("Json stream must support reading.");
		}
		using StreamReader streamReader = new StreamReader(stream);
		JsonReader val = (JsonReader)new JsonTextReader((TextReader)streamReader);
		try
		{
			JsonSerializer val2 = new JsonSerializer();
			return val2.Deserialize<T>(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void SerializeToStream(JObject obj, Stream stream)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		using StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), 1024, leaveOpen: true);
		JsonTextWriter val = new JsonTextWriter((TextWriter)streamWriter);
		try
		{
			JsonSerializer val2 = new JsonSerializer();
			val2.Serialize((JsonWriter)(object)val, (object)obj);
			((JsonWriter)val).Flush();
			stream.Seek(0L, SeekOrigin.Begin);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string FromUrlSafe(string token)
	{
		int num = 4;
		int num2 = (num - token.Length % num) % num;
		return token.Replace("-", "+").Replace("_", "/").PadRight(token.Length + num2, '=');
	}

	internal static string ToUrlSafe(string token)
	{
		return token.Replace("+", "-").Replace("/", "_").Replace("=", string.Empty);
	}

	internal static string UpnFromLoginName(string loginName)
	{
		string result = null;
		if (!string.IsNullOrWhiteSpace(loginName) && SPClaimEncodingManager.IsEncodedClaim(loginName))
		{
			SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(loginName);
			result = sPClaim.Value;
		}
		return result;
	}
}
