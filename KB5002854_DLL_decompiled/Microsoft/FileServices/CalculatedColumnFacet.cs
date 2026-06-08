using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "calculatedColumn", RequiredRight = ResourceRight.None, ServerTypeId = "096e2099-41c8-4c55-99f6-da2f0c7ab3b2", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class CalculatedColumnFacet : BaseColumnFacet
{
	[ClientCallableProperty(Name = "format", RequiredRight = ResourceRight.None)]
	public string Format { get; set; }

	[ClientCallableProperty(Name = "formula", RequiredRight = ResourceRight.None)]
	public string Formula { get; set; }

	[ClientCallableProperty(Name = "outputType", RequiredRight = ResourceRight.None)]
	public string OutputType { get; set; }

	internal override SPFieldType Type => (SPFieldType)17;

	public CalculatedColumnFacet()
	{
	}

	public CalculatedColumnFacet(ISPFieldCalculatedWrapper field)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType outputType = field.OutputType;
		switch (outputType - 2)
		{
		case 6:
			OutputType = "boolean";
			break;
		case 8:
			OutputType = "currency";
			break;
		case 2:
			Format = (((int)field.DateFormat == 0) ? "dateOnly" : "dateTime");
			OutputType = "dateTime";
			break;
		case 7:
			OutputType = "number";
			break;
		case 0:
			OutputType = "text";
			break;
		}
		Formula = field.Formula;
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		if (!(field is ISPFieldCalculatedWrapper iSPFieldCalculatedWrapper))
		{
			return;
		}
		if (OutputType != null)
		{
			switch (OutputType)
			{
			case "boolean":
				iSPFieldCalculatedWrapper.OutputType = (SPFieldType)8;
				break;
			case "currency":
				iSPFieldCalculatedWrapper.OutputType = (SPFieldType)10;
				break;
			case "dateTime":
				iSPFieldCalculatedWrapper.OutputType = (SPFieldType)4;
				break;
			case "number":
				iSPFieldCalculatedWrapper.OutputType = (SPFieldType)9;
				break;
			case "text":
				iSPFieldCalculatedWrapper.OutputType = (SPFieldType)2;
				break;
			}
		}
		if ((int)iSPFieldCalculatedWrapper.OutputType == 4 && Format != null)
		{
			switch (Format)
			{
			case "dateOnly":
				iSPFieldCalculatedWrapper.DateFormat = (SPDateTimeFieldFormatType)0;
				break;
			case "dateTime":
				iSPFieldCalculatedWrapper.DateFormat = (SPDateTimeFieldFormatType)1;
				break;
			}
		}
		if (Formula != null)
		{
			iSPFieldCalculatedWrapper.Formula = Formula;
		}
	}
}
