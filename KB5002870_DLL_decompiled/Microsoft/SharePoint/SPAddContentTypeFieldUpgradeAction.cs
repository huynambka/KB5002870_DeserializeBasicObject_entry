using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPAddContentTypeFieldUpgradeAction : SPFeatureUpgradeAction
{
	internal const string m_tagAddContentTypeField = "AddContentTypeField";

	internal const string m_attrContentTypeId = "ContentTypeId";

	internal const string m_attrFieldId = "FieldId";

	internal const string m_attrPushDown = "PushDown";

	private SPContentTypeId m_contentTypeId;

	private Guid m_fieldId;

	private bool? m_pushDown;

	internal static string RootTag => "AddContentTypeField";

	internal bool PushDown
	{
		get
		{
			if (!m_pushDown.HasValue)
			{
				m_pushDown = SPUtility.XmlIsAttrTrue(base.XmlDefinition, "PushDown");
			}
			return m_pushDown.Value;
		}
	}

	internal SPContentTypeId GetContentTypeId()
	{
		string text = string.Empty;
		try
		{
			if (SPContentTypeId.Root == m_contentTypeId)
			{
				text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ContentTypeId");
				m_contentTypeId = new SPContentTypeId(text);
			}
		}
		catch (Exception innerEx)
		{
			throw new SPException(SPResource.GetString("InvalidContentTypeId", text), innerEx);
		}
		return m_contentTypeId;
	}

	internal Guid GetFieldId()
	{
		string text = string.Empty;
		try
		{
			if (m_fieldId.Equals(Guid.Empty))
			{
				text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "FieldId");
				if (string.IsNullOrEmpty(text))
				{
					throw new SPException(SPResource.GetString("InvalidFieldId", text));
				}
				m_fieldId = new Guid(text);
				if (m_fieldId.Equals(Guid.Empty))
				{
					throw new SPException(SPResource.GetString("InvalidFieldId", text));
				}
			}
		}
		catch (Exception innerEx)
		{
			throw new SPException(SPResource.GetString("InvalidFieldId", text), innerEx);
		}
		return m_fieldId;
	}

	internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		SPWeb sPWeb = ((web == null) ? site.RootWeb : web);
		Guid fieldId = GetFieldId();
		SPField fieldById = sPWeb.AvailableFields.GetFieldById(fieldId, bThrowException: false);
		if (fieldById == null)
		{
			SPFeatureDefinition definition = props.Feature.Definition;
			ULS.SendTraceTag(3458000u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing field upgrading '{0}'.  Attempting to reprovision from feature XML: FieldID='{1}' Web='{2}'[{3}]", definition.DisplayName, fieldId.ToString("B"), sPWeb.ServerRelativeUrl, sPWeb.UICulture.ToString());
			foreach (SPElementDefinition item2 in (IEnumerable)definition.GetElementDefinitions(sPWeb.UICulture))
			{
				if (item2 is SPFieldElement { Id: var id } sPFieldElement && string.Equals(id, fieldId.ToString(), StringComparison.Ordinal))
				{
					sPFieldElement.ElementActivated(null, null, null, site, null, fForce: false);
					sPWeb.Invalidate(SPContentTypeClass.Field);
					fieldById = sPWeb.AvailableFields.GetFieldById(fieldId, bThrowException: false);
					break;
				}
			}
		}
		if (fieldById == null)
		{
			ULS.SendTraceTag(3458001u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing field.  FAILEd to reprovision from feature XML: FieldID='{0}' Web='{1}'[{2}]", fieldId.ToString("B"), sPWeb.ServerRelativeUrl, sPWeb.UICulture.ToString());
			throw new SPFeatureUpgradeInformativeWarningException(SPResource.GetString("FieldIdNotFound", fieldId.ToString("B")));
		}
		SPContentTypeId contentTypeId = GetContentTypeId();
		SPContentType sPContentType = sPWeb.ContentTypes[contentTypeId];
		if (sPContentType == null)
		{
			SPFeatureDefinition definition2 = props.Feature.Definition;
			ULS.SendTraceTag(3458002u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing content type upgrading '{0}'.  Attempting to reprovision from feature XML: CTypeId='{1}' Web='{2}'[{3}]", definition2.DisplayName, contentTypeId.ToString(), sPWeb.ServerRelativeUrl, sPWeb.UICulture.ToString());
			foreach (SPElementDefinition item3 in (IEnumerable)definition2.GetElementDefinitions(sPWeb.UICulture))
			{
				if (item3 is SPContentTypeElement { ID: var iD } sPContentTypeElement && string.Equals(iD, contentTypeId.ToString(), StringComparison.Ordinal))
				{
					sPContentTypeElement.ElementActivated(null, null, null, site, null, fForce: false);
					sPWeb.Invalidate(SPContentTypeClass.Type);
					sPContentType = sPWeb.ContentTypes[contentTypeId];
					break;
				}
			}
		}
		if (sPContentType == null)
		{
			ULS.SendTraceTag(3458003u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing content type.  FAILEd to reprovision from feature XML: CTypeId='{0}' Web='{1}'[{2}]", contentTypeId.ToString(), sPWeb.ServerRelativeUrl, sPWeb.UICulture.ToString());
			throw new SPFeatureUpgradeInformativeWarningException(SPResource.GetString("ContentTypeIdNotFound", contentTypeId.ToString()));
		}
		if (PushDown || (!sPContentType.FieldLinks.Exists(fieldId, out var fldFound) && !sPContentType.FieldLinks.Exists(fieldById.InternalName, out fldFound)))
		{
			IList<Exception> list = new List<Exception>();
			try
			{
				sPContentType.FieldLinks.Delete(fieldId);
				sPContentType.Update(PushDown, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false, list);
			}
			catch (Exception item)
			{
				list.Add(item);
			}
			sPContentType.Upgrading = PushDown;
			try
			{
				SPFieldLink fieldLink = new SPFieldLink(fieldById);
				sPContentType.FieldLinks.Add(fieldLink);
				sPContentType.Update(PushDown, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false, list);
				foreach (Exception item4 in list)
				{
					props.Feature.HandleUpgradeException(item4, continueUpgrade: true, markAsUpgraded: false, fForce);
				}
				return;
			}
			finally
			{
				sPContentType.Upgrading = false;
			}
		}
		if (!PushDown && !sPContentType.FieldLinks.Exists(fieldId, out fldFound) && sPContentType.FieldLinks.Exists(fieldById.InternalName, out fldFound))
		{
			throw new SPException(SPResource.GetString("DuplicateName", fieldById.InternalName));
		}
	}

	internal override void Validate()
	{
		GetContentTypeId();
		GetFieldId();
	}
}
