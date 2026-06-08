using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PublishingScheduleFieldBase : SPFieldDateTime
{
	internal PublishingScheduleFieldBase(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	internal PublishingScheduleFieldBase(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		DateTime dateTime = DateTime.Parse(value, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.RoundtripKind);
		if (dateTime.Kind == DateTimeKind.Utc || SPImportContext.Current.IsRunning)
		{
			return dateTime;
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyPublishingScheduleDate))
		{
			DateTime result;
			try
			{
				result = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value);
			}
			catch (Exception)
			{
				if (!DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
				{
					result = DateTime.MinValue;
				}
			}
			return DateTime.SpecifyKind(result, DateTimeKind.Local);
		}
		object fieldValue = ((SPFieldDateTime)this).GetFieldValue(value);
		if (fieldValue is DateTime value2)
		{
			return DateTime.SpecifyKind(value2, DateTimeKind.Local);
		}
		return fieldValue;
	}

	public override string GetValidatedString(object value)
	{
		if (value is DateTime dateTime && (dateTime == ScheduledItem.ImmediateDate || dateTime == ScheduledItem.NeverEndDate))
		{
			return null;
		}
		return ((SPFieldDateTime)this).GetValidatedString(value);
	}
}
