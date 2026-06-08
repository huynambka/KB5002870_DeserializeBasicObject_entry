using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IPAddressPolicy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPTokenBinding
{
	public const string SecTokenBindingHeaderKey = "Sec-Token-Binding";

	public const string SecProvidedTokenBindingIDHeaderKey = "Sec-Provided-Token-Binding-ID";

	private const string AfdRemoteIpKey = "REMOTE_ADDR";

	private const string HardCodedTokenBindingIdHeader = "AIkAAgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx_FWT_mOBaH4MAceLa0bp70AQHbXReiavBcIikIXNf3l0VzpZTEUr-o_wOn_jWhZ4AOZHNh3NqidnX6B22oRCsnankQpOW4zEx1Vafq23-ckYzsAAA";

	private const string HardCodedAfdTokenBindingIdHeader = "AgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx/FWT/mOBaH4MAceLa0bp70=";

	private string m_TokenBindingIdString;

	public static SPTokenBinding Current
	{
		get
		{
			SPTokenBinding sPTokenBinding = new SPTokenBinding();
			if (IsAfdRequest())
			{
				return CreateBindingFromAfdHeader();
			}
			if (ShouldUseDotNetApis)
			{
				return CreateBindingFromNonAfdHeaderWithDotNet();
			}
			return CreateBindingFromNonAfdHeaderWithoutDotNet();
		}
	}

	public string TokenBindingIdString
	{
		get
		{
			if (m_TokenBindingIdString == null)
			{
				m_TokenBindingIdString = Convert.ToBase64String(TokenBindingId);
			}
			return m_TokenBindingIdString;
		}
		private set
		{
			m_TokenBindingIdString = value;
		}
	}

	private byte[] TokenBindingId { get; set; }

	private static bool ShouldUseDotNetApis => false;

	private SPTokenBinding()
	{
	}

	public bool IsTokenBindingIdValidForRequest(string tokenBindingId)
	{
		bool flag = false;
		if (string.IsNullOrWhiteSpace(tokenBindingId))
		{
			flag = string.IsNullOrWhiteSpace(TokenBindingIdString);
		}
		else
		{
			ULS.SendTraceTag(36984772u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Monitorable, "Evaluating non-empty token binding ID from incoming cookie.");
			flag = string.CompareOrdinal(TokenBindingIdString, tokenBindingId) == 0;
		}
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthzenEnforceTokenBinding))
		{
			ULS.SendTraceTag(36832327u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "IsTokenBindingIdValidForRequest: AuthzenEnforceTokenBinding is not enabled, setting result to true. Previous result: '{0}'.", flag);
			flag = true;
		}
		else if (!flag && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnforceFuzzyTokenBinding))
		{
			flag = EvaluateForFuzzyEnforcementOverride(tokenBindingId);
			ULS.SendTraceTag(36984773u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "IsTokenBindingIdValidForRequest: AuthzenEnforceTokenBinding fuzzy enforcement is enabled. Result:'{0}'.", flag);
		}
		if (flag)
		{
			ULS.SendTraceTag(36763351u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Header and cookie TokenBindingIds match. Header: '<name>{0}</name>', Cookie: '<name>{1}</name>'.", TokenBindingIdString ?? "Null", tokenBindingId ?? "Null");
		}
		else
		{
			ULS.SendTraceTag(36763352u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Monitorable, "Header and cookie TokenBindingIds do not match. Header: '<name>{0}</name>', Cookie: '<name>{1}</name>'.", TokenBindingIdString ?? "Null", tokenBindingId ?? "Null");
		}
		return flag;
	}

	private bool EvaluateForFuzzyEnforcementOverride(string tokenBindingId)
	{
		bool result = false;
		if (!string.IsNullOrWhiteSpace(tokenBindingId) && !string.IsNullOrWhiteSpace(TokenBindingIdString))
		{
			ULS.SendTraceTag(36984774u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "EvaluateForFuzzyEnforcement: Both the cookie and the request TokenBindingIds are non-null, not overriding enforcement.");
		}
		else
		{
			ULS.SendTraceTag(36984775u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Monitorable, "EvaluateForFuzzyEnforcement: One of the cookie or request TokenBindingIds are null or empty, enforcement should be overrriden.");
			result = true;
		}
		return result;
	}

	private static SPTokenBinding CreateBindingFromAfdHeader()
	{
		SPTokenBinding sPTokenBinding = new SPTokenBinding();
		try
		{
			sPTokenBinding.TokenBindingIdString = GetTokenBindingHeader(SPTokenBindingHeaderType.SecProvidedTokenBinding);
			if (string.IsNullOrEmpty(sPTokenBinding.TokenBindingIdString))
			{
				ULS.SendTraceTag(36832328u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "No Sec-Provided-Token-Binding header found on Azure Front Door request.");
			}
			else
			{
				sPTokenBinding.TokenBindingId = Convert.FromBase64String(sPTokenBinding.TokenBindingIdString);
				ULS.SendTraceTag(36763348u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Created SPTokenBinding from Sec-Provided-Token-Binding header. TokenBindingHeader: '<name>{0}</name>'.", sPTokenBinding.TokenBindingIdString);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36984776u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Exception retrieving Sec-Provided-Token-Binding header value. Exception: '{0}'.", ex);
		}
		return sPTokenBinding;
	}

	private static SPTokenBinding CreateBindingFromNonAfdHeaderWithDotNet()
	{
		HttpContext current = HttpContext.Current;
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(36832329u), ULSCat.msoulscat_WSS_TokenBinding, "context", current);
		SPTokenBinding result = new SPTokenBinding();
		ULS.SendTraceTag(36832330u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Created SPTokenBinding from .NET APIs.");
		return result;
	}

	private static SPTokenBinding CreateBindingFromNonAfdHeaderWithoutDotNet()
	{
		SPTokenBinding sPTokenBinding = new SPTokenBinding();
		SPTokenBindingId bindingId = default(SPTokenBindingId);
		try
		{
			string tokenBindingHeader = GetTokenBindingHeader(SPTokenBindingHeaderType.SecTokenBinding);
			if (string.IsNullOrEmpty(tokenBindingHeader))
			{
				ULS.SendTraceTag(36832331u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Sec-Token-Binding header is null or empty.");
				return sPTokenBinding;
			}
			int num = 0;
			byte[] array = UnpackHeader(tokenBindingHeader);
			if (array.Length < 6)
			{
				ULS.SendTraceTag(36832332u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Sec-Token-Binding header length is too short to even contain a full set of metadata. Header length: '{0}'.", array.Length);
				throw new InvalidOperationException();
			}
			GetAndValidateTokenBindingMessageLength(array, num);
			num += 2;
			ValidateTokenBindingType(array, num++);
			bindingId.KeyParameters = GetAndValidateKeyParameters(array, num++);
			bindingId.KeyLength = GetAndValidateKeyLength(array, num);
			num += 2;
			bindingId.PublicKey = new byte[bindingId.KeyLength];
			Array.Copy(array, num, bindingId.PublicKey, 0, bindingId.KeyLength);
			sPTokenBinding.TokenBindingId = GetTokenBindingIdBytes(bindingId);
			ULS.SendTraceTag(36763349u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Created SPTokenBinding from Sec-Token-Binding header.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36832333u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Exception parsing Sec-Token-Binding header. Exception: '{0}'.", ex.ToString());
		}
		return sPTokenBinding;
	}

	private static short GetAndValidateTokenBindingMessageLength(byte[] rawHeader, int cursor)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832335u), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
		if (rawHeader.Length < cursor + 2)
		{
			ULS.SendTraceTag(36832336u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "GetAndValidateTokenBindingLength: rawHeader is too short to contain token binding length field. Length: '{0}', Cursor:'{1}'.", rawHeader.Length, cursor);
			throw new InvalidOperationException();
		}
		short num = 0;
		byte[] array = new byte[2]
		{
			rawHeader[cursor],
			rawHeader[cursor + 1]
		};
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array);
		}
		num = BitConverter.ToInt16(array, 0);
		if (num + 2 != rawHeader.Length)
		{
			ULS.SendTraceTag(36832337u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "The raw header bytes are not the correct length. Raw Header Length: '{0}', Given Length: '{1}'.", rawHeader.Length, num);
			throw new InvalidOperationException();
		}
		return num;
	}

	private static void ValidateTokenBindingType(byte[] rawHeader, int cursor)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832338u), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
		if (rawHeader.Length < cursor + 1)
		{
			ULS.SendTraceTag(36832339u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "ValidateTokenBindingType: rawHeader is too short to contain the token binding type field. Length: '{0}', Cursor: '{1}'", rawHeader.Length, cursor);
			throw new InvalidOperationException();
		}
		byte b = rawHeader[cursor];
		if (!Enum.IsDefined(typeof(SPTokenBindingType), b))
		{
			ULS.SendTraceTag(36832340u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Value for TokenBindingType in the header is invalid.");
			throw new InvalidOperationException();
		}
		if (b == 1)
		{
			ULS.SendTraceTag(36832341u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Header indicates referred TokenBindingType which is unsupported.");
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(36832342u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Header indicates provided TokenBindingType.");
	}

	private static SPKeyParameters GetAndValidateKeyParameters(byte[] rawHeader, int cursor)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832343u), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
		if (rawHeader.Length < cursor + 1)
		{
			ULS.SendTraceTag(36832344u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "GetAndValidateKeyParameters: rawHeader is too short to contain the key parameters. Length: '{0}', Cursor: '{1}'.", rawHeader.Length, cursor);
			throw new InvalidOperationException();
		}
		byte b = rawHeader[cursor];
		if (!Enum.IsDefined(typeof(SPKeyParameters), b))
		{
			ULS.SendTraceTag(36832345u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Value for Key parameters in the header is invalid.");
			throw new InvalidOperationException();
		}
		return (SPKeyParameters)b;
	}

	private static short GetAndValidateKeyLength(byte[] rawHeader, int cursor)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832346u), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
		if (rawHeader.Length <= cursor + 2)
		{
			ULS.SendTraceTag(36832347u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "GetAndValidateKeyLength: rawHeader is too short to contain the key length parameter and at least one byte of public key. Length: '{0}', Cursor: '{1}'.", rawHeader.Length, cursor);
			throw new InvalidOperationException();
		}
		short num = 0;
		byte[] array = new byte[2]
		{
			rawHeader[cursor],
			rawHeader[cursor + 1]
		};
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(array);
		}
		num = BitConverter.ToInt16(array, 0);
		cursor += 2;
		if (cursor + num > rawHeader.Length)
		{
			ULS.SendTraceTag(36832348u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "The header byte array is too short for the indicated key length. Key length: '{0}', Bytes left: '{1}'.", num, rawHeader.Length - cursor);
			throw new InvalidOperationException();
		}
		return num;
	}

	private static string GetTokenBindingHeader(SPTokenBindingHeaderType headerType)
	{
		SPArgumentHelper.LogAndThrowOnDefaultValue(TaggingUtilities.ReserveTag(36832349u), ULSCat.msoulscat_WSS_TokenBinding, "headerType", headerType);
		HttpContext current = HttpContext.Current;
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(36832350u), ULSCat.msoulscat_WSS_TokenBinding, "context", current);
		string text = string.Empty;
		switch (headerType)
		{
		case SPTokenBindingHeaderType.SecProvidedTokenBinding:
			text = current.Request.Headers["Sec-Provided-Token-Binding-ID"];
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "AgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx/FWT/mOBaH4MAceLa0bp70=";
				ULS.SendTraceTag(36832351u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Using hard coded Sec-Provided-Token-Binding header.");
			}
			ULS.SendTraceTag(36832352u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Using Sec-Provided-Token-Binding header. Header: '<name>{0}</name>'.", text);
			break;
		case SPTokenBindingHeaderType.SecTokenBinding:
			text = current.Request.Headers["Sec-Token-Binding"];
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "AIkAAgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx_FWT_mOBaH4MAceLa0bp70AQHbXReiavBcIikIXNf3l0VzpZTEUr-o_wOn_jWhZ4AOZHNh3NqidnX6B22oRCsnankQpOW4zEx1Vafq23-ckYzsAAA";
				ULS.SendTraceTag(36832353u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Using hard coded Sec-Token-Binding header.");
			}
			ULS.SendTraceTag(36832354u, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Using Sec-Token-Binding header. Header: '<name>{0}</name>'.", text);
			break;
		}
		return text;
	}

	private static bool IsAfdRequest()
	{
		HttpContext current = HttpContext.Current;
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(36832355u), ULSCat.msoulscat_WSS_TokenBinding, "context", current);
		return SPIPAddressPolicy.IsEdgeRequest(current.Request.ServerVariables["REMOTE_ADDR"]);
	}

	private static byte[] UnpackHeader(string header)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(36832384u), ULSCat.msoulscat_WSS_TokenBinding, "header", header);
		header = header.Replace('-', '+').Replace('_', '/');
		header = header.PadRight(header.Length + (4 - header.Length % 4) % 4, '=');
		return Convert.FromBase64String(header);
	}

	private static byte[] GetTokenBindingIdBytes(SPTokenBindingId bindingId)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832385u), ULSCat.msoulscat_WSS_TokenBinding, "KeyParameters", bindingId.KeyParameters);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832386u), ULSCat.msoulscat_WSS_TokenBinding, "KeyLength", bindingId.KeyLength);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832387u), ULSCat.msoulscat_WSS_TokenBinding, "PublicKey", bindingId.PublicKey);
		byte[] array = new byte[3 + bindingId.KeyLength];
		byte[] bytes = BitConverter.GetBytes(bindingId.KeyLength);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(bytes);
		}
		array[0] = (byte)bindingId.KeyParameters;
		Array.Copy(bytes, 0, array, 1, bytes.Length);
		Array.Copy(bindingId.PublicKey, 0, array, 3, bindingId.KeyLength);
		return array;
	}
}
