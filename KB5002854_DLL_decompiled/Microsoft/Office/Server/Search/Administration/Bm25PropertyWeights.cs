namespace Microsoft.Office.Server.Search.Administration;

internal class Bm25PropertyWeights
{
	private float _w;

	private float _b;

	public float W => _w;

	public float B => _b;

	public Bm25PropertyWeights(float w, float b)
	{
		_w = w;
		_b = b;
	}
}
