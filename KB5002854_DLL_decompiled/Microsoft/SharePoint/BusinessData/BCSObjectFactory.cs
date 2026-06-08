using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData;

[ClientCallableObjectFactory(ServerTypeId = "4DA630B6-36C5-4F55-8E01-5CD40E96104D")]
internal class BCSObjectFactory : ClientCallableObjectFactory
{
	internal const string IdentityPrefix = "identity";

	internal const string EntityPrefix = "entity";

	internal const string LobSystemInstancePrefix = "lsi";

	internal const string EntityInstancePrefix = "entityinstance";

	internal const string TypeDescriptorPrefix = "typedescriptor";

	internal const string IdentifierPrefix = "identifier";

	internal const string NotificationCallbackPrefix = "notifcallback";

	internal const string SubscriptionPrefix = "subscription";

	internal const string FileBackedEntityPrefix = "entityfile";

	internal const string FileBackedLobSystemInstancePrefix = "lsifile";

	internal const string FileBackedTypeDescriptorPrefix = "typedescriptorfile";

	internal const string FileBackedIdentifierPrefix = "identifierfile";

	private static char[] s_separator = new char[1] { ':' };

	private static char[] s_subSeparator = new char[1] { ',' };

	private DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog;

	private IMetadataCatalog fileBackedMetadataCatalog;

	internal DatabaseBackedMetadataCatalog MetadataCatalog
	{
		get
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			if (databaseBackedMetadataCatalog == null)
			{
				SPSite site = SPContext.Current.Site;
				databaseBackedMetadataCatalog = (DatabaseBackedMetadataCatalog)(object)BdcClientUtil.GetMetadataCatalog(site);
				if (databaseBackedMetadataCatalog == null)
				{
					ULS.SendTraceTag(83462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrieve metadata catalog for site at url \"{0}\"", site.Url);
					throw new BdcException("ApplicationRegistry_BdcException_NullMetadataCatalog", ExceptionHelper.Instance);
				}
			}
			return databaseBackedMetadataCatalog;
		}
	}

	internal IMetadataCatalog FileBackedMetadataCatalog
	{
		get
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			if (fileBackedMetadataCatalog == null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					fileBackedMetadataCatalog = BdcClientUtil.GetFileBackedMetadataCatalog(web);
				}
				if (fileBackedMetadataCatalog == null)
				{
					ULS.SendTraceTag(804627u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve file metadata catalog for site at url \"{0}\"", web.Url);
					throw new BdcException("ApplicationRegistry_BdcException_NullMetadataCatalog", ExceptionHelper.Instance);
				}
			}
			return fileBackedMetadataCatalog;
		}
	}

	public override object GetObjectById(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			throw CreateInvalidObjectIdException(id);
		}
		IList<string> list = SplitEscapedString(s_separator[0], id);
		int count = list.Count;
		object obj = null;
		object obj2 = null;
		if (count % 2 != 0)
		{
			throw CreateInvalidObjectIdException(id);
		}
		for (int i = 0; i < count; i += 2)
		{
			string text = Unescape(s_separator[0], list[i + 1]);
			switch (list[i])
			{
			case "identity":
			{
				Identity val6 = Identity.Deserialize(text);
				obj2 = val6;
				break;
			}
			case "entity":
			{
				long num2 = long.Parse(text, CultureInfo.InvariantCulture);
				IMetadataObject byId2 = MetadataCatalog.GetById((uint)num2, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity));
				IEntity val8 = (IEntity)(object)((byId2 is IEntity) ? byId2 : null);
				obj2 = val8;
				break;
			}
			case "lsi":
			{
				long num = long.Parse(text, CultureInfo.InvariantCulture);
				IMetadataObject byId = MetadataCatalog.GetById((uint)num, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.LobSystemInstance));
				ILobSystemInstance val7 = (ILobSystemInstance)(object)((byId is ILobSystemInstance) ? byId : null);
				obj2 = val7;
				break;
			}
			case "entityinstance":
			{
				IList<string> list3 = SplitEscapedString(s_subSeparator[0], text);
				if (list3.Count != 3)
				{
					throw CreateInvalidObjectIdException(id);
				}
				string text4 = Unescape(s_subSeparator[0], list3[0]);
				string text5 = Unescape(s_subSeparator[0], list3[1]);
				string text6 = Unescape(s_subSeparator[0], list3[2]);
				IEntity val2 = (IEntity)((obj is IEntity) ? obj : null);
				Identity val3 = Identity.Deserialize(text4);
				ILobSystemInstance val4 = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)val2).GetLobSystem().GetLobSystemInstances())[text6];
				if (val4 == null)
				{
					ULS.SendTraceTag(83463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The given id '{0}' retrieved null LobSystemInstance", id);
					throw CreateInvalidObjectIdException(id);
				}
				IEntityInstance val5 = val2.FindSpecific(val3, text5, val4);
				obj2 = val5 as AbstractEntityInstance;
				break;
			}
			case "typedescriptor":
			{
				long num4 = long.Parse(text, CultureInfo.InvariantCulture);
				IMetadataObject byId4 = MetadataCatalog.GetById((uint)num4, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor));
				ITypeDescriptor val10 = (ITypeDescriptor)(object)((byId4 is ITypeDescriptor) ? byId4 : null);
				obj2 = val10;
				break;
			}
			case "identifier":
			{
				long num3 = long.Parse(text, CultureInfo.InvariantCulture);
				IMetadataObject byId3 = MetadataCatalog.GetById((uint)num3, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Identifier));
				IIdentifier val9 = (IIdentifier)(object)((byId3 is IIdentifier) ? byId3 : null);
				obj2 = val9;
				break;
			}
			case "entityfile":
			{
				IList<string> list4 = SplitEscapedString(s_subSeparator[0], text);
				if (list4.Count != 2)
				{
					throw CreateInvalidObjectIdException(id);
				}
				string text7 = Unescape(s_subSeparator[0], list4[0]);
				string text8 = Unescape(s_subSeparator[0], list4[1]);
				IEntity entity = FileBackedMetadataCatalog.GetEntity(text8, text7);
				obj2 = entity;
				break;
			}
			case "lsifile":
			{
				IList<string> list2 = SplitEscapedString(s_subSeparator[0], text);
				if (list2.Count != 2)
				{
					throw CreateInvalidObjectIdException(id);
				}
				string text2 = Unescape(s_subSeparator[0], list2[0]);
				string text3 = Unescape(s_subSeparator[0], list2[1]);
				ILobSystemInstance val = ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)FileBackedMetadataCatalog.GetLobSystem(text2).GetLobSystemInstances())[text3];
				obj2 = val;
				break;
			}
			case "typedescriptorfile":
				obj2 = GetFileBackedTypeDescriptorObjectById(text);
				CheckDeserializedObject(obj2, id);
				break;
			case "identifierfile":
				obj2 = GetFileBackedIdentifierObjectById(text);
				CheckDeserializedObject(obj2, id);
				break;
			case "notifcallback":
				obj2 = GetNotificationCallbackObjectById(text);
				CheckDeserializedObject(obj2, id);
				break;
			case "subscription":
				obj2 = GetSubscriptionObjectById(text);
				CheckDeserializedObject(obj2, id);
				break;
			default:
				throw CreateInvalidObjectIdException(id);
			}
			obj = obj2;
		}
		if (obj2 == null)
		{
			ULS.SendTraceTag(83464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The given id '{0}' retrieved null object", id);
		}
		return CreateClientObject(obj2);
	}

	private static object CreateClientObject(object obj)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		object result = null;
		if (obj != null)
		{
			Type type = obj.GetType();
			result = (typeof(IEntity).IsAssignableFrom(type) ? new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Entity((IEntity)obj) : (typeof(ILobSystemInstance).IsAssignableFrom(type) ? new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.LobSystemInstance((ILobSystemInstance)obj) : (typeof(IIdentifier).IsAssignableFrom(type) ? new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Identifier((IIdentifier)obj) : ((!typeof(ITypeDescriptor).IsAssignableFrom(type)) ? obj : new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.TypeDescriptor((ITypeDescriptor)obj)))));
		}
		return result;
	}

	private static ArgumentException CreateInvalidObjectIdException(string id)
	{
		ULS.SendTraceTag(83465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The object identity '{0}' is not valid.", id);
		return new ArgumentException(SPResource.GetString("InvalidObjectId", id));
	}

	private static void CheckDeserializedObject(object obj, string id)
	{
		if (obj == null)
		{
			CreateInvalidObjectIdException(id);
		}
	}

	private static string Escape(char charToEscape, string unescapedString)
	{
		return Util.Escape(charToEscape, unescapedString);
	}

	private static string Unescape(char charToUnescape, string escapedString)
	{
		return Util.Unescape(charToUnescape, escapedString);
	}

	private static IList<string> SplitEscapedString(char delimiter, string str)
	{
		return Util.Split(delimiter, str);
	}

	private static string CombineId(char delimeter, params string[] parts)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < parts.Length; i++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(delimeter);
			}
			stringBuilder.Append(parts[i]);
		}
		return stringBuilder.ToString();
	}

	internal static string GetIdentityCanonicalId(Identity id)
	{
		return CombineId(s_separator[0], "identity", Escape(s_separator[0], id.Serialize()));
	}

	internal static string GetEntityCanonicalId(IEntity entity)
	{
		string empty = string.Empty;
		if (((IDataClass)entity).Catalog is FileBackedMetadataCatalog)
		{
			string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], ((IMetadataStruct)entity).Name), Escape(s_subSeparator[0], ((IDataClass)entity).Namespace));
			return CombineId(s_separator[0], "entityfile", Escape(s_separator[0], unescapedString));
		}
		return CombineId(s_separator[0], "entity", ((IMetadataStruct)entity).Id.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetLobSystemInstanceCanonicalId(ILobSystemInstance lsi)
	{
		string empty = string.Empty;
		if (lsi.GetLobSystem().Catalog is FileBackedMetadataCatalog)
		{
			string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], ((IMetadataStruct)lsi.GetLobSystem()).Name), Escape(s_subSeparator[0], ((IMetadataStruct)lsi).Name));
			return CombineId(s_separator[0], "lsifile", Escape(s_separator[0], unescapedString));
		}
		return CombineId(s_separator[0], "lsi", ((IMetadataStruct)lsi).Id.ToString(CultureInfo.InvariantCulture));
	}

	internal static string GetTypeDescriptorCanonicalId(ITypeDescriptor typeDescriptor)
	{
		string empty = string.Empty;
		if (typeDescriptor.GetParameter().GetMethod().GetDataClass()
			.Catalog is FileBackedMetadataCatalog)
		{
			string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod().GetDataClass()).Name), Escape(s_subSeparator[0], typeDescriptor.GetParameter().GetMethod().GetDataClass()
				.Namespace), Escape(s_subSeparator[0], ((IMetadataStruct)typeDescriptor.GetParameter().GetMethod()).Name), typeDescriptor.GetParameter().OrdinalNumber.ToString(CultureInfo.InvariantCulture));
				return CombineId(s_separator[0], "typedescriptorfile", Escape(s_separator[0], unescapedString));
			}
			return CombineId(s_separator[0], "typedescriptor", ((IMetadataStruct)typeDescriptor).Id.ToString(CultureInfo.InvariantCulture));
		}

		internal static string GetEntityInstanceCanonicalId(IEntityInstance entityInstance)
		{
			string entityCanonicalId = GetEntityCanonicalId(entityInstance.Entity);
			string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], entityInstance.GetIdentity().Serialize()), Escape(s_subSeparator[0], entityInstance.RelatedSpecificFinderName), Escape(s_subSeparator[0], ((IMetadataStruct)entityInstance.LobSystemInstance).Name));
			return CombineId(s_separator[0], entityCanonicalId, "entityinstance", Escape(s_separator[0], unescapedString));
		}

		internal static string GetIdentifierCanonicalId(IIdentifier identifier)
		{
			string empty = string.Empty;
			if (((IDataClass)identifier.GetEntity()).Catalog is FileBackedMetadataCatalog)
			{
				string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], ((IMetadataStruct)identifier.GetEntity()).Name), Escape(s_subSeparator[0], ((IDataClass)identifier.GetEntity()).Namespace), identifier.OrdinalNumber.ToString(CultureInfo.InvariantCulture));
				return CombineId(s_separator[0], "identifierfile", Escape(s_separator[0], unescapedString));
			}
			return CombineId(s_separator[0], "identifier", ((IMetadataStruct)identifier).Id.ToString(CultureInfo.InvariantCulture));
		}

		internal static string GetNotificationCallbackCanonicalId(NotificationCallback callback)
		{
			string empty = string.Empty;
			string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], callback.NotificationEndpoint), Escape(s_subSeparator[0], callback.NotificationForwarderType), Escape(s_subSeparator[0], callback.NotificationContext ?? string.Empty));
			return CombineId(s_separator[0], "notifcallback", Escape(s_separator[0], unescapedString));
		}

		internal static string GetSubscriptionCanonicalId(Subscription subscription)
		{
			string empty = string.Empty;
			string serializedLobSubscriptionId = SubscriptionExtended.GetSerializedLobSubscriptionId(subscription.ID);
			string unescapedString = CombineId(s_subSeparator[0], Escape(s_subSeparator[0], serializedLobSubscriptionId), Escape(s_subSeparator[0], subscription.Hash));
			return CombineId(s_separator[0], "subscription", Escape(s_separator[0], unescapedString));
		}

		private ITypeDescriptor GetFileBackedTypeDescriptorObjectById(string unescapedIdValue)
		{
			IList<string> list = SplitEscapedString(s_subSeparator[0], unescapedIdValue);
			if (list.Count != 4)
			{
				return null;
			}
			string text = Unescape(s_subSeparator[0], list[0]);
			string text2 = Unescape(s_subSeparator[0], list[1]);
			string text3 = Unescape(s_subSeparator[0], list[2]);
			int num = int.Parse(list[3], CultureInfo.InvariantCulture);
			return ((IReadOnlyCollection<IParameter>)(object)((IReadOnlyDictionary<string, IMethod>)(object)((IDataClass)FileBackedMetadataCatalog.GetEntity(text2, text)).GetMethods())[text3].GetParameters())[num].GetRootTypeDescriptor();
		}

		private IIdentifier GetFileBackedIdentifierObjectById(string unescapedIdValue)
		{
			IList<string> list = SplitEscapedString(s_subSeparator[0], unescapedIdValue);
			if (list.Count != 3)
			{
				return null;
			}
			string text = Unescape(s_subSeparator[0], list[0]);
			string text2 = Unescape(s_subSeparator[0], list[1]);
			int num = int.Parse(list[2], CultureInfo.InvariantCulture);
			return ((IReadOnlyCollection<IIdentifier>)(object)FileBackedMetadataCatalog.GetEntity(text2, text).GetIdentifiers())[num];
		}

		private NotificationCallback GetNotificationCallbackObjectById(string unescapedIdValue)
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected O, but got Unknown
			IList<string> list = SplitEscapedString(s_subSeparator[0], unescapedIdValue);
			if (list.Count < 2)
			{
				return null;
			}
			string text = Unescape(s_subSeparator[0], list[0]);
			string notificationForwarderType = Unescape(s_subSeparator[0], list[1]);
			string notificationContext = string.Empty;
			if (list.Count > 2)
			{
				notificationContext = Unescape(s_subSeparator[0], list[2]);
			}
			NotificationCallback val = new NotificationCallback(text);
			val.NotificationForwarderType = notificationForwarderType;
			val.NotificationContext = notificationContext;
			return val;
		}

		private Subscription GetSubscriptionObjectById(string unescapedIdValue)
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Expected O, but got Unknown
			IList<string> list = SplitEscapedString(s_subSeparator[0], unescapedIdValue);
			if (list.Count != 2)
			{
				return null;
			}
			string serializedLobSubscriptionId = Unescape(s_subSeparator[0], list[0]);
			string text = Unescape(s_subSeparator[0], list[1]);
			Dictionary<string, object> dictionary = SubscriptionExtended.DeserializeLobSubscriptionId(serializedLobSubscriptionId);
			return new Subscription((IDictionary<string, object>)dictionary, text);
		}
	}
