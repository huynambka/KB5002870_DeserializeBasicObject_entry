using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003005 RID: 12293
	internal class BinaryWebPartSerializer : BinaryWebPartSerialization
	{
		// Token: 0x0601DC59 RID: 121945 RVA: 0x00A492D4 File Offset: 0x00A474D4
		internal static BinaryWebPartSerializer CreateBinaryWebPartSerializer(SPWebPartManager manager, WebPart webPart)
		{
			BinaryWebPartSerializer binaryWebPartSerializer;
			if (webPart is SPUserCodeWebPart)
			{
				binaryWebPartSerializer = new SPUserCodeWebPartSerializer(manager, webPart);
			}
			else if (webPart is ClientWebPart)
			{
				binaryWebPartSerializer = new ClientWebPartSerializer(manager, webPart);
			}
			else
			{
				binaryWebPartSerializer = new BinaryWebPartSerializer(manager, webPart);
			}
			return binaryWebPartSerializer;
		}

		// Token: 0x0601DC5A RID: 121946 RVA: 0x00A4930E File Offset: 0x00A4750E
		protected BinaryWebPartSerializer(SPWebPartManager manager, WebPart webPart)
			: base(manager)
		{
			this.m_webPart = webPart;
			this.m_webPartType = webPart.GetType();
			this.m_attachedProperties = ((manager == null) ? null : manager.AttachedProperties);
		}

		// Token: 0x17009920 RID: 39200
		// (get) Token: 0x0601DC5B RID: 121947 RVA: 0x00A4933C File Offset: 0x00A4753C
		internal string[][] UnverifiedProperties
		{
			get
			{
				return this.GetUnverifiedPersonalizableProperties();
			}
		}

		// Token: 0x17009921 RID: 39201
		// (get) Token: 0x0601DC5C RID: 121948 RVA: 0x00A49344 File Offset: 0x00A47544
		protected WebPart WebPart
		{
			get
			{
				return this.m_webPart;
			}
		}

		// Token: 0x17009922 RID: 39202
		// (get) Token: 0x0601DC5D RID: 121949 RVA: 0x00A4934C File Offset: 0x00A4754C
		protected Type WebPartType
		{
			get
			{
				return this.m_webPartType;
			}
		}

		// Token: 0x17009923 RID: 39203
		// (get) Token: 0x0601DC5E RID: 121950 RVA: 0x00A49354 File Offset: 0x00A47554
		protected SPAttachedProperties AttachedProperties
		{
			get
			{
				return this.m_attachedProperties;
			}
		}

		// Token: 0x0601DC5F RID: 121951 RVA: 0x00A4935C File Offset: 0x00A4755C
		protected virtual int GetManagedLinkCount()
		{
			return SPWebPartReflectionHelper.GetManagedLinkCount(this.WebPartType);
		}

		// Token: 0x0601DC60 RID: 121952 RVA: 0x00A49369 File Offset: 0x00A47569
		protected virtual void OnBeginSerialize()
		{
		}

		// Token: 0x0601DC61 RID: 121953 RVA: 0x00A4936C File Offset: 0x00A4756C
		protected internal virtual Dictionary<string, SPPersonalizablePropertyEntry>[] GetPersonalizableProperties()
		{
			if (this.m_PersonalizableProperties == null)
			{
				this.m_PersonalizableProperties = new Dictionary<string, SPPersonalizablePropertyEntry>[] { SPWebPartReflectionHelper.GetPersonalizableProperties(this.WebPartType) };
			}
			return this.m_PersonalizableProperties;
		}

		// Token: 0x0601DC62 RID: 121954 RVA: 0x00A493A4 File Offset: 0x00A475A4
		protected virtual IDictionary[] GetAttachedProperties()
		{
			if (this.m_AttachedPropertiesDictionaries == null)
			{
				this.m_AttachedPropertiesDictionaries = new IDictionary[] { (this.AttachedProperties != null) ? this.AttachedProperties.GetProperties(this.WebPart) : null };
			}
			return this.m_AttachedPropertiesDictionaries;
		}

		// Token: 0x0601DC63 RID: 121955 RVA: 0x00A493EC File Offset: 0x00A475EC
		protected virtual Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
		{
			return SPWebPartReflectionHelper.GetNonPersonalizableProperties(this.WebPartType);
		}

		// Token: 0x0601DC64 RID: 121956 RVA: 0x00A493F9 File Offset: 0x00A475F9
		protected virtual string[][] GetUnverifiedPersonalizableProperties()
		{
			return null;
		}

		// Token: 0x0601DC65 RID: 121957 RVA: 0x00A493FC File Offset: 0x00A475FC
		protected virtual PersonalizationDictionary GetIPersonalizableProperties()
		{
			PersonalizationDictionary personalizationDictionary = null;
			IPersonalizable personalizable = this.m_webPart as IPersonalizable;
			if (personalizable != null)
			{
				personalizationDictionary = new PersonalizationDictionary(2);
				personalizable.Save(personalizationDictionary);
			}
			return personalizationDictionary;
		}

		// Token: 0x0601DC66 RID: 121958 RVA: 0x00A49429 File Offset: 0x00A47629
		protected virtual object ConvertPropertyValueToLinkFixup(object property, object value)
		{
			return value;
		}

		// Token: 0x0601DC67 RID: 121959 RVA: 0x00A4942C File Offset: 0x00A4762C
		protected virtual object ConvertFromLinkFixupToPropertyValue(object property, object value)
		{
			return value;
		}

		// Token: 0x0601DC68 RID: 121960 RVA: 0x00A49430 File Offset: 0x00A47630
		protected virtual bool DoesPersonalizedPropertValueMatchDefaultValue(SPPersonalizablePropertyEntry spPersonalizablePropertyEntry, object value, Control defaultControl)
		{
			object value2 = spPersonalizablePropertyEntry.GetValue(defaultControl);
			return object.Equals(value, value2);
		}

		// Token: 0x0601DC69 RID: 121961 RVA: 0x00A4944C File Offset: 0x00A4764C
		protected virtual Control GetDefaultControl()
		{
			if (this.m_defaultControl == null)
			{
				this.m_defaultControl = SPWebPartReflectionHelper.GetDefaultControl(this.m_webPart.GetType());
			}
			return this.m_defaultControl;
		}

		// Token: 0x0601DC6A RID: 121962 RVA: 0x00A49474 File Offset: 0x00A47674
		internal static string GetWebPartControlIdToSerialize(WebPart webPart, SPWebPartManager manager)
		{
			if (string.IsNullOrEmpty(webPart.ID))
			{
				return null;
			}
			Guid storageKey = WSSProps.GetStorageKey(webPart, manager.AttachedProperties);
			string text = Utility.StorageKeyToID(storageKey);
			if (string.Compare(text, webPart.ID, StringComparison.OrdinalIgnoreCase) == 0 && !manager.HasSPWebPartConnection(webPart))
			{
				return null;
			}
			return webPart.ID;
		}

		// Token: 0x0601DC6B RID: 121963 RVA: 0x00A494C4 File Offset: 0x00A476C4
		internal IBinaryWebPartDatabaseSerializedData Serialize(SerializationMode mode, BinaryWebPartSerializerFlag binaryWebPartSerializerFlags, SPSerializationBinderBase serializationBinder)
		{
			return this.Serialize(mode, binaryWebPartSerializerFlags, serializationBinder, null);
		}

		// Token: 0x0601DC6C RID: 121964 RVA: 0x00A494E0 File Offset: 0x00A476E0
		private IBinaryWebPartDatabaseSerializedData Serialize(SerializationMode mode, BinaryWebPartSerializerFlag binaryWebPartSerializerFlags, SPSerializationBinderBase serializationBinder, BinaryWebPartSerializerWriter writer)
		{
			this.OnBeginSerialize();
			IBinaryWebPartDatabaseSerializedData binaryWebPartDatabaseSerializedData = null;
			if (!this.m_haveCalledITrackingPersonalizableBeginSave)
			{
				this.m_haveCalledITrackingPersonalizableBeginSave = true;
				ITrackingPersonalizable trackingPersonalizable = this.m_webPart as ITrackingPersonalizable;
				if (trackingPersonalizable != null)
				{
					trackingPersonalizable.BeginSave();
				}
			}
			if (this.AttachedProperties != null)
			{
				if (SerializationMode.UserAndShared == mode)
				{
					this.SaveDeletedSPConnections(PersonalizationScope.Shared);
					this.SaveSPDynamicConnections(PersonalizationScope.Shared);
				}
				this.SaveDeletedSPConnections(PersonalizationScope.User);
				this.SaveSPDynamicConnections(PersonalizationScope.User);
			}
			if (writer == null)
			{
				WebPart webPart = this.m_webPart as WebPart;
				if (webPart != null)
				{
					EffectiveWebPartType effectiveWebPartType = SPWebPartManager.GetEffectiveWebPartType(this.m_webPart.GetType(), SerializationTarget.Store);
					if (EffectiveWebPartType.SharePoint == effectiveWebPartType)
					{
						BinaryWebPartSerializedDwpData binaryWebPartSerializedDwpData = new BinaryWebPartSerializedDwpData(mode);
						bool flag = base.WebPartManager != null && base.WebPartManager.DisableSafeControlsCheck;
						ArrayList arrayList = new ArrayList(15);
						SPSerializationBinderBase spserializationBinderBase;
						if (serializationBinder == null)
						{
							spserializationBinderBase = writer.SerializationBinder;
						}
						else
						{
							spserializationBinderBase = serializationBinder;
						}
						if (SerializationMode.UserAndShared == mode)
						{
							this.DemoteStateIntoSPWebPart(spserializationBinderBase, webPart, PersonalizationScope.Shared, ref arrayList);
							binaryWebPartSerializedDwpData.SetSharedData(webPart.WriteXmlGlobal(flag));
							string[] array = null;
							if (arrayList != null && arrayList.Count > 0)
							{
								array = (string[])arrayList.ToArray(typeof(string));
							}
							binaryWebPartSerializedDwpData.SetSharedDataLinks(array);
						}
						arrayList.Clear();
						this.DemoteStateIntoSPWebPart(spserializationBinderBase, webPart, PersonalizationScope.User, ref arrayList);
						binaryWebPartSerializedDwpData.SetUserData(webPart.WriteXmlPersonal(flag));
						binaryWebPartDatabaseSerializedData = binaryWebPartSerializedDwpData;
						webPart.LocalizePersonalizedProperties();
					}
				}
			}
			if (binaryWebPartDatabaseSerializedData == null)
			{
				if (writer == null)
				{
					writer = new BinaryWebPartSerializerWriter(serializationBinder, mode);
				}
				if (SerializationMode.UserAndShared == mode)
				{
					this.Serialize(PersonalizationScope.Shared, binaryWebPartSerializerFlags, writer);
				}
				this.Serialize(PersonalizationScope.User, binaryWebPartSerializerFlags, writer);
				binaryWebPartDatabaseSerializedData = writer;
			}
			return binaryWebPartDatabaseSerializedData;
		}

		// Token: 0x0601DC6D RID: 121965 RVA: 0x00A4965C File Offset: 0x00A4785C
		private void Serialize(PersonalizationScope scope, BinaryWebPartSerializerFlag binaryWebPartSerializerFlags, BinaryWebPartSerializerWriter writer)
		{
			Control defaultControl = this.GetDefaultControl();
			XsltListViewWebPart xsltListViewWebPart = defaultControl as XsltListViewWebPart;
			if (xsltListViewWebPart != null)
			{
				xsltListViewWebPart._bDefaultControl = true;
				if (base.WebPartManager != null && base.WebPartManager.Page != null && base.WebPartManager.Page is WikiEditPage)
				{
					xsltListViewWebPart._bInsideWikiPage = true;
				}
				if (this.m_webPart != null)
				{
					XsltListViewWebPart xsltListViewWebPart2 = this.m_webPart as XsltListViewWebPart;
					if (xsltListViewWebPart2 != null && xsltListViewWebPart2.Web != null && !Guid.Empty.Equals(xsltListViewWebPart2.ListId))
					{
						xsltListViewWebPart.Web = xsltListViewWebPart2.Web;
						Guid listId = xsltListViewWebPart2.ListId;
						ULS.SendTraceTag(3465352U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Changing the default XLVWP's ListID to {0}", new object[] { listId.ToString("B") }));
						xsltListViewWebPart.ListId = listId;
					}
				}
			}
			if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskNonPersonalized))
			{
				Dictionary<string, PropertyInfo> nonPersonalizableProperties = this.GetNonPersonalizableProperties();
				if (PersonalizationScope.Shared == scope && nonPersonalizableProperties != null && nonPersonalizableProperties.Count > 0)
				{
					ArrayList arrayList = null;
					foreach (KeyValuePair<string, PropertyInfo> keyValuePair in nonPersonalizableProperties)
					{
						ArrayList arrayList2 = null;
						PropertyInfo value;
						object obj;
						try
						{
							value = keyValuePair.Value;
							obj = value.GetValue(this.m_webPart, null);
							object value2 = value.GetValue(defaultControl, null);
							if (!binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.SerializeDefaultValues) && object.Equals(obj, value2))
							{
								continue;
							}
						}
						catch
						{
							continue;
						}
						if (arrayList == null)
						{
							arrayList = new ArrayList(1);
							arrayList.Add(obj);
						}
						else
						{
							arrayList[0] = obj;
						}
						try
						{
							byte[] array = Utility.SerializeArrayList(writer.SerializationBinder, arrayList);
							object[] array2 = BinaryWebPartSerialization.ByteArrayToObjectArray(writer.SerializationBinder, array);
							if (!object.Equals(obj, array2[0]))
							{
								continue;
							}
						}
						catch
						{
							continue;
						}
						object obj2 = BinaryWebPartSerialization.TokenizeString(keyValuePair.Key);
						if (this.AttachedProperties == null || !(obj2 is int) || 108 != (int)obj2)
						{
							if (!binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.NoLinkFixup))
							{
								obj = this.ExtractLinks(value, obj, out arrayList2);
							}
							writer.AddNonPersonalizedProperty(keyValuePair.Key, obj, scope, arrayList2);
						}
					}
				}
			}
			if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskPersonalized))
			{
				SPUserResourceCollection spuserResourceCollection = null;
				string text = WSSProps.GetStorageKey(this.m_webPart, this.AttachedProperties).ToString();
				if (base.WebPartManager != null && base.WebPartManager.Web != null && base.WebPartManager.Web.IsMultilingual)
				{
					spuserResourceCollection = base.WebPartManager.Web.UserResources;
				}
				Dictionary<string, SPPersonalizablePropertyEntry>[] personalizableProperties = this.GetPersonalizableProperties();
				if (personalizableProperties != null && personalizableProperties.Length > 0)
				{
					foreach (Dictionary<string, SPPersonalizablePropertyEntry> dictionary in personalizableProperties)
					{
						if (dictionary != null && dictionary.Count > 0)
						{
							foreach (KeyValuePair<string, SPPersonalizablePropertyEntry> keyValuePair2 in dictionary)
							{
								ArrayList arrayList2 = null;
								SPPersonalizablePropertyEntry value3 = keyValuePair2.Value;
								if (value3.Scope == scope)
								{
									object obj3 = value3.GetValue(this.m_webPart);
									XmlNode xmlNode = obj3 as XmlNode;
									string text2;
									if (xmlNode != null)
									{
										text2 = xmlNode.InnerText;
									}
									else
									{
										text2 = obj3 as string;
									}
									SPAttachedProperty spattachedProperty = ((this.AttachedProperties == null) ? null : this.AttachedProperties.Get(this.m_webPart, keyValuePair2.Key + "Resource"));
									if (spattachedProperty != null)
									{
										SPUserResource spuserResource = ((spuserResourceCollection == null) ? null : spuserResourceCollection["_WP{" + text + "}" + keyValuePair2.Key]);
										string text3 = ((spuserResource != null) ? spuserResource.Value : SPUtility.GetLocalizedString((spattachedProperty.Value is XmlNode) ? ((XmlNode)spattachedProperty.Value).InnerText : (spattachedProperty.Value as string), null, (uint)CultureInfo.CurrentUICulture.LCID));
										bool flag = true;
										if (string.Compare(text3, text2, false, CultureInfo.CurrentUICulture) != 0)
										{
											if (spuserResourceCollection == null)
											{
												flag = false;
											}
											else
											{
												if (spuserResource == null)
												{
													spuserResource = new SPUserResource("_WP{" + text + "}" + keyValuePair2.Key, text2, SPResourceType.MultiLine, spuserResourceCollection.Parent, null, CultureInfo.CurrentUICulture, false);
													spuserResourceCollection.Add(spuserResource);
												}
												else
												{
													spuserResource.Value = text2;
													spuserResource.UpdateInternal();
												}
												if ((ulong)base.WebPartManager.Web.Language == (ulong)((long)CultureInfo.CurrentUICulture.LCID))
												{
													flag = false;
													spattachedProperty.Value = obj3;
												}
											}
										}
										if (flag)
										{
											obj3 = spattachedProperty.Value;
										}
									}
									else if (!string.IsNullOrEmpty(text2) && text2.Contains("$Resources"))
									{
										bool flag2 = value3.GetMultilingualAttribute() != null;
										text2 = SPUtility.GetLocalizedString(text2, null, (uint)(flag2 ? CultureInfo.CurrentUICulture.LCID : ((int)base.WebPartManager.Web.Language)));
										if (flag2 && this.AttachedProperties != null)
										{
											if (xmlNode != null)
											{
												xmlNode.InnerText = text2;
											}
											value3.SetValue(this.m_webPart, (xmlNode != null) ? xmlNode : text2);
											spattachedProperty = new SPAttachedProperty(obj3, false, PersonalizationScope.Shared);
											this.AttachedProperties.Set(this.m_webPart, keyValuePair2.Key + "Resource", spattachedProperty);
										}
										else
										{
											if (xmlNode != null)
											{
												xmlNode.InnerText = text2;
												obj3 = xmlNode;
											}
											else
											{
												obj3 = text2;
											}
											value3.SetValue(this.m_webPart, obj3);
										}
									}
									if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.SerializeDefaultValues) || !this.DoesPersonalizedPropertValueMatchDefaultValue(value3, obj3, defaultControl))
									{
										if (PersonalizationScope.Shared == scope && !binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.NoLinkFixup))
										{
											obj3 = this.ExtractLinks(value3, obj3, out arrayList2);
										}
										writer.AddPersonalizedProperty(keyValuePair2.Key, obj3, scope, arrayList2);
									}
								}
							}
						}
					}
				}
			}
			if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskAttachedProperty))
			{
				IDictionary[] attachedProperties = this.GetAttachedProperties();
				if (attachedProperties != null && attachedProperties.Length > 0)
				{
					foreach (IDictionary dictionary2 in attachedProperties)
					{
						if (dictionary2 != null && dictionary2.Count > 0)
						{
							foreach (object obj4 in dictionary2)
							{
								DictionaryEntry dictionaryEntry = (DictionaryEntry)obj4;
								ArrayList arrayList2 = null;
								SPAttachedProperty spattachedProperty2 = (SPAttachedProperty)dictionaryEntry.Value;
								if (spattachedProperty2 != null && spattachedProperty2.IsPersonalizable && spattachedProperty2.Scope == scope)
								{
									string text4 = (string)dictionaryEntry.Key;
									if (PersonalizationScope.Shared == scope && !binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.NoLinkFixup))
									{
										spattachedProperty2.Value = this.ExtractLinks(text4, spattachedProperty2.Value, spattachedProperty2.Fixup, spattachedProperty2.ConvertServerLinksToRelative, out arrayList2);
									}
									writer.AddAttachedProperty((string)dictionaryEntry.Key, spattachedProperty2.Value, scope, arrayList2);
								}
							}
						}
					}
				}
			}
			if (binaryWebPartSerializerFlags.HasFlag(BinaryWebPartSerializerFlag.PropertyMaskIPersonalizable))
			{
				if (!this.m_calledGetIPersonalizable)
				{
					this.m_iPersonalizableProperties = this.GetIPersonalizableProperties();
					this.m_calledGetIPersonalizable = true;
				}
				if (this.m_iPersonalizableProperties != null && this.m_iPersonalizableProperties.Count > 0)
				{
					foreach (object obj5 in this.m_iPersonalizableProperties)
					{
						DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj5;
						PersonalizationEntry personalizationEntry = (PersonalizationEntry)dictionaryEntry2.Value;
						if (personalizationEntry.Scope == scope)
						{
							writer.AddIPersonalizableProperty((string)dictionaryEntry2.Key, personalizationEntry.Value, scope);
						}
					}
				}
			}
		}

		// Token: 0x0601DC6E RID: 121966 RVA: 0x00A49F04 File Offset: 0x00A48104
		private void SaveDeletedSPConnections(PersonalizationScope scope)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.WebPartManager.AspStaticConnections)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj;
				if (SPWebPartManager.IsStorageWebPart(webPartConnection, this.m_webPart) && base.WebPartManager.AspConnectionDeleted(webPartConnection))
				{
					arrayList.Add(webPartConnection);
				}
			}
			foreach (object obj2 in base.WebPartManager.AspDynamicConnections)
			{
				WebPartConnection webPartConnection2 = (WebPartConnection)obj2;
				if (SPWebPartManager.IsStorageWebPart(webPartConnection2, this.m_webPart) && base.WebPartManager.AspConnectionDeleted(webPartConnection2))
				{
					arrayList.Add(webPartConnection2);
				}
			}
			if (arrayList.Count <= 0)
			{
				if (base.WebPartManager.ConnectionsLoadedFromDB)
				{
					if (scope == PersonalizationScope.User)
					{
						this.AttachedProperties.Remove(this.m_webPart, "DeletedSPConnectionsUser");
						return;
					}
					this.AttachedProperties.Remove(this.m_webPart, "DeletedSPConnectionsShared");
				}
				return;
			}
			string[] array = new string[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				WebPartConnection webPartConnection3 = (WebPartConnection)arrayList[i];
				array[i] = webPartConnection3.ID;
			}
			SPAttachedProperty spattachedProperty = new SPAttachedProperty(array, true, scope);
			if (scope == PersonalizationScope.User)
			{
				this.AttachedProperties.Set(this.m_webPart, "DeletedSPConnectionsUser", spattachedProperty);
				return;
			}
			this.AttachedProperties.Set(this.m_webPart, "DeletedSPConnectionsShared", spattachedProperty);
		}

		// Token: 0x0601DC6F RID: 121967 RVA: 0x00A4A0C0 File Offset: 0x00A482C0
		private void SaveSPDynamicConnections(PersonalizationScope scope)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.WebPartManager.SPDynamicConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj;
				if (SPWebPartManager.IsStorageWebPart(spwebPartConnection, this.m_webPart) && ((scope == PersonalizationScope.User && !spwebPartConnection.IsShared) || (scope == PersonalizationScope.Shared && spwebPartConnection.IsShared)))
				{
					arrayList.Add(spwebPartConnection);
				}
			}
			if (arrayList.Count <= 0)
			{
				if (base.WebPartManager.ConnectionsLoadedFromDB)
				{
					if (scope == PersonalizationScope.User)
					{
						this.AttachedProperties.Remove(this.m_webPart, "SPConnectionsUser");
						return;
					}
					this.AttachedProperties.Remove(this.m_webPart, "SPConnectionsShared");
				}
				return;
			}
			SPConnectionsAttachedPropertyData spconnectionsAttachedPropertyData = SPConnectionsAttachedPropertyData.Create(arrayList, base.WebPartManager);
			SPAttachedProperty spattachedProperty = new SPAttachedProperty(spconnectionsAttachedPropertyData, true, scope);
			if (scope == PersonalizationScope.User)
			{
				this.AttachedProperties.Set(this.m_webPart, "SPConnectionsUser", spattachedProperty);
				return;
			}
			spattachedProperty.Fixup = true;
			spattachedProperty.ConvertServerLinksToRelative = false;
			this.AttachedProperties.Set(this.m_webPart, "SPConnectionsShared", spattachedProperty);
		}

		// Token: 0x0601DC70 RID: 121968 RVA: 0x00A4A1F0 File Offset: 0x00A483F0
		private void DemoteStateIntoSPWebPart(SPSerializationBinderBase serializationBinder, WebPart aspWebPart, PersonalizationScope scope, ref ArrayList links)
		{
			WebPart webPart = aspWebPart as WebPart;
			if (webPart != null)
			{
				webPart.DemoteAttachedProperties(serializationBinder, scope, ref links);
			}
		}

		// Token: 0x0601DC71 RID: 121969 RVA: 0x00A4A214 File Offset: 0x00A48414
		private object ExtractLinks(object property, object value, out ArrayList propertyLinks)
		{
			propertyLinks = null;
			ManagedLinkAttribute managedLinkAttribute = null;
			if (property is SPPersonalizablePropertyEntry)
			{
				managedLinkAttribute = ((SPPersonalizablePropertyEntry)property).GetManagedLinkAttribute();
			}
			else if (property is PropertyInfo)
			{
				managedLinkAttribute = SPWebPartReflectionHelper.GetManagedLinkAttribute((PropertyInfo)property);
			}
			if (managedLinkAttribute != null)
			{
				string text = string.Empty;
				if (property is SPPersonalizablePropertyEntry)
				{
					text = ((SPPersonalizablePropertyEntry)property).Name;
				}
				else if (property is PropertyInfo)
				{
					text = ((PropertyInfo)property).Name;
				}
				value = this.ConvertPropertyValueToLinkFixup(property, value);
				propertyLinks = new ArrayList(1);
				value = BinaryWebPartSerializerHelper.ExtractLinks(text, value, managedLinkAttribute.Fixup, managedLinkAttribute.ConvertServerLinksToRelative, base.WebPartManager, ref propertyLinks);
				value = this.ConvertFromLinkFixupToPropertyValue(property, value);
				if (!(value is IList))
				{
					if (property is SPPersonalizablePropertyEntry)
					{
						((SPPersonalizablePropertyEntry)property).SetValue(this.m_webPart, value);
					}
					else if (property is PropertyInfo)
					{
						((PropertyInfo)property).SetValue(this.m_webPart, value, null);
					}
				}
			}
			return value;
		}

		// Token: 0x0601DC72 RID: 121970 RVA: 0x00A4A2FE File Offset: 0x00A484FE
		private object ExtractLinks(string propertyName, object value, bool fixup, bool convertServerLinksToRelative, out ArrayList propertyLinks)
		{
			propertyLinks = new ArrayList(1);
			value = BinaryWebPartSerializerHelper.ExtractLinks(propertyName, value, fixup, convertServerLinksToRelative, base.WebPartManager, ref propertyLinks);
			return value;
		}

		// Token: 0x0601DC73 RID: 121971 RVA: 0x00A4A31E File Offset: 0x00A4851E
		internal static int SerializationVersion(byte[] userData, byte[] sharedData)
		{
			if ((sharedData != null && 1 == sharedData[0] && 5 == sharedData[1]) || (userData != null && 1 == userData[0] && 5 == userData[1]))
			{
				return 1;
			}
			return 2;
		}

		// Token: 0x04018F05 RID: 102149
		private bool m_haveCalledITrackingPersonalizableBeginSave;

		// Token: 0x04018F06 RID: 102150
		private WebPart m_webPart;

		// Token: 0x04018F07 RID: 102151
		private Type m_webPartType;

		// Token: 0x04018F08 RID: 102152
		private SPAttachedProperties m_attachedProperties;

		// Token: 0x04018F09 RID: 102153
		private Dictionary<string, SPPersonalizablePropertyEntry>[] m_PersonalizableProperties;

		// Token: 0x04018F0A RID: 102154
		private IDictionary[] m_AttachedPropertiesDictionaries;

		// Token: 0x04018F0B RID: 102155
		private bool m_calledGetIPersonalizable;

		// Token: 0x04018F0C RID: 102156
		private PersonalizationDictionary m_iPersonalizableProperties;

		// Token: 0x04018F0D RID: 102157
		private Control m_defaultControl;

		// Token: 0x02003006 RID: 12294
		internal enum SegmentType : byte
		{
			// Token: 0x04018F0F RID: 102159
			PersonalizableProperties,
			// Token: 0x04018F10 RID: 102160
			NonPersonalizableProperties,
			// Token: 0x04018F11 RID: 102161
			IPersonalizableProperties,
			// Token: 0x04018F12 RID: 102162
			AttachedProperties,
			// Token: 0x04018F13 RID: 102163
			LinkMap,
			// Token: 0x04018F14 RID: 102164
			Unknown
		}
	}
}
