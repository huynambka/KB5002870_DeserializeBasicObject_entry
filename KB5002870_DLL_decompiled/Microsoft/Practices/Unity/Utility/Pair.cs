namespace Microsoft.Practices.Unity.Utility;

public class Pair<TFirst, TSecond>
{
	private TFirst first;

	private TSecond second;

	public TFirst First => first;

	public TSecond Second => second;

	public Pair(TFirst first, TSecond second)
	{
		this.first = first;
		this.second = second;
	}
}
public static class Pair
{
	public static Pair<TFirstParameter, TSecondParameter> Make<TFirstParameter, TSecondParameter>(TFirstParameter first, TSecondParameter second)
	{
		return new Pair<TFirstParameter, TSecondParameter>(first, second);
	}
}
