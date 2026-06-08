namespace Microsoft.Office.OpenWebApplication;

internal class ProofKeySet
{
	public string Old { get; private set; }

	public string OldModulus { get; private set; }

	public string OldExponent { get; private set; }

	public string Current { get; private set; }

	public string CurrentModulus { get; private set; }

	public string CurrentExponent { get; private set; }

	public ProofKeySet(string old, string current)
	{
		Old = old;
		Current = current;
	}

	public ProofKeySet(string old, string oldModulus, string oldExponent, string current, string currentModulus, string currentExponent)
	{
		Old = old;
		OldModulus = oldModulus;
		OldExponent = oldExponent;
		Current = current;
		CurrentModulus = currentModulus;
		CurrentExponent = currentExponent;
	}
}
