using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000879 RID: 2169
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPElementDefinitionCollection : IEnumerable
	{
		// Token: 0x06005928 RID: 22824 RVA: 0x002AD140 File Offset: 0x002AB340
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_lstelemdef.GetEnumerator();
		}

		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x06005929 RID: 22825 RVA: 0x002AD152 File Offset: 0x002AB352
		public int Count
		{
			get
			{
				return this.m_lstelemdef.Count;
			}
		}

		// Token: 0x170018FB RID: 6395
		// (get) Token: 0x0600592A RID: 22826 RVA: 0x002AD15F File Offset: 0x002AB35F
		public SPFeatureDefinition ParentFeatureDefinition
		{
			get
			{
				return this.m_featdef;
			}
		}

		// Token: 0x170018FC RID: 6396
		// (get) Token: 0x0600592B RID: 22827 RVA: 0x002AD167 File Offset: 0x002AB367
		internal IList AsList
		{
			get
			{
				return this.m_lstelemdef;
			}
		}

		// Token: 0x0600592C RID: 22828 RVA: 0x002AD16F File Offset: 0x002AB36F
		internal SPElementDefinitionCollection(SPFeatureDefinition featdef, CultureInfo ci)
		{
			this.m_featdef = featdef;
			this.m_lstelemdef = new List<SPElementDefinition>();
			this.m_ci = ci;
		}

		// Token: 0x0600592D RID: 22829 RVA: 0x002AD190 File Offset: 0x002AB390
		internal SPElementDefinition AddFromXml(XmlNode xnElementDefinition, XmlNode xnElementDefinitionUnlocalized, SPElementManifest mfst)
		{
			SPElementDefinition spelementDefinition = SPElementDefinition.CreateAppropriateElementType(xnElementDefinition, xnElementDefinitionUnlocalized, this.m_featdef, mfst);
			if (spelementDefinition != null)
			{
				this.m_lstelemdef.Add(spelementDefinition);
			}
			return spelementDefinition;
		}

		// Token: 0x0600592E RID: 22830 RVA: 0x002AD1BC File Offset: 0x002AB3BC
		internal void ProvisionElements(SPFeaturePropertyCollection props, SPWebApplication webapp, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (this.m_featdef.HasElementType(typeof(SPFieldElement)) || this.m_featdef.HasElementType(typeof(SPContentTypeElement)))
			{
				this.ProvisionFieldsAndContentTypes(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPBdcModelElement)))
			{
				this.ProvisionBdcModel(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPListInstanceElement)))
			{
				this.ProvisionListInstances(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPContentTypeBindingElement)) || this.m_featdef.HasElementType(typeof(SPEventElement)))
			{
				this.ProvisionContentTypeAndEventReceiverBindings(props, site, web, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPModuleElement)))
			{
				this.ProvisionModules(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPDocumentConverterElement)))
			{
				this.ProvisionDocumentConverters(props, webapp, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPCustomActionElement)))
			{
				this.ProvisionUserCustomAction(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPWorkflowAssociationElement)))
			{
				this.ProvisionWorkflowAssociation(props, site, web, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPPropertyBagElement)))
			{
				this.ProvisionPropertyBag(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPWorkflowActionsElement)))
			{
				this.ProvisionWorkflowActions(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPWorkflowActions4Element)))
			{
				this.ProvisionWorkflowActions4(props, site, web, activateFlags, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPWebTemplateElement)))
			{
				this.ProvisionWebTemplate(props, site, web, fForce);
			}
			if (this.m_featdef.HasElementType(typeof(SPClientWebPartElement)))
			{
				this.ProvisionClientWebParts(props, site, web, activateFlags, fForce);
			}
		}

		// Token: 0x0600592F RID: 22831 RVA: 0x002AD3D0 File Offset: 0x002AB5D0
		internal void UnprovisionElements(SPFeature feature, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			if (!SPSolutionExporter.ContainsGeneratedBySaveAsTemplateProperty(feature))
			{
				if (this.m_featdef.HasElementType(typeof(SPListTemplateElement)))
				{
					SPWeb spweb = null;
					if (web != null)
					{
						spweb = web;
					}
					else if (site != null)
					{
						spweb = site.RootWeb;
					}
					if (spweb != null)
					{
						spweb.InvalidateListTemplates();
					}
				}
				if (this.m_featdef.HasElementType(typeof(SPDocumentConverterElement)))
				{
					this.UnprovisionDocumentConverters(webapp, fForce);
				}
				if (this.m_featdef.HasElementType(typeof(SPEventElement)))
				{
					this.UnprovisionEventReceiverBindings(site, web, fForce);
				}
				if (this.m_featdef.HasElementType(typeof(SPWorkflowElement)))
				{
					this.UnprovisionWorkflowElements(site, fForce);
					site.RootWeb.InvalidateWorkflowTemplates();
				}
				if (this.m_featdef.HasElementType(typeof(SPPropertyBagElement)))
				{
					this.UnprovisionPropertyBagElements(site, fForce);
				}
				if (this.m_featdef.HasElementType(typeof(SPWorkflowActionsElement)))
				{
					this.UnprovisionWorkflowActionsElements();
				}
				if (this.m_featdef.HasElementType(typeof(SPWorkflowActions4Element)))
				{
					this.UnprovisionWorkflowActions4Elements();
				}
				if (this.m_featdef.HasElementType(typeof(SPContentTypeElement)))
				{
					this.UnprovisionContentTypes(site, web, fForce);
					if (SPFeatureScope.Site == this.m_featdef.Scope)
					{
						site.RootWeb.Invalidate(SPContentTypeClass.Type);
					}
					else if (SPFeatureScope.Web == this.m_featdef.Scope)
					{
						web.Invalidate(SPContentTypeClass.Type);
					}
					else
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(947351353U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
					}
				}
				if (this.m_featdef.HasElementType(typeof(SPFieldElement)))
				{
					this.UnprovisionFields(site, web, fForce);
					if (SPFeatureScope.Site == this.m_featdef.Scope)
					{
						site.RootWeb.Invalidate(SPContentTypeClass.Field);
					}
					else if (SPFeatureScope.Web == this.m_featdef.Scope)
					{
						web.Invalidate(SPContentTypeClass.Field);
					}
					else
					{
						SPUtility.ThrowArgumentExceptionWithTraceTag(947351393U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
					}
				}
				if (this.m_featdef.HasElementType(typeof(SPBdcModelElement)))
				{
					this.UnprovisionBdcModelElements(site, web, fForce);
				}
			}
			this.InvalidateElementDefinitions(CultureInfo.InvariantCulture);
			CultureInfo cultureInfo = this.m_featdef.GetCultureInfo(web, site, this.m_featdef.Scope);
			this.InvalidateElementDefinitions(cultureInfo);
		}

		// Token: 0x06005930 RID: 22832 RVA: 0x002AD61C File Offset: 0x002AB81C
		private void ProvisionFieldsAndContentTypes(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			Guid contentTypes = FeatureIds.ContentTypes;
			Guid fields = FeatureIds.Fields;
			bool flag = this.m_featdef.Id.Equals(contentTypes) || this.m_featdef.Id.Equals(fields);
			SqlSession sqlSession = site.SqlSession;
			StringDictionary stringDictionary = new StringDictionary();
			List<SPContentTypeId> list = new List<SPContentTypeId>();
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				foreach (object obj in ((IEnumerable)this))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					if ((spelementDefinition is SPFieldElement || spelementDefinition is SPContentTypeElement) && (!(spelementDefinition is SPFieldElement) || !flag || (spelementDefinition as SPFieldElement).DelayActivateTemplateBinding.Contains(SPFeatureActivationContext.Current.WebTemplate) || !SPFeatureActivationContext.Current.DelayActivateCTypesFeature))
					{
						if (spelementDefinition is SPContentTypeElement)
						{
							if (flag && !(spelementDefinition as SPContentTypeElement).DelayActivateTemplateBinding.Contains(SPFeatureActivationContext.Current.WebTemplate) && SPFeatureActivationContext.Current.DelayActivateCTypesFeature)
							{
								continue;
							}
							string name = (spelementDefinition as SPContentTypeElement).Name;
							if (stringDictionary.ContainsKey(name))
							{
								ULS.SendTraceTag(2408521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type name: Try to add {0} in the feature {1} multiple times.", new object[]
								{
									name,
									(this.ParentFeatureDefinition == null) ? "" : this.ParentFeatureDefinition.Id.ToString()
								}));
								throw new SPException(SPResource.GetString("DuplicateContentTypeName", new object[] { name }));
							}
							stringDictionary.Add(name, string.Empty);
							list.Add(new SPContentTypeId((spelementDefinition as SPContentTypeElement).ID));
							(spelementDefinition as SPContentTypeElement).BatchedContentTypes = list;
						}
						try
						{
							spelementDefinition.ElementActivated(props, spsqlCommand, null, site, web, fForce);
						}
						catch (SPContentTypeValidationException)
						{
							throw;
						}
						catch (Exception ex)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
							{
								(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
								spelementDefinition.ElementType,
								this.ParentFeatureDefinition.DisplayName,
								this.ParentFeatureDefinition.Id,
								ex.Message
							});
							ULS.SendTraceTag(943208822U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, text);
							props.Feature.HandleProvisioningException(ex, fForce);
						}
					}
				}
				if (!spsqlCommand.IsEmpty())
				{
					spsqlCommand.AppendQuery("cleanup:  EXEC proc_UpdateDiskUsed ");
					spsqlCommand.AppendGuid(site.ID, false);
					spsqlCommand.AppendQuery("\n");
					SqlParameter sqlParameter = new SqlParameter("@ReturnCode", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					sqlParameter.Value = 0;
					spsqlCommand.Parameters.Add(sqlParameter);
					SPContentTypeClass spcontentTypeClass = SPContentTypeClass.Type;
					string text2 = null;
					bool flag2 = false;
					try
					{
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read() && !flag2 && sqlDataReader.HasRows && 2 == sqlDataReader.FieldCount && string.Compare(sqlDataReader.GetName(0), "Class", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(sqlDataReader.GetName(1), "Id", StringComparison.OrdinalIgnoreCase) == 0)
							{
								Type fieldType = sqlDataReader.GetFieldType(0);
								Type fieldType2 = sqlDataReader.GetFieldType(1);
								if (!fieldType.Equals(typeof(byte)) || !fieldType2.Equals(typeof(byte[])))
								{
									break;
								}
								spcontentTypeClass = (SPContentTypeClass)((byte)sqlDataReader[0]);
								if (SPContentTypeClass.Type == spcontentTypeClass)
								{
									text2 = SPUtility.HexStringFromBytes((byte[])sqlDataReader[1]);
								}
								else
								{
									text2 = new Guid((byte[])sqlDataReader[1]).ToString("B");
								}
								flag2 = true;
							}
						}
						int num = (int)sqlParameter.Value;
						if (num != 0)
						{
							if (80 == num && flag2)
							{
								if (fForce)
								{
									ULS.SendTraceTag(1702178924U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0} with Id {1} in feature {2} already exists.", new object[]
									{
										(spcontentTypeClass == SPContentTypeClass.Field) ? "Field" : "Content type",
										text2,
										this.ParentFeatureDefinition.Id.ToString("B")
									});
								}
								else if (spcontentTypeClass == SPContentTypeClass.Field)
								{
									SPUtility.ThrowSPExceptionWithTraceTag(1702178925U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "DuplicateFieldWhenActivatingFeature", new object[]
									{
										text2,
										this.ParentFeatureDefinition.Id.ToString("B")
									});
								}
								else
								{
									SPUtility.ThrowSPExceptionWithTraceTag(1702178926U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "DuplicateContentTypeWhenActivatingFeature", new object[]
									{
										text2,
										this.ParentFeatureDefinition.Id.ToString("B")
									});
								}
							}
							else
							{
								ULS.SendTraceTag(1702178927U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "An unknown failure occurred ({0}) when provisioning a content type or field contained in feature {1}. Operation will continue.", new object[]
								{
									num,
									this.ParentFeatureDefinition.Id.ToString("B")
								});
							}
						}
					}
					catch (Exception)
					{
						if (!fForce)
						{
							throw;
						}
					}
					if (this.m_featdef.HasElementType(typeof(SPFieldElement)))
					{
						if (SPFeatureScope.Site == this.m_featdef.Scope)
						{
							site.RootWeb.Invalidate(SPContentTypeClass.Field);
						}
						else if (SPFeatureScope.Web == this.m_featdef.Scope)
						{
							web.Invalidate(SPContentTypeClass.Field);
						}
						else
						{
							SPUtility.ThrowArgumentExceptionWithTraceTag(947351394U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
						}
					}
					if (this.m_featdef.HasElementType(typeof(SPContentTypeElement)))
					{
						if (SPFeatureScope.Site == this.m_featdef.Scope)
						{
							site.RootWeb.Invalidate(SPContentTypeClass.Type);
						}
						else if (SPFeatureScope.Web == this.m_featdef.Scope)
						{
							web.Invalidate(SPContentTypeClass.Type);
						}
						else
						{
							SPUtility.ThrowArgumentExceptionWithTraceTag(947351395U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
						}
					}
				}
			}
		}

		// Token: 0x06005931 RID: 22833 RVA: 0x002ADD24 File Offset: 0x002ABF24
		private void ProvisionListInstances(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPListInstanceElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943208823U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005932 RID: 22834 RVA: 0x002ADE50 File Offset: 0x002AC050
		private void ProvisionContentTypeAndEventReceiverBindings(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
		{
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				foreach (object obj in ((IEnumerable)this))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					if (!(spelementDefinition is SPContentTypeBindingElement))
					{
						if (!(spelementDefinition is SPEventElement))
						{
							continue;
						}
					}
					try
					{
						spelementDefinition.ElementActivated(props, spsqlCommand, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943208824U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
				if (!spsqlCommand.IsEmpty())
				{
					try
					{
						sqlSession.ExecuteNonQuery(spsqlCommand);
					}
					catch (SqlException ex2)
					{
						if (ex2.Number != 2601 && !fForce)
						{
							throw;
						}
					}
					catch (Exception)
					{
						if (!fForce)
						{
							throw;
						}
					}
				}
			}
		}

		// Token: 0x06005933 RID: 22835 RVA: 0x002AE038 File Offset: 0x002AC238
		private void ProvisionModules(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			Dictionary<string, Guid> dictionary = null;
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPModuleElement)
				{
					try
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, Guid>();
						}
						this.PerformListIdFixupOnElement(site, web, dictionary, spelementDefinition);
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
						spelementDefinition.XmlDefinitionWithListIds = null;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943208825U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005934 RID: 22836 RVA: 0x002AE184 File Offset: 0x002AC384
		private void ProvisionUserCustomAction(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPCustomActionElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(963262831U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005935 RID: 22837 RVA: 0x002AE2B0 File Offset: 0x002AC4B0
		private void ProvisionDocumentConverters(SPFeaturePropertyCollection props, SPWebApplication webapp, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPDocumentConverterElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, webapp, null, null, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943208826U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005936 RID: 22838 RVA: 0x002AE3DC File Offset: 0x002AC5DC
		private void ProvisionWorkflowAssociation(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
		{
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPWorkflowAssociationElement)
				{
					try
					{
						web.InvalidateWorkflowTemplates();
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(963993953U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005937 RID: 22839 RVA: 0x002AE508 File Offset: 0x002AC708
		private void ProvisionPropertyBag(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			Dictionary<string, Guid> dictionary = null;
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPPropertyBagElement)
				{
					try
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, Guid>();
						}
						this.PerformListIdFixupOnElement(site, web, dictionary, spelementDefinition);
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
						spelementDefinition.XmlDefinitionWithListIds = null;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1630826855U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005938 RID: 22840 RVA: 0x002AE654 File Offset: 0x002AC854
		private void ProvisionWorkflowActions(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPWorkflowActionsElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1731225463U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x06005939 RID: 22841 RVA: 0x002AE780 File Offset: 0x002AC980
		private void ProvisionWorkflowActions4(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPWorkflowActions4Element)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(86114U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x0600593A RID: 22842 RVA: 0x002AE8AC File Offset: 0x002ACAAC
		private void ProvisionWebTemplate(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
		{
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPWebTemplateElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1668167023U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x0600593B RID: 22843 RVA: 0x002AE9D4 File Offset: 0x002ACBD4
		private void ProvisionClientWebParts(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPClientWebPartElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(83466U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x0600593C RID: 22844 RVA: 0x002AEB00 File Offset: 0x002ACD00
		private void ProvisionBdcModel(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
		{
			if (SPFeatureActivateFlags.Move == activateFlags)
			{
				return;
			}
			foreach (object obj in ((IEnumerable)this))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPBdcModelElement)
				{
					try
					{
						spelementDefinition.ElementActivated(props, null, null, site, web, fForce);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(860311U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
						{
							(spelementDefinition.Id != null) ? (" '" + spelementDefinition.Id + "'") : null,
							spelementDefinition.ElementType,
							this.ParentFeatureDefinition.DisplayName,
							this.ParentFeatureDefinition.Id,
							ex.Message
						}) });
						props.Feature.HandleProvisioningException(ex, fForce);
					}
				}
			}
		}

		// Token: 0x0600593D RID: 22845 RVA: 0x002AEC2C File Offset: 0x002ACE2C
		internal void PerformListIdFixupOnElement(SPSite site, SPWeb web, Dictionary<string, Guid> listIdDict, SPElementDefinition elem)
		{
			XmlNode xmlNode = ((elem is SPModuleElement) ? elem.XmlDefinitionWithResourceTokens : elem.XmlDefinition);
			string outerXml = xmlNode.OuterXml;
			if (elem.XmlDefinitionWithListIds == null && SPUtility.PerformListIdFixup(site, web, listIdDict, ref outerXml))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				elem.XmlDefinitionWithListIds = xmlDocument.DocumentElement;
			}
		}

		// Token: 0x0600593E RID: 22846 RVA: 0x002AECB8 File Offset: 0x002ACEB8
		private void UnprovisionDocumentConverters(SPWebApplication webapp, bool fForce)
		{
			for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
			{
				SPDocumentConverterElement spdocumentConverterElement = this.m_lstelemdef[i] as SPDocumentConverterElement;
				if (spdocumentConverterElement != null)
				{
					spdocumentConverterElement.ElementDeactivating(null, webapp, null, null, fForce);
				}
			}
		}

		// Token: 0x0600593F RID: 22847 RVA: 0x002AED00 File Offset: 0x002ACF00
		private void UnprovisionEventReceiverBindings(SPSite site, SPWeb web, bool fForce)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
				{
					SPEventElement speventElement = this.m_lstelemdef[i] as SPEventElement;
					if (speventElement != null)
					{
						speventElement.ElementDeactivating(spsqlCommand, null, site, web, fForce);
					}
				}
				this.ExecuteElementQueryIfNeeded(((site != null) ? site : web.Site).SqlSession, spsqlCommand, "EventReceiver", ((web != null) ? web : site.RootWeb).Url, fForce);
			}
		}

		// Token: 0x06005940 RID: 22848 RVA: 0x002AED98 File Offset: 0x002ACF98
		private void UnprovisionWorkflowElements(SPSite site, bool fForce)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
				{
					SPWorkflowElement spworkflowElement = this.m_lstelemdef[i] as SPWorkflowElement;
					if (spworkflowElement != null)
					{
						spworkflowElement.ElementDeactivating(spsqlCommand, null, site, null, fForce);
					}
				}
				this.ExecuteElementQueryIfNeeded(site.SqlSession, spsqlCommand, "Workflow", site.Url, fForce);
			}
		}

		// Token: 0x06005941 RID: 22849 RVA: 0x002AEE18 File Offset: 0x002AD018
		private void UnprovisionContentTypes(SPSite site, SPWeb web, bool fForce)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
				{
					SPContentTypeElement spcontentTypeElement = this.m_lstelemdef[i] as SPContentTypeElement;
					if (spcontentTypeElement != null)
					{
						try
						{
							spcontentTypeElement.ElementDeactivating(spsqlCommand, null, site, web, fForce);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(946303074U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("FailedDeactivationForCTElement", new object[]
							{
								"ContentType",
								(spcontentTypeElement.Id != null) ? (" '" + spcontentTypeElement.Id + "'") : null,
								this.ParentFeatureDefinition.DisplayName,
								this.ParentFeatureDefinition.Id,
								ex.ToString()
							}) });
							if (!fForce)
							{
								throw;
							}
						}
					}
				}
				this.ExecuteElementQueryIfNeeded(site.SqlSession, spsqlCommand, "ContentType", site.Url, fForce);
			}
		}

		// Token: 0x06005942 RID: 22850 RVA: 0x002AEF4C File Offset: 0x002AD14C
		private void UnprovisionFields(SPSite site, SPWeb web, bool fForce)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
				{
					SPFieldElement spfieldElement = this.m_lstelemdef[i] as SPFieldElement;
					if (spfieldElement != null)
					{
						try
						{
							spfieldElement.ElementDeactivating(spsqlCommand, null, site, web, fForce);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(946303075U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("FailedDeactivationForCTElement", new object[]
							{
								"Field",
								(spfieldElement.Id != null) ? (" '" + spfieldElement.Id + "'") : null,
								this.ParentFeatureDefinition.DisplayName,
								this.ParentFeatureDefinition.Id,
								ex.ToString()
							}) });
							if (!fForce)
							{
								throw;
							}
						}
					}
				}
				this.ExecuteElementQueryIfNeeded(site.SqlSession, spsqlCommand, "Field", site.Url, fForce);
			}
		}

		// Token: 0x06005943 RID: 22851 RVA: 0x002AF080 File Offset: 0x002AD280
		private void UnprovisionPropertyBagElements(SPSite site, bool fForce)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
				{
					SPPropertyBagElement sppropertyBagElement = this.m_lstelemdef[i] as SPPropertyBagElement;
					if (sppropertyBagElement != null)
					{
						sppropertyBagElement.ElementDeactivating(spsqlCommand, null, site, null, fForce);
					}
				}
				this.ExecuteElementQueryIfNeeded(site.SqlSession, spsqlCommand, "PropertyBag", site.Url, fForce);
			}
		}

		// Token: 0x06005944 RID: 22852 RVA: 0x002AF100 File Offset: 0x002AD300
		private void UnprovisionWorkflowActionsElements()
		{
		}

		// Token: 0x06005945 RID: 22853 RVA: 0x002AF102 File Offset: 0x002AD302
		private void UnprovisionWorkflowActions4Elements()
		{
		}

		// Token: 0x06005946 RID: 22854 RVA: 0x002AF104 File Offset: 0x002AD304
		private void UnprovisionBdcModelElements(SPSite site, SPWeb web, bool fForce)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				for (int i = this.m_lstelemdef.Count - 1; i >= 0; i--)
				{
					SPBdcModelElement spbdcModelElement = this.m_lstelemdef[i] as SPBdcModelElement;
					if (spbdcModelElement != null)
					{
						try
						{
							spbdcModelElement.ElementDeactivating(spsqlCommand, null, site, web, fForce);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(860312U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("FailedDeactivationForBdcModelElement", new object[]
							{
								(spbdcModelElement.Id != null) ? (" '" + spbdcModelElement.Id + "'") : null,
								this.ParentFeatureDefinition.DisplayName,
								this.ParentFeatureDefinition.Id,
								ex.ToString()
							}) });
							if (!fForce)
							{
								throw;
							}
						}
					}
				}
				this.ExecuteElementQueryIfNeeded(site.SqlSession, spsqlCommand, "BdcModel", site.Url, fForce);
			}
		}

		// Token: 0x06005947 RID: 22855 RVA: 0x002AF230 File Offset: 0x002AD430
		private void InvalidateElementDefinitions(CultureInfo culture)
		{
			for (int i = 0; i < this.m_lstelemdef.Count; i++)
			{
				SPElementDefinition spelementDefinition = this.m_lstelemdef[i];
				this.m_featdef.SPFeatureDefinitionContext.Invalidate(this.m_featdef, spelementDefinition.ElementManifest.FeatureRelativePath, culture);
			}
		}

		// Token: 0x06005948 RID: 22856 RVA: 0x002AF284 File Offset: 0x002AD484
		private void ExecuteElementQueryIfNeeded(SqlSession sqlsess, SPSqlCommand sqlcmd, string sElementType, string urlScope, bool fForce)
		{
			if (sqlcmd != null && !sqlcmd.IsEmpty())
			{
				try
				{
					sqlsess.ExecuteNonQuery(sqlcmd);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303076U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("FailedSqlQueryForElementDeactivation", new object[]
					{
						sElementType,
						this.m_featdef.DisplayName,
						this.m_featdef.Id,
						urlScope,
						ex.ToString()
					}) });
					if (!fForce)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0400362D RID: 13869
		private SPFeatureDefinition m_featdef;

		// Token: 0x0400362E RID: 13870
		private List<SPElementDefinition> m_lstelemdef;

		// Token: 0x0400362F RID: 13871
		private CultureInfo m_ci;
	}
}
