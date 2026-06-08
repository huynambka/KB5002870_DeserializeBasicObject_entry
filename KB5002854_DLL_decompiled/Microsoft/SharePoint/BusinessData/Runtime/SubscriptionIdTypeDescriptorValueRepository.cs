using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SubscriptionIdTypeDescriptorValueRepository : TypeDescriptorValueRepository
{
	private IDictionary<string, object> SubscriptionIdNameValues => (IDictionary<string, object>)base.Value;

	internal SubscriptionIdTypeDescriptorValueRepository(IDictionary<string, object> subscriptionIdNameValues)
		: base(subscriptionIdNameValues)
	{
	}

	internal override object GetValueForTypeDescriptor(TypeDescriptorPropertyValuePair tdProp)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		string text = tdProp.PropertyValue as string;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1942612u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Value of Property SubscriptionIdName is empty");
			throw new BdcException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SubscriptionIdNameEmpty"));
		}
		if (!SubscriptionIdNameValues.ContainsKey(text))
		{
			ULS.SendTraceTag(1942613u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "There is no input value provided for SubscriptionIdName=" + text);
			throw new BdcException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_NoValueProvidedForSubscriptionName"), new object[1] { text }));
		}
		return SubscriptionIdNameValues[text];
	}

	internal override void CollectValueFromTypeDescriptor(TypeDescriptorPropertyValuePair tdProp, object tdValue)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		string text = (string)tdProp.PropertyValue;
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1942614u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Value of Property SubscriptionIdName is empty");
			throw new BdcException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_SubscriptionIdNameEmpty"));
		}
		if (tdValue != null)
		{
			if (IsOfSupportedType(tdValue))
			{
				SubscriptionIdNameValues[text] = tdValue;
			}
			else
			{
				ULS.SendTraceTag(1975237u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Property SubscriptionIdName has been applied on a type descriptor whose type is not supported as a value for SubscriptionId entry. Supported types are same as that supported for Identifier. TypeDescriptor Type = " + tdValue.GetType().ToString());
			}
		}
	}

	private bool IsOfSupportedType(object element)
	{
		Type type = element.GetType();
		return EntityInstanceIdEncoder.IsSupportedIdentifierType(type);
	}
}
