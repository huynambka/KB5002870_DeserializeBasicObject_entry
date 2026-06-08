using Babel.ParserGenerator;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Gql;

public abstract class ScanBase : AScanner<ValueType, LexLocation>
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
}
