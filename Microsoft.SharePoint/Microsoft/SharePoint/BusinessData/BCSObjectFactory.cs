using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData
{
	// Token: 0x020037FC RID: 14332
	[ClientCallableObjectFactory(ServerTypeId = "4DA630B6-36C5-4F55-8E01-5CD40E96104D")]
	internal class BCSObjectFactory : ClientCallableObjectFactory
	{
		// Token: 0x1700A7C1 RID: 42945
		// (get) Token: 0x060211A3 RID: 135587 RVA: 0x00B7C648 File Offset: 0x00B7A848
		internal DatabaseBackedMetadataCatalog MetadataCatalog
		{
			get
			{
				if (this.databaseBackedMetadataCatalog == null)
				{
					SPSite site = SPContext.Current.Site;
					this.databaseBackedMetadataCatalog = (DatabaseBackedMetadataCatalog)BdcClientUtil.GetMetadataCatalog(site);
					if (this.databaseBackedMetadataCatalog == null)
					{
						ULS.SendTraceTag(83462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Failed to retrieve metadata catalog for site at url \"{0}\"", new object[] { site.Url });
						throw new BdcException("ApplicationRegistry_BdcException_NullMetadataCatalog", ExceptionHelper.Instance);
					}
				}
				return this.databaseBackedMetadataCatalog;
			}
		}

		// Token: 0x1700A7C2 RID: 42946
		// (get) Token: 0x060211A4 RID: 135588 RVA: 0x00B7C6C0 File Offset: 0x00B7A8C0
		internal IMetadataCatalog FileBackedMetadataCatalog
		{
			get
			{
				if (this.fileBackedMetadataCatalog == null)
				{
					SPWeb web = SPContext.Current.Web;
					if (web != null)
					{
						this.fileBackedMetadataCatalog = BdcClientUtil.GetFileBackedMetadataCatalog(web, null);
					}
					if (this.fileBackedMetadataCatalog == null)
					{
						ULS.SendTraceTag(804627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve file metadata catalog for site at url \"{0}\"", new object[] { web.Url });
						throw new BdcException("ApplicationRegistry_BdcException_NullMetadataCatalog", ExceptionHelper.Instance);
					}
				}
				return this.fileBackedMetadataCatalog;
			}
		}

		// Token: 0x060211A5 RID: 135589 RVA: 0x00B7C738 File Offset: 0x00B7A938
		public override object GetObjectById(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				throw BCSObjectFactory.CreateInvalidObjectIdException(id);
			}
			IList<string> list = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_separator[0], id);
			int count = list.Count;
			object obj = null;
			object obj2 = null;
			if (count % 2 != 0)
			{
				throw BCSObjectFactory.CreateInvalidObjectIdException(id);
			}
			int i = 0;
			while (i < count)
			{
				string text = BCSObjectFactory.Unescape(BCSObjectFactory.s_separator[0], list[i + 1]);
				string text2;
				if ((text2 = list[i]) != null)
				{
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x602090a-1 == null)
					{
						<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x602090a-1 = new Dictionary<string, int>(12)
						{
							{ "identity", 0 },
							{ "entity", 1 },
							{ "lsi", 2 },
							{ "entityinstance", 3 },
							{ "typedescriptor", 4 },
							{ "identifier", 5 },
							{ "entityfile", 6 },
							{ "lsifile", 7 },
							{ "typedescriptorfile", 8 },
							{ "identifierfile", 9 },
							{ "notifcallback", 10 },
							{ "subscription", 11 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x602090a-1.TryGetValue(text2, out num))
					{
						switch (num)
						{
						case 0:
						{
							Identity identity = Identity.Deserialize(text);
							obj2 = identity;
							break;
						}
						case 1:
						{
							long num2 = long.Parse(text, CultureInfo.InvariantCulture);
							IEntity entity = this.MetadataCatalog.GetById((uint)num2, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Entity)) as IEntity;
							obj2 = entity;
							break;
						}
						case 2:
						{
							long num3 = long.Parse(text, CultureInfo.InvariantCulture);
							ILobSystemInstance lobSystemInstance = this.MetadataCatalog.GetById((uint)num3, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.LobSystemInstance)) as ILobSystemInstance;
							obj2 = lobSystemInstance;
							break;
						}
						case 3:
						{
							IList<string> list2 = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], text);
							if (list2.Count != 3)
							{
								throw BCSObjectFactory.CreateInvalidObjectIdException(id);
							}
							string text3 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list2[0]);
							string text4 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list2[1]);
							string text5 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list2[2]);
							IEntity entity2 = obj as IEntity;
							Identity identity2 = Identity.Deserialize(text3);
							ILobSystemInstance lobSystemInstance2 = entity2.GetLobSystem().GetLobSystemInstances()[text5];
							if (lobSystemInstance2 == null)
							{
								ULS.SendTraceTag(83463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The given id '{0}' retrieved null LobSystemInstance", new object[] { id });
								throw BCSObjectFactory.CreateInvalidObjectIdException(id);
							}
							IEntityInstance entityInstance = entity2.FindSpecific(identity2, text4, lobSystemInstance2);
							obj2 = entityInstance as AbstractEntityInstance;
							break;
						}
						case 4:
						{
							long num4 = long.Parse(text, CultureInfo.InvariantCulture);
							ITypeDescriptor typeDescriptor = this.MetadataCatalog.GetById((uint)num4, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.TypeDescriptor)) as ITypeDescriptor;
							obj2 = typeDescriptor;
							break;
						}
						case 5:
						{
							long num5 = long.Parse(text, CultureInfo.InvariantCulture);
							IIdentifier identifier = this.MetadataCatalog.GetById((uint)num5, typeof(Microsoft.SharePoint.BusinessData.MetadataModel.Static.Identifier)) as IIdentifier;
							obj2 = identifier;
							break;
						}
						case 6:
						{
							IList<string> list3 = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], text);
							if (list3.Count != 2)
							{
								throw BCSObjectFactory.CreateInvalidObjectIdException(id);
							}
							string text6 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list3[0]);
							string text7 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list3[1]);
							IEntity entity3 = this.FileBackedMetadataCatalog.GetEntity(text7, text6);
							obj2 = entity3;
							break;
						}
						case 7:
						{
							IList<string> list4 = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], text);
							if (list4.Count != 2)
							{
								throw BCSObjectFactory.CreateInvalidObjectIdException(id);
							}
							string text8 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list4[0]);
							string text9 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list4[1]);
							ILobSystemInstance lobSystemInstance3 = this.FileBackedMetadataCatalog.GetLobSystem(text8).GetLobSystemInstances()[text9];
							obj2 = lobSystemInstance3;
							break;
						}
						case 8:
							obj2 = this.GetFileBackedTypeDescriptorObjectById(text);
							BCSObjectFactory.CheckDeserializedObject(obj2, id);
							break;
						case 9:
							obj2 = this.GetFileBackedIdentifierObjectById(text);
							BCSObjectFactory.CheckDeserializedObject(obj2, id);
							break;
						case 10:
							obj2 = this.GetNotificationCallbackObjectById(text);
							BCSObjectFactory.CheckDeserializedObject(obj2, id);
							break;
						case 11:
							obj2 = this.GetSubscriptionObjectById(text);
							BCSObjectFactory.CheckDeserializedObject(obj2, id);
							break;
						default:
							goto IL_0437;
						}
						obj = obj2;
						i += 2;
						continue;
					}
				}
				IL_0437:
				throw BCSObjectFactory.CreateInvalidObjectIdException(id);
			}
			if (obj2 == null)
			{
				ULS.SendTraceTag(83464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The given id '{0}' retrieved null object", new object[] { id });
			}
			return BCSObjectFactory.CreateClientObject(obj2);
		}

		// Token: 0x060211A6 RID: 135590 RVA: 0x00B7CBC4 File Offset: 0x00B7ADC4
		private static object CreateClientObject(object obj)
		{
			object obj2 = null;
			if (obj != null)
			{
				Type type = obj.GetType();
				if (typeof(IEntity).IsAssignableFrom(type))
				{
					obj2 = new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Entity((IEntity)obj);
				}
				else if (typeof(ILobSystemInstance).IsAssignableFrom(type))
				{
					obj2 = new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.LobSystemInstance((ILobSystemInstance)obj);
				}
				else if (typeof(IIdentifier).IsAssignableFrom(type))
				{
					obj2 = new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.Identifier((IIdentifier)obj);
				}
				else if (typeof(ITypeDescriptor).IsAssignableFrom(type))
				{
					obj2 = new Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.TypeDescriptor((ITypeDescriptor)obj);
				}
				else
				{
					obj2 = obj;
				}
			}
			return obj2;
		}

		// Token: 0x060211A7 RID: 135591 RVA: 0x00B7CC64 File Offset: 0x00B7AE64
		private static ArgumentException CreateInvalidObjectIdException(string id)
		{
			ULS.SendTraceTag(83465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "The object identity '{0}' is not valid.", new object[] { id });
			return new ArgumentException(SPResource.GetString("InvalidObjectId", new object[] { id }));
		}

		// Token: 0x060211A8 RID: 135592 RVA: 0x00B7CCAE File Offset: 0x00B7AEAE
		private static void CheckDeserializedObject(object obj, string id)
		{
			if (obj == null)
			{
				BCSObjectFactory.CreateInvalidObjectIdException(id);
			}
		}

		// Token: 0x060211A9 RID: 135593 RVA: 0x00B7CCBA File Offset: 0x00B7AEBA
		private static string Escape(char charToEscape, string unescapedString)
		{
			return Microsoft.BusinessData.Infrastructure.Util.Escape(charToEscape, unescapedString);
		}

		// Token: 0x060211AA RID: 135594 RVA: 0x00B7CCC3 File Offset: 0x00B7AEC3
		private static string Unescape(char charToUnescape, string escapedString)
		{
			return Microsoft.BusinessData.Infrastructure.Util.Unescape(charToUnescape, escapedString);
		}

		// Token: 0x060211AB RID: 135595 RVA: 0x00B7CCCC File Offset: 0x00B7AECC
		private static IList<string> SplitEscapedString(char delimiter, string str)
		{
			return Microsoft.BusinessData.Infrastructure.Util.Split(delimiter, str);
		}

		// Token: 0x060211AC RID: 135596 RVA: 0x00B7CCD8 File Offset: 0x00B7AED8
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

		// Token: 0x060211AD RID: 135597 RVA: 0x00B7CD1C File Offset: 0x00B7AF1C
		internal static string GetIdentityCanonicalId(Identity id)
		{
			return BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
			{
				"identity",
				BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], id.Serialize())
			});
		}

		// Token: 0x060211AE RID: 135598 RVA: 0x00B7CD5C File Offset: 0x00B7AF5C
		internal static string GetEntityCanonicalId(IEntity entity)
		{
			string text = string.Empty;
			if (entity.Catalog is FileBackedMetadataCatalog)
			{
				string text2 = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
				{
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], entity.Name),
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], entity.Namespace)
				});
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"entityfile",
					BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text2)
				});
			}
			else
			{
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"entity",
					entity.Id.ToString(CultureInfo.InvariantCulture)
				});
			}
			return text;
		}

		// Token: 0x060211AF RID: 135599 RVA: 0x00B7CE24 File Offset: 0x00B7B024
		internal static string GetLobSystemInstanceCanonicalId(ILobSystemInstance lsi)
		{
			string text = string.Empty;
			if (lsi.GetLobSystem().Catalog is FileBackedMetadataCatalog)
			{
				string text2 = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
				{
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], lsi.GetLobSystem().Name),
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], lsi.Name)
				});
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"lsifile",
					BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text2)
				});
			}
			else
			{
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"lsi",
					lsi.Id.ToString(CultureInfo.InvariantCulture)
				});
			}
			return text;
		}

		// Token: 0x060211B0 RID: 135600 RVA: 0x00B7CEF8 File Offset: 0x00B7B0F8
		internal static string GetTypeDescriptorCanonicalId(ITypeDescriptor typeDescriptor)
		{
			string text = string.Empty;
			if (typeDescriptor.GetParameter().GetMethod().GetDataClass()
				.Catalog is FileBackedMetadataCatalog)
			{
				string text2 = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
				{
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Name),
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], typeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Namespace),
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], typeDescriptor.GetParameter().GetMethod().Name),
					typeDescriptor.GetParameter().OrdinalNumber.ToString(CultureInfo.InvariantCulture)
				});
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"typedescriptorfile",
					BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text2)
				});
			}
			else
			{
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"typedescriptor",
					typeDescriptor.Id.ToString(CultureInfo.InvariantCulture)
				});
			}
			return text;
		}

		// Token: 0x060211B1 RID: 135601 RVA: 0x00B7D030 File Offset: 0x00B7B230
		internal static string GetEntityInstanceCanonicalId(IEntityInstance entityInstance)
		{
			string entityCanonicalId = BCSObjectFactory.GetEntityCanonicalId(entityInstance.Entity);
			string text = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
			{
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], entityInstance.GetIdentity().Serialize()),
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], entityInstance.RelatedSpecificFinderName),
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], entityInstance.LobSystemInstance.Name)
			});
			return BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
			{
				entityCanonicalId,
				"entityinstance",
				BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text)
			});
		}

		// Token: 0x060211B2 RID: 135602 RVA: 0x00B7D0E0 File Offset: 0x00B7B2E0
		internal static string GetIdentifierCanonicalId(IIdentifier identifier)
		{
			string text = string.Empty;
			if (identifier.GetEntity().Catalog is FileBackedMetadataCatalog)
			{
				string text2 = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
				{
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], identifier.GetEntity().Name),
					BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], identifier.GetEntity().Namespace),
					identifier.OrdinalNumber.ToString(CultureInfo.InvariantCulture)
				});
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"identifierfile",
					BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text2)
				});
			}
			else
			{
				text = BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
				{
					"identifier",
					identifier.Id.ToString(CultureInfo.InvariantCulture)
				});
			}
			return text;
		}

		// Token: 0x060211B3 RID: 135603 RVA: 0x00B7D1D4 File Offset: 0x00B7B3D4
		internal static string GetNotificationCallbackCanonicalId(Microsoft.BusinessData.Runtime.NotificationCallback callback)
		{
			string empty = string.Empty;
			string text = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
			{
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], callback.NotificationEndpoint),
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], callback.NotificationForwarderType),
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], callback.NotificationContext ?? string.Empty)
			});
			return BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
			{
				"notifcallback",
				BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text)
			});
		}

		// Token: 0x060211B4 RID: 135604 RVA: 0x00B7D274 File Offset: 0x00B7B474
		internal static string GetSubscriptionCanonicalId(Microsoft.BusinessData.Runtime.Subscription subscription)
		{
			string empty = string.Empty;
			string serializedLobSubscriptionId = SubscriptionExtended.GetSerializedLobSubscriptionId(subscription.ID);
			string text = BCSObjectFactory.CombineId(BCSObjectFactory.s_subSeparator[0], new string[]
			{
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], serializedLobSubscriptionId),
				BCSObjectFactory.Escape(BCSObjectFactory.s_subSeparator[0], subscription.Hash)
			});
			return BCSObjectFactory.CombineId(BCSObjectFactory.s_separator[0], new string[]
			{
				"subscription",
				BCSObjectFactory.Escape(BCSObjectFactory.s_separator[0], text)
			});
		}

		// Token: 0x060211B5 RID: 135605 RVA: 0x00B7D300 File Offset: 0x00B7B500
		private ITypeDescriptor GetFileBackedTypeDescriptorObjectById(string unescapedIdValue)
		{
			IList<string> list = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], unescapedIdValue);
			if (list.Count != 4)
			{
				return null;
			}
			string text = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[0]);
			string text2 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[1]);
			string text3 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[2]);
			int num = int.Parse(list[3], CultureInfo.InvariantCulture);
			return this.FileBackedMetadataCatalog.GetEntity(text2, text).GetMethods()[text3].GetParameters()[num].GetRootTypeDescriptor();
		}

		// Token: 0x060211B6 RID: 135606 RVA: 0x00B7D3A4 File Offset: 0x00B7B5A4
		private IIdentifier GetFileBackedIdentifierObjectById(string unescapedIdValue)
		{
			IList<string> list = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], unescapedIdValue);
			if (list.Count != 3)
			{
				return null;
			}
			string text = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[0]);
			string text2 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[1]);
			int num = int.Parse(list[2], CultureInfo.InvariantCulture);
			return this.FileBackedMetadataCatalog.GetEntity(text2, text).GetIdentifiers()[num];
		}

		// Token: 0x060211B7 RID: 135607 RVA: 0x00B7D420 File Offset: 0x00B7B620
		private Microsoft.BusinessData.Runtime.NotificationCallback GetNotificationCallbackObjectById(string unescapedIdValue)
		{
			IList<string> list = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], unescapedIdValue);
			if (list.Count < 2)
			{
				return null;
			}
			string text = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[0]);
			string text2 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[1]);
			string text3 = string.Empty;
			if (list.Count > 2)
			{
				text3 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[2]);
			}
			return new Microsoft.BusinessData.Runtime.NotificationCallback(text)
			{
				NotificationForwarderType = text2,
				NotificationContext = text3
			};
		}

		// Token: 0x060211B8 RID: 135608 RVA: 0x00B7D4AC File Offset: 0x00B7B6AC
		private Microsoft.BusinessData.Runtime.Subscription GetSubscriptionObjectById(string unescapedIdValue)
		{
			IList<string> list = BCSObjectFactory.SplitEscapedString(BCSObjectFactory.s_subSeparator[0], unescapedIdValue);
			if (list.Count != 2)
			{
				return null;
			}
			string text = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[0]);
			string text2 = BCSObjectFactory.Unescape(BCSObjectFactory.s_subSeparator[0], list[1]);
			Dictionary<string, object> dictionary = SubscriptionExtended.DeserializeLobSubscriptionId(text);
			return new Microsoft.BusinessData.Runtime.Subscription(dictionary, text2);
		}

		// Token: 0x0401ADF7 RID: 110071
		internal const string IdentityPrefix = "identity";

		// Token: 0x0401ADF8 RID: 110072
		internal const string EntityPrefix = "entity";

		// Token: 0x0401ADF9 RID: 110073
		internal const string LobSystemInstancePrefix = "lsi";

		// Token: 0x0401ADFA RID: 110074
		internal const string EntityInstancePrefix = "entityinstance";

		// Token: 0x0401ADFB RID: 110075
		internal const string TypeDescriptorPrefix = "typedescriptor";

		// Token: 0x0401ADFC RID: 110076
		internal const string IdentifierPrefix = "identifier";

		// Token: 0x0401ADFD RID: 110077
		internal const string NotificationCallbackPrefix = "notifcallback";

		// Token: 0x0401ADFE RID: 110078
		internal const string SubscriptionPrefix = "subscription";

		// Token: 0x0401ADFF RID: 110079
		internal const string FileBackedEntityPrefix = "entityfile";

		// Token: 0x0401AE00 RID: 110080
		internal const string FileBackedLobSystemInstancePrefix = "lsifile";

		// Token: 0x0401AE01 RID: 110081
		internal const string FileBackedTypeDescriptorPrefix = "typedescriptorfile";

		// Token: 0x0401AE02 RID: 110082
		internal const string FileBackedIdentifierPrefix = "identifierfile";

		// Token: 0x0401AE03 RID: 110083
		private static char[] s_separator = new char[] { ':' };

		// Token: 0x0401AE04 RID: 110084
		private static char[] s_subSeparator = new char[] { ',' };

		// Token: 0x0401AE05 RID: 110085
		private DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog;

		// Token: 0x0401AE06 RID: 110086
		private IMetadataCatalog fileBackedMetadataCatalog;
	}
}
