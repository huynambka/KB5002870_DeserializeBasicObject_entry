using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldModStat : SPFieldChoice
{
	private string statusApproved;

	private string statusRejected;

	private string statusPending;

	private string statusDraft;

	private string statusScheduled;

	public override Type FieldValueType => typeof(int);

	internal override bool ShowInVersionHistoryDefault => !base.Hidden;

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPMobileBaseFieldControl FieldRenderingMobileControl => new SPMobileModStatField();

	public SPFieldModStat(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	internal SPFieldModStat(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		return Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (statusApproved == null)
		{
			statusApproved = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusApproved");
			statusRejected = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusRejected");
			statusPending = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusPending");
			statusDraft = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusDraft");
			statusScheduled = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusScheduled");
		}
		string text = ((!(value is string)) ? Convert.ToString(value, CultureInfo.InvariantCulture) : ((string)value));
		if (text == null || text.Length != 1)
		{
			throw new ArgumentOutOfRangeException();
		}
		return text[0] switch
		{
			'0' => statusApproved, 
			'1' => statusRejected, 
			'2' => statusPending, 
			'3' => statusDraft, 
			'4' => statusScheduled, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public static string TextFieldValueFromValue(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return Convert.ToInt32(value, CultureInfo.InvariantCulture) switch
		{
			0 => SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusApproved"), 
			1 => SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusRejected"), 
			2 => SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusPending"), 
			3 => SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusDraft"), 
			4 => SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusScheduled"), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
