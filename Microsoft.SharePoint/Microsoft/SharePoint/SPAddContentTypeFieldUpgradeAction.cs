using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001252 RID: 4690
	internal sealed class SPAddContentTypeFieldUpgradeAction : SPFeatureUpgradeAction
	{
		// Token: 0x170037A1 RID: 14241
		// (get) Token: 0x0600BA10 RID: 47632 RVA: 0x004B9501 File Offset: 0x004B7701
		internal static string RootTag
		{
			get
			{
				return "AddContentTypeField";
			}
		}

		// Token: 0x0600BA11 RID: 47633 RVA: 0x004B9508 File Offset: 0x004B7708
		internal SPContentTypeId GetContentTypeId()
		{
			string text = string.Empty;
			try
			{
				if (SPContentTypeId.Root == this.m_contentTypeId)
				{
					text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "ContentTypeId");
					this.m_contentTypeId = new SPContentTypeId(text);
				}
			}
			catch (Exception ex)
			{
				throw new SPException(SPResource.GetString("InvalidContentTypeId", new object[] { text }), ex);
			}
			return this.m_contentTypeId;
		}

		// Token: 0x0600BA12 RID: 47634 RVA: 0x004B9580 File Offset: 0x004B7780
		internal Guid GetFieldId()
		{
			string text = string.Empty;
			try
			{
				if (this.m_fieldId.Equals(Guid.Empty))
				{
					text = SPUtility.XmlGetAttrVal(base.XmlDefinition, "FieldId");
					if (string.IsNullOrEmpty(text))
					{
						throw new SPException(SPResource.GetString("InvalidFieldId", new object[] { text }));
					}
					this.m_fieldId = new Guid(text);
					if (this.m_fieldId.Equals(Guid.Empty))
					{
						throw new SPException(SPResource.GetString("InvalidFieldId", new object[] { text }));
					}
				}
			}
			catch (Exception ex)
			{
				throw new SPException(SPResource.GetString("InvalidFieldId", new object[] { text }), ex);
			}
			return this.m_fieldId;
		}

		// Token: 0x170037A2 RID: 14242
		// (get) Token: 0x0600BA13 RID: 47635 RVA: 0x004B9650 File Offset: 0x004B7850
		internal bool PushDown
		{
			get
			{
				if (this.m_pushDown == null)
				{
					this.m_pushDown = new bool?(SPUtility.XmlIsAttrTrue(base.XmlDefinition, "PushDown"));
				}
				return this.m_pushDown.Value;
			}
		}

		// Token: 0x0600BA14 RID: 47636 RVA: 0x004B9688 File Offset: 0x004B7888
		internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			SPWeb spweb = ((web == null) ? site.RootWeb : web);
			Guid fieldId = this.GetFieldId();
			SPField spfield = spweb.AvailableFields.GetFieldById(fieldId, false);
			if (spfield == null)
			{
				SPFeatureDefinition definition = props.Feature.Definition;
				ULS.SendTraceTag(3458000U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing field upgrading '{0}'.  Attempting to reprovision from feature XML: FieldID='{1}' Web='{2}'[{3}]", new object[]
				{
					definition.DisplayName,
					fieldId.ToString("B"),
					spweb.ServerRelativeUrl,
					spweb.UICulture.ToString()
				});
				foreach (object obj in ((IEnumerable)definition.GetElementDefinitions(spweb.UICulture)))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					SPFieldElement spfieldElement = spelementDefinition as SPFieldElement;
					if (spfieldElement != null)
					{
						string id = spfieldElement.Id;
						if (string.Equals(id, fieldId.ToString(), StringComparison.Ordinal))
						{
							spfieldElement.ElementActivated(null, null, null, site, null, false);
							spweb.Invalidate(SPContentTypeClass.Field);
							spfield = spweb.AvailableFields.GetFieldById(fieldId, false);
							break;
						}
					}
				}
			}
			if (spfield == null)
			{
				ULS.SendTraceTag(3458001U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing field.  FAILEd to reprovision from feature XML: FieldID='{0}' Web='{1}'[{2}]", new object[]
				{
					fieldId.ToString("B"),
					spweb.ServerRelativeUrl,
					spweb.UICulture.ToString()
				});
				throw new SPFeatureUpgradeInformativeWarningException(SPResource.GetString("FieldIdNotFound", new object[] { fieldId.ToString("B") }));
			}
			SPContentTypeId contentTypeId = this.GetContentTypeId();
			SPContentType spcontentType = spweb.ContentTypes[contentTypeId];
			if (spcontentType == null)
			{
				SPFeatureDefinition definition2 = props.Feature.Definition;
				ULS.SendTraceTag(3458002U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing content type upgrading '{0}'.  Attempting to reprovision from feature XML: CTypeId='{1}' Web='{2}'[{3}]", new object[]
				{
					definition2.DisplayName,
					contentTypeId.ToString(),
					spweb.ServerRelativeUrl,
					spweb.UICulture.ToString()
				});
				foreach (object obj2 in ((IEnumerable)definition2.GetElementDefinitions(spweb.UICulture)))
				{
					SPElementDefinition spelementDefinition2 = (SPElementDefinition)obj2;
					SPContentTypeElement spcontentTypeElement = spelementDefinition2 as SPContentTypeElement;
					if (spcontentTypeElement != null)
					{
						string id2 = spcontentTypeElement.ID;
						if (string.Equals(id2, contentTypeId.ToString(), StringComparison.Ordinal))
						{
							spcontentTypeElement.ElementActivated(null, null, null, site, null, false);
							spweb.Invalidate(SPContentTypeClass.Type);
							spcontentType = spweb.ContentTypes[contentTypeId];
							break;
						}
					}
				}
			}
			if (spcontentType == null)
			{
				ULS.SendTraceTag(3458003U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPAddContentTypeFieldUpgradeAction.Upgrading(...). Unexpected missing content type.  FAILEd to reprovision from feature XML: CTypeId='{0}' Web='{1}'[{2}]", new object[]
				{
					contentTypeId.ToString(),
					spweb.ServerRelativeUrl,
					spweb.UICulture.ToString()
				});
				throw new SPFeatureUpgradeInformativeWarningException(SPResource.GetString("ContentTypeIdNotFound", new object[] { contentTypeId.ToString() }));
			}
			SPFieldLink spfieldLink;
			if (this.PushDown || (!spcontentType.FieldLinks.Exists(fieldId, out spfieldLink) && !spcontentType.FieldLinks.Exists(spfield.InternalName, out spfieldLink)))
			{
				IList<Exception> list = new List<Exception>();
				try
				{
					spcontentType.FieldLinks.Delete(fieldId);
					spcontentType.Update(this.PushDown, true, false, list);
				}
				catch (Exception ex)
				{
					list.Add(ex);
				}
				spcontentType.Upgrading = this.PushDown;
				try
				{
					SPFieldLink spfieldLink2 = new SPFieldLink(spfield);
					spcontentType.FieldLinks.Add(spfieldLink2);
					spcontentType.Update(this.PushDown, true, false, list);
					foreach (Exception ex2 in list)
					{
						props.Feature.HandleUpgradeException(ex2, true, false, fForce);
					}
					return;
				}
				finally
				{
					spcontentType.Upgrading = false;
				}
			}
			if (!this.PushDown && !spcontentType.FieldLinks.Exists(fieldId, out spfieldLink) && spcontentType.FieldLinks.Exists(spfield.InternalName, out spfieldLink))
			{
				throw new SPException(SPResource.GetString("DuplicateName", new object[] { spfield.InternalName }));
			}
		}

		// Token: 0x0600BA15 RID: 47637 RVA: 0x004B9B30 File Offset: 0x004B7D30
		internal override void Validate()
		{
			this.GetContentTypeId();
			this.GetFieldId();
		}

		// Token: 0x04006DBF RID: 28095
		internal const string m_tagAddContentTypeField = "AddContentTypeField";

		// Token: 0x04006DC0 RID: 28096
		internal const string m_attrContentTypeId = "ContentTypeId";

		// Token: 0x04006DC1 RID: 28097
		internal const string m_attrFieldId = "FieldId";

		// Token: 0x04006DC2 RID: 28098
		internal const string m_attrPushDown = "PushDown";

		// Token: 0x04006DC3 RID: 28099
		private SPContentTypeId m_contentTypeId;

		// Token: 0x04006DC4 RID: 28100
		private Guid m_fieldId;

		// Token: 0x04006DC5 RID: 28101
		private bool? m_pushDown;
	}
}
