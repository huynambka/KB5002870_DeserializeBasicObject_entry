using System;
using System.Collections;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Provider;

internal class SPServerDataField : SPDataField
{
	private SPField field;

	private SPFieldLookup lookupField;

	private SPFieldMultiChoice choiceField;

	public override string InternalName => field.InternalName;

	public override string Title => field.Title;

	public override string Description => field.Description;

	public override SPDataFieldType FieldType
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			SPField obj = field;
			SPFieldCalculated val = (SPFieldCalculated)(object)((obj is SPFieldCalculated) ? obj : null);
			if (val != null)
			{
				return GetDataFieldType(val.OutputType);
			}
			return GetDataFieldType(field.Type);
		}
	}

	public override Guid Id => field.Id;

	public override bool Hidden => field.Hidden;

	public override bool ReadOnlyField
	{
		get
		{
			if (field.ReadOnlyField)
			{
				return !string.Equals(field.InternalName, "ContentTypeId", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public override bool Required => field.Required;

	public override bool IsCalculated => field is SPFieldCalculated;

	public override IEnumerable Choices => GetFieldAsMultiChoice("Choices").Choices;

	public override bool FillInChoice => GetFieldAsMultiChoice("FillInChoice").FillInChoice;

	public override bool AllowMultipleValues => GetFieldAsLookup("AllowMultipleValues").AllowMultipleValues;

	public override string LookupList => GetFieldAsLookup("LookupList").LookupList;

	public override string LookupDisplayColumn => GetFieldAsLookup("LookupDisplayColumn").LookupField;

	public override string PrimaryFieldId => GetFieldAsLookup("PrimaryFieldId").PrimaryFieldId;

	public SPServerDataField(SPField field)
	{
		this.field = field;
	}

	private static SPDataFieldType GetDataFieldType(SPFieldType fieldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected I4, but got Unknown
		return (int)fieldType switch
		{
			1 => SPDataFieldType.Integer, 
			2 => SPDataFieldType.Text, 
			3 => SPDataFieldType.Note, 
			4 => SPDataFieldType.DateTime, 
			5 => SPDataFieldType.Counter, 
			6 => SPDataFieldType.Choice, 
			7 => SPDataFieldType.Lookup, 
			8 => SPDataFieldType.Boolean, 
			9 => SPDataFieldType.Number, 
			10 => SPDataFieldType.Currency, 
			11 => SPDataFieldType.Url, 
			12 => SPDataFieldType.Computed, 
			13 => SPDataFieldType.Threading, 
			14 => SPDataFieldType.Guid, 
			15 => SPDataFieldType.MultiChoice, 
			16 => SPDataFieldType.GridChoice, 
			17 => SPDataFieldType.Calculated, 
			18 => SPDataFieldType.File, 
			19 => SPDataFieldType.Attachments, 
			20 => SPDataFieldType.User, 
			21 => SPDataFieldType.Recurrence, 
			22 => SPDataFieldType.CrossProjectLink, 
			23 => SPDataFieldType.ModStat, 
			24 => SPDataFieldType.Error, 
			25 => SPDataFieldType.ContentTypeId, 
			26 => SPDataFieldType.PageSeparator, 
			27 => SPDataFieldType.ThreadIndex, 
			28 => SPDataFieldType.WorkflowStatus, 
			29 => SPDataFieldType.AllDayEvent, 
			30 => SPDataFieldType.WorkflowEventType, 
			31 => SPDataFieldType.Geolocation, 
			33 => SPDataFieldType.MaxItems, 
			_ => SPDataFieldType.Invalid, 
		};
	}

	private SPFieldLookup GetFieldAsLookup(string propertyName)
	{
		if (lookupField == null)
		{
			ref SPFieldLookup reference = ref lookupField;
			SPField obj = field;
			reference = (SPFieldLookup)(object)((obj is SPFieldLookup) ? obj : null);
			if (lookupField == null)
			{
				ULS.SendTraceTag(6877203u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Property '{0}' is not a lookup property", new object[1] { propertyName });
				throw new InvalidOperationException(Resources.GetString("NonApplicableProperty", propertyName));
			}
		}
		return lookupField;
	}

	private SPFieldMultiChoice GetFieldAsMultiChoice(string propertyName)
	{
		if (choiceField == null)
		{
			ref SPFieldMultiChoice reference = ref choiceField;
			SPField obj = field;
			reference = (SPFieldMultiChoice)(object)((obj is SPFieldMultiChoice) ? obj : null);
			if (choiceField == null)
			{
				ULS.SendTraceTag(6877204u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Property '{0}' is not multichoice", new object[1] { propertyName });
				throw new InvalidOperationException(Resources.GetString("NonApplicableProperty", propertyName));
			}
		}
		return choiceField;
	}
}
