using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001505 RID: 5381
	internal class SPListItemEntityCollectionCamlQueryBuilder
	{
		// Token: 0x0600DB91 RID: 56209 RVA: 0x00565928 File Offset: 0x00563B28
		public SPListItemEntityCollectionCamlQueryBuilder(SPList list, RESTfulQuery restQuery)
			: this(list, restQuery, null, false)
		{
		}

		// Token: 0x0600DB92 RID: 56210 RVA: 0x00565948 File Offset: 0x00563B48
		public SPListItemEntityCollectionCamlQueryBuilder(SPList list, RESTfulQuery restQuery, int? itemId, bool includeAllFields = false)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			if (restQuery == null)
			{
				throw new ArgumentNullException("restQuery");
			}
			this.m_list = list;
			this.m_restQuery = restQuery;
			this.m_itemId = itemId;
			if (!SPKillSwitch.IsActivated(new Guid("977777DB-6A32-48E0-8B08-D6C87806CAD9"), "12/28/2017", "Add an option to include all fields in the query"))
			{
				this.m_entityMetadata = new SPListItemEntityMetadata(this.m_list, includeAllFields);
			}
			else
			{
				this.m_entityMetadata = new SPListItemEntityMetadata(this.m_list);
			}
			this.m_propertyNameToFieldInternalNameMap = new Dictionary<string, string>();
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in this.m_entityMetadata.ScalarFieldPropInfos)
			{
				this.m_propertyNameToFieldInternalNameMap[splistItemEntityScalarPropertyInfo.PropertyInfo.Name] = splistItemEntityScalarPropertyInfo.FieldRefName;
			}
			foreach (SPFieldLookup spfieldLookup in this.m_entityMetadata.NavigationFields)
			{
				this.m_propertyNameToFieldInternalNameMap[SPListItemEntityMetadata.GetEntityPropertyName(spfieldLookup)] = spfieldLookup.InternalName;
			}
			this.m_propertyNameToFieldInternalNameMap["ContentType"] = "ContentType";
			this.m_camlQuery = this.BuildCamlQuery();
		}

		// Token: 0x170043B4 RID: 17332
		// (get) Token: 0x0600DB93 RID: 56211 RVA: 0x00565AD0 File Offset: 0x00563CD0
		private List<SPField> ExplicitViewFields
		{
			get
			{
				return this.m_fields;
			}
		}

		// Token: 0x170043B5 RID: 17333
		// (get) Token: 0x0600DB94 RID: 56212 RVA: 0x00565AD8 File Offset: 0x00563CD8
		private List<SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo> ProjectedFields
		{
			get
			{
				return this.m_projectedFields;
			}
		}

		// Token: 0x170043B6 RID: 17334
		// (get) Token: 0x0600DB95 RID: 56213 RVA: 0x00565AE0 File Offset: 0x00563CE0
		public SPQuery CamlQuery
		{
			get
			{
				return this.m_camlQuery;
			}
		}

		// Token: 0x170043B7 RID: 17335
		// (get) Token: 0x0600DB96 RID: 56214 RVA: 0x00565AE8 File Offset: 0x00563CE8
		internal IEnumerable<SPListItemEntityScalarPropertyInfo> ScalarPropInfos
		{
			get
			{
				return this.m_entityMetadata.ScalarFieldPropInfos;
			}
		}

		// Token: 0x170043B8 RID: 17336
		// (get) Token: 0x0600DB97 RID: 56215 RVA: 0x00565AF5 File Offset: 0x00563CF5
		internal IEnumerable<SPListItemEntityLookupPropertyInfo> LookupPropInfos
		{
			get
			{
				return this.m_lookupPropInfos;
			}
		}

		// Token: 0x0600DB98 RID: 56216 RVA: 0x00565B00 File Offset: 0x00563D00
		private bool IsRequiredFieldForSelectedProperty(string fieldName)
		{
			string text;
			return SPListItemEntityCollectionCamlQueryBuilder.s_fieldNamesRequiredByProperty.TryGetValue(fieldName, out text) && this.m_restQuery.ShouldSelectProperty(text);
		}

		// Token: 0x0600DB99 RID: 56217 RVA: 0x00565B2C File Offset: 0x00563D2C
		private void ParseSelectAndExpand()
		{
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in this.m_entityMetadata.ScalarFieldPropInfos)
			{
				if (this.m_restQuery.ShouldSelectProperty(splistItemEntityScalarPropertyInfo.PropertyInfo.Name, splistItemEntityScalarPropertyInfo.PropertyInfo.ExcludeFromDefaultRetrieval) || this.IsRequiredFieldForSelectedProperty(splistItemEntityScalarPropertyInfo.FieldRefName))
				{
					SPField fieldByInternalName = this.m_list.Fields.GetFieldByInternalName(splistItemEntityScalarPropertyInfo.FieldRefName);
					this.ExplicitViewFields.Add(fieldByInternalName);
				}
			}
			foreach (SPFieldLookup spfieldLookup in this.m_entityMetadata.NavigationFields)
			{
				string entityPropertyName = SPListItemEntityMetadata.GetEntityPropertyName(spfieldLookup);
				if (this.m_restQuery.Expand != null && this.m_restQuery.Expand.Properties.ContainsKey(entityPropertyName) && (this.m_restQuery.Select == null || !this.m_restQuery.Select.Properties.ContainsKey(entityPropertyName)))
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupFieldQuery", new object[] { entityPropertyName }));
				}
				if (this.m_restQuery.Select != null && this.m_restQuery.Select.Properties.ContainsKey(entityPropertyName))
				{
					RestSelectExpandQuery restSelectExpandQuery = this.m_restQuery.Select.Properties[entityPropertyName];
					if (restSelectExpandQuery.Properties.Count == 0 || restSelectExpandQuery.HasWildcard)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupFieldQuery", new object[] { entityPropertyName }));
					}
					if (this.m_restQuery.Expand == null || !this.m_restQuery.Expand.Properties.ContainsKey(entityPropertyName))
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupFieldQuery", new object[] { entityPropertyName }));
					}
					if (SPListItemEntityMetadata.IsLookupToGlobalList(spfieldLookup))
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldGlobalList", new object[] { entityPropertyName }));
					}
					string lookupList = spfieldLookup.LookupList;
					if (string.IsNullOrEmpty(lookupList))
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldNoLookupList", new object[] { entityPropertyName }));
					}
					Guid guid = new Guid(lookupList);
					SPList splist;
					if (guid == this.m_list.Lists.Web.UserInfoListId)
					{
						splist = this.m_list.Lists.Web.SiteUserInfoList;
					}
					else
					{
						if (spfieldLookup.LookupWebId != this.m_list.Lists.Web.ID)
						{
							throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldCrossWeb", new object[] { entityPropertyName }));
						}
						splist = this.m_list.Lists.Web.Lists.GetListById(guid, false);
					}
					if (splist == null)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldNoLookupList", new object[] { entityPropertyName }));
					}
					SPListItemEntityLookupPropertyInfo splistItemEntityLookupPropertyInfo = new SPListItemEntityLookupPropertyInfo();
					splistItemEntityLookupPropertyInfo.TargetListItemEntityTypeFullName = splist.ListItemEntityTypeFullName;
					string listItemEntityTypeName = SPListItemEntityMetadata.GetListItemEntityTypeName(splist);
					splistItemEntityLookupPropertyInfo.TargetListItemEntitySetFullName = SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(listItemEntityTypeName);
					foreach (string text in restSelectExpandQuery.Properties.Keys)
					{
						if (!restSelectExpandQuery.Properties[text].IsEmpty)
						{
							throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupTargetFieldQuery", new object[] { entityPropertyName, text }));
						}
						PropertyInformation propertyInformation = new PropertyInformation();
						propertyInformation.Name = text;
						propertyInformation.OriginalName = SPListItemEntityMetadata.GetFieldInternalNameFromEntityPropertyName(text);
						propertyInformation.PropertyType = typeof(string);
						propertyInformation.PropertyODataType = ODataType.Primitive;
						string text2;
						if (text == "ID" || text == "Id")
						{
							this.ExplicitViewFields.Add(spfieldLookup);
							propertyInformation.PropertyType = typeof(int);
							text2 = spfieldLookup.InternalName;
						}
						else
						{
							string fieldInternalNameFromEntityPropertyName = SPListItemEntityMetadata.GetFieldInternalNameFromEntityPropertyName(text);
							this.AddProjectedField(spfieldLookup, fieldInternalNameFromEntityPropertyName);
							SPField field = splist.Fields.GetField(fieldInternalNameFromEntityPropertyName, false);
							if (field == null)
							{
								ULS.SendTraceTag(2425757U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "The target field {0} does not exists for the lookup field {1}", new object[] { text, entityPropertyName });
								throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupTargetFieldQuery", new object[] { entityPropertyName, text }));
							}
							if (!SPListItemEntityMetadata.CheckSupportedProjectedFieldType(field))
							{
								ULS.SendTraceTag(2425758U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "The target field {0} cannot be used as projected field for the lookup field {1}", new object[] { text, entityPropertyName });
								throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupTargetFieldQuery", new object[] { entityPropertyName, text }));
							}
							PropertyInformation propertyInformation2 = SPListItemEntityMetadata.FieldAsScalarPropertyInfo(field);
							propertyInformation.PropertyODataType = propertyInformation2.PropertyODataType;
							propertyInformation.PropertyType = propertyInformation2.PropertyType;
							text2 = this.GetProjectedFieldName(spfieldLookup, fieldInternalNameFromEntityPropertyName);
						}
						SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo2 = new SPListItemEntityScalarPropertyInfo();
						splistItemEntityScalarPropertyInfo2.FieldRefName = text2;
						splistItemEntityScalarPropertyInfo2.PropertyInfo = propertyInformation;
						splistItemEntityLookupPropertyInfo.TargetItemPropInfos.Add(splistItemEntityScalarPropertyInfo2);
					}
					splistItemEntityLookupPropertyInfo.FieldName = spfieldLookup.InternalName;
					this.m_lookupPropInfos.Add(splistItemEntityLookupPropertyInfo);
					this.ExplicitViewFields.Add(spfieldLookup);
				}
			}
		}

		// Token: 0x0600DB9A RID: 56218 RVA: 0x00566108 File Offset: 0x00564308
		private void CheckSelectAndExpand()
		{
			Dictionary<string, SPListItemEntityScalarPropertyInfo> dictionary = new Dictionary<string, SPListItemEntityScalarPropertyInfo>();
			foreach (SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo in this.ScalarPropInfos)
			{
				dictionary[splistItemEntityScalarPropertyInfo.PropertyInfo.Name] = splistItemEntityScalarPropertyInfo;
			}
			Dictionary<string, SPListItemEntityLookupPropertyInfo> dictionary2 = new Dictionary<string, SPListItemEntityLookupPropertyInfo>();
			foreach (SPListItemEntityLookupPropertyInfo splistItemEntityLookupPropertyInfo in this.LookupPropInfos)
			{
				dictionary2[SPListItemEntityMetadata.GetEntityPropertyName(splistItemEntityLookupPropertyInfo.FieldName)] = splistItemEntityLookupPropertyInfo;
			}
			ServerStub serverStub = ProxyMap.GetServerStub(typeof(SPListItem), RESTfulOperationContext.Current.RequestProcessor.ServiceHost);
			if (this.m_restQuery.Select != null)
			{
				foreach (string text in this.m_restQuery.Select.Properties.Keys)
				{
					PropertyInformation propertyInformation;
					if (!dictionary.ContainsKey(text) && !dictionary2.ContainsKey(text) && !serverStub.TryGetPropertyInfo(text, RESTfulOperationContext.Current.RequestProcessor.ProxyContext, out propertyInformation))
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_UnknownField", new object[] { text }));
					}
				}
			}
			if (this.m_restQuery.Expand != null)
			{
				foreach (string text2 in this.m_restQuery.Expand.Properties.Keys)
				{
					bool flag = dictionary2.ContainsKey(text2);
					PropertyInformation propertyInformation2;
					if (!flag && serverStub.TryGetPropertyInfo(text2, RESTfulOperationContext.Current.RequestProcessor.ProxyContext, out propertyInformation2) && !propertyInformation2.IsStatic && (propertyInformation2.PropertyODataType == ODataType.Entity || propertyInformation2.PropertyODataType == ODataType.Feed))
					{
						flag = true;
					}
					if (!flag)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_UnknownField", new object[] { text2 }));
					}
				}
			}
		}

		// Token: 0x0600DB9B RID: 56219 RVA: 0x00566398 File Offset: 0x00564598
		private void AddProjectedField(SPFieldLookup fieldLookup, string targetFieldInternalName)
		{
			if (!this.ProjectedFields.Exists((SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo projectedField) => projectedField.Field.InternalName == fieldLookup.InternalName && projectedField.TargetField == targetFieldInternalName))
			{
				this.ProjectedFields.Add(new SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo(fieldLookup, targetFieldInternalName));
			}
		}

		// Token: 0x0600DB9C RID: 56220 RVA: 0x005663F0 File Offset: 0x005645F0
		private SPQuery BuildCamlQuery()
		{
			SPQuery spquery = new SPQuery();
			spquery.DatesInUtc = true;
			spquery.ViewAttributes = "Scope=\"RecursiveAll\"";
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				ConformanceLevel = ConformanceLevel.Fragment
			});
			this.ParseSelectAndExpand();
			this.CheckSelectAndExpand();
			this.SetViewFields(spquery, xmlWriter, stringBuilder);
			if (this.m_itemId != null && this.m_restQuery.QueryableExpression != null && (this.m_restQuery.QueryableExpression.Filter != null || this.m_restQuery.QueryableExpression.OrderBys != null || this.m_restQuery.QueryableExpression.Take != null))
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
			}
			if (this.m_itemId != null)
			{
				spquery.ItemIdQuery = true;
				spquery.SingleItemId = this.m_itemId.Value;
				spquery.Query = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Counter\">" + this.m_itemId.Value.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
			}
			else
			{
				this.SetViewQuery(spquery, xmlWriter, stringBuilder);
			}
			this.SetProjectedFields(spquery, xmlWriter, stringBuilder);
			this.SetRowLimit(spquery);
			this.SetPagingPosition(spquery);
			ULS.SendTraceTag(1434774U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListRootFolderUrl={0}, CAML query: {1}", new object[]
			{
				this.m_list.RootFolderUrl,
				spquery.ViewXml
			});
			return spquery;
		}

		// Token: 0x0600DB9D RID: 56221 RVA: 0x00566564 File Offset: 0x00564764
		private void SetViewFields(SPQuery query, XmlWriter writer, StringBuilder sb)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (SPField spfield in this.ExplicitViewFields)
			{
				if (!hashSet.Contains(spfield.InternalName))
				{
					writer.WriteStartElement("FieldRef");
					writer.WriteAttributeString("Name", spfield.InternalName);
					if (spfield is SPFieldLookup)
					{
						writer.WriteAttributeString("LookupId", "TRUE");
					}
					writer.WriteEndElement();
					hashSet.Add(spfield.InternalName);
				}
			}
			foreach (SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo spprojectedFieldInfo in this.ProjectedFields)
			{
				writer.WriteStartElement("FieldRef");
				writer.WriteAttributeString("Name", this.GetProjectedFieldName(spprojectedFieldInfo.Field, spprojectedFieldInfo.TargetField));
				writer.WriteEndElement();
			}
			writer.Flush();
			query.ViewFields = ((sb.Length == 0) ? " " : sb.ToString());
			sb.Remove(0, sb.Length);
		}

		// Token: 0x0600DB9E RID: 56222 RVA: 0x005666A4 File Offset: 0x005648A4
		private void SetProjectedFields(SPQuery query, XmlWriter writer, StringBuilder sb)
		{
			foreach (SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo spprojectedFieldInfo in this.ProjectedFields)
			{
				writer.WriteStartElement("Field");
				writer.WriteAttributeString("Name", this.GetProjectedFieldName(spprojectedFieldInfo.Field, spprojectedFieldInfo.TargetField));
				if (spprojectedFieldInfo.Field.AllowMultipleValues)
				{
					writer.WriteAttributeString("Type", "LookupMulti");
				}
				else
				{
					writer.WriteAttributeString("Type", "Lookup");
				}
				writer.WriteAttributeString("FieldRef", spprojectedFieldInfo.Field.InternalName);
				writer.WriteAttributeString("ShowField", spprojectedFieldInfo.TargetField);
				writer.WriteEndElement();
			}
			writer.Flush();
			query.ProjectedFields = sb.ToString();
			sb.Remove(0, sb.Length);
		}

		// Token: 0x0600DB9F RID: 56223 RVA: 0x0056679C File Offset: 0x0056499C
		private void SetRowLimit(SPQuery query)
		{
			if (this.m_itemId != null)
			{
				query.RowLimit = 1U;
				return;
			}
			if (this.m_restQuery.QueryableExpression != null && this.m_restQuery.QueryableExpression.Take != null && this.m_restQuery.QueryableExpression.Take.Value > 0)
			{
				query.RowLimit = (uint)this.m_restQuery.QueryableExpression.Take.Value;
				return;
			}
			query.RowLimit = 100U;
		}

		// Token: 0x0600DBA0 RID: 56224 RVA: 0x00566828 File Offset: 0x00564A28
		private void SetPagingPosition(SPQuery query)
		{
			if (this.m_itemId == null && this.m_restQuery.QueryableExpression != null && !string.IsNullOrEmpty(this.m_restQuery.QueryableExpression.SkipToken))
			{
				query.ListItemCollectionPosition = new SPListItemCollectionPosition(this.m_restQuery.QueryableExpression.SkipToken);
			}
		}

		// Token: 0x0600DBA1 RID: 56225 RVA: 0x00566884 File Offset: 0x00564A84
		private void SetViewQuery(SPQuery query, XmlWriter writer, StringBuilder sb)
		{
			if (this.m_restQuery.QueryableExpression != null && this.m_restQuery.QueryableExpression.Filter != null)
			{
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhere<SPFieldType?>(writer, this.m_restQuery.QueryableExpression.Filter, new SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<SPFieldType?>(this.SetFieldRef), new SPListItemEntityCollectionCamlQueryBuilderUtilities.SetValueDelegate<SPFieldType?>(this.SetValue), null);
			}
			if (this.m_restQuery.QueryableExpression != null && this.m_restQuery.QueryableExpression.OrderBys != null)
			{
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetOrderBy<SPFieldType?>(writer, this.m_restQuery.QueryableExpression.OrderBys, new SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<SPFieldType?>(this.SetFieldRef));
			}
			writer.Flush();
			query.Query = sb.ToString();
			sb.Remove(0, sb.Length);
		}

		// Token: 0x0600DBA2 RID: 56226 RVA: 0x00566940 File Offset: 0x00564B40
		private string GetProjectedFieldName(SPFieldLookup field, string targetFieldInternalName)
		{
			return field.InternalName + "_x005f_" + targetFieldInternalName;
		}

		// Token: 0x0600DBA3 RID: 56227 RVA: 0x00566998 File Offset: 0x00564B98
		private SPFieldType? SetFieldRef(XmlWriter writer, string fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage fieldRefUsage, Action<XmlWriter> attributeAction)
		{
			bool flag = false;
			string[] array = fieldPath.Split(new char[] { '/' });
			string text = null;
			SPFieldType? spfieldType = null;
			if (array.Length == 1)
			{
				string text2 = array[0];
				if (text2 == "Id")
				{
					text2 = "ID";
				}
				string text3;
				if (!this.m_propertyNameToFieldInternalNameMap.TryGetValue(text2, out text3))
				{
					ULS.SendTraceTag(3410081U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get field name from property name {0}", new object[] { text2 });
					throw new SPException(SPResource.GetString("FieldGoneByName", new object[] { text2 }));
				}
				SPField fieldByInternalName = this.m_list.Fields.GetFieldByInternalName(text3);
				this.CheckFieldRefUsage(fieldByInternalName, fieldRefUsage);
				text = fieldByInternalName.InternalName;
				spfieldType = new SPFieldType?(fieldByInternalName.Type);
				flag = fieldByInternalName is SPFieldLookup;
				bool flag2 = !SPKillSwitch.IsActivated(SPListItemEntityCollectionCamlQueryBuilder.DontUseLookupIdForFSObjTypeValueComparisons, "08/17/2018", "LookupId property should be false for FSObjType lookup field value comparisons");
				if (flag && fieldRefUsage != SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.WhereIsNull && (text == "FileRef" || text == "FileDirRef" || (flag2 && text == "FSObjType")))
				{
					flag = false;
				}
			}
			else if (array.Length == 2)
			{
				string text4 = array[0];
				string fieldName;
				if (!this.m_propertyNameToFieldInternalNameMap.TryGetValue(text4, out fieldName))
				{
					ULS.SendTraceTag(3410082U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get field name from property name {0}", new object[] { text4 });
					throw new SPException(SPResource.GetString("FieldGoneByName", new object[] { text4 }));
				}
				SPField fieldByInternalName2 = this.m_list.Fields.GetFieldByInternalName(fieldName);
				this.CheckFieldRefUsage(fieldByInternalName2, fieldRefUsage);
				SPFieldUrl spfieldUrl = fieldByInternalName2 as SPFieldUrl;
				SPFieldLookup spfieldLookup = fieldByInternalName2 as SPFieldLookup;
				if (spfieldUrl != null)
				{
					if (array[1] != "Url")
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidUrlFieldQuery", new object[] { fieldName }));
					}
					text = fieldName;
				}
				else
				{
					if (spfieldLookup == null)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
					}
					if (array[1] == "Id" || array[1] == "ID")
					{
						flag = true;
						text = fieldByInternalName2.InternalName;
						spfieldType = new SPFieldType?(SPFieldType.Integer);
					}
					else
					{
						string text5 = array[1];
						string targetFiledInternalName = SPListItemEntityMetadata.GetFieldInternalNameFromEntityPropertyName(text5);
						SPField showField = spfieldLookup.GetShowField(this.m_list.Lists.Web, targetFiledInternalName);
						if (showField != null)
						{
							if (!SPListItemEntityMetadata.CheckSupportedProjectedFieldType(showField))
							{
								throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupTargetFieldQuery", new object[] { fieldName, text5 }));
							}
							spfieldType = new SPFieldType?(showField.Type);
						}
						else
						{
							spfieldType = null;
						}
						text = this.GetProjectedFieldName(spfieldLookup, targetFiledInternalName);
						if (!this.ProjectedFields.Exists((SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo projectedField) => projectedField.Field.InternalName == fieldName && projectedField.TargetField == targetFiledInternalName))
						{
							this.ProjectedFields.Add(new SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo(spfieldLookup, targetFiledInternalName));
						}
					}
				}
			}
			if (text == null)
			{
				ULS.SendTraceTag(2216128U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get field name from {0}", new object[] { fieldPath });
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
			}
			writer.WriteStartElement("FieldRef");
			writer.WriteAttributeString("Name", text);
			if (flag)
			{
				writer.WriteAttributeString("LookupId", "TRUE");
			}
			if (attributeAction != null)
			{
				attributeAction(writer);
			}
			writer.WriteEndElement();
			return spfieldType;
		}

		// Token: 0x0600DBA4 RID: 56228 RVA: 0x00566D70 File Offset: 0x00564F70
		private void CheckFieldRefUsage(SPField field, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage fieldRefUsage)
		{
			if (fieldRefUsage == SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where || fieldRefUsage == SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.WhereIsNull)
			{
				if ((!field.Filterable && !field.FilterableNoRecurrence) || field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Invalid)
				{
					ULS.SendTraceTag(3991698U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field cannot be used in filter. Name={0}, Filterable={1}, FilterableNoRecurrence={2}, Type={3}", new object[] { field.InternalName, field.Filterable, field.FilterableNoRecurrence, field.Type });
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_UnsupportedFieldFilter", new object[] { field.InternalName, field.TypeAsString }));
				}
			}
			else if (fieldRefUsage == SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.OrderBy && (!field.Sortable || field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Invalid))
			{
				ULS.SendTraceTag(3991699U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field cannot be used in order by. Name={0}, Sortable={1}, Type={2}", new object[] { field.InternalName, field.Sortable, field.Type });
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_UnsupportedFieldSort", new object[] { field.InternalName, field.TypeAsString }));
			}
		}

		// Token: 0x0600DBA5 RID: 56229 RVA: 0x00566EC0 File Offset: 0x005650C0
		private void SetValue(XmlWriter writer, EdmParserNode parseNode, SPFieldType? fieldType)
		{
			if (parseNode.NodeType != EdmParserNodeType.Literal)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
			}
			string text;
			if (fieldType != null)
			{
				text = fieldType.Value.ToString();
			}
			else if (parseNode.TokenType == Tokens.True || parseNode.TokenType == Tokens.False)
			{
				text = SPFieldType.Boolean.ToString();
			}
			else if (parseNode.TokenType == Tokens.Decimal || parseNode.TokenType == Tokens.Double)
			{
				text = SPFieldType.Number.ToString();
			}
			else if (parseNode.TokenType == Tokens.Integer || parseNode.TokenType == Tokens.Integer64)
			{
				text = SPFieldType.Integer.ToString();
			}
			else if (parseNode.TokenType == Tokens.Guid)
			{
				text = SPFieldType.Guid.ToString();
			}
			else if (parseNode.TokenType == Tokens.String)
			{
				text = SPFieldType.Text.ToString();
			}
			else if (parseNode.TokenType == Tokens.DateTime || parseNode.TokenType == Tokens.DateTimeOffset)
			{
				text = SPFieldType.DateTime.ToString();
			}
			else
			{
				text = SPFieldType.Text.ToString();
			}
			writer.WriteStartElement("Value");
			writer.WriteAttributeString("Type", text);
			if (text == SPFieldType.DateTime.ToString())
			{
				writer.WriteAttributeString("IncludeTimeValue", "TRUE");
				writer.WriteAttributeString("StorageTZ", "TRUE");
				DateTime dateTime = DateTime.Parse(parseNode.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
				if (dateTime.Kind == DateTimeKind.Unspecified)
				{
					dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
				}
				else if (dateTime.Kind == DateTimeKind.Local)
				{
					dateTime = dateTime.ToUniversalTime();
				}
				writer.WriteValue(SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime));
			}
			else
			{
				writer.WriteValue(parseNode.Value);
			}
			writer.WriteEndElement();
		}

		// Token: 0x04008AAB RID: 35499
		private const int DefaultRowLimit = 100;

		// Token: 0x04008AAC RID: 35500
		private const string ContentTypePropertyName = "ContentType";

		// Token: 0x04008AAD RID: 35501
		private SPListItemEntityMetadata m_entityMetadata;

		// Token: 0x04008AAE RID: 35502
		private SPList m_list;

		// Token: 0x04008AAF RID: 35503
		private RESTfulQuery m_restQuery;

		// Token: 0x04008AB0 RID: 35504
		private List<SPField> m_fields = new List<SPField>();

		// Token: 0x04008AB1 RID: 35505
		private List<SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo> m_projectedFields = new List<SPListItemEntityCollectionCamlQueryBuilder.SPProjectedFieldInfo>();

		// Token: 0x04008AB2 RID: 35506
		private SPQuery m_camlQuery;

		// Token: 0x04008AB3 RID: 35507
		private Dictionary<string, string> m_propertyNameToFieldInternalNameMap = new Dictionary<string, string>();

		// Token: 0x04008AB4 RID: 35508
		private List<SPListItemEntityLookupPropertyInfo> m_lookupPropInfos = new List<SPListItemEntityLookupPropertyInfo>();

		// Token: 0x04008AB5 RID: 35509
		private int? m_itemId;

		// Token: 0x04008AB6 RID: 35510
		private static Dictionary<string, string> s_fieldNamesRequiredByProperty = new Dictionary<string, string>
		{
			{ "Attachments", "AttachmentFiles" },
			{ "ContentTypeId", "ContentType" }
		};

		// Token: 0x04008AB7 RID: 35511
		private static readonly Guid DontUseLookupIdForFSObjTypeValueComparisons = new Guid("06BE860A-E5C8-43E4-AF31-CDCD2371356A");

		// Token: 0x02001506 RID: 5382
		internal enum FieldRefUsage
		{
			// Token: 0x04008AB9 RID: 35513
			Where,
			// Token: 0x04008ABA RID: 35514
			OrderBy,
			// Token: 0x04008ABB RID: 35515
			WhereIsNull
		}

		// Token: 0x02001507 RID: 5383
		private class SPProjectedFieldInfo
		{
			// Token: 0x0600DBA7 RID: 56231 RVA: 0x005670CC File Offset: 0x005652CC
			public SPProjectedFieldInfo(SPFieldLookup field, string targetField)
			{
				if (field == null)
				{
					throw new ArgumentNullException("field");
				}
				this.m_field = field;
				this.m_targetField = targetField;
			}

			// Token: 0x170043B9 RID: 17337
			// (get) Token: 0x0600DBA8 RID: 56232 RVA: 0x005670F0 File Offset: 0x005652F0
			public SPFieldLookup Field
			{
				get
				{
					return this.m_field;
				}
			}

			// Token: 0x170043BA RID: 17338
			// (get) Token: 0x0600DBA9 RID: 56233 RVA: 0x005670F8 File Offset: 0x005652F8
			public string TargetField
			{
				get
				{
					return this.m_targetField;
				}
			}

			// Token: 0x04008ABC RID: 35516
			private SPFieldLookup m_field;

			// Token: 0x04008ABD RID: 35517
			private string m_targetField;
		}
	}
}
