using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal abstract class AccessConstraint
{
	internal string Name { get; set; }

	internal string ID { get; set; }

	internal AccessConstraint(string Name)
	{
		this.Name = Name;
	}

	internal AccessConstraint()
		: this(null)
	{
	}

	internal abstract bool EqualsDefinition(AccessConstraint constraint);

	internal abstract bool IsDependent(string name);

	internal virtual bool ValidateConstraint(Table table = null, IValidateCsdl validator = null)
	{
		return IsValidAxlName();
	}

	internal bool IsValidAxlName()
	{
		if (!DesignUtilities.IsValidAxlName(Name))
		{
			ULS.SendTraceTag(840278u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessConstraint.IsValidAxlName: Invalid Axl name '{0}'.", Name);
			return false;
		}
		return true;
	}
}
