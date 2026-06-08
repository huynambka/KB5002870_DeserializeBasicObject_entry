using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security;
using Microsoft.AnalysisServices.AdomdServer;
using Microsoft.InfoNav.ASHost.NaturalLanguageServices;

internal class PCManagedNLPUtils
{
	public unsafe static Guid GetManagedGuid(global::_GUID* in_guid)
	{
		return new Guid(*(uint*)in_guid, *(ushort*)((ulong)(nint)in_guid + 4uL), *(ushort*)((ulong)(nint)in_guid + 6uL), *(byte*)((ulong)(nint)in_guid + 8uL), *(byte*)((ulong)(nint)in_guid + 9uL), *(byte*)((ulong)(nint)in_guid + 10uL), *(byte*)((ulong)(nint)in_guid + 11uL), *(byte*)((ulong)(nint)in_guid + 12uL), *(byte*)((ulong)(nint)in_guid + 13uL), *(byte*)((ulong)(nint)in_guid + 14uL), *(byte*)((ulong)(nint)in_guid + 15uL));
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public static NaturalLanguageServicesHostException TranslateException(AdomdException in_mpException)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		if (in_mpException == null)
		{
			return null;
		}
		int hR = in_mpException.HR;
		if (hR <= -1055129598)
		{
			if (hR == -1055129598)
			{
				goto IL_00a4;
			}
			if (hR <= -1056308849)
			{
				if (hR == -1056308849 || hR == -1056833463 || (hR > -1056767999 && (hR <= -1056767997 || hR == -1056767992)))
				{
					goto IL_00cc;
				}
			}
			else
			{
				if (hR == -1056178127 || hR == -1056112638)
				{
					goto IL_00c4;
				}
				if (hR == -1055784828)
				{
					goto IL_00a4;
				}
			}
		}
		else
		{
			if (hR <= -1053294584)
			{
				if (hR != -1053294584 && hR != -1055129596)
				{
					if (hR == -1055129595)
					{
						goto IL_00cc;
					}
					if ((uint)(hR + 1055129590) > 1u)
					{
						goto IL_00d4;
					}
				}
				goto IL_00a4;
			}
			if (hR >= -1052901375)
			{
				if (hR <= -1052901374)
				{
					goto IL_00cc;
				}
				if (hR == 16777216)
				{
					goto IL_00c4;
				}
			}
		}
		goto IL_00d4;
		IL_00cc:
		return (NaturalLanguageServicesHostException)new NaturalLanguageServicesHostOutOfMemoryException((string)null, (Exception)in_mpException);
		IL_00c4:
		return (NaturalLanguageServicesHostException)new NaturalLanguageServicesHostTimeoutException((string)null, (Exception)in_mpException);
		IL_00a4:
		return (NaturalLanguageServicesHostException)new NaturalLanguageServicesHostCancellationException((string)null, (Exception)in_mpException);
		IL_00d4:
		return null;
	}

	public unsafe static string EscapeEntitySetName(string in_strEntitySetReferenceName)
	{
		return new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13ODFOLHGE_0040_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)) + in_strEntitySetReferenceName.Replace(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13ODFOLHGE_0040_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)), new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15GJHBPMFF_0040_003F_0024AA_003F8_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040))) + new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13ODFOLHGE_0040_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040));
	}

	public unsafe static string EscapePropertyName(string in_strPropertyReferenceName)
	{
		return new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)) + in_strPropertyReferenceName.Replace(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13OHNMPHJM_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040)), new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15MHEKJCAK_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040))) + new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13OHNMPHJM_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040));
	}

	public unsafe static string EscapeStringValue(string in_strValue)
	{
		return new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13NEIAEHFG_0040_003F_0024AA_003F_0024CC_003F_0024AA_003F_0024AA_0040)) + in_strValue.Replace(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13NEIAEHFG_0040_003F_0024AA_003F_0024CC_003F_0024AA_003F_0024AA_0040)), new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15OGCJNNE_0040_003F_0024AA_003F_0024CC_003F_0024AA_003F_0024CC_003F_0024AA_003F_0024AA_0040))) + new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13NEIAEHFG_0040_003F_0024AA_003F_0024CC_003F_0024AA_003F_0024AA_0040));
	}
}
