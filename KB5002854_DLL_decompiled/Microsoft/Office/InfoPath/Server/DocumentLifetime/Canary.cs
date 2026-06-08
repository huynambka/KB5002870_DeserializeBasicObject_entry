using System;
using System.Configuration;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Configuration;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class Canary
{
	internal enum VerificationFailureReason
	{
		NoFailure,
		UnableToVerify,
		TamperedFormat,
		TamperedHash,
		TimedOut
	}

	internal const int SaltSize = 64;

	private const string CanaryCookieName = "_InfoPath_CanaryValue";

	internal const int CanaryTimeoutMinutes = 60;

	private static byte[] _hexValues;

	private Canary()
	{
	}

	internal static SymmetricAlgorithm InitializeEncryptionAlgorythm()
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return null;
		}
		SymmetricAlgorithm symmetricAlgorithm = null;
		byte[] decryptionkey = null;
		string decryptionType = null;
		SecurityContext.RunAsProcess(delegate
		{
			ULS.SendWatsonOnExceptionTag(1831888436u, ULSCat.msoulscat_formservices_runtime, "Could not initialize Canary encryption algorithm", fRethrowException: false, delegate
			{
				Configuration configuration = WebConfigurationManager.OpenWebConfiguration("/");
				if (configuration == null)
				{
					HandleInitializationError(null);
				}
				MachineKeySection machineKeySection = configuration.GetSection("system.web/machineKey") as MachineKeySection;
				if (machineKeySection == null)
				{
					HandleInitializationError(null);
				}
				decryptionkey = HexStringToByteArray(machineKeySection.DecryptionKey);
				decryptionType = machineKeySection.Decryption;
			}, HandleInitializationError, null);
		});
		switch (decryptionType)
		{
		case "3DES":
			symmetricAlgorithm = new TripleDESCryptoServiceProvider();
			break;
		case "DES":
			symmetricAlgorithm = new DESCryptoServiceProvider();
			break;
		case "AES":
			symmetricAlgorithm = new AesManaged();
			break;
		case "Auto":
			symmetricAlgorithm = ((decryptionkey.Length != 8) ? ((SymmetricAlgorithm)new AesManaged()) : ((SymmetricAlgorithm)new DESCryptoServiceProvider()));
			break;
		default:
			HandleInitializationError(null);
			break;
		}
		SetKeyOnSymAlgorithm(symmetricAlgorithm, decryptionkey);
		DestroyByteArray(decryptionkey);
		return symmetricAlgorithm;
	}

	private static void HandleInitializationError(Exception e)
	{
		string text = "Failed to Initialize the encryption algorithm.";
		ULS.SendTraceTag(1831888438u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, text);
		throw new InfoPathException(text);
	}

	private static void HandleVerificationError(VerificationFailureReason reason, Solution solution)
	{
		InfoPathResourceManager.Ids id;
		string output;
		switch (reason)
		{
		case VerificationFailureReason.NoFailure:
			return;
		case VerificationFailureReason.UnableToVerify:
			id = InfoPathResourceManager.Ids.FormInvocationCanaryTampered;
			output = "The Canary could not be verified for form {0}";
			break;
		case VerificationFailureReason.TamperedFormat:
			id = InfoPathResourceManager.Ids.FormInvocationCanaryTampered;
			output = "The format of the Canary has been tampered with for form {0} by the end user";
			break;
		case VerificationFailureReason.TamperedHash:
			id = InfoPathResourceManager.Ids.FormInvocationCanaryTampered;
			output = "The Canary data has been tampered with for form {0}";
			break;
		case VerificationFailureReason.TimedOut:
			id = InfoPathResourceManager.Ids.FormInvocationCanaryTimeout;
			output = "The Canary has timed out for form {0}";
			break;
		default:
			id = InfoPathResourceManager.Ids.FormInvocationCanaryTampered;
			output = "Could not handle the Canary for form {0}";
			break;
		}
		ULS.SendTraceTag(1831888481u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, output, solution.Information.SolutionId.ClientSideId);
		throw new InfoPathLocalizedException(id);
	}

	internal static string CreateCanary(Solution solution, SPSite contextSite)
	{
		DateTime utcNow = DateTime.UtcNow;
		string text = CreateHashedCanaryValue(solution, contextSite, utcNow);
		return text + "|" + utcNow.Ticks;
	}

	internal static void VerifyCanary(Solution solution, SPSite contextSite, string unverifiedCanaryValue)
	{
		if (!TryVerifyCanary(solution, contextSite, unverifiedCanaryValue, out var error))
		{
			HandleVerificationError(error, solution);
		}
	}

	internal static bool TryVerifyCanary(Solution solution, SPSite contextSite, string unverifiedCanaryValue, out VerificationFailureReason error)
	{
		if (!TryParseCanary(unverifiedCanaryValue, out var encryptedBase64Data, out var timeOfCreation))
		{
			error = VerificationFailureReason.TamperedFormat;
			return false;
		}
		DateTime dateTime = timeOfCreation.AddMinutes(60.0);
		if (dateTime < DateTime.UtcNow)
		{
			error = VerificationFailureReason.TimedOut;
			return false;
		}
		string text = CreateHashedCanaryValue(solution, contextSite, timeOfCreation);
		if (!SPUtility.CryptSafeEquals(text, encryptedBase64Data))
		{
			error = VerificationFailureReason.TamperedHash;
			return false;
		}
		error = VerificationFailureReason.NoFailure;
		return true;
	}

	internal static bool VerifyCanaryFromCookie(HttpContext context, SPSite contextSite, Solution solution)
	{
		HttpCookie httpCookie = context.Request.Cookies.Get("_InfoPath_CanaryValue" + solution.Information.SolutionId.ClientSideId);
		if (httpCookie == null)
		{
			ULS.SendTraceTag(1831888483u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "WARNING: No cookie sent, can't verify canary this way.");
			return false;
		}
		VerifyCanary(solution, contextSite, httpCookie.Value);
		return true;
	}

	private static bool TryParseCanary(string unverifiedCanaryValue, out string encryptedBase64Data, out DateTime timeOfCreation)
	{
		encryptedBase64Data = null;
		timeOfCreation = DateTime.MinValue;
		if (string.IsNullOrEmpty(unverifiedCanaryValue))
		{
			return false;
		}
		string[] array = unverifiedCanaryValue.Split('|');
		if (array.Length != 2)
		{
			return false;
		}
		if (string.IsNullOrEmpty(array[0]))
		{
			return false;
		}
		long result = -1L;
		if (!long.TryParse(array[1], out result))
		{
			return false;
		}
		if (result <= 0)
		{
			return false;
		}
		timeOfCreation = new DateTime(result);
		encryptedBase64Data = array[0];
		return true;
	}

	internal static void CheckCanaryPassedValidation()
	{
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
			CheckCanaryPassedValidation(item.MainDocument);
		}
	}

	internal static void CheckCanaryPassedValidation(Document document)
	{
		if (!document.CanaryCheckPassed)
		{
			string clientSideId = document.Solution.Information.SolutionId.ClientSideId;
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				ULS.SendTraceTag(1831888485u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Canary was not be verified for form {0} before processing request in remote process", clientSideId);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCanaryTampered);
			}
			ULS.ShipAssertTag(1831888486u, ULSCat.msoulscat_formservices_runtime, false, "The Canary wasn't verified before dataadapter code was hit for form {0}", clientSideId);
			ULS.SendTraceTag(1831888487u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "The Canary could not be verified for form {0}", clientSideId);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCanaryTampered);
		}
	}

	private static string CreateCanaryValue(Solution solution, SPSite contextSite, DateTime currentTime)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(solution.Information.SolutionId.ClientSideId);
		stringBuilder.Append("|");
		stringBuilder.Append(contextSite.ID);
		stringBuilder.Append("|");
		WriteUniqueStringForCurrentUser(stringBuilder);
		stringBuilder.Append("|");
		stringBuilder.Append(currentTime.Ticks.ToString(CultureInfo.InvariantCulture));
		return stringBuilder.ToString();
	}

	private static string CreateHashedCanaryValue(Solution solution, SPSite contextSite, DateTime currentTime)
	{
		byte[] inArray = null;
		string s = CreateCanaryValue(solution, contextSite, currentTime);
		using (HMACSHA512 hMACSHA = new HMACSHA512(GetCanarySalt(solution)))
		{
			inArray = hMACSHA.ComputeHash(Encoding.Unicode.GetBytes(s));
		}
		return Convert.ToBase64String(inArray);
	}

	private static void WriteUniqueStringForCurrentUser(StringBuilder canaryData)
	{
		string uniqueStringForCurrentUser = Document.GetUniqueStringForCurrentUser();
		if (uniqueStringForCurrentUser != null)
		{
			canaryData.Append(uniqueStringForCurrentUser);
		}
	}

	private static byte[] GetCanarySalt(Solution solution)
	{
		byte[] array = null;
		SolutionIdentity solutionId = solution.Information.SolutionId;
		if (solutionId.Model == SolutionDeploymentModel.Admin)
		{
			FormsService formsService = FormsService.TryGetLocal();
			if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
			{
				FormTemplate formTemplate = formsService.FormTemplates.Item(solutionId.Id);
				if ((SPPersistedObject)(object)formTemplate != (SPPersistedObject)null)
				{
					array = formTemplate.PerSolutionCanarySalt;
				}
			}
		}
		if (array == null)
		{
			array = solution.PerSolutionCanarySalt;
		}
		return array;
	}

	internal static void SetCookie(HttpContext context, string canaryValue, string solutionId)
	{
		if (context != null && !string.IsNullOrEmpty(canaryValue))
		{
			HttpCookie httpCookie = new HttpCookie("_InfoPath_CanaryValue" + solutionId, canaryValue);
			httpCookie.HttpOnly = true;
			if (context.Request != null && context.Request.IsSecureConnection)
			{
				httpCookie.Secure = true;
			}
			context.Response.Cookies.Add(httpCookie);
		}
	}

	private static void SetKeyOnSymAlgorithm(SymmetricAlgorithm algorithm, byte[] decryptionkey)
	{
		if (algorithm == null || decryptionkey == null)
		{
			HandleInitializationError(null);
		}
		ULS.SendWatsonOnExceptionTag(1831888490u, ULSCat.msoulscat_formservices_runtime, "LoadDocumentAndPlayEventLog failed with unhandled exception", fRethrowException: false, delegate
		{
			if (decryptionkey.Length == 24 && algorithm is DESCryptoServiceProvider)
			{
				byte[] array = new byte[8];
				Buffer.BlockCopy(decryptionkey, 0, array, 0, 8);
				algorithm.Key = decryptionkey;
				DestroyByteArray(array);
			}
			else
			{
				algorithm.Key = decryptionkey;
			}
			algorithm.GenerateIV();
			algorithm.IV = new byte[algorithm.IV.Length];
		}, HandleInitializationError, null);
	}

	internal static void DestroyByteArray(byte[] buf)
	{
		if (buf != null && buf.Length >= 1)
		{
			for (int i = 0; i < buf.Length; i++)
			{
				buf[i] = 0;
			}
		}
	}

	internal static byte[] HexStringToByteArray(string str)
	{
		if ((str.Length & 1) == 1)
		{
			return null;
		}
		byte[] array = _hexValues;
		if (array == null)
		{
			array = new byte[103];
			int num = array.Length;
			while (--num >= 0)
			{
				if (48 <= num && num <= 57)
				{
					array[num] = (byte)(num - 48);
				}
				else if (97 <= num && num <= 102)
				{
					array[num] = (byte)(num - 97 + 10);
				}
				else if (65 <= num && num <= 70)
				{
					array[num] = (byte)(num - 65 + 10);
				}
			}
			_hexValues = array;
		}
		byte[] array2 = new byte[str.Length / 2];
		int num2 = 0;
		int num3 = 0;
		int num4 = array2.Length;
		while (--num4 >= 0)
		{
			int num5;
			try
			{
				num5 = array[(uint)str[num2++]];
			}
			catch (ArgumentNullException)
			{
				num5 = 0;
				return null;
			}
			catch (ArgumentException)
			{
				num5 = 0;
				return null;
			}
			catch (IndexOutOfRangeException)
			{
				num5 = 0;
				return null;
			}
			int num6;
			try
			{
				num6 = array[(uint)str[num2++]];
			}
			catch (ArgumentNullException)
			{
				num6 = 0;
				return null;
			}
			catch (ArgumentException)
			{
				num6 = 0;
				return null;
			}
			catch (IndexOutOfRangeException)
			{
				num6 = 0;
				return null;
			}
			array2[num3++] = (byte)((num5 << 4) + num6);
		}
		return array2;
	}

	internal static string VerifyAndCreate(HttpContext context, SPSite contextSite, string solutionId, string unverifiedCanaryValue)
	{
		Solution solution = null;
		SolutionIdentity solutionIdentity = null;
		try
		{
			solutionIdentity = new SolutionIdentity(solutionId);
		}
		catch (InfoPathLocalizedException)
		{
			ULS.SendTraceTag(1831888492u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Unexpected, "Couldn't instantiate SolutionIdentity during Canary refresh request.");
			return null;
		}
		if (solutionIdentity != null)
		{
			solution = SolutionCache.GetSolutionById(contextSite, solutionIdentity);
		}
		if (solution == null)
		{
			ULS.SendTraceTag(1831888494u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Couldn't find solution during Canary refresh request.");
			return null;
		}
		if (!TryVerifyCanary(solution, contextSite, unverifiedCanaryValue, out var error))
		{
			ULS.SendTraceTag(1831888496u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "WARNING: Invalid Canary during Canary refresh request. Error {0}", error);
			return null;
		}
		string text = CreateCanary(solution, contextSite);
		SetCookie(context, text, solutionId);
		return text;
	}
}
