using System.Runtime.InteropServices;
using GEL;

namespace Microsoft.Office.Graphics;

public class ParamSoftEdges(float glowRadius)
{
	public float Radius = glowRadius;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(ParamSoftEdges a, ParamSoftEdges b)
	{
		if ((double)a.glowRadius != (double)b.glowRadius)
		{
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(ParamSoftEdges a, ParamSoftEdges b)
	{
		return (byte)(((double)a.glowRadius != (double)b.glowRadius) ? 1u : 0u) != 0;
	}

	internal unsafe static GEL.ParamSoftEdges* GetInternal(GEL.ParamSoftEdges* P_0, ParamSoftEdges glow)
	{
		*(double*)P_0 = glow.glowRadius;
		return P_0;
	}

	internal unsafe static ParamSoftEdges MakeExternal(GEL.ParamSoftEdges* paramParamSoftEdges)
	{
		return new ParamSoftEdges((float)(*(double*)paramParamSoftEdges));
	}
}
