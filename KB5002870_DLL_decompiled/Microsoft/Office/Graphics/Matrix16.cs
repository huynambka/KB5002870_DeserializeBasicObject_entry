using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Gfx;

namespace Microsoft.Office.Graphics;

public class Matrix16
{
	private static Matrix16 identity = new Matrix16(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);

	public float[,] m;

	public float M33
	{
		get
		{
			return m[3, 3];
		}
		set
		{
			m[3, 3] = value;
		}
	}

	public float M32
	{
		get
		{
			return m[3, 2];
		}
		set
		{
			m[3, 2] = value;
		}
	}

	public float M31
	{
		get
		{
			return m[3, 1];
		}
		set
		{
			m[3, 1] = value;
		}
	}

	public float M30
	{
		get
		{
			return m[3, 0];
		}
		set
		{
			m[3, 0] = value;
		}
	}

	public float M23
	{
		get
		{
			return m[2, 3];
		}
		set
		{
			m[2, 3] = value;
		}
	}

	public float M22
	{
		get
		{
			return m[2, 2];
		}
		set
		{
			m[2, 2] = value;
		}
	}

	public float M21
	{
		get
		{
			return m[2, 1];
		}
		set
		{
			m[2, 1] = value;
		}
	}

	public float M20
	{
		get
		{
			return m[2, 0];
		}
		set
		{
			m[2, 0] = value;
		}
	}

	public float M13
	{
		get
		{
			return m[1, 3];
		}
		set
		{
			m[1, 3] = value;
		}
	}

	public float M12
	{
		get
		{
			return m[1, 2];
		}
		set
		{
			m[1, 2] = value;
		}
	}

	public float M11
	{
		get
		{
			return m[1, 1];
		}
		set
		{
			m[1, 1] = value;
		}
	}

	public float M10
	{
		get
		{
			return m[1, 0];
		}
		set
		{
			m[1, 0] = value;
		}
	}

	public float M03
	{
		get
		{
			return m[0, 3];
		}
		set
		{
			m[0, 3] = value;
		}
	}

	public float M02
	{
		get
		{
			return m[0, 2];
		}
		set
		{
			m[0, 2] = value;
		}
	}

	public float M01
	{
		get
		{
			return m[0, 1];
		}
		set
		{
			m[0, 1] = value;
		}
	}

	public float M00
	{
		get
		{
			return m[0, 0];
		}
		set
		{
			m[0, 0] = value;
		}
	}

	public Matrix16 Transposed
	{
		get
		{
			float v = m[3, 3];
			float v2 = m[2, 3];
			float v3 = m[1, 3];
			float v4 = m[0, 3];
			float v5 = m[3, 2];
			float v6 = m[2, 2];
			float v7 = m[1, 2];
			float v8 = m[0, 2];
			float v9 = m[3, 1];
			float v10 = m[2, 1];
			float v11 = m[1, 1];
			float v12 = m[0, 1];
			float v13 = m[3, 0];
			float v14 = m[2, 0];
			float v15 = m[1, 0];
			float v16 = m[0, 0];
			return new Matrix16(v16, v15, v14, v13, v12, v11, v10, v9, v8, v7, v6, v5, v4, v3, v2, v);
		}
	}

	public virtual Matrix16 Inverse
	{
		get
		{
			double num = Determinant;
			if (!global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo((float)num, 0f))
			{
				float num2 = m[2, 2];
				float num3 = m[2, 1];
				float num4 = m[2, 0];
				float num5 = m[1, 2];
				float num6 = m[1, 1];
				float num7 = m[1, 0];
				float num8 = m[0, 2];
				float num9 = m[0, 1];
				float num10 = m[0, 0];
				double num11 = num2;
				double num12 = num3;
				double num13 = num5;
				double num14 = num6;
				double num15 = num8;
				double num16 = num9;
				float num17 = m[3, 2];
				float num18 = m[3, 1];
				float num19 = m[3, 0];
				float num20 = m[1, 2];
				float num21 = m[1, 1];
				float num22 = m[1, 0];
				float num23 = m[0, 2];
				float num24 = m[0, 1];
				float num25 = m[0, 0];
				double num26 = num17;
				double num27 = num18;
				double num28 = num20;
				double num29 = num21;
				double num30 = num23;
				double num31 = num24;
				float num32 = m[3, 2];
				float num33 = m[3, 1];
				float num34 = m[3, 0];
				float num35 = m[2, 2];
				float num36 = m[2, 1];
				float num37 = m[2, 0];
				float num38 = m[0, 2];
				float num39 = m[0, 1];
				float num40 = m[0, 0];
				double num41 = num32;
				double num42 = num33;
				double num43 = num35;
				double num44 = num36;
				double num45 = num38;
				double num46 = num39;
				float num47 = m[3, 2];
				float num48 = m[3, 1];
				float num49 = m[3, 0];
				float num50 = m[2, 2];
				float num51 = m[2, 1];
				float num52 = m[2, 0];
				float num53 = m[1, 2];
				float num54 = m[1, 1];
				float num55 = m[1, 0];
				double num56 = num47;
				double num57 = num48;
				double num58 = num50;
				double num59 = num51;
				double num60 = num53;
				double num61 = num54;
				float num62 = m[2, 3];
				float num63 = m[2, 1];
				float num64 = m[2, 0];
				float num65 = m[1, 3];
				float num66 = m[1, 1];
				float num67 = m[1, 0];
				float num68 = m[0, 3];
				float num69 = m[0, 1];
				float num70 = m[0, 0];
				double num71 = num62;
				double num72 = num63;
				double num73 = num65;
				double num74 = num66;
				double num75 = num68;
				double num76 = num69;
				float num77 = m[3, 3];
				float num78 = m[3, 1];
				float num79 = m[3, 0];
				float num80 = m[1, 3];
				float num81 = m[1, 1];
				float num82 = m[1, 0];
				float num83 = m[0, 3];
				float num84 = m[0, 1];
				float num85 = m[0, 0];
				double num86 = num77;
				double num87 = num78;
				double num88 = num80;
				double num89 = num81;
				double num90 = num83;
				double num91 = num84;
				float num92 = m[3, 3];
				float num93 = m[3, 1];
				float num94 = m[3, 0];
				float num95 = m[2, 3];
				float num96 = m[2, 1];
				float num97 = m[2, 0];
				float num98 = m[0, 3];
				float num99 = m[0, 1];
				float num100 = m[0, 0];
				double num101 = num92;
				double num102 = num93;
				double num103 = num95;
				double num104 = num96;
				double num105 = num98;
				double num106 = num99;
				float num107 = m[3, 3];
				float num108 = m[3, 1];
				float num109 = m[3, 0];
				float num110 = m[2, 3];
				float num111 = m[2, 1];
				float num112 = m[2, 0];
				float num113 = m[1, 3];
				float num114 = m[1, 1];
				float num115 = m[1, 0];
				double num116 = num107;
				double num117 = num108;
				double num118 = num110;
				double num119 = num111;
				double num120 = num113;
				double num121 = num114;
				float num122 = m[2, 3];
				float num123 = m[2, 2];
				float num124 = m[2, 0];
				float num125 = m[1, 3];
				float num126 = m[1, 2];
				float num127 = m[1, 0];
				float num128 = m[0, 3];
				float num129 = m[0, 2];
				float num130 = m[0, 0];
				double num131 = num122;
				double num132 = num123;
				double num133 = num125;
				double num134 = num126;
				double num135 = num128;
				double num136 = num129;
				float num137 = m[3, 3];
				float num138 = m[3, 2];
				float num139 = m[3, 0];
				float num140 = m[1, 3];
				float num141 = m[1, 2];
				float num142 = m[1, 0];
				float num143 = m[0, 3];
				float num144 = m[0, 2];
				float num145 = m[0, 0];
				double num146 = num137;
				double num147 = num138;
				double num148 = num140;
				double num149 = num141;
				double num150 = num143;
				double num151 = num144;
				float num152 = m[3, 3];
				float num153 = m[3, 2];
				float num154 = m[3, 0];
				float num155 = m[2, 3];
				float num156 = m[2, 2];
				float num157 = m[2, 0];
				float num158 = m[0, 3];
				float num159 = m[0, 2];
				float num160 = m[0, 0];
				double num161 = num152;
				double num162 = num153;
				double num163 = num155;
				double num164 = num156;
				double num165 = num158;
				double num166 = num159;
				float num167 = m[3, 3];
				float num168 = m[3, 2];
				float num169 = m[3, 0];
				float num170 = m[2, 3];
				float num171 = m[2, 2];
				float num172 = m[2, 0];
				float num173 = m[1, 3];
				float num174 = m[1, 2];
				float num175 = m[1, 0];
				double num176 = num167;
				double num177 = num168;
				double num178 = num170;
				double num179 = num171;
				double num180 = num173;
				double num181 = num174;
				float num182 = m[2, 3];
				float num183 = m[2, 2];
				float num184 = m[2, 1];
				float num185 = m[1, 3];
				float num186 = m[1, 2];
				float num187 = m[1, 1];
				float num188 = m[0, 3];
				float num189 = m[0, 2];
				float num190 = m[0, 1];
				double num191 = num182;
				double num192 = num183;
				double num193 = num185;
				double num194 = num186;
				double num195 = num188;
				double num196 = num189;
				float num197 = m[3, 3];
				float num198 = m[3, 2];
				float num199 = m[3, 1];
				float num200 = m[1, 3];
				float num201 = m[1, 2];
				float num202 = m[1, 1];
				float num203 = m[0, 3];
				float num204 = m[0, 2];
				float num205 = m[0, 1];
				double num206 = num197;
				double num207 = num198;
				double num208 = num200;
				double num209 = num201;
				double num210 = num203;
				double num211 = num204;
				float num212 = m[3, 3];
				float num213 = m[3, 2];
				float num214 = m[3, 1];
				float num215 = m[2, 3];
				float num216 = m[2, 2];
				float num217 = m[2, 1];
				float num218 = m[0, 3];
				float num219 = m[0, 2];
				float num220 = m[0, 1];
				double num221 = num212;
				double num222 = num213;
				double num223 = num215;
				double num224 = num216;
				double num225 = num218;
				double num226 = num219;
				float num227 = m[3, 3];
				float num228 = m[3, 2];
				float num229 = m[3, 1];
				float num230 = m[2, 3];
				float num231 = m[2, 2];
				float num232 = m[2, 1];
				float num233 = m[1, 3];
				float num234 = m[1, 2];
				float num235 = m[1, 1];
				double num236 = num227;
				double num237 = num228;
				double num238 = num230;
				double num239 = num231;
				double num240 = num233;
				double num241 = num234;
				return new Matrix16((float)(((num239 * num236 - num238 * num237) * (double)num235 - (num241 * num236 - num240 * num237) * (double)num232 + (num241 * num238 - num240 * num239) * (double)num229) / num), (float)(0.0 - ((num224 * num221 - num223 * num222) * (double)num220 - (num226 * num221 - num225 * num222) * (double)num217 + (num226 * num223 - num225 * num224) * (double)num214) / num), (float)(((num209 * num206 - num208 * num207) * (double)num205 - (num211 * num206 - num210 * num207) * (double)num202 + (num211 * num208 - num210 * num209) * (double)num199) / num), (float)(0.0 - ((num194 * num191 - num193 * num192) * (double)num190 - (num196 * num191 - num195 * num192) * (double)num187 + (num196 * num193 - num195 * num194) * (double)num184) / num), (float)(0.0 - ((num179 * num176 - num178 * num177) * (double)num175 - (num181 * num176 - num180 * num177) * (double)num172 + (num181 * num178 - num180 * num179) * (double)num169) / num), (float)(((num164 * num161 - num163 * num162) * (double)num160 - (num166 * num161 - num165 * num162) * (double)num157 + (num166 * num163 - num165 * num164) * (double)num154) / num), (float)(0.0 - ((num149 * num146 - num148 * num147) * (double)num145 - (num151 * num146 - num150 * num147) * (double)num142 + (num151 * num148 - num150 * num149) * (double)num139) / num), (float)(((num134 * num131 - num133 * num132) * (double)num130 - (num136 * num131 - num135 * num132) * (double)num127 + (num136 * num133 - num135 * num134) * (double)num124) / num), (float)(((num119 * num116 - num118 * num117) * (double)num115 - (num121 * num116 - num120 * num117) * (double)num112 + (num121 * num118 - num120 * num119) * (double)num109) / num), (float)(0.0 - ((num104 * num101 - num103 * num102) * (double)num100 - (num106 * num101 - num105 * num102) * (double)num97 + (num106 * num103 - num105 * num104) * (double)num94) / num), (float)(((num89 * num86 - num88 * num87) * (double)num85 - (num91 * num86 - num90 * num87) * (double)num82 + (num91 * num88 - num90 * num89) * (double)num79) / num), (float)(0.0 - ((num74 * num71 - num73 * num72) * (double)num70 - (num76 * num71 - num75 * num72) * (double)num67 + (num76 * num73 - num75 * num74) * (double)num64) / num), (float)(0.0 - ((num59 * num56 - num58 * num57) * (double)num55 - (num61 * num56 - num60 * num57) * (double)num52 + (num61 * num58 - num60 * num59) * (double)num49) / num), (float)(((num44 * num41 - num43 * num42) * (double)num40 - (num46 * num41 - num45 * num42) * (double)num37 + (num46 * num43 - num45 * num44) * (double)num34) / num), (float)(0.0 - ((num29 * num26 - num28 * num27) * (double)num25 - (num31 * num26 - num30 * num27) * (double)num22 + (num31 * num28 - num30 * num29) * (double)num19) / num), (float)(((num14 * num11 - num13 * num12) * (double)num10 - (num16 * num11 - num15 * num12) * (double)num7 + (num16 * num13 - num15 * num14) * (double)num4) / num));
			}
			return identity;
		}
	}

	public virtual float Determinant
	{
		get
		{
			float num = m[0, 0];
			float num2 = m[3, 3];
			float num3 = m[3, 2];
			float num4 = m[3, 1];
			float num5 = m[2, 3];
			float num6 = m[2, 2];
			float num7 = m[2, 1];
			float num8 = m[1, 3];
			float num9 = m[1, 2];
			float num10 = m[1, 1];
			double num11 = num2;
			double num12 = num3;
			double num13 = num5;
			double num14 = num6;
			double num15 = num8;
			double num16 = num9;
			float num17 = m[0, 1];
			float num18 = m[3, 3];
			float num19 = m[3, 2];
			float num20 = m[3, 0];
			float num21 = m[2, 3];
			float num22 = m[2, 2];
			float num23 = m[2, 0];
			float num24 = m[1, 3];
			float num25 = m[1, 2];
			float num26 = m[1, 0];
			double num27 = num18;
			double num28 = num19;
			double num29 = num21;
			double num30 = num22;
			double num31 = num24;
			double num32 = num25;
			float num33 = m[0, 2];
			float num34 = m[3, 3];
			float num35 = m[3, 1];
			float num36 = m[3, 0];
			float num37 = m[2, 3];
			float num38 = m[2, 1];
			float num39 = m[2, 0];
			float num40 = m[1, 3];
			float num41 = m[1, 1];
			float num42 = m[1, 0];
			double num43 = num34;
			double num44 = num35;
			double num45 = num37;
			double num46 = num38;
			double num47 = num40;
			double num48 = num41;
			float num49 = m[0, 3];
			float num50 = m[3, 2];
			float num51 = m[3, 1];
			float num52 = m[3, 0];
			float num53 = m[2, 2];
			float num54 = m[2, 1];
			float num55 = m[2, 0];
			float num56 = m[1, 2];
			float num57 = m[1, 1];
			float num58 = m[1, 0];
			double num59 = num50;
			double num60 = num51;
			double num61 = num53;
			double num62 = num54;
			double num63 = num56;
			double num64 = num57;
			return (float)(((num14 * num11 - num13 * num12) * (double)num10 - (num16 * num11 - num15 * num12) * (double)num7 + (num16 * num13 - num15 * num14) * (double)num4) * (double)num - ((num30 * num27 - num29 * num28) * (double)num26 - (num32 * num27 - num31 * num28) * (double)num23 + (num32 * num29 - num31 * num30) * (double)num20) * (double)num17 + ((num46 * num43 - num45 * num44) * (double)num42 - (num48 * num43 - num47 * num44) * (double)num39 + (num48 * num45 - num47 * num46) * (double)num36) * (double)num33 - ((num62 * num59 - num61 * num60) * (double)num58 - (num64 * num59 - num63 * num60) * (double)num55 + (num64 * num61 - num63 * num62) * (double)num52) * (double)num49);
		}
	}

	public static Matrix16 Identity()
	{
		return identity;
	}

	public static Matrix16 Scaling(float all)
	{
		return Scaling(all, all, all);
	}

	public static Matrix16 Scaling(float sx, float sy, float sz)
	{
		return new Matrix16(sx, 0f, 0f, 0f, 0f, sy, 0f, 0f, 0f, 0f, sz, 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 Translation(Matrix9A a)
	{
		float v = a.m[2, 1];
		float v2 = a.m[2, 0];
		float v3 = a.m[1, 1];
		float v4 = a.m[1, 0];
		float v5 = a.m[0, 1];
		float v6 = a.m[0, 0];
		return new Matrix16(v6, v5, 0f, 0f, v4, v3, 0f, 0f, 0f, 0f, 1f, 0f, v2, v, 0f, 1f);
	}

	public static Matrix16 Translation(Point3D pt)
	{
		return Translation(pt.X, pt.Y, pt.Z);
	}

	public static Matrix16 Translation(float tx, float ty, float tz)
	{
		return new Matrix16(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, tx, ty, tz, 1f);
	}

	public static Matrix16 RotationAboutX(float angle)
	{
		float num = global::_003CModule_003E.cosf(angle);
		float num2 = global::_003CModule_003E.sinf(angle);
		return new Matrix16(1f, 0f, 0f, 0f, 0f, num, num2, 0f, 0f, 0f - num2, num, 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 RotationAboutY(float angle)
	{
		float num = global::_003CModule_003E.cosf(angle);
		float num2 = global::_003CModule_003E.sinf(angle);
		return new Matrix16(num, 0f, 0f - num2, 0f, 0f, 1f, 0f, 0f, num2, 0f, num, 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 RotationAboutZ(float angle)
	{
		float num = global::_003CModule_003E.cosf(angle);
		float num2 = global::_003CModule_003E.sinf(angle);
		return new Matrix16(num, num2, 0f, 0f, 0f - num2, num, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 RotationAboutXYZ(float angleX, float angleY, float angleZ)
	{
		float num = global::_003CModule_003E.cosf(angleX);
		float num2 = global::_003CModule_003E.sinf(angleX);
		float num3 = global::_003CModule_003E.cosf(angleY);
		float num4 = global::_003CModule_003E.sinf(angleY);
		float num5 = global::_003CModule_003E.cosf(angleZ);
		float num6 = global::_003CModule_003E.sinf(angleZ);
		double num7 = (double)num4 * (double)num;
		double num8 = (double)num4 * (double)num2;
		return new Matrix16((float)((double)num5 * (double)num3), (float)((double)num6 * (double)num3), 0f - num4, 0f, (float)((double)num5 * num8 - (double)num6 * (double)num), (float)((double)num5 * (double)num + (double)num6 * num8), (float)((double)num3 * (double)num2), 0f, (float)((double)num6 * (double)num2 + (double)num5 * num7), (float)((double)num6 * num7 - (double)num5 * (double)num2), (float)((double)num3 * (double)num), 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 RotationAboutVector(Point3D v, float angle)
	{
		float num = angle * 0.5f;
		float num2 = num;
		float num3 = global::_003CModule_003E.sinf(num2);
		float num4 = num;
		float num5 = global::_003CModule_003E.cosf(num4);
		float num6 = (float)((double)v.X / (double)num3);
		float num7 = (float)((double)v.Y / (double)num3);
		float num8 = (float)((double)v.Z / (double)num3);
		double num9 = num6;
		float num10 = (float)(num9 * num9);
		float num11 = (float)((double)num7 * (double)num6);
		float num12 = (float)((double)num8 * (double)num6);
		float num13 = (float)((double)num6 * (double)num5);
		double num14 = num7;
		float num15 = (float)(num14 * num14);
		float num16 = (float)((double)num8 * (double)num7);
		float num17 = (float)((double)num7 * (double)num5);
		double num18 = num8;
		float num19 = (float)(num18 * num18);
		float num20 = (float)((double)num8 * (double)num5);
		return new Matrix16((float)(1.0 - ((double)num19 + (double)num15) * 2.0), (float)(((double)num11 - (double)num20) * 2.0), (float)(((double)num17 + (double)num12) * 2.0), 0f, (float)(((double)num20 + (double)num11) * 2.0), (float)(1.0 - ((double)num19 + (double)num10) * 2.0), (float)(((double)num16 - (double)num13) * 2.0), 0f, (float)(((double)num12 - (double)num17) * 2.0), (float)(((double)num16 + (double)num13) * 2.0), (float)(1.0 - ((double)num15 + (double)num10) * 2.0), 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 Shear(float sx, float sy)
	{
		return new Matrix16(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, sx, sy, 1f, 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 Skew(float sxy, float sxz, float syx, float syz)
	{
		return new Matrix16(1f, syx, 0f, 0f, sxy, 1f, 0f, 0f, sxz, syz, 1f, 0f, 0f, 0f, 0f, 1f);
	}

	public static Matrix16 SceneFromRect(Rect r, int imageWidth, int imageHeight)
	{
		float num = imageWidth;
		float num2 = imageHeight;
		float v = (float)((double)r.Width / (double)num);
		float v2 = (float)((double)r.Height / (double)num2);
		double num3 = (double)r.Left / (double)num * 2.0;
		float v3 = (float)(num3 - (1.0 - (double)r.Width / (double)num));
		double num4 = (double)r.Top / (double)num2 * 2.0;
		float num5 = (float)(num4 - (1.0 - (double)r.Height / (double)num2));
		return new Matrix16(v, 0f, 0f, 0f, 0f, v2, 0f, 0f, 0f, 0f, 1f, 0f, v3, 0f - num5, 0f, 1f);
	}

	public Matrix16(Matrix9A matrix9A)
	{
		m = new float[4, 4];
		float num = matrix9A.m[0, 0];
		m[0, 0] = num;
		float num2 = matrix9A.m[0, 1];
		m[0, 1] = num2;
		m[0, 2] = 0f;
		m[0, 3] = 0f;
		float num3 = matrix9A.m[1, 0];
		m[1, 0] = num3;
		float num4 = matrix9A.m[1, 1];
		m[1, 1] = num4;
		m[1, 2] = 0f;
		m[1, 3] = 0f;
		m[2, 0] = 0f;
		m[2, 1] = 0f;
		m[2, 2] = 1f;
		m[2, 3] = 0f;
		float num5 = matrix9A.m[2, 0];
		m[3, 0] = num5;
		float num6 = matrix9A.m[2, 1];
		m[3, 1] = num6;
		m[3, 2] = 0f;
		m[3, 3] = 1f;
	}

	public Matrix16(float v00, float v01, float v02, float v03, float v10, float v11, float v12, float v13, float v20, float v21, float v22, float v23, float v30, float v31, float v32, float v33)
	{
		(m = new float[4, 4])[0, 0] = v00;
		m[0, 1] = v01;
		m[0, 2] = v02;
		m[0, 3] = v03;
		m[1, 0] = v10;
		m[1, 1] = v11;
		m[1, 2] = v12;
		m[1, 3] = v13;
		m[2, 0] = v20;
		m[2, 1] = v21;
		m[2, 2] = v22;
		m[2, 3] = v23;
		m[3, 0] = v30;
		m[3, 1] = v31;
		m[3, 2] = v32;
		m[3, 3] = v33;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(Matrix16 a, Matrix16 b)
	{
		float right = b.m[0, 0];
		float left = a.m[0, 0];
		int num;
		if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left, right))
		{
			float right2 = b.m[0, 1];
			float left2 = a.m[0, 1];
			if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left2, right2))
			{
				float right3 = b.m[0, 2];
				float left3 = a.m[0, 2];
				if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left3, right3))
				{
					float right4 = b.m[0, 3];
					float left4 = a.m[0, 3];
					if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left4, right4))
					{
						float right5 = b.m[1, 0];
						float left5 = a.m[1, 0];
						if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left5, right5))
						{
							float right6 = b.m[1, 1];
							float left6 = a.m[1, 1];
							if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left6, right6))
							{
								float right7 = b.m[1, 2];
								float left7 = a.m[1, 2];
								if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left7, right7))
								{
									float right8 = b.m[1, 3];
									float left8 = a.m[1, 3];
									if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left8, right8))
									{
										float right9 = b.m[2, 0];
										float left9 = a.m[2, 0];
										if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left9, right9))
										{
											float right10 = b.m[2, 1];
											float left10 = a.m[2, 1];
											if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left10, right10))
											{
												float right11 = b.m[2, 2];
												float left11 = a.m[2, 2];
												if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left11, right11))
												{
													float right12 = b.m[2, 3];
													float left12 = a.m[2, 3];
													if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left12, right12))
													{
														float right13 = b.m[3, 0];
														float left13 = a.m[3, 0];
														if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left13, right13))
														{
															float right14 = b.m[3, 1];
															float left14 = a.m[3, 1];
															if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left14, right14))
															{
																float right15 = b.m[3, 2];
																float left15 = a.m[3, 2];
																if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left15, right15))
																{
																	float right16 = b.m[3, 3];
																	float left16 = a.m[3, 3];
																	if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left16, right16))
																	{
																		num = 1;
																		goto IL_02b7;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		num = 0;
		goto IL_02b7;
		IL_02b7:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(Matrix16 a, Matrix16 b)
	{
		return !(a == b);
	}

	public static Matrix16 operator *(Matrix16 a, Matrix16 b)
	{
		Matrix16 matrix = new Matrix16(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);
		int num = 0;
		do
		{
			double num2 = a.m[num, 1];
			double num3 = (double)b.m[1, 0] * num2;
			double num4 = a.m[num, 0];
			double num5 = (double)b.m[0, 0] * num4 + num3;
			double num6 = a.m[num, 2];
			double num7 = (double)b.m[2, 0] * num6 + num5;
			double num8 = a.m[num, 3];
			matrix.m[num, 0] = (float)((double)b.m[3, 0] * num8 + num7);
			double num9 = a.m[num, 1];
			double num10 = (double)b.m[1, 1] * num9;
			double num11 = a.m[num, 0];
			double num12 = (double)b.m[0, 1] * num11 + num10;
			double num13 = a.m[num, 2];
			double num14 = (double)b.m[2, 1] * num13 + num12;
			double num15 = a.m[num, 3];
			matrix.m[num, 1] = (float)((double)b.m[3, 1] * num15 + num14);
			double num16 = a.m[num, 1];
			double num17 = (double)b.m[1, 2] * num16;
			double num18 = a.m[num, 0];
			double num19 = (double)b.m[0, 2] * num18 + num17;
			double num20 = a.m[num, 2];
			double num21 = (double)b.m[2, 2] * num20 + num19;
			double num22 = a.m[num, 3];
			matrix.m[num, 2] = (float)((double)b.m[3, 2] * num22 + num21);
			double num23 = a.m[num, 1];
			double num24 = (double)b.m[1, 3] * num23;
			double num25 = a.m[num, 0];
			double num26 = (double)b.m[0, 3] * num25 + num24;
			double num27 = a.m[num, 2];
			double num28 = (double)b.m[2, 3] * num27 + num26;
			double num29 = a.m[num, 3];
			matrix.m[num, 3] = (float)((double)b.m[3, 3] * num29 + num28);
			num++;
		}
		while (num < 4);
		return matrix;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool HasAffineOffset()
	{
		float left = m[3, 0];
		int num;
		if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left, 0f))
		{
			float left2 = m[3, 1];
			if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left2, 0f))
			{
				float left3 = m[3, 2];
				if (global::_003CModule_003E.Microsoft_002EOffice_002EGraphics_002EFEqualTo(left3, 0f))
				{
					num = 0;
					goto IL_0057;
				}
			}
		}
		num = 1;
		goto IL_0057;
		IL_0057:
		return (byte)num != 0;
	}

	public Point3D GetAffineOffset()
	{
		float z = m[3, 2];
		float y = m[3, 1];
		float x = m[3, 0];
		System.Runtime.CompilerServices.Unsafe.SkipInit(out Point3D result);
		result.X = x;
		result.Y = y;
		result.Z = z;
		return result;
	}

	internal unsafe Gfx.Matrix16* GetInternal(Gfx.Matrix16* P_0)
	{
		float num = m[3, 3];
		float num2 = m[3, 2];
		float num3 = m[3, 1];
		float num4 = m[3, 0];
		float num5 = m[2, 3];
		float num6 = m[2, 2];
		float num7 = m[2, 1];
		float num8 = m[2, 0];
		float num9 = m[1, 3];
		float num10 = m[1, 2];
		float num11 = m[1, 1];
		float num12 = m[1, 0];
		float num13 = m[0, 3];
		float num14 = m[0, 2];
		float num15 = m[0, 1];
		*(float*)P_0 = m[0, 0];
		*(float*)((ulong)(nint)P_0 + 4uL) = num15;
		*(float*)((ulong)(nint)P_0 + 8uL) = num14;
		*(float*)((ulong)(nint)P_0 + 12uL) = num13;
		*(float*)((ulong)(nint)P_0 + 16uL) = num12;
		*(float*)((ulong)(nint)P_0 + 20uL) = num11;
		*(float*)((ulong)(nint)P_0 + 24uL) = num10;
		*(float*)((ulong)(nint)P_0 + 28uL) = num9;
		*(float*)((ulong)(nint)P_0 + 32uL) = num8;
		*(float*)((ulong)(nint)P_0 + 36uL) = num7;
		*(float*)((ulong)(nint)P_0 + 40uL) = num6;
		*(float*)((ulong)(nint)P_0 + 44uL) = num5;
		*(float*)((ulong)(nint)P_0 + 48uL) = num4;
		*(float*)((ulong)(nint)P_0 + 52uL) = num3;
		*(float*)((ulong)(nint)P_0 + 56uL) = num2;
		*(float*)((ulong)(nint)P_0 + 60uL) = num;
		return P_0;
	}

	internal unsafe static Matrix16 MakeExternal(Gfx.Matrix16* gelMatix)
	{
		return new Matrix16(*(float*)gelMatix, *(float*)((ulong)(nint)gelMatix + 4uL), *(float*)((ulong)(nint)gelMatix + 8uL), *(float*)((ulong)(nint)gelMatix + 12uL), *(float*)((ulong)(nint)gelMatix + 16uL), *(float*)((ulong)(nint)gelMatix + 20uL), *(float*)((ulong)(nint)gelMatix + 24uL), *(float*)((ulong)(nint)gelMatix + 28uL), *(float*)((ulong)(nint)gelMatix + 32uL), *(float*)((ulong)(nint)gelMatix + 36uL), *(float*)((ulong)(nint)gelMatix + 40uL), *(float*)((ulong)(nint)gelMatix + 44uL), *(float*)((ulong)(nint)gelMatix + 48uL), *(float*)((ulong)(nint)gelMatix + 52uL), *(float*)((ulong)(nint)gelMatix + 56uL), *(float*)((ulong)(nint)gelMatix + 60uL));
	}
}
