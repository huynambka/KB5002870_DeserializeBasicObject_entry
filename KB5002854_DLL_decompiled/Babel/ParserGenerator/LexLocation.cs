namespace Babel.ParserGenerator;

public class LexLocation : IMerge<LexLocation>
{
	public int sLin;

	public int sCol;

	public int eLin;

	public int eCol;

	public LexLocation()
	{
	}

	public LexLocation(int sl, int sc, int el, int ec)
	{
		sLin = sl;
		sCol = sc;
		eLin = el;
		eCol = ec;
	}

	public LexLocation Merge(LexLocation last)
	{
		return new LexLocation(sLin, sCol, last.eLin, last.eCol);
	}
}
