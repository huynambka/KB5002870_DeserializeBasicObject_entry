using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "dateTimeColumn", RequiredRight = ResourceRight.None, ServerTypeId = "4815d0bc-515c-4c8b-8434-07c08a2dc5de", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class DateTimeColumnFacet : BaseColumnFacet
{
	[ClientCallableProperty(Name = "displayAs", RequiredRight = ResourceRight.None)]
	public string DisplayAs { get; set; }

	[ClientCallableProperty(Name = "format", RequiredRight = ResourceRight.None)]
	public string Format { get; set; }

	internal override SPFieldType Type => (SPFieldType)4;

	public DateTimeColumnFacet()
	{
	}

	public DateTimeColumnFacet(ISPFieldDateTimeWrapper field)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		SPDateTimeFieldFriendlyFormatType friendlyDisplayFormat = field.FriendlyDisplayFormat;
		switch ((int)friendlyDisplayFormat)
		{
		case 1:
			DisplayAs = "standard";
			break;
		case 2:
			DisplayAs = "friendly";
			break;
		case 0:
			DisplayAs = "default";
			break;
		}
		SPDateTimeFieldFormatType displayFormat = field.DisplayFormat;
		switch ((int)displayFormat)
		{
		case 0:
			Format = "dateOnly";
			break;
		case 1:
			Format = "dateTime";
			break;
		}
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (!(field is ISPFieldDateTimeWrapper iSPFieldDateTimeWrapper))
		{
			return;
		}
		if (DisplayAs != null)
		{
			switch (DisplayAs)
			{
			case "standard":
				iSPFieldDateTimeWrapper.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)1;
				break;
			case "friendly":
				iSPFieldDateTimeWrapper.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)2;
				break;
			case "default":
				iSPFieldDateTimeWrapper.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)0;
				break;
			}
		}
		if (Format != null)
		{
			switch (Format)
			{
			case "dateOnly":
				iSPFieldDateTimeWrapper.DisplayFormat = (SPDateTimeFieldFormatType)0;
				break;
			case "dateTime":
				iSPFieldDateTimeWrapper.DisplayFormat = (SPDateTimeFieldFormatType)1;
				break;
			}
		}
	}
}
