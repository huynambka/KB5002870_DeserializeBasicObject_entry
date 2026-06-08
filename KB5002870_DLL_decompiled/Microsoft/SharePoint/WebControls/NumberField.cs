using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class NumberField : BaseNumberField
{
	public override object Value
	{
		get
		{
			SPFieldNumber sPFieldNumber = (SPFieldNumber)Field;
			if (sPFieldNumber == null)
			{
				return null;
			}
			if (sPFieldNumber.ShowAsPercentage)
			{
				if (base.Value == null)
				{
					return null;
				}
				return (double)base.Value / 100.0;
			}
			return base.Value;
		}
	}

	protected override string DefaultAlternateTemplateName => "PercentageNumberField";

	protected override ITemplate ControlTemplate
	{
		get
		{
			SPFieldNumber sPFieldNumber = (SPFieldNumber)Field;
			if (sPFieldNumber == null)
			{
				return null;
			}
			if (sPFieldNumber.ShowAsPercentage)
			{
				return base.AlternateTemplate;
			}
			return base.Template;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid)
		{
			return;
		}
		SPFieldNumber sPFieldNumber = (SPFieldNumber)Field;
		if (sPFieldNumber == null)
		{
			return;
		}
		double num = sPFieldNumber.MinimumValue;
		double num2 = sPFieldNumber.MaximumValue;
		if (sPFieldNumber.ShowAsPercentage)
		{
			if (num != double.MinValue)
			{
				num *= 100.0;
			}
			if (num2 != double.MaxValue)
			{
				num2 *= 100.0;
			}
		}
		ValidateNumber(num, num2);
	}
}
