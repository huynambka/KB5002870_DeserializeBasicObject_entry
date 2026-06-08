namespace Microsoft.Office.Access.Services.Design.Tables;

internal class UpdateCsdlCompiler : CsdlCompiler
{
	public override bool GetCheckConstraintEnforcedValue()
	{
		return false;
	}
}
