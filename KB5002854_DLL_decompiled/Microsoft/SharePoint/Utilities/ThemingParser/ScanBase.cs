namespace Microsoft.SharePoint.Utilities.ThemingParser;

internal abstract class ScanBase
{
	protected abstract int CurrentSc { get; set; }

	public virtual int EolState
	{
		get
		{
			return CurrentSc;
		}
		set
		{
			CurrentSc = value;
		}
	}

	public abstract int yylex();
}
