using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200301D RID: 12317
	internal class SPUserCodeWebPartDeserializer : BinaryWebPartDeserializer
	{
		// Token: 0x0601DD14 RID: 122132 RVA: 0x00A4DD60 File Offset: 0x00A4BF60
		internal SPUserCodeWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, Guid webPartTypeID, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, bool? safeAgainstScript, Type type, SPWeb spWeb, WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags)
			: base(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, type, spWeb, applyToControl, binaryWebPartDeserializerFlags, null, null)
		{
			this.m_webPartTypeID = webPartTypeID;
			this.m_assemblyFullName = assemblyFullName;
			this.m_typeFullName = typeFullName;
			this.m_solutionId = solutionId;
			this.m_solutionHash = solutionHash;
			this.m_solutionValidatorsHash = solutionValidatorsHash;
			this.m_solutionValidationErrorUrl = solutionValidationErrorUrl;
			this.m_solutionValidationErrorMessage = solutionValidationErrorMessage;
			this.m_allUserProperties = sharedData;
			this.m_perUserProperties = userData;
			this.m_links = links;
			this.m_safeAgainstScript = safeAgainstScript;
		}

		// Token: 0x0601DD15 RID: 122133 RVA: 0x00A4DDF0 File Offset: 0x00A4BFF0
		internal SPUserCodeWebPartDeserializer(SPWebPartManager webPartManager, SPSerializationBinderBase serializationBinder, XmlNamespaceManager xmlnsManager, Guid webPartTypeID, string assemblyFullName, string typeFullName, Guid solutionId, string solutionHash, string solutionValidatorsHash, string solutionValidationErrorUrl, string solutionValidationErrorMessage, byte[] userData, byte[] sharedData, string webPartIdProperty, string[] links, bool? safeAgainstScript, SPWeb spWeb, WebPart applyToControl, BinaryWebPartDeserializerFlag binaryWebPartDeserializerFlags)
			: base(webPartManager, serializationBinder, xmlnsManager, userData, sharedData, webPartIdProperty, links, typeof(SPUserCodeWebPart), spWeb, applyToControl, binaryWebPartDeserializerFlags, null, null)
		{
			this.m_webPartTypeID = webPartTypeID;
			this.m_assemblyFullName = assemblyFullName;
			this.m_typeFullName = typeFullName;
			this.m_solutionId = solutionId;
			this.m_solutionHash = solutionHash;
			this.m_solutionValidatorsHash = solutionValidatorsHash;
			this.m_solutionValidationErrorUrl = solutionValidationErrorUrl;
			this.m_solutionValidationErrorMessage = solutionValidationErrorMessage;
			this.m_allUserProperties = sharedData;
			this.m_perUserProperties = userData;
			this.m_links = links;
			this.m_safeAgainstScript = safeAgainstScript;
		}

		// Token: 0x0601DD16 RID: 122134 RVA: 0x00A4DE88 File Offset: 0x00A4C088
		internal override WebPart Deserialize()
		{
			WebPart webPart = base.Deserialize();
			if (webPart is SPUserCodeWebPart)
			{
				bool links = this.m_links != null;
				SPUserCodeWebPart spuserCodeWebPart = webPart as SPUserCodeWebPart;
				spuserCodeWebPart.SetAssemblyFullName(this.m_assemblyFullName);
				spuserCodeWebPart.SetTypeFullName(this.m_typeFullName);
				spuserCodeWebPart.SetWebPartData(this.m_webPartTypeID, this.m_solutionId, this.m_solutionHash, this.m_solutionValidatorsHash, this.m_solutionValidationErrorUrl, this.m_solutionValidationErrorMessage, this.m_allUserProperties, this.m_perUserProperties, links);
				if (this.m_safeAgainstScript != null || (this.m_safeAgainstScript == null && base.AttachedProperties != null && base.AttachedProperties.Get(spuserCodeWebPart, "SafeAgainstScript") == null))
				{
					SPAttachedProperty spattachedProperty = new SPAttachedProperty(this.m_safeAgainstScript != null && this.m_safeAgainstScript.Value, true, PersonalizationScope.Shared);
					if (base.AttachedProperties != null)
					{
						base.AttachedProperties.Set(spuserCodeWebPart, "SafeAgainstScript", spattachedProperty);
					}
				}
			}
			return webPart;
		}

		// Token: 0x0601DD17 RID: 122135 RVA: 0x00A4DF84 File Offset: 0x00A4C184
		protected override void ApplyPersonalizedProperty(Control control, SPPersonalizablePropertyEntry propertyEntry, PersonalizationScope scope, string name, object value)
		{
			SPUserCodeWebPart spuserCodeWebPart = control as SPUserCodeWebPart;
			if (propertyEntry == null && spuserCodeWebPart != null)
			{
				SPUserCodePropertyEntry.SetValue(spuserCodeWebPart, scope, name, value);
				return;
			}
			base.ApplyPersonalizedProperty(control, propertyEntry, scope, name, value);
		}

		// Token: 0x0601DD18 RID: 122136 RVA: 0x00A4DFB7 File Offset: 0x00A4C1B7
		protected override Dictionary<string, SPPersonalizablePropertyEntry> GetPersonalizableProperties()
		{
			return SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(WebPart));
		}

		// Token: 0x0601DD19 RID: 122137 RVA: 0x00A4DFC8 File Offset: 0x00A4C1C8
		protected override Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
		{
			return SPWebPartReflectionHelper.GetNonPersonalizableProperties(typeof(WebPart));
		}

		// Token: 0x0601DD1A RID: 122138 RVA: 0x00A4DFDC File Offset: 0x00A4C1DC
		protected override object UpdateLinks(object value)
		{
			if (value is Pair)
			{
				Pair pair = value as Pair;
				string text = SPUserCodePropertyPersistence.GetPopertyValueFromPersisted(pair);
				text = base.UpdateLinks(text) as string;
				value = SPUserCodePropertyPersistence.ConvertToPersisted(pair, text);
			}
			else
			{
				value = base.UpdateLinks(value);
			}
			return value;
		}

		// Token: 0x04018F91 RID: 102289
		private Guid m_webPartTypeID;

		// Token: 0x04018F92 RID: 102290
		private string m_assemblyFullName;

		// Token: 0x04018F93 RID: 102291
		private string m_typeFullName;

		// Token: 0x04018F94 RID: 102292
		private Guid m_solutionId;

		// Token: 0x04018F95 RID: 102293
		private string m_solutionHash;

		// Token: 0x04018F96 RID: 102294
		private string m_solutionValidatorsHash;

		// Token: 0x04018F97 RID: 102295
		private string m_solutionValidationErrorUrl;

		// Token: 0x04018F98 RID: 102296
		private string m_solutionValidationErrorMessage;

		// Token: 0x04018F99 RID: 102297
		private byte[] m_allUserProperties;

		// Token: 0x04018F9A RID: 102298
		private byte[] m_perUserProperties;

		// Token: 0x04018F9B RID: 102299
		private string[] m_links;

		// Token: 0x04018F9C RID: 102300
		private bool? m_safeAgainstScript;
	}
}
