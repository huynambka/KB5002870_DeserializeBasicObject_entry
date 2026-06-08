using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000242 RID: 578
	[SubsetCallableType]
	[Guid("7BC1EAC1-BD03-4fcb-9F87-F97A8D8F45F8")]
	[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SPAutoSerializingObject
	{
		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x001CC832 File Offset: 0x001CAA32
		public Hashtable UpgradedPersistedProperties
		{
			get
			{
				if (this.m_ContainingObject == null)
				{
					return null;
				}
				return this.m_ContainingObject.m_UpgradedPersistedFields;
			}
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x001CC850 File Offset: 0x001CAA50
		private static bool IsPreviousVersionAutoserializingType(Type type)
		{
			if (SPAutoSerializingObject.s_PreviousVersionAutoserializingType == null)
			{
				try
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Administration.SPAutoSerializingObject, Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSv3StartBuildVersion,
						"71e9bce111e9429c"
					});
					SPAutoSerializingObject.s_PreviousVersionAutoserializingType = Type.GetType(text);
				}
				catch (FileLoadException)
				{
				}
			}
			return SPAutoSerializingObject.s_PreviousVersionAutoserializingType != null && type.IsSubclassOf(SPAutoSerializingObject.s_PreviousVersionAutoserializingType);
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x001CC8CC File Offset: 0x001CAACC
		private static bool IsPreviousVersionPersistedObjectType(Type type)
		{
			if (SPAutoSerializingObject.s_PreviousVersionPersistedObjectType == null)
			{
				try
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Administration.SPPersistedObject, Microsoft.SharePoint, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
					{
						SPConstant.WSSv3StartBuildVersion,
						"71e9bce111e9429c"
					});
					SPAutoSerializingObject.s_PreviousVersionPersistedObjectType = Type.GetType(text);
				}
				catch (FileLoadException)
				{
				}
			}
			return SPAutoSerializingObject.s_PreviousVersionPersistedObjectType != null && type.IsSubclassOf(SPAutoSerializingObject.s_PreviousVersionPersistedObjectType);
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x001CC948 File Offset: 0x001CAB48
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPAutoSerializingObject()
		{
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x001CC950 File Offset: 0x001CAB50
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected virtual void OnDeserialization()
		{
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x001CC954 File Offset: 0x001CAB54
		internal void OnDeserializationWithTrace()
		{
			if (!SPKillSwitch.IsActivated(SPAutoSerializingObject.s_SPEED_ConfigCache_traceSPAutoSerializingObjectOnDeserializationKillSwitch, "08/06/2016", "traceSPAutoSerializingObjectOnDeserialization"))
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(19769370U), ULSCat.msoulscat_WSS_Topology, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAutoSerializingObject.OnDeserialization: [{0}]", new object[] { base.GetType().FullName }), new ISPScopedPerformanceMonitor[0]))
				{
					this.OnDeserialization();
					return;
				}
			}
			this.OnDeserialization();
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x001CC9E4 File Offset: 0x001CABE4
		protected internal virtual void UpdateParent()
		{
			this.m_ContainingObject.Update();
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x001CC9F4 File Offset: 0x001CABF4
		internal Dictionary<string, FieldInfo> GetPersistedFields()
		{
			Dictionary<string, FieldInfo> dictionary = null;
			Type type = base.GetType();
			if (!SPAutoSerializingObject.s_PersistedFieldsMap.TryGetValue(type, out dictionary))
			{
				dictionary = new Dictionary<string, FieldInfo>();
				this.AppendTypeFields(type, dictionary);
				SPAutoSerializingObject.s_PersistedFieldsMap[type] = dictionary;
			}
			return dictionary;
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x001CCA34 File Offset: 0x001CAC34
		private void AppendTypeFields(Type type, Dictionary<string, FieldInfo> retval)
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), true);
				if (customAttribute != null)
				{
					if (retval.ContainsKey(fieldInfo.Name))
					{
						ULS.SendTraceTag(1647392874U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Found existing key {0} for type {1} at {2}. ", new object[]
						{
							fieldInfo.Name,
							type.ToString(),
							Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected)
						});
					}
					retval.Add(fieldInfo.Name, fieldInfo);
				}
			}
			if (type.BaseType != null)
			{
				this.AppendTypeFields(type.BaseType, retval);
			}
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x001CCAF5 File Offset: 0x001CACF5
		internal XmlDocument GetStateXml()
		{
			return this.GetStateXml(false);
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x001CCB00 File Offset: 0x001CAD00
		internal XmlDocument GetStateXml(bool isDemote)
		{
			SPPersistedObject sppersistedObject = this as SPPersistedObject;
			if (sppersistedObject != null)
			{
				sppersistedObject.m_Dependencies = new List<Guid>();
				sppersistedObject.m_ContainingObject = sppersistedObject;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement(SPConstants.SerializedObjectElement);
			xmlDocument.AppendChild(xmlElement);
			xmlElement.SetAttribute(SPConstants.SerializedFieldType, base.GetType().AssemblyQualifiedName);
			Dictionary<string, FieldInfo> persistedFields = this.GetPersistedFields();
			foreach (KeyValuePair<string, FieldInfo> keyValuePair in persistedFields)
			{
				PersistedAttribute persistedAttribute = (PersistedAttribute)Attribute.GetCustomAttribute(keyValuePair.Value, typeof(PersistedAttribute), true);
				if (!isDemote || persistedAttribute.DemoteType != PersistedAttributeDemoteType.None)
				{
					this.SerializeBasicObject(keyValuePair.Value.Name, keyValuePair.Value.GetValue(this), ref xmlElement);
				}
			}
			return xmlDocument;
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x001CCBF0 File Offset: 0x001CADF0
		internal void SetStateXml(XmlDocument value)
		{
			this.SetStateXml(value, false);
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x001CCBFC File Offset: 0x001CADFC
		internal void SetStateXml(XmlDocument value, bool bResolveMissingTypes)
		{
			this.SetStateXml(value.DocumentElement.ChildNodes, false, bResolveMissingTypes);
			try
			{
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.VerboseEx;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel))
				{
					XmlDocument stateXml = this.GetStateXml(false);
					if (value.DocumentElement.OuterXml != stateXml.DocumentElement.OuterXml)
					{
						ULS.SendTraceTag(8128273U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "Reserialized XML document not equal to original XML source: old [{0}] != new [{1}]", new object[]
						{
							value.DocumentElement.OuterXml,
							stateXml.DocumentElement.OuterXml
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8128274U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPAutoSerializingObject.SetStateXml validation code threw an exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x001CCCCC File Offset: 0x001CAECC
		internal void SetStateXml(XmlNodeList childNodes)
		{
			this.SetStateXml(childNodes, false, false);
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x001CCCD8 File Offset: 0x001CAED8
		internal void SetStateXml(XmlNodeList childNodes, bool isMerge, bool bResolveMissingTypes)
		{
			Dictionary<string, FieldInfo> persistedFields = this.GetPersistedFields();
			foreach (object obj in childNodes)
			{
				XmlElement xmlElement = (XmlElement)obj;
				string attribute = xmlElement.GetAttribute(SPConstants.SerializedFieldName);
				FieldInfo fieldInfo;
				if (!persistedFields.TryGetValue(attribute, out fieldInfo))
				{
					ULS.SendTraceTag(943208307U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The {0} field in the {1} class has been deleted.  The old value will be preserved in the UpgradedPersistedFields collection under the {0} key.  Consider writing upgrade code to copy this value to a new location.", new object[]
					{
						attribute,
						base.GetType().ToString()
					}) });
					if (this.UpgradedPersistedProperties != null)
					{
						this.UpgradedPersistedProperties[attribute] = xmlElement.OuterXml;
					}
				}
				else
				{
					PersistedAttribute persistedAttribute = (PersistedAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), true);
					if (!isMerge || persistedAttribute.MergeType != PersistedAttributeMergeType.NonMerge)
					{
						object obj2 = this.DeserializeBasicObject(xmlElement, isMerge, bResolveMissingTypes);
						if (isMerge && (obj2 == null || obj2 is SPPersistedObject))
						{
							ULS.SendTraceTag(1953194337U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Not merging field {0} because the source is either null or a SPPersistedObject.", new object[] { attribute }));
						}
						else
						{
							if (obj2 != null && obj2.GetType() != fieldInfo.FieldType && !obj2.GetType().IsSubclassOf(fieldInfo.FieldType))
							{
								ULS.SendTraceTag(943208308U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The type of the {0} field in the {1} class has changed.  The old value will be preserved in the UpgradedPersistedFields collection of this object under the {0} key.  Consider writing upgrade code to translate this value to the new type and store it in the field.  The value of the field has been set to null.", new object[]
								{
									attribute,
									base.GetType().ToString()
								}) });
								if (this.UpgradedPersistedProperties != null)
								{
									this.UpgradedPersistedProperties[attribute] = obj2;
								}
								obj2 = null;
							}
							if (!isMerge || obj2 != null)
							{
								if (isMerge && fieldInfo.GetValue(this) != null)
								{
									if (this.IsTypeIDictionary(obj2.GetType()))
									{
										this.CopyIDictionary(fieldInfo.GetValue(this) as IDictionary, obj2 as IDictionary);
										continue;
									}
									if (this.IsTypeIList(obj2.GetType()))
									{
										this.CopyIList(fieldInfo.GetValue(this) as IList, obj2 as IList);
										continue;
									}
									if (this.IsTypeICollection(obj2.GetType(), typeof(int)))
									{
										this.CopyICollection<int>(fieldInfo.GetValue(this) as ICollection<int>, obj2 as IEnumerable<int>);
										continue;
									}
									if (this.IsTypeICollection(obj2.GetType(), typeof(string)))
									{
										this.CopyICollection<string>(fieldInfo.GetValue(this) as ICollection<string>, obj2 as IEnumerable<string>);
										continue;
									}
									if (this.IsTypeICollection(obj2.GetType(), typeof(Guid)))
									{
										this.CopyICollection<Guid>(fieldInfo.GetValue(this) as ICollection<Guid>, obj2 as IEnumerable<Guid>);
										continue;
									}
								}
								fieldInfo.SetValue(this, obj2, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CultureInfo.InvariantCulture);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x001CD004 File Offset: 0x001CB204
		internal void SetStateXmlNew(IEnumerable<XElement> childNodes, bool isMerge, bool bResolveMissingTypes)
		{
			Dictionary<string, FieldInfo> persistedFields = this.GetPersistedFields();
			foreach (XElement xelement in childNodes)
			{
				string value = xelement.Attribute(SPConstants.SerializedFieldName).Value;
				FieldInfo fieldInfo;
				if (!persistedFields.TryGetValue(value, out fieldInfo))
				{
					ULS.SendTraceTag(8128275U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The {0} field in the {1} class has been deleted.  The old value will be preserved in the UpgradedPersistedFields collection under the {0} key.  Consider writing upgrade code to copy this value to a new location.", new object[]
					{
						value,
						base.GetType().ToString()
					}) });
					if (this.UpgradedPersistedProperties != null)
					{
						this.UpgradedPersistedProperties[value] = xelement.ToString(SaveOptions.DisableFormatting);
					}
				}
				else
				{
					if (isMerge)
					{
						PersistedAttribute persistedAttribute = (PersistedAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), true);
						if (persistedAttribute.MergeType == PersistedAttributeMergeType.NonMerge)
						{
							continue;
						}
					}
					object obj = this.DeserializeBasicObjectNew(xelement, isMerge, bResolveMissingTypes);
					if (isMerge && (obj == null || obj is SPPersistedObject))
					{
						ULS.SendTraceTag(8128276U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Not merging field {0} because the source is either null or a SPPersistedObject.", new object[] { value }));
					}
					else
					{
						if (obj != null && obj.GetType() != fieldInfo.FieldType && !obj.GetType().IsSubclassOf(fieldInfo.FieldType))
						{
							ULS.SendTraceTag(8128277U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The type of the {0} field in the {1} class has changed.  The old value will be preserved in the UpgradedPersistedFields collection of this object under the {0} key.  Consider writing upgrade code to translate this value to the new type and store it in the field.  The value of the field has been set to null.", new object[]
							{
								value,
								base.GetType().ToString()
							}) });
							if (this.UpgradedPersistedProperties != null)
							{
								this.UpgradedPersistedProperties[value] = obj;
							}
							obj = null;
						}
						if (!isMerge || obj != null)
						{
							if (isMerge && fieldInfo.GetValue(this) != null)
							{
								if (this.IsTypeIDictionary(obj.GetType()))
								{
									this.CopyIDictionary(fieldInfo.GetValue(this) as IDictionary, obj as IDictionary);
									continue;
								}
								if (this.IsTypeIList(obj.GetType()))
								{
									this.CopyIList(fieldInfo.GetValue(this) as IList, obj as IList);
									continue;
								}
								if (this.IsTypeICollection(obj.GetType(), typeof(int)))
								{
									this.CopyICollection<int>(fieldInfo.GetValue(this) as ICollection<int>, obj as IEnumerable<int>);
									continue;
								}
								if (this.IsTypeICollection(obj.GetType(), typeof(string)))
								{
									this.CopyICollection<string>(fieldInfo.GetValue(this) as ICollection<string>, obj as IEnumerable<string>);
									continue;
								}
								if (this.IsTypeICollection(obj.GetType(), typeof(Guid)))
								{
									this.CopyICollection<Guid>(fieldInfo.GetValue(this) as ICollection<Guid>, obj as IEnumerable<Guid>);
									continue;
								}
							}
							fieldInfo.SetValue(this, obj, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, CultureInfo.InvariantCulture);
						}
					}
				}
			}
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x001CD32C File Offset: 0x001CB52C
		internal static SPAutoSerializingObject GetInstanceFromType(Type type, string typename)
		{
			if (!type.IsSubclassOf(typeof(SPAutoSerializingObject)))
			{
				ULS.SendTraceTag(845248627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetInstanceFromType is called with an invalid type: {0}. One possible cause is a bad type conversion from {1}.  This message may be expected if a type has been deleted as part of an upgrade.  In this case, an upgrade action may be written to removed the obsolete object from the database.", new object[] { type.AssemblyQualifiedName, typename });
				return null;
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			if (constructor == null)
			{
				throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", new object[] { type.ToString() }));
			}
			SPAutoSerializingObject spautoSerializingObject = null;
			bool flag = !SPAutoSerializingObject.s_TypesLoaded.ContainsKey(type);
			using (new SPLoggingLockTag(8128278U, flag ? SPAutoSerializingObject.s_TypeLoaderInitializationLock : new object()))
			{
				try
				{
					try
					{
						if (!SPAutoSerializingObject.s_TypesLoaded.ContainsKey(type))
						{
							SPAutoSerializingObject.s_TypesLoaded[type] = type;
						}
						new PermissionSet(PermissionState.Unrestricted).Assert();
						if (!SPKillSwitch.IsActivated(SPAutoSerializingObject.s_SPEED_ConfigCache_traceGetInstanceFromTypeKillSwitch, "08/09/2016", "traceGetInstanceFromType"))
						{
							using (new SPMonitoredScope(TaggingUtilities.ReserveTag(19769371U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "SPAutoSerializingObject.GetInstanceFromType: [{0}]", new object[] { typename }), new ISPScopedPerformanceMonitor[0]))
							{
								spautoSerializingObject = (SPAutoSerializingObject)constructor.Invoke(new object[0]);
								goto IL_014D;
							}
						}
						spautoSerializingObject = (SPAutoSerializingObject)constructor.Invoke(new object[0]);
						IL_014D:;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				catch
				{
					throw;
				}
			}
			return spautoSerializingObject;
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x001CD4D8 File Offset: 0x001CB6D8
		private void SerializeBasicObject(string name, object value, ref XmlElement parent)
		{
			XmlElement xmlElement;
			if (value == null)
			{
				xmlElement = parent.OwnerDocument.CreateElement(SPConstants.SerializedFieldElement);
				if (name != null)
				{
					xmlElement.SetAttribute(SPConstants.SerializedFieldName, name);
				}
				xmlElement.SetAttribute(SPConstants.SerializedFieldType, SPConstants.NullTypeValue);
				parent.AppendChild(xmlElement);
				return;
			}
			Type type = value.GetType();
			if (type.Namespace == "System")
			{
				xmlElement = parent.OwnerDocument.CreateElement(SPConstants.SerializedSystemFieldElement);
				xmlElement.SetAttribute(SPConstants.SerializedFieldType, type.Name);
			}
			else
			{
				xmlElement = parent.OwnerDocument.CreateElement(SPConstants.SerializedFieldElement);
				xmlElement.SetAttribute(SPConstants.SerializedFieldType, type.AssemblyQualifiedName);
			}
			if (name != null)
			{
				xmlElement.SetAttribute(SPConstants.SerializedFieldName, name);
			}
			if (type.IsPrimitive || type == typeof(string) || type == typeof(Guid) || type == typeof(Version) || type.IsEnum)
			{
				xmlElement.InnerText = Convert.ToString(value, CultureInfo.InvariantCulture);
			}
			else if (type.IsSubclassOf(typeof(Type)))
			{
				xmlElement.InnerText = SPTypeSerializer.SerializeType(value as Type);
			}
			else if (type == typeof(TimeSpan))
			{
				xmlElement.InnerText = Convert.ToString(((TimeSpan)value).Ticks, CultureInfo.InvariantCulture);
			}
			else if (type == typeof(DateTime))
			{
				xmlElement.InnerText = ((DateTime)value).ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
			}
			else if (type == typeof(Uri))
			{
				xmlElement.InnerText = (value as Uri).OriginalString;
			}
			else if (type.IsSubclassOf(typeof(SPPersistedObject)))
			{
				SPPersistedObject sppersistedObject = value as SPPersistedObject;
				xmlElement.InnerText = Convert.ToString(sppersistedObject.Id, CultureInfo.InvariantCulture);
				if (sppersistedObject.ParentId != this.m_ContainingObject.Id)
				{
					this.m_ContainingObject.m_Dependencies.Add(sppersistedObject.Id);
				}
			}
			else
			{
				if (!type.IsSubclassOf(typeof(SPAutoSerializingObject)))
				{
					if (type.IsArray)
					{
						using (IEnumerator enumerator = (value as Array).GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								this.SerializeBasicObject(null, obj, ref xmlElement);
							}
							goto IL_049A;
						}
					}
					if (this.IsTypeIList(type))
					{
						using (IEnumerator enumerator2 = (value as IList).GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								this.SerializeBasicObject(null, obj2, ref xmlElement);
							}
							goto IL_049A;
						}
					}
					if (this.IsTypeIDictionary(type))
					{
						using (IDictionaryEnumerator enumerator3 = (value as IDictionary).GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								object obj3 = enumerator3.Current;
								DictionaryEntry dictionaryEntry = (DictionaryEntry)obj3;
								this.SerializeBasicObject(null, dictionaryEntry.Key, ref xmlElement);
								this.SerializeBasicObject(null, dictionaryEntry.Value, ref xmlElement);
							}
							goto IL_049A;
						}
					}
					if (this.IsTypeICollection(type, typeof(int)))
					{
						using (IEnumerator<int> enumerator4 = (value as ICollection<int>).GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								int num = enumerator4.Current;
								this.SerializeBasicObject(null, num, ref xmlElement);
							}
							goto IL_049A;
						}
					}
					if (this.IsTypeICollection(type, typeof(string)))
					{
						using (IEnumerator<string> enumerator5 = (value as ICollection<string>).GetEnumerator())
						{
							while (enumerator5.MoveNext())
							{
								string text = enumerator5.Current;
								this.SerializeBasicObject(null, text, ref xmlElement);
							}
							goto IL_049A;
						}
					}
					if (this.IsTypeICollection(type, typeof(Guid)))
					{
						using (IEnumerator<Guid> enumerator6 = (value as ICollection<Guid>).GetEnumerator())
						{
							while (enumerator6.MoveNext())
							{
								Guid guid = enumerator6.Current;
								this.SerializeBasicObject(null, guid, ref xmlElement);
							}
							goto IL_049A;
						}
					}
					throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", new object[] { type.ToString() }));
				}
				SPAutoSerializingObject spautoSerializingObject = value as SPAutoSerializingObject;
				spautoSerializingObject.m_ContainingObject = this.m_ContainingObject;
				xmlElement.AppendChild(parent.OwnerDocument.ImportNode(spautoSerializingObject.GetStateXml().DocumentElement, true));
			}
			IL_049A:
			parent.AppendChild(xmlElement);
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x001CD9D4 File Offset: 0x001CBBD4
		private Type DoAutoUpgradePersistedObjectType(Type type, string typeName)
		{
			if (type == null)
			{
				SPPersistedObject sppersistedObject = this as SPPersistedObject;
				SPConfigurationDatabase spconfigurationDatabase;
				if (sppersistedObject != null)
				{
					spconfigurationDatabase = sppersistedObject.ConfigurationDatabase;
				}
				else
				{
					spconfigurationDatabase = this.m_ContainingObject.ConfigurationDatabase;
				}
				if (spconfigurationDatabase != null)
				{
					type = spconfigurationDatabase.FindUpgradeConvertedType(typeName);
					if (type != null)
					{
						ULS.SendTraceTag(1702441330U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "type name [{0}] was not found on the local machine, and apparently it has been renamed to type [{1}].", new object[] { typeName, type });
					}
				}
				return type;
			}
			if (this.IsTypeIDictionary(type))
			{
				type = this.AutoUpgradeGenericTypesInDictionary(type);
			}
			else if (this.IsTypeIList(type))
			{
				if (type.IsGenericType)
				{
					Type[] genericArguments = type.GetGenericArguments();
					Type type2 = SPTypeSerializer.LoadNewestVersionOfType(genericArguments[0].GUID, genericArguments[0].AssemblyQualifiedName);
					if (type2 != null)
					{
						ULS.SendTraceTag(1635149163U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", new object[] { typeName });
						genericArguments[0] = type2;
						type = type.GetGenericTypeDefinition().MakeGenericType(genericArguments);
					}
				}
			}
			else if (type.IsEnum || SPAutoSerializingObject.IsPreviousVersionPersistedObjectType(type) || SPAutoSerializingObject.IsPreviousVersionAutoserializingType(type))
			{
				Type type3 = SPTypeSerializer.LoadNewestVersionOfType(type.GUID, typeName);
				if (type3 != null)
				{
					ULS.SendTraceTag(1635149164U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", new object[] { typeName });
					type = type3;
				}
			}
			return type;
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x001CDB44 File Offset: 0x001CBD44
		private Type AutoUpgradeGenericTypesInDictionary(Type type)
		{
			if (this.IsTypeIDictionary(type) && type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				Type type2 = SPTypeSerializer.LoadNewestVersionOfType(genericArguments[0].GUID, genericArguments[0].AssemblyQualifiedName);
				Type type3 = genericArguments[1];
				if (this.IsTypeIDictionary(genericArguments[1]))
				{
					if (genericArguments[1].IsGenericType)
					{
						type3 = this.AutoUpgradeGenericTypesInDictionary(genericArguments[1]);
					}
				}
				else
				{
					type3 = SPTypeSerializer.LoadNewestVersionOfType(genericArguments[1].GUID, genericArguments[1].AssemblyQualifiedName);
				}
				if (type2 != null)
				{
					ULS.SendTraceTag(1635149165U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", new object[] { genericArguments[0].AssemblyQualifiedName });
					genericArguments[0] = type2;
				}
				if (type3 != null)
				{
					ULS.SendTraceTag(1635149166U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "A newer dll with type, {0}, was found on the local machine.  An SPAutoSerializing object from the previous version has been automatically upgraded into the new type.", new object[] { genericArguments[1].AssemblyQualifiedName });
					genericArguments[1] = type3;
				}
				type = type.GetGenericTypeDefinition().MakeGenericType(genericArguments);
			}
			return type;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x001CDC40 File Offset: 0x001CBE40
		private object DeserializeBasicObject(XmlElement xmlValue, bool isMerge, bool bResolveMissingTypes)
		{
			object obj = null;
			if (xmlValue == null)
			{
				throw new ArgumentNullException("xmlValue");
			}
			string text = xmlValue.GetAttribute(SPConstants.SerializedFieldType);
			if (text == SPConstants.NullTypeValue)
			{
				return null;
			}
			if (xmlValue.Name == SPConstants.SerializedSystemFieldElement)
			{
				text = "System." + text;
			}
			Type type = Type.GetType(text);
			if (type == null && text == "System.Uri")
			{
				type = typeof(Uri);
			}
			if (bResolveMissingTypes)
			{
				type = this.DoAutoUpgradePersistedObjectType(type, text);
			}
			if (type == null)
			{
				ULS.SendTraceTag(946108729U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An {0} object is referencing the {1} type, which cannot be located on the server, {2}.  This is expected if the the type has been uninstalled.  If the type is only be available on another machine, this object should not be updated on this machine.  If it is, all values with the named type will be set to null and the old value will be stored in the UpgradedPersistedFields collection under the {3} key.  ", new object[]
				{
					base.GetType().FullName,
					text,
					Environment.MachineName,
					text
				});
				this.UpgradedPersistedProperties[text] = xmlValue.OuterXml;
				return null;
			}
			if (type == typeof(string))
			{
				obj = xmlValue.InnerText;
			}
			else if (type.IsPrimitive)
			{
				object[] array = new object[]
				{
					xmlValue.InnerText,
					CultureInfo.InvariantCulture
				};
				Type[] array2 = new Type[]
				{
					typeof(string),
					typeof(CultureInfo)
				};
				MethodInfo methodInfo = type.GetMethod("Parse", array2);
				if (methodInfo == null)
				{
					array = new object[] { xmlValue.InnerText };
					Type[] array3 = new Type[] { typeof(string) };
					methodInfo = type.GetMethod("Parse", array3);
				}
				if (methodInfo != null)
				{
					obj = methodInfo.Invoke(null, array);
				}
			}
			else if (type == typeof(Guid))
			{
				obj = new Guid(xmlValue.InnerText);
			}
			else if (type.IsSubclassOf(typeof(Type)))
			{
				obj = SPTypeSerializer.DeserializeType(xmlValue.InnerText, Guid.Empty, bResolveMissingTypes);
			}
			else if (type == typeof(TimeSpan))
			{
				obj = TimeSpan.FromTicks(Convert.ToInt64(xmlValue.InnerText, CultureInfo.InvariantCulture));
			}
			else if (type == typeof(DateTime))
			{
				DateTime maxValue;
				if (!DateTime.TryParse(xmlValue.InnerText, out maxValue))
				{
					maxValue = DateTime.MaxValue;
				}
				obj = maxValue;
			}
			else if (type == typeof(Version))
			{
				obj = new Version(xmlValue.InnerText);
			}
			else
			{
				if (type.IsEnum)
				{
					string innerText = xmlValue.InnerText;
					try
					{
						return Enum.Parse(type, innerText);
					}
					catch
					{
						return Enum.GetValues(type).GetValue(0);
					}
				}
				if (type == typeof(Uri))
				{
					obj = new Uri(xmlValue.InnerText);
				}
				else if (type == typeof(SecureString))
				{
					string innerText2 = xmlValue.InnerText;
					SecureString secureString = new SecureString();
					int length = innerText2.Length;
					for (int i = 0; i < length; i++)
					{
						secureString.AppendChar(innerText2[i]);
					}
					obj = secureString;
				}
				else if (type.IsSubclassOf(typeof(SPPersistedObject)))
				{
					if (isMerge)
					{
						return null;
					}
					Guid guid;
					try
					{
						guid = new Guid(xmlValue.InnerText);
					}
					catch (FormatException)
					{
						ULS.SendTraceTag(946108769U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "A value of type {0} cannot be deserialized.  This may be expected if the type of the value recently changed to be a derivative of SPPersistedObject.  The field value will be set to null.  Upgrade code may need to be written to populate this field with a new value. ", new object[] { type.FullName });
						return null;
					}
					SPPersistedObject sppersistedObject = this as SPPersistedObject;
					SPConfigurationDatabase spconfigurationDatabase;
					if (sppersistedObject != null)
					{
						spconfigurationDatabase = sppersistedObject.ConfigurationDatabase;
					}
					else
					{
						spconfigurationDatabase = this.m_ContainingObject.ConfigurationDatabase;
					}
					return spconfigurationDatabase.GetObject(guid);
				}
				else if (type.IsSubclassOf(typeof(SPAutoSerializingObject)))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.AppendChild(xmlDocument.ImportNode(xmlValue.FirstChild, true));
					obj = SPAutoSerializingObject.GetInstanceFromType(type, text);
					SPPersistedObject sppersistedObject2 = this as SPPersistedObject;
					SPAutoSerializingObject spautoSerializingObject = obj as SPAutoSerializingObject;
					if (sppersistedObject2 != null)
					{
						spautoSerializingObject.m_ContainingObject = sppersistedObject2;
					}
					spautoSerializingObject.SetStateXml(xmlDocument.DocumentElement.ChildNodes, isMerge, bResolveMissingTypes);
					spautoSerializingObject.OnDeserializationWithTrace();
				}
				else if (type.IsArray)
				{
					Type elementType = type.GetElementType();
					int count = xmlValue.ChildNodes.Count;
					obj = Array.CreateInstance(elementType, count);
					for (int j = 0; j < count; j++)
					{
						(obj as Array).SetValue(this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[j], isMerge, bResolveMissingTypes), j);
					}
				}
				else if (this.IsTypeIDictionary(type))
				{
					if (!Microsoft.SharePoint.Utilities.SPUtility.IsAllowedIDictionaryType(type))
					{
						ULS.SendTraceTag(506798168U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An unsupported IDictionary type was detected. Type: {0}, Assembly: {1}", new object[] { type, type.Assembly });
						throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", new object[] { type.ToString() }));
					}
					int count2 = xmlValue.ChildNodes.Count;
					IDictionary dictionary = (IDictionary)this.InvokeEmptyConstructor(type);
					for (int k = 0; k < count2; k++)
					{
						dictionary[this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[k], isMerge, bResolveMissingTypes)] = this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[++k], isMerge, bResolveMissingTypes);
					}
					obj = dictionary;
				}
				else if (this.IsTypeIList(type))
				{
					int count3 = xmlValue.ChildNodes.Count;
					IList list = (IList)this.InvokeEmptyConstructor(type);
					for (int l = 0; l < count3; l++)
					{
						list.Add(this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[l], isMerge, bResolveMissingTypes));
					}
					obj = list;
				}
				else if (this.IsTypeICollection(type, typeof(int)))
				{
					ICollection<int> collection = this.InvokeEmptyConstructor(type) as ICollection<int>;
					int count4 = xmlValue.ChildNodes.Count;
					for (int m = 0; m < count4; m++)
					{
						collection.Add((int)this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[m], isMerge, bResolveMissingTypes));
					}
					obj = collection;
				}
				else if (this.IsTypeICollection(type, typeof(string)))
				{
					ICollection<string> collection2 = this.InvokeEmptyConstructor(type) as ICollection<string>;
					int count5 = xmlValue.ChildNodes.Count;
					for (int n = 0; n < count5; n++)
					{
						collection2.Add((string)this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[n], isMerge, bResolveMissingTypes));
					}
					obj = collection2;
				}
				else
				{
					if (!this.IsTypeICollection(type, typeof(Guid)))
					{
						throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", new object[] { type.ToString() }));
					}
					ICollection<Guid> collection3 = this.InvokeEmptyConstructor(type) as ICollection<Guid>;
					int count6 = xmlValue.ChildNodes.Count;
					for (int num = 0; num < count6; num++)
					{
						collection3.Add((Guid)this.DeserializeBasicObject((XmlElement)xmlValue.ChildNodes[num], isMerge, bResolveMissingTypes));
					}
					obj = collection3;
				}
			}
			return obj;
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x001CE3C8 File Offset: 0x001CC5C8
		private object DeserializeBasicObjectNew(XElement xmlValue, bool isMerge, bool bResolveMissingTypes)
		{
			object obj = null;
			if (xmlValue == null)
			{
				throw new ArgumentNullException("xmlValue");
			}
			string text = xmlValue.Attribute(SPConstants.SerializedFieldType).Value;
			if (!(text == SPConstants.NullTypeValue))
			{
				if (xmlValue.Name == SPConstants.SerializedSystemFieldElement)
				{
					string text2;
					switch (text2 = text)
					{
					case "String":
						obj = xmlValue.Value;
						goto IL_0AF1;
					case "Guid":
						obj = new Guid(xmlValue.Value);
						goto IL_0AF1;
					case "Boolean":
						obj = bool.Parse(xmlValue.Value);
						goto IL_0AF1;
					case "DateTime":
					{
						DateTime maxValue;
						if (!DateTime.TryParse(xmlValue.Value, out maxValue))
						{
							maxValue = DateTime.MaxValue;
						}
						obj = maxValue;
						goto IL_0AF1;
					}
					case "Int16":
						obj = short.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "UInt16":
						obj = ushort.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "Int32":
						obj = int.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "UInt32":
						obj = uint.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "Int64":
						obj = long.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "UInt64":
						obj = ulong.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "Byte":
						obj = byte.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "SByte":
						obj = sbyte.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "Double":
						obj = double.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "Single":
						obj = float.Parse(xmlValue.Value, CultureInfo.InvariantCulture);
						goto IL_0AF1;
					case "Char":
						obj = char.Parse(xmlValue.Value);
						goto IL_0AF1;
					case "Uri":
						obj = new Uri(xmlValue.Value);
						goto IL_0AF1;
					case "Version":
						obj = new Version(xmlValue.Value);
						goto IL_0AF1;
					}
					text = "System." + text;
				}
				Type type = SPTypeSerializer.DeserializeType(text, false);
				if (bResolveMissingTypes)
				{
					type = this.DoAutoUpgradePersistedObjectType(type, text);
				}
				if (type == null)
				{
					ULS.SendTraceTag(8128279U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "An {0} object is referencing the {1} type, which cannot be located on the server, {2}.  This is expected if the the type has been uninstalled.  If the type is only be available on another machine, this object should not be updated on this machine.  If it is, all values with the named type will be set to null and the old value will be stored in the UpgradedPersistedFields collection under the {3} key.  ", new object[]
					{
						base.GetType().FullName,
						text,
						Environment.MachineName,
						text
					});
					this.UpgradedPersistedProperties[text] = xmlValue.ToString(SaveOptions.DisableFormatting);
					obj = null;
				}
				else if (type == typeof(string))
				{
					obj = xmlValue.Value;
				}
				else if (type.IsPrimitive)
				{
					ULS.SendTraceTag(8128280U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Encountered primitive type {0} without explicit handling.  Consider adding a case in the list of primitive types for better performance..", new object[] { base.GetType().FullName });
					object[] array = new object[]
					{
						xmlValue.Value,
						CultureInfo.InvariantCulture
					};
					Type[] array2 = new Type[]
					{
						typeof(string),
						typeof(CultureInfo)
					};
					MethodInfo methodInfo = type.GetMethod("Parse", array2);
					if (methodInfo == null)
					{
						array = new object[] { xmlValue.Value };
						Type[] array3 = new Type[] { typeof(string) };
						methodInfo = type.GetMethod("Parse", array3);
					}
					if (methodInfo != null)
					{
						obj = methodInfo.Invoke(null, array);
					}
				}
				else if (type == typeof(Guid))
				{
					obj = new Guid(xmlValue.Value);
				}
				else if (type.IsSubclassOf(typeof(Type)))
				{
					obj = SPTypeSerializer.DeserializeType(xmlValue.Value, Guid.Empty, bResolveMissingTypes);
				}
				else if (type == typeof(TimeSpan))
				{
					obj = TimeSpan.FromTicks(Convert.ToInt64(xmlValue.Value, CultureInfo.InvariantCulture));
				}
				else if (type == typeof(DateTime))
				{
					DateTime maxValue2;
					if (!DateTime.TryParse(xmlValue.Value, out maxValue2))
					{
						maxValue2 = DateTime.MaxValue;
					}
					obj = maxValue2;
				}
				else if (type == typeof(Version))
				{
					obj = new Version(xmlValue.Value);
				}
				else
				{
					if (type.IsEnum)
					{
						string value = xmlValue.Value;
						try
						{
							obj = Enum.Parse(type, value);
							goto IL_0AF1;
						}
						catch
						{
							obj = Enum.GetValues(type).GetValue(0);
							goto IL_0AF1;
						}
					}
					if (type == typeof(Uri))
					{
						obj = new Uri(xmlValue.Value);
					}
					else if (type == typeof(SecureString))
					{
						string value2 = xmlValue.Value;
						SecureString secureString = new SecureString();
						int length = value2.Length;
						for (int i = 0; i < length; i++)
						{
							secureString.AppendChar(value2[i]);
						}
						obj = secureString;
					}
					else if (type.IsSubclassOf(typeof(SPPersistedObject)))
					{
						if (isMerge)
						{
							obj = null;
						}
						else
						{
							Guid guid;
							try
							{
								guid = new Guid(xmlValue.Value);
							}
							catch (FormatException)
							{
								ULS.SendTraceTag(8128282U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "A value of type {0} cannot be deserialized.  This may be expected if the type of the value recently changed to be a derivative of SPPersistedObject.  The field value will be set to null.  Upgrade code may need to be written to populate this field with a new value. ", new object[] { type.FullName });
								obj = null;
								goto IL_0AF1;
							}
							SPPersistedObject sppersistedObject = this as SPPersistedObject;
							SPConfigurationDatabase spconfigurationDatabase;
							if (sppersistedObject != null)
							{
								spconfigurationDatabase = sppersistedObject.ConfigurationDatabase;
							}
							else
							{
								spconfigurationDatabase = this.m_ContainingObject.ConfigurationDatabase;
							}
							obj = spconfigurationDatabase.GetObject(guid);
						}
					}
					else if (type.IsSubclassOf(typeof(SPAutoSerializingObject)))
					{
						obj = SPAutoSerializingObject.GetInstanceFromType(type, text);
						SPPersistedObject sppersistedObject2 = this as SPPersistedObject;
						SPAutoSerializingObject spautoSerializingObject = obj as SPAutoSerializingObject;
						if (sppersistedObject2 != null)
						{
							spautoSerializingObject.m_ContainingObject = sppersistedObject2;
						}
						spautoSerializingObject.SetStateXmlNew(xmlValue.Element(SPConstants.SerializedObjectElement).Elements(), isMerge, bResolveMissingTypes);
						spautoSerializingObject.OnDeserializationWithTrace();
					}
					else
					{
						if (type.IsArray)
						{
							Type elementType = type.GetElementType();
							int num2 = 0;
							foreach (XElement xelement in xmlValue.Elements())
							{
								num2++;
							}
							obj = Array.CreateInstance(elementType, num2);
							int num3 = 0;
							using (IEnumerator<XElement> enumerator2 = xmlValue.Elements().GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									XElement xelement2 = enumerator2.Current;
									(obj as Array).SetValue(this.DeserializeBasicObjectNew(xelement2, isMerge, bResolveMissingTypes), num3);
									num3++;
								}
								goto IL_0AF1;
							}
						}
						if (this.IsTypeIDictionary(type))
						{
							if (!Microsoft.SharePoint.Utilities.SPUtility.IsAllowedIDictionaryType(type))
							{
								ULS.SendTraceTag(506799262U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An unsupported IDictionary type was detected. Type: {0}, Assembly: {1}", new object[] { type, type.Assembly });
								throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", new object[] { type.ToString() }));
							}
							int num4 = 0;
							foreach (XElement xelement3 in xmlValue.Elements())
							{
								num4++;
							}
							IDictionary dictionary = (IDictionary)this.InvokeEmptyConstructor(type);
							int num5 = 0;
							XElement xelement4 = null;
							foreach (XElement xelement5 in xmlValue.Elements())
							{
								if (num5 % 2 == 0)
								{
									xelement4 = xelement5;
								}
								else
								{
									dictionary[this.DeserializeBasicObjectNew(xelement4, isMerge, bResolveMissingTypes)] = this.DeserializeBasicObjectNew(xelement5, isMerge, bResolveMissingTypes);
								}
								num5++;
							}
							obj = dictionary;
						}
						else if (this.IsTypeIList(type))
						{
							IList list = (IList)this.InvokeEmptyConstructor(type);
							foreach (XElement xelement6 in xmlValue.Elements())
							{
								list.Add(this.DeserializeBasicObjectNew(xelement6, isMerge, bResolveMissingTypes));
							}
							obj = list;
						}
						else if (this.IsTypeICollection(type, typeof(int)))
						{
							ICollection<int> collection = this.InvokeEmptyConstructor(type) as ICollection<int>;
							foreach (XElement xelement7 in xmlValue.Elements())
							{
								collection.Add((int)this.DeserializeBasicObjectNew(xelement7, isMerge, bResolveMissingTypes));
							}
							obj = collection;
						}
						else if (this.IsTypeICollection(type, typeof(string)))
						{
							ICollection<string> collection2 = this.InvokeEmptyConstructor(type) as ICollection<string>;
							foreach (XElement xelement8 in xmlValue.Elements())
							{
								collection2.Add((string)this.DeserializeBasicObjectNew(xelement8, isMerge, bResolveMissingTypes));
							}
							obj = collection2;
						}
						else
						{
							if (!this.IsTypeICollection(type, typeof(Guid)))
							{
								throw new InvalidOperationException(SPResource.GetString("UnsupportedDeserializationType", new object[] { type.ToString() }));
							}
							ICollection<Guid> collection3 = this.InvokeEmptyConstructor(type) as ICollection<Guid>;
							foreach (XElement xelement9 in xmlValue.Elements())
							{
								collection3.Add((Guid)this.DeserializeBasicObjectNew(xelement9, isMerge, bResolveMissingTypes));
							}
							obj = collection3;
						}
					}
				}
			}
			IL_0AF1:
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.VerboseEx;
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlReader xmlReader = xmlValue.CreateReader())
				{
					xmlDocument.Load(xmlReader);
				}
				object obj2 = this.DeserializeBasicObject(xmlDocument.DocumentElement, isMerge, bResolveMissingTypes);
				string text3 = ((obj == null) ? "null" : obj.ToString());
				string text4 = ((obj2 == null) ? "null" : obj2.ToString());
				ULS.SendTraceTag(8128286U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "Deserialized basic object with type [{0}] and raw value [{1}] into [{2}] vs [{3}]", new object[]
				{
					(obj == null) ? "null" : obj.GetType().FullName,
					xmlValue.ToString(SaveOptions.DisableFormatting),
					text3,
					text4
				});
				if (text3 != text4)
				{
					ULS.SendTraceTag(8128287U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "DeserializeBasicObject mismatch: old [{0}] != new [{1}] ", new object[] { text4, text3 });
				}
			}
			return obj;
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x001CF04C File Offset: 0x001CD24C
		private object InvokeEmptyConstructor(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			if (constructor == null)
			{
				throw new MissingMethodException(SPResource.GetString("DefaultConstructorRequired", new object[] { type.ToString() }));
			}
			return constructor.Invoke(new object[0]);
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x001CF0B0 File Offset: 0x001CD2B0
		private bool IsTypeIDictionary(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return type.GetInterface("System.Collections.IDictionary") != null;
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x001CF0D8 File Offset: 0x001CD2D8
		private void CopyIDictionary(IDictionary copyTo, IDictionary copyFrom)
		{
			if (copyTo == null)
			{
				throw new ArgumentNullException("copyTo");
			}
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			foreach (object obj in copyFrom)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (!copyTo.Contains(dictionaryEntry.Key))
				{
					copyTo.Add(dictionaryEntry.Key, dictionaryEntry.Value);
				}
				else if (dictionaryEntry.Value != null)
				{
					if (this.IsTypeIDictionary(dictionaryEntry.Value.GetType()) && this.IsTypeIDictionary(copyTo[dictionaryEntry.Key].GetType()))
					{
						this.CopyIDictionary((IDictionary)copyTo[dictionaryEntry.Key], (IDictionary)dictionaryEntry.Value);
					}
					else
					{
						copyTo[dictionaryEntry.Key] = dictionaryEntry.Value;
					}
				}
			}
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x001CF1E0 File Offset: 0x001CD3E0
		private bool IsTypeIList(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return type.GetInterface("System.Collections.IList") != null;
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x001CF208 File Offset: 0x001CD408
		private bool IsTypeICollection(Type type, Type collectType)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Type @interface = type.GetInterface("System.Collections.Generic.ICollection`1");
			return @interface != null && @interface.GetGenericArguments().Length == 1 && @interface.GetGenericArguments()[0] == collectType;
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x001CF25C File Offset: 0x001CD45C
		private void CopyIList(IList copyTo, IList copyFrom)
		{
			if (copyTo == null)
			{
				throw new ArgumentNullException("copyTo");
			}
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			foreach (object obj in copyFrom)
			{
				if (obj != null && !copyTo.Contains(obj))
				{
					copyTo.Add(obj);
				}
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x001CF2D4 File Offset: 0x001CD4D4
		private void CopyICollection<T>(ICollection<T> copyTo, IEnumerable<T> copyFrom)
		{
			if (copyTo == null)
			{
				throw new ArgumentNullException("copyTo");
			}
			if (copyFrom == null)
			{
				throw new ArgumentNullException("copyFrom");
			}
			foreach (T t in copyFrom)
			{
				if (!copyTo.Contains(t))
				{
					copyTo.Add(t);
				}
			}
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x001CF344 File Offset: 0x001CD544
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		protected SPAutoSerializingObject(SerializationInfo info, StreamingContext context)
		{
			byte[] array = (byte[])info.GetValue("xd", typeof(byte[]));
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new MemoryStream(array)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			this.SetStateXml(xmlDocument);
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x001CF3C0 File Offset: 0x001CD5C0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			XmlDocument stateXml = this.GetStateXml();
			using (MemoryStream memoryStream = new MemoryStream())
			{
				stateXml.Save(memoryStream);
				info.AddValue("xd", memoryStream.ToArray());
			}
		}

		// Token: 0x040014F2 RID: 5362
		private const BindingFlags BindFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040014F3 RID: 5363
		[NonSerialized]
		internal SPPersistedObject m_ContainingObject;

		// Token: 0x040014F4 RID: 5364
		internal static Type s_PreviousVersionAutoserializingType;

		// Token: 0x040014F5 RID: 5365
		internal static Type s_PreviousVersionPersistedObjectType;

		// Token: 0x040014F6 RID: 5366
		internal static SPVolatileCache<Type, Dictionary<string, FieldInfo>> s_PersistedFieldsMap = new SPVolatileCache<Type, Dictionary<string, FieldInfo>>();

		// Token: 0x040014F7 RID: 5367
		internal static readonly Guid s_SPEED_ConfigCache_traceSPAutoSerializingObjectOnDeserializationKillSwitch = new Guid("4e00393c-d795-4070-ad0c-0da1b924875e");

		// Token: 0x040014F8 RID: 5368
		private static object s_TypeLoaderInitializationLock = new object();

		// Token: 0x040014F9 RID: 5369
		private static SPVolatileCache<Type, Type> s_TypesLoaded = new SPVolatileCache<Type, Type>("Type Loader Cache");

		// Token: 0x040014FA RID: 5370
		internal static readonly Guid s_SPEED_ConfigCache_traceGetInstanceFromTypeKillSwitch = new Guid("3efa2052-aba8-426e-ad66-443a292567ac");
	}
}
