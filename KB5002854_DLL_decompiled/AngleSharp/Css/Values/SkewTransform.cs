using System;

namespace AngleSharp.Css.Values;

internal sealed class SkewTransform : ITransform
{
	private readonly float _alpha;

	private readonly float _beta;

	public float Alpha => _alpha;

	public float Beta => _beta;

	internal SkewTransform(float alpha, float beta)
	{
		_alpha = alpha;
		_beta = beta;
	}

	public TransformMatrix ComputeMatrix()
	{
		float m = (float)Math.Tan(_alpha);
		float m2 = (float)Math.Tan(_beta);
		return new TransformMatrix(1f, m, 0f, m2, 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 0f, 0f);
	}
}
