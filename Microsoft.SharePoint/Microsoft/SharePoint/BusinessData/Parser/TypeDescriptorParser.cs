using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Parser
{
	// Token: 0x020036DA RID: 14042
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class TypeDescriptorParser
	{
		// Token: 0x060207A9 RID: 133033 RVA: 0x00B3F4E8 File Offset: 0x00B3D6E8
		internal static TTypeDescriptor ReadXml<TParameter, TTypeDescriptor, TIdentifier, TFilterDescriptor, TAssociation, TEntity>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, TParameter parameter, TTypeDescriptor parent, TypeDescriptorParser.FindEntity<TParameter, TEntity> findIdentifierEntity, FindMetadataObjectFromSource<TEntity, TIdentifier> findIdentifier, FindMetadataObjectFromSource<TParameter, TFilterDescriptor> findFilterDescriptor, TypeDescriptorParser.FindEntity<TParameter, TEntity> findAssociationEntity, FindMetadataObjectFromSource<TEntity, TAssociation> findAssociation, TypeDescriptorParser.CreateTypeDescriptor<TParameter, TTypeDescriptor, TIdentifier, TFilterDescriptor, TAssociation> creationDelegate, TypeDescriptorParser.ReadTypeDescriptorResources<TTypeDescriptor> postCreationDelegate, TypeDescriptorParser.ReadChildTypeDescriptor<TParameter, TTypeDescriptor> readChildTypeDescriptorsDelegate, TypeDescriptorParser.SetRules<TTypeDescriptor> setRulesDelegate) where TParameter : IParseContextMetadataObject
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && !xmlReader.Name.Equals("TypeDescriptor") && (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents))))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"TypeDescriptor",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			TTypeDescriptor ttypeDescriptor = default(TTypeDescriptor);
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			string text2 = MetadataObjectParser.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObjectParser.ReadXmlIsCached(xmlReader, context);
			bool flag2 = XmlConvert.ToBoolean(xmlReader.GetAttribute("CreatorField") ?? "false");
			bool flag3 = XmlConvert.ToBoolean(xmlReader.GetAttribute("UpdaterField") ?? "false");
			bool flag4 = XmlConvert.ToBoolean(xmlReader.GetAttribute("PreUpdaterField") ?? "false");
			bool flag5 = XmlConvert.ToBoolean(xmlReader.GetAttribute("ReadOnly") ?? "false");
			bool flag6 = XmlConvert.ToBoolean(xmlReader.GetAttribute("Significant") ?? "true");
			bool flag7 = XmlConvert.ToBoolean(xmlReader.GetAttribute("IsCollection") ?? "false");
			bool flag8 = XmlConvert.ToBoolean(xmlReader.GetAttribute("IsSortInput") ?? "false");
			string attribute = xmlReader.GetAttribute("TypeName");
			if (attribute == null)
			{
				MetadataObjectParser.ResolveMissingAttribute("TypeName", xmlReader, context);
			}
			string attribute2 = xmlReader.GetAttribute("LobName");
			string attribute3 = xmlReader.GetAttribute("IdentifierEntityNamespace");
			string attribute4 = xmlReader.GetAttribute("IdentifierEntityName");
			string attribute5 = xmlReader.GetAttribute("IdentifierName");
			TIdentifier tidentifier = default(TIdentifier);
			TEntity tentity = default(TEntity);
			if (attribute5 != null)
			{
				if ((!string.IsNullOrEmpty(attribute4) || !string.IsNullOrEmpty(attribute3)) && (string.IsNullOrEmpty(attribute4) || string.IsNullOrEmpty(attribute3)))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_IncompleteIdentifierQualification"), new object[] { attribute5 }));
				}
				tentity = findIdentifierEntity(attribute3, attribute4);
				tidentifier = findIdentifier(attribute5, tentity);
			}
			string attribute6 = xmlReader.GetAttribute("AssociatedFilter");
			TFilterDescriptor tfilterDescriptor = default(TFilterDescriptor);
			if (attribute6 != null)
			{
				tfilterDescriptor = findFilterDescriptor(attribute6, parameter);
				if (tfilterDescriptor == null)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadFilterDescriptorName"), new object[] { text, parameter.Name, parameter.Name, parameter.Name }));
				}
			}
			string attribute7 = xmlReader.GetAttribute("ForeignIdentifierAssociationEntityNamespace");
			string attribute8 = xmlReader.GetAttribute("ForeignIdentifierAssociationEntityName");
			string attribute9 = xmlReader.GetAttribute("ForeignIdentifierAssociationName");
			TAssociation tassociation = default(TAssociation);
			TEntity tentity2 = default(TEntity);
			if (attribute9 != null)
			{
				if ((!string.IsNullOrEmpty(attribute8) || !string.IsNullOrEmpty(attribute7)) && (string.IsNullOrEmpty(attribute8) || string.IsNullOrEmpty(attribute7)))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_IncompleteAssociationQualification"), new object[] { attribute9 }));
				}
				tentity2 = findAssociationEntity(attribute7, attribute8);
				tassociation = findAssociation(attribute9, tentity2);
				if (tassociation != null && tidentifier == null)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptorAdmin_NoForeignKeyForAssociation"), new object[] { attribute9, text }), context);
				}
			}
			ttypeDescriptor = creationDelegate(text, text2, flag, attribute, attribute2, (TypeDescriptorFlags)((short)((flag2 ? 1 : 0) | (flag4 ? 4 : 0)) | (flag5 ? 16 : 0) | (flag3 ? 2 : 0) | (flag6 ? 32 : 0) | (flag7 ? 8 : 0) | (flag8 ? 64 : 0)), tidentifier, tfilterDescriptor, tassociation);
			xmlReader.Read();
			IList<InterpretedRule> list = new List<InterpretedRule>(3);
			TypeDescriptorParser.ReadChildren<TParameter, TTypeDescriptor>(xmlReader, context, parameter, ttypeDescriptor, packageContents, postCreationDelegate, readChildTypeDescriptorsDelegate, list);
			return setRulesDelegate(list, ttypeDescriptor);
		}

		// Token: 0x060207AA RID: 133034 RVA: 0x00B3F9B8 File Offset: 0x00B3DBB8
		private static void ReadChildren<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, TParameter parameter, TTypeDescriptor parent, PackageContents packageContents, TypeDescriptorParser.ReadTypeDescriptorResources<TTypeDescriptor> readLocNamesPropertiesDefaultValuesDelegate, TypeDescriptorParser.ReadChildTypeDescriptor<TParameter, TTypeDescriptor> readChildTypeDescriptorsDelegate, IList<InterpretedRule> rules)
		{
			if (xmlReader.EOF || (xmlReader.Name != null && xmlReader.Name.Equals("Parameter")))
			{
				return;
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("TypeDescriptors") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				return;
			}
			if (xmlReader.NodeType == XmlNodeType.Element)
			{
				readLocNamesPropertiesDefaultValuesDelegate(parent, rules);
			}
			if ("TypeDescriptor".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
				return;
			}
			if (xmlReader.Name.Equals("TypeDescriptors") && xmlReader.NodeType == XmlNodeType.Element)
			{
				xmlReader.Read();
				do
				{
					readChildTypeDescriptorsDelegate(parameter, parent);
				}
				while (xmlReader.Name.Equals("TypeDescriptor") && xmlReader.NodeType == XmlNodeType.Element);
				if ("TypeDescriptors".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
					if ("TypeDescriptor".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
					{
						xmlReader.Read();
					}
					return;
				}
				while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
				{
					xmlReader.Read();
					xmlReader.MoveToContent();
				}
			}
		}

		// Token: 0x060207AB RID: 133035 RVA: 0x00B3FAF8 File Offset: 0x00B3DCF8
		internal static TTypeDescriptor MergeXml<TParameter, TTypeDescriptor>(XmlReader xmlReader, ParseContext context, PackageContents packageContents, TParameter parameter, TTypeDescriptor parent, FindMetadataObject<TTypeDescriptor> findTypeDescriptorFromParameterDelegate, FindMetadataObject<TTypeDescriptor> findTypeDescriptorFromTypeDescriptorDelegate, TypeDescriptorParser.ReadTypeDescriptorResources<TTypeDescriptor> postMergeDelegate, TypeDescriptorParser.ReadChildTypeDescriptor<TParameter, TTypeDescriptor> readChildTypeDescriptorsDelegate)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
			{
				xmlReader.Read();
				xmlReader.MoveToContent();
			}
			if (xmlReader.Name != null && !xmlReader.Name.Equals("TypeDescriptor") && (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents))))
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_UnexpectedNameOrNamespace"), new object[]
				{
					"TypeDescriptor",
					MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents),
					(xmlReader.Name != null) ? xmlReader.Name : "<null>",
					(xmlReader.NamespaceURI != null) ? xmlReader.NamespaceURI : "<null>"
				}));
			}
			string text = MetadataObjectParser.ReadXmlName(xmlReader, context);
			TTypeDescriptor ttypeDescriptor = default(TTypeDescriptor);
			if (parent == null)
			{
				ttypeDescriptor = findTypeDescriptorFromParameterDelegate(text);
			}
			else
			{
				ttypeDescriptor = findTypeDescriptorFromTypeDescriptorDelegate(text);
			}
			if (ttypeDescriptor == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_ModelMismatch"), new object[]
				{
					typeof(TTypeDescriptor).Name,
					text
				}));
			}
			xmlReader.Read();
			postMergeDelegate(ttypeDescriptor, null);
			TypeDescriptorParser.ReadChildren<TParameter, TTypeDescriptor>(xmlReader, context, parameter, ttypeDescriptor, packageContents, postMergeDelegate, readChildTypeDescriptorsDelegate, null);
			return ttypeDescriptor;
		}

		// Token: 0x060207AC RID: 133036 RVA: 0x00B3FC9C File Offset: 0x00B3DE9C
		internal static void ReadXmlInterpretation<TTypeDescriptor>(XmlReader xmlReader, ParseContext parseContext, TTypeDescriptor typeDescriptor, ILobSystemStruct lobSystemStruct, IList<InterpretedRule> rules, PackageContents packageContents) where TTypeDescriptor : IParseContextTypeDescriptor
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("Interpretation") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				xmlReader.Read();
				do
				{
					string localName = xmlReader.LocalName;
					IDictionary<string, string> dictionary = new Dictionary<string, string>(3);
					if (xmlReader.HasAttributes)
					{
						for (int i = 0; i < xmlReader.AttributeCount; i++)
						{
							xmlReader.MoveToAttribute(i);
							dictionary.Add(xmlReader.LocalName, xmlReader.Value);
						}
						xmlReader.MoveToElement();
					}
					if (xmlReader.IsEmptyElement)
					{
						xmlReader.ReadStartElement();
					}
					else
					{
						xmlReader.ReadStartElement();
						xmlReader.ReadEndElement();
					}
					try
					{
						InterpretedRule interpretedRule = InterpretedRule.Create(localName, dictionary);
						interpretedRule.Initialize(lobSystemStruct);
						rules.Add(interpretedRule);
					}
					catch (ArgumentException ex)
					{
						parseContext.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_ParserReadError"), new object[] { localName, ex.Message }));
					}
				}
				while (xmlReader.IsStartElement());
				xmlReader.ReadEndElement();
			}
		}

		// Token: 0x060207AD RID: 133037 RVA: 0x00B3FDF8 File Offset: 0x00B3DFF8
		internal static void ReadXmlDefaultValues<TTypeDescriptor>(XmlReader xmlReader, ParseContext parseContext, TTypeDescriptor typeDescriptor, TypeDescriptorParser.ResolveDefaultValueType<TTypeDescriptor> resolveDefaultValueTypeDelegate, PackageContents packageContents) where TTypeDescriptor : IParseContextTypeDescriptor
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (xmlReader.Name != null && xmlReader.Name.Equals("DefaultValues") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals(MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents)))
			{
				if (xmlReader.ReadToDescendant("DefaultValue"))
				{
					string attribute2;
					for (;;)
					{
						string attribute = xmlReader.GetAttribute("MethodInstanceName");
						if (attribute == null)
						{
							MetadataObjectParser.ResolveMissingAttribute("MethodInstanceName", xmlReader, parseContext);
						}
						attribute2 = xmlReader.GetAttribute("Type");
						if (attribute2 == null)
						{
							MetadataObjectParser.ResolveMissingAttribute("Type", xmlReader, parseContext);
						}
						Type type = null;
						bool flag = false;
						try
						{
							type = resolveDefaultValueTypeDelegate(attribute2, typeDescriptor);
							if (type == null)
							{
								type = Type.GetType(attribute2, true);
							}
							if (type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
							{
								type = type.GetGenericArguments()[0];
								flag = true;
							}
						}
						catch (TypeLoadException)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueTypeParseException"), new object[] { attribute2, typeDescriptor.Name }));
						}
						if (xmlReader.IsEmptyElement && type.IsValueType && !flag)
						{
							break;
						}
						object obj = null;
						bool flag2 = true;
						if (xmlReader.HasAttributes)
						{
							string attribute3 = xmlReader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
							if (attribute3 != null)
							{
								flag2 = !XmlConvert.ToBoolean(attribute3);
								xmlReader.Read();
							}
						}
						if (flag2)
						{
							if (type.Equals(typeof(DateTime)))
							{
								try
								{
									DateTime dateTime = XmlConvert.ToDateTime(xmlReader.ReadElementContentAsString(), "u");
									if (dateTime.Kind == DateTimeKind.Unspecified)
									{
										dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
									}
									obj = dateTime;
									goto IL_0649;
								}
								catch (FormatException ex)
								{
									throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }), ex, parseContext);
								}
							}
							if (type.Equals(typeof(bool)))
							{
								try
								{
									obj = XmlConvert.ToBoolean(xmlReader.ReadElementContentAsString());
									goto IL_0649;
								}
								catch (FormatException ex2)
								{
									throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }), ex2, parseContext);
								}
							}
							if (type.Equals(typeof(Guid)))
							{
								try
								{
									obj = XmlConvert.ToGuid(xmlReader.ReadElementContentAsString());
									goto IL_0649;
								}
								catch (FormatException ex3)
								{
									throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }), ex3, parseContext);
								}
							}
							if (typeof(Enum).IsAssignableFrom(type))
							{
								string text = xmlReader.ReadElementString();
								if (!Enum.IsDefined(type, text))
								{
									goto IL_0354;
								}
								obj = Enum.Parse(type, text);
							}
							else if (typeof(char).IsAssignableFrom(type))
							{
								string text2 = xmlReader.ReadElementString();
								if (text2.Length != 1)
								{
									goto IL_03CB;
								}
								obj = text2[0];
							}
							else
							{
								if (!type.Equals(typeof(long)) && !type.Equals(typeof(int)) && !type.Equals(typeof(short)) && !type.Equals(typeof(byte)) && !type.Equals(typeof(bool)) && !type.Equals(typeof(double)) && !type.Equals(typeof(DateTime)) && !type.Equals(typeof(decimal)) && !type.Equals(typeof(float)) && !type.Equals(typeof(string)) && !type.Equals(typeof(Guid)))
								{
									if (!type.Equals(typeof(ushort)) && !type.Equals(typeof(uint)) && !type.Equals(typeof(ulong)))
									{
										if (!type.Equals(typeof(sbyte)))
										{
											goto IL_058C;
										}
									}
									try
									{
										obj = xmlReader.ReadElementContentAs(type, null);
										goto IL_0649;
									}
									catch (XmlException ex4)
									{
										throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }), ex4, parseContext);
									}
									goto IL_058C;
								}
								try
								{
									if (!xmlReader.IsEmptyElement)
									{
										obj = xmlReader.ReadElementContentAs(type, null);
									}
									else
									{
										obj = xmlReader.ReadElementString();
									}
								}
								catch (XmlException ex5)
								{
									throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }), ex5, parseContext);
								}
							}
						}
						IL_0649:
						parseContext.AddDefaultValue(attribute, typeDescriptor, obj);
						if (!xmlReader.Name.Equals("DefaultValue"))
						{
							goto IL_066D;
						}
					}
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }));
					IL_0354:
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }));
					IL_03CB:
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_PackageDefaultValueParseException"), new object[] { attribute2, typeDescriptor.Name }));
					IL_058C:
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeDescriptor_BadDefaultValue"), new object[] { typeDescriptor.Name, typeDescriptor.InternalId }), null, "DefaultValue", ExceptionHelper.Instance);
				}
				IL_066D:
				xmlReader.Read();
			}
		}

		// Token: 0x020036DB RID: 14043
		// (Invoke) Token: 0x060207AF RID: 133039
		internal delegate TEntity FindEntity<TParameter, TEntity>(string @namespace, string name);

		// Token: 0x020036DC RID: 14044
		// (Invoke) Token: 0x060207B3 RID: 133043
		internal delegate TTypeDescriptor CreateTypeDescriptor<TParameter, TTypeDescriptor, TIdentifier, TFilterDescriptor, TAssociation>(string name, string displayName, bool isCached, string typeName, string accessorName, TypeDescriptorFlags flags, TIdentifier identifier, TFilterDescriptor filterDescriptor, TAssociation association);

		// Token: 0x020036DD RID: 14045
		// (Invoke) Token: 0x060207B7 RID: 133047
		internal delegate TTypeDescriptor ReadChildTypeDescriptor<TParameter, TTypeDescriptor>(TParameter parameter, TTypeDescriptor parent);

		// Token: 0x020036DE RID: 14046
		// (Invoke) Token: 0x060207BB RID: 133051
		internal delegate Type ResolveDefaultValueType<TTypeDescriptor>(string typeName, TTypeDescriptor typeDescriptor);

		// Token: 0x020036DF RID: 14047
		// (Invoke) Token: 0x060207BF RID: 133055
		internal delegate TTypeDescriptor SetRules<TTypeDescriptor>(IList<InterpretedRule> rules, TTypeDescriptor typeDescriptor);

		// Token: 0x020036E0 RID: 14048
		// (Invoke) Token: 0x060207C3 RID: 133059
		internal delegate void ReadTypeDescriptorResources<TMetadataObject>(TMetadataObject metadataObject, IList<InterpretedRule> rules);
	}
}
