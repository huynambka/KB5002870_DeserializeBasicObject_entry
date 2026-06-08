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

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPElementDefinitionCollection : IEnumerable
{
	private SPFeatureDefinition m_featdef;

	private List<SPElementDefinition> m_lstelemdef;

	private CultureInfo m_ci;

	public int Count => m_lstelemdef.Count;

	public SPFeatureDefinition ParentFeatureDefinition => m_featdef;

	internal IList AsList => m_lstelemdef;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_lstelemdef.GetEnumerator();
	}

	internal SPElementDefinitionCollection(SPFeatureDefinition featdef, CultureInfo ci)
	{
		m_featdef = featdef;
		m_lstelemdef = new List<SPElementDefinition>();
		m_ci = ci;
	}

	internal SPElementDefinition AddFromXml(XmlNode xnElementDefinition, XmlNode xnElementDefinitionUnlocalized, SPElementManifest mfst)
	{
		SPElementDefinition sPElementDefinition = SPElementDefinition.CreateAppropriateElementType(xnElementDefinition, xnElementDefinitionUnlocalized, m_featdef, mfst);
		if (sPElementDefinition != null)
		{
			m_lstelemdef.Add(sPElementDefinition);
		}
		return sPElementDefinition;
	}

	internal void ProvisionElements(SPFeaturePropertyCollection props, SPWebApplication webapp, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (m_featdef.HasElementType(typeof(SPFieldElement)) || m_featdef.HasElementType(typeof(SPContentTypeElement)))
		{
			ProvisionFieldsAndContentTypes(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPBdcModelElement)))
		{
			ProvisionBdcModel(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPListInstanceElement)))
		{
			ProvisionListInstances(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPContentTypeBindingElement)) || m_featdef.HasElementType(typeof(SPEventElement)))
		{
			ProvisionContentTypeAndEventReceiverBindings(props, site, web, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPModuleElement)))
		{
			ProvisionModules(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPDocumentConverterElement)))
		{
			ProvisionDocumentConverters(props, webapp, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPCustomActionElement)))
		{
			ProvisionUserCustomAction(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPWorkflowAssociationElement)))
		{
			ProvisionWorkflowAssociation(props, site, web, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPPropertyBagElement)))
		{
			ProvisionPropertyBag(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPWorkflowActionsElement)))
		{
			ProvisionWorkflowActions(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPWorkflowActions4Element)))
		{
			ProvisionWorkflowActions4(props, site, web, activateFlags, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPWebTemplateElement)))
		{
			ProvisionWebTemplate(props, site, web, fForce);
		}
		if (m_featdef.HasElementType(typeof(SPClientWebPartElement)))
		{
			ProvisionClientWebParts(props, site, web, activateFlags, fForce);
		}
	}

	internal void UnprovisionElements(SPFeature feature, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		if (!SPSolutionExporter.ContainsGeneratedBySaveAsTemplateProperty(feature))
		{
			if (m_featdef.HasElementType(typeof(SPListTemplateElement)))
			{
				SPWeb sPWeb = null;
				if (web != null)
				{
					sPWeb = web;
				}
				else if (site != null)
				{
					sPWeb = site.RootWeb;
				}
				sPWeb?.InvalidateListTemplates();
			}
			if (m_featdef.HasElementType(typeof(SPDocumentConverterElement)))
			{
				UnprovisionDocumentConverters(webapp, fForce);
			}
			if (m_featdef.HasElementType(typeof(SPEventElement)))
			{
				UnprovisionEventReceiverBindings(site, web, fForce);
			}
			if (m_featdef.HasElementType(typeof(SPWorkflowElement)))
			{
				UnprovisionWorkflowElements(site, fForce);
				site.RootWeb.InvalidateWorkflowTemplates();
			}
			if (m_featdef.HasElementType(typeof(SPPropertyBagElement)))
			{
				UnprovisionPropertyBagElements(site, fForce);
			}
			if (m_featdef.HasElementType(typeof(SPWorkflowActionsElement)))
			{
				UnprovisionWorkflowActionsElements();
			}
			if (m_featdef.HasElementType(typeof(SPWorkflowActions4Element)))
			{
				UnprovisionWorkflowActions4Elements();
			}
			if (m_featdef.HasElementType(typeof(SPContentTypeElement)))
			{
				UnprovisionContentTypes(site, web, fForce);
				if (SPFeatureScope.Site == m_featdef.Scope)
				{
					site.RootWeb.Invalidate(SPContentTypeClass.Type);
				}
				else if (SPFeatureScope.Web == m_featdef.Scope)
				{
					web.Invalidate(SPContentTypeClass.Type);
				}
				else
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(947351353u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
				}
			}
			if (m_featdef.HasElementType(typeof(SPFieldElement)))
			{
				UnprovisionFields(site, web, fForce);
				if (SPFeatureScope.Site == m_featdef.Scope)
				{
					site.RootWeb.Invalidate(SPContentTypeClass.Field);
				}
				else if (SPFeatureScope.Web == m_featdef.Scope)
				{
					web.Invalidate(SPContentTypeClass.Field);
				}
				else
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(947351393u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
				}
			}
			if (m_featdef.HasElementType(typeof(SPBdcModelElement)))
			{
				UnprovisionBdcModelElements(site, web, fForce);
			}
		}
		InvalidateElementDefinitions(CultureInfo.InvariantCulture);
		CultureInfo cultureInfo = m_featdef.GetCultureInfo(web, site, m_featdef.Scope);
		InvalidateElementDefinitions(cultureInfo);
	}

	private void ProvisionFieldsAndContentTypes(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		Guid contentTypes = FeatureIds.ContentTypes;
		Guid fields = FeatureIds.Fields;
		bool flag = m_featdef.Id.Equals(contentTypes) || m_featdef.Id.Equals(fields);
		SqlSession sqlSession = site.SqlSession;
		StringDictionary stringDictionary = new StringDictionary();
		List<SPContentTypeId> list = new List<SPContentTypeId>();
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if ((!(item is SPFieldElement) && !(item is SPContentTypeElement)) || (item is SPFieldElement && flag && !(item as SPFieldElement).DelayActivateTemplateBinding.Contains(SPFeatureActivationContext.Current.WebTemplate) && SPFeatureActivationContext.Current.DelayActivateCTypesFeature))
			{
				continue;
			}
			if (item is SPContentTypeElement)
			{
				if (flag && !(item as SPContentTypeElement).DelayActivateTemplateBinding.Contains(SPFeatureActivationContext.Current.WebTemplate) && SPFeatureActivationContext.Current.DelayActivateCTypesFeature)
				{
					continue;
				}
				string name = (item as SPContentTypeElement).Name;
				if (stringDictionary.ContainsKey(name))
				{
					ULS.SendTraceTag(2408521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Duplicate content type name: Try to add {0} in the feature {1} multiple times.", new object[2]
					{
						name,
						(ParentFeatureDefinition == null) ? "" : ParentFeatureDefinition.Id.ToString()
					}));
					throw new SPException(SPResource.GetString("DuplicateContentTypeName", name));
				}
				stringDictionary.Add(name, string.Empty);
				list.Add(new SPContentTypeId((item as SPContentTypeElement).ID));
				(item as SPContentTypeElement).BatchedContentTypes = list;
			}
			try
			{
				item.ElementActivated(props, sPSqlCommand, null, site, web, fForce);
			}
			catch (SPContentTypeValidationException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				string output = string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex2.Message);
				ULS.SendTraceTag(943208822u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, output);
				props.Feature.HandleProvisioningException(ex2, fForce);
			}
		}
		if (sPSqlCommand.IsEmpty())
		{
			return;
		}
		sPSqlCommand.AppendQuery("cleanup:  EXEC proc_UpdateDiskUsed ");
		sPSqlCommand.AppendGuid(site.ID, bAddComma: false);
		sPSqlCommand.AppendQuery("\n");
		SqlParameter sqlParameter = new SqlParameter("@ReturnCode", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		sqlParameter.Value = 0;
		sPSqlCommand.Parameters.Add(sqlParameter);
		SPContentTypeClass sPContentTypeClass = SPContentTypeClass.Type;
		string text = null;
		int num = 0;
		bool flag2 = false;
		try
		{
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand))
			{
				while (sqlDataReader.Read() && !flag2 && sqlDataReader.HasRows && 2 == sqlDataReader.FieldCount && string.Compare(sqlDataReader.GetName(0), "Class", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(sqlDataReader.GetName(1), "Id", StringComparison.OrdinalIgnoreCase) == 0)
				{
					Type fieldType = sqlDataReader.GetFieldType(0);
					Type fieldType2 = sqlDataReader.GetFieldType(1);
					if (fieldType.Equals(typeof(byte)) && fieldType2.Equals(typeof(byte[])))
					{
						sPContentTypeClass = (SPContentTypeClass)(byte)sqlDataReader[0];
						text = ((SPContentTypeClass.Type != sPContentTypeClass) ? new Guid((byte[])sqlDataReader[1]).ToString("B") : SPUtility.HexStringFromBytes((byte[])sqlDataReader[1]));
						flag2 = true;
						continue;
					}
					break;
				}
			}
			num = (int)sqlParameter.Value;
			if (num != 0)
			{
				if (80 == num && flag2)
				{
					if (fForce)
					{
						ULS.SendTraceTag(1702178924u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0} with Id {1} in feature {2} already exists.", (sPContentTypeClass == SPContentTypeClass.Field) ? "Field" : "Content type", text, ParentFeatureDefinition.Id.ToString("B"));
					}
					else if (sPContentTypeClass == SPContentTypeClass.Field)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(1702178925u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "DuplicateFieldWhenActivatingFeature", text, ParentFeatureDefinition.Id.ToString("B"));
					}
					else
					{
						SPUtility.ThrowSPExceptionWithTraceTag(1702178926u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "DuplicateContentTypeWhenActivatingFeature", text, ParentFeatureDefinition.Id.ToString("B"));
					}
				}
				else
				{
					ULS.SendTraceTag(1702178927u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "An unknown failure occurred ({0}) when provisioning a content type or field contained in feature {1}. Operation will continue.", num, ParentFeatureDefinition.Id.ToString("B"));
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
		if (m_featdef.HasElementType(typeof(SPFieldElement)))
		{
			if (SPFeatureScope.Site == m_featdef.Scope)
			{
				site.RootWeb.Invalidate(SPContentTypeClass.Field);
			}
			else if (SPFeatureScope.Web == m_featdef.Scope)
			{
				web.Invalidate(SPContentTypeClass.Field);
			}
			else
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(947351394u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
			}
		}
		if (m_featdef.HasElementType(typeof(SPContentTypeElement)))
		{
			if (SPFeatureScope.Site == m_featdef.Scope)
			{
				site.RootWeb.Invalidate(SPContentTypeClass.Type);
			}
			else if (SPFeatureScope.Web == m_featdef.Scope)
			{
				web.Invalidate(SPContentTypeClass.Type);
			}
			else
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(947351395u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "scope", typeof(ArgumentException));
			}
		}
	}

	private void ProvisionListInstances(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPListInstanceElement)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208823u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionContentTypeAndEventReceiverBindings(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
	{
		SqlSession sqlSession = site.SqlSession;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPContentTypeBindingElement || item is SPEventElement)
			{
				try
				{
					item.ElementActivated(props, sPSqlCommand, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208824u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
		if (sPSqlCommand.IsEmpty())
		{
			return;
		}
		try
		{
			sqlSession.ExecuteNonQuery(sPSqlCommand);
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

	private void ProvisionModules(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		Dictionary<string, Guid> dictionary = null;
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (!(item is SPModuleElement))
			{
				continue;
			}
			try
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, Guid>();
				}
				PerformListIdFixupOnElement(site, web, dictionary, item);
				item.ElementActivated(props, null, null, site, web, fForce);
				item.XmlDefinitionWithListIds = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943208825u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
				props.Feature.HandleProvisioningException(ex, fForce);
			}
		}
	}

	private void ProvisionUserCustomAction(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPCustomActionElement)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963262831u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionDocumentConverters(SPFeaturePropertyCollection props, SPWebApplication webapp, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPDocumentConverterElement)
			{
				try
				{
					item.ElementActivated(props, null, webapp, null, null, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208826u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionWorkflowAssociation(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
	{
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPWorkflowAssociationElement)
			{
				try
				{
					web.InvalidateWorkflowTemplates();
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(963993953u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionPropertyBag(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		Dictionary<string, Guid> dictionary = null;
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (!(item is SPPropertyBagElement))
			{
				continue;
			}
			try
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, Guid>();
				}
				PerformListIdFixupOnElement(site, web, dictionary, item);
				item.ElementActivated(props, null, null, site, web, fForce);
				item.XmlDefinitionWithListIds = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630826855u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
				props.Feature.HandleProvisioningException(ex, fForce);
			}
		}
	}

	private void ProvisionWorkflowActions(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPWorkflowActionsElement)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1731225463u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionWorkflowActions4(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPWorkflowActions4Element)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(86114u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionWebTemplate(SPFeaturePropertyCollection props, SPSite site, SPWeb web, bool fForce)
	{
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPWebTemplateElement)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1668167023u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionClientWebParts(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPClientWebPartElement)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(83466u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	private void ProvisionBdcModel(SPFeaturePropertyCollection props, SPSite site, SPWeb web, SPFeatureActivateFlags activateFlags, bool fForce)
	{
		if (SPFeatureActivateFlags.Move == activateFlags)
		{
			return;
		}
		foreach (SPElementDefinition item in (IEnumerable)this)
		{
			if (item is SPBdcModelElement)
			{
				try
				{
					item.ElementActivated(props, null, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(860311u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (item.Id != null) ? (" '" + item.Id + "'") : null, item.ElementType, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.Message));
					props.Feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	internal void PerformListIdFixupOnElement(SPSite site, SPWeb web, Dictionary<string, Guid> listIdDict, SPElementDefinition elem)
	{
		XmlNode xmlNode = ((elem is SPModuleElement) ? elem.XmlDefinitionWithResourceTokens : elem.XmlDefinition);
		string xmlContents = xmlNode.OuterXml;
		if (elem.XmlDefinitionWithListIds == null && SPUtility.PerformListIdFixup(site, web, listIdDict, ref xmlContents))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlContents)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			elem.XmlDefinitionWithListIds = xmlDocument.DocumentElement;
		}
	}

	private void UnprovisionDocumentConverters(SPWebApplication webapp, bool fForce)
	{
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPDocumentConverterElement sPDocumentConverterElement)
			{
				sPDocumentConverterElement.ElementDeactivating(null, webapp, null, null, fForce);
			}
		}
	}

	private void UnprovisionEventReceiverBindings(SPSite site, SPWeb web, bool fForce)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPEventElement sPEventElement)
			{
				sPEventElement.ElementDeactivating(sPSqlCommand, null, site, web, fForce);
			}
		}
		ExecuteElementQueryIfNeeded(((site != null) ? site : web.Site).SqlSession, sPSqlCommand, "EventReceiver", ((web != null) ? web : site.RootWeb).Url, fForce);
	}

	private void UnprovisionWorkflowElements(SPSite site, bool fForce)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPWorkflowElement sPWorkflowElement)
			{
				sPWorkflowElement.ElementDeactivating(sPSqlCommand, null, site, null, fForce);
			}
		}
		ExecuteElementQueryIfNeeded(site.SqlSession, sPSqlCommand, "Workflow", site.Url, fForce);
	}

	private void UnprovisionContentTypes(SPSite site, SPWeb web, bool fForce)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPContentTypeElement sPContentTypeElement)
			{
				try
				{
					sPContentTypeElement.ElementDeactivating(sPSqlCommand, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303074u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", SPResource.GetString("FailedDeactivationForCTElement", "ContentType", (sPContentTypeElement.Id != null) ? (" '" + sPContentTypeElement.Id + "'") : null, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.ToString()));
					if (!fForce)
					{
						throw;
					}
				}
			}
		}
		ExecuteElementQueryIfNeeded(site.SqlSession, sPSqlCommand, "ContentType", site.Url, fForce);
	}

	private void UnprovisionFields(SPSite site, SPWeb web, bool fForce)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPFieldElement sPFieldElement)
			{
				try
				{
					sPFieldElement.ElementDeactivating(sPSqlCommand, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303075u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", SPResource.GetString("FailedDeactivationForCTElement", "Field", (sPFieldElement.Id != null) ? (" '" + sPFieldElement.Id + "'") : null, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.ToString()));
					if (!fForce)
					{
						throw;
					}
				}
			}
		}
		ExecuteElementQueryIfNeeded(site.SqlSession, sPSqlCommand, "Field", site.Url, fForce);
	}

	private void UnprovisionPropertyBagElements(SPSite site, bool fForce)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPPropertyBagElement sPPropertyBagElement)
			{
				sPPropertyBagElement.ElementDeactivating(sPSqlCommand, null, site, null, fForce);
			}
		}
		ExecuteElementQueryIfNeeded(site.SqlSession, sPSqlCommand, "PropertyBag", site.Url, fForce);
	}

	private void UnprovisionWorkflowActionsElements()
	{
	}

	private void UnprovisionWorkflowActions4Elements()
	{
	}

	private void UnprovisionBdcModelElements(SPSite site, SPWeb web, bool fForce)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int num = m_lstelemdef.Count - 1; num >= 0; num--)
		{
			if (m_lstelemdef[num] is SPBdcModelElement sPBdcModelElement)
			{
				try
				{
					sPBdcModelElement.ElementDeactivating(sPSqlCommand, null, site, web, fForce);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(860312u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", SPResource.GetString("FailedDeactivationForBdcModelElement", (sPBdcModelElement.Id != null) ? (" '" + sPBdcModelElement.Id + "'") : null, ParentFeatureDefinition.DisplayName, ParentFeatureDefinition.Id, ex.ToString()));
					if (!fForce)
					{
						throw;
					}
				}
			}
		}
		ExecuteElementQueryIfNeeded(site.SqlSession, sPSqlCommand, "BdcModel", site.Url, fForce);
	}

	private void InvalidateElementDefinitions(CultureInfo culture)
	{
		for (int i = 0; i < m_lstelemdef.Count; i++)
		{
			SPElementDefinition sPElementDefinition = m_lstelemdef[i];
			m_featdef.SPFeatureDefinitionContext.Invalidate(m_featdef, sPElementDefinition.ElementManifest.FeatureRelativePath, culture);
		}
	}

	private void ExecuteElementQueryIfNeeded(SqlSession sqlsess, SPSqlCommand sqlcmd, string sElementType, string urlScope, bool fForce)
	{
		if (sqlcmd == null || sqlcmd.IsEmpty())
		{
			return;
		}
		try
		{
			sqlsess.ExecuteNonQuery(sqlcmd);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946303076u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", SPResource.GetString("FailedSqlQueryForElementDeactivation", sElementType, m_featdef.DisplayName, m_featdef.Id, urlScope, ex.ToString()));
			if (!fForce)
			{
				throw;
			}
		}
	}
}
