using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "numberColumn", RequiredRight = ResourceRight.None, ServerTypeId = "9531f8b6-8c8d-4335-ba52-0ab874d7798c", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class NumberColumnFacet : BaseColumnFacet
{
	private double? m_maximum;

	private double? m_minimum;

	[ClientCallableProperty(Name = "decimalPlaces", RequiredRight = ResourceRight.None)]
	public string DecimalPlaces { get; set; }

	[ClientCallableProperty(Name = "displayAs", RequiredRight = ResourceRight.None)]
	public string DisplayAs { get; set; }

	[ClientCallableProperty(Name = "maximum", RequiredRight = ResourceRight.None)]
	public double Maximum
	{
		get
		{
			return m_maximum.GetValueOrDefault();
		}
		set
		{
			m_maximum = value;
		}
	}

	[ClientCallableProperty(Name = "minimum", RequiredRight = ResourceRight.None)]
	public double Minimum
	{
		get
		{
			return m_minimum.GetValueOrDefault();
		}
		set
		{
			m_minimum = value;
		}
	}

	internal override SPFieldType Type => (SPFieldType)9;

	public NumberColumnFacet()
	{
	}

	public NumberColumnFacet(ISPFieldNumberWrapper field)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		SPNumberFormatTypes displayFormat = field.DisplayFormat;
		switch (displayFormat - -1)
		{
		case 0:
			DecimalPlaces = "automatic";
			break;
		case 6:
			DecimalPlaces = "five";
			break;
		case 5:
			DecimalPlaces = "four";
			break;
		case 1:
			DecimalPlaces = "none";
			break;
		case 2:
			DecimalPlaces = "one";
			break;
		case 4:
			DecimalPlaces = "three";
			break;
		case 3:
			DecimalPlaces = "two";
			break;
		}
		DisplayAs = (field.ShowAsPercentage ? "percentage" : "number");
		Maximum = field.MaximumValue;
		Minimum = field.MinimumValue;
	}

	internal override void ApplyTo(ISPFieldWrapper field)
	{
		if (!(field is ISPFieldNumberWrapper iSPFieldNumberWrapper))
		{
			return;
		}
		if (DecimalPlaces != null)
		{
			switch (DecimalPlaces)
			{
			case "automatic":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)(-1);
				break;
			case "five":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)5;
				break;
			case "four":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)4;
				break;
			case "none":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)0;
				break;
			case "one":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)1;
				break;
			case "three":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)3;
				break;
			case "two":
				iSPFieldNumberWrapper.DisplayFormat = (SPNumberFormatTypes)2;
				break;
			}
		}
		if (DisplayAs != null)
		{
			switch (DisplayAs)
			{
			case "number":
				iSPFieldNumberWrapper.ShowAsPercentage = false;
				break;
			case "percentage":
				iSPFieldNumberWrapper.ShowAsPercentage = true;
				break;
			}
		}
		if (m_maximum.HasValue)
		{
			iSPFieldNumberWrapper.MaximumValue = m_maximum.GetValueOrDefault();
		}
		if (m_minimum.HasValue)
		{
			iSPFieldNumberWrapper.MinimumValue = m_minimum.GetValueOrDefault();
		}
	}
}
