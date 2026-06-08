namespace Cobalt;

public static class MatchEx
{
	public static FilterImp.Match Not(this FilterImp.Match match)
	{
		return match switch
		{
			FilterImp.Match.Yes => FilterImp.Match.No, 
			FilterImp.Match.No => FilterImp.Match.Yes, 
			FilterImp.Match.Maybe => FilterImp.Match.Maybe, 
			_ => throw new CatastrophicBugException("Missing case"), 
		};
	}
}
