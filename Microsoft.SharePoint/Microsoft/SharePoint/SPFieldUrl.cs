using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013FD RID: 5117
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldUrl", ServerTypeId = "{B1AE9217-E0B0-4e34-9604-BD2462647EE9}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldUrl : SPField
	{
		// Token: 0x0600CCFC RID: 52476 RVA: 0x0051FE2C File Offset: 0x0051E02C
		public SPFieldUrl(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CCFD RID: 52477 RVA: 0x0051FE36 File Offset: 0x0051E036
		internal SPFieldUrl(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x0600CCFE RID: 52478 RVA: 0x0051FE41 File Offset: 0x0051E041
		public SPFieldUrl(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CCFF RID: 52479 RVA: 0x0051FE4C File Offset: 0x0051E04C
		internal SPFieldUrl(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E0D RID: 15885
		// (get) Token: 0x0600CD00 RID: 52480 RVA: 0x0051FE56 File Offset: 0x0051E056
		public override Type FieldValueType
		{
			get
			{
				return typeof(SPFieldUrlValue);
			}
		}

		// Token: 0x17003E0E RID: 15886
		// (get) Token: 0x0600CD01 RID: 52481 RVA: 0x0051FE64 File Offset: 0x0051E064
		public override object PreviewValueTyped
		{
			get
			{
				return new SPFieldUrlValue
				{
					Description = SPResource.GetString(CultureInfo.CurrentCulture, "LinkFieldPreviewValueLinkDescription", new object[0]),
					Url = SPResource.GetString(CultureInfo.CurrentCulture, "LinkFieldPreviewValueLinkUrl", new object[0])
				};
			}
		}

		// Token: 0x17003E0F RID: 15887
		// (get) Token: 0x0600CD02 RID: 52482 RVA: 0x0051FEB0 File Offset: 0x0051E0B0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new UrlField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E10 RID: 15888
		// (get) Token: 0x0600CD03 RID: 52483 RVA: 0x0051FED0 File Offset: 0x0051E0D0
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileUrlField();
			}
		}

		// Token: 0x17003E11 RID: 15889
		// (get) Token: 0x0600CD04 RID: 52484 RVA: 0x0051FED7 File Offset: 0x0051E0D7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileUrlField();
			}
		}

		// Token: 0x17003E12 RID: 15890
		// (get) Token: 0x0600CD05 RID: 52485 RVA: 0x0051FEE0 File Offset: 0x0051E0E0
		// (set) Token: 0x0600CD06 RID: 52486 RVA: 0x0051FF25 File Offset: 0x0051E125
		[ClientCallable]
		public SPUrlFieldFormatType DisplayFormat
		{
			get
			{
				SPUrlFieldFormatType spurlFieldFormatType = SPUrlFieldFormatType.Hyperlink;
				if (!base.HasExternalDataSource)
				{
					string fieldAttributeValue = base.GetFieldAttributeValue("Format", 16);
					if (!string.IsNullOrEmpty(fieldAttributeValue))
					{
						spurlFieldFormatType = (SPUrlFieldFormatType)Enum.Parse(SPUrlFieldFormatType.Hyperlink.GetType(), fieldAttributeValue);
					}
				}
				return spurlFieldFormatType;
			}
			set
			{
				base.SetFieldAttributeValue("Format", Convert.ToString(value));
			}
		}

		// Token: 0x17003E13 RID: 15891
		// (get) Token: 0x0600CD07 RID: 52487 RVA: 0x0051FF3E File Offset: 0x0051E13E
		public override bool Filterable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E14 RID: 15892
		// (get) Token: 0x0600CD08 RID: 52488 RVA: 0x0051FF44 File Offset: 0x0051E144
		public override object DefaultValueTyped
		{
			get
			{
				if (string.IsNullOrEmpty(this.DefaultValue))
				{
					return null;
				}
				string fieldAttributeValue = base.GetFieldAttributeValue("DefaultURLDesc");
				if (string.IsNullOrEmpty(fieldAttributeValue))
				{
					return new SPFieldUrlValue(this.DefaultValue);
				}
				return new SPFieldUrlValue
				{
					Url = this.DefaultValue,
					Description = base.GetFieldAttributeValue("DefaultURLDesc")
				};
			}
		}

		// Token: 0x0600CD09 RID: 52489 RVA: 0x0051FFA4 File Offset: 0x0051E1A4
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return new SPFieldUrlValue(value);
		}

		// Token: 0x0600CD0A RID: 52490 RVA: 0x0051FFB8 File Offset: 0x0051E1B8
		public override string GetValidatedString(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPFieldUrlValue validatedUrlValue = this.GetValidatedUrlValue(value);
			if (validatedUrlValue != null)
			{
				return validatedUrlValue.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600CD0B RID: 52491 RVA: 0x0051FFE8 File Offset: 0x0051E1E8
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPFieldUrlValue validatedUrlValue = this.GetValidatedUrlValue(value);
			if (validatedUrlValue != null)
			{
				return validatedUrlValue.Url + ", " + validatedUrlValue.Description;
			}
			return string.Empty;
		}

		// Token: 0x0600CD0C RID: 52492 RVA: 0x00520028 File Offset: 0x0051E228
		public override string GetFieldValueAsHtml(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPFieldUrlValue validatedUrlValue = this.GetValidatedUrlValue(value);
			if (validatedUrlValue != null)
			{
				return string.Concat(new string[]
				{
					"<a href=\"",
					SPHttpUtility.HtmlUrlAttributeEncode(validatedUrlValue.Url),
					"\">",
					SPHttpUtility.HtmlEncode(validatedUrlValue.Description),
					"</a>"
				});
			}
			return string.Empty;
		}

		// Token: 0x0600CD0D RID: 52493 RVA: 0x00520090 File Offset: 0x0051E290
		private SPFieldUrlValue GetValidatedUrlValue(object value)
		{
			SPFieldUrlValue spfieldUrlValue;
			if (value is string)
			{
				spfieldUrlValue = new SPFieldUrlValue((string)value);
			}
			else
			{
				if (!(value is SPFieldUrlValue))
				{
					throw new ArgumentNullException();
				}
				spfieldUrlValue = (SPFieldUrlValue)value;
			}
			string text = spfieldUrlValue.Url;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			if (text.StartsWith("\\\\") || text.StartsWith("//"))
			{
				text = "file:" + text;
			}
			if (text.StartsWith("file:"))
			{
				text = text.Replace("\\", "/");
			}
			spfieldUrlValue.Url = text;
			if (!SPUrlUtility.IsProtocolAllowed(text, false) && !text.StartsWith("/"))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUrl", new object[] { text }));
			}
			return spfieldUrlValue;
		}

		// Token: 0x0600CD0E RID: 52494 RVA: 0x0052015E File Offset: 0x0051E35E
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.Gt || op == SPDataCompOp.Lt || op == SPDataCompOp.Geq || op == SPDataCompOp.Leq || op == SPDataCompOp.BeginsWith || op == SPDataCompOp.Contains || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CD0F RID: 52495 RVA: 0x00520198 File Offset: 0x0051E398
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			object obj;
			if (mode == SPControlMode.Display || mode == SPControlMode.Edit)
			{
				obj = item[base.InternalName];
			}
			else
			{
				obj = this.DefaultValueTyped;
			}
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600CD10 RID: 52496 RVA: 0x005201E0 File Offset: 0x0051E3E0
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["DisplayFormat"] = this.DisplayFormat;
			}
			return this.m_fieldSchema;
		}

		// Token: 0x0600CD11 RID: 52497 RVA: 0x00520218 File Offset: 0x0051E418
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			SPFieldUrlValue validatedUrlValue;
			try
			{
				validatedUrlValue = this.GetValidatedUrlValue(value);
			}
			catch (Exception ex)
			{
				throw new SPFieldValidationException(ex.Message);
			}
			if (validatedUrlValue != null && !string.IsNullOrEmpty(validatedUrlValue.Url) && string.Compare(validatedUrlValue.Url, "http://", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return validatedUrlValue;
			}
			if (base.Required)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]));
			}
			return null;
		}

		// Token: 0x17003E15 RID: 15893
		// (get) Token: 0x0600CD12 RID: 52498 RVA: 0x0052029C File Offset: 0x0051E49C
		// (set) Token: 0x0600CD13 RID: 52499 RVA: 0x005202DC File Offset: 0x0051E4DC
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldUrl))
				{
					return "clienttemplates.js";
				}
				return string.Empty;
			}
			set
			{
				base.JSLink = value;
			}
		}

		// Token: 0x0400839F RID: 33695
		private const string defaultProtocol = "http://";

		// Token: 0x040083A0 RID: 33696
		private Dictionary<string, object> m_fieldSchema;
	}
}
