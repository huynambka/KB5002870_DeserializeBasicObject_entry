using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200372C RID: 14124
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SubscriptionIdTypeDescriptorValueRepository : TypeDescriptorValueRepository
	{
		// Token: 0x06020AB4 RID: 133812 RVA: 0x00B58439 File Offset: 0x00B56639
		internal SubscriptionIdTypeDescriptorValueRepository(IDictionary<string, object> subscriptionIdNameValues)
			: base(subscriptionIdNameValues)
		{
		}

		// Token: 0x1700A666 RID: 42598
		// (get) Token: 0x06020AB5 RID: 133813 RVA: 0x00B58442 File Offset: 0x00B56642
		private IDictionary<string, object> SubscriptionIdNameValues
		{
			get
			{
				return (IDictionary<string, object>)base.Value;
			}
		}

		// Token: 0x06020AB6 RID: 133814 RVA: 0x00B58450 File Offset: 0x00B56650
		internal override object GetValueForTypeDescriptor(TypeDescriptorPropertyValuePair tdProp)
		{
			string text = tdProp.PropertyValue as string;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1942612U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Value of Property SubscriptionIdName is empty");
				throw new BdcException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SubscriptionIdNameEmpty"));
			}
			if (!this.SubscriptionIdNameValues.ContainsKey(text))
			{
				ULS.SendTraceTag(1942613U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "There is no input value provided for SubscriptionIdName=" + text);
				throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_NoValueProvidedForSubscriptionName"), new object[] { text }));
			}
			return this.SubscriptionIdNameValues[text];
		}

		// Token: 0x06020AB7 RID: 133815 RVA: 0x00B58500 File Offset: 0x00B56700
		internal override void CollectValueFromTypeDescriptor(TypeDescriptorPropertyValuePair tdProp, object tdValue)
		{
			string text = (string)tdProp.PropertyValue;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1942614U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Value of Property SubscriptionIdName is empty");
				throw new BdcException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SubscriptionIdNameEmpty"));
			}
			if (tdValue == null)
			{
				return;
			}
			if (this.IsOfSupportedType(tdValue))
			{
				this.SubscriptionIdNameValues[text] = tdValue;
				return;
			}
			ULS.SendTraceTag(1975237U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Property SubscriptionIdName has been applied on a type descriptor whose type is not supported as a value for SubscriptionId entry. Supported types are same as that supported for Identifier. TypeDescriptor Type = " + tdValue.GetType().ToString());
		}

		// Token: 0x06020AB8 RID: 133816 RVA: 0x00B58590 File Offset: 0x00B56790
		private bool IsOfSupportedType(object element)
		{
			Type type = element.GetType();
			return Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.IsSupportedIdentifierType(type);
		}
	}
}
