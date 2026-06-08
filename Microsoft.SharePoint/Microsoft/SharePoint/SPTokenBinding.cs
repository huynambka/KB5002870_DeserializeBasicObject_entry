using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IPAddressPolicy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001642 RID: 5698
	internal sealed class SPTokenBinding
	{
		// Token: 0x0600E7E0 RID: 59360 RVA: 0x005AF593 File Offset: 0x005AD793
		private SPTokenBinding()
		{
		}

		// Token: 0x170046C1 RID: 18113
		// (get) Token: 0x0600E7E1 RID: 59361 RVA: 0x005AF59C File Offset: 0x005AD79C
		public static SPTokenBinding Current
		{
			get
			{
				SPTokenBinding sptokenBinding = new SPTokenBinding();
				if (SPTokenBinding.IsAfdRequest())
				{
					sptokenBinding = SPTokenBinding.CreateBindingFromAfdHeader();
				}
				else if (SPTokenBinding.ShouldUseDotNetApis)
				{
					sptokenBinding = SPTokenBinding.CreateBindingFromNonAfdHeaderWithDotNet();
				}
				else
				{
					sptokenBinding = SPTokenBinding.CreateBindingFromNonAfdHeaderWithoutDotNet();
				}
				return sptokenBinding;
			}
		}

		// Token: 0x170046C2 RID: 18114
		// (get) Token: 0x0600E7E2 RID: 59362 RVA: 0x005AF5D4 File Offset: 0x005AD7D4
		// (set) Token: 0x0600E7E3 RID: 59363 RVA: 0x005AF5F5 File Offset: 0x005AD7F5
		public string TokenBindingIdString
		{
			get
			{
				if (this.m_TokenBindingIdString == null)
				{
					this.m_TokenBindingIdString = Convert.ToBase64String(this.TokenBindingId);
				}
				return this.m_TokenBindingIdString;
			}
			private set
			{
				this.m_TokenBindingIdString = value;
			}
		}

		// Token: 0x170046C3 RID: 18115
		// (get) Token: 0x0600E7E4 RID: 59364 RVA: 0x005AF5FE File Offset: 0x005AD7FE
		// (set) Token: 0x0600E7E5 RID: 59365 RVA: 0x005AF606 File Offset: 0x005AD806
		private byte[] TokenBindingId { get; set; }

		// Token: 0x170046C4 RID: 18116
		// (get) Token: 0x0600E7E6 RID: 59366 RVA: 0x005AF60F File Offset: 0x005AD80F
		private static bool ShouldUseDotNetApis
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E7E7 RID: 59367 RVA: 0x005AF614 File Offset: 0x005AD814
		public bool IsTokenBindingIdValidForRequest(string tokenBindingId)
		{
			bool flag;
			if (string.IsNullOrWhiteSpace(tokenBindingId))
			{
				flag = string.IsNullOrWhiteSpace(this.TokenBindingIdString);
			}
			else
			{
				ULS.SendTraceTag(36984772U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Monitorable, "Evaluating non-empty token binding ID from incoming cookie.");
				flag = string.CompareOrdinal(this.TokenBindingIdString, tokenBindingId) == 0;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthzenEnforceTokenBinding))
			{
				ULS.SendTraceTag(36832327U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "IsTokenBindingIdValidForRequest: AuthzenEnforceTokenBinding is not enabled, setting result to true. Previous result: '{0}'.", new object[] { flag });
				flag = true;
			}
			else if (!flag && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenEnforceFuzzyTokenBinding))
			{
				flag = this.EvaluateForFuzzyEnforcementOverride(tokenBindingId);
				ULS.SendTraceTag(36984773U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "IsTokenBindingIdValidForRequest: AuthzenEnforceTokenBinding fuzzy enforcement is enabled. Result:'{0}'.", new object[] { flag });
			}
			if (flag)
			{
				ULS.SendTraceTag(36763351U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Header and cookie TokenBindingIds match. Header: '<name>{0}</name>', Cookie: '<name>{1}</name>'.", new object[]
				{
					this.TokenBindingIdString ?? "Null",
					tokenBindingId ?? "Null"
				});
			}
			else
			{
				ULS.SendTraceTag(36763352U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Monitorable, "Header and cookie TokenBindingIds do not match. Header: '<name>{0}</name>', Cookie: '<name>{1}</name>'.", new object[]
				{
					this.TokenBindingIdString ?? "Null",
					tokenBindingId ?? "Null"
				});
			}
			return flag;
		}

		// Token: 0x0600E7E8 RID: 59368 RVA: 0x005AF758 File Offset: 0x005AD958
		private bool EvaluateForFuzzyEnforcementOverride(string tokenBindingId)
		{
			bool flag = false;
			if (!string.IsNullOrWhiteSpace(tokenBindingId) && !string.IsNullOrWhiteSpace(this.TokenBindingIdString))
			{
				ULS.SendTraceTag(36984774U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "EvaluateForFuzzyEnforcement: Both the cookie and the request TokenBindingIds are non-null, not overriding enforcement.");
			}
			else
			{
				ULS.SendTraceTag(36984775U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Monitorable, "EvaluateForFuzzyEnforcement: One of the cookie or request TokenBindingIds are null or empty, enforcement should be overrriden.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600E7E9 RID: 59369 RVA: 0x005AF7B0 File Offset: 0x005AD9B0
		private static SPTokenBinding CreateBindingFromAfdHeader()
		{
			SPTokenBinding sptokenBinding = new SPTokenBinding();
			try
			{
				sptokenBinding.TokenBindingIdString = SPTokenBinding.GetTokenBindingHeader(SPTokenBindingHeaderType.SecProvidedTokenBinding);
				if (string.IsNullOrEmpty(sptokenBinding.TokenBindingIdString))
				{
					ULS.SendTraceTag(36832328U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "No Sec-Provided-Token-Binding header found on Azure Front Door request.");
				}
				else
				{
					sptokenBinding.TokenBindingId = Convert.FromBase64String(sptokenBinding.TokenBindingIdString);
					ULS.SendTraceTag(36763348U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Created SPTokenBinding from Sec-Provided-Token-Binding header. TokenBindingHeader: '<name>{0}</name>'.", new object[] { sptokenBinding.TokenBindingIdString });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36984776U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Exception retrieving Sec-Provided-Token-Binding header value. Exception: '{0}'.", new object[] { ex });
			}
			return sptokenBinding;
		}

		// Token: 0x0600E7EA RID: 59370 RVA: 0x005AF864 File Offset: 0x005ADA64
		private static SPTokenBinding CreateBindingFromNonAfdHeaderWithDotNet()
		{
			HttpContext httpContext = HttpContext.Current;
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(36832329U), ULSCat.msoulscat_WSS_TokenBinding, "context", httpContext);
			SPTokenBinding sptokenBinding = new SPTokenBinding();
			ULS.SendTraceTag(36832330U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Created SPTokenBinding from .NET APIs.");
			return sptokenBinding;
		}

		// Token: 0x0600E7EB RID: 59371 RVA: 0x005AF8B0 File Offset: 0x005ADAB0
		private static SPTokenBinding CreateBindingFromNonAfdHeaderWithoutDotNet()
		{
			SPTokenBinding sptokenBinding = new SPTokenBinding();
			SPTokenBindingId sptokenBindingId = default(SPTokenBindingId);
			try
			{
				string tokenBindingHeader = SPTokenBinding.GetTokenBindingHeader(SPTokenBindingHeaderType.SecTokenBinding);
				if (string.IsNullOrEmpty(tokenBindingHeader))
				{
					ULS.SendTraceTag(36832331U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Sec-Token-Binding header is null or empty.");
					return sptokenBinding;
				}
				int num = 0;
				byte[] array = SPTokenBinding.UnpackHeader(tokenBindingHeader);
				if (array.Length < 6)
				{
					ULS.SendTraceTag(36832332U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Sec-Token-Binding header length is too short to even contain a full set of metadata. Header length: '{0}'.", new object[] { array.Length });
					throw new InvalidOperationException();
				}
				SPTokenBinding.GetAndValidateTokenBindingMessageLength(array, num);
				num += 2;
				SPTokenBinding.ValidateTokenBindingType(array, num++);
				sptokenBindingId.KeyParameters = SPTokenBinding.GetAndValidateKeyParameters(array, num++);
				sptokenBindingId.KeyLength = SPTokenBinding.GetAndValidateKeyLength(array, num);
				num += 2;
				sptokenBindingId.PublicKey = new byte[(int)sptokenBindingId.KeyLength];
				Array.Copy(array, num, sptokenBindingId.PublicKey, 0, (int)sptokenBindingId.KeyLength);
				sptokenBinding.TokenBindingId = SPTokenBinding.GetTokenBindingIdBytes(sptokenBindingId);
				ULS.SendTraceTag(36763349U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Created SPTokenBinding from Sec-Token-Binding header.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36832333U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Exception parsing Sec-Token-Binding header. Exception: '{0}'.", new object[] { ex.ToString() });
			}
			return sptokenBinding;
		}

		// Token: 0x0600E7EC RID: 59372 RVA: 0x005AFA0C File Offset: 0x005ADC0C
		private static short GetAndValidateTokenBindingMessageLength(byte[] rawHeader, int cursor)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832335U), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
			if (rawHeader.Length < cursor + 2)
			{
				ULS.SendTraceTag(36832336U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "GetAndValidateTokenBindingLength: rawHeader is too short to contain token binding length field. Length: '{0}', Cursor:'{1}'.", new object[] { rawHeader.Length, cursor });
				throw new InvalidOperationException();
			}
			byte[] array = new byte[]
			{
				rawHeader[cursor],
				rawHeader[cursor + 1]
			};
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			short num = BitConverter.ToInt16(array, 0);
			if ((int)(num + 2) != rawHeader.Length)
			{
				ULS.SendTraceTag(36832337U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "The raw header bytes are not the correct length. Raw Header Length: '{0}', Given Length: '{1}'.", new object[] { rawHeader.Length, num });
				throw new InvalidOperationException();
			}
			return num;
		}

		// Token: 0x0600E7ED RID: 59373 RVA: 0x005AFAE8 File Offset: 0x005ADCE8
		private static void ValidateTokenBindingType(byte[] rawHeader, int cursor)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832338U), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
			if (rawHeader.Length < cursor + 1)
			{
				ULS.SendTraceTag(36832339U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "ValidateTokenBindingType: rawHeader is too short to contain the token binding type field. Length: '{0}', Cursor: '{1}'", new object[] { rawHeader.Length, cursor });
				throw new InvalidOperationException();
			}
			byte b = rawHeader[cursor];
			if (!Enum.IsDefined(typeof(SPTokenBindingType), b))
			{
				ULS.SendTraceTag(36832340U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Value for TokenBindingType in the header is invalid.");
				throw new InvalidOperationException();
			}
			if (b == 1)
			{
				ULS.SendTraceTag(36832341U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Header indicates referred TokenBindingType which is unsupported.");
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(36832342U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Header indicates provided TokenBindingType.");
		}

		// Token: 0x0600E7EE RID: 59374 RVA: 0x005AFBBC File Offset: 0x005ADDBC
		private static SPKeyParameters GetAndValidateKeyParameters(byte[] rawHeader, int cursor)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832343U), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
			if (rawHeader.Length < cursor + 1)
			{
				ULS.SendTraceTag(36832344U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "GetAndValidateKeyParameters: rawHeader is too short to contain the key parameters. Length: '{0}', Cursor: '{1}'.", new object[] { rawHeader.Length, cursor });
				throw new InvalidOperationException();
			}
			byte b = rawHeader[cursor];
			if (!Enum.IsDefined(typeof(SPKeyParameters), b))
			{
				ULS.SendTraceTag(36832345U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "Value for Key parameters in the header is invalid.");
				throw new InvalidOperationException();
			}
			return (SPKeyParameters)b;
		}

		// Token: 0x0600E7EF RID: 59375 RVA: 0x005AFC5C File Offset: 0x005ADE5C
		private static short GetAndValidateKeyLength(byte[] rawHeader, int cursor)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832346U), ULSCat.msoulscat_WSS_TokenBinding, "rawHeader", rawHeader);
			if (rawHeader.Length <= cursor + 2)
			{
				ULS.SendTraceTag(36832347U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "GetAndValidateKeyLength: rawHeader is too short to contain the key length parameter and at least one byte of public key. Length: '{0}', Cursor: '{1}'.", new object[] { rawHeader.Length, cursor });
				throw new InvalidOperationException();
			}
			byte[] array = new byte[]
			{
				rawHeader[cursor],
				rawHeader[cursor + 1]
			};
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			short num = BitConverter.ToInt16(array, 0);
			cursor += 2;
			if (cursor + (int)num > rawHeader.Length)
			{
				ULS.SendTraceTag(36832348U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Unexpected, "The header byte array is too short for the indicated key length. Key length: '{0}', Bytes left: '{1}'.", new object[]
				{
					num,
					rawHeader.Length - cursor
				});
				throw new InvalidOperationException();
			}
			return num;
		}

		// Token: 0x0600E7F0 RID: 59376 RVA: 0x005AFD40 File Offset: 0x005ADF40
		private static string GetTokenBindingHeader(SPTokenBindingHeaderType headerType)
		{
			SPArgumentHelper.LogAndThrowOnDefaultValue<SPTokenBindingHeaderType>(TaggingUtilities.ReserveTag(36832349U), ULSCat.msoulscat_WSS_TokenBinding, "headerType", headerType);
			HttpContext httpContext = HttpContext.Current;
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(36832350U), ULSCat.msoulscat_WSS_TokenBinding, "context", httpContext);
			string text = string.Empty;
			if (headerType == SPTokenBindingHeaderType.SecProvidedTokenBinding)
			{
				text = httpContext.Request.Headers["Sec-Provided-Token-Binding-ID"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "AgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx/FWT/mOBaH4MAceLa0bp70=";
					ULS.SendTraceTag(36832351U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Using hard coded Sec-Provided-Token-Binding header.");
				}
				ULS.SendTraceTag(36832352U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Using Sec-Provided-Token-Binding header. Header: '<name>{0}</name>'.", new object[] { text });
			}
			else if (headerType == SPTokenBindingHeaderType.SecTokenBinding)
			{
				text = httpContext.Request.Headers["Sec-Token-Binding"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "AIkAAgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx_FWT_mOBaH4MAceLa0bp70AQHbXReiavBcIikIXNf3l0VzpZTEUr-o_wOn_jWhZ4AOZHNh3NqidnX6B22oRCsnankQpOW4zEx1Vafq23-ckYzsAAA";
					ULS.SendTraceTag(36832353U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Verbose, "Using hard coded Sec-Token-Binding header.");
				}
				ULS.SendTraceTag(36832354U, ULSCat.msoulscat_WSS_TokenBinding, ULSTraceLevel.Medium, "Using Sec-Token-Binding header. Header: '<name>{0}</name>'.", new object[] { text });
			}
			return text;
		}

		// Token: 0x0600E7F1 RID: 59377 RVA: 0x005AFE50 File Offset: 0x005AE050
		private static bool IsAfdRequest()
		{
			HttpContext httpContext = HttpContext.Current;
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(36832355U), ULSCat.msoulscat_WSS_TokenBinding, "context", httpContext);
			return SPIPAddressPolicy.IsEdgeRequest(httpContext.Request.ServerVariables["REMOTE_ADDR"]);
		}

		// Token: 0x0600E7F2 RID: 59378 RVA: 0x005AFE98 File Offset: 0x005AE098
		private static byte[] UnpackHeader(string header)
		{
			SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(36832384U), ULSCat.msoulscat_WSS_TokenBinding, "header", header);
			header = header.Replace('-', '+').Replace('_', '/');
			header = header.PadRight(header.Length + (4 - header.Length % 4) % 4, '=');
			return Convert.FromBase64String(header);
		}

		// Token: 0x0600E7F3 RID: 59379 RVA: 0x005AFEF8 File Offset: 0x005AE0F8
		private static byte[] GetTokenBindingIdBytes(SPTokenBindingId bindingId)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832385U), ULSCat.msoulscat_WSS_TokenBinding, "KeyParameters", bindingId.KeyParameters);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832386U), ULSCat.msoulscat_WSS_TokenBinding, "KeyLength", bindingId.KeyLength);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36832387U), ULSCat.msoulscat_WSS_TokenBinding, "PublicKey", bindingId.PublicKey);
			byte[] array = new byte[(int)(3 + bindingId.KeyLength)];
			byte[] bytes = BitConverter.GetBytes(bindingId.KeyLength);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			array[0] = (byte)bindingId.KeyParameters;
			Array.Copy(bytes, 0, array, 1, bytes.Length);
			Array.Copy(bindingId.PublicKey, 0, array, 3, (int)bindingId.KeyLength);
			return array;
		}

		// Token: 0x040091E0 RID: 37344
		public const string SecTokenBindingHeaderKey = "Sec-Token-Binding";

		// Token: 0x040091E1 RID: 37345
		public const string SecProvidedTokenBindingIDHeaderKey = "Sec-Provided-Token-Binding-ID";

		// Token: 0x040091E2 RID: 37346
		private const string AfdRemoteIpKey = "REMOTE_ADDR";

		// Token: 0x040091E3 RID: 37347
		private const string HardCodedTokenBindingIdHeader = "AIkAAgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx_FWT_mOBaH4MAceLa0bp70AQHbXReiavBcIikIXNf3l0VzpZTEUr-o_wOn_jWhZ4AOZHNh3NqidnX6B22oRCsnankQpOW4zEx1Vafq23-ckYzsAAA";

		// Token: 0x040091E4 RID: 37348
		private const string HardCodedAfdTokenBindingIdHeader = "AgBBQP6wtq9QgnTQgBaITpLrRJpy64mglw6XwdOGTJ2p4K8XnYbw7c5Zc83HtP1YbMJOx/FWT/mOBaH4MAceLa0bp70=";

		// Token: 0x040091E5 RID: 37349
		private string m_TokenBindingIdString;
	}
}
