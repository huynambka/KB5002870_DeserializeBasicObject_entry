namespace System.Data;

public struct TypeNameToken
{
	public int Start;

	public int Length;

	public TypeNameTokenKind Kind;

	public string Read(string input)
	{
		return input.Substring(Start, Length);
	}
}
